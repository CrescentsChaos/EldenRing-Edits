using System.Globalization;

namespace ERNPCedits;

/// <summary>Writes a StatProfile into the game.
///   * Param stats go into the summon's NpcParam row right before it spawns (backed up, put back by RestoreAll).
///   * Attack power / poise damage go into a borrowed SpEffectParam row that is attached to a free spEffectID slot of that NpcParam row.
///   * Live stats (HP, poise, stance, status build-up ...) are written into the character itself right after it appears and
///     re-asserted for a few seconds, because the game recomputes some of them right after a spawn.</summary>
internal sealed class StatApplier
{
    readonly Engine E;
    Game G { get { return E.G; } }

    static readonly int[] FxSlots = BuildSlots();
    static int[] BuildSlots()
    {
        List<int> l = new List<int>();
        for (int o = 0x4C; o <= 0x68; o += 4) l.Add(o);          // spEffectID0..7
        for (int o = 0x178; o <= 0x194; o += 4) l.Add(o);        // spEffectID8..15
        for (int o = 0x1E8; o <= 0x224; o += 4) l.Add(o);        // spEffectID16..31
        return l.ToArray();
    }

    static readonly int[] OneRate = new int[]
    {
        0x10, 0x14, 0x18, 0x1C, 0x20, 0x24, 0x28, 0x2C, 0x30, 0x34, 0x38, 0x3C, 0x40, 0x44, 0x48, 0x4C, 0x50, 0x54,
        0x68, 0x6C, 0x70, 0x74, 0x1D0, 0x1D4, 0x1DC, 0x1E0, 0x334
    };
    static readonly int[] ZeroInt = new int[] { 0x58, 0x5C, 0x60, 0x64, 0x78, 0x7C, 0x80, 0x84, 0xA0, 0xB4 };
    static readonly int[] NoneId = new int[] { 0x98, 0x124, 0x128, 0x12C, 0x170 };

    readonly Dictionary<int, KeyValuePair<long, byte[]>> npcBackups = new Dictionary<int, KeyValuePair<long, byte[]>>();
    readonly Dictionary<int, KeyValuePair<long, byte[]>> effBackups = new Dictionary<int, KeyValuePair<long, byte[]>>();
    readonly Dictionary<int, int> effOfParam = new Dictionary<int, int>();
    List<int> effPool;
    byte[] effTemplate;
    int effSize, effNext;

    public StatApplier(Engine e) { E = e; }

    static int ClampInt(double v, int lo, int hi)
    {
        double r = Math.Floor(v + 0.5);
        if (r < lo) r = lo;
        if (r > hi) r = hi;
        return (int)r;
    }

    // ---------------------------------------------------------------- NpcParam
    bool NpcRow(int param, out long addr, out int size, out string err)
    {
        addr = 0; size = 0; err = null;
        Dictionary<int, long> rows = E.Prm.Rows(6);
        if (rows == null || !rows.TryGetValue(param, out addr)) { err = "NpcParam row " + param + " was not found"; return false; }
        size = E.Prm.RowSize(E.Prm.TableBase(6));
        if (size < 0x2D8 || size > 0x600) { err = "unexpected NpcParam row size " + size; return false; }
        return true;
    }

    /// <summary>Writes the param stats of `p` into NpcParam row `param`. Returns null, or a short note when something was not applied.</summary>
    public string ApplyNpc(int param, StatProfile p)
    {
        if (p == null || !p.Any) return null;
        long a; int size; string err;
        if (!NpcRow(param, out a, out size, out err)) return "Stats: " + err + " - not applied.";
        if (!npcBackups.ContainsKey(param))
        {
            byte[] raw = G.Read(a, size);
            if (raw == null) return "Stats: could not read NpcParam row " + param + " - not applied.";
            npcBackups[param] = new KeyValuePair<long, byte[]>(a, raw);
        }
        foreach (StatDef d in StatLib.All)
        {
            double v;
            if (!p.V.TryGetValue(d.Label, out v)) continue;
            switch (d.Kind)
            {
                case SK.NpcF32: G.WriteF32(a + d.Off, (float)v); break;
                case SK.NpcI32: G.WriteI32(a + d.Off, ClampInt(v, int.MinValue, int.MaxValue)); break;
                case SK.NpcI16: G.WriteI16(a + d.Off, (short)ClampInt(v, 0, 32767)); break;
                case SK.NpcU8: G.WriteU8(a + d.Off, (byte)ClampInt(v, 0, 255)); break;
                case SK.NpcBit:
                    {
                        byte? b = G.ReadU8(a + d.Off);
                        if (b.HasValue)
                        {
                            int nb = v >= 0.5 ? (b.Value | (1 << d.Bit)) : (b.Value & ~(1 << d.Bit));
                            G.WriteU8(a + d.Off, (byte)nb);
                        }
                        break;
                    }
                case SK.NegPct: G.WriteF32(a + d.Off, (float)(1.0 - v / 100.0)); break;
                case SK.Parts: foreach (int o in d.Offs) G.WriteF32(a + o, (float)v); break;
            }
        }
        return ApplyEffects(a, param, p);
    }

    // ---------------------------------------------------------------- attack power (SpEffect)
    static bool IsNeutral(byte[] raw)
    {
        foreach (int o in OneRate)
        {
            if (o + 4 > raw.Length) return false;
            if (Math.Abs(BitConverter.ToSingle(raw, o) - 1f) > 0.0001f) return false;
        }
        foreach (int o in ZeroInt) if (BitConverter.ToInt32(raw, o) != 0) return false;
        foreach (int o in NoneId) if (BitConverter.ToInt32(raw, o) > 0) return false;
        return true;
    }

    HashSet<int> UsedEffectIds()
    {
        HashSet<int> used = new HashSet<int>();
        Dictionary<int, long> rows = E.Prm.Rows(6);
        if (rows == null) return used;
        int[][] blocks = new int[][] { new int[] { 0x4C, 32 }, new int[] { 0x178, 32 }, new int[] { 0x1E8, 64 } };
        foreach (long a in rows.Values)
            foreach (int[] bl in blocks)
            {
                byte[] b = G.Read(a + bl[0], bl[1]);
                if (b == null) continue;
                for (int i = 0; i + 4 <= b.Length; i += 4) used.Add(BitConverter.ToInt32(b, i));
            }
        return used;
    }

    bool EnsureEffectPool()
    {
        if (effPool != null) return effPool.Count > 0 && effTemplate != null;
        effPool = new List<int>();
        try
        {
            Dictionary<int, long> rows = E.Prm.Rows(15);                // SpEffectParam
            if (rows == null) return false;
            int size = E.Prm.RowSize(E.Prm.TableBase(15));
            if (size < 0x388 || size > 0x600) return false;
            List<int> ids = new List<int>(rows.Keys);
            ids.Sort();
            foreach (int id in ids)
            {
                byte[] raw = G.Read(rows[id], size);
                if (raw != null && IsNeutral(raw)) { effTemplate = raw; break; }
            }
            if (effTemplate == null) return false;
            effSize = size;
            HashSet<int> used = UsedEffectIds();
            for (int i = ids.Count - 1; i >= 0 && effPool.Count < 12; i--)
                if (ids[i] > 0 && !used.Contains(ids[i])) effPool.Add(ids[i]);
        }
        catch (Exception) { }
        return effPool.Count > 0 && effTemplate != null;
    }

    string ApplyEffects(long npcRow, int param, StatProfile p)
    {
        double? all = p.Get("Attack Power (all types)");
        double? phys = p.Get("Physical Attack Power"), mag = p.Get("Magic Attack Power"), fire = p.Get("Fire Attack Power"),
                thun = p.Get("Lightning Attack Power"), dark = p.Get("Holy Attack Power"), sa = p.Get("Poise Damage");
        bool any = all.HasValue || phys.HasValue || mag.HasValue || fire.HasValue || thun.HasValue || dark.HasValue || sa.HasValue;
        int id;
        bool has = effOfParam.TryGetValue(param, out id);
        if (!any && !has) return null;
        if (!EnsureEffectPool())
            return any ? "Stats: attack power / poise damage could not be applied (no spare SpEffect row found); the other stats were." : null;
        Dictionary<int, long> rows = E.Prm.Rows(15);
        if (!has)
        {
            id = effPool[effNext % effPool.Count];
            effNext++;
            effOfParam[param] = id;
        }
        long ea;
        if (rows == null || !rows.TryGetValue(id, out ea)) return "Stats: the spare SpEffect row disappeared - attack power not applied.";
        if (!effBackups.ContainsKey(id))
        {
            byte[] old = G.Read(ea, effSize);
            if (old != null) effBackups[id] = new KeyValuePair<long, byte[]>(ea, old);
        }
        byte[] b = (byte[])effTemplate.Clone();
        Action<int, double> setF = delegate (int off, double v) { Array.Copy(BitConverter.GetBytes((float)v), 0, b, off, 4); };
        setF(0x8, -1);                                            // effectEndurance: never runs out
        setF(0x48, phys ?? all ?? 1); setF(0x4C, mag ?? all ?? 1); setF(0x50, fire ?? all ?? 1);
        setF(0x54, thun ?? all ?? 1); setF(0x1E0, dark ?? all ?? 1);
        setF(0x334, sa ?? 1);
        b[0x15F] = (byte)(b[0x15F] | 0x3F);                       // may be applied to self / friend / enemy / player / AI / live
        G.Write(ea, b);
        // attach it to a free spEffectID slot of the NPC
        int free = -1;
        foreach (int off in FxSlots)
        {
            int? cur = G.ReadI32(npcRow + off);
            if (!cur.HasValue) continue;
            if (cur.Value == id) return null;                     // already attached
            if (free < 0 && cur.Value <= 0) free = off;
        }
        if (free < 0) return "Stats: this NPC has no free SpEffect slot - attack power not applied.";
        G.WriteI32(npcRow + free, id);
        return null;
    }

    // ---------------------------------------------------------------- live character
    static readonly Dictionary<string, int> ResOff = new Dictionary<string, int>
    {
        { "res.poison", 0x2C }, { "res.rot", 0x30 }, { "res.bleed", 0x34 }, { "res.blight", 0x38 },
        { "res.frost", 0x3C }, { "res.sleep", 0x40 }, { "res.madness", 0x44 }
    };

    public void ApplyLive(Fighter f, bool first)
    {
        StatProfile p = f.Stats;
        if (p == null || !p.Any) return;
        long d = E.W.ChrData(f.Chr);
        if (d == 0) return;
        long mods = G.ReadPtr(f.Chr + E.O.Modules);
        if (mods == 0) return;
        foreach (StatDef def in StatLib.All)
        {
            if (def.Live == null) continue;
            double v;
            if (!p.V.TryGetValue(def.Label, out v)) continue;
            switch (def.Live)
            {
                case "maxhp":
                    {
                        int nh = ClampInt(v, 1, 2000000000);
                        int? oldMax = G.ReadI32(d + E.O.MaxHp);
                        double ratio = (oldMax.HasValue && oldMax.Value > 0) ? (double)nh / oldMax.Value : 1.0;
                        G.WriteI32(d + E.O.MaxHp, nh);
                        foreach (int off in new int[] { 0x140, 0x144 })            // the game's other max-HP fields: same factor, not overwritten
                        {
                            int? b = G.ReadI32(d + off);
                            if (b.HasValue && b.Value > 0) G.WriteI32(d + off, ClampInt(b.Value * ratio, 1, 2000000000));
                        }
                        f.HpTarget = nh; f.HpFix = Engine.HP_ENFORCE_TICKS; f.HpApplied = 1;
                        if (first && !p.V.ContainsKey("HP")) G.WriteI32(d + E.O.Hp, nh);
                        break;
                    }
                case "hp":
                    if (first)
                    {
                        int? mx = G.ReadI32(d + E.O.MaxHp);
                        int nv = ClampInt(v, 1, 2000000000);
                        if (mx.HasValue && mx.Value > 0 && nv > mx.Value) nv = mx.Value;
                        G.WriteI32(d + E.O.Hp, nv);
                    }
                    break;
                case "maxfp":
                    {
                        int nv = ClampInt(v, 0, 2000000000);
                        G.WriteI32(d + E.O.MaxFp, nv); G.WriteI32(d + 0x150, nv);
                        if (first) G.WriteI32(d + E.O.Fp, nv);
                        break;
                    }
                case "maxsp":
                    {
                        int nv = ClampInt(v, 0, 2000000000);
                        G.WriteI32(d + E.O.MaxSp, nv); G.WriteI32(d + 0x15C, nv);
                        if (first) G.WriteI32(d + E.O.Sp, nv);
                        break;
                    }
                case "poise":
                case "poisedelay":
                    {
                        long pm = G.ReadPtr(mods + 0x48);                      // toughness module
                        if (pm == 0) break;
                        if (def.Live == "poise") { G.WriteF32(pm + 0x10, (float)v); G.WriteF32(pm + 0x14, (float)v); }
                        else G.WriteF32(pm + 0x20, (float)v);
                        break;
                    }
                case "stance":
                    {
                        long sm = G.ReadPtr(mods + E.O.SuperArmor);            // super-armor (stance) module
                        if (sm == 0) break;
                        G.WriteF32(sm + E.O.Poise, (float)v); G.WriteF32(sm + E.O.MaxPoise, (float)v);
                        break;
                    }
                default:
                    {
                        int ro;
                        if (!ResOff.TryGetValue(def.Live, out ro)) break;
                        long rm = G.ReadPtr(mods + 0x20);                      // status build-up module
                        if (rm == 0) break;
                        G.WriteI32(rm + ro, ClampInt(v, 0, 2000000000));
                        break;
                    }
            }
        }
    }

    /// <summary>Gives `p` to a character that is already in the world: param stats now (shared with every summon of the same
    /// NPC), live stats right away.</summary>
    public string ApplyToFighter(Fighter f, StatProfile p)
    {
        f.Stats = p.Copy();
        SummonJob j = f.Cur ?? f.Job;
        string note = (j != null && j.Param != 0) ? ApplyNpc(j.Param, f.Stats) : null;
        f.StatsFix = Engine.HPFIX_TICKS;
        ApplyLive(f, true);
        return note;
    }

    // ---------------------------------------------------------------- read what a character has now
    double? ReadParam(StatDef d, long row)
    {
        switch (d.Kind)
        {
            case SK.NpcF32: { float? v = G.ReadF32(row + d.Off); return v.HasValue ? (double?)v.Value : null; }
            case SK.NpcI32: { int? v = G.ReadI32(row + d.Off); return v.HasValue ? (double?)v.Value : null; }
            case SK.NpcI16: { short? v = G.ReadI16(row + d.Off); return v.HasValue ? (double?)v.Value : null; }
            case SK.NpcU8: { byte? v = G.ReadU8(row + d.Off); return v.HasValue ? (double?)v.Value : null; }
            case SK.NpcBit: { byte? v = G.ReadU8(row + d.Off); return v.HasValue ? (double?)(((v.Value >> d.Bit) & 1) != 0 ? 1 : 0) : null; }
            case SK.NegPct: { float? v = G.ReadF32(row + d.Off); return v.HasValue ? (double?)((1.0 - v.Value) * 100.0) : null; }
            case SK.Parts: { float? v = G.ReadF32(row + d.Offs[0]); return v.HasValue ? (double?)v.Value : null; }
        }
        return null;
    }

    double? ReadLive(StatDef d, long chrData, long mods)
    {
        switch (d.Live)
        {
            case "hp": { int? v = G.ReadI32(chrData + E.O.Hp); return v.HasValue ? (double?)v.Value : null; }
            case "maxhp": { int? v = G.ReadI32(chrData + E.O.MaxHp); return v.HasValue ? (double?)v.Value : null; }
            case "maxfp": { int? v = G.ReadI32(chrData + E.O.MaxFp); return v.HasValue ? (double?)v.Value : null; }
            case "maxsp": { int? v = G.ReadI32(chrData + E.O.MaxSp); return v.HasValue ? (double?)v.Value : null; }
            case "poise": case "poisedelay":
                {
                    long pm = G.ReadPtr(mods + 0x48);
                    if (pm == 0) return null;
                    float? v = G.ReadF32(pm + (d.Live == "poise" ? 0x14 : 0x20));
                    return v.HasValue ? (double?)v.Value : null;
                }
            case "stance":
                {
                    long sm = G.ReadPtr(mods + E.O.SuperArmor);
                    if (sm == 0) return null;
                    float? v = G.ReadF32(sm + E.O.MaxPoise);
                    return v.HasValue ? (double?)v.Value : null;
                }
        }
        int ro;
        if (d.Live != null && ResOff.TryGetValue(d.Live, out ro))
        {
            long rm = G.ReadPtr(mods + 0x20);
            if (rm == 0) return null;
            int? v = G.ReadI32(rm + ro);
            return v.HasValue ? (double?)v.Value : null;
        }
        return null;
    }

    /// <summary>The stats this character has right now (live values from the character, the rest from its NpcParam row).
    /// Attack power is not readable and is left out.</summary>
    public StatProfile ReadCurrent(Fighter f)
    {
        StatProfile r = new StatProfile();
        long d = E.W.ChrData(f.Chr);
        long mods = G.ReadPtr(f.Chr + E.O.Modules);
        SummonJob j = f.Cur ?? f.Job;
        long row = 0; int size; string err;
        if (j != null) NpcRow(j.Param, out row, out size, out err);
        foreach (StatDef def in StatLib.All)
        {
            double? v = null;
            if (def.Live != null && d != 0 && mods != 0) v = ReadLive(def, d, mods);
            if (!v.HasValue && row != 0 && def.Kind != SK.None && def.Kind != SK.Eff) v = ReadParam(def, row);
            if (v.HasValue && !double.IsNaN(v.Value)) r.V[def.Label] = Math.Round(v.Value, def.Dec);
        }
        return r;
    }

    // ---------------------------------------------------------------- put everything back
    public int RestoreAll()
    {
        int n = 0;
        foreach (KeyValuePair<int, KeyValuePair<long, byte[]>> kv in npcBackups)
            if (G.Write(kv.Value.Key, kv.Value.Value)) n++;
        foreach (KeyValuePair<int, KeyValuePair<long, byte[]>> kv in effBackups)
            if (G.Write(kv.Value.Key, kv.Value.Value)) n++;
        npcBackups.Clear(); effBackups.Clear(); effOfParam.Clear();
        return n;
    }
}
