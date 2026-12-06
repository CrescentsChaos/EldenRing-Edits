using System.Runtime.InteropServices;
using System.Text;

namespace ERNPCedits;

/// <summary>One game signature. Global: the match is a rip-relative instruction and the result is the address of the global it loads.
/// Function: the match itself is the address of the function.</summary>
internal sealed class SymDef
{
    public readonly string Name, Pattern;
    public readonly int Disp, Add;
    public readonly bool Fn;

    SymDef(string name, string pattern, int disp, int add, bool fn)
    {
        Name = name; Pattern = pattern; Disp = disp; Add = add; Fn = fn;
    }

    /// <summary>Same fields the Hexinton table's aobList uses: pattern, offset (where the 32-bit displacement sits), additional (instruction length).</summary>
    public static SymDef Global(string name, string pattern, int disp, int add) { return new SymDef(name, pattern, disp, add, false); }
    public static SymDef Func(string name, string pattern) { return new SymDef(name, pattern, 0, 0, true); }
}

/// <summary>Everything the tool tabs (Player, Torrent, Enemies ...) share for one attached game: signatures found in the background,
/// the table's CHR_DBG flag bytes, the player's data, calling game functions, and a fast keep-alive loop for "hold this value" switches.</summary>
internal sealed class GameTools : IDisposable
{
    public readonly Game G;
    public readonly World W;
    public readonly ParamTables Prm;

    // ---- signatures (copied from the Hexinton table's aobList / scripts)
    public static readonly SymDef ChrDbgFlags = SymDef.Global("CHR_DBG_FLAGS", "80 3D ?? ?? ?? ?? 00 0F 85 ?? ?? ?? ?? 32 C0 48", 2, 7);
    public static readonly SymDef GameDataMan = SymDef.Global("GameDataMan", "48 8B 05 ?? ?? ?? ?? 48 85 C0 74 05 48 8B 40 58 C3 C3", 3, 7);
    public static readonly SymDef MapItemMan = SymDef.Global("MapItemMan", "48 8B 0D ?? ?? ?? ?? C7 44 24 50 FF FF FF FF C7 45 A0 FF FF FF FF 48 85 C9 75 2E", 3, 7);
    public static readonly SymDef ItemAddFn = SymDef.Func("Item_AddCall_",
        "4055 56 57 4154 4155 4156 4157 488DAC24 ???????? 48 81 EC ???????? 48 C7 45 C8 ???????? 48 89 9C 24 ???????? 48 8B 05 ???????? 48 33 C4 48 89 85 ???????? 44 89 4C 24 ?? 4D 8B F8");
    public static readonly SymDef AddSoulFn = SymDef.Func("AddSoul_Call", "44 8B 49 6C 45 33 DB");
    public static readonly SymDef UncapOff = SymDef.Func("LevelCap_99", "BA 63 00 00 00 8B 83 88 02 00 00 8B CA 3B C2 44 8B DA 8B F2 8B EA 0F 4C C8 8B FA");
    public static readonly SymDef UncapOn = SymDef.Func("LevelCap_1000", "BA E8 03 00 00 8B 83 88 02 00 00 8B CA 3B C2 44 8B DA 8B F2 8B EA 0F 4C C8 8B FA");

    // CHR_DBG_FLAGS byte offsets (the table's ChrDbg > Flags list)
    public const int FlagPlayerNoDead = 0x00, FlagHorseNoDead = 0x01, FlagExterminate = 0x02, FlagNoGoods = 0x03, FlagNoStamina = 0x04,
        FlagNoFp = 0x05, FlagNoArrow = 0x06, FlagNoMagicQty = 0x07, FlagHide = 0x08, FlagSilence = 0x09, FlagAllNoDead = 0x0A,
        FlagAllNoDamage = 0x0B, FlagAllNoHit = 0x0C, FlagAllNoAttack = 0x0D, FlagAllNoMove = 0x0E, FlagAllNoUpdateAi = 0x0F;

    // item categories added to an item id (the table's AddInventoryEquip)
    public const uint CatWeapon = 0x00000000, CatArmor = 0x10000000, CatTalisman = 0x20000000, CatGoods = 0x40000000, CatAshOfWar = 0x80000000;

    readonly Dictionary<string, long> syms = new Dictionary<string, long>();
    readonly Dictionary<string, DateTime> missAt = new Dictionary<string, DateTime>();
    readonly Dictionary<string, SymDef> asked = new Dictionary<string, SymDef>();
    readonly object symLock = new object();

    readonly Dictionary<string, Action> keepers = new Dictionary<string, Action>();
    readonly object keepLock = new object();
    readonly Thread loop;
    volatile bool disposed;

    public GameTools(Game g, World w, ParamTables prm)
    {
        G = g; W = w; Prm = prm;
        loop = new Thread(Loop);
        loop.IsBackground = true;
        loop.Name = "ERedits keep-alive";
        loop.Start();
    }

    public void Dispose()
    {
        disposed = true;
        lock (keepLock) { keepers.Clear(); }
    }

    // ---------------------------------------------------------------- signatures
    /// <summary>Looks the signatures up in the background so the first click on a switch does not wait for a scan.</summary>
    public void Prewarm(IEnumerable<SymDef> defs)
    {
        List<SymDef> list = new List<SymDef>(defs);
        if (list.Count == 0) return;
        Task.Run(delegate
        {
            foreach (SymDef d in list)
            {
                if (disposed) return;
                try { Sym(d); } catch (Exception) { }
            }
        });
    }

    long ScanFor(SymDef d)
    {
        List<long> hits = Aob.Scan(G, d.Pattern, 2, false);
        if (hits.Count == 0) return 0;
        if (d.Fn) return hits[0];
        int? disp = G.ReadI32(hits[0] + d.Disp);
        if (disp == null) return 0;
        return hits[0] + d.Add + disp.Value;
    }

    /// <summary>The address of a signature (scans the game on the first call; a miss is not retried for 10 s). 0 = not found.</summary>
    public long Sym(SymDef d)
    {
        lock (symLock)
        {
            asked[d.Name] = d;
            long v;
            if (syms.TryGetValue(d.Name, out v)) return v;
            DateTime t;
            if (missAt.TryGetValue(d.Name, out t) && (DateTime.UtcNow - t).TotalSeconds < 10) return 0;
        }
        long found = 0;
        try { found = ScanFor(d); } catch (Exception) { found = 0; }
        lock (symLock)
        {
            if (found != 0) syms[d.Name] = found; else missAt[d.Name] = DateTime.UtcNow;
        }
        return found;
    }

    /// <summary>Only what is already known; never scans (safe to call from the 100 ms timer).</summary>
    public long Peek(SymDef d)
    {
        lock (symLock)
        {
            long v;
            return syms.TryGetValue(d.Name, out v) ? v : 0;
        }
    }

    public string AddressReport()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("ERedits tool addresses   " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        sb.AppendLine("game version " + G.Version + "   eldenring.exe base 0x" + G.Base.ToString("X") + "   size 0x" + G.Size.ToString("X"));
        sb.AppendLine();
        lock (symLock)
        {
            foreach (KeyValuePair<string, SymDef> kv in asked)
            {
                long v;
                if (syms.TryGetValue(kv.Key, out v))
                    sb.AppendLine(string.Format("{0,-18} 0x{1:X}   (eldenring.exe+0x{2:X})", kv.Key, v, v - G.Base));
                else
                    sb.AppendLine(string.Format("{0,-18} NOT FOUND   pattern: {1}", kv.Key, kv.Value.Pattern));
            }
        }
        sb.AppendLine();
        long pc = W.PlayerChr;
        sb.AppendLine("player character   " + (pc != 0 ? "0x" + pc.ToString("X") : "not in the world"));
        long pgd = PlayerGameData();
        sb.AppendLine("player game data  " + (pgd != 0 ? "0x" + pgd.ToString("X") : "not available"));
        return sb.ToString();
    }

    // ---------------------------------------------------------------- the table's CHR_DBG_FLAGS
    /// <summary>Writes one byte of the table's CHR_DBG_FLAGS block. False = signature not found / write failed.</summary>
    public bool SetFlag(int offset, bool on)
    {
        long b = Sym(ChrDbgFlags);
        if (b == 0) return false;
        return G.WriteU8(b + offset, (byte)(on ? 1 : 0));
    }

    /// <summary>1 / 0, or -1 when the flag block is not known yet (never scans).</summary>
    public int GetFlag(int offset)
    {
        long b = Peek(ChrDbgFlags);
        if (b == 0) return -1;
        byte? v = G.ReadU8(b + offset);
        return v.HasValue ? (v.Value != 0 ? 1 : 0) : -1;
    }

    // ---------------------------------------------------------------- the player
    public long PlayerChr { get { return W.PlayerChr; } }

    /// <summary>The value of the GameDataMan global (0 = not in a game yet).</summary>
    public long GameDataManPtr()
    {
        long gm = Sym(GameDataMan);
        return gm == 0 ? 0 : G.ReadPtr(gm);
    }

    /// <summary>[[GameDataMan]+8]: the player's save data (stats, runes, rune arc ...). 0 = not available.</summary>
    public long PlayerGameData()
    {
        long man = GameDataManPtr();
        return man == 0 ? 0 : G.ReadPtr(man + 8);
    }

    /// <summary>Same as PlayerGameData but never scans (for the 100 ms timer).</summary>
    public long PlayerGameDataQuiet()
    {
        long gm = Peek(GameDataMan);
        if (gm == 0) return 0;
        long man = G.ReadPtr(gm);
        return man == 0 ? 0 : G.ReadPtr(man + 8);
    }

    /// <summary>The player's data module (HP / FP / stamina), 0 when not in the world.</summary>
    public long PlayerData()
    {
        long chr = W.PlayerChr;
        return chr == 0 ? 0 : W.ChrData(chr);
    }

    // ---------------------------------------------------------------- calling game functions
    /// <summary>Copies an image into the game, runs it on a new thread (like Cheat Engine's createthread), waits and frees it.
    /// build gets the image's address and returns its bytes; entry is where the code starts inside them. Null = ok, else the reason.</summary>
    public string RunRemote(Func<long, byte[]> build, int entry)
    {
        IntPtr mem = Native.VirtualAllocEx(G.Handle, IntPtr.Zero, (UIntPtr)0x1000u, Native.MEM_COMMIT | Native.MEM_RESERVE, Native.PAGE_EXECUTE_READWRITE);
        if (mem == IntPtr.Zero) return "Could not allocate memory in the game (error " + Marshal.GetLastWin32Error() + ").";
        long blk = (long)mem;
        bool finished = false;
        try
        {
            byte[] img = build(blk);
            if (img == null || img.Length == 0 || img.Length > 0x1000) return "Internal error: bad call image.";
            if (!G.Write(blk, img)) return "Could not write the call into the game.";
            uint tid;
            IntPtr th = Native.CreateRemoteThread(G.Handle, IntPtr.Zero, UIntPtr.Zero, (IntPtr)(blk + entry), IntPtr.Zero, 0, out tid);
            if (th == IntPtr.Zero)
                return "Could not start a thread in the game (error " + Marshal.GetLastWin32Error() + "). ERedits must run as administrator.";
            uint w = Native.WaitForSingleObject(th, 8000);
            Native.CloseHandle(th);
            if (w != 0) return "The game did not finish the call in time.";
            finished = true;
            return null;
        }
        finally
        {
            if (finished) G.Free(blk);          // after a timeout the block is left alone: the thread may still be running in it
        }
    }

    static void Put(List<byte> l, params byte[] b) { l.AddRange(b); }
    static void PutQ(List<byte> l, long v) { l.AddRange(BitConverter.GetBytes(v)); }
    static void PutD(List<byte> l, int v) { l.AddRange(BitConverter.GetBytes(v)); }

    /// <summary>The table's "Add Runes": AddSoul(PlayerGameData, amount).</summary>
    public string AddRunes(int amount)
    {
        long fn = Sym(AddSoulFn);
        if (fn == 0) return "The rune function was not found in this game build (signature 44 8B 49 6C 45 33 DB).";
        long pgd = PlayerGameData();
        if (pgd == 0) return "Load into the game world first.";
        return RunRemote(delegate (long blk)
        {
            List<byte> c = new List<byte>();
            Put(c, 0x48, 0x83, 0xEC, 0x48);              // sub rsp,48
            Put(c, 0x48, 0xB9); PutQ(c, pgd);            // mov rcx,PlayerGameData
            Put(c, 0xBA); PutD(c, amount);               // mov edx,amount
            Put(c, 0x48, 0xB8); PutQ(c, fn);             // mov rax,AddSoul
            Put(c, 0xFF, 0xD0);                          // call rax
            Put(c, 0x48, 0x83, 0xC4, 0x48);              // add rsp,48
            Put(c, 0x31, 0xC0);                          // xor eax,eax
            Put(c, 0xC3);                                // ret
            return c.ToArray();
        }, 0);
    }

    /// <summary>The table's AddInventoryEquip: puts an item into the inventory. id is the plain param id, category one of Cat*.</summary>
    public string AddItem(uint category, int id, int quantity)
    {
        long fn = Sym(ItemAddFn);
        if (fn == 0) return "The item function was not found in this game build.";
        long man = Sym(MapItemMan);
        if (man == 0) return "MapItemMan was not found in this game build.";
        if (G.ReadPtr(man) == 0) return "Load into the game world first.";
        int full = unchecked((int)(category + (uint)id));
        return RunRemote(delegate (long blk)
        {
            byte[] img = new byte[0x100];
            Array.Copy(BitConverter.GetBytes(1), 0, img, 0x00, 4);          // number of items
            Array.Copy(BitConverter.GetBytes(full), 0, img, 0x04, 4);       // item id + category
            Array.Copy(BitConverter.GetBytes(quantity), 0, img, 0x08, 4);   // quantity
            Array.Copy(BitConverter.GetBytes(-1), 0, img, 0x10, 4);         // the table's ItemSpawnData2 (durability)
            List<byte> c = new List<byte>();
            Put(c, 0x48, 0x83, 0xEC, 0x48);              // sub rsp,48
            Put(c, 0x48, 0xB8); PutQ(c, man);            // mov rax,&MapItemMan
            Put(c, 0x48, 0x8B, 0x08);                    // mov rcx,[rax]
            Put(c, 0x48, 0xBA); PutQ(c, blk + 0x00);     // mov rdx,ItemSpawnData
            Put(c, 0x49, 0xB8); PutQ(c, blk + 0x10);     // mov r8,ItemSpawnData2
            Put(c, 0x45, 0x31, 0xC9);                    // xor r9d,r9d
            Put(c, 0x48, 0xB8); PutQ(c, fn);             // mov rax,Item_AddCall_
            Put(c, 0xFF, 0xD0);                          // call rax
            Put(c, 0x48, 0x83, 0xC4, 0x48);              // add rsp,48
            Put(c, 0x31, 0xC0);                          // xor eax,eax
            Put(c, 0xC3);                                // ret
            byte[] code = c.ToArray();
            Array.Copy(code, 0, img, 0x40, code.Length);
            return img;
        }, 0x40);
    }

    // ---------------------------------------------------------------- level-up cap (the table's "Uncap Stats")
    long UncapSite()
    {
        long s = Sym(UncapOff);
        if (s == 0) s = Sym(UncapOn);
        return s;
    }

    /// <summary>True = the level-up cap is raised to 1000, false = 99, null = not found.</summary>
    public bool? UncapState()
    {
        long s = UncapSite();
        if (s == 0) return null;
        byte? b = G.ReadU8(s + 1);
        if (b == null) return null;
        if (b.Value == 0xE8) return true;
        if (b.Value == 0x63) return false;
        return null;
    }

    public bool SetUncap(bool on)
    {
        long s = UncapSite();
        if (s == 0) return false;
        return G.WriteCode(s, on ? new byte[] { 0xBA, 0xE8, 0x03 } : new byte[] { 0xBA, 0x63, 0x00 });
    }

    // ---------------------------------------------------------------- keep-alive loop
    /// <summary>Registers (or, with null, removes) something that must run again and again (every ~25 ms, on a background thread),
    /// for switches that hold a value. The action must be safe to run while the game changes.</summary>
    public void SetKeeper(string key, Action act)
    {
        lock (keepLock)
        {
            if (act == null) keepers.Remove(key); else keepers[key] = act;
        }
    }

    void Loop()
    {
        while (!disposed)
        {
            Action[] list;
            lock (keepLock)
            {
                list = new Action[keepers.Count];
                keepers.Values.CopyTo(list, 0);
            }
            foreach (Action a in list)
            {
                try { a(); } catch (Exception) { }
            }
            Thread.Sleep(25);
        }
    }
}

/// <summary>What a tool tab can reach in the main window.</summary>
internal sealed class ToolHost
{
    public Kit Kit;
    public ToolTip Tip;
    public MainForm Main;
    public Func<GameTools> Tools;                    // null while no game is attached
    public Func<CustomNpc> Cn;                       // the pick lists (weapons.json ...) the builder uses
    public Action<string, string> Status;            // status bar / toast: kind = null, "good", "bad"
}

/// <summary>One tool tab in the sidebar. Part 1 = Player; every later part adds one class and one line in ToolRegistry.</summary>
internal abstract class ToolPage
{
    public string Name;                              // sidebar text
    public string Title;                             // page header
    public string Subtitle;
    public Ic Icon = Ic.Wrench;
    public ToolHost Host;

    /// <summary>Signatures this tab needs; they are searched in the background when the game attaches.</summary>
    public virtual SymDef[] Symbols { get { return null; } }

    public abstract void Build(Stack content);
    public virtual void OnAttach(GameTools t) { }
    public virtual void OnDetach() { }
    /// <summary>Every 100 ms while a game is attached (also while this tab is not shown).</summary>
    public virtual void Tick(GameTools t, int tick) { }
    public virtual void OnClose() { }

    protected GameTools T { get { return Host.Tools != null ? Host.Tools() : null; } }
    protected void Say(string msg, string kind) { if (Host.Status != null) Host.Status(msg, kind); }
}
