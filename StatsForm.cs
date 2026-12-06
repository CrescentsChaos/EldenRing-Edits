using System.Globalization;

namespace ERNPCedits;

/// <summary>Shared state of the Stats tab and the stats editor window: the profile being edited, the saved profiles,
/// and what to do with them (use for new summons, read from / apply to a summon that is already out).</summary>
internal sealed class StatsUi
{
    public StatProfile Working = new StatProfile();
    public Dictionary<string, StatProfile> Saved = StatLib.LoadProfiles();
    public bool UseForNew;
    public Func<Engine> GetEng;
    public Func<Fighter> GetSel;
    public Action<string, string> Status;
    public Action Changed;                       // refreshes the summary on the Stats tab
    public StatsForm Form;

    /// <summary>A snapshot for the next summons (so later edits never touch a character that is already queued), or null.</summary>
    public StatProfile ForNew() { return (UseForNew && Working.Any) ? Working.Copy() : null; }

    void Say(string m, string k) { if (Status != null) Status(m, k); }

    public void OpenEditor()
    {
        if (Form != null && !Form.IsDisposed) { Form.Show(); Form.BringToFront(); return; }
        Form = new StatsForm(this);
        Form.Show();
    }

    public void NotifyChanged()
    {
        if (Changed != null) Changed();
        if (Form != null && !Form.IsDisposed) Form.UpdateSummary();
    }

    public void ReadFromSelected()
    {
        Engine e = GetEng != null ? GetEng() : null;
        Fighter f = GetSel != null ? GetSel() : null;
        if (e == null) { Say("The game is not attached yet.", "bad"); return; }
        if (f == null) { Say("Click a summoned character in the list first.", "bad"); return; }
        if (!e.Alive(f)) { Say("That character is not alive / loaded.", "bad"); return; }
        StatProfile p = e.Stats.ReadCurrent(f);
        Working = p;
        if (Form != null && !Form.IsDisposed) Form.LoadFromWorking();
        NotifyChanged();
        Say("Read " + p.V.Count + " stats from " + e.SummonLabel(f) + ". Change what you want, then Apply to selected.", "good");
    }

    public void ApplyToSelected()
    {
        Engine e = GetEng != null ? GetEng() : null;
        Fighter f = GetSel != null ? GetSel() : null;
        if (e == null) { Say("The game is not attached yet.", "bad"); return; }
        if (f == null) { Say("Click a summoned character in the list first.", "bad"); return; }
        if (!e.Alive(f)) { Say("That character is not alive / loaded.", "bad"); return; }
        if (!Working.Any) { Say("Nothing is set: tick the stats you want to change first.", "bad"); return; }
        string note = e.Stats.ApplyToFighter(f, Working);
        Say("Stats applied to " + e.SummonLabel(f) + "." + (note != null ? "  " + note : ""), note != null ? "info" : "good");
    }

    public void RestoreRows()
    {
        Engine e = GetEng != null ? GetEng() : null;
        if (e == null) { Say("Nothing to restore.", "good"); return; }
        int n = e.Stats.RestoreAll();
        Say(n > 0 ? "Restored " + n + " borrowed game row(s) to their original values." : "Nothing to restore.", "good");
    }

    public void SaveProfile(string name)
    {
        name = (name ?? "").Trim();
        if (name == "") { Say("Type a name for the profile first.", "bad"); return; }
        Saved[name] = Working.Copy();
        string res;
        bool ok = StatLib.SaveProfiles(Saved, out res);
        Say(ok ? "Saved '" + name + "' to " + res : "Could not write stat_profiles.json: " + res, ok ? "good" : "bad");
    }

    public void DeleteProfile(string name)
    {
        name = (name ?? "").Trim();
        if (!Saved.ContainsKey(name)) { Say("No saved profile with that name.", "bad"); return; }
        Saved.Remove(name);
        string res;
        bool ok = StatLib.SaveProfiles(Saved, out res);
        Say(ok ? "Deleted '" + name + "'." : "Deleted in memory, but the file could not be written: " + res, ok ? "good" : "bad");
    }
}

/// <summary>One stat: tick box + name, number box, unit and a grey hint. Every row shows the plain name; the game's field name is in the tooltip.
/// The row is as tall as its name and hint need, so nothing is cut off (the name wraps and the hint moves under the controls on a narrow window).</summary>
internal sealed class StatRow : Panel, IAutoHeight
{
    public readonly UiCheck Check = new UiCheck();
    public readonly UiNumeric Num = new UiNumeric();
    public readonly Label Unit = new Label();
    public readonly NoteLabel Hint;

    public StatRow(string label, string unit, string hint)
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        Check.Text = label;
        Check.WrapText = true;
        Unit.Text = unit; Unit.Font = Theme.Caption; Unit.ForeColor = Theme.TextMute; Unit.AutoSize = false; Unit.TextAlign = ContentAlignment.MiddleLeft;
        Hint = new NoteLabel(hint);
        Controls.Add(Check); Controls.Add(Num); Controls.Add(Unit); Controls.Add(Hint);
        Height = Theme.S(46);                            // last: setting the height runs OnLayout, which needs Hint
    }

    struct Lay
    {
        public int LabelW, LabelH, LineH, NumX, UnitX, HintX, HintY, HintW, HintH, H;
    }

    Lay Calc(int width)
    {
        Lay l = new Lay();
        width = Math.Max(Theme.S(300), width);
        int textStart = Theme.S(1) + Theme.S(16) + Theme.S(9);
        int need = Theme.TextWidth(Check.Text, Check.Font) + textStart + Theme.S(6);       // the whole name on one line
        int cap = Math.Max(Theme.S(130), (int)(width * 0.38));
        l.LabelW = Math.Min(need, cap);
        l.LabelH = need <= l.LabelW ? Theme.S(32) : Check.HeightForWidth(l.LabelW);        // too long for the column: it wraps
        l.LineH = Math.Max(Theme.S(46), l.LabelH + Theme.S(10));
        l.NumX = l.LabelW + Theme.S(8);
        l.UnitX = l.NumX + Theme.S(150) + Theme.S(8);
        int hx = l.UnitX + Theme.S(36) + Theme.S(8);
        int hw = width - hx;
        if (hw >= Theme.S(150))                                                            // the hint sits to the right
        {
            l.HintX = hx; l.HintW = hw;
            l.HintH = Hint.HeightFor(hw);
            l.H = Math.Max(l.LineH, l.HintH + Theme.S(14));
            l.HintY = (l.H - l.HintH) / 2;
        }
        else                                                                               // too narrow: the hint goes under the controls
        {
            l.HintX = textStart; l.HintW = Math.Max(Theme.S(100), width - textStart);
            l.HintH = Hint.HeightFor(l.HintW);
            l.HintY = l.LineH - Theme.S(4);
            l.H = l.HintY + l.HintH + Theme.S(10);
        }
        return l;
    }

    public int HeightFor(int width)
    {
        if (Hint == null) return Height;
        return Calc(width).H;
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (Hint == null) return;
        Lay l = Calc(Width);
        Check.SetBounds(0, (l.LineH - l.LabelH) / 2, l.LabelW, l.LabelH);
        Num.SetBounds(l.NumX, (l.LineH - Theme.S(32)) / 2, Theme.S(150), Theme.S(32));
        Unit.SetBounds(l.UnitX, 0, Theme.S(36), l.LineH);
        Hint.SetBounds(l.HintX, l.HintY, l.HintW, l.HintH);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using (Pen p = new Pen(Theme.Border)) e.Graphics.DrawLine(p, 0, Height - 1, Width, Height - 1);
    }
}

/// <summary>The stats editor: one page per group (Health, Attack power, Defense, ...), one row per stat. A stat that is not ticked
/// keeps the game's own value.</summary>
internal sealed class StatsForm : Form
{
    readonly StatsUi ui;
    readonly Dictionary<string, UiCheck> checks = new Dictionary<string, UiCheck>();
    readonly Dictionary<string, UiNumeric> boxes = new Dictionary<string, UiNumeric>();
    readonly ToolTip tip = Theme.MakeTip();
    readonly List<NavItem> railItems = new List<NavItem>();
    readonly List<ScrollPage> groupPages = new List<ScrollPage>();
    Stack top;
    BufPanel rail, bodyHost;
    TextBox profileBox;
    UiCombo profileList, presetBox;
    NoteLabel summary;
    bool loading, refreshing;

    public StatsForm(StatsUi ui)
    {
        this.ui = ui;
        Theme.StyleForm(this);
        Text = "Summon stats";
        ClientSize = new Size(Theme.S(1060), Theme.S(780));
        MinimumSize = new Size(Theme.S(820), Theme.S(560));
        StartPosition = FormStartPosition.CenterParent;
        Kit kit = new Kit(tip);

        top = new Stack();
        top.PadL = Theme.S(20); top.PadR = Theme.S(20); top.PadT = Theme.S(16); top.PadB = Theme.S(10);
        top.BackColor = Theme.Bg;
        Controls.Add(top);
        Card cp = kit.AddCard(top, "Stat profile", "Tick only what you want to change: everything else keeps the game's own value.", Ic.Stats);
        FlowRow r = kit.Row(cp);
        profileBox = kit.Field(r, "Profile name", "", 220, "name to save as", "Type a name and press Save to keep the current stats.");
        profileList = kit.Combo(r, "Saved profiles", 220, "Pick a saved profile to load it.");
        UiButton bSave = kit.Button(r, "Save", BtnKind.Secondary, 0, Ic.Save, "Save the stats as a profile with the name on the left.");
        UiButton bDel = kit.Button(r, "Delete", BtnKind.Danger, "Delete the profile with the name on the left.");
        presetBox = kit.Combo(r, "Preset", 220, "Ready-made stat sets.");
        foreach (string n in StatLib.PresetNames) presetBox.Items.Add(n);
        UiButton bPre = kit.Button(r, "Load preset", BtnKind.Secondary);
        UiButton bClr = kit.Button(r, "Clear all", BtnKind.Ghost, "Untick every stat.");
        r = kit.Row(cp);
        UiButton bRead = kit.Button(r, "Read from selected summon", BtnKind.Secondary, "Fill the editor with what the character selected in the list has right now.");
        UiButton bApply = kit.Button(r, "Apply to selected summon", BtnKind.Primary, 0, Ic.Check, "Give these stats to the character selected in the list.");
        UiCheck useNew = kit.Check(r, "Use for new summons", ui.UseForNew, "Every summon you queue from now on (including saved custom NPCs and batches) gets these stats.");
        r = kit.Row(cp);
        summary = kit.Note(r, "");
        summary.NoteFont = Theme.Body; summary.Tone = Theme.TextDim;

        profileList.SelectedIndexChanged += delegate
        {
            if (refreshing) return;
            string nm = profileList.SelectedItem as string;
            if (nm == null) return;
            profileBox.Text = nm;
            StatProfile p;
            if (ui.Saved.TryGetValue(nm, out p)) { ui.Working = p.Copy(); LoadFromWorking(); ui.NotifyChanged(); }
        };
        bSave.Click += delegate { ui.SaveProfile(profileBox.Text); RefreshProfiles(); };
        bDel.Click += delegate { ui.DeleteProfile(profileBox.Text); RefreshProfiles(); };
        bPre.Click += delegate
        {
            if (presetBox.SelectedItem == null) return;
            ui.Working = StatLib.Preset((string)presetBox.SelectedItem);
            LoadFromWorking(); ui.NotifyChanged();
        };
        bClr.Click += delegate { ui.Working = new StatProfile(); LoadFromWorking(); ui.NotifyChanged(); };
        bRead.Click += delegate { ui.ReadFromSelected(); };
        bApply.Click += delegate { ui.ApplyToSelected(); };
        useNew.CheckedChanged += delegate { ui.UseForNew = useNew.Checked; ui.NotifyChanged(); };

        rail = new BufPanel();
        rail.BackColor = Theme.Bg;
        Controls.Add(rail);
        bodyHost = new BufPanel();
        bodyHost.BackColor = Theme.Bg;
        Controls.Add(bodyHost);

        int gi = 0;
        foreach (string g in StatLib.Groups)
        {
            int idx = gi++;
            NavItem ni = new NavItem(g, null);
            ni.Click += delegate { SelectGroup(idx); };
            rail.Controls.Add(ni);
            railItems.Add(ni);

            ScrollPage page = new ScrollPage();
            page.Content.PadL = Theme.S(8); page.Content.PadR = Theme.S(20);
            bodyHost.Controls.Add(page);
            groupPages.Add(page);
            Card card = kit.AddCard(page.Content, g, null, null);
            card.Body.Gap = 0;
            if (g == "Attack power")
                kit.Note(card, "Attack power is applied through a spare SpEffect row that is attached to the NPC (1.0x = unchanged).");
            if (g == "Body parts and parry")
                kit.Note(card, "The param table does not name the body parts: Head / Body / Limb assume parts 1 / 2 / 3-8. Parry Count has no param field, so it is not here.");
            if (g == "Status resistance")
                kit.Note(card, "Set on the NPC's param row and on the character itself. A huge value makes the effect practically impossible to trigger.");
            foreach (StatDef d in StatLib.All)
            {
                if (d.Group != g) continue;
                AddRow(card, d);
            }
        }
        FormClosed += delegate { if (ui.Form == this) ui.Form = null; };
        Resize += delegate { LayoutAll(); };
        RefreshProfiles();
        LoadFromWorking();
        UpdateSummary();
        SelectGroup(0);
        LayoutAll();
    }

    void SelectGroup(int i)
    {
        for (int k = 0; k < groupPages.Count; k++)
        {
            groupPages[k].Visible = k == i;
            railItems[k].Selected = k == i;
        }
    }

    void LayoutAll()
    {
        if (top == null || rail == null) return;
        int W = ClientSize.Width, H = ClientSize.Height;
        top.SetBounds(0, 0, W, top.Height);
        top.PerformLayout();
        int th = top.Height;
        int rw = Theme.S(216);
        foreach (string gn in StatLib.Groups) rw = Math.Max(rw, Theme.TextWidth(gn, Theme.Semi) + Theme.S(24 + 14 + 12));
        rw = Math.Min(rw, Math.Max(Theme.S(216), W / 3));
        rail.SetBounds(Theme.S(12), th, rw, Math.Max(10, H - th - Theme.S(12)));
        int y = Theme.S(4);
        foreach (NavItem ni in railItems) { ni.SetBounds(0, y, rail.Width, Theme.S(40)); y += Theme.S(42); }
        bodyHost.SetBounds(rw + Theme.S(16), th, Math.Max(10, W - rw - Theme.S(16)), Math.Max(10, H - th));
        foreach (ScrollPage p in groupPages) p.SetBounds(0, 0, bodyHost.Width, bodyHost.Height);
    }

    void AddRow(Card card, StatDef d)
    {
        string unit = d.Unit == "%" ? "%" : d.Unit == "x" ? "x" : d.Unit == "s" ? "sec" : "";
        StatRow row = new StatRow(d.Label, unit, d.Hint);
        card.Body.Controls.Add(row);
        UiCheck c = row.Check;
        UiNumeric n = row.Num;
        n.DecimalPlaces = d.Dec;
        n.Minimum = (decimal)d.Min; n.Maximum = (decimal)d.Max; n.Increment = (decimal)d.Step;
        n.Value = (decimal)Math.Max(d.Min, Math.Min(d.Max, d.Def));
        n.Enabled = false;
        string tt = d.Label + "\r\nGame field: " + d.Field + "\r\n" + d.Hint;
        tip.SetToolTip(c, tt); tip.SetToolTip(n, tt); tip.SetToolTip(row.Hint, tt);
        checks[d.Label] = c; boxes[d.Label] = n;

        c.CheckedChanged += delegate
        {
            n.Enabled = c.Checked;
            if (loading) return;
            if (c.Checked) ui.Working.V[d.Label] = (double)n.Value; else ui.Working.V.Remove(d.Label);
            ui.NotifyChanged();
        };
        n.ValueChanged += delegate
        {
            if (loading || !c.Checked) return;
            ui.Working.V[d.Label] = (double)n.Value;
            ui.NotifyChanged();
        };
    }

    void RefreshProfiles()
    {
        refreshing = true;
        string keep = profileBox.Text;
        profileList.Items.Clear();
        List<string> names = new List<string>(ui.Saved.Keys);
        names.Sort(StringComparer.OrdinalIgnoreCase);
        foreach (string s in names) profileList.Items.Add(s);
        int ix = names.IndexOf(keep);
        if (ix >= 0) profileList.SelectedIndex = ix;
        refreshing = false;
    }

    public void LoadFromWorking()
    {
        loading = true;
        foreach (StatDef d in StatLib.All)
        {
            double v;
            bool on = ui.Working.V.TryGetValue(d.Label, out v);
            UiCheck c = checks[d.Label]; UiNumeric n = boxes[d.Label];
            c.Checked = on;
            n.Enabled = on;
            if (on) n.Value = (decimal)Math.Max(d.Min, Math.Min(d.Max, v));
        }
        loading = false;
        UpdateSummary();
    }

    public void UpdateSummary()
    {
        if (summary != null) summary.Text = StatLib.Describe(ui.Working);
    }
}
