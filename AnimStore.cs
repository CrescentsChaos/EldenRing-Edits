using System.Text;

namespace ERNPCedits;

/// <summary>Which object of npc.json an animation list belongs to: the entry itself, one of its phases, or one of its companions.</summary>
internal sealed class AnimTarget
{
    public string Root;                           // the entry's name in npc.json
    public int Phase = 1;                         // 1 = the entry itself, 2 = "phase2", 3 = "phase3" ...
    public string With;                           // name of the "with" companion, or null
    public int Param, Think, Chr;                 // only used to create the entry when npc.json does not have it yet

    public string Key { get { return Root + "|" + Phase + "|" + With; } }
    public string Label
    {
        get { return Root + (Phase > 1 ? " (phase " + Phase + ")" : "") + (With != null ? " / " + With : ""); }
    }
}

internal sealed class SavedAnim { public int Id; public string Name; }

/// <summary>The animation library kept INSIDE npc.json, next to the character it belongs to:
///
///   "Messmer the Impaler": {
///     "param": 53100000, "think": 53100000, "chr": "c5310",
///     "anim": {
///       "stuck": [], "play": [], "delay": 2,
///       "saved": [ { "id": 3000, "name": "Spawn" }, { "id": 20010, "name": "" } ]      &lt;- written by ERedits
///     },
///     "phase2": { ..., "anim": { ..., "saved": [ ... ] } }                          &lt;- phase 2 animations
///   }
///
/// Add  "locked": true  to an "anim" object and ERedits stops adding or renaming animations there (the entry's lock also covers its phases and
/// companions unless they say "locked": false). "saved" is kept sorted by id.
/// "saved" never changes how the character is summoned (the engine only reads "stuck" / "play" / "delay"). The names are yours:
/// type one in the Manage tab (Name box + Save anim) or edit the file by hand. Everything else in npc.json is kept as it is.</summary>
internal sealed class AnimStore
{
    public Func<string> PathProvider;             // the npc.json that is in use (a path that may not exist yet)
    public Action<string, string> Say;            // (message, kind)

    sealed class Pending { public AnimTarget T; public List<int> Ids = new List<int>(); }
    readonly Dictionary<string, Pending> pending = new Dictionary<string, Pending>();
    string lastError;
    bool backedUp;
    public bool LastLocked;                       // the last Add was refused because the target is locked

    // ------------------------------------------------------------------ public API
    /// <summary>Remembers an id seen in a fight; it is written by Tick / Flush.</summary>
    public void Queue(AnimTarget t, int id)
    {
        Pending p;
        if (!pending.TryGetValue(t.Key, out p)) { p = new Pending(); p.T = t; pending[t.Key] = p; }
        if (!p.Ids.Contains(id)) p.Ids.Add(id);
    }

    public void Tick(int tick)
    {
        if (pending.Count > 0 && tick % 50 == 0) Flush();          // every 5 seconds, only when something new was seen
    }

    public void Flush()
    {
        if (pending.Count == 0) return;
        List<Pending> list = new List<Pending>(pending.Values);
        pending.Clear();
        foreach (Pending p in list)
        {
            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();
            foreach (int id in p.Ids) items.Add(new KeyValuePair<int, string>(id, null));
            string msg;
            bool ok = Add(p.T, items, out msg);
            if (!ok && !LastLocked && msg != lastError) Report(msg, "bad");
            lastError = ok ? null : msg;
        }
    }

    /// <summary>Adds the ids (and names) to the target's "saved" list and writes npc.json. A null / empty name keeps the old name.</summary>
    public bool Add(AnimTarget t, IList<KeyValuePair<int, string>> items, out string msg)
    {
        msg = null; LastLocked = false;
        string path = FilePath();
        object top;
        if (!LoadTop(path, out top, out msg)) return false;
        Action<object> replaceRoot;
        Dictionary<string, object> root = FindRoot(top, t.Root, t.Phase == 1 && t.With == null, t, out replaceRoot, out msg);
        if (root == null) return false;
        Dictionary<string, object> target = Resolve(root, t, out msg);
        if (target == null) return false;
        if (LockedOf(root, target))
        {
            LastLocked = true;
            msg = t.Label + " is locked (\"locked\": true in its anim object in npc.json): nothing was saved. Press Lock / unlock to allow saving again.";
            return false;
        }
        List<object> saved = SavedList(target, true);
        int added = 0, named = 0;
        foreach (KeyValuePair<int, string> kv in items)
        {
            Dictionary<string, object> hit = null;
            for (int i = 0; i < saved.Count; i++)
            {
                Dictionary<string, object> d = EntryOf(saved[i]);
                if (d == null) continue;
                int? id = Json.Int(Json.Get(d, "id"));
                if (id.HasValue && id.Value == kv.Key) { hit = d; saved[i] = d; break; }
            }
            bool hasName = !string.IsNullOrWhiteSpace(kv.Value);
            if (hit == null)
            {
                hit = new Dictionary<string, object>();
                hit["id"] = (double)kv.Key;
                hit["name"] = hasName ? kv.Value.Trim() : "";
                saved.Add(hit);
                added++;
                if (hasName) named++;
            }
            else if (hasName && Json.Text(Json.Get(hit, "name")) != kv.Value.Trim())
            {
                hit["name"] = kv.Value.Trim();
                named++;
            }
        }
        SortSaved(saved);
        if (added == 0 && named == 0) { msg = "Nothing new to save for " + t.Label + " (those animations are already in npc.json)."; return true; }
        if (!WriteTop(path, top, out msg)) return false;
        msg = string.Format("{0}: {1} new animation{2}{3} saved to {4}.", t.Label, added, added == 1 ? "" : "s",
            named > 0 ? ", " + named + " named" : "", Path.GetFileName(path));
        return true;
    }

    /// <summary>True when the target's anim object (or, failing that, its entry's) says "locked": true.</summary>
    public bool IsLocked(AnimTarget t)
    {
        try
        {
            string path = FilePath();
            object top; string msg;
            if (!File.Exists(path) || !LoadTop(path, out top, out msg)) return false;
            Action<object> rep;
            Dictionary<string, object> root = FindRoot(top, t.Root, false, t, out rep, out msg);
            if (root == null) return false;
            Dictionary<string, object> target = Resolve(root, t, out msg, false);
            return target != null && LockedOf(root, target);
        }
        catch (Exception) { return false; }
    }

    /// <summary>Writes "locked": true / false into the target's anim object.</summary>
    public bool SetLocked(AnimTarget t, bool locked, out string msg)
    {
        msg = null;
        string path = FilePath();
        object top;
        if (!LoadTop(path, out top, out msg)) return false;
        Action<object> rep;
        Dictionary<string, object> root = FindRoot(top, t.Root, t.Phase == 1 && t.With == null, t, out rep, out msg);
        if (root == null) return false;
        Dictionary<string, object> target = Resolve(root, t, out msg);
        if (target == null) return false;
        SavedList(target, true);                                   // makes sure the anim object exists
        foreach (string k in AnimKeys)
        {
            Dictionary<string, object> anim = target.ContainsKey(k) ? target[k] as Dictionary<string, object> : null;
            if (anim == null) continue;
            anim.Remove("lock");
            anim["locked"] = locked;
            break;
        }
        if (!WriteTop(path, top, out msg)) return false;
        msg = t.Label + (locked ? ": animation saving is LOCKED (\"locked\": true in npc.json)." : ": animation saving is unlocked.");
        return true;
    }

    static bool? LockOf(Dictionary<string, object> target)
    {
        foreach (string k in AnimKeys)
        {
            Dictionary<string, object> a = target.ContainsKey(k) ? target[k] as Dictionary<string, object> : null;
            if (a == null) continue;
            foreach (string lk in new string[] { "locked", "lock" })
            {
                object v;
                if (!a.TryGetValue(lk, out v)) continue;
                if (v is bool) return (bool)v;
                double? n = Json.Num(v);
                if (n.HasValue) return n.Value != 0;
                string s = (v as string ?? "").Trim().ToLowerInvariant();
                return s == "true" || s == "yes" || s == "on";
            }
        }
        return null;
    }

    static bool LockedOf(Dictionary<string, object> root, Dictionary<string, object> target)
    {
        bool? own = LockOf(target);
        if (own.HasValue) return own.Value;
        if (!object.ReferenceEquals(root, target)) { bool? r = LockOf(root); if (r.HasValue) return r.Value; }
        return false;
    }

    static int IdOf(object o)
    {
        Dictionary<string, object> d = EntryOf(o);
        int? id = d != null ? Json.Int(Json.Get(d, "id")) : null;
        return id ?? int.MaxValue;
    }

    /// <summary>Sorts a "saved" list by animation id (a stable sort: unreadable entries stay at the end).</summary>
    static void SortSaved(List<object> saved)
    {
        List<KeyValuePair<int, object>> tmp = new List<KeyValuePair<int, object>>();
        foreach (object o in saved) tmp.Add(new KeyValuePair<int, object>(IdOf(o), o));
        List<KeyValuePair<int, object>> sorted = new List<KeyValuePair<int, object>>(System.Linq.Enumerable.OrderBy(tmp, x => x.Key));
        saved.Clear();
        foreach (KeyValuePair<int, object> kv in sorted) saved.Add(kv.Value);
    }

    /// <summary>The target's saved animations sorted by id (empty when there are none or the file cannot be read).</summary>
    public List<SavedAnim> Read(AnimTarget t)
    {
        List<SavedAnim> r = new List<SavedAnim>();
        try
        {
            string path = FilePath();
            object top; string msg;
            if (!File.Exists(path) || !LoadTop(path, out top, out msg)) return r;
            Action<object> rep;
            Dictionary<string, object> root = FindRoot(top, t.Root, false, t, out rep, out msg);
            if (root == null) return r;
            Dictionary<string, object> target = Resolve(root, t, out msg, false);
            if (target == null) return r;
            List<object> saved = SavedList(target, false);
            foreach (object o in saved)
            {
                Dictionary<string, object> d = EntryOf(o);
                if (d == null) continue;
                int? id = Json.Int(Json.Get(d, "id"));
                if (id.HasValue) r.Add(new SavedAnim { Id = id.Value, Name = (Json.Text(Json.Get(d, "name")) ?? "").Trim() });
            }
        }
        catch (Exception) { }
        r.Sort(delegate (SavedAnim a, SavedAnim b) { return a.Id.CompareTo(b.Id); });
        return r;
    }

    public Dictionary<int, string> Names(AnimTarget t)
    {
        Dictionary<int, string> m = new Dictionary<int, string>();
        foreach (SavedAnim a in Read(t)) if (a.Name != "") m[a.Id] = a.Name;
        return m;
    }

    /// <summary>The id of the saved animation with this name (case does not matter), or null.</summary>
    public int? IdByName(AnimTarget t, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        foreach (SavedAnim a in Read(t))
            if (a.Name != "" && string.Equals(a.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)) return a.Id;
        return null;
    }

    public string FilePath()
    {
        string p = PathProvider != null ? PathProvider() : null;
        return string.IsNullOrEmpty(p) ? Path.Combine(Settings.AppDir(), "data", "npc.json") : p;
    }

    void Report(string m, string k) { if (Say != null) Say(m, k); }

    // ------------------------------------------------------------------ finding the object in npc.json
    static bool LoadTop(string path, out object top, out string msg)
    {
        top = null; msg = null;
        if (!File.Exists(path)) { top = new Dictionary<string, object>(); return true; }          // a new npc.json
        try { top = Json.Parse(File.ReadAllText(path)); }
        catch (Exception e) { msg = "npc.json was not changed: it has a JSON error (" + e.Message + ")."; return false; }
        if (!Json.IsTable(top)) { msg = "npc.json was not changed: the top level must be an object { \"Name\": ... }."; return false; }
        return true;
    }

    static Dictionary<string, object> FindRoot(object top, string name, bool mayCreate, AnimTarget t, out Action<object> replace, out string msg)
    {
        replace = null; msg = null;
        Dictionary<string, object> dict = top as Dictionary<string, object>;
        List<object> list = top as List<object>;
        if (dict != null)
        {
            string key = null;
            if (dict.ContainsKey(name)) key = name;
            else foreach (string k in dict.Keys) if (string.Equals(k, name, StringComparison.OrdinalIgnoreCase)) { key = k; break; }
            if (key == null)
            {
                if (!mayCreate) { msg = "\"" + name + "\" is not in npc.json, so it has nowhere to keep its animations."; return null; }
                Dictionary<string, object> fresh = NewEntry(t);
                dict[name] = fresh;
                return fresh;
            }
            Dictionary<string, object> o = ToObj(dict[key]);
            if (o == null) { msg = "\"" + name + "\" in npc.json has a format that cannot hold animations."; return null; }
            dict[key] = o;
            return o;
        }
        for (int i = 0; i < list.Count; i++)
        {
            Dictionary<string, object> d = list[i] as Dictionary<string, object>;
            if (d == null) continue;
            string n = Json.Text(Json.First(d, "name", "Name"));
            if (n != null && string.Equals(n, name, StringComparison.OrdinalIgnoreCase)) return d;
        }
        if (mayCreate)
        {
            Dictionary<string, object> fresh = NewEntry(t);
            fresh["name"] = name;
            list.Add(fresh);
            return fresh;
        }
        msg = "\"" + name + "\" is not in npc.json, so it has nowhere to keep its animations.";
        return null;
    }

    static Dictionary<string, object> NewEntry(AnimTarget t)
    {
        Dictionary<string, object> e = new Dictionary<string, object>();
        e["param"] = (double)t.Param;
        e["think"] = (double)t.Think;
        e["chr"] = Npcs.ChrStr(t.Chr);
        return e;
    }

    /// <summary>[param, think, chr, phase2] or a bare number -> the object form (an object stays as it is). Null for anything else.</summary>
    static Dictionary<string, object> ToObj(object raw)
    {
        Dictionary<string, object> d = raw as Dictionary<string, object>;
        if (d != null) return d;
        List<object> l = raw as List<object>;
        if (l != null && l.Count > 0)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            string[] names = new string[] { "param", "think", "chr", "phase2" };
            for (int i = 0; i < l.Count && i < names.Length; i++) o[names[i]] = l[i];
            return o;
        }
        if (raw is double)
        {
            Dictionary<string, object> o = new Dictionary<string, object>();
            o["param"] = raw;
            return o;
        }
        return null;
    }

    static Dictionary<string, object> Child(Dictionary<string, object> parent, string key)
    {
        object v;
        if (!parent.TryGetValue(key, out v) || v is bool) return null;
        Dictionary<string, object> o = ToObj(v);
        if (o != null) parent[key] = o;
        return o;
    }

    static Dictionary<string, object> FromPhases(Dictionary<string, object> root, int index)
    {
        List<object> l = Json.Get(root, "phases") as List<object>;
        if (l == null || index < 0 || index >= l.Count) return null;
        Dictionary<string, object> o = ToObj(l[index]);
        if (o != null) l[index] = o;
        return o;
    }

    static readonly string[] WithKeys = new string[] { "with", "companions", "companion", "extra" };

    /// <summary>The object of npc.json that holds the target's "anim": the entry, its phase N, or a companion of either.</summary>
    static Dictionary<string, object> Resolve(Dictionary<string, object> root, AnimTarget t, out string msg, bool strict = true)
    {
        msg = null;
        Dictionary<string, object> cur = root;
        for (int k = 2; k <= t.Phase; k++)
        {
            Dictionary<string, object> nxt = k == 2
                ? (Child(root, "phase2") ?? FromPhases(root, 0))
                : (Child(cur, "phase" + k) ?? Child(root, "phase" + k) ?? FromPhases(root, k - 2));
            if (nxt == null) { msg = "\"" + t.Root + "\" has no phase " + k + " in npc.json."; return null; }
            cur = nxt;
        }
        if (t.With == null) return cur;
        foreach (string key in WithKeys)
        {
            object raw;
            if (!cur.TryGetValue(key, out raw)) continue;
            List<object> items = raw as List<object>;
            if (items == null)
            {
                Dictionary<string, object> one = raw as Dictionary<string, object>;
                if (one != null && Json.First(one, "param", "npc", "id") != null) { items = new List<object> { one }; }
                else continue;
            }
            int byIndex = -1;
            int pos = t.With.LastIndexOf(" companion ", StringComparison.Ordinal);
            int n;
            if (pos >= 0 && int.TryParse(t.With.Substring(pos + 11), out n)) byIndex = n - 1;
            for (int i = 0; i < items.Count; i++)
            {
                Dictionary<string, object> d = items[i] as Dictionary<string, object>;
                if (d == null) continue;
                string nm = Json.Text(Json.Get(d, "name"));
                if (nm != null ? string.Equals(nm, t.With, StringComparison.OrdinalIgnoreCase) : i == byIndex) return d;
            }
        }
        msg = "companion \"" + t.With + "\" of \"" + t.Root + "\" is not in npc.json.";
        return null;
    }

    // ------------------------------------------------------------------ the "anim" object and its "saved" list
    static readonly string[] AnimKeys = new string[] { "anim", "anims", "animation", "animations" };

    static List<object> SavedList(Dictionary<string, object> target, bool create)
    {
        string key = null;
        foreach (string k in AnimKeys) if (target.ContainsKey(k)) { key = k; break; }
        Dictionary<string, object> anim = null;
        if (key != null) anim = target[key] as Dictionary<string, object>;
        if (anim == null)
        {
            if (!create) return new List<object>();
            anim = new Dictionary<string, object>();
            if (key != null)
            {
                // the plain list form  "anim": [ids]  becomes  "anim": { "play": [ids], ... }  without losing its stuck ids / delay
                anim["play"] = target[key] is List<object> ? target[key] : new List<object>();
                object st;
                foreach (string sk in new string[] { "stuck", "stuckAnims" })
                    if (target.TryGetValue(sk, out st)) { anim["stuck"] = st; target.Remove(sk); break; }
                object dl;
                if (target.TryGetValue("animDelay", out dl)) { anim["delay"] = dl; target.Remove("animDelay"); }
            }
            else
            {
                key = "anim";
                anim["stuck"] = new List<object>();
                anim["play"] = new List<object>();
                anim["delay"] = 2.0;
            }
            target[key] = anim;
        }
        object sv;
        anim.TryGetValue("saved", out sv);
        List<object> saved = sv as List<object>;
        if (saved == null)
        {
            saved = new List<object>();
            Dictionary<string, object> map = sv as Dictionary<string, object>;          // { "3000": "Spawn" } is accepted too
            if (map != null)
                foreach (KeyValuePair<string, object> kv in map)
                {
                    int? id = Npcs.AnimId(kv.Key);
                    if (!id.HasValue) continue;
                    Dictionary<string, object> d = new Dictionary<string, object>();
                    d["id"] = (double)id.Value; d["name"] = Json.Text(kv.Value) ?? "";
                    saved.Add(d);
                }
            if (create) anim["saved"] = saved;
        }
        return saved;
    }

    /// <summary>One entry of "saved": { "id": 3000, "name": "Spawn" }, or a bare number / "a000_003000" (turned into the object form).</summary>
    static Dictionary<string, object> EntryOf(object o)
    {
        Dictionary<string, object> d = o as Dictionary<string, object>;
        if (d != null) return d;
        int? id = Npcs.AnimId(o);
        if (!id.HasValue) return null;
        d = new Dictionary<string, object>();
        d["id"] = (double)id.Value; d["name"] = "";
        return d;
    }

    // ------------------------------------------------------------------ writing the file (keys stay in the order they have)
    bool WriteTop(string path, object top, out string msg)
    {
        msg = null;
        try
        {
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            if (!backedUp && File.Exists(path))
            {
                string bak = path + ".bak";
                if (!File.Exists(bak)) File.Copy(path, bak);          // the file as it was before ERedits first changed it
                backedUp = true;
            }
            StringBuilder sb = new StringBuilder();
            Write(sb, top, "");
            sb.Append("\n");
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, sb.ToString().Replace("\n", "\r\n"), new UTF8Encoding(false));
            if (File.Exists(path)) File.Replace(tmp, path, null); else File.Move(tmp, path);
            return true;
        }
        catch (Exception e) { msg = "npc.json could not be written: " + e.Message; return false; }
    }

    static bool Simple(object v)
    {
        List<object> l = v as List<object>;
        if (l != null) return l.Count == 0;
        Dictionary<string, object> d = v as Dictionary<string, object>;
        if (d != null) return d.Count == 0;
        return true;
    }

    static string Inline(object v)
    {
        List<object> l = v as List<object>;
        Dictionary<string, object> d = v as Dictionary<string, object>;
        if (l != null)
        {
            if (l.Count == 0) return "[]";
            List<string> p = new List<string>();
            foreach (object x in l) p.Add(Inline(x));
            return "[" + string.Join(", ", p) + "]";
        }
        if (d != null)
        {
            if (d.Count == 0) return "{}";
            List<string> p = new List<string>();
            foreach (KeyValuePair<string, object> kv in d) p.Add(Json.Enc(kv.Key, "") + ": " + Inline(kv.Value));
            return "{ " + string.Join(", ", p) + " }";
        }
        return Json.Enc(v, "");
    }

    static bool Flat(object v)
    {
        List<object> l = v as List<object>;
        Dictionary<string, object> d = v as Dictionary<string, object>;
        if (l != null) { foreach (object x in l) if (!Simple(x)) return false; return true; }
        if (d != null) { foreach (object x in d.Values) if (!Simple(x)) return false; return true; }
        return true;
    }

    static void Write(StringBuilder sb, object v, string ind)
    {
        List<object> l = v as List<object>;
        Dictionary<string, object> d = v as Dictionary<string, object>;
        if (l == null && d == null) { sb.Append(Json.Enc(v, ind)); return; }
        string one = Inline(v);
        if (Flat(v) && one.Length + ind.Length <= 110) { sb.Append(one); return; }
        string ind2 = ind + "  ";
        if (l != null)
        {
            sb.Append("[\n");
            for (int i = 0; i < l.Count; i++)
            {
                sb.Append(ind2);
                Write(sb, l[i], ind2);
                sb.Append(i < l.Count - 1 ? ",\n" : "\n");
            }
            sb.Append(ind).Append("]");
        }
        else
        {
            sb.Append("{\n");
            int i = 0;
            foreach (KeyValuePair<string, object> kv in d)
            {
                sb.Append(ind2).Append(Json.Enc(kv.Key, "")).Append(": ");
                Write(sb, kv.Value, ind2);
                sb.Append(++i < d.Count ? ",\n" : "\n");
            }
            sb.Append(ind).Append("}");
        }
    }
}
