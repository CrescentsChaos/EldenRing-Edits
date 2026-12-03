namespace ERNPCedits;

/// <summary>The table's "Targeted Enemy" hook (LastLockOnTarget): a 5-byte jmp at the lock-on accessor to a code cave
/// that stores the locked-on character pointer, then runs the two original instructions and jumps back.
/// Same bytes and same layout as the table's auto-assembler script, including its leftover-hook cleanup.</summary>
internal sealed class LockOnHook
{
    const string Orig = "48 8B 48 08 49 89 8D B0 06 00 00 49 8B CE E8";
    const string Tail = "89 8D B0 06 00 00 49 8B CE E8";
    static readonly byte[] Original5 = new byte[] { 0x48, 0x8B, 0x48, 0x08, 0x49 };

    readonly Game g;
    long site;
    long cave;

    public LockOnHook(Game g) { this.g = g; }

    public bool Installed { get { return cave != 0; } }

    /// <summary>Locked-on character pointer (0 = none yet). Same meaning as the script's lockedChr().</summary>
    public long Target { get { return cave == 0 ? 0 : g.ReadPtr(cave); } }

    /// <summary>Restores a hook that a previous session (or the cheat table) left behind.</summary>
    public bool CleanLeftover()
    {
        if (Aob.Scan(g, Orig, 1).Count > 0) return false;
        List<long> t = Aob.Scan(g, Tail, 1);
        if (t.Count == 0) return false;
        long hookAddr = t[0] - 5;
        byte? first = g.ReadU8(hookAddr);
        if (first == null || first.Value != 0xE9) return false;
        return g.WriteCode(hookAddr, Original5);
    }

    public string Install()
    {
        if (cave != 0) return null;
        CleanLeftover();
        List<long> hits = Aob.Scan(g, Orig, 2);
        if (hits.Count == 0) return "Lock-on signature not found (game build differs from the table's pattern).";
        site = hits[0];
        long c = g.AllocNear(site, 4096);
        if (c == 0) return "Could not allocate memory near eldenring.exe for the hook.";

        // cave layout: +0x00 qword LastLockOnTarget, +0x10 code
        List<byte> code = new List<byte>();
        code.AddRange(new byte[] { 0x48, 0x89, 0x05 });                       // mov [rip-0x17],rax  -> cave+0
        code.AddRange(BitConverter.GetBytes(-0x17));
        code.AddRange(new byte[] { 0x48, 0x8B, 0x48, 0x08 });                 // mov rcx,[rax+08]
        code.AddRange(new byte[] { 0x49, 0x89, 0x8D, 0xB0, 0x06, 0x00, 0x00 }); // mov [r13+6B0],rcx
        long jmpAt = c + 0x10 + code.Count;
        long back = site + 0xB;
        long relBack = back - (jmpAt + 5);
        if (relBack > int.MaxValue || relBack < int.MinValue) { g.Free(c); return "Hook cave is out of jump range."; }
        code.Add(0xE9);
        code.AddRange(BitConverter.GetBytes((int)relBack));

        byte[] blob = new byte[0x10 + code.Count];
        Array.Copy(code.ToArray(), 0, blob, 0x10, code.Count);
        if (!g.Write(c, blob)) { g.Free(c); return "Writing the hook cave failed."; }

        long rel = (c + 0x10) - (site + 5);
        if (rel > int.MaxValue || rel < int.MinValue) { g.Free(c); return "Hook site is out of jump range."; }
        byte[] jmp = new byte[5];
        jmp[0] = 0xE9;
        Array.Copy(BitConverter.GetBytes((int)rel), 0, jmp, 1, 4);
        if (!g.WriteCode(site, jmp)) { g.Free(c); return "Patching the lock-on site failed."; }
        cave = c;
        return null;
    }

    public void Uninstall()
    {
        if (cave == 0) return;
        g.WriteCode(site, Original5);
        Thread.Sleep(80);                     // let any thread currently inside the cave leave it
        g.Free(cave);
        cave = 0;
    }
}
