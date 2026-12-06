namespace ERNPCedits;

/// <summary>The table's GetParamTable / LoadParamTable / GetParamStructSize, ported 1:1.
/// Index 0 = EquipParamWeapon, 6 = NpcParam, 9 = NpcThinkParam, 23 = CharaInitParam, 154 = EquipParamGem
/// (the same indices summoner.lua uses).</summary>
internal sealed class ParamTables
{
    readonly Game g;
    readonly long paramPtrAddr;

    public ParamTables(Game g, long paramPtrAddr)
    {
        this.g = g;
        this.paramPtrAddr = paramPtrAddr;
    }

    long ParamBase { get { return g.ReadI64(paramPtrAddr); } }

    public bool Ok { get { return ParamBase > 0x10000; } }

    /// <summary>Address of a param table's data block (0 if it is not loaded).</summary>
    public long GetTable(int index, out string name)
    {
        name = null;
        long pb = ParamBase;
        if (pb <= 0x10000) return 0;
        long hdr = g.ReadPtr(pb + index * 72L + 0x88);
        if (hdr == 0) return 0;
        long a = g.ReadPtr(hdr + 0x80);
        if (a == 0) return 0;
        long tbl = g.ReadPtr(a + 0x80);
        if (tbl == 0) return 0;
        if (index == 10) name = "BulletParam";
        else if (index == 14) name = "MagicParam";
        else
        {
            long np = g.ReadPtr(hdr + 24);
            name = np == 0 ? null : g.ReadWide(np, 64);
        }
        return tbl;
    }

    public long TableBase(int index)
    {
        string n;
        return GetTable(index, out n);
    }

    /// <summary>row id -> address of that row's data</summary>
    public Dictionary<int, long> LoadRows(long tableBase)
    {
        Dictionary<int, long> rows = new Dictionary<int, long>();
        if (tableBase == 0) return rows;
        ushort? n = g.ReadU16(tableBase + 10);
        if (n == null || n.Value == 0) return rows;
        byte[] raw = g.Read(tableBase + 64, n.Value * 24);
        if (raw == null) return rows;
        for (int i = 0; i < n.Value; i++)
        {
            int id = BitConverter.ToInt32(raw, i * 24);
            int off = BitConverter.ToInt32(raw, i * 24 + 8);
            rows[id] = tableBase + off;
        }
        return rows;
    }

    readonly Dictionary<int, Dictionary<int, long>> cache = new Dictionary<int, Dictionary<int, long>>();

    /// <summary>Rows of a param table by index; null if the table is not loaded yet. Cached (like the table's
    /// ParamCacheV4) unless fresh = true, which re-reads the live table.</summary>
    public Dictionary<int, long> Rows(int index, bool fresh)
    {
        Dictionary<int, long> r;
        if (!fresh && cache.TryGetValue(index, out r) && r.Count > 0) return r;
        long t = TableBase(index);
        if (t == 0) return null;
        r = LoadRows(t);
        if (r.Count == 0) return null;
        if (!fresh) cache[index] = r;
        return r;
    }

    public Dictionary<int, long> Rows(int index) { return Rows(index, false); }

    public void ClearCache() { cache.Clear(); }

    /// <summary>GetParamStructSize: bytes per row of a table (0 if unreadable).</summary>
    public int RowSize(long tableBase)
    {
        int? a = g.ReadI32(tableBase + 0x48 + 24);
        int? b = g.ReadI32(tableBase + 0x48);
        return (a == null || b == null) ? 0 : a.Value - b.Value;
    }
}
