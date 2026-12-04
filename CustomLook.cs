using System.Globalization;
using System.Text;

namespace ERNPCedits;

internal sealed class LookPreset
{
    public string Name, Note;
    public Dictionary<string, int> V = new Dictionary<string, int>();
}

/// <summary>Look-alike presets. They only set what is certain (colours, body size); style numbers (Hair Style, Beard Style,
/// Tattoo Style ...) are different per game, so the Look debug tab can list which ones exist (Face rows / Values in use).
/// The preset values are keyed by the game's own field names (internal); the builder shows the straightforward names.</summary>
internal static class LookPresets
{
    public static readonly List<LookPreset> All = Make();

    static void Rgb(LookPreset p, string prefix, int r, int g, int b)
    {
        p.V[prefix + "_R"] = r; p.V[prefix + "_G"] = g; p.V[prefix + "_B"] = b;
    }

    static LookPreset New(string name, string note)
    {
        LookPreset p = new LookPreset();
        p.Name = name; p.Note = note;
        return p;
    }

    static List<LookPreset> Make()
    {
        List<LookPreset> l = new List<LookPreset>();

        l.Add(New("Blank (your own)", "Nothing set: the AI profile's own face and body are used. Set any field in the Face / Hair and Eyes / Face Shape / Body tabs."));

        LookPreset m = New("Marika",
            "Colours (gold skin, blonde hair, golden eyes) and longer legs. Hair style, gender and face shape are numbers: pick a female 'Base face row' " +
            "(Files and Debug > Face rows) and set Hair Style.");
        Rgb(m, "skin_color", 232, 196, 132);
        Rgb(m, "hair_color", 238, 204, 108);
        Rgb(m, "eyebrow_color", 214, 176, 90);
        Rgb(m, "eyelash_color", 214, 176, 90);
        Rgb(m, "eyeR_irisColor", 255, 196, 48);
        Rgb(m, "eyeL_irisColor", 255, 196, 48);
        m.V["chrBodyScaleRLeg"] = 150; m.V["chrBodyScaleLLeg"] = 150;
        l.Add(m);

        LookPreset q = New("Miquella",
            "Colours (pale skin, golden hair) and a slight body with a larger head. Pick a young base face and a Hair Style yourself. " +
            "Body numbers assume normal is about 128: check with Files and Debug > Values in use (Head Size).");
        Rgb(q, "skin_color", 246, 230, 218);
        Rgb(q, "hair_color", 250, 226, 142);
        Rgb(q, "eyebrow_color", 232, 204, 120);
        Rgb(q, "eyelash_color", 232, 204, 120);
        q.V["chrBodyScaleHead"] = 140; q.V["chrBodyScaleBreast"] = 105; q.V["chrBodyScaleAbdomen"] = 108;
        q.V["chrBodyScaleRArm"] = 100; q.V["chrBodyScaleLArm"] = 100;
        q.V["chrBodyScaleRLeg"] = 112; q.V["chrBodyScaleLLeg"] = 112;
        l.Add(q);

        LookPreset k = New("Kratos",
            "Colours (ashen skin, brown beard, red tattoo) and a very large chest and arms. Baldness, beard shape and the face paint are numbers: set " +
            "Hair Style, Beard Style, Tattoo Style (Files and Debug > Values in use). Body numbers assume normal is about 128.");
        Rgb(k, "skin_color", 206, 198, 192);
        Rgb(k, "hair_color", 50, 42, 38);
        Rgb(k, "beard_color", 70, 48, 40);
        Rgb(k, "eyebrow_color", 70, 48, 40);
        Rgb(k, "decal_color", 176, 24, 24);
        k.V["chrBodyScaleHead"] = 118; k.V["chrBodyScaleBreast"] = 190; k.V["chrBodyScaleAbdomen"] = 150;
        k.V["chrBodyScaleRArm"] = 195; k.V["chrBodyScaleLArm"] = 195;
        k.V["chrBodyScaleRLeg"] = 150; k.V["chrBodyScaleLLeg"] = 150;
        l.Add(k);

        LookPreset j = New("Joker",
            "Colours (pale skin, black hair, grey eyes) and a lean body. The hair style is a Hair Style number you pick; the black coat comes " +
            "from the Equipment tab. Body numbers assume normal is about 128.");
        Rgb(j, "skin_color", 238, 224, 214);
        Rgb(j, "hair_color", 24, 22, 24);
        Rgb(j, "eyebrow_color", 24, 22, 24);
        Rgb(j, "eyelash_color", 24, 22, 24);
        Rgb(j, "eyeR_irisColor", 92, 92, 104);
        Rgb(j, "eyeL_irisColor", 92, 92, 104);
        j.V["chrBodyScaleHead"] = 126; j.V["chrBodyScaleBreast"] = 120; j.V["chrBodyScaleAbdomen"] = 112;
        j.V["chrBodyScaleRArm"] = 118; j.V["chrBodyScaleLArm"] = 118;
        j.V["chrBodyScaleRLeg"] = 135; j.V["chrBodyScaleLLeg"] = 135;
        l.Add(j);

        return l;
    }
}

/// <summary>Face / body: a build's "Look" is written into a borrowed FaceParam row, and the build's spare CharaInit row points at it with
/// npcPlayerFaceGenId (+A4). Everything is put back by RestoreAll, like the other borrowed rows.</summary>
internal sealed partial class CustomNpc
{
    public bool LookVerbose = Settings.Get("lookverbose") == "1";   // log every field that is written
    public bool LookRotate = Settings.Get("lookrotate") == "1";     // a different spare face row on every apply (in case the game caches a face per row)
    public int? FaceSpareOverride = ParseSpare(Settings.Get("facespare"));
    public readonly List<string> LookLog = new List<string>();
    public string LastLookLine = "";

    readonly Dictionary<int, KeyValuePair<long, byte[]>> faceBackups = new Dictionary<int, KeyValuePair<long, byte[]>>();
    readonly Dictionary<string, int> faceOf = new Dictionary<string, int>();
    int faceCursor, faceSize;
    HashSet<int> faceRefd;
    List<int> faceCands;

    static int? ParseSpare(string s)
    {
        int v;
        return (!string.IsNullOrEmpty(s) && int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) && v > 0) ? (int?)v : null;
    }

    void LLog(string s)
    {
        string line = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "  " + s;
        lock (LookLog)
        {
            LookLog.Add(line);
            if (LookLog.Count > 800) LookLog.RemoveRange(0, 200);
        }
        LastLookLine = line;
    }

    public void SetLookOptions(bool verbose, bool rotate, string spare)
    {
        LookVerbose = verbose; LookRotate = rotate; FaceSpareOverride = ParseSpare(spare);
        Settings.Set("lookverbose", verbose ? "1" : "0");
        Settings.Set("lookrotate", rotate ? "1" : "0");
        Settings.Set("facespare", FaceSpareOverride.HasValue ? FaceSpareOverride.Value.ToString() : "");
        faceCands = null;
    }

    // ---------------------------------------------------------------- tables
    /// <summary>FaceParam (table 25): rows, row size. The size is the smaller of the table header's value and the closest row spacing,
    /// so a row copy can never run into the next row.</summary>
    bool FaceTable(out Dictionary<int, long> rows, out long tbl, out int size, out string why)
    {
        rows = null; tbl = 0; size = 0; why = null;
        if (E == null) { why = "the game is not attached"; return false; }
        tbl = E.Prm.TableBase(LookDefs.TABLE_INDEX);
        if (tbl == 0) { why = "FaceParam (param table 25) was not found - load into the game world first"; return false; }
        rows = RowsOf(LookDefs.TABLE_INDEX, false);
        if (rows == null || rows.Count == 0) { why = "FaceParam has no rows"; return false; }
        if (faceSize == 0)
        {
            int hdr = E.Prm.RowSize(tbl);
            int gap = MinGap(rows);
            int best = 0;
            if (hdr >= LookDefs.ROW_SIZE && hdr <= 0x200) best = hdr;
            if (gap >= LookDefs.ROW_SIZE && gap <= 0x200 && (best == 0 || gap < best)) best = gap;
            faceSize = best;
        }
        if (faceSize < LookDefs.ROW_SIZE) { why = "could not work out the FaceParam row size (240 bytes expected), so nothing was written"; return false; }
        size = faceSize;
        return true;
    }

    static int MinGap(Dictionary<int, long> rows)
    {
        List<long> addrs = new List<long>(rows.Values);
        addrs.Sort();
        long best = 0;
        for (int i = 1; i < addrs.Count; i++)
        {
            long d = addrs[i] - addrs[i - 1];
            if (d > 0 && (best == 0 || d < best)) best = d;
        }
        return (int)Math.Min(best, int.MaxValue);
    }

    /// <summary>Face row ids that CharaInit rows point at (the game's own NPCs). Our spare CharaInit rows are left out.</summary>
    HashSet<int> FaceReferenced(Dictionary<int, long> init)
    {
        if (faceRefd != null) return faceRefd;
        HashSet<int> h = new HashSet<int>();
        foreach (KeyValuePair<int, long> kv in init)
        {
            if (Array.IndexOf(SLOTS, kv.Key) >= 0) continue;
            int? v = G.ReadI32(kv.Value + LookDefs.CHARAINIT_FACE_OFF);
            if (v.HasValue) h.Add(v.Value);
        }
        faceRefd = h;
        return h;
    }

    /// <summary>Spare candidates: FaceParam rows that no game CharaInit row uses, highest id first.</summary>
    List<int> FaceCandidates(Dictionary<int, long> faceRows, Dictionary<int, long> init, out bool allUsed)
    {
        allUsed = false;
        if (faceCands != null) return faceCands;
        HashSet<int> used = FaceReferenced(init);
        List<int> l = new List<int>();
        foreach (int id in faceRows.Keys) if (id > 0 && !used.Contains(id)) l.Add(id);
        if (l.Count == 0)
        {
            allUsed = true;
            foreach (int id in faceRows.Keys) if (id > 0) l.Add(id);
        }
        l.Sort();
        l.Reverse();
        faceCands = l;
        return l;
    }

    int? FaceRowFor(Build b, Dictionary<int, long> faceRows, List<int> cands)
    {
        if (FaceSpareOverride.HasValue && faceRows.ContainsKey(FaceSpareOverride.Value)) return FaceSpareOverride.Value;
        int n = Math.Min(cands.Count, 6);
        if (n == 0) return null;
        if (LookRotate)
        {
            int id = cands[faceCursor % n];
            faceCursor++;
            return id;
        }
        int s;
        if (faceOf.TryGetValue(b.Name, out s) && faceRows.ContainsKey(s)) return s;
        HashSet<int> usedHere = new HashSet<int>(faceOf.Values);
        for (int i = 0; i < n; i++)
            if (!usedHere.Contains(cands[i])) { faceOf[b.Name] = cands[i]; return cands[i]; }
        faceOf[b.Name] = cands[0];
        return cands[0];
    }

    /// <summary>The face row the build starts from: its own "Base face row", else the AI profile's CharaInit npcPlayerFaceGenId.</summary>
    int? BaseFaceId(Build b, Dictionary<int, long> init, out string how)
    {
        how = null;
        if (b.FaceBase.HasValue) { how = "Base face row " + b.FaceBase.Value; return b.FaceBase.Value; }
        AiRes ai = ResolveAi(b);
        if (!ai.Param.HasValue || !Npcs.IsNine(ai.Param.Value)) { how = "no AI row, so no base face"; return null; }
        int tid = (ai.Param.Value / 1000) % 100000;
        long ta;
        if (!init.TryGetValue(tid, out ta)) { how = string.Format("AI {0}: CharaInit row {1} not found", ai.Param.Value, tid); return null; }
        int? v = G.ReadI32(ta + LookDefs.CHARAINIT_FACE_OFF);
        how = string.Format("AI {0} -> CharaInit {1} -> npcPlayerFaceGenId {2}", ai.Param.Value, tid, v.HasValue ? v.Value.ToString() : "?");
        return v;
    }

    // ---------------------------------------------------------------- apply / restore
    /// <summary>Called from Apply(). Returns a short note for the status line (null when the build has no look).</summary>
    string ApplyLook(Build b, long slotAddr, int slot, Dictionary<int, long> init, long aiRowAddr)
    {
        bool want = b.Face.Count > 0 || b.FaceBase.HasValue;
        if (!want)
        {
            if (aiRowAddr == 0)                                   // no AI row was copied over the slot: put its own face id back
            {
                KeyValuePair<long, byte[]> bk;
                if (backups.TryGetValue(slot, out bk) && bk.Value.Length >= LookDefs.CHARAINIT_FACE_OFF + 4)
                    G.WriteI32(slotAddr + LookDefs.CHARAINIT_FACE_OFF, BitConverter.ToInt32(bk.Value, LookDefs.CHARAINIT_FACE_OFF));
            }
            return null;
        }
        Dictionary<int, long> frows; long ftbl; int fsz; string why;
        if (!FaceTable(out frows, out ftbl, out fsz, out why))
        {
            LLog(b.Name + ": look NOT applied - " + why);
            return "look not applied: " + why;
        }
        bool allUsed;
        List<int> cands = FaceCandidates(frows, init, out allUsed);
        int? spareN = FaceRowFor(b, frows, cands);
        if (!spareN.HasValue)
        {
            LLog(b.Name + ": look NOT applied - no spare FaceParam row");
            return "look not applied: no spare FaceParam row";
        }
        int spare = spareN.Value;
        long fa = frows[spare];
        if (!faceBackups.ContainsKey(spare))
        {
            byte[] orig = G.Read(fa, fsz);
            if (orig == null) { LLog(b.Name + ": look NOT applied - could not read FaceParam row " + spare); return "look not applied: could not read FaceParam row " + spare; }
            faceBackups[spare] = new KeyValuePair<long, byte[]>(fa, orig);
        }
        string how;
        int? baseId = BaseFaceId(b, init, out how);
        byte[] row = null;
        string baseNote;
        if (baseId.HasValue && baseId.Value == spare) { row = (byte[])faceBackups[spare].Value.Clone(); baseNote = "base = the spare row's own original face"; }
        else if (baseId.HasValue && frows.ContainsKey(baseId.Value)) { row = G.Read(frows[baseId.Value], fsz); baseNote = "base face row " + baseId.Value; }
        else { row = G.Read(fa, fsz); baseNote = "base face row " + (baseId.HasValue ? baseId.Value.ToString() : "?") + " not in FaceParam - started from the spare row's own bytes"; }
        if (row == null) { LLog(b.Name + ": look NOT applied - could not read the base face row"); return "look not applied: could not read the base face row"; }

        int changed = 0;
        StringBuilder det = new StringBuilder();
        foreach (FaceField f in LookDefs.All)
        {
            int v;
            if (!b.Face.TryGetValue(f.Name, out v) || f.Off >= row.Length) continue;
            byte nv = (byte)Math.Max(0, Math.Min(255, v));
            if (LookVerbose) det.Append("\n      ").Append(f.Label).Append(" (+").Append(f.Off.ToString("X2")).Append("): ").Append(row[f.Off]).Append(" -> ").Append(nv);
            row[f.Off] = nv;
            changed++;
        }
        bool wroteRow = G.Write(fa, row);
        bool wroteId = G.WriteI32(slotAddr + LookDefs.CHARAINIT_FACE_OFF, spare);
        byte[] back = G.Read(fa, fsz);
        int bad = 0;
        if (back != null) for (int i = 0; i < fsz; i++) if (back[i] != row[i]) bad++;
        int? idBack = G.ReadI32(slotAddr + LookDefs.CHARAINIT_FACE_OFF);
        bool ok = wroteRow && wroteId && back != null && bad == 0 && idBack.HasValue && idBack.Value == spare;
        LLog(string.Format("{0}: look {1} - spare FaceParam row {2}{3}, {4} ({5}); {6} field(s) set; CharaInit slot {7} npcPlayerFaceGenId (+A4) = {8}; row write {9}, readback {10}",
            b.Name, ok ? "applied" : "WRITE PROBLEM", spare, LookRotate ? " (rotating)" : (FaceSpareOverride.HasValue ? " (typed)" : ""),
            baseNote, how ?? "-", changed, slot, idBack.HasValue ? idBack.Value.ToString() : "?",
            wroteRow ? "ok" : "FAILED", back == null ? "unreadable" : (bad == 0 ? "identical" : bad + " byte(s) differ")));
        if (allUsed) LLog("  note: every FaceParam row is used by a game NPC, so a used row was borrowed (it is restored on exit)");
        if (det.Length > 0) LLog("  fields written:" + det.ToString());
        return ok ? string.Format("look set ({0} field(s), face row {1})", changed, spare)
                  : "look: WRITE PROBLEM, see Files and Debug > Look debug";
    }

    int RestoreFaces()
    {
        int n = 0;
        foreach (KeyValuePair<long, byte[]> bk in faceBackups.Values) { G.Write(bk.Key, bk.Value); n++; }
        faceBackups.Clear();
        faceOf.Clear();
        faceCursor = 0;
        if (n > 0) LLog("restored " + n + " borrowed FaceParam row(s)");
        return n;
    }

    void ForgetFaces()
    {
        faceBackups.Clear(); faceOf.Clear(); faceCursor = 0; faceSize = 0; faceRefd = null; faceCands = null;
    }

    // ---------------------------------------------------------------- complete faces (custom_npc.json keeps every face value)
    /// <summary>Makes every saved NPC hold its complete face. Each face field a build has no value for is read from the face that build starts
    /// from in the game (its Base face row, or the AI profile's own face), so custom_npc.json keeps all face data of every NPC and nothing is
    /// lost if the face behind it changes. A value a build already has is never touched. Needs the game attached (load into the world).
    /// Returns how many NPCs were completed; note says what happened (null = nothing to say).</summary>
    public int CompleteFaces(out string note)
    {
        note = null;
        int total = LookDefs.All.Length;
        List<string> incomplete = new List<string>();
        foreach (string n in Names) if (LookDefs.Missing(Builds[n].Face) > 0) incomplete.Add(n);
        if (incomplete.Count == 0)
        {
            if (Names.Count > 0) note = "all " + Names.Count + " saved NPC(s) hold their full face (" + total + " values)";
            return 0;
        }
        if (E == null)
        {
            note = incomplete.Count + " saved NPC(s) do not hold their full face yet: attach to the game (load into the world) and press Save again";
            return 0;
        }
        int done = 0, values = 0, failed = 0;
        string why = null;
        foreach (string n in incomplete)
        {
            Build b = Builds[n];
            string info;
            Dictionary<string, int> baseFace = null;
            try { baseFace = ReadBaseFace(b, out info); }
            catch (Exception ex) { info = ex.Message; }
            if (baseFace == null) { failed++; if (why == null) why = n + ": " + info; continue; }
            int added = 0;
            foreach (KeyValuePair<string, int> kv in baseFace)
                if (!b.Face.ContainsKey(kv.Key)) { b.Face[kv.Key] = kv.Value; added++; }
            if (added > 0) { done++; values += added; }
        }
        List<string> parts = new List<string>();
        if (done > 0) parts.Add("full face written for " + done + " NPC(s) (+" + values + " values read from the game)");
        if (failed > 0) parts.Add(failed + " NPC(s) could not be completed (" + why + ")");
        if (parts.Count > 0) note = string.Join("; ", parts);
        return done;
    }

    // ---------------------------------------------------------------- reading faces (for "Fill from game" and the reports)
    static Dictionary<string, int> RowValues(byte[] row)
    {
        Dictionary<string, int> d = new Dictionary<string, int>();
        foreach (FaceField f in LookDefs.All) if (f.Off < row.Length) d[f.Name] = row[f.Off];
        return d;
    }

    /// <summary>All FaceParam values of the face this build starts from (its Base face row, or the AI profile's face).</summary>
    public Dictionary<string, int> ReadBaseFace(Build b, out string info)
    {
        info = null;
        Dictionary<int, long> frows, init; long ftbl; int fsz; string why;
        if (!FaceTable(out frows, out ftbl, out fsz, out why)) { info = why; return null; }
        init = RowsOf(PARAM_INDEX, false);
        if (init == null) { info = "CharaInitParam was not found"; return null; }
        string how;
        int? id = BaseFaceId(b, init, out how);
        if (!id.HasValue) { info = how ?? "no base face"; return null; }
        long addr;
        if (!frows.TryGetValue(id.Value, out addr)) { info = string.Format("{0}: FaceParam row {1} does not exist", how, id.Value); return null; }
        byte[] row = G.Read(addr, fsz);
        if (row == null) { info = "could not read FaceParam row " + id.Value; return null; }
        info = string.Format("{0} (FaceParam row {1})", how, id.Value);
        return RowValues(row);
    }

    // ---------------------------------------------------------------- debug reports
    static string X(long v) { return v.ToString("X"); }

    public string LookCheckReport(Build b)
    {
        List<string> o = new List<string>();
        o.Add("LOOK CHECK   (" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + ")");
        o.Add("options:  verbose log " + (LookVerbose ? "on" : "off") + ",  fresh face row every apply " + (LookRotate ? "on" : "off") +
              ",  typed spare row " + (FaceSpareOverride.HasValue ? FaceSpareOverride.Value.ToString() : "(auto)"));
        o.Add("");
        if (E == null) { o.Add("The game is not attached, so nothing can be checked."); return string.Join("\n", o); }
        string name25 = null;
        long t25 = 0;
        try { t25 = E.Prm.GetTable(LookDefs.TABLE_INDEX, out name25); } catch (Exception) { }
        Dictionary<int, long> frows; long ftbl; int fsz; string why;
        bool fok = FaceTable(out frows, out ftbl, out fsz, out why);
        o.Add("FaceParam (param table " + LookDefs.TABLE_INDEX + "):");
        o.Add("   table address      " + (t25 != 0 ? X(t25) : "NOT FOUND") + (name25 != null ? "   (type name in the game: " + name25 + ")" : ""));
        if (!fok) o.Add("   PROBLEM: " + why);
        else
        {
            int hdr = E.Prm.RowSize(ftbl), gap = MinGap(frows);
            o.Add(string.Format("   rows               {0}", frows.Count));
            o.Add(string.Format("   row size           {0} bytes used  (table header says {1}, closest row spacing {2}, expected {3})", fsz, hdr, gap, LookDefs.ROW_SIZE));
            if (fsz != LookDefs.ROW_SIZE) o.Add("   WARNING: the row size is not 240, the field offsets may not match this game version");
        }
        Dictionary<int, long> init = RowsOf(PARAM_INDEX, false);
        o.Add("");
        o.Add("CharaInitParam (param table " + PARAM_INDEX + "):");
        if (init == null) o.Add("   NOT FOUND");
        else
        {
            long ibase = E.Prm.TableBase(PARAM_INDEX);
            o.Add(string.Format("   rows {0}, row size {1}", init.Count, CnRowSize(init, ibase)));
            foreach (int sid in SLOTS)
            {
                long a;
                if (!init.TryGetValue(sid, out a)) { o.Add("   spare row " + sid + ": missing"); continue; }
                int? fid = G.ReadI32(a + LookDefs.CHARAINIT_FACE_OFF);
                o.Add(string.Format("   spare row {0}: npcPlayerFaceGenId (+A4) = {1}{2}", sid, fid.HasValue ? fid.Value.ToString() : "?",
                    backups.ContainsKey(sid) ? "   (borrowed now)" : ""));
            }
        }
        if (fok && init != null)
        {
            bool allUsed;
            List<int> cands = FaceCandidates(frows, init, out allUsed);
            o.Add("");
            o.Add(string.Format("Spare face rows: {0} FaceParam rows are not used by any game CharaInit row{1}.", cands.Count, allUsed ? " (NONE - every row is used, a used row will be borrowed)" : ""));
            List<string> first = new List<string>();
            for (int i = 0; i < Math.Min(8, cands.Count); i++) first.Add(cands[i].ToString());
            o.Add("   highest first: " + string.Join(", ", first));
            if (faceOf.Count > 0) foreach (KeyValuePair<string, int> kv in faceOf) o.Add("   build '" + kv.Key + "' uses row " + kv.Value);
            if (faceBackups.Count > 0)
            {
                List<string> bl = new List<string>();
                foreach (int k in faceBackups.Keys) bl.Add(k.ToString());
                o.Add("   borrowed (will be restored): " + string.Join(", ", bl));
            }
            o.Add("");
            o.Add("This build ('" + b.Name + "'):");
            o.Add(string.Format("   {0} face / body field(s) set, base face row {1}", b.Face.Count, b.FaceBase.HasValue ? b.FaceBase.Value.ToString() : "(AI profile's own)"));
            string how;
            int? bid = BaseFaceId(b, init, out how);
            o.Add("   start face: " + (how ?? "-") + (bid.HasValue && frows.ContainsKey(bid.Value) ? "   -> row exists" : "   -> row NOT found"));
        }
        o.Add("");
        o.Add("last apply log lines:");
        lock (LookLog)
        {
            int from = Math.Max(0, LookLog.Count - 6);
            if (LookLog.Count == 0) o.Add("   (nothing applied yet - summon a build that has a look)");
            for (int i = from; i < LookLog.Count; i++) o.Add("   " + LookLog[i]);
        }
        return string.Join("\n", o);
    }

    public string LookLogText()
    {
        lock (LookLog)
        {
            return LookLog.Count == 0 ? "(nothing applied yet - summon a build that has a look)" : string.Join("\n", LookLog);
        }
    }

    /// <summary>Which game CharaInit rows use which face row (our spare rows excluded).</summary>
    Dictionary<int, List<int>> FaceUsers(Dictionary<int, long> init)
    {
        Dictionary<int, List<int>> d = new Dictionary<int, List<int>>();
        foreach (KeyValuePair<int, long> kv in init)
        {
            if (Array.IndexOf(SLOTS, kv.Key) >= 0) continue;
            int? v = G.ReadI32(kv.Value + LookDefs.CHARAINIT_FACE_OFF);
            if (!v.HasValue) continue;
            List<int> l;
            if (!d.TryGetValue(v.Value, out l)) { l = new List<int>(); d[v.Value] = l; }
            l.Add(kv.Key);
        }
        return d;
    }

    byte[][] ReadAllFaceRows(Dictionary<int, long> frows, int fsz, out List<int> ids)
    {
        ids = new List<int>(frows.Keys);
        ids.Sort();
        byte[][] data = new byte[ids.Count][];
        for (int i = 0; i < ids.Count; i++) data[i] = G.Read(frows[ids[i]], fsz);
        return data;
    }

    public string FaceRowsReport()
    {
        Dictionary<int, long> frows; long ftbl; int fsz; string why;
        if (!FaceTable(out frows, out ftbl, out fsz, out why)) return "Cannot list face rows: " + why;
        Dictionary<int, long> init = RowsOf(PARAM_INDEX, false);
        Dictionary<int, List<int>> users = init != null ? FaceUsers(init) : new Dictionary<int, List<int>>();
        List<string> o = new List<string>();
        o.Add("FACE ROWS   " + frows.Count + " rows in FaceParam, " + fsz + " bytes each.  Use an id as 'Base face row' in the builder.");
        o.Add("");
        if (Profiles.Count > 0 && init != null)
        {
            o.Add("AI profiles (ai_profiles.json) and the face row each one starts with:");
            foreach (Profile p in Profiles)
            {
                if (!Npcs.IsNine(p.Param)) continue;
                int tid = (p.Param / 1000) % 100000;
                long ta;
                string f = "CharaInit row " + tid + " not found";
                if (init.TryGetValue(tid, out ta))
                {
                    int? v = G.ReadI32(ta + LookDefs.CHARAINIT_FACE_OFF);
                    f = v.HasValue ? "face row " + v.Value : "?";
                }
                o.Add(string.Format("   {0,-34} {1}   {2}", p.Name, p.Param, f));
            }
            o.Add("");
        }
        o.Add(string.Format("{0,-10} {1,-13} {2,-13} {3,-14} {4,-16} {5,-4} {6,-7} {7,-16} {8,-14} {9}", "row id", "Face Type", "Hair Style", "Beard Style",
            "Eyebrow Style", "Age", "Gender", "Skin R,G,B", "Tattoo Style", "used by CharaInit rows"));
        List<int> ids;
        byte[][] data = ReadAllFaceRows(frows, fsz, out ids);
        for (int i = 0; i < ids.Count; i++)
        {
            byte[] r = data[i];
            if (r == null) { o.Add(string.Format("{0,-10} (unreadable)", ids[i])); continue; }
            Dictionary<string, int> v = RowValues(r);
            List<int> u;
            string us = "";
            if (users.TryGetValue(ids[i], out u))
            {
                List<string> us1 = new List<string>();
                for (int k = 0; k < Math.Min(4, u.Count); k++) us1.Add(u[k].ToString());
                us = string.Join(", ", us1) + (u.Count > 4 ? " (+" + (u.Count - 4) + ")" : "");
            }
            o.Add(string.Format("{0,-10} {1,-13} {2,-13} {3,-14} {4,-16} {5,-4} {6,-7} {7,-16} {8,-14} {9}", ids[i],
                v["face_partsId"], v["hair_partsId"], v["beard_partsId"], v["eyebrow_partsId"], v["age"], v["gender"],
                v["skin_color_R"] + "," + v["skin_color_G"] + "," + v["skin_color_B"], v["decal_partsId"], us));
        }
        return string.Join("\n", o);
    }

    public string FaceValuesReport(string field)
    {
        FaceField f;
        f = field == null ? null : LookDefs.Find(field.Trim());
        if (f == null) return "Pick a face field first.";
        Dictionary<int, long> frows; long ftbl; int fsz; string why;
        if (!FaceTable(out frows, out ftbl, out fsz, out why)) return "Cannot read face rows: " + why;
        Dictionary<int, long> init = RowsOf(PARAM_INDEX, false);
        HashSet<int> used = init != null ? FaceReferenced(init) : new HashSet<int>();
        List<int> ids;
        byte[][] data = ReadAllFaceRows(frows, fsz, out ids);
        SortedDictionary<int, List<int>> byVal = new SortedDictionary<int, List<int>>();
        int total = 0;
        for (int i = 0; i < ids.Count; i++)
        {
            if (data[i] == null || f.Off >= data[i].Length) continue;
            int v = data[i][f.Off];
            List<int> l;
            if (!byVal.TryGetValue(v, out l)) { l = new List<int>(); byVal[v] = l; }
            l.Add(ids[i]);
            total++;
        }
        List<string> o = new List<string>();
        o.Add(string.Format("VALUES IN USE   {0}  (FaceParam +{1:X2}, game name {2}) over {3} face rows", f.Label, f.Off, f.Name, total));
        o.Add("value   rows   example row ids (* = used by a game NPC)");
        int mostV = -1, mostN = 0;
        foreach (KeyValuePair<int, List<int>> kv in byVal)
        {
            List<string> ex = new List<string>();
            for (int k = 0; k < Math.Min(8, kv.Value.Count); k++) ex.Add(kv.Value[k] + (used.Contains(kv.Value[k]) ? "*" : ""));
            o.Add(string.Format("{0,-7} {1,-6} {2}{3}", kv.Key, kv.Value.Count, string.Join(", ", ex), kv.Value.Count > 8 ? ", ..." : ""));
            if (kv.Value.Count > mostN) { mostN = kv.Value.Count; mostV = kv.Key; }
        }
        if (mostV >= 0) o.Add("\nmost common value: " + mostV + " (" + mostN + " rows)");
        return string.Join("\n", o);
    }

    public string FaceDumpReport(int rowId)
    {
        Dictionary<int, long> frows; long ftbl; int fsz; string why;
        if (!FaceTable(out frows, out ftbl, out fsz, out why)) return "Cannot read face rows: " + why;
        long addr;
        if (!frows.TryGetValue(rowId, out addr)) return "FaceParam row " + rowId + " does not exist.";
        byte[] row = G.Read(addr, fsz);
        if (row == null) return "Could not read FaceParam row " + rowId + ".";
        List<string> o = new List<string>();
        o.Add(string.Format("FACEPARAM ROW {0}   (address {1}, {2} bytes)", rowId, X(addr), fsz));
        foreach (string tab in LookDefs.TabIds)
            foreach (string sec in LookDefs.SectionsOf(tab))
            {
                o.Add("");
                o.Add("[" + sec + "]");
                List<FaceField> fl = LookDefs.InSection(tab, sec);
                for (int i = 0; i < fl.Count; i += (tab == "shape" ? 3 : 1))
                {
                    List<string> cells = new List<string>();
                    for (int k = i; k < Math.Min(fl.Count, i + (tab == "shape" ? 3 : 1)); k++)
                        cells.Add(string.Format("{0,-30} {1,3}", fl[k].Label, row[fl[k].Off]));
                    o.Add("  " + string.Join("   ", cells));
                }
            }
        return string.Join("\n", o);
    }

    public string LookDebugFile(Build b)
    {
        string path = Path.Combine(Settings.AppDir(), "summoner_look_debug.txt");
        try
        {
            File.WriteAllText(path, LookCheckReport(b) + "\n\n----- full apply log -----\n" + LookLogText() + "\n", new UTF8Encoding(false));
            return path;
        }
        catch (Exception e) { return "ERROR: " + e.Message; }
    }
}
