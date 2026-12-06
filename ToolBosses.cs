using System.Globalization;
using System.Text;

namespace ERNPCedits;

/// <summary>One bit of the game's event-flag memory: the byte at [[EventFlagMan]+28] + Offset, bit Bit (0 = least significant).
/// 0 = the boss is alive, 1 = the boss is defeated (the Hexinton table's "Alive" / "Dead" drop-down).</summary>
internal sealed class BossFlag
{
    public long Offset;
    public int Bit;
    public bool OnKill = true;          // false: cleared when reviving, but left alone when marking defeated (Malenia's helper flags)
}

internal sealed class BossDef
{
    public string Name;
    public AreaDef Area;
    public BossFlag Main;               // the flag whose value is shown as Alive / Defeated
    public List<BossFlag> Also = new List<BossFlag>();   // the table's child flags: they are set to the same value as the main flag
}

internal sealed class AreaDef
{
    public string Name;
    public bool Dlc;
    public List<BossDef> Bosses = new List<BossDef>();
    public List<long> Bulk = new List<long>();           // the table's "Revive/Kill all in Area" byte offsets (base game only)

    public string Label { get { return Dlc ? Name + "  (DLC)" : Name; } }
}

/// <summary>data\bosses.json: every boss with its flag bit, made from the Hexinton table (World / Npc Flags > Revive Bosses and
/// Revive/Kill ALL Bosses). Offsets are hex strings ("0x151C39"); a plain JSON number is read as decimal.</summary>
internal sealed class BossData
{
    public List<AreaDef> Areas = new List<AreaDef>();
    public List<long> AllBulk = new List<long>();        // the table's "Revive/Kill ALL Bosses" byte offsets (base game)
    public string Source = "";
    public string Error;                                 // null = loaded
    public string SharedNote = "";                       // bosses that use the very same flag

    public List<BossDef> Bosses()
    {
        List<BossDef> l = new List<BossDef>();
        foreach (AreaDef a in Areas) l.AddRange(a.Bosses);
        return l;
    }

    static long? HexOf(object v)
    {
        if (v is double)
        {
            double d = (double)v;
            if (d < 0 || d != Math.Floor(d) || d > 2000000000.0) return null;
            return (long)d;
        }
        string s = v as string;
        if (s == null) return null;
        s = s.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
        long r;
        if (long.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r) && r >= 0 && r <= 2000000000L) return r;
        return null;
    }

    static BossFlag ReadFlag(object o, string what)
    {
        long? off = HexOf(Json.Get(o, "offset"));
        int? bit = Json.Int(Json.Get(o, "bit"));
        if (!off.HasValue) throw new FormatException(what + ": 'offset' is missing or is not a hex number");
        if (!bit.HasValue || bit.Value < 0 || bit.Value > 7) throw new FormatException(what + ": 'bit' must be a number from 0 to 7");
        BossFlag f = new BossFlag();
        f.Offset = off.Value;
        f.Bit = bit.Value;
        object ok = Json.Get(o, "onKill");
        if (ok is bool && !(bool)ok) f.OnKill = false;
        return f;
    }

    static void ReadOffsets(object list, List<long> into, string what)
    {
        List<object> l = list as List<object>;
        if (l == null) return;
        foreach (object o in l)
        {
            long? v = HexOf(o);
            if (!v.HasValue) throw new FormatException(what + ": an offset is not a hex number");
            if (!into.Contains(v.Value)) into.Add(v.Value);
        }
    }

    /// <summary>Looks for bosses.json in the given folders (first hit wins).</summary>
    public static BossData Load(List<string> dirs)
    {
        BossData d = new BossData();
        string found = null;
        foreach (string dir in dirs)
        {
            if (string.IsNullOrEmpty(dir)) continue;
            string p = Path.Combine(dir, "bosses.json");
            if (File.Exists(p)) { found = p; break; }
        }
        if (found == null)
        {
            d.Error = "bosses.json was not found. Put it in the data folder next to ERedits.exe (" + Path.Combine(Settings.AppDir(), "data") + ") and press Reload.";
            return d;
        }
        d.Source = found;
        try
        {
            object root = Json.Parse(File.ReadAllText(found, Encoding.UTF8));
            List<object> areas = Json.Get(root, "areas") as List<object>;
            if (areas == null) throw new FormatException("the 'areas' list is missing");
            foreach (object ao in areas)
            {
                string an = Json.Text(Json.Get(ao, "name"));
                if (string.IsNullOrEmpty(an)) throw new FormatException("an area has no 'name'");
                AreaDef a = new AreaDef();
                a.Name = an;
                object dv = Json.Get(ao, "dlc");
                a.Dlc = dv is bool && (bool)dv;
                ReadOffsets(Json.Get(ao, "bulk"), a.Bulk, an + " / bulk");
                List<object> bosses = Json.Get(ao, "bosses") as List<object>;
                if (bosses == null) throw new FormatException(an + ": the 'bosses' list is missing");
                foreach (object bo in bosses)
                {
                    string bn = Json.Text(Json.Get(bo, "name"));
                    if (string.IsNullOrEmpty(bn)) throw new FormatException(an + ": a boss has no 'name'");
                    string what = an + " / " + bn;
                    object fo = Json.Get(bo, "flag");
                    if (fo == null) throw new FormatException(what + ": 'flag' is missing");
                    BossDef b = new BossDef();
                    b.Name = bn;
                    b.Area = a;
                    b.Main = ReadFlag(fo, what);
                    List<object> also = Json.Get(bo, "also") as List<object>;
                    if (also != null)
                        foreach (object ko in also) b.Also.Add(ReadFlag(ko, what + " / also"));
                    a.Bosses.Add(b);
                }
                d.Areas.Add(a);
            }
            ReadOffsets(Json.Get(root, "all"), d.AllBulk, "all");
            if (d.Bosses().Count == 0) throw new FormatException("the file holds no bosses");
        }
        catch (Exception ex)
        {
            d.Areas.Clear();
            d.AllBulk.Clear();
            d.Error = "bosses.json could not be read: " + ex.Message;
            return d;
        }

        // bosses that use the very same main flag (the table has a few): reviving one revives the other
        Dictionary<string, List<BossDef>> byFlag = new Dictionary<string, List<BossDef>>();
        foreach (BossDef b in d.Bosses())
        {
            string key = b.Main.Offset.ToString(CultureInfo.InvariantCulture) + ":" + b.Main.Bit.ToString(CultureInfo.InvariantCulture);
            List<BossDef> g;
            if (!byFlag.TryGetValue(key, out g)) { g = new List<BossDef>(); byFlag[key] = g; }
            g.Add(b);
        }
        StringBuilder sb = new StringBuilder();
        foreach (KeyValuePair<string, List<BossDef>> kv in byFlag)
        {
            if (kv.Value.Count < 2) continue;
            List<string> names = new List<string>();
            foreach (BossDef b in kv.Value) names.Add(b.Name);
            if (sb.Length > 0) sb.Append("; ");
            sb.Append(string.Join(" = ", names.ToArray()));
        }
        d.SharedNote = sb.ToString();
        return d;
    }
}

/// <summary>The "Bosses" tab: boss revival from the Hexinton table. Every boss has a defeated flag in the game's event-flag memory
/// ([[EventFlagMan]+28] + offset, one bit; 0 = alive, 1 = defeated). Revive clears it (and the table's child flags), Mark defeated sets it.
/// The list shows the real state, read back twice a second.</summary>
internal sealed class BossesTool : ToolPage
{
    // the table's EventFlagMan signature (aobList)
    static readonly SymDef EventFlagMan = SymDef.Global("EventFlagMan", "48 8B 3D ???????? 48 85 FF ???? 32 C0 E9", 3, 7);

    const string Warn = "Like the table's own buttons, this changes many flags at once and can change progress of connected questlines and missions. Make a backup of your save first. Continue?";

    BossData data = new BossData();
    TextBox search;
    UiCombo areaBox, showBox;
    UiListView list;
    NoteLabel info;
    UiCheck chkBulk;
    readonly List<AreaDef> areaMap = new List<AreaDef>();
    readonly Dictionary<BossDef, int> state = new Dictionary<BossDef, int>();      // 0 alive, 1 defeated, -1 unknown
    bool filling;

    public BossesTool()
    {
        Name = "Bosses";
        Title = "Bosses";
        Subtitle = "Bring defeated bosses back, or mark them defeated again.";
        Icon = Ic.Revive;
    }

    public override SymDef[] Symbols { get { return new SymDef[] { EventFlagMan }; } }

    // ------------------------------------------------------------------ build
    public override void Build(Stack content)
    {
        Kit kit = Host.Kit;

        Card c1 = kit.AddCard(content, "Boss revival", "The Hexinton table's boss flags (World / Npc Flags > Revive Bosses). Load into the game world first.", Ic.Revive);
        FlowRow r = kit.Row(c1);
        search = kit.Field(r, "Search", "", 220, "Filter bosses...", "Type part of a boss or area name.");
        areaBox = kit.Combo(r, "Area", 250, "Only show the bosses of one area. The Revive area / Mark area defeated buttons below use this box too.");
        showBox = kit.Combo(r, "Show", 150, "Show every boss, only the ones that are alive, or only the defeated ones.");
        showBox.Items.Add("All");
        showBox.Items.Add("Alive");
        showBox.Items.Add("Defeated");
        showBox.SelectedIndex = 0;

        r = kit.Row(c1);
        list = new UiListView();
        list.RowHeight = Theme.S(32);
        list.MultiSelect = true;
        foreach (string col in new string[] { "Boss", "Area", "State" })
        {
            ColumnHeader h = new ColumnHeader();
            h.Text = col;
            h.Width = 100;
            list.Columns.Add(h);
        }
        list.Painter = PaintCell;
        list.Height = Theme.S(360);
        list.SizeChanged += delegate { FitColumns(); };
        r.AddFull(list);

        r = kit.Row(c1);
        UiButton bRev = kit.Button(r, "Revive selected", BtnKind.Primary, 0, Ic.Revive,
            "Brings the selected bosses back: their defeated flag (and the table's extra flags for that boss) is cleared. They return when their area loads again - rest at a grace, or travel away and back.");
        UiButton bKill = kit.Button(r, "Mark defeated", BtnKind.Danger, 0, Ic.Kill,
            "Marks the selected bosses as defeated again (the table's Dead). Use it to put things back the way they were.");
        UiButton bSel = kit.Button(r, "Select all shown", BtnKind.Ghost, 0, null, "Selects every boss that is in the list right now.");
        UiButton bReload = kit.Button(r, "Reload bosses.json", BtnKind.Ghost, 0, Ic.Reload, "Reads data\\bosses.json again (after you edited it).");
        bRev.Click += delegate { ApplyBosses(SelectedBosses(), false, "Selected"); };
        bKill.Click += delegate { ApplyBosses(SelectedBosses(), true, "Selected"); };
        bSel.Click += delegate { SelectAllShown(); };
        bReload.Click += delegate { LoadData(true); };

        r = kit.Row(c1);
        info = kit.Note(r, "");

        Card c2 = kit.AddCard(content, "Many at once", "A whole area or the whole game. Like the table's buttons, these set many flags and change progress; you are asked to confirm.", Ic.Bring);
        r = kit.Row(c2);
        kit.Heading(r, "One area (the Area box above)");
        UiButton aRev = kit.Button(r, "Revive area", BtnKind.Secondary, 0, Ic.Revive, "Revives every boss of the area chosen in the Area box (the table's Revive/Kill all in Area).");
        UiButton aKill = kit.Button(r, "Mark area defeated", BtnKind.Danger, 0, Ic.Kill, "Marks every boss of the area chosen in the Area box as defeated.");
        aRev.Click += delegate { AreaAction(false); };
        aKill.Click += delegate { AreaAction(true); };

        r = kit.Row(c2);
        kit.Heading(r, "Whole game");
        UiButton gRev = kit.Button(r, "Revive all base-game bosses", BtnKind.Secondary, 0, Ic.Revive, "The table's Revive/Kill All Bosses (Base Game only), enable = revive.");
        UiButton dRev = kit.Button(r, "Revive all DLC bosses", BtnKind.Secondary, 0, Ic.Revive, "Revives every Shadow of the Erdtree boss in the list.");
        UiButton gKill = kit.Button(r, "Mark all base-game bosses defeated", BtnKind.Danger, 0, Ic.Kill, "The table's Revive/Kill All Bosses, disable = kill.");
        UiButton dKill = kit.Button(r, "Mark all DLC bosses defeated", BtnKind.Danger, 0, Ic.Kill, "Marks every Shadow of the Erdtree boss in the list as defeated.");
        gRev.Click += delegate { GameAction(false, false); };
        dRev.Click += delegate { GameAction(true, false); };
        gKill.Click += delegate { GameAction(false, true); };
        dKill.Click += delegate { GameAction(true, true); };

        r = kit.Row(c2);
        chkBulk = kit.Check(r, "Table bulk method (base game)", false,
            "Off (default): only the exact flag bit of each boss is changed. On: the base-game area and whole-game buttons use the table's own bulk scripts, which write 4 bytes per boss " +
            "(0 to revive, 255 for defeated) and so also change the flags next to the boss flag. The table has no bulk scripts for the DLC.");
        kit.Note(r, "Revived bosses come back when their area loads again: rest at a grace, or travel away and back. Marking defeated puts them back as they were.");

        LoadData(false);

        search.TextChanged += delegate { Fill(); };
        areaBox.SelectedIndexChanged += delegate { Fill(); };
        showBox.SelectedIndexChanged += delegate { Fill(); };
    }

    // ------------------------------------------------------------------ data and list
    void LoadData(bool say)
    {
        List<string> dirs = new List<string>();
        string app = Settings.AppDir();
        dirs.Add(Path.Combine(app, "data"));
        dirs.Add(app);
        try
        {
            CustomNpc cn = Host.Cn != null ? Host.Cn() : null;
            if (cn != null && !string.IsNullOrEmpty(cn.Folder)) dirs.Add(cn.Folder);
        }
        catch (Exception) { }
        data = BossData.Load(dirs);

        filling = true;
        try
        {
            areaMap.Clear();
            areaBox.Items.Clear();
            areaBox.Items.Add("All areas");
            foreach (AreaDef a in data.Areas)
            {
                areaBox.Items.Add(a.Label);
                areaMap.Add(a);
            }
            areaBox.SelectedIndex = 0;
        }
        finally { filling = false; }
        state.Clear();
        Fill();

        GameTools t = T;
        if (t != null) RefreshStates(t, true);
        if (say)
        {
            if (data.Error != null) Say(data.Error, "bad");
            else Say("bosses.json loaded: " + data.Bosses().Count + " bosses.", "good");
        }
    }

    AreaDef SelectedArea()
    {
        int i = areaBox.SelectedIndex;
        if (i <= 0 || i > areaMap.Count) return null;
        return areaMap[i - 1];
    }

    static string StateText(int s)
    {
        if (s == 1) return "Defeated";
        if (s == 0) return "Alive";
        return "-";
    }

    void Fill()
    {
        if (list == null || filling) return;
        filling = true;
        try
        {
            HashSet<BossDef> keep = new HashSet<BossDef>();
            foreach (ListViewItem old in list.SelectedItems)
            {
                BossDef kb = old.Tag as BossDef;
                if (kb != null) keep.Add(kb);
            }
            string q = (search.Text ?? "").Trim().ToLowerInvariant();
            AreaDef only = SelectedArea();
            int show = showBox.SelectedIndex;
            int total = 0, shown = 0;
            list.BeginUpdate();
            list.Items.Clear();
            foreach (AreaDef a in data.Areas)
            {
                if (only != null && a != only) continue;
                foreach (BossDef b in a.Bosses)
                {
                    total++;
                    if (q != "" && b.Name.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) < 0 && a.Name.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) < 0) continue;
                    int s;
                    if (!state.TryGetValue(b, out s)) s = -1;
                    if (show == 1 && s == 1) continue;
                    if (show == 2 && s == 0) continue;
                    ListViewItem it = new ListViewItem(b.Name);
                    it.SubItems.Add(a.Label);
                    it.SubItems.Add(StateText(s));
                    it.Tag = b;
                    list.Items.Add(it);
                    if (keep.Contains(b)) it.Selected = true;
                    shown++;
                }
            }
            list.EndUpdate();
            FitColumns();

            StringBuilder sb = new StringBuilder();
            if (data.Error != null) sb.Append(data.Error);
            else
            {
                sb.Append(shown + " of " + total + " bosses shown.   Data: " + data.Source);
                if (data.SharedNote != "")
                    sb.Append("\nThese bosses share one flag in the table, so reviving or defeating one does the same to the other: " + data.SharedNote + ".");
            }
            info.Text = sb.ToString();
        }
        finally { filling = false; }
    }

    void FitColumns()
    {
        if (list == null || list.Columns.Count < 3) return;
        int c1 = Theme.S(210), c2 = Theme.S(110);
        int w = list.ClientSize.Width;
        list.Columns[1].Width = c1;
        list.Columns[2].Width = c2;
        list.Columns[0].Width = Math.Max(Theme.S(180), w - c1 - c2);
    }

    bool PaintCell(Graphics g, Rectangle rc, ListViewItem it, int col, bool sel, bool hot)
    {
        TextFormatFlags fl = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        Rectangle tr = new Rectangle(rc.X + Theme.S(12), rc.Y, Math.Max(4, rc.Width - Theme.S(16)), rc.Height - 1);
        string t = it.SubItems[col].Text;
        if (col == 0) { TextRenderer.DrawText(g, t, Theme.Body, tr, Theme.Text, fl); return true; }
        if (col == 1) { TextRenderer.DrawText(g, t, Theme.Caption, tr, Theme.TextDim, fl); return true; }
        if (col == 2)
        {
            Color c = t == "Alive" ? Theme.Good : (t == "Defeated" ? Theme.Bad : Theme.TextMute);
            int d = Theme.S(8);
            using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, rc.X + Theme.S(12), rc.Y + (rc.Height - d) / 2, d, d);
            Rectangle tr2 = new Rectangle(rc.X + Theme.S(28), rc.Y, Math.Max(4, rc.Width - Theme.S(32)), rc.Height - 1);
            TextRenderer.DrawText(g, t, Theme.Body, tr2, c, fl);
            return true;
        }
        return false;
    }

    List<BossDef> SelectedBosses()
    {
        List<BossDef> l = new List<BossDef>();
        foreach (ListViewItem it in list.SelectedItems)
        {
            BossDef b = it.Tag as BossDef;
            if (b != null) l.Add(b);
        }
        return l;
    }

    void SelectAllShown()
    {
        list.BeginUpdate();
        foreach (ListViewItem it in list.Items) it.Selected = true;
        list.EndUpdate();
        list.Focus();
    }

    // ------------------------------------------------------------------ the game's flag memory
    /// <summary>[[EventFlagMan]+28]: the start of the event-flag memory. 0 = not available. scan = false never scans (safe for the timer).</summary>
    static long FlagBase(GameTools t, bool scan)
    {
        long g = scan ? t.Sym(EventFlagMan) : t.Peek(EventFlagMan);
        if (g == 0) return 0;
        long p = t.G.ReadPtr(g);                         // [EventFlagMan]
        if (p == 0) return 0;
        return t.G.ReadPtr(p + 0x28);                    // [[EventFlagMan]+28]
    }

    /// <summary>1 = bit set (defeated), 0 = clear (alive), -1 = could not be read.</summary>
    static int ReadBit(GameTools t, long fb, BossFlag f)
    {
        byte? b = t.G.ReadU8(fb + f.Offset);
        if (!b.HasValue) return -1;
        return (b.Value >> f.Bit) & 1;
    }

    /// <summary>Changes just one bit of its byte and checks it by reading it back.</summary>
    static bool WriteBit(GameTools t, long fb, BossFlag f, bool on)
    {
        long a = fb + f.Offset;
        for (int i = 0; i < 3; i++)
        {
            byte? cur = t.G.ReadU8(a);
            if (!cur.HasValue) return false;
            int v = cur.Value;
            if (on) v |= (1 << f.Bit); else v &= ~(1 << f.Bit);
            if (v != cur.Value && !t.G.WriteU8(a, (byte)(v & 0xFF))) return false;
            byte? chk = t.G.ReadU8(a);
            if (chk.HasValue && ((chk.Value >> f.Bit) & 1) == (on ? 1 : 0)) return true;
        }
        return false;
    }

    /// <summary>The table's per-boss record: the main flag and its child flags all get the same value (Alive = 0, Dead = 1).
    /// Flags marked onKill = false are only cleared (Malenia's "encountered" / "first encounter" / "cocoon" flags).</summary>
    static bool SetBoss(GameTools t, long fb, BossDef b, bool dead)
    {
        bool ok = WriteBit(t, fb, b.Main, dead);
        foreach (BossFlag f in b.Also)
        {
            if (dead && !f.OnKill) continue;
            if (!WriteBit(t, fb, f, dead)) ok = false;
        }
        return ok;
    }

    bool Ready(out GameTools t, out long fb)
    {
        fb = 0;
        t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return false; }
        if (data.Error != null || data.Areas.Count == 0) { Say(data.Error ?? "No bosses are loaded.", "bad"); return false; }
        if (t.W.PlayerChr == 0) { Say("Load into the game world first.", "bad"); return false; }
        fb = FlagBase(t, true);
        if (fb == 0)
        {
            Say("The game's event flags (EventFlagMan) are not available yet. Wait a few seconds after loading in and try again. Player tab > Show addresses lists what was found.", "bad");
            return false;
        }
        return true;
    }

    bool Confirm(string text)
    {
        DialogResult r = MessageBox.Show(Host.Main, text, "ERedits - bosses", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        return r == DialogResult.Yes;
    }

    // ------------------------------------------------------------------ actions
    void ApplyBosses(List<BossDef> bosses, bool dead, string label)
    {
        GameTools t; long fb;
        if (!Ready(out t, out fb)) return;
        if (bosses.Count == 0) { Say("Select one or more bosses in the list first.", "bad"); return; }
        int ok = 0, failed = 0;
        foreach (BossDef b in bosses)
        {
            if (SetBoss(t, fb, b, dead)) ok++; else failed++;
        }
        RefreshStates(t, true);
        string what = ok == 1 ? "1 boss" : ok + " bosses";
        if (failed > 0)
            Say(label + ": " + failed + " could not be written (the flag memory was not readable). " + what + " done.", "bad");
        else if (dead)
            Say(label + ": " + what + " marked defeated.", "good");
        else
            Say(label + ": " + what + " revived. They come back when their area loads again (rest at a grace, or travel away and back).", "good");
    }

    /// <summary>The table's bulk scripts: one 4-byte write per listed offset (0 = revive, 255 = defeated).</summary>
    void BulkWrite(GameTools t, long fb, List<long> offsets, bool dead, string label)
    {
        int ok = 0, failed = 0;
        foreach (long off in offsets)
        {
            if (t.G.WriteI32(fb + off, dead ? 255 : 0)) ok++; else failed++;
        }
        RefreshStates(t, true);
        if (failed > 0)
            Say(label + " (table bulk method): " + failed + " of " + (ok + failed) + " writes failed (the flag memory was not readable).", "bad");
        else if (dead)
            Say(label + " (table bulk method): marked defeated.", "good");
        else
            Say(label + " (table bulk method): revived. They come back when their area loads again (rest at a grace, or travel away and back).", "good");
    }

    void AreaAction(bool dead)
    {
        GameTools t; long fb;
        if (!Ready(out t, out fb)) return;
        AreaDef a = SelectedArea();
        if (a == null) { Say("Pick an area in the Area box first.", "bad"); return; }
        string verb = dead ? "mark every boss in " + a.Name + " as defeated" : "revive every boss in " + a.Name;
        if (!Confirm("This will " + verb + ".\n\n" + Warn)) return;
        if (chkBulk.Checked && !a.Dlc && a.Bulk.Count > 0)
        {
            BulkWrite(t, fb, a.Bulk, dead, a.Name);
            return;
        }
        ApplyBosses(new List<BossDef>(a.Bosses), dead, a.Name);
    }

    void GameAction(bool dlc, bool dead)
    {
        GameTools t; long fb;
        if (!Ready(out t, out fb)) return;
        string scope = dlc ? "DLC" : "base-game";
        string verb = dead ? "mark ALL " + scope + " bosses as defeated" : "revive ALL " + scope + " bosses";
        if (!Confirm("This will " + verb + ".\n\n" + Warn)) return;
        string label = dlc ? "All DLC bosses" : "All base-game bosses";
        if (!dlc && chkBulk.Checked && data.AllBulk.Count > 0)
        {
            BulkWrite(t, fb, data.AllBulk, dead, label);
            return;
        }
        List<BossDef> l = new List<BossDef>();
        foreach (AreaDef a in data.Areas)
        {
            if (a.Dlc == dlc) l.AddRange(a.Bosses);
        }
        ApplyBosses(l, dead, label);
    }

    // ------------------------------------------------------------------ live state
    void RefreshStates(GameTools t, bool force)
    {
        if (list == null) return;
        long fb = t.W.PlayerChr != 0 ? FlagBase(t, false) : 0;
        bool changed = false;
        foreach (AreaDef a in data.Areas)
        {
            foreach (BossDef b in a.Bosses)
            {
                int s = fb == 0 ? -1 : ReadBit(t, fb, b.Main);
                int prev;
                if (!state.TryGetValue(b, out prev)) prev = -2;
                if (prev != s) { state[b] = s; changed = true; }
            }
        }
        if (!changed && !force) return;
        if (showBox.SelectedIndex != 0) { Fill(); return; }          // the Alive / Defeated filter may add or remove rows
        foreach (ListViewItem it in list.Items)
        {
            BossDef bd = it.Tag as BossDef;
            if (bd == null) continue;
            int cur;
            if (!state.TryGetValue(bd, out cur)) cur = -1;
            string txt = StateText(cur);
            if (it.SubItems[2].Text != txt) it.SubItems[2].Text = txt;
        }
        list.Invalidate();
    }

    public override void OnAttach(GameTools t) { t.Prewarm(Symbols); }

    public override void OnDetach()
    {
        state.Clear();
        if (list != null) Fill();
    }

    public override void Tick(GameTools t, int tick)
    {
        if (list == null || tick % 5 != 0 || !list.Visible) return;      // twice a second, and only while this tab is shown
        RefreshStates(t, false);
    }
}
