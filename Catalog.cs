using System.Globalization;
using System.Text.RegularExpressions;

namespace ERNPCedits;

internal sealed class BatchEntry
{
    public NpcEntry T;
    public string Mode;
    public int Count = 1;
    public double? Hp;
}

/// <summary>Who can be summoned: npc.json entries merged with the built-in list (the table's "Enemy to Spawn" dropdown plus
/// summoner.lua's own list), and the script's text resolver (resolveText) and batch parser (parseBatch).</summary>
internal sealed class Catalog
{
    public List<NpcEntry> NpcDb = new List<NpcEntry>();       // sorted npc.json entries (npcDb)
    public List<NpcEntry> Items = new List<NpcEntry>();       // S.catalog

    static readonly Dictionary<string, string> ModeKeys = new Dictionary<string, string>
    {
        { "a", "ally" }, { "ally", "ally" }, { "friend", "ally" },
        { "e", "enemy" }, { "enemy", "enemy" }, { "hostile", "enemy" },
        { "i", "indep" }, { "ind", "indep" }, { "indep", "indep" }, { "independent", "indep" }, { "neutral", "indep" }
    };

    public static string ModeOf(string key)
    {
        string m;
        return key != null && ModeKeys.TryGetValue(key.ToLowerInvariant(), out m) ? m : null;
    }

    public static string ModeName(string mode)
    {
        if (mode == "ally") return "Ally";
        if (mode == "enemy") return "Enemy";
        if (mode == "indep") return "Independent";
        return mode;
    }

    /// <summary>buildCatalog</summary>
    public void Build()
    {
        List<NpcEntry> list = new List<NpcEntry>();
        HashSet<string> seen = new HashSet<string>();
        Action<NpcEntry> add = delegate (NpcEntry t)
        {
            string key = t.Param + "/" + (t.ChrNum.HasValue ? t.ChrNum.Value : -1);
            if (seen.Add(key)) list.Add(t);
        };
        foreach (NpcEntry e in NpcDb)
        {
            if (!e.ChrNum.HasValue) e.ChrNum = Npcs.IsNine(e.Param) ? 0 : e.Param / 10000;
            if (!Npcs.IsBlocked(e.ChrNum)) { e.Src = "json"; add(e); }
        }
        foreach (object[] d in BuiltinChrs.List)
        {
            int n = (int)d[0];
            if (n == 0 || Npcs.IsBlocked(n)) continue;
            NpcEntry t = new NpcEntry();
            t.Name = (string)d[1]; t.Param = n * 10000; t.Think = n * 10000; t.ChrNum = n; t.Src = "table";
            add(t);
        }
        list.Sort(delegate (NpcEntry a, NpcEntry b) { return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase); });
        Items = list;
    }

    /// <summary>findInCatalog: exact name, or a part of a name that matches exactly one character.</summary>
    public NpcEntry Find(string text, out string err)
    {
        err = null;
        string key = text.Trim().ToLowerInvariant();
        if (key == "") return null;
        NpcEntry hit = null;
        int n = 0;
        foreach (NpcEntry t in Items)
        {
            string nm = t.Name.ToLowerInvariant();
            if (nm == key) return t;
            if (nm.Contains(key)) { hit = t; n++; }
        }
        if (n == 1) return hit;
        if (n > 1) err = "'" + text + "' matches several characters, be more specific";
        return null;
    }

    /// <summary>resolveText: a name, cNNNN, cNNNN:param[=think], or a bare param number[=think].</summary>
    public NpcEntry Resolve(string text, out string err)
    {
        err = null;
        text = text.Trim();
        if (text == "") { err = "nothing typed"; return null; }
        string lower = text.ToLowerInvariant();
        Match m = Regex.Match(lower, @"^c(\d+):(\d+)=?(\d*)$");
        if (m.Success)
        {
            int chr = ParseInt(m.Groups[1].Value), npc = ParseInt(m.Groups[2].Value);
            if (Npcs.IsBlocked(chr)) { err = "c" + m.Groups[1].Value + " crashes the game"; return null; }
            NpcEntry r = new NpcEntry();
            r.Name = Npcs.ChrStr(chr); r.Param = npc; r.ChrNum = chr;
            r.Think = m.Groups[3].Value != "" ? ParseInt(m.Groups[3].Value) : npc;
            return r;
        }
        m = Regex.Match(lower, @"^c(\d+)$");
        if (m.Success)
        {
            int chr = ParseInt(m.Groups[1].Value);
            if (Npcs.IsBlocked(chr)) { err = "c" + m.Groups[1].Value + " crashes the game"; return null; }
            foreach (NpcEntry t in Items) if (t.ChrNum.HasValue && t.ChrNum.Value == chr) return t;
            NpcEntry r = new NpcEntry();
            r.Name = Npcs.ChrStr(chr); r.Param = chr * 10000; r.Think = chr * 10000; r.ChrNum = chr;
            return r;
        }
        m = Regex.Match(lower, @"^(\d+)=?(\d*)$");
        if (m.Success)
        {
            int npc = ParseInt(m.Groups[1].Value);
            foreach (NpcEntry e in NpcDb)
            {
                if (e.Param != npc) continue;
                NpcEntry c = e.Clone();
                if (m.Groups[2].Value != "") c.Think = ParseInt(m.Groups[2].Value);
                return c;
            }
            int chrNum = Npcs.IsNine(npc) ? 0 : npc / 10000;
            if (Npcs.IsBlocked(chrNum)) { err = "that character crashes the game"; return null; }
            string nm = "NPC " + m.Groups[1].Value;
            foreach (NpcEntry t in Items)
                if (t.ChrNum.HasValue && t.ChrNum.Value == chrNum && t.Src == "table") { nm = t.Name + " #" + m.Groups[1].Value; break; }
            NpcEntry r = new NpcEntry();
            r.Name = nm; r.Param = npc; r.ChrNum = chrNum;
            r.Think = m.Groups[2].Value != "" ? ParseInt(m.Groups[2].Value) : npc;
            return r;
        }
        string e2;
        NpcEntry f = Find(text, out e2);
        if (f != null) return f;
        err = e2 ?? ("unknown character '" + text + "'");
        return null;
    }

    static int ParseInt(string s)
    {
        long v;
        if (!long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return 0;
        if (v > int.MaxValue) return int.MaxValue;
        return (int)v;
    }

    /// <summary>parseBatch: one summon per line  "ally: Blaidd x2", "enemy: Malenia *3", "indep: c4760:47600000"; # starts a comment.</summary>
    public List<BatchEntry> ParseBatch(string text, out List<string> bad)
    {
        List<BatchEntry> list = new List<BatchEntry>();
        bad = new List<string>();
        string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        foreach (string raw in lines)
        {
            int hash = raw.IndexOf('#');
            string line = (hash >= 0 ? raw.Substring(0, hash) : raw).Trim();
            if (line == "") continue;
            Match km = Regex.Match(line, @"^([A-Za-z]+)\s*:\s*(.+)$");
            string mode = km.Success ? ModeOf(km.Groups[1].Value) : null;
            if (mode == null)
            {
                bad.Add("'" + line + "' (start the line with ally: / enemy: / indep:)");
                continue;
            }
            string rest = km.Groups[2].Value.Trim();
            int count = 1;
            double? hpm = null;
            bool changed = true;
            while (changed)
            {
                changed = false;
                Match r1 = Regex.Match(rest, @"^(.*?)\s+[xX](\d+)$");
                if (r1.Success)
                {
                    rest = r1.Groups[1].Value.Trim();
                    count = ParseInt(r1.Groups[2].Value);
                    changed = true;
                }
                Match r2 = Regex.Match(rest, @"^(.*?)\s*\*\s*([\d\.]+)$");
                if (r2.Success)
                {
                    rest = r2.Groups[1].Value.Trim();
                    double d;
                    hpm = double.TryParse(r2.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? (double?)d : null;
                    changed = true;
                }
            }
            string err;
            NpcEntry t = Resolve(rest, out err);
            if (t != null) list.Add(new BatchEntry { T = t, Mode = mode, Count = count, Hp = hpm });
            else bad.Add(err ?? ("unknown '" + rest + "'"));
        }
        return list;
    }
}
