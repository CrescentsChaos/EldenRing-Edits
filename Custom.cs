using System.Globalization;
using System.Text;

namespace ERNPCedits;

/// <summary>Remembers the npc.json path and the custom NPC folder between runs (ERedits.cfg next to the exe;
/// an old summoner.cfg is still read once so nothing is lost); replaces the script's getSettings("Summoner").</summary>
internal static class Settings
{
    static readonly string FileName = Path.Combine(AppDir(), "ERedits.cfg");
    static readonly string OldFileName = Path.Combine(AppDir(), "summoner.cfg");
    static Dictionary<string, string> map;

    public static string AppDir()
    {
        string exe = Environment.ProcessPath;
        string d = string.IsNullOrEmpty(exe) ? AppContext.BaseDirectory : Path.GetDirectoryName(exe);
        return string.IsNullOrEmpty(d) ? AppContext.BaseDirectory : d;
    }

    static void Load()
    {
        if (map != null) return;
        map = new Dictionary<string, string>();
        try
        {
            string src = File.Exists(FileName) ? FileName : (File.Exists(OldFileName) ? OldFileName : null);
            if (src != null)
                foreach (string line in File.ReadAllLines(src))
                {
                    int i = line.IndexOf('=');
                    if (i > 0) map[line.Substring(0, i).Trim()] = line.Substring(i + 1).Trim();
                }
        }
        catch (Exception) { }
    }

    public static string Get(string key)
    {
        Load();
        string v;
        return map.TryGetValue(key, out v) ? v : null;
    }

    public static void Set(string key, string value)
    {
        Load();
        map[key] = value ?? "";
        try
        {
            List<string> lines = new List<string>();
            foreach (KeyValuePair<string, string> kv in map) lines.Add(kv.Key + "=" + kv.Value);
            File.WriteAllLines(FileName, lines);
        }
        catch (Exception) { }
    }
}

internal sealed class SlotDef
{
    public string G, K, Label, Kind, Part;
    public int Off;
    public int Cnt;                       // offset of the item count byte (0 = none)
}

/// <summary>One custom NPC build (CN.newBuild). Slots are indexed like CustomNpc.SL.</summary>
internal sealed class Build
{
    public string Name = "My NPC";
    public string Ai = CustomNpc.DEFAULT_AI;
    public int? Npc, Think, Level, Team;
    public double? Scale;                           // size multiplier (model + hitbox); null = normal size
    public double Hp = 1;
    public Dictionary<string, int> Stats = new Dictionary<string, int>();
    public Dictionary<int, int> S = new Dictionary<int, int>();       // slot -> id
    public Dictionary<int, int> C = new Dictionary<int, int>();       // slot -> item count
    public Dictionary<int, int> A = new Dictionary<int, int>();       // hand slot -> Ash of War id
    public Dictionary<string, int> Face = new Dictionary<string, int>();   // FaceParam field (game name, see LookDefs) -> byte (0-255); a missing field keeps the base face's value
    public int? FaceBase;                                             // FaceParam row to start from (null = the AI profile's own face)

    public Build Copy()
    {
        Build n = new Build();
        n.Name = Name; n.Ai = Ai; n.Npc = Npc; n.Think = Think; n.Level = Level; n.Hp = Hp; n.Team = Team; n.Scale = Scale;
        foreach (KeyValuePair<string, int> kv in Stats) n.Stats[kv.Key] = kv.Value;
        foreach (KeyValuePair<int, int> kv in S) n.S[kv.Key] = kv.Value;
        foreach (KeyValuePair<int, int> kv in C) n.C[kv.Key] = kv.Value;
        foreach (KeyValuePair<int, int> kv in A) n.A[kv.Key] = kv.Value;
        foreach (KeyValuePair<string, int> kv in Face) n.Face[kv.Key] = kv.Value;
        n.FaceBase = FaceBase;
        return n;
    }
}

internal sealed class PickEntry
{
    public int Id;
    public string Name, LName, Slot;
    public short? Wt;
    public int Src;
    public int? Beh;                    // unique_ash_of_war.json "weaponID": the weapon whose behaviorVariationId the skill needs (0 = leave the weapon's own)
    public HashSet<string> Skills = new HashSet<string>();
}

internal sealed class PickCat
{
    public List<PickEntry> List = new List<PickEntry>();
    public Dictionary<int, string> By = new Dictionary<int, string>();
}

internal sealed class Profile
{
    public string Name, Role;
    public int Param;
    public int? Think;
}

internal sealed class AiEntry
{
    public string Kind, Name, Label;
    public int Param;
    public int? Think;
}

internal sealed class NpcSlotDef
{
    public int Id;
    public string Text;
}

internal sealed class AshLayout
{
    public int Arts;
    public bool Detected;
    public int Hits, Rows;
}

/// <summary>Port of summoner.lua's CN: the custom NPC builder's data (builds, pick lists, AI profiles) and the code that writes a
/// build into the game (CharaInitParam / NpcParam rows, name text, Ash of War).</summary>
internal sealed partial class CustomNpc
{
    public const string DEFAULT_AI = "Patches";
    public const int UNIQ = 1000000000;                 // UNIQ + art id (older saved builds)
    public const int UNIQW = 1500000000;                // UNIQW + weapon id from unique_ash_of_war.json (art is read from that weapon at apply time)
    const int ART_OFF = 0x198;
    const int OFF_LEVEL = 0xC0;
    const int PARAM_INDEX = 23;
    int[] SLOTS = new int[0];                                                   // spare CharaInitParam rows (custom_slots.json)

    public static readonly Dictionary<string, string> FILES = new Dictionary<string, string>
    {
        { "weapons", "weapons.json" }, { "shields", "shields.json" }, { "armors", "armors.json" }, { "spells", "spells.json" },
        { "incantations", "incantations.json" }, { "items", "items.json" }, { "talismans", "talismans.json" },
        { "ashes", "ashes_of_war.json" }, { "profiles", "ai_profiles.json" }, { "builds", "custom_npc.json" },
        { "uniques", "unique_ash_of_war.json" }
    };
    public static readonly string[] CATS = new string[] { "weapons", "shields", "armors", "spells", "incantations", "items", "talismans", "ashes", "uniques" };

    public static readonly string[][] STATS = new string[][]
    {
        new string[] { "vigor", "Vig", "194" }, new string[] { "mind", "Mnd", "195" }, new string[] { "endurance", "End", "196" },
        new string[] { "strength", "Str", "197" }, new string[] { "dexterity", "Dex", "198" }, new string[] { "intelligence", "Int", "199" },
        new string[] { "faith", "Fai", "200" }, new string[] { "arcane", "Arc", "201" }
    };   // name, label, offset (0xC2..0xC9 in decimal)


    NpcSlotDef[] NPC_SLOTS = new NpcSlotDef[0];       // from custom_slots.json, longest name text first

    public static readonly List<SlotDef> SL = BuildSlots();

    static List<SlotDef> BuildSlots()
    {
        List<SlotDef> l = new List<SlotDef>();
        Action<string, string, string, string, int, string, int> add = delegate (string g, string k, string label, string kind, int off, string part, int cnt)
        {
            SlotDef d = new SlotDef();
            d.G = g; d.K = k; d.Label = label; d.Kind = kind; d.Off = off; d.Part = part; d.Cnt = cnt;
            l.Add(d);
        };
        add("weapons", "right1", "Right hand 1", "hand", 0x10, null, 0);
        add("weapons", "right2", "Right hand 2", "hand", 0x14, null, 0);
        add("weapons", "right3", "Right hand 3", "hand", 0x108, null, 0);
        add("weapons", "left1", "Left hand 1", "hand", 0x18, null, 0);
        add("weapons", "left2", "Left hand 2", "hand", 0x1C, null, 0);
        add("weapons", "left3", "Left hand 3", "hand", 0x10C, null, 0);
        add("armor", "head", "Head", "armor", 0x20, "head", 0);
        add("armor", "chest", "Chest", "armor", 0x24, "chest", 0);
        add("armor", "hands", "Hands", "armor", 0x28, "hands", 0);
        add("armor", "legs", "Legs", "armor", 0x2C, "legs", 0);
        for (int i = 1; i <= 4; i++) add("talismans", i.ToString(), "Talisman " + i, "talisman", 0x40 + 4 * (i - 1), null, 0);
        for (int i = 1; i <= 7; i++) add("spells", i.ToString(), "Spell slot " + i, "spell", 0x60 + 4 * (i - 1), null, 0);
        for (int i = 1; i <= 10; i++) add("items", i.ToString(), "Item " + i, "item", 0x7C + 4 * (i - 1), null, 0xCC + (i - 1));
        return l;
    }

    public static int StatOffset(string[] st) { return int.Parse(st[2], CultureInfo.InvariantCulture); }

    public static bool IsSpirit(int? p) { return p.HasValue && p.Value >= 100000000 && p.Value < 200000000; }

    // ---------------------------------------------------------------- state
    public Engine E;                                       // null while the game is not attached
    public Func<string> NpcPathText;                       // the main window's npc.json box
    public string Folder = "";
    public Dictionary<string, PickCat> Cat = new Dictionary<string, PickCat>();
    public List<Profile> Profiles = new List<Profile>();
    public Dictionary<int, string> RowNm = new Dictionary<int, string>();
    public List<int> RowOrder = new List<int>();
    public Dictionary<string, Build> Builds = new Dictionary<string, Build>();
    public List<string> Names = new List<string>();
    public string PendingName, LastErr;
    public List<string> ShownNames = new List<string>();

    readonly Dictionary<string, int> slotOf = new Dictionary<string, int>();

    /// <summary>Set by the engine: is a character of this build alive or waiting in the queue? A spare row stays with its build as long
    /// as that is true; once it is not, the row is handed to the next build that needs one (so the number of different builds a session
    /// can use is no longer limited by the number of spare rows - only the number alive AT THE SAME TIME is).</summary>
    public Func<string, bool> BuildInUse;
    readonly Dictionary<string, long> lastUsed = new Dictionary<string, long>();
    void Touch(string build) { lastUsed[build] = Environment.TickCount64; }
    bool InUse(string build) { return BuildInUse != null && BuildInUse(build); }

    /// <summary>The build whose row can be taken over: not in use, preferring the one unused for longest. fits (may be null) narrows the choice first.</summary>
    string Victim<T>(Dictionary<string, T> owners, string self, Func<T, bool> fits)
    {
        string best = null, bestFit = null;
        long bestT = long.MaxValue, bestFitT = long.MaxValue;
        foreach (KeyValuePair<string, T> kv in owners)
        {
            if (kv.Key == self || InUse(kv.Key)) continue;
            long t;
            if (!lastUsed.TryGetValue(kv.Key, out t)) t = 0;
            if (t < bestT) { bestT = t; best = kv.Key; }
            if (fits != null && fits(kv.Value) && t < bestFitT) { bestFitT = t; bestFit = kv.Key; }
        }
        return bestFit ?? best;
    }
    readonly Dictionary<int, KeyValuePair<long, byte[]>> backups = new Dictionary<int, KeyValuePair<long, byte[]>>();
    readonly Dictionary<string, NpcSlotDef> npcSlotOf = new Dictionary<string, NpcSlotDef>();
    readonly Dictionary<int, KeyValuePair<long, byte[]>> npcBackups = new Dictionary<int, KeyValuePair<long, byte[]>>();
    readonly Dictionary<int, int> sizes = new Dictionary<int, int>();
    int size;
    Dictionary<string, Dictionary<long, byte[]>> nameBackups = new Dictionary<string, Dictionary<long, byte[]>>();
    Dictionary<string, string> nameKeys = new Dictionary<string, string>();
    Dictionary<string, string> nameMsgs = new Dictionary<string, string>();
    Dictionary<string, byte[]> nameNew = new Dictionary<string, byte[]>();        // the bytes the custom name was written as (per game text)
    readonly Dictionary<long, int> ashBackups = new Dictionary<long, int>();
    AshLayout ashLay;
    PickCat uniq;

    Game G { get { return E.G; } }

    string FilePath(string name) { return string.IsNullOrEmpty(Folder) ? name : Path.Combine(Folder, name); }

    // ---------------------------------------------------------------- builds <-> json
    public static Build NewBuild(string name)
    {
        Build b = new Build();
        b.Name = name ?? "My NPC";
        return b;
    }

    static object GroupVal(object grp, SlotDef d)
    {
        if (grp is Dictionary<string, object>) return Json.Get(grp, d.K);
        if (grp is List<object>) return Json.At(grp, int.Parse(d.K, CultureInfo.InvariantCulture));
        return null;
    }

    /// <summary>Face names found in custom_npc.json that match no field ("NPC: name"), filled by FromJson and shown after Load. Such a value
    /// is not kept, so it is gone from the file on the next Save.</summary>
    public static readonly List<string> FaceUnknown = new List<string>();

    public static Build FromJson(string name, object v)
    {
        if (!Json.IsTable(v)) return null;
        Build b = NewBuild(name);
        object ai = Json.Get(v, "ai");
        string ais = ai as string;
        b.Ai = !string.IsNullOrEmpty(ais) ? ais : null;
        b.Npc = Json.Int(Json.First(v, "npc", "param"));
        b.Think = Json.Int(Json.Get(v, "think"));
        if (b.Ai == null && !b.Npc.HasValue) b.Ai = DEFAULT_AI;
        b.Level = Json.Int(Json.Get(v, "level"));
        b.Team = Json.Int(Json.Get(v, "team"));
        double? sc = Json.Num(Json.First(v, "scale", "size"));
        if (sc.HasValue && sc.Value > 0) b.Scale = Math.Max(0.05, Math.Min(20.0, sc.Value));
        double? hp = Json.Num(Json.Get(v, "hp"));
        b.Hp = hp ?? 1;
        if (b.Hp <= 0) b.Hp = 1;
        object stats = Json.Get(v, "stats");
        if (Json.IsTable(stats))
            foreach (string[] st in STATS)
            {
                int? n = Json.Int(Json.Get(stats, st[0]));
                if (n.HasValue) b.Stats[st[0]] = n.Value;
            }
        object face = Json.Get(v, "face");
        if (face is Dictionary<string, object>)
        {
            List<string> unk = new List<string>();
            LookDefs.FaceFromJson(face, b.Face, unk);                  // straightforward names, grouped or flat; the old game names still load
            foreach (string u in unk) FaceUnknown.Add(name + ": " + u);
        }
        int? fbase = Json.Int(Json.Get(v, "faceBase"));
        if (fbase.HasValue && fbase.Value > 0) b.FaceBase = fbase.Value;
        object ashes = Json.Get(v, "ashes");
        for (int i = 0; i < SL.Count; i++)
        {
            SlotDef d = SL[i];
            object val = GroupVal(Json.Get(v, d.G), d);
            if (d.Kind == "item")
            {
                if (Json.IsTable(val))
                {
                    int? id = Json.Int(Json.Get(val, "id"));
                    if (id.HasValue && id.Value >= 0) { b.S[i] = id.Value; b.C[i] = Json.Int(Json.Get(val, "count")) ?? 1; }
                }
                else
                {
                    int? id = Json.Int(val);
                    if (id.HasValue && id.Value >= 0) { b.S[i] = id.Value; b.C[i] = 1; }
                }
            }
            else
            {
                int? id = Json.Int(val);
                if (id.HasValue && id.Value >= 0) b.S[i] = id.Value;
                if (d.Kind == "hand" && Json.IsTable(ashes))
                {
                    int? ash = Json.Int(Json.Get(ashes, d.K));
                    if (ash.HasValue && ash.Value > 0) b.A[i] = ash.Value;
                }
            }
        }
        return b;
    }

    public static Dictionary<string, object> ToJson(Build b)
    {
        Dictionary<string, object> o = new Dictionary<string, object>();
        if (b.Ai != null) o["ai"] = b.Ai;
        if (b.Npc.HasValue) o["npc"] = b.Npc.Value;
        if (b.Think.HasValue) o["think"] = b.Think.Value;
        if (b.Level.HasValue) o["level"] = b.Level.Value;
        o["hp"] = b.Hp;
        if (b.Team.HasValue) o["team"] = b.Team.Value;
        if (b.Scale.HasValue && Math.Abs(b.Scale.Value - 1.0) > 0.0005) o["scale"] = Math.Round(b.Scale.Value, 4);
        Dictionary<string, object> st = new Dictionary<string, object>();
        foreach (string[] s in STATS) if (b.Stats.ContainsKey(s[0])) st[s[0]] = b.Stats[s[0]];
        if (st.Count > 0) o["stats"] = st;
        Dictionary<string, object> weapons = new Dictionary<string, object>();
        Dictionary<string, object> armor = new Dictionary<string, object>();
        Dictionary<int, int> tal = new Dictionary<int, int>();
        Dictionary<int, int> spl = new Dictionary<int, int>();
        List<object> items = new List<object>();
        Dictionary<string, object> ashes = new Dictionary<string, object>();
        int maxT = 0, maxS = 0;
        for (int i = 0; i < SL.Count; i++)
        {
            SlotDef d = SL[i];
            int id;
            if (!b.S.TryGetValue(i, out id)) continue;
            if (d.Kind == "hand")
            {
                weapons[d.K] = id;
                int ash;
                if (b.A.TryGetValue(i, out ash)) ashes[d.K] = ash;
            }
            else if (d.Kind == "armor") armor[d.K] = id;
            else if (d.Kind == "talisman") { int k = int.Parse(d.K); tal[k] = id; maxT = Math.Max(maxT, k); }
            else if (d.Kind == "spell") { int k = int.Parse(d.K); spl[k] = id; maxS = Math.Max(maxS, k); }
            else
            {
                int cnt;
                Dictionary<string, object> it = new Dictionary<string, object>();
                it["id"] = id;
                it["count"] = b.C.TryGetValue(i, out cnt) ? cnt : 1;
                items.Add(it);
            }
        }
        if (weapons.Count > 0) o["weapons"] = weapons;
        if (armor.Count > 0) o["armor"] = armor;
        if (maxT > 0)
        {
            List<object> l = new List<object>();
            for (int k = 1; k <= maxT; k++) { int v; l.Add(tal.TryGetValue(k, out v) ? v : -1); }
            o["talismans"] = l;
        }
        if (maxS > 0)
        {
            List<object> l = new List<object>();
            for (int k = 1; k <= maxS; k++) { int v; l.Add(spl.TryGetValue(k, out v) ? v : -1); }
            o["spells"] = l;
        }
        if (items.Count > 0) o["items"] = items;
        if (ashes.Count > 0) o["ashes"] = ashes;
        if (b.Face.Count > 0)
        {
            Dictionary<string, object> fo = LookDefs.FaceToJson(b.Face);     // grouped, straightforward names
            if (fo.Count > 0) o["face"] = fo;
        }
        if (b.FaceBase.HasValue) o["faceBase"] = b.FaceBase.Value;
        return o;
    }

    // ---------------------------------------------------------------- files
    List<string> Candidates(string typed)
    {
        List<string> list = new List<string>();
        HashSet<string> seen = new HashSet<string>();
        Action<string> add = delegate (string d)
        {
            if (d == null) return;
            if (d.Length > 1) d = d.TrimEnd('\\', '/');
            if (seen.Add(d)) list.Add(d);
        };
        if (!string.IsNullOrEmpty(typed)) add(typed);
        string saved = Settings.Get("cndir");
        if (!string.IsNullOrEmpty(saved)) add(saved);
        string np = NpcPathText != null ? (NpcPathText() ?? "").Trim() : "";
        if (np != "")
        {
            string nd = null;
            try { nd = Path.GetDirectoryName(np); } catch (Exception) { }
            if (!string.IsNullOrEmpty(nd)) { add(nd); add(Path.Combine(nd, "custom_npc")); }
        }
        string app = Settings.AppDir();
        add(app); add(Path.Combine(app, "data")); add(Path.Combine(app, "custom_npc"));
        string home = Environment.GetEnvironmentVariable("USERPROFILE");
        if (!string.IsNullOrEmpty(home))
            foreach (string x in new string[] { "Desktop", "Documents", "Downloads" })
            {
                add(Path.Combine(home, x)); add(Path.Combine(home, x, "custom_npc"));
            }
        add("");
        return list;
    }

    /// <summary>The folder that holds weapons.json, custom_npc.json ...</summary>
    public string FindFolder(string typed)
    {
        typed = (typed ?? "").Trim();
        List<string> list = Candidates(typed);
        foreach (string d in list)
            foreach (string key in new string[] { "weapons", "builds", "spells" })
            {
                string p = d == "" ? FILES[key] : Path.Combine(d, FILES[key]);
                if (File.Exists(p)) { Folder = d; return d; }
            }
        if (typed != "") Folder = list[0];
        else Folder = Path.Combine(Settings.AppDir(), "data");
        return Folder;
    }

    static int? CnInt(object v) { return Json.Int(v); }

    /// <summary>What the last read of unique_ash_of_war.json found (shown by the Ash debug report).</summary>
    public string UniqueFileInfo = "";

    /// <summary>Like Json.First, but the key names are matched ignoring upper / lower case.</summary>
    static object FirstKey(object o, params string[] keys)
    {
        Dictionary<string, object> d = o as Dictionary<string, object>;
        if (d == null) return null;
        foreach (string k in keys)
            foreach (KeyValuePair<string, object> kv in d)
                if (string.Equals(kv.Key, k, StringComparison.OrdinalIgnoreCase) && kv.Value != null && !(kv.Value is bool && !(bool)kv.Value))
                    return kv.Value;
        return null;
    }

    /// <summary>A weapon-row value as it was before this program changed it (earlier skills / slots may already have overwritten the row).</summary>
    int OrigI32(long addr)
    {
        int v;
        if (ashBackups.TryGetValue(addr, out v)) return v;
        return G.ReadI32(addr) ?? 0;
    }

    public int? LoadCat(string kind)
    {
        Cat.Remove(kind);
        string path = FilePath(FILES[kind]);
        if (!File.Exists(path)) return null;
        object obj;
        try { obj = Json.Parse(File.ReadAllText(path)); } catch (Exception) { return null; }
        if (!Json.IsTable(obj)) return null;
        PickCat pc = new PickCat();
        Action<object, object, object, object> add = delegate (object idv, object namev, object slotv, object behv)
        {
            int? id = CnInt(idv);
            if (!id.HasValue) return;
            PickEntry e = new PickEntry();
            e.Id = id.Value;
            e.Beh = CnInt(behv);
            e.Name = namev != null ? Json.Text(namev) : id.Value.ToString();
            e.LName = e.Name.ToLowerInvariant();
            e.Slot = slotv != null ? Json.Text(slotv) : null;
            pc.List.Add(e);
            pc.By[e.Id] = e.Name;
        };
        List<object> arr = obj as List<object>;
        int withBeh = 0, total = 0;
        HashSet<string> keysSeen = new HashSet<string>();
        Action<object, string> addObj = delegate (object e, string fallbackName)
        {
            Dictionary<string, object> d = e as Dictionary<string, object>;
            if (d != null) foreach (string k in d.Keys) keysSeen.Add(k);
            object beh = FirstKey(e, "weaponID", "weapon_id", "weaponId", "behaviorWeaponID", "behaviourWeaponID", "behaviorWeapon", "behaviourWeapon");
            total++;
            if (CnInt(beh).HasValue) withBeh++;
            add(FirstKey(e, "id", "weapon", "item"), FirstKey(e, "name", "skill", "label") ?? fallbackName, FirstKey(e, "slot"), beh);
        };
        if (arr != null && arr.Count > 0)
        {
            foreach (object e in arr)
            {
                if (Json.IsObj(e)) addObj(e, null);
                else if (Json.IsArr(e)) add(Json.At(e, 1), Json.At(e, 2), null, null);
            }
        }
        else
        {
            Dictionary<string, object> dict = obj as Dictionary<string, object>;
            if (dict != null)
                foreach (KeyValuePair<string, object> kv in dict)
                {
                    if (kv.Value is string) add(kv.Key, kv.Value, null, null);
                    else if (Json.IsObj(kv.Value)) addObj(kv.Value, kv.Key);          // { "Skill name": { "id": .., "weaponID": .. } }
                }
        }
        if (kind == "uniques")
            UniqueFileInfo = string.Format("{0}: {1} entries read, {2} with a usable weaponID; keys found: {3}", FILES[kind], total, withBeh,
                keysSeen.Count == 0 ? "(none)" : string.Join(", ", keysSeen));
        pc.List.Sort(delegate (PickEntry a, PickEntry b)
        {
            int c = string.CompareOrdinal(a.LName, b.LName);
            return c != 0 ? c : a.Id.CompareTo(b.Id);
        });
        Cat[kind] = pc;
        if (kind == "weapons" || kind == "shields" || kind == "uniques") uniq = null;     // unique-skill list depends on these
        return pc.List.Count;
    }

    /// <summary>custom_slots.json: { "charaInit": [spare CharaInitParam row ids], "npcSlots": [ { "id": <NpcParam row>, "text": <its name text> } ] }</summary>
    public void LoadSlots()
    {
        List<int> ci = new List<int>();
        List<NpcSlotDef> ns = new List<NpcSlotDef>();
        string path = FilePath("custom_slots.json");
        if (File.Exists(path))
        {
            try
            {
                object obj = Json.Parse(File.ReadAllText(path));
                List<object> carr = Json.First(obj, "charaInit", "charainit", "chara_init") as List<object>;
                if (carr != null)
                    foreach (object x in carr) { int? n = CnInt(x); if (n.HasValue) ci.Add(n.Value); }
                List<object> sarr = Json.First(obj, "npcSlots", "npcslots", "npc_slots") as List<object>;
                if (sarr != null)
                    foreach (object x in sarr)
                    {
                        if (!Json.IsObj(x)) continue;
                        int? id = CnInt(Json.Get(x, "id"));
                        string tx = Json.Get(x, "text") as string;
                        if (id.HasValue && tx != null) ns.Add(new NpcSlotDef { Id = id.Value, Text = tx });
                    }
            }
            catch (Exception) { }
        }
        // a name text can only be patched once: a second row with the same text would silently get the first one's name
        HashSet<string> seenText = new HashSet<string>();
        for (int i = 0; i < ns.Count; i++)
            if (!seenText.Add(ns[i].Text)) { ns.RemoveAt(i); i--; }
        ns.Sort(delegate (NpcSlotDef a, NpcSlotDef b) { return b.Text.Length.CompareTo(a.Text.Length); });
        SLOTS = ci.ToArray();
        NPC_SLOTS = ns.ToArray();
    }

    public void LoadProfiles()
    {
        LoadSlots();
        List<Profile> list = new List<Profile>();
        Dictionary<int, string> rn = new Dictionary<int, string>();
        List<int> ro = new List<int>();
        string path = FilePath(FILES["profiles"]);
        if (File.Exists(path))
        {
            try
            {
                object obj = Json.Parse(File.ReadAllText(path));
                List<object> arr = obj as List<object>;
                if (arr != null)
                    foreach (object e in arr)
                    {
                        if (!Json.IsObj(e)) continue;
                        object nm = Json.First(e, "name");
                        int? param = nm != null ? CnInt(Json.Get(e, "param")) : null;
                        if (!param.HasValue) continue;
                        object role = Json.Get(e, "role");
                        if (role is string && (string)role == "npc")           // a plain id -> name entry (no AI profile)
                        {
                            if (!rn.ContainsKey(param.Value)) { rn[param.Value] = Json.Text(nm); ro.Add(param.Value); }
                        }
                        else
                        {
                            Profile p = new Profile();
                            p.Name = Json.Text(nm); p.Param = param.Value; p.Think = CnInt(Json.Get(e, "think"));
                            p.Role = role != null ? Json.Text(role) : null;
                            list.Add(p);
                        }
                    }
            }
            catch (Exception) { }
        }
        Profiles = list; RowNm = rn; RowOrder = ro;
    }

    public Profile ProfileOf(Build b)
    {
        if (b.Ai == null) return null;
        foreach (Profile p in Profiles) if (p.Name == b.Ai) return p;
        string lo = b.Ai.ToLowerInvariant();
        foreach (Profile p in Profiles) if (p.Name.ToLowerInvariant().Contains(lo)) return p;
        return null;
    }

    /// <summary>custom_npc.json: { "Name": { ... }, ... }   (a list of { "name": .. } objects is accepted too)</summary>
    public bool LoadBuilds(out string info)
    {
        Builds = new Dictionary<string, Build>(); Names = new List<string>();
        FaceUnknown.Clear();
        string path = FilePath(FILES["builds"]);
        if (!File.Exists(path)) { info = FILES["builds"] + " not found (it is created by Save)"; return false; }
        object obj;
        try { obj = Json.Parse(File.ReadAllText(path)); }
        catch (Exception e) { info = "JSON error in " + FILES["builds"] + ": " + e.Message; return false; }
        if (!Json.IsTable(obj)) { info = "JSON error in " + FILES["builds"] + ": not an object"; return false; }
        Action<string, object> add = delegate (string name, object v)
        {
            Build b = !string.IsNullOrEmpty(name) ? FromJson(name, v) : null;
            if (b != null) Builds[name] = b;
        };
        List<object> arr = obj as List<object>;
        if (arr != null && arr.Count > 0)
        {
            foreach (object e in arr) if (Json.IsObj(e) && Json.First(e, "name") != null) add(Json.Text(Json.First(e, "name")), e);
        }
        else
        {
            Dictionary<string, object> dict = obj as Dictionary<string, object>;
            if (dict != null) foreach (KeyValuePair<string, object> kv in dict) add(kv.Key, kv.Value);
        }
        Names = new List<string>(Builds.Keys);
        Names.Sort(StringComparer.OrdinalIgnoreCase);
        info = Names.Count.ToString();
        if (FaceUnknown.Count > 0)
            info += "  (" + FaceUnknown.Count + " face name(s) not recognised and ignored, first: " + FaceUnknown[0] + ")";
        return true;
    }

    /// <summary>What the last SaveBuilds did about face data (see CompleteFaces); null = nothing to say.</summary>
    public string LastFaceNote;

    public bool SaveBuilds(out string result)
    {
        try { string fn; CompleteFaces(out fn); LastFaceNote = fn; } catch (Exception) { LastFaceNote = null; }
        Dictionary<string, object> obj = new Dictionary<string, object>();
        foreach (string n in Names) obj[n] = ToJson(Builds[n]);
        string path = FilePath(FILES["builds"]);
        try
        {
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, Json.Enc(obj, "") + "\n", new UTF8Encoding(false));
            result = path;
            return true;
        }
        catch (Exception e) { result = e.Message; return false; }
    }

    public string LoadAll(string typed)
    {
        FindFolder(typed);
        Settings.Set("cndir", Folder);
        List<string> parts = new List<string>();
        foreach (string k in CATS)
        {
            int? n = LoadCat(k);
            parts.Add(k + " " + (n.HasValue ? n.Value.ToString() : "missing"));
        }
        LoadProfiles();
        string info;
        bool ok = LoadBuilds(out info);
        parts.Add("builds " + (ok ? info : "none"));
        return string.Join("  |  ", parts);
    }

    void ResortNames()
    {
        Names = new List<string>(Builds.Keys);
        Names.Sort(StringComparer.OrdinalIgnoreCase);
    }

    public void AddBuild(Build b) { Builds[b.Name] = b; ResortNames(); }

    public void RemoveBuild(string name)
    {
        Builds.Remove(name);
        slotOf.Remove(name);
        npcSlotOf.Remove(name);
        faceOf.Remove(name);
        ResortNames();
    }

    // ---------------------------------------------------------------- param rows
    Dictionary<int, long> RowsOf(int index, bool fresh)
    {
        if (E == null) return null;
        try { return E.Prm.Rows(index, fresh); } catch (Exception) { return null; }
    }

    /// <summary>Size of one CharaInitParam row (never guessed: a wrong size would overwrite the next row).</summary>
    int CnRowSize(Dictionary<int, long> rows, long tableBase)
    {
        if (size != 0) return size;
        int v = E.Prm.RowSize(tableBase);
        if (v >= 0x13A && v <= 0x400) { size = v; return v; }
        List<long> addrs = new List<long>(rows.Values);
        addrs.Sort();
        long best = 0;
        for (int i = 1; i < addrs.Count; i++)
        {
            long d = addrs[i] - addrs[i - 1];
            if (d > 0 && (best == 0 || d < best)) best = d;
        }
        if (best >= 0x13A && best <= 0x400) { size = (int)best; return size; }
        return 0;
    }

    int RowSizeOf(int index, Dictionary<int, long> rows, long tableBase)
    {
        int s;
        if (sizes.TryGetValue(index, out s)) return s;
        int v = tableBase != 0 ? E.Prm.RowSize(tableBase) : 0;
        if (v >= 0x100 && v <= 0x800) { sizes[index] = v; return v; }
        List<long> addrs = new List<long>(rows.Values);
        addrs.Sort();
        long best = 0;
        for (int i = 1; i < addrs.Count; i++)
        {
            long d = addrs[i] - addrs[i - 1];
            if (d > 0 && (best == 0 || d < best)) best = d;
        }
        if (best >= 0x100 && best <= 0x800) { sizes[index] = (int)best; return (int)best; }
        return 0;
    }

    int? SlotFor(Build b, Dictionary<int, long> rows)
    {
        int s;
        Touch(b.Name);
        if (slotOf.TryGetValue(b.Name, out s) && rows.ContainsKey(s)) return s;
        HashSet<int> used = new HashSet<int>(slotOf.Values);
        foreach (int id in SLOTS)
            if (rows.ContainsKey(id) && !used.Contains(id)) { slotOf[b.Name] = id; return id; }
        // every spare row belongs to a build: take over the one of a build that has nothing alive or queued.
        // (The old code gave EVERY further build the first row, so two builds overwrote each other's equipment.)
        string victim = Victim<int>(slotOf, b.Name, null);
        if (victim != null && rows.ContainsKey(slotOf[victim]))
        {
            int id = slotOf[victim];
            slotOf.Remove(victim);
            slotOf[b.Name] = id;
            return id;
        }
        return null;
    }

    /// <summary>The names of the builds that hold a spare CharaInit row right now.</summary>
    string SlotHolders()
    {
        List<string> l = new List<string>(slotOf.Keys);
        return l.Count == 0 ? "none" : string.Join(", ", l.ToArray());
    }

    public sealed class AiRes { public int? Param; public int? Think; public Profile P; public string Note; }

    /// <summary>Which NpcParam row / think row the build really uses. A stored Spirit Summon profile is swapped for the first
    /// normal profile (an explicit "npc" id is always honoured).</summary>
    public AiRes ResolveAi(Build b)
    {
        Profile p = ProfileOf(b);
        int? param = b.Npc ?? (p != null ? (int?)p.Param : null);
        int? think = b.Think ?? (p != null ? p.Think : null);
        string note = null;
        if (param.HasValue && IsSpirit(param) && !b.Npc.HasValue)
        {
            foreach (Profile q in Profiles)
            {
                if (!IsSpirit(q.Param))
                {
                    note = string.Format("AI '{0}' is a Spirit Summon row (ghost look, follower AI), so '{1}' was used instead",
                                         b.Ai ?? param.Value.ToString(), q.Name);
                    p = q; param = q.Param; think = q.Think;
                    break;
                }
            }
        }
        AiRes r = new AiRes();
        r.Param = param; r.Think = think ?? param; r.P = p; r.Note = note;
        return r;
    }

    public NpcEntry Template(Build b, out string err, out string note)
    {
        err = null; note = null;
        AiRes r = ResolveAi(b);
        note = r.Note;
        if (!r.Param.HasValue)
        {
            err = "Build '" + b.Name + "' has no AI profile: pick one in the builder or give \"npc\".";
            return null;
        }
        if (!Npcs.IsNine(r.Param.Value))
        {
            err = "The AI must be a 9-digit humanoid NPC id (like 523090010), got " + r.Param.Value + ".";
            return null;
        }
        if (E != null && E.LoadParamRows() && E.NpcRows != null && !E.NpcRows.ContainsKey(r.Param.Value))
        {
            err = string.Format("NpcParam row {0} does not exist in this game version. Pick another AI row.", r.Param.Value);
            return null;
        }
        NpcEntry t = new NpcEntry();
        t.Name = b.Name; t.Param = r.Param.Value; t.Think = r.Think.Value; t.ChrNum = 0; t.Custom = b;
        return t;
    }

    /// <summary>The pick list of the AI combo: profiles first, then every live normal NPC row that has a known name.</summary>
    public List<AiEntry> BuildAiList()
    {
        List<AiEntry> list = new List<AiEntry>();
        HashSet<int> seen = new HashSet<int>();
        foreach (Profile p in Profiles)
        {
            seen.Add(p.Param);
            AiEntry e = new AiEntry();
            e.Kind = "profile"; e.Name = p.Name; e.Param = p.Param; e.Think = p.Think;
            e.Label = string.Format("{0}{1}  ({2}){3}", p.Name, p.Role != null ? "  [" + p.Role + "]" : "", p.Param,
                                    IsSpirit(p.Param) ? "  [SPIRIT: ghost look]" : "");
            list.Add(e);
        }
        if (E != null && E.LoadParamRows() && E.NpcRows != null)
        {
            Dictionary<int, long> npcRows = E.NpcRows;
            List<int> ids = new List<int>();
            foreach (int id in RowOrder)
                if (!seen.Contains(id) && npcRows.ContainsKey(id)) { ids.Add(id); seen.Add(id); }
            ids.Sort(delegate (int a, int b)
            {
                int c = string.CompareOrdinal(RowNm[a].ToLowerInvariant(), RowNm[b].ToLowerInvariant());
                return c != 0 ? c : a.CompareTo(b);
            });
            foreach (int id in ids)
            {
                Engine.RowInfoData info = E.RowInfo(id);
                byte? tm = G.ReadU8(npcRows[id] + 0x133);
                AiEntry e = new AiEntry();
                e.Kind = "row"; e.Param = id; e.Name = RowNm[id];
                e.Label = string.Format("{0}   {1}   HP {2}   team {3}", RowNm[id], id, info != null ? info.Hp : 0,
                                        tm.HasValue ? tm.Value.ToString() : "?");
                list.Add(e);
            }
        }
        return list;
    }

    bool flaskFixed;

    /// <summary>Flask of Crimson / Cerulean Tears come in pairs of goods ids: the even id is the full flask, the odd id the same
    /// flask when it is empty (1000/1001 = +0 ... 1024/1025 = +12, 1050/1051 ... 1074/1075). Item lists show both under one name.</summary>
    public static int FullFlaskId(int id)
    {
        if ((id >= 1000 && id <= 1025) || (id >= 1050 && id <= 1075)) return id & ~1;
        return id;
    }

    // ---------------------------------------------------------------- writing the build into the game
    /// <summary>Writes the build into its spare CharaInit row. Returns that row's id (or null and an error), and the build's own NpcParam row.</summary>
    public int? Apply(Build b, out string err, out int? npcSlot)
    {
        err = null; npcSlot = null;
        if (E == null) { err = "The game is not attached."; return null; }
        Dictionary<int, long> rows = RowsOf(PARAM_INDEX, false);
        long baseT = E.Prm.TableBase(PARAM_INDEX);
        if (rows == null) { err = "CharaInitParam was not found. Load into the game world first."; return null; }
        int sz = CnRowSize(rows, baseT);
        if (sz == 0) { err = "Could not work out the CharaInitParam row size, so nothing was written."; return null; }
        int? slotN = SlotFor(b, rows);
        if (!slotN.HasValue)
        {
            if (SLOTS.Length == 0)
                err = "No spare CharaInit row is listed: add rows that exist in this game to custom_slots.json (\"charaInit\").";
            else
                err = string.Format("All {0} spare CharaInit rows are held by custom NPCs that are alive or waiting ({1}). Dismiss one of them, or list more rows that exist in this game under \"charaInit\" in custom_slots.json. Copies of ONE build always share a row, so any number of copies is fine.",
                                    SLOTS.Length, SlotHolders());
            return null;
        }
        int slot = slotN.Value;
        long a = rows[slot];
        if (!backups.ContainsKey(slot))
        {
            byte[] bytes = G.Read(a, sz);
            if (bytes == null) { err = "Could not read the CharaInit row."; return null; }
            backups[slot] = new KeyValuePair<long, byte[]>(a, bytes);
        }
        // start from the AI profile's own row (keeps its face, think id, arrows, voice ...), then overwrite the build
        AiRes ai = ResolveAi(b);
        int? pp = ai.Param;
        long ta = 0;
        if (pp.HasValue && Npcs.IsNine(pp.Value))
        {
            int tid = (pp.Value / 1000) % 100000;
            rows.TryGetValue(tid, out ta);
        }
        if (ta != 0 && ta != a)
        {
            byte[] bytes = G.Read(ta, sz);
            if (bytes != null) G.Write(a, bytes);
        }
        for (int i = 0; i < SL.Count; i++)
        {
            SlotDef d = SL[i];
            int id;
            bool has = b.S.TryGetValue(i, out id);
            if (has && d.Kind == "item")
            {
                int full = FullFlaskId(id);                       // the odd id of a flask pair is its EMPTY form, which no NPC can drink
                if (full != id) { flaskFixed = true; id = full; }
            }
            G.WriteI32(a + d.Off, (has && id >= 0) ? id : -1);
            if (d.Cnt != 0)
            {
                int cnt;
                int n = has ? Math.Max(1, Math.Min(99, b.C.TryGetValue(i, out cnt) ? cnt : 1)) : 0;
                G.WriteU8(a + d.Cnt, (byte)n);
            }
        }
        NpcSlotDef ns = pp.HasValue ? ApplyNpcSlot(b, pp.Value) : null;
        if (ns != null)
        {
            PendingName = PatchText(ns.Text, CleanName(b));
            if (CleanName(b).Length > ns.Text.Length)
                PendingName = (PendingName != null ? PendingName + "  " : "") + string.Format("name: cut to {0} characters (the longest spare name text this game has free; list a spare NPC row with a longer text under \"npcSlots\" for longer names)", ns.Text.Length);
        }
        else
        {
            PendingName = pp.HasValue ? SetNameText(b, pp.Value) : null;
            string why = NpcSlotWhy(pp);
            if (why != null) PendingName = (PendingName != null ? PendingName + "  " : "") + "name: " + why;
        }
        if (flaskFixed)
        {
            PendingName = (PendingName != null ? PendingName + "  " : "") + "flask: the empty variant was swapped for the full flask (an NPC cannot drink an empty one)";
            flaskFixed = false;
        }
        string am = ApplyAshes(b);
        if (am != null) PendingName = (PendingName != null ? PendingName + "  " : "") + am;
        string lm = ApplyLook(b, a, slot, rows, ta);                // face / body: borrowed FaceParam row + npcPlayerFaceGenId
        if (lm != null) PendingName = (PendingName != null ? PendingName + "  " : "") + lm;
        if (b.Level.HasValue) G.WriteI16(a + OFF_LEVEL, (short)Math.Max(1, Math.Min(713, b.Level.Value)));
        foreach (string[] st in STATS)
        {
            int v;
            if (b.Stats.TryGetValue(st[0], out v)) G.WriteU8(a + (StatOffset(st) - 0x0) , (byte)Math.Max(1, Math.Min(99, v)));
        }
        npcSlot = ns != null ? (int?)ns.Id : null;
        if (b.Scale.HasValue && Math.Abs(b.Scale.Value - 1.0) > 0.0005 && ns == null)
            PendingName = (PendingName != null ? PendingName + "  " : "") + "size: no spare NPC row is free, so only the model is scaled (not the hitbox)";
        return slot;
    }

    /// <summary>Why this NPC has no spare row of its own (so it shows the AI's name): said in the status line instead of failing silently.</summary>
    string NpcSlotWhy(int? aiParam)
    {
        if (NPC_SLOTS.Length == 0)
            return "custom_slots.json lists no \"npcSlots\", so this NPC shows the AI's own name. Add spare NPC rows there ({ \"id\": <NpcParam row>, \"text\": <its name text> }) to give each custom NPC its own name.";
        Dictionary<int, long> rows = RowsOf(6, false);
        if (rows == null) return "NpcParam was not found yet, so this NPC shows the AI's name. Load into the game world first.";
        if (aiParam.HasValue && !rows.ContainsKey(aiParam.Value)) return "the AI's NpcParam row " + aiParam.Value + " does not exist in this game, so its own name is shown.";
        int exist = 0;
        foreach (NpcSlotDef sl in NPC_SLOTS) if (rows.ContainsKey(sl.Id)) exist++;
        if (exist == 0)
            return string.Format("none of the {0} rows listed under \"npcSlots\" exist in this game's NpcParam, so this NPC shows the AI's name. Check the ids in custom_slots.json.", NPC_SLOTS.Length);
        if (npcSlotOf.Count < exist)
            return "its spare NPC row could not be prepared (the row size or a memory read failed), so this NPC shows the AI's name.";
        return string.Format("all {0} spare NPC rows belong to custom NPCs that are alive or queued ({1}), so this NPC shows the AI's name. Dismiss one, or list more rows under \"npcSlots\". Copies of one build share a row, so any number of copies is fine.",
                             exist, string.Join(", ", new List<string>(npcSlotOf.Keys).ToArray()));
    }

    // The name above a head / on the boss bar is a text from the game's NpcName table, picked by the NpcParam row's nameId.
    // Every custom NPC gets its OWN NpcParam row (a spare, non-combat NPC row) overwritten with a copy of the AI row, and the
    // text of that spare row's name is overwritten in memory with the build's name. Everything is put back by RestoreAll.
    public static string CleanName(Build b)
    {
        StringBuilder sb = new StringBuilder();
        foreach (char c in (b.Name ?? ""))
            sb.Append((c >= 32 && c != 127 && !char.IsSurrogate(c) && c < 0x2000) ? c : '?');
        return sb.ToString();
    }

    static byte[] U16(string s)
    {
        byte[] r = new byte[s.Length * 2];
        for (int i = 0; i < s.Length; i++) { r[i * 2] = (byte)(s[i] & 0xFF); r[i * 2 + 1] = (byte)(s[i] >> 8); }
        return r;
    }

    // The name patch has to search the game's whole writable memory for the text, which takes seconds. It runs on a background
    // thread (the window stays responsive), the result is cached, and a search that found nothing is not repeated for 2 minutes.
    readonly object nameLock = new object();
    readonly HashSet<string> namePending = new HashSet<string>();
    readonly Dictionary<string, DateTime> nameFailed = new Dictionary<string, DateTime>();

    public int RestoreNames()
    {
        int n = 0;
        lock (nameLock)
        {
            foreach (Dictionary<long, byte[]> set in nameBackups.Values)
                foreach (KeyValuePair<long, byte[]> kv in set) { G.Write(kv.Key, kv.Value); n++; }
            nameBackups = new Dictionary<string, Dictionary<long, byte[]>>();
            nameKeys = new Dictionary<string, string>();
            nameMsgs = new Dictionary<string, string>();
            nameNew = new Dictionary<string, byte[]>();
            nameFailed.Clear();
        }
        return n;
    }

    /// <summary>Overwrite the game text `orig` with `want` (cut to the length of `orig`). Returns at once: a first-time search
    /// runs in the background and the name shows up when it finishes.</summary>
    public string PatchText(string orig, string want)
    {
        if (orig == null || want == "" || want == orig) return null;
        string key = orig + "\u0001" + want;
        lock (nameLock)
        {
            string k;
            Dictionary<long, byte[]> prev;
            if (nameKeys.TryGetValue(orig, out k) && k == want && nameBackups.TryGetValue(orig, out prev) && prev.Count > 0)
                return nameMsgs[orig];
            if (namePending.Contains(key)) return "name '" + want + "': searching the game's memory in the background...";
            DateTime when;
            if (nameFailed.TryGetValue(key, out when) && (DateTime.UtcNow - when).TotalSeconds < 120)
                return "could not find the game text '" + orig + "' to rename (not searched again for 2 minutes)";
            namePending.Add(key);
        }
        System.Threading.Tasks.Task.Run(delegate
        {
            string r = null;
            try { r = PatchTextNow(orig, want); } catch (Exception) { }
            lock (nameLock)
            {
                namePending.Remove(key);
                if (r == null || r.StartsWith("could not")) nameFailed[key] = DateTime.UtcNow;
            }
        });
        return "name '" + want + "': searching the game's memory in the background (first time only)...";
    }

    /// <summary>Starts the name search for a build ahead of time (Save / Load), so the first summon already has its name.</summary>
    public void PrewarmName(Build b)
    {
        if (E == null || b == null) return;
        AiRes ai = ResolveAi(b);
        if (!ai.Param.HasValue) return;
        NpcSlotDef ns = ApplyNpcSlot(b, ai.Param.Value);
        if (ns != null) PatchText(ns.Text, CleanName(b));
        else SetNameText(b, ai.Param.Value);                       // no spare NPC row: the AI row's own text, as Apply does
    }

    /// <summary>True while a name is still being searched for in the game's memory (the first time a name is used, a few seconds).
    /// The summon queue waits for it, so the NPC is created with its custom name already in place.</summary>
    public bool NameSearching { get { lock (nameLock) { return namePending.Count > 0; } } }

    static bool SameBytes(byte[] a, byte[] b)
    {
        if (a == null || b == null || a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
        return true;
    }

    /// <summary>Keeps the custom names in place. The game can put its own text back (a teleport, a grace or a loading screen
    /// reloads texts), which is why a custom NPC "often" showed the AI's name again. Called about once a second:
    /// a text that was reset to the original is written again; memory that now holds something else is left alone and
    /// dropped, and the name is searched for again in the background.</summary>
    public void ReassertNames()
    {
        if (E == null) return;
        List<KeyValuePair<string, string>> again = new List<KeyValuePair<string, string>>();
        lock (nameLock)
        {
            foreach (string orig in new List<string>(nameBackups.Keys))
            {
                Dictionary<long, byte[]> store = nameBackups[orig];
                byte[] nw;
                if (!nameNew.TryGetValue(orig, out nw) || nw == null) continue;
                foreach (long a in new List<long>(store.Keys))
                {
                    byte[] cur = G.Read(a, nw.Length);
                    if (cur == null) { store.Remove(a); continue; }
                    if (SameBytes(cur, nw)) continue;
                    if (SameBytes(cur, store[a])) { G.Write(a, nw); continue; }
                    store.Remove(a);
                }
                if (store.Count == 0)
                {
                    string want;
                    nameKeys.TryGetValue(orig, out want);
                    nameBackups.Remove(orig); nameKeys.Remove(orig); nameMsgs.Remove(orig); nameNew.Remove(orig);
                    if (want != null) again.Add(new KeyValuePair<string, string>(orig, want));
                }
            }
        }
        foreach (KeyValuePair<string, string> kv in again) PatchText(kv.Key, kv.Value);
    }

    /// <summary>Writes a new name over places that are already known (the text of a spare row that was renamed before), without searching the
    /// game's memory again. A place is only used when it still holds the original text; null = nothing usable, search instead.</summary>
    string RepatchKnown(string orig, string want, Dictionary<long, byte[]> known)
    {
        Dictionary<long, byte[]> store = new Dictionary<long, byte[]>();
        byte[] lastNb = null;
        string shown = null;
        foreach (KeyValuePair<long, byte[]> kv in known)
        {
            byte[] now = G.Read(kv.Key, kv.Value.Length);
            if (now == null || !SameBytes(now, kv.Value)) continue;
            int len = (kv.Value.Length - 2) / 2;
            if (len < 1) continue;
            shown = want.Length > len ? want.Substring(0, len) : want;
            byte[] nb = new byte[len * 2 + 2];
            for (int i = 0; i < len; i++)
            {
                char ch = i < shown.Length ? shown[i] : '\0';
                nb[i * 2] = (byte)(ch & 0xFF); nb[i * 2 + 1] = (byte)(ch >> 8);
            }
            if (!G.Write(kv.Key, nb)) continue;
            store[kv.Key] = kv.Value;
            lastNb = nb;
        }
        if (store.Count == 0) return null;
        string msg = string.Format("name '{0}' set ({1} place(s))", shown, store.Count);
        lock (nameLock)
        {
            nameBackups[orig] = store;
            nameKeys[orig] = want;
            nameMsgs[orig] = msg;
            nameNew[orig] = lastNb;
        }
        return msg;
    }

    string PatchTextNow(string orig, string want)
    {
        List<string> cands = new List<string>();
        Dictionary<long, byte[]> reuse = null;
        lock (nameLock)
        {
            Dictionary<long, byte[]> prev;
            if (nameBackups.TryGetValue(orig, out prev))
            {
                foreach (KeyValuePair<long, byte[]> kv in prev) G.Write(kv.Key, kv.Value);
                reuse = prev;
                nameBackups.Remove(orig);
                nameKeys.Remove(orig);
                nameMsgs.Remove(orig);
                nameNew.Remove(orig);
            }
        }
        if (reuse != null && reuse.Count > 0)
        {
            string fast = RepatchKnown(orig, want, reuse);        // a spare row handed to the next build: no new search needed
            if (fast != null) return fast;
        }
        cands.Add(orig);
        int comma = orig.IndexOf(',');
        if (comma > 0) cands.Add(orig.Substring(0, comma));
        foreach (string c in cands)
        {
            byte[] mid = U16(c);
            byte[] needle = new byte[mid.Length + 4];
            Array.Copy(mid, 0, needle, 2, mid.Length);
            List<long> hitsList = Aob.ScanWritable(G, needle, 500);          // the slow part, outside the lock
            Dictionary<long, byte[]> store = new Dictionary<long, byte[]>();
            int hits = 0, len = c.Length;
            byte[] lastNb = null;
            string shown = want.Length > len ? want.Substring(0, len) : want;
            foreach (long h in hitsList)
            {
                long a = h + 2;
                byte[] old = G.Read(a, len * 2 + 2);
                if (old == null) continue;
                store[a] = old;
                byte[] nb = new byte[len * 2 + 2];
                for (int i = 0; i < len; i++)
                {
                    char ch = i < shown.Length ? shown[i] : '\0';
                    nb[i * 2] = (byte)(ch & 0xFF); nb[i * 2 + 1] = (byte)(ch >> 8);
                }
                G.Write(a, nb);
                lastNb = nb;
                hits++;
            }
            if (hits > 0)
            {
                string msg = string.Format("name '{0}' set ({1} place(s)){2}", shown, hits,
                    want.Length > len ? string.Format(", cut to {0} characters", len) : "");
                lock (nameLock)
                {
                    nameBackups[orig] = store;
                    nameKeys[orig] = want;
                    nameMsgs[orig] = msg;
                    nameNew[orig] = lastNb;
                }
                return msg;
            }
        }
        return "could not find the game text '" + orig + "' to rename";
    }

    /// <summary>Fallback when no spare NPC row is free: rename the AI row's own text (shared by every NPC on that AI row).</summary>
    string SetNameText(Build b, int param)
    {
        string nm;
        return RowNm.TryGetValue(param, out nm) ? PatchText(nm, CleanName(b)) : null;
    }

    /// <summary>The build's size: the hit capsule of its own NpcParam row is scaled with it (hitHeight +14, hitRadius +18, hitYOffset +20,
    /// chrHitHeight +154, chrHitRadius +158 - all floats). The model itself is scaled live by the engine.</summary>
    void ScaleHitbox(long row, double scale)
    {
        foreach (int off in new int[] { 0x14, 0x18, 0x20, 0x154, 0x158 })
        {
            float? v = G.ReadF32(row + off);
            if (v.HasValue && v.Value > 0) G.WriteF32(row + off, (float)(v.Value * scale));
        }
    }

    /// <summary>Copy the AI's NpcParam row into this build's own spare row (the spare row keeps its own nameId).</summary>
    NpcSlotDef ApplyNpcSlot(Build b, int aiParam)
    {
        Dictionary<int, long> rows = RowsOf(6, false);
        if (rows == null || !rows.ContainsKey(aiParam)) return null;
        long baseT = E.Prm.TableBase(6);
        int sz = RowSizeOf(6, rows, baseT);
        if (sz == 0) return null;
        NpcSlotDef slot;
        Touch(b.Name);
        if (!npcSlotOf.TryGetValue(b.Name, out slot))
        {
            HashSet<int> used = new HashSet<int>();
            foreach (NpcSlotDef v in npcSlotOf.Values) used.Add(v.Id);
            int want = CleanName(b).Length;
            NpcSlotDef fit = null, longest = null;                // NPC_SLOTS is longest-first
            foreach (NpcSlotDef sl in NPC_SLOTS)
            {
                if (!rows.ContainsKey(sl.Id) || used.Contains(sl.Id)) continue;
                if (longest == null) longest = sl;
                if (sl.Text.Length >= want) fit = sl;             // keeps going: the last one that fits is the shortest
            }
            slot = fit ?? longest;
            if (slot == null)
            {
                // none free: take over the row of a build with nothing alive or queued (one whose text is long enough if there is one)
                string victim = Victim<NpcSlotDef>(npcSlotOf, b.Name, delegate (NpcSlotDef d) { return d.Text.Length >= want; });
                if (victim != null && rows.ContainsKey(npcSlotOf[victim].Id))
                {
                    slot = npcSlotOf[victim];
                    npcSlotOf.Remove(victim);
                }
            }
            if (slot != null) npcSlotOf[b.Name] = slot;
        }
        if (slot == null) return null;
        long a = rows[slot.Id];
        if (!npcBackups.ContainsKey(slot.Id))
        {
            byte[] bytes = G.Read(a, sz);
            if (bytes == null) return null;
            npcBackups[slot.Id] = new KeyValuePair<long, byte[]>(a, bytes);
        }
        byte[] src = G.Read(rows[aiParam], sz);
        if (src == null) return null;
        int nameId = G.ReadI32(a + 0xC) ?? 0;
        G.Write(a, src);
        G.WriteI32(a + 0xC, nameId);
        if (b.Scale.HasValue && Math.Abs(b.Scale.Value - 1.0) > 0.0005) ScaleHitbox(a, b.Scale.Value);
        return slot;
    }

    // ---------------------------------------------------------------- Ash of War
    // The weapon row of the equipped weapon is patched (a CharaInit row only holds a weapon id). Which field holds the art is
    // detected at run time from the game's own weapon rows, never assumed. Weapon row +0x198 is swordArtsParamId.
    uint[] WepInts(long a)
    {
        byte[] t = G.Read(a + 0x180, 0x40);
        if (t == null) return null;
        uint[] o = new uint[16];
        for (int i = 0; i < 16; i++) o[i] = BitConverter.ToUInt32(t, i * 4);
        return o;
    }

    public AshLayout GetAshLayout()
    {
        if (ashLay != null) return ashLay;
        Dictionary<int, long> weps = RowsOf(0, false), gems = RowsOf(154, false);
        if (weps == null || gems == null) return null;                // try again later
        HashSet<uint> artSet = new HashSet<uint>();
        foreach (long g in gems.Values)
        {
            int? art = G.ReadI32(g + 0x18);
            if (art.HasValue && art.Value > 0) artSet.Add((uint)art.Value);
        }
        int[] cnt = new int[16];
        int n = 0;
        foreach (KeyValuePair<int, long> kv in weps)
        {
            if (kv.Key >= 1000000 && kv.Key % 100 == 0)
            {
                uint[] v = WepInts(kv.Value);
                if (v == null) continue;
                n++;
                for (int i = 0; i < 16; i++) if (v[i] > 0 && artSet.Contains(v[i])) cnt[i]++;
            }
        }
        int def = (ART_OFF - 0x180) / 4;
        int use = def;
        bool detected = true;
        if (cnt[def] < 20)                                           // the usual field does not look right: take the best one
        {
            int bi = -1, bn = 0;
            for (int i = 0; i < 16; i++) if (cnt[i] > bn) { bi = i; bn = cnt[i]; }
            if (bi >= 0 && bn >= 20) use = bi; else detected = false;
        }
        AshLayout l = new AshLayout();
        l.Arts = 0x180 + 4 * use; l.Detected = detected; l.Hits = cnt[use]; l.Rows = n;
        ashLay = l;
        return l;
    }

    string WeaponName(int id)
    {
        foreach (string k in new string[] { "weapons", "shields" })
        {
            PickCat c;
            string n;
            if (Cat.TryGetValue(k, out c) && c.By.TryGetValue(id, out n)) return n;
        }
        return "weapon " + id;
    }

    /// <summary>The picker entries of unique_ash_of_war.json. They need no running game: the entry's id is UNIQW + the listed
    /// weapon id, and the art id is read from that weapon's row only when the build is applied.</summary>
    public List<PickEntry> JsonUniques()
    {
        List<PickEntry> res = new List<PickEntry>();
        PickCat jc;
        if (!Cat.TryGetValue("uniques", out jc)) return res;
        Dictionary<int, PickEntry> byW = new Dictionary<int, PickEntry>();
        foreach (PickEntry j in jc.List)
        {
            string label = string.IsNullOrWhiteSpace(j.Name) || j.Name == j.Id.ToString() ? null : j.Name.Trim();
            PickEntry prev;
            if (byW.TryGetValue(j.Id, out prev))                 // same weapon listed twice: one row, names merged
            {
                if (!prev.Beh.HasValue && j.Beh.HasValue)
                {
                    prev.Beh = j.Beh;
                    if (j.Beh.Value > 0) { prev.Src = j.Beh.Value; prev.Name = prev.Name.Replace("(" + WeaponName(j.Id) + ")", "(" + WeaponName(j.Beh.Value) + ")"); prev.LName = prev.Name.ToLowerInvariant(); }
                }
                if (label != null && !prev.Skills.Contains(label))
                {
                    prev.Skills.Add(label);
                    prev.Name = prev.Name.Replace("Unique skill", label);
                    if (!prev.Name.Contains(label)) prev.Name = label + " / " + prev.Name;
                    prev.LName = prev.Name.ToLowerInvariant();
                }
                continue;
            }
            PickEntry e = new PickEntry();
            int owner = (j.Beh.HasValue && j.Beh.Value > 0) ? j.Beh.Value : j.Id;      // weaponID = the weapon that owns the skill
            e.Id = UNIQW + j.Id;
            e.Src = owner;
            e.Beh = j.Beh;
            e.Name = (label ?? "Unique skill") + " (" + WeaponName(owner) + ")";
            if (label != null) e.Skills.Add(label);
            e.LName = e.Name.ToLowerInvariant();
            byW[j.Id] = e;
            res.Add(e);
        }
        res.Sort(delegate (PickEntry x, PickEntry y) { return string.CompareOrdinal(x.LName, y.LName); });
        return res;
    }

    /// <summary>Unique weapon skills (Waterfowl Dance, Corpse Piler ...) are not Ash of War items: they are only the art id in the
    /// weapon row's +0x198. Their picker id is UNIQ + art id.</summary>
    public PickCat BuildUniques(out int missing)
    {
        missing = 0;
        if (uniq != null) { missing = uniqMissing; return uniq; }
        Dictionary<int, long> weps = RowsOf(0, false), gems = RowsOf(154, false);
        AshLayout lay = GetAshLayout();
        if (weps == null || gems == null || lay == null) return null;
        Dictionary<int, long> live = null;
        PickCat res = new PickCat();
        Dictionary<uint, PickEntry> byArt = new Dictionary<uint, PickEntry>();
        int miss = 0;
        Action<int, string> add = delegate (int srcId, string skill)
        {
            long row;
            if (!weps.TryGetValue(srcId, out row))
            {
                if (live == null) live = RowsOf(0, true) ?? new Dictionary<int, long>();
                if (!live.TryGetValue(srcId, out row)) { miss++; return; }
            }
            int? artI = G.ReadI32(row + lay.Arts);
            uint art = artI.HasValue ? (uint)artI.Value : 0;
            if (art == 0) { miss++; return; }
            string label = !string.IsNullOrEmpty(skill) ? skill : null;
            PickEntry prev;
            if (byArt.TryGetValue(art, out prev))                    // same art listed twice: keep one row, merge the names
            {
                if (label != null && !prev.Skills.Contains(label))
                {
                    prev.Skills.Add(label);
                    prev.Name = prev.Name + " / " + label;
                    prev.LName = prev.Name.ToLowerInvariant();
                }
                return;
            }
            PickEntry e = new PickEntry();
            e.Id = UNIQ + (int)art;
            e.Name = (label ?? "Unique skill") + " (" + WeaponName(srcId) + ")";
            e.Wt = G.ReadI16(row + 0x1A6);
            e.Src = srcId;
            if (label != null) e.Skills.Add(label);
            e.LName = e.Name.ToLowerInvariant();
            byArt[art] = e;
            res.List.Add(e);
            res.By[e.Id] = e.Name;
        };
        PickCat jc;
        if (Cat.TryGetValue("uniques", out jc) && jc.List.Count > 0)
        {
            foreach (PickEntry j in jc.List) add(j.Id, j.Name);
        }
        else
        {
            HashSet<uint> artSet = new HashSet<uint>();
            foreach (long g in gems.Values)
            {
                int? a = G.ReadI32(g + 0x18);
                if (a.HasValue && a.Value > 0) artSet.Add((uint)a.Value);
            }
            List<int> ids = new List<int>();
            foreach (int id in weps.Keys) if (id >= 1000000 && id % 1000 == 0) ids.Add(id);
            ids.Sort();
            foreach (int id in ids)
            {
                int? a = G.ReadI32(weps[id] + lay.Arts);
                uint art = a.HasValue ? (uint)a.Value : 0;
                if (art > 0 && !artSet.Contains(art)) add(id, null);
            }
        }
        res.List.Sort(delegate (PickEntry x, PickEntry y) { return string.CompareOrdinal(x.LName, y.LName); });
        uniq = res;
        uniqMissing = miss;
        missing = miss;
        return res;
    }

    int uniqMissing;

    public string AshName(int a)
    {
        if (a >= UNIQW)
        {
            foreach (PickEntry e in JsonUniques()) if (e.Id == a) return e.Name;
            return "unique skill of weapon " + (a - UNIQW);
        }
        if (a >= UNIQ)
        {
            int m;
            PickCat u = BuildUniques(out m);
            string n;
            if (u != null && u.By.TryGetValue(a, out n)) return n;
            return "unique art " + (a - UNIQ);
        }
        PickCat c;
        string nm;
        if (Cat.TryGetValue("ashes", out c) && c.By.TryGetValue(a, out nm)) return nm;
        return a.ToString();
    }

    /// <summary>Writes the ash's art id into the weapon row and every other level of the same weapon (base .. base + 25).</summary>
    bool SetAsh(int weaponId, int gemId, out string err, out string warn)
    {
        err = null; warn = null;
        AshLayout lay = GetAshLayout();
        if (lay == null) { err = "could not work out where a weapon row keeps its art (nothing written)"; return false; }
        Dictionary<int, long> weps = RowsOf(0, false), gems = RowsOf(154, false);
        if (weps == null) { err = "weapon param table not found"; return false; }
        int art;
        short? donorWt = null;
        string behFrom = null;
        int? donorVar = null;                                         // donor weapon's behaviorVariationId (+4): the BehaviorParam rows of a unique skill's attacks hang off it
        if (gemId >= UNIQW)                                           // unique skill listed by weapon id: read the art off that weapon
        {
            int src = gemId - UNIQW;
            PickEntry je0 = null;
            foreach (PickEntry je in JsonUniques()) if (je.Id == gemId) { je0 = je; break; }
            // "weaponID" in unique_ash_of_war.json = the weapon that really owns the skill: its name, its art and its behaviour set are used.
            // Without it (or when it is 0) the entry's own "id" weapon is the owner.
            bool hasOwner = je0 != null && je0.Beh.HasValue && je0.Beh.Value > 0;
            int owner = hasOwner ? je0.Beh.Value : src;
            long drow;
            if (!weps.TryGetValue(owner, out drow))
            {
                Dictionary<int, long> lv = RowsOf(0, true);
                if (lv == null || !lv.TryGetValue(owner, out drow)) { err = (hasOwner ? "weaponID " + owner + " (unique_ash_of_war.json)" : "weapon " + owner + " (source of the unique skill)") + " not found in this game version"; return false; }
            }
            art = OrigI32(drow + lay.Arts);
            long artRow = drow;
            if (art == 0 && owner != src)                              // the owner has no skill: fall back to the entry's own weapon for the art only
            {
                long r2;
                if (weps.TryGetValue(src, out r2) || (RowsOf(0, true) ?? new Dictionary<int, long>()).TryGetValue(src, out r2)) { art = OrigI32(r2 + lay.Arts); artRow = r2; }
            }
            if (art == 0) { err = "weapon " + owner + " has no weapon skill in this game version"; return false; }
            donorWt = G.ReadI16(drow + 0x1A6);
            if (je0 != null && je0.Beh.HasValue && je0.Beh.Value <= 0) { donorVar = null; behFrom = "weaponID 0: the weapon's own behaviour set is left alone"; }
            else
            {
                donorVar = OrigI32(drow + 4);                          // the owner's behaviour set: the BehaviorParam rows of its skill hang off it
                behFrom = hasOwner ? "weaponID " + owner + " from unique_ash_of_war.json" : null;
            }
        }
        else if (gemId >= UNIQ)                                       // unique weapon skill: the art id itself
        {
            art = gemId - UNIQ;
            int m;
            PickCat u = BuildUniques(out m);
            if (u != null)
                foreach (PickEntry e in u.List)
                    if (e.Id == gemId)
                    {
                        donorWt = e.Wt;
                        long dr2;
                        if (weps.TryGetValue(e.Src, out dr2)) donorVar = OrigI32(dr2 + 4);
                        break;
                    }
        }
        else
        {
            long g;
            if (gems == null || !gems.TryGetValue(gemId, out g)) { err = "Ash of War " + gemId + " not found in this game version"; return false; }
            art = G.ReadI32(g + 0x18) ?? 0;
        }
        int baseId = weaponId - weaponId % 100;
        Func<Dictionary<int, long>, bool> has = delegate (Dictionary<int, long> t)
        {
            for (int id = baseId; id <= baseId + 25; id++) if (t.ContainsKey(id)) return true;
            return false;
        };
        if (!has(weps))                                               // cached table may be stale / incomplete: reload it live
        {
            Dictionary<int, long> live = RowsOf(0, true);
            if (live != null && has(live)) weps = live;
        }
        int n = 0, verified = 0;
        long firstRow = 0;
        for (int id = baseId; id <= baseId + 25; id++)
        {
            long w;
            if (!weps.TryGetValue(id, out w)) continue;
            if (firstRow == 0) firstRow = w;
            long key = w + lay.Arts;
            if (!ashBackups.ContainsKey(key)) ashBackups[key] = G.ReadI32(key) ?? 0;
            G.WriteI32(key, art);
            if (donorVar.HasValue && donorVar.Value > 0)                // without the donor's behaviour set the skill animation plays but never hits
            {
                if (!ashBackups.ContainsKey(w + 4)) ashBackups[w + 4] = G.ReadI32(w + 4) ?? 0;
                G.WriteI32(w + 4, donorVar.Value);
                if (G.ReadI32(w + 4) != donorVar.Value) { err = "the game did not accept the behaviour set for weapon row " + id + " (written " + donorVar.Value + ", read back " + G.ReadI32(w + 4) + ")"; return false; }
                verified++;
            }
            n++;
        }
        if (n == 0) { err = string.Format("no weapon rows {0}..{1} exist (weapon {2})", baseId, baseId + 25, weaponId); return false; }
        if (donorWt.HasValue && firstRow != 0 && G.ReadI16(firstRow + 0x1A6) != donorWt)
            warn = "unique skill from another weapon class - it only works if this weapon has moves for it";
        if (donorVar.HasValue && donorVar.Value > 0)
            warn = (warn != null ? warn + "; " : "") + "weapon behaviour set copied from " + (behFrom ?? "the skill's weapon") + " (variation " + donorVar.Value + ", read back OK on " + verified + " weapon rows), so normal attacks of this weapon use that weapon's damage rows too";
        else if (behFrom != null)
            warn = (warn != null ? warn + "; " : "") + behFrom;
        return true;
    }

    string ApplyAshes(Build b)
    {
        int ok = 0;
        string bad = null, warned = null;
        for (int i = 0; i < SL.Count; i++)
        {
            SlotDef d = SL[i];
            int gem, wid;
            if (d.Kind == "hand" && b.A.TryGetValue(i, out gem) && b.S.TryGetValue(i, out wid))
            {
                string err, warn;
                if (SetAsh(wid, gem, out err, out warn)) { ok++; warned = warned ?? warn; }
                else bad = err;
            }
        }
        if (bad != null) return "Ash of War: " + bad;
        if (ok > 0)
        {
            AshLayout lay = ashLay;
            return string.Format("Ash of War set on {0} weapon(s) (art field +{1:X}{2})", ok, lay != null ? lay.Arts : 0,
                (lay != null && !lay.Detected) ? ", not verified" : "") + (warned != null ? "; note: " + warned : "");
        }
        return null;
    }

    /// <summary>Text for the "Ash debug" button: what the weapon rows really contain.</summary>
    public string AshReport(Build b)
    {
        List<string> o = new List<string>();
        Dictionary<int, long> weps = RowsOf(0, false), gems = RowsOf(154, false);
        o.Add("weapon rows: " + (weps != null ? "found" : "NOT found") + "   gem rows: " + (gems != null ? "found" : "NOT found"));
        ashLay = null; uniq = null;
        AshLayout lay = GetAshLayout();
        o.Add(lay != null ? string.Format("art field +{0:X} ({1}: {2} of {3} base weapon rows match a gem's art)", lay.Arts,
                                lay.Detected ? "verified" : "NOT verified", lay.Hits, lay.Rows)
                          : "NOTHING detected (weapon or gem rows missing)");
        if (!string.IsNullOrEmpty(UniqueFileInfo)) o.Add(UniqueFileInfo);
        int miss;
        PickCat u = BuildUniques(out miss);
        o.Add(u != null ? string.Format("unique skills: {0} listed, {1} entries skipped (weapon missing in this game version)  [{2}]",
                                u.List.Count, miss, Cat.ContainsKey("uniques") ? "unique_ash_of_war.json" : "game scan")
                        : "unique skills: not built yet");
        Dictionary<int, long> live = RowsOf(0, true);
        Func<Dictionary<int, long>, int, string> levels = delegate (Dictionary<int, long> t, int bs)
        {
            List<int> s = new List<int>();
            if (t != null) for (int id = bs; id <= bs + 25; id++) if (t.ContainsKey(id)) s.Add(id - bs);
            return s.Count == 0 ? "none" : (s.Count + " levels, +" + s[0] + "..+" + s[s.Count - 1]);
        };
        List<int> ids = new List<int> { 1000000, 2000000, 9000000 };
        for (int i = 0; i < SL.Count; i++) if (SL[i].Kind == "hand" && b.S.ContainsKey(i)) ids.Add(b.S[i]);
        o.Add("");
        foreach (int id in ids)
        {
            int bs = id - id % 100;
            long a = 0;
            for (int l = 0; l <= 25 && a == 0; l++)
            {
                long v;
                if (weps != null && weps.TryGetValue(bs + l, out v)) a = v;
                else if (live != null && live.TryGetValue(bs + l, out v)) a = v;
            }
            o.Add(string.Format("weapon {0} (base {1}): cached rows {2}, live rows {3}", id, bs, levels(weps, bs), levels(live, bs)));
            if (a != 0 && lay != null)
            {
                int art = G.ReadI32(a + lay.Arts) ?? 0;
                byte? gm = G.ReadU8(a + 0x241), mc = G.ReadU8(a + 0xE7);
                o.Add("   behaviorVariationId (+4) = " + (G.ReadI32(a + 4) ?? -1));
                o.Add(string.Format("   art@+{0:X} = {1}, wepType = {2}, gemMountType = {3}, wepmotionCategory = {4}", lay.Arts,
                    (uint)art, (int)(G.ReadI16(a + 0x1A6) ?? -1), gm.HasValue ? (int)gm.Value : -1, mc.HasValue ? (int)mc.Value : -1));
            }
        }
        o.Add("");
        for (int i = 0; i < SL.Count; i++)
        {
            int gid;
            if (SL[i].Kind == "hand" && b.A.TryGetValue(i, out gid))
            {
                long g = 0;
                if (gems != null) gems.TryGetValue(gid, out g);
                if (gid >= UNIQ)
                {
                    PickEntry de = null;
                    if (gid >= UNIQW)
                    {
                        o.Add(string.Format("ash {0}: unique weapon skill {1}, entry id {2}", gid, AshName(gid), gid - UNIQW));
                        foreach (PickEntry e in JsonUniques()) if (e.Id == gid) { de = e; break; }
                        if (de != null)
                            o.Add("   owner weapon: " + (!de.Beh.HasValue ? "the entry's id weapon (no weaponID in unique_ash_of_war.json)" : de.Beh.Value <= 0 ? "the entry's id weapon (weaponID 0: behaviour left alone)" : "weaponID " + de.Beh.Value + " (" + WeaponName(de.Beh.Value) + ")"));
                    }
                    else
                    {
                        o.Add(string.Format("ash {0}: unique weapon skill {1}, art id {2}", gid, AshName(gid), gid - UNIQ));
                        int m2; PickCat uc = BuildUniques(out m2);
                        if (uc != null) foreach (PickEntry e in uc.List) if (e.Id == gid) { de = e; break; }
                    }
                    int tw; long dr = 0, tr = 0;
                    if (de != null && b.S.TryGetValue(i, out tw))
                    {
                        Dictionary<int, long> wl = weps ?? live;
                        if (wl != null) { wl.TryGetValue(de.Src, out dr); wl.TryGetValue(tw, out tr); }
                        if (dr == 0 && live != null) live.TryGetValue(de.Src, out dr);
                        if (tr == 0 && live != null) live.TryGetValue(tw, out tr);
                        if (dr != 0 && tr != 0)
                        {
                            o.Add(string.Format("   donor weapon {0} vs your weapon {1}: 32-bit fields that differ in +180..+1BF (offset: donor / yours)", de.Src, tw));
                            byte[] dd = G.Read(dr + 0x180, 0x40), tt = G.Read(tr + 0x180, 0x40);
                            if (dd != null && tt != null)
                                for (int k = 0; k < 16; k++)
                                {
                                    uint x = BitConverter.ToUInt32(dd, k * 4), y = BitConverter.ToUInt32(tt, k * 4);
                                    if (x != y) o.Add(string.Format("      +{0:X}: {1:X8} / {2:X8}", 0x180 + k * 4, x, y));
                                }
                        }
                        else o.Add("   (donor or target weapon row not found for the field comparison)");
                    }
                }
                else if (g != 0)
                {
                    byte[] m = G.Read(g + 0x38, 6);
                    int art = G.ReadI32(g + 0x18) ?? 0;
                    o.Add(string.Format("ash {0}: row found, art (+18) = {1}, canMountWep bytes +38..+3D = {2}", gid, (uint)art,
                        m != null ? BitConverter.ToString(m).Replace('-', ' ') : "?"));
                }
                else o.Add(string.Format("ash {0}: ROW NOT FOUND", gid));
            }
        }
        return string.Join("\n", o);
    }

    /// <summary>Puts every borrowed game row back to its original value.</summary>
    public int RestoreAll()
    {
        int n = 0;
        if (E == null) return 0;
        try
        {
            foreach (KeyValuePair<long, byte[]> bk in npcBackups.Values) G.Write(bk.Key, bk.Value);
            npcBackups.Clear();
        }
        catch (Exception) { }
        try
        {
            foreach (KeyValuePair<long, int> kv in ashBackups) G.WriteI32(kv.Key, kv.Value);
            ashBackups.Clear();
        }
        catch (Exception) { }
        try { RestoreNames(); } catch (Exception) { }
        try { n += RestoreFaces(); } catch (Exception) { }
        foreach (KeyValuePair<long, byte[]> bk in backups.Values) { G.Write(bk.Key, bk.Value); n++; }
        backups.Clear();
        return n;
    }

    /// <summary>Called when the game goes away: the borrowed rows are gone with it.</summary>
    public void ForgetGame()
    {
        npcBackups.Clear(); ashBackups.Clear(); backups.Clear();
        nameBackups = new Dictionary<string, Dictionary<long, byte[]>>();
        nameKeys = new Dictionary<string, string>();
        nameMsgs = new Dictionary<string, string>();
        nameNew = new Dictionary<string, byte[]>();
        slotOf.Clear(); npcSlotOf.Clear(); sizes.Clear(); size = 0;
        ashLay = null; uniq = null;
        ForgetFaces();
        E = null;
    }

    // ---------------------------------------------------------------- hints / names
    public List<string> Warnings(Build b)
    {
        List<string> o = new List<string>();
        bool hasSpell = false;
        for (int i = 0; i < SL.Count; i++) if (SL[i].Kind == "spell" && b.S.ContainsKey(i)) hasSpell = true;
        if (hasSpell)
        {
            bool cat = false;
            for (int i = 0; i < SL.Count; i++)
            {
                if (SL[i].Kind == "hand" && b.S.ContainsKey(i))
                {
                    string nm = NameOf(SL[i], b.S[i]);
                    if (nm.Contains("Staff") || nm.Contains("staff") || nm.Contains("Seal") || nm.Contains("seal")
                        || nm.Contains("Scepter") || nm.Contains("scepter")) cat = true;
                }
            }
            if (!cat) o.Add("spells need a staff or seal in a hand");
        }
        return o;
    }

    public static List<string[]> CatsOf(SlotDef d, bool forPicker)
    {
        List<string[]> l = new List<string[]>();
        if (d.Kind == "hand")
        {
            l.Add(new string[] { "Weapons", "weapons" }); l.Add(new string[] { "Shields", "shields" });
            if (forPicker) l.Add(new string[] { "Ashes of War", "ashes" });
            return l;
        }
        if (d.Kind == "armor") { l.Add(new string[] { "Armor", "armors" }); return l; }
        if (d.Kind == "talisman") { l.Add(new string[] { "Talismans", "talismans" }); return l; }
        if (d.Kind == "spell") { l.Add(new string[] { "Sorceries", "spells" }); l.Add(new string[] { "Incantations", "incantations" }); return l; }
        l.Add(new string[] { "Items", "items" });
        return l;
    }

    public string NameOf(SlotDef d, int id)
    {
        foreach (string[] c in CatsOf(d, false))
        {
            PickCat cat;
            if (!Cat.TryGetValue(c[1], out cat)) continue;
            string n;
            if (cat.By.TryGetValue(id, out n)) return n;
            if (d.Kind == "hand")
            {
                int baseId = id - id % 100;
                if (cat.By.TryGetValue(baseId, out n)) return n + ((id % 100 > 0) ? " +" + (id % 100) : "");
            }
        }
        return "(ID not in the json lists)";
    }

    // ---------------------------------------------------------------- summon
    public void Summon(Build b0, string mode, double dist, bool god, double? uiTeam, int count)
    {
        if (E == null) return;
        if (!E.EnsureSpawner()) return;
        Build b = b0.Copy();                              // later edits never touch a character that is already queued
        if (string.IsNullOrEmpty(b.Name)) { E.StatusCb("Give the build a name first.", "bad"); return; }
        string err, note;
        NpcEntry t = Template(b, out err, out note);
        if (t == null) { E.StatusCb(err, "bad"); return; }
        double hm = b.Hp;
        if (hm <= 0) hm = 1;
        JobOpts o = new JobOpts();
        o.Dist = Math.Max(2, dist); o.HpMult = hm; o.God = god;
        o.Team = b.Team.HasValue ? (double?)b.Team.Value : uiTeam;
        E.QueueSummon(t, mode, count, o);
        List<string> w = Warnings(b);
        if (note != null) w.Add(note);
        if (count > Engine.MAX_COPIES) w.Add("one request is capped at " + Engine.MAX_COPIES + " copies, press Summon again for more");
        E.StatusCb(string.Format("Summoning {0} x {1} as {2}...{3}", Math.Max(1, Math.Min(Engine.MAX_COPIES, count)), b.Name,
                                 Catalog.ModeName(mode), w.Count > 0 ? "  Note: " + string.Join("; ", w) + "." : ""),
                   w.Count > 0 ? "info" : null);
    }
}
