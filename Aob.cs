using System.Runtime.InteropServices;

namespace ERNPCedits;

/// <summary>Byte-pattern scanner over the executable pages of eldenring.exe. Accepts Cheat Engine style patterns
/// ("48 8B ?? ?? 05", "xx" and "????" groups are wildcards), so the table's signatures work unchanged.</summary>
internal static class Aob
{
    public static bool Parse(string s, out byte[] pat, out bool[] mask)
    {
        List<byte> p = new List<byte>();
        List<bool> m = new List<bool>();
        string[] toks = s.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string tok in toks)
        {
            bool allWild = true;
            foreach (char c in tok)
                if (c != '?' && c != 'x' && c != 'X' && c != '*') { allWild = false; break; }
            if (allWild)
            {
                int n = (tok.Length + 1) / 2;
                for (int i = 0; i < n; i++) { p.Add(0); m.Add(false); }
                continue;
            }
            if (tok.Length % 2 != 0) { pat = null; mask = null; return false; }
            for (int i = 0; i < tok.Length; i += 2)
            {
                string h = tok.Substring(i, 2);
                if (h == "??" || h == "xx" || h == "XX") { p.Add(0); m.Add(false); }
                else
                {
                    byte v;
                    if (!byte.TryParse(h, System.Globalization.NumberStyles.HexNumber, null, out v)) { pat = null; mask = null; return false; }
                    p.Add(v); m.Add(true);
                }
            }
        }
        pat = p.ToArray();
        mask = m.ToArray();
        return pat.Length > 0;
    }

    /// <summary>All matches (up to max) inside the main module's executable pages.</summary>
    public static List<long> Scan(Game g, string pattern, int max = 4, bool execOnly = true)
    {
        List<long> hits = new List<long>();
        byte[] pat; bool[] mask;
        if (!Parse(pattern, out pat, out mask)) return hits;

        long addr = g.Base;
        long end = g.Base + g.Size;
        UIntPtr mbiLen = (UIntPtr)(uint)Marshal.SizeOf<Native.MBI>();
        while (addr < end && hits.Count < max)
        {
            Native.MBI mbi;
            if (Native.VirtualQueryEx(g.Handle, (IntPtr)addr, out mbi, mbiLen) == UIntPtr.Zero) break;
            long rb = (long)mbi.BaseAddress;
            long next = rb + (long)mbi.RegionSize;
            bool exec = mbi.State == Native.MEM_COMMIT && (mbi.Protect & 0x100) == 0 && (mbi.Protect & 0x01) == 0 &&
                        (!execOnly || (mbi.Protect & 0xF0) != 0);
            if (exec) ScanRegion(g, Math.Max(rb, g.Base), Math.Min(next, end), pat, mask, hits, max);
            if (next <= addr) break;
            addr = next;
        }
        return hits;
    }

    /// <summary>Every global address that some "mov r64,[rip+disp32]" in the main module's code loads from (deduplicated).
    /// Used to find a game pointer when its signature no longer matches this game build.</summary>
    public static HashSet<long> RipLoadTargets(Game g)
    {
        HashSet<long> res = new HashSet<long>();
        long addr = g.Base, end = g.Base + g.Size;
        UIntPtr mbiLen = (UIntPtr)(uint)Marshal.SizeOf<Native.MBI>();
        byte[] buf = new byte[Chunk];
        while (addr < end)
        {
            Native.MBI mbi;
            if (Native.VirtualQueryEx(g.Handle, (IntPtr)addr, out mbi, mbiLen) == UIntPtr.Zero) break;
            long rb = (long)mbi.BaseAddress;
            long next = rb + (long)mbi.RegionSize;
            bool exec = mbi.State == Native.MEM_COMMIT && (mbi.Protect & 0x100) == 0 && (mbi.Protect & 0x01) == 0;
            if (exec)
            {
                long pos = Math.Max(rb, g.Base), stop = Math.Min(next, end);
                while (pos < stop)
                {
                    int len = (int)Math.Min((long)Chunk, stop - pos);
                    if (g.ReadInto(pos, buf, len))
                    {
                        for (int i = 0; i + 7 <= len; i++)
                        {
                            byte rex = buf[i];
                            if ((rex != 0x48 && rex != 0x4C) || buf[i + 1] != 0x8B) continue;
                            if ((buf[i + 2] & 0xC7) != 0x05) continue;          // mod=00, r/m=101 -> [rip+disp32]
                            long t = pos + i + 7 + BitConverter.ToInt32(buf, i + 3);
                            if (t >= g.Base && t < end) res.Add(t);
                        }
                    }
                    if (pos + len >= stop) break;
                    pos += len - 7;
                }
            }
            if (next <= addr) break;
            addr = next;
        }
        return res;
    }

    const int Chunk = 8 * 1024 * 1024;

    static void ScanRegion(Game g, long start, long stop, byte[] pat, bool[] mask, List<long> hits, int max)
    {
        long pos = start;
        while (pos < stop && hits.Count < max)
        {
            int len = (int)Math.Min((long)Chunk, stop - pos);
            byte[] buf = g.Read(pos, len);
            if (buf != null) Search(buf, pos, pat, mask, hits, max);
            if (pos + len >= stop) break;
            pos += len - (pat.Length - 1);
        }
    }

    static void Search(byte[] buf, long bufAddr, byte[] pat, bool[] mask, List<long> hits, int max)
    {
        int plen = pat.Length;
        int first = 0;
        while (first < plen && !mask[first]) first++;
        if (first == plen) return;                 // all-wildcard pattern: refuse
        byte fb = pat[first];
        int last = buf.Length - plen;
        for (int i = 0; i <= last; i++)
        {
            if (buf[i + first] != fb) continue;
            bool ok = true;
            for (int j = 0; j < plen; j++)
                if (mask[j] && buf[i + j] != pat[j]) { ok = false; break; }
            if (ok)
            {
                hits.Add(bufAddr + i);
                if (hits.Count >= max) return;
            }
        }
    }

    /// <summary>All matches (up to max) of a literal byte string in the process's writable memory
    /// (what Cheat Engine's AOBScan covers by default). Used to find the game's name texts.</summary>
    public static List<long> ScanWritable(Game g, byte[] needle, int max)
    {
        List<long> hits = new List<long>();
        if (needle == null || needle.Length == 0) return hits;
        ReadOnlySpan<byte> nd = needle;
        byte[] buf = new byte[16 * 1024 * 1024];
        long addr = 0x10000;
        long end = 0x7FFFFFFF0000L;
        UIntPtr mbiLen = (UIntPtr)(uint)Marshal.SizeOf<Native.MBI>();
        while (addr < end && hits.Count < max)
        {
            Native.MBI mbi;
            if (Native.VirtualQueryEx(g.Handle, (IntPtr)addr, out mbi, mbiLen) == UIntPtr.Zero) break;
            long rb = (long)mbi.BaseAddress;
            long size = (long)mbi.RegionSize;
            if (size <= 0) break;
            long next = rb + size;
            bool writable = mbi.State == Native.MEM_COMMIT && (mbi.Protect & 0x100) == 0
                            && ((mbi.Protect & 0x04) != 0 || (mbi.Protect & 0x40) != 0);
            if (writable)
            {
                long pos = rb;
                while (pos < next && hits.Count < max)
                {
                    int len = (int)Math.Min((long)buf.Length, next - pos);
                    if (g.ReadInto(pos, buf, len))
                    {
                        ReadOnlySpan<byte> hay = new ReadOnlySpan<byte>(buf, 0, len);
                        int off = 0;
                        while (off <= len - needle.Length && hits.Count < max)
                        {
                            int idx = hay.Slice(off).IndexOf(nd);
                            if (idx < 0) break;
                            hits.Add(pos + off + idx);
                            off += idx + 1;
                        }
                    }
                    if (pos + len >= next) break;
                    pos += len - (needle.Length - 1);
                }
            }
            if (next <= addr) break;
            addr = next;
        }
        return hits;
    }
}
