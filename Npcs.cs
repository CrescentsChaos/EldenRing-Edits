using System.Text.RegularExpressions;

namespace ERNPCedits;

/// <summary>"hp": 3, "fp": 2, "stamina": 2, "poise": 5 from npc.json.</summary>
internal sealed class Mult
{
    public double? Hp, Fp, Sp, Poise;
    public bool Any { get { return Hp.HasValue || Fp.HasValue || Sp.HasValue || Poise.HasValue; } }
}

/// <summary>npc.json "anim": ids to play when a spawn looks stuck, optionally the "stuck" ids and a delay.</summary>
internal sealed class AnimSpec
{
    public List<int> List = new List<int>();
    public HashSet<int> Stuck;                    // null = detect "stuck" by the character not moving
    public double Delay = 2;                      // seconds (K.ANIM_DELAY)
}

internal sealed class Phase2
{
    public bool None;                             // "phase2": false / 0  = never chain this boss
    public Phase2 Next;                           // the phase after this one ("phase3" inside it, or top-level phase3 / phase4 / "phases")
    public int Param;
    public int? Think;
    public int? ChrNum;
    public Mult Mult;
    public AnimSpec Anim;
    public List<NpcEntry> With;
    public int? Init, Entity, Talk;
}

/// <summary>One summonable character: an npc.json entry, a built-in chr, a typed cNNNN:param or a custom build.</summary>
internal sealed class NpcEntry
{
    public string Name;
    public int Param;
    public int Think;
    public int? ChrNum;
    public int? Init, Entity, Talk;
    public Mult Mult;
    public AnimSpec Anim;
    public Phase2 Phase2;
    public List<NpcEntry> With;
    public string Src;                            // "json" / "table" / null (typed)
    public string Label;                          // text shown in the character list
    public Build Custom;                          // set for custom NPC builds

    public NpcEntry Clone() { return (NpcEntry)MemberwiseClone(); }
}

/// <summary>Everything about reading npc.json (same formats as summoner.lua / Boss Brawl).</summary>
internal static class Npcs
{
    public static bool IsNine(int param) { return param >= 100000000; }
    /// <summary>Characters that must never be summoned (they crash the game). Read from blocked.json, nothing is hard-coded.</summary>
    public static readonly HashSet<int> Blocked = new HashSet<int>();
    public static bool IsBlocked(int? chr) { return chr.HasValue && Blocked.Contains(chr.Value); }

    /// <summary>blocked.json: [2070] or { "chr": [2070, "c2071"] } (looked for in each folder, first one found wins).</summary>
    public static int LoadBlocked(List<string> dirs)
    {
        foreach (string d in dirs)
        {
            if (string.IsNullOrEmpty(d)) continue;
            string p = Path.Combine(d, "blocked.json");
            if (!File.Exists(p)) continue;
            try
            {
                object obj = Json.Parse(File.ReadAllText(p));
                List<object> arr = obj as List<object>;
                if (arr == null && Json.IsObj(obj)) arr = Json.First(obj, "chr", "blocked") as List<object>;
                Blocked.Clear();
                if (arr != null)
                    foreach (object x in arr)
                    {
                        int? n = ToChr(x);
                        if (n.HasValue) Blocked.Add(n.Value);
                    }
                return Blocked.Count;
            }
            catch (Exception) { }
        }
        return 0;
    }
    public static string ChrStr(int n) { return "c" + n.ToString("D4"); }

    // ------------------------------------------------------------------ animations
    /// <summary>AN.animId: 20010, "20010", "a000_020010".</summary>
    public static int? AnimId(object v)
    {
        if (v is double) return (int)Math.Floor((double)v);
        string s = v as string;
        if (s != null)
        {
            Match m = Regex.Match(s, @"(\d+)\s*$");
            if (m.Success)
            {
                double d;
                if (double.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float,
                                    System.Globalization.CultureInfo.InvariantCulture, out d)) return (int)Math.Floor(d);
            }
        }
        return null;
    }

    static List<int> AnimIds(object x)
    {
        List<int> outList = new List<int>();
        List<object> arr = x as List<object>;
        if (arr == null)
        {
            if (Json.IsObj(x)) return outList;
            int? one = AnimId(x);
            if (one.HasValue) outList.Add(one.Value);
        }
        else
        {
            foreach (object v in arr) { int? n = AnimId(v); if (n.HasValue) outList.Add(n.Value); }
        }
        return outList;
    }

    /// <summary>AN.readAnim: "anim": [ids]  or  { "stuck": [ids], "play": [ids], "delay": seconds }</summary>
    public static AnimSpec ReadAnim(object t)
    {
        if (!Json.IsObj(t)) return null;
        object raw = null;
        foreach (string k in new string[] { "anim", "anims", "animation", "animations" })
        {
            object v = Json.Get(t, k);
            if (v != null) { raw = v; break; }
        }
        if (raw == null) return null;
        List<int> list;
        object stuckRaw;
        double? delay;
        List<object> rawArr = raw as List<object>;
        if (Json.IsObj(raw) || (rawArr != null && rawArr.Count == 0))            // object form
        {
            list = AnimIds(Json.First(raw, "play", "list", "ids", "anim"));
            stuckRaw = Json.First(raw, "stuck", "stuckAnims");
            delay = Json.Num(Json.Get(raw, "delay"));
        }
        else
        {
            list = AnimIds(raw);
            stuckRaw = Json.First(t, "stuck", "stuckAnims");
            delay = Json.Num(Json.Get(t, "animDelay"));
        }
        HashSet<int> stuck = null;
        if (stuckRaw != null)
        {
            List<int> sl = AnimIds(stuckRaw);
            if (sl.Count > 0) { stuck = new HashSet<int>(); foreach (int n in sl) stuck.Add(n); }
        }
        if (list.Count == 0 && stuck == null) return null;
        AnimSpec a = new AnimSpec();
        a.List = list;
        a.Stuck = stuck;
        a.Delay = (delay.HasValue && delay.Value >= 0) ? delay.Value : 2;
        return a;
    }

    // ------------------------------------------------------------------ multipliers / chr / nine-digit fields
    public static Mult ReadMult(object t)
    {
        if (!Json.IsTable(t)) return null;
        object src = t;
        object m = Json.Get(t, "mult");
        if (Json.IsTable(m)) src = m;
        else
        {
            m = Json.Get(t, "multipliers");
            if (Json.IsTable(m)) src = m;
        }
        Func<string[], double?> num = delegate (string[] keys)
        {
            foreach (string k in keys)
            {
                double? n = Json.Num(Json.Get(src, k));
                if (!n.HasValue && !object.ReferenceEquals(src, t)) n = Json.Num(Json.Get(t, k));
                if (n.HasValue && n.Value > 0) return n;
            }
            return null;
        };
        Mult r = new Mult();
        r.Hp = num(new string[] { "hp", "health", "hpMult", "hp_mult" });
        r.Fp = num(new string[] { "fp", "fpMult", "fp_mult" });
        r.Sp = num(new string[] { "stamina", "sp", "staminaMult", "stamina_mult" });
        r.Poise = num(new string[] { "poise", "poiseMult", "poise_mult" });
        return r.Any ? r : null;
    }

    public static int? ToChr(object c)
    {
        if (c == null) return null;
        string s = Json.Text(c);
        if (s == null) return null;
        s = Regex.Replace(s.Trim(), "^[cC]", "");
        double d;
        if (double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d))
            return (int)Math.Floor(d);
        return null;
    }

    static void ReadNine(object t, out int? init, out int? entity, out int? talk)
    {
        init = entity = talk = null;
        if (!Json.IsTable(t)) return;
        init = FirstInt(t, "init", "charaInit", "chara", "initId");
        entity = FirstInt(t, "entity", "event", "eventEntityId");
        talk = FirstInt(t, "talk", "talkId");
    }

    static int? FirstInt(object t, params string[] keys)
    {
        foreach (string k in keys)
        {
            int? v = Json.Int(Json.Get(t, k));
            if (v.HasValue) return v;
        }
        return null;
    }

    // ------------------------------------------------------------------ entries
    /// <summary>One phase: [param, think, chr] or { "param": .., "think": .., "chr": .., "hp": .., "phase3": { .. } }.</summary>
    static Phase2 ReadPhaseObj(string name, object raw, int n)
    {
        if (!Json.IsTable(raw)) return null;
        object pe = Json.IsArr(raw) ? Json.At(raw, 1) : Json.First(raw, "param");
        if (Json.IsObj(raw) && pe == null) pe = Json.At(raw, 1);
        double? pp = Json.Num(pe);
        if (!pp.HasValue) return null;
        Phase2 p = new Phase2();
        p.Param = (int)Math.Floor(pp.Value);
        object te = Json.IsArr(raw) ? Json.At(raw, 2) : Json.First(raw, "think");
        object ce = Json.IsArr(raw) ? Json.At(raw, 3) : Json.First(raw, "chr");
        p.Think = Json.Int(te);
        p.ChrNum = ToChr(ce);
        p.Mult = ReadMult(raw);
        p.Anim = ReadAnim(raw);
        p.With = ReadWith(name, raw);
        ReadNine(raw, out p.Init, out p.Entity, out p.Talk);
        if (Json.IsObj(raw))
        {
            object nx = Json.Get(raw, "phase" + (n + 1));
            if (Json.IsTable(nx)) p.Next = ReadPhaseObj(name, nx, n + 1);
        }
        return p;
    }

    /// <summary>entryFromValue: the value of one npc.json entry ([param, think, chr, phase2] or an object).</summary>
    public static NpcEntry EntryFromValue(string name, object v)
    {
        Phase2 ph2 = null;
        Mult mult = null;
        object paramEl, thinkEl = null, chrEl = null;
        if (Json.IsTable(v))
        {
            mult = ReadMult(v);
            object p2 = Json.Get(v, "phase2");
            if (p2 is bool && !(bool)p2) ph2 = new Phase2 { None = true };
            object raw = null;
            if (p2 != null && !(p2 is bool)) raw = p2;
            else if (!(p2 is bool)) raw = Json.At(v, 4);
            if (Json.IsTable(raw))
            {
                Phase2 built = ReadPhaseObj(name, raw, 2);
                if (built != null) ph2 = built;
            }
            else if (raw != null)
            {
                double? d = Json.Num(raw);
                if (d.HasValue) ph2 = d.Value == 0 ? new Phase2 { None = true } : new Phase2 { Param = (int)Math.Floor(d.Value) };
            }
            if (Json.IsObj(v))
            {
                // "phases": [ phase 2, phase 3, ... ]
                List<object> plist = Json.Get(v, "phases") as List<object>;
                if (plist != null && plist.Count > 0 && ph2 == null)
                {
                    Phase2 head = null, t = null;
                    for (int i = 0; i < plist.Count; i++)
                    {
                        Phase2 np = ReadPhaseObj(name, plist[i], i + 2);
                        if (np == null) continue;
                        if (head == null) head = np; else t.Next = np;
                        t = np;
                        while (t.Next != null) t = t.Next;
                    }
                    ph2 = head;
                }
                // top-level "phase3", "phase4", ... (phase 3 can also sit inside the phase 2 object)
                if (ph2 != null && !ph2.None)
                {
                    Phase2 tail = ph2;
                    while (tail.Next != null) tail = tail.Next;
                    for (int n = 3; n <= 9; n++)
                    {
                        object nx = Json.Get(v, "phase" + n);
                        if (!Json.IsTable(nx)) continue;
                        Phase2 np = ReadPhaseObj(name, nx, n);
                        if (np == null) continue;
                        tail.Next = np;
                        while (tail.Next != null) tail = tail.Next;
                    }
                }
            }
            if (Json.At(v, 1) != null)
            {
                paramEl = Json.At(v, 1); thinkEl = Json.At(v, 2); chrEl = Json.At(v, 3);
            }
            else
            {
                paramEl = Json.First(v, "param", "npc", "id");
                thinkEl = Json.First(v, "think", "ai");
                chrEl = Json.Get(v, "chr");
            }
        }
        else paramEl = v;

        int? param = Json.Int(paramEl);
        if (!param.HasValue) return null;
        int? think = Json.Int(thinkEl);
        NpcEntry e = new NpcEntry();
        e.Name = name;
        e.Param = param.Value;
        e.Think = think ?? param.Value;
        e.ChrNum = ToChr(chrEl);              // may be null: the entry still loads, it just needs a chr before it can spawn
        e.Phase2 = ph2;
        e.Mult = mult;
        if (Json.IsTable(v))
        {
            e.Anim = ReadAnim(v);
            e.With = ReadWith(name, v);
            ReadNine(v, out e.Init, out e.Entity, out e.Talk);
        }
        return e;
    }

    /// <summary>AN.readWith: "with": [ { "name": .., "param": .., "think": .., "chr": "c5410", "anim": .. }, ... ] (or one object)</summary>
    public static List<NpcEntry> ReadWith(string owner, object raw)
    {
        if (!Json.IsTable(raw)) return null;
        object src = Json.First(raw, "with", "companions", "companion", "extra");
        if (!Json.IsTable(src)) return null;
        List<object> items = new List<object>();
        List<object> arr = src as List<object>;
        if (arr != null) items.AddRange(arr);
        else if (Json.First(src, "param", "npc", "id") != null) items.Add(src);
        List<NpcEntry> outList = new List<NpcEntry>();
        for (int i = 0; i < items.Count; i++)
        {
            object item = items[i];
            if (!Json.IsObj(item)) continue;
            object nm = Json.First(item, "name");
            string name = nm != null ? Json.Text(nm) : (owner + " companion " + (i + 1));
            NpcEntry e = EntryFromValue(name, item);
            if (e != null && !IsBlocked(e.ChrNum))
            {
                e.With = null; e.Phase2 = null;                // companions do not chain further
                outList.Add(e);
            }
        }
        return outList.Count > 0 ? outList : null;
    }

    /// <summary>loadNpcFile: a DICTIONARY { "Name": [param, think, chr] } or a LIST of objects / arrays.</summary>
    public static List<NpcEntry> LoadFile(string path, out int skipped, out int noChr, out string error)
    {
        skipped = 0; noChr = 0; error = null;
        string text;
        try { text = File.ReadAllText(path); }
        catch (Exception) { error = "could not open the file"; return null; }
        object obj;
        try { obj = Json.Parse(text); }
        catch (Exception e) { error = "JSON error: " + e.Message; return null; }
        if (!Json.IsTable(obj)) { error = "the top level must be an object { \"Name\": [id, think] }"; return null; }
        List<NpcEntry> db = new List<NpcEntry>();
        int sk = 0, nc = 0;
        Action<string, object> addEntry = delegate (string name, object v)
        {
            NpcEntry e = name != null ? EntryFromValue(name, v) : null;
            if (e != null && !IsBlocked(e.ChrNum))
            {
                db.Add(e);
                if (!e.ChrNum.HasValue) nc++;
            }
            else sk++;
        };
        List<object> list = obj as List<object>;
        if (list != null && list.Count > 0)
        {
            foreach (object item in list)
            {
                object nm = Json.IsObj(item) ? (Json.First(item, "name") ?? Json.First(item, "Name")) : null;
                if (nm != null) { addEntry(Json.Text(nm), item); continue; }
                List<object> ia = item as List<object>;
                if (ia != null && ia.Count > 0 && ia[0] is string && !Json.Num(ia[0]).HasValue)
                {
                    List<object> rest = new List<object>();
                    for (int i = 1; i < ia.Count; i++) rest.Add(ia[i]);
                    addEntry((string)ia[0], rest);
                }
                else sk++;
            }
        }
        else
        {
            Dictionary<string, object> dict = obj as Dictionary<string, object>;
            if (dict != null) foreach (KeyValuePair<string, object> kv in dict) addEntry(kv.Key, kv.Value);
        }
        db.Sort(delegate (NpcEntry a, NpcEntry b) { return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase); });
        skipped = sk; noChr = nc;
        return db;
    }
}
