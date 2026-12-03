using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ERNPCedits;

/// <summary>An attached eldenring.exe: raw memory access plus the Lua-style helpers the script used (rp, readInteger ...).</summary>
internal sealed class Game : IDisposable
{
    public Process Proc;
    public IntPtr Handle;
    public long Base;
    public long Size;
    public string Version = "?";

    /// <summary>Every running eldenring.exe, best candidate first (has a window, then the biggest working set).
    /// A second eldenring process (a stuck copy, a launcher helper) must not be mistaken for the game.</summary>
    public static List<Process> Candidates()
    {
        List<Process> l = new List<Process>(Process.GetProcessesByName("eldenring"));
        l.RemoveAll(delegate (Process p) { try { return p.HasExited; } catch { return true; } });
        l.Sort(delegate (Process x, Process y) { return Score(y).CompareTo(Score(x)); });
        return l;
    }

    static long Score(Process p)
    {
        long s = 0;
        try { if (p.MainWindowHandle != IntPtr.Zero) s += 1L << 50; } catch { }
        try { s += p.WorkingSet64; } catch { }
        return s;
    }

    public static string Describe(Process p)
    {
        string title = "", ws = "?", st = "?";
        try { title = p.MainWindowTitle; } catch { }
        try { ws = (p.WorkingSet64 / (1024 * 1024)).ToString() + " MB"; } catch { }
        try { st = p.StartTime.ToString("HH:mm:ss"); } catch { }
        return "pid " + p.Id + "  window \"" + title + "\"  working set " + ws + "  started " + st;
    }

    /// <summary>Opens one specific eldenring.exe process.</summary>
    public static Game Open(Process p)
    {
        IntPtr h = Native.OpenProcess(Native.ACCESS, false, p.Id);
        if (h == IntPtr.Zero)
            throw new InvalidOperationException("OpenProcess failed (error " + Marshal.GetLastWin32Error() +
                "). Run Summoner as administrator, and make sure the game is not running with EasyAntiCheat.");
        ProcessModule m = p.MainModule;
        Game g = new Game();
        g.Proc = p;
        g.Handle = h;
        g.Base = (long)m.BaseAddress;
        g.Size = m.ModuleMemorySize;
        try { g.Version = m.FileVersionInfo.FileVersion ?? "?"; } catch { }
        return g;
    }

    /// <summary>Attaches to preferPid if it is still running, otherwise to the best eldenring.exe.</summary>
    public static Game Attach(int preferPid = 0)
    {
        List<Process> ps = Candidates();
        if (ps.Count == 0) return null;
        Process pick = ps[0];
        if (preferPid != 0) foreach (Process p in ps) if (p.Id == preferPid) { pick = p; break; }
        return Open(pick);
    }

    public bool Alive { get { try { return !Proc.HasExited; } catch { return false; } } }

    public void Dispose()
    {
        if (Handle != IntPtr.Zero) { Native.CloseHandle(Handle); Handle = IntPtr.Zero; }
    }

    // ---- raw ----
    public byte[] Read(long addr, int n)
    {
        if (addr <= 0 || n <= 0) return null;
        byte[] b = new byte[n];
        UIntPtr got;
        if (!Native.ReadProcessMemory(Handle, (IntPtr)addr, b, (UIntPtr)(uint)n, out got)) return null;
        if ((long)(ulong)got != n) return null;
        return b;
    }

    public bool Write(long addr, byte[] data)
    {
        if (addr <= 0 || data == null || data.Length == 0) return false;
        UIntPtr put;
        return Native.WriteProcessMemory(Handle, (IntPtr)addr, data, (UIntPtr)(uint)data.Length, out put);
    }

    /// <summary>Write into code pages (changes protection for the duration of the write).</summary>
    public bool WriteCode(long addr, byte[] data)
    {
        uint old;
        UIntPtr len = (UIntPtr)(uint)data.Length;
        Native.VirtualProtectEx(Handle, (IntPtr)addr, len, Native.PAGE_EXECUTE_READWRITE, out old);
        bool ok = Write(addr, data);
        uint tmp;
        Native.VirtualProtectEx(Handle, (IntPtr)addr, len, old, out tmp);
        Native.FlushInstructionCache(Handle, (IntPtr)addr, len);
        return ok;
    }

    /// <summary>Read into a caller-owned buffer (no allocation); used by the big memory scans.</summary>
    public bool ReadInto(long addr, byte[] buf, int n)
    {
        if (addr <= 0 || n <= 0 || n > buf.Length) return false;
        UIntPtr got;
        if (!Native.ReadProcessMemory(Handle, (IntPtr)addr, buf, (UIntPtr)(uint)n, out got)) return false;
        return (long)(ulong)got == n;
    }

    public byte[] ReadBytes(long addr, int n) { return Read(addr, n); }
    public bool WriteBytes(long addr, byte[] data) { return Write(addr, data); }

    // ---- typed ----
    public byte? ReadU8(long a) { byte[] b = Read(a, 1); return b == null ? (byte?)null : b[0]; }
    public int? ReadI32(long a) { byte[] b = Read(a, 4); return b == null ? (int?)null : BitConverter.ToInt32(b, 0); }
    public ushort? ReadU16(long a) { byte[] b = Read(a, 2); return b == null ? (ushort?)null : BitConverter.ToUInt16(b, 0); }
    public float? ReadF32(long a) { byte[] b = Read(a, 4); return b == null ? (float?)null : BitConverter.ToSingle(b, 0); }
    public long ReadI64(long a) { byte[] b = Read(a, 8); return b == null ? 0 : BitConverter.ToInt64(b, 0); }

    /// <summary>Like the script's rp(): a readable, non-null pointer or 0.</summary>
    public long ReadPtr(long a)
    {
        if (a <= 0) return 0;
        long v = ReadI64(a);
        return (v > 0x10000 && v < 0x7FFFFFFFFFFFL) ? v : 0;
    }

    public short? ReadI16(long a) { byte[] b = Read(a, 2); return b == null ? (short?)null : BitConverter.ToInt16(b, 0); }
    public bool WriteI16(long a, short v) { return Write(a, BitConverter.GetBytes(v)); }
    public bool WriteU8(long a, byte v) { return Write(a, new byte[] { v }); }
    public bool WriteI32(long a, int v) { return Write(a, BitConverter.GetBytes(v)); }
    public bool WriteF32(long a, float v) { return Write(a, BitConverter.GetBytes(v)); }

    public string ReadWide(long a, int maxChars)
    {
        byte[] b = Read(a, maxChars * 2);
        if (b == null) return null;
        int n = 0;
        while (n + 1 < b.Length && (b[n] != 0 || b[n + 1] != 0)) n += 2;
        return Encoding.Unicode.GetString(b, 0, n);
    }

    /// <summary>Reserve+commit RWX memory within +-1.8 GB of a target so rel32 jumps reach it.</summary>
    public long AllocNear(long target, int size)
    {
        long baseHi = Base + Size;
        for (long k = 0; k < 0x7000; k++)
        {
            long cand = baseHi + k * 0x10000;
            if (Math.Abs(cand - target) > 0x70000000L) break;
            IntPtr r = Native.VirtualAllocEx(Handle, (IntPtr)cand, (UIntPtr)(uint)size,
                Native.MEM_COMMIT | Native.MEM_RESERVE, Native.PAGE_EXECUTE_READWRITE);
            if (r != IntPtr.Zero) return (long)r;
        }
        for (long k = 1; k < 0x7000; k++)
        {
            long cand = Base - k * 0x10000;
            if (cand <= 0x10000 || Math.Abs(cand - target) > 0x70000000L) break;
            IntPtr r = Native.VirtualAllocEx(Handle, (IntPtr)cand, (UIntPtr)(uint)size,
                Native.MEM_COMMIT | Native.MEM_RESERVE, Native.PAGE_EXECUTE_READWRITE);
            if (r != IntPtr.Zero) return (long)r;
        }
        return 0;
    }

    public void Free(long addr)
    {
        if (addr != 0) Native.VirtualFreeEx(Handle, (IntPtr)addr, UIntPtr.Zero, Native.MEM_RELEASE);
    }
}
