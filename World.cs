namespace ERNPCedits;

/// <summary>The script's low-level helpers (rp, worldChrMan, playerChr, team, hp, looksLikeChr, positions) plus the table's
/// "Character Spawner" (GetPtr_3 timer and the CreateChr_ one-shot), done from outside the game with plain memory reads / writes.</summary>
internal sealed class World
{
    public readonly Game G;
    readonly Sigs s;
    public readonly Offsets O;

    // the table's SpawnedEnemy block (+0 chr, +8 slot ptr, +0x10 index) and DbgChrCount, kept here instead of in game memory
    long spawnedChr;
    long spawnedSlot;
    int spawnedIdx;
    int dbgCount;

    public World(Game g, Sigs s, Offsets o) { G = g; this.s = s; O = o; }

    // ---------------------------------------------------------------- pointers
    long chosen;                                            // a global that has been seen leading to the player
    DateTime chosenEmptySince = DateTime.MinValue;          // when that global last became empty (a loading screen empties it for a moment)

    // ---- "the world never disconnects": a teleport, a grace or a loading screen empties the player pointer for a few seconds.
    // That is a pause, not a lost connection: the last good pointer is kept, the character is picked up again by itself, and
    // nothing is written into a character the game is tearing down.
    long lastGoodTicks;                                     // UTC ticks of the last time the player character read sanely
    volatile bool everGood;                                 // the player has been verified at least once in this session

    void MarkGood()
    {
        Interlocked.Exchange(ref lastGoodTicks, DateTime.UtcNow.Ticks);
        everGood = true;
    }

    /// <summary>True when the player was in the world a moment ago (so an empty pointer now means "loading", not "not connected").</summary>
    public bool RecentlyInWorld
    {
        get
        {
            long t = Interlocked.Read(ref lastGoodTicks);
            return t != 0 && (DateTime.UtcNow.Ticks - t) < TimeSpan.TicksPerSecond * 120;
        }
    }

    /// <summary>True once the player character has been read correctly in this game process.</summary>
    public bool EverInWorld { get { return everGood; } }

    public long WorldChrMan
    {
        get
        {
            long v;
            if (chosen != 0)
            {
                v = G.ReadPtr(chosen);
                if (v != 0) { chosenEmptySince = DateTime.MinValue; return v; }
                // empty: loading screen / menu. Keep the same global for a while instead of throwing the link away.
                if (chosenEmptySince == DateTime.MinValue) chosenEmptySince = DateTime.UtcNow;
                if ((DateTime.UtcNow - chosenEmptySince).TotalSeconds < 90) return 0;
                chosen = 0; chosenEmptySince = DateTime.MinValue;
            }
            List<long> cands = new List<long>();
            if (s.WorldChrMan != 0) cands.Add(s.WorldChrMan);
            foreach (long c in s.WorldChrManAll) if (!cands.Contains(c)) cands.Add(c);
            if (discovered != 0 && !cands.Contains(discovered)) cands.Add(discovered);
            bool strong;
            foreach (long c in cands)                       // the global whose pointer really leads to the player character
                if (ChainOk(c, out strong)) { chosen = c; return G.ReadPtr(c); }
            foreach (long c in cands)                       // otherwise any filled one
            {
                v = G.ReadPtr(c);
                if (v != 0) return v;
            }
            return 0;
        }
    }

    // ---- fallback: find the WorldChrMan global by what it points at, when the signature is wrong for this game build
    long discovered;
    volatile bool discovering;
    DateTime lastDiscovery = DateTime.MinValue;
    public string DiscoveryNote = "";

    /// <summary>True when the pointer at addr looks like WorldChrMan: its player holder leads to a character whose team / HP read sanely.</summary>
    bool ChainOk(long globalAddr, out bool strong)
    {
        strong = false;
        long w = G.ReadPtr(globalAddr);
        if (w == 0) return false;
        long holder = G.ReadPtr(w + O.PlayerPtr);
        long chr = holder == 0 ? 0 : G.ReadPtr(holder);
        if (chr == 0 || !LooksLikeChr(chr))
        {
            long dchr = G.ReadPtr(w + O.PlayerDirect);          // this game build may keep the player only at the direct offset
            if (dchr == 0 || !LooksLikeChr(dchr)) return false;
            chr = dchr;
        }
        int hp, mh;
        if (!Hp(chr, out hp, out mh) || mh <= 0 || mh > 200000 || hp < 0 || hp > mh + 1) return false;
        strong = G.ReadPtr(w + O.PlayerDirect) == chr;
        return true;
    }

    /// <summary>Starts (at most every 4 s, on a background thread) a search of the game's code for the right global.</summary>
    public void StartDiscovery()
    {
        if (discovering || discovered != 0 || (DateTime.UtcNow - lastDiscovery).TotalSeconds < 4) return;
        discovering = true;
        lastDiscovery = DateTime.UtcNow;
        System.Threading.Tasks.Task.Run(delegate
        {
            try
            {
                HashSet<long> targets = Aob.RipLoadTargets(G);
                long weak = 0, strongHit = 0;
                foreach (long t in targets)
                {
                    bool strong;
                    if (!ChainOk(t, out strong)) continue;
                    if (strong) { strongHit = t; break; }
                    if (weak == 0) weak = t;
                }
                long pick = strongHit != 0 ? strongHit : weak;
                if (pick != 0) { discovered = pick; DiscoveryNote = "found WorldChrMan by search at 0x" + pick.ToString("X") + (strongHit != 0 ? "" : " (weak match)"); }
                else DiscoveryNote = "search of " + targets.Count + " globals found no WorldChrMan yet (is the character loaded in the world?)";
            }
            catch (Exception e) { DiscoveryNote = "search failed: " + e.Message; }
            finally { discovering = false; }
        });
    }

    /// <summary>Writes everything that matters for a "not in the world" problem to a text file (module, patterns, every candidate).</summary>
    public void WriteReport(string path, List<string> sigReport)
    {
        try
        {
            List<string> o = new List<string>();
            o.Add("ERedits world-connection report  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            o.Add("game version " + G.Version + "   module base 0x" + G.Base.ToString("X") + "   size 0x" + G.Size.ToString("X") +
                  "   eldenring processes: " + System.Diagnostics.Process.GetProcessesByName("eldenring").Length);
            foreach (System.Diagnostics.Process pr in Game.Candidates())
                o.Add("process: " + Game.Describe(pr) + (G.Proc != null && pr.Id == G.Proc.Id ? "   <- attached" : ""));
            o.Add("offsets: PlayerPtr +" + O.PlayerPtr.ToString("X") + "  PlayerDirect +" + O.PlayerDirect.ToString("X") + "  Team +" + O.Team.ToString("X") +
                  "  Modules +" + O.Modules.ToString("X") + "  Hp +" + O.Hp.ToString("X"));
            o.Add("");
            foreach (string r in sigReport) o.Add(r);
            o.Add("");
            List<long> cands = new List<long>();
            if (s.WorldChrMan != 0) cands.Add(s.WorldChrMan);
            foreach (long c in s.WorldChrManAll) if (!cands.Contains(c)) cands.Add(c);
            if (discovered != 0 && !cands.Contains(discovered)) cands.Add(discovered);
            foreach (long c in cands)
            {
                long w = G.ReadPtr(c);
                long holder = w == 0 ? 0 : G.ReadPtr(w + O.PlayerPtr);
                long chr = holder == 0 ? 0 : G.ReadPtr(holder);
                long direct = w == 0 ? 0 : G.ReadPtr(w + O.PlayerDirect);
                bool strong; bool ok = ChainOk(c, out strong);
                o.Add(string.Format("candidate global 0x{0:X} (exe+0x{1:X}): raw value 0x{2:X}; +{3:X}->0x{4:X}->0x{5:X}; +{6:X}->0x{7:X}; chain {8}",
                    c, c - G.Base, G.ReadI64(c), O.PlayerPtr, holder, chr, O.PlayerDirect, direct, ok ? (strong ? "OK (strong)" : "OK") : "no"));
            }
            o.Add("");
            o.Add("search: " + (discovering ? "running" : DiscoveryNote));
            File.WriteAllLines(path, o);
        }
        catch (Exception) { }
    }

    /// <summary>One line that says which step of the player lookup fails (shown when the window says "not in the world").</summary>
    public string Diag()
    {
        long w = WorldChrMan;
        if (w == 0) return "WorldChrMan is empty (global 0x" + s.WorldChrMan.ToString("X") + ", " + s.WorldChrManAll.Count + " candidate(s)); " +
            (discovering ? "searching the game's code for the right pointer..." : DiscoveryNote);
        long holder = G.ReadPtr(w + O.PlayerPtr);
        long chr = holder == 0 ? 0 : G.ReadPtr(holder);
        long direct = G.ReadPtr(w + O.PlayerDirect);
        string t1 = chr == 0 ? "-" : (Team(chr).HasValue ? Team(chr).ToString() : "unreadable");
        int hp, mh;
        string h1 = chr != 0 && Hp(chr, out hp, out mh) ? hp + "/" + mh : "unreadable";
        return string.Format("WorldChrMan=0x{0:X}  +{1:X}->0x{2:X}->0x{3:X} (team {4}, hp {5})  +{6:X}->0x{7:X}",
            w, O.PlayerPtr, holder, chr, t1, h1, O.PlayerDirect, direct);
    }

    public long SpawnStruct
    {
        get { long w = WorldChrMan; return w == 0 ? 0 : G.ReadPtr(w + O.SpawnStruct); }
    }

    public long CharArray
    {
        get
        {
            long w = WorldChrMan; if (w == 0) return 0;
            long owner = G.ReadPtr(w + O.CharArrayHolder); if (owner == 0) return 0;
            return G.ReadPtr(owner + O.CharArray);
        }
    }

    /// <summary>Address of the global that holds the WorldChrMan pointer (what code caves read at run time).</summary>
    public long WorldChrManAddr
    {
        get { long v = WorldChrMan; return chosen != 0 ? chosen : s.WorldChrMan; }
    }

    public string PlayerSource = "";

    public long PlayerChr
    {
        get
        {
            long w = WorldChrMan; if (w == 0) return 0;
            long holder = G.ReadPtr(w + O.PlayerPtr);
            long chr = holder == 0 ? 0 : G.ReadPtr(holder);
            if (chr != 0 && LooksLikeChr(chr)) { PlayerSource = "WorldChrMan+0x" + O.PlayerPtr.ToString("X") + " -> ptr"; MarkGood(); return chr; }
            chr = G.ReadPtr(w + O.PlayerDirect);
            if (chr != 0 && LooksLikeChr(chr)) { PlayerSource = "WorldChrMan+0x" + O.PlayerDirect.ToString("X"); MarkGood(); return chr; }
            // The player was read correctly before, so a pointer that does not check out now is a character being loaded or
            // unloaded (teleport, grace, loading screen): report "nobody there yet" rather than write into half-built memory.
            if (everGood) return 0;
            // the script (summoner.lua) takes the pointer without checking it; do the same rather than refuse to work
            holder = G.ReadPtr(w + O.PlayerPtr);
            chr = holder == 0 ? 0 : G.ReadPtr(holder);
            if (chr != 0) { PlayerSource = "WorldChrMan+0x" + O.PlayerPtr.ToString("X") + " -> ptr (unverified)"; return chr; }
            chr = G.ReadPtr(w + O.PlayerDirect);
            if (chr != 0) { PlayerSource = "WorldChrMan+0x" + O.PlayerDirect.ToString("X") + " (unverified)"; return chr; }
            return 0;
        }
    }

    // ---------------------------------------------------------------- character helpers
    public int? Team(long chr) { byte? t = G.ReadU8(chr + O.Team); return t == null ? (int?)null : t.Value; }
    public bool SetTeam(long chr, int v) { return G.WriteU8(chr + O.Team, (byte)v); }
    public int? Handle(long chr) { return G.ReadI32(chr + O.Handle); }

    /// <summary>The data module that holds HP / FP / stamina (chrData).</summary>
    public long ChrData(long chr)
    {
        long mods = G.ReadPtr(chr + O.Modules);
        if (mods == 0) return 0;
        return G.ReadPtr(mods);
    }

    public bool Hp(long chr, out int hp, out int maxHp)
    {
        hp = 0; maxHp = 0;
        long data = ChrData(chr); if (data == 0) return false;
        int? a = G.ReadI32(data + O.Hp), b = G.ReadI32(data + O.MaxHp);
        if (a == null) return false;
        hp = a.Value; maxHp = b ?? 0;
        return true;
    }

    public bool LooksLikeChr(long chr)
    {
        if (chr == 0) return false;
        int? t = Team(chr);
        if (t == null || t.Value > O.MaxTeamValue) return false;
        int h, m;
        return Hp(chr, out h, out m);
    }

    // ---------------------------------------------------------------- positions
    bool PosAddrs(long chr, out long a, out long b)
    {
        a = 0; b = 0;
        long mods = G.ReadPtr(chr + O.Modules); if (mods == 0) return false;
        long phys = G.ReadPtr(mods + 0x68); if (phys == 0) return false;
        a = phys + 0x70;
        long p3 = G.ReadPtr(phys + 0xA8);
        if (p3 != 0) { long p4 = G.ReadPtr(p3 + 0x18); if (p4 != 0) b = p4 + 0x80; }
        return true;
    }

    public bool GetPos(long chr, out float x, out float y, out float z)
    {
        x = y = z = 0;
        long a, b;
        if (!PosAddrs(chr, out a, out b)) return false;
        float? fx = G.ReadF32(a), fy = G.ReadF32(a + 4), fz = G.ReadF32(a + 8);
        if (fx == null || fy == null || fz == null) return false;
        x = fx.Value; y = fy.Value; z = fz.Value;
        return !(float.IsNaN(x) || float.IsNaN(y) || float.IsNaN(z));
    }

    public bool SetPos(long chr, double x, double y, double z)
    {
        long a, b;
        if (!PosAddrs(chr, out a, out b)) return false;
        G.WriteF32(a, (float)x); G.WriteF32(a + 4, (float)y); G.WriteF32(a + 8, (float)z);
        if (b != 0) { G.WriteF32(b, (float)x); G.WriteF32(b + 4, (float)y); G.WriteF32(b + 8, (float)z); }
        return true;
    }

    public bool PlayerPos(out float x, out float y, out float z)
    {
        x = y = z = 0;
        long p = PlayerChr; if (p == 0) return false;
        return GetPos(p, out x, out y, out z);
    }

    // ---------------------------------------------------------------- the table's GetPtr_3 (called every step)
    public void Poll()
    {
        if (s.ChrSpawnFlag != 0)
        {
            byte? f = G.ReadU8(s.ChrSpawnFlag);
            if (f == null || f.Value != 0) return;           // the table stopped polling while this byte was set
        }
        long arr = CharArray;
        if (arr == 0) { spawnedChr = 0; return; }
        spawnedSlot = arr + (long)spawnedIdx * 0x10;
        spawnedChr = G.ReadPtr(spawnedSlot);
    }

    // ---------------------------------------------------------------- the table's "Spawn Debug Character" (CreateChr_) one-shot
    public bool Trigger()
    {
        long sp = SpawnStruct; if (sp == 0) return false;
        if (!G.WriteU8(sp + 0x44, 1)) return false;
        int edx = dbgCount;
        spawnedIdx = edx;
        byte? al = G.ReadU8(sp + 0x178);
        if (spawnedSlot != 0 && al != null)
            G.WriteU8(spawnedSlot + (long)edx * 0x10 + 0xB, al.Value);   // as in the table; harmless if it lands nowhere useful
        dbgCount++;
        return true;
    }

    // ---------------------------------------------------------------- writeJob() minus the custom-NPC part
    /// <summary>Writes the spawn request (name, rows, humanoid fields, position). Returns the expected position.</summary>
    public bool WriteSpawn(string id, int param, int think, int? init, int? entity, int? talk,
                           double dist, double ang, bool absolute, double ax, double ay, double az,
                           out double ex, out double ey, out double ez)
    {
        ex = ey = ez = 0;
        long sp = SpawnStruct; if (sp == 0) return false;
        List<byte> name = new List<byte>();
        foreach (char c in id) { name.Add((byte)c); name.Add(0); }
        name.Add(0); name.Add(0);
        G.Write(sp + 0x100, name.ToArray());
        G.WriteI32(sp + 0xF0, param);
        G.WriteI32(sp + 0xF4, think);
        if (Npcs.IsNine(param))
        {
            G.WriteI32(sp + 0xF8, entity ?? 0);
            G.WriteI32(sp + 0xFC, talk ?? 0);
            G.WriteI32(sp + 0x17C, init ?? ((param / 1000) % 100000));
            G.WriteU8(sp + 0x178, 1);
            G.WriteI32(sp + 0x180, 5);
        }
        else
        {
            G.WriteU8(sp + 0x178, 0);
            G.WriteI32(sp + 0x180, 0);
        }
        float x, y, z;
        if (!PlayerPos(out x, out y, out z)) return false;
        double px = x + dist * Math.Cos(ang), py = y + 0.3, pz = z + dist * Math.Sin(ang);
        if (absolute) { px = ax; py = ay; pz = az; }
        G.WriteF32(sp + 0xB0, (float)px);
        G.WriteF32(sp + 0xB4, (float)py);
        G.WriteF32(sp + 0xB8, (float)pz);
        ex = px; ey = py; ez = pz;
        return true;
    }

    // ---------------------------------------------------------------- findSpawned()
    bool NearExpected(long chr, double ex, double ey, double ez)
    {
        float x, y, z;
        if (!GetPos(chr, out x, out y, out z)) return false;
        double dx = x - ex, dz = z - ez;
        return (dx * dx + dz * dz) < 64.0 && Math.Abs(y - ey) < 30.0;
    }

    public long FindSpawned(double ex, double ey, double ez, Func<long, bool> isClaimed)
    {
        long me = PlayerChr;
        List<long> cands = new List<long>();
        if (spawnedChr != 0) cands.Add(spawnedChr);
        long arr = CharArray;
        if (arr != 0)
            for (int i = 0; i < 64; i++)
            {
                long p = G.ReadPtr(arr + i * 0x10L);
                if (p != 0) cands.Add(p);
            }
        foreach (long c in cands)
        {
            if (c == me || isClaimed(c) || !LooksLikeChr(c)) continue;
            int h, m;
            if (!Hp(c, out h, out m) || h <= 0) continue;
            if (NearExpected(c, ex, ey, ez)) return c;
        }
        return 0;
    }
}
