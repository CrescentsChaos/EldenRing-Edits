using System.Text;

namespace ERNPCedits;

/// <summary>The game's own "display boss health bar" call, the same two functions the Hexinton table's "DisplayBossHPBar" script uses:
/// show(entityIdPtr, slot, nameId) and hide(slot). The functions are found by the table's byte patterns; before anything is called the
/// start of each one is checked to look like a real function start, so a pattern that no longer fits never makes Summoner jump into
/// the middle of code. The bar is looked up by the character's event entity id, so summons that get a bar are given an id of their own.</summary>
internal sealed class BossBar
{
    public const int ENTITY_BASE = 9990000;       // entity ids given to summons that get a bar (9990000 + n)
    public const int SLOT = 1;                    // the table uses slot 1

    readonly Game g;
    long showFn, hideFn, buf;
    bool tried;
    public readonly List<string> Report = new List<string>();
    public string LastResult = "";

    public BossBar(Game g) { this.g = g; }

    static readonly string[] Prologues = new string[]
    {
        "48 89 5C 24", "48 89 74 24", "48 89 6C 24", "40 53", "40 55", "40 56", "40 57", "48 83 EC", "48 8B C4", "55 48", "53 48"
    };

    bool LooksLikeStart(byte[] b)
    {
        foreach (string p in Prologues)
        {
            byte[] pat; bool[] mask;
            if (!Aob.Parse(p, out pat, out mask)) continue;
            bool ok = b.Length >= pat.Length;
            for (int i = 0; ok && i < pat.Length; i++) if (b[i] != pat[i]) ok = false;
            if (ok) return true;
        }
        return false;
    }

    string Hex(long a, int n)
    {
        byte[] b = g.Read(a, n);
        return b == null ? "(unreadable)" : BitConverter.ToString(b).Replace('-', ' ');
    }

    long Find(string name, string pattern, int[] tryOffsets)
    {
        List<long> hits = Aob.Scan(g, pattern, 4);
        if (hits.Count == 0) { Report.Add(name + ": pattern not found"); return 0; }
        if (hits.Count > 1) { Report.Add(name + ": pattern matches " + hits.Count + " places, not unique - refused"); return 0; }
        long m = hits[0];
        Report.Add(string.Format("{0}: pattern found at eldenring.exe+0x{1:X}   bytes before: {2}   bytes at match: {3}", name, m - g.Base, Hex(m - 4, 4), Hex(m, 16)));
        foreach (int k in tryOffsets)
        {
            byte[] b = g.Read(m + k, 8);
            if (b != null && LooksLikeStart(b))
            {
                Report.Add(string.Format("{0}: function start taken at match+{1} (eldenring.exe+0x{2:X})", name, k, m + k - g.Base));
                return m + k;
            }
        }
        Report.Add(name + ": no offset " + string.Join("/", Array.ConvertAll(tryOffsets, x => x.ToString())) + " looks like a function start - refused");
        return 0;
    }

    public bool Resolve()
    {
        if (tried) return showFn != 0 && hideFn != 0;
        tried = true;
        Report.Clear();
        showFn = Find("show", "25 EC 48 89 5C 24 08", new int[] { 2, 0, 1, 3 });
        hideFn = Find("hide", "A7 40 53 48 83 EC 20 8B D9", new int[] { 1, 0, 2 });
        return showFn != 0 && hideFn != 0;
    }

    public void Retry() { tried = false; showFn = hideFn = 0; }

    bool EnsureBuf()
    {
        if (buf != 0) return true;
        IntPtr r = Native.VirtualAllocEx(g.Handle, IntPtr.Zero, (UIntPtr)0x1000, Native.MEM_COMMIT | Native.MEM_RESERVE, Native.PAGE_EXECUTE_READWRITE);
        buf = (long)r;
        return buf != 0;
    }

    bool Run(byte[] code, long codeAddr, out string err)
    {
        err = null;
        if (!g.WriteCode(codeAddr, code)) { err = "could not write the call code"; return false; }
        uint tid;
        IntPtr h = Native.CreateRemoteThread(g.Handle, IntPtr.Zero, UIntPtr.Zero, (IntPtr)codeAddr, IntPtr.Zero, 0, out tid);
        if (h == IntPtr.Zero) { err = "CreateRemoteThread failed (error " + System.Runtime.InteropServices.Marshal.GetLastWin32Error() + ")"; return false; }
        uint w = Native.WaitForSingleObject(h, 3000);
        Native.CloseHandle(h);
        if (w != 0) { err = "the game did not finish the call in 3 s"; return false; }
        return true;
    }

    static void Put32(List<byte> l, int v) { l.AddRange(BitConverter.GetBytes(v)); }

    public bool Show(int entityId, int nameId, out string err)
    {
        err = null;
        if (!Resolve()) { err = "boss bar function not found safely (Files and Debug > Boss bar check)"; LastResult = err; return false; }
        if (!EnsureBuf()) { err = "could not allocate memory in the game"; LastResult = err; return false; }
        g.WriteI32(buf, entityId);                                   // the call takes a pointer to the entity id
        long code = buf + 0x20;
        List<byte> c = new List<byte>();
        c.AddRange(new byte[] { 0x48, 0x83, 0xEC, 0x48 });           // sub rsp,48
        long ripAfter = code + c.Count + 7;
        c.AddRange(new byte[] { 0x48, 0x8D, 0x0D });                 // lea rcx,[rip+rel32]  -> the entity id
        Put32(c, (int)(buf - ripAfter));
        c.Add(0xBA); Put32(c, SLOT);                                 // mov edx,slot
        c.AddRange(new byte[] { 0x41, 0xB8 }); Put32(c, nameId);     // mov r8d,nameId
        c.AddRange(new byte[] { 0x48, 0xB8 }); c.AddRange(BitConverter.GetBytes(showFn));   // mov rax,fn
        c.AddRange(new byte[] { 0xFF, 0xD0 });                       // call rax
        c.AddRange(new byte[] { 0x48, 0x83, 0xC4, 0x48, 0xC3 });     // add rsp,48 ; ret
        bool ok = Run(c.ToArray(), code, out err);
        LastResult = DateTime.Now.ToString("HH:mm:ss") + "  show(entity " + entityId + ", slot " + SLOT + ", name " + nameId + "): " + (ok ? "called" : "FAILED - " + err);
        return ok;
    }

    public bool Hide(out string err)
    {
        err = null;
        if (!Resolve()) { err = "boss bar function not found safely"; return false; }
        if (!EnsureBuf()) { err = "could not allocate memory in the game"; return false; }
        long code = buf + 0x20;
        List<byte> c = new List<byte>();
        c.AddRange(new byte[] { 0x48, 0x83, 0xEC, 0x48 });
        c.Add(0xB9); Put32(c, SLOT);                                 // mov ecx,slot
        c.AddRange(new byte[] { 0x48, 0xB8 }); c.AddRange(BitConverter.GetBytes(hideFn));
        c.AddRange(new byte[] { 0xFF, 0xD0 });
        c.AddRange(new byte[] { 0x48, 0x83, 0xC4, 0x48, 0xC3 });
        bool ok = Run(c.ToArray(), code, out err);
        LastResult = DateTime.Now.ToString("HH:mm:ss") + "  hide(slot " + SLOT + "): " + (ok ? "called" : "FAILED - " + err);
        return ok;
    }

    public string Text()
    {
        List<string> o = new List<string>();
        o.Add("BOSS BAR CHECK");
        Resolve();
        foreach (string s in Report) o.Add("  " + s);
        o.Add("  functions: show " + (showFn != 0 ? "0x" + showFn.ToString("X") : "NOT usable") + ", hide " + (hideFn != 0 ? "0x" + hideFn.ToString("X") : "NOT usable"));
        o.Add("  last call: " + (LastResult == "" ? "(none yet)" : LastResult));
        o.Add("");
        o.Add("Summons that get a bar are given the event entity id 9990000 + n, and the bar is shown 0.5 s after they appear.");
        return string.Join("\n", o);
    }
}
