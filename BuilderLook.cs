using System.Globalization;

namespace ERNPCedits;

/// <summary>One single-byte face value: name, slider and a number box.</summary>
internal sealed class LookRow : Panel
{
    public readonly Label Lab = new Label();
    public readonly UiSlider Bar = new UiSlider();
    public readonly TextBox Box = new TextBox();
    readonly Frame boxFrame;

    public LookRow(string label)
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        Lab.Text = label; Lab.Font = Theme.Body; Lab.ForeColor = Theme.Text; Lab.AutoSize = false; Lab.UseMnemonic = false;
        Lab.TextAlign = ContentAlignment.MiddleLeft; Lab.AutoEllipsis = true;
        Box.BorderStyle = BorderStyle.None; Box.Font = Theme.Body; Box.TextAlign = HorizontalAlignment.Center;
        boxFrame = new Frame(Box, true);
        boxFrame.Pad = Theme.S(5);
        Bar.Minimum = 0; Bar.Maximum = 255; Bar.Dim = true;
        Controls.Add(Lab); Controls.Add(Bar); Controls.Add(boxFrame);
        Size = new Size(Theme.S(470), Theme.S(36));
    }

    public Control[] Hosts { get { return new Control[] { Lab, Bar, boxFrame }; } }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        Lab.SetBounds(0, 0, Theme.S(176), Height);
        boxFrame.SetBounds(Width - Theme.S(58), (Height - Theme.S(30)) / 2, Theme.S(58), Theme.S(30));
        Bar.SetBounds(Theme.S(182), (Height - Bar.Height) / 2, Math.Max(40, Width - Theme.S(182) - Theme.S(68)), Bar.Height);
    }
}

/// <summary>A colour: a swatch, its name and the Red / Green / Blue boxes.</summary>
internal sealed class RgbRow : Panel
{
    public readonly UiButton Swatch = new UiButton();
    public readonly Label NameLab = new Label();
    public readonly Label[] Caps = new Label[3];
    public readonly TextBox[] Boxes = new TextBox[3];
    readonly Frame[] frames = new Frame[3];

    public RgbRow(string colourName)
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        Swatch.Kind = BtnKind.Swatch; Swatch.BackColor = Theme.Raised; Swatch.Text = "?";
        NameLab.Text = colourName; NameLab.Font = Theme.Body; NameLab.ForeColor = Theme.Text; NameLab.AutoSize = false; NameLab.UseMnemonic = false;
        NameLab.TextAlign = ContentAlignment.MiddleLeft; NameLab.AutoEllipsis = true;
        Controls.Add(Swatch); Controls.Add(NameLab);
        string[] chan = new string[] { "Red", "Green", "Blue" };
        for (int i = 0; i < 3; i++)
        {
            Caps[i] = new Label();
            Caps[i].Text = chan[i]; Caps[i].Font = Theme.Caption; Caps[i].ForeColor = Theme.TextDim; Caps[i].AutoSize = false;
            Caps[i].TextAlign = ContentAlignment.MiddleRight; Caps[i].UseMnemonic = false;
            Boxes[i] = new TextBox();
            Boxes[i].BorderStyle = BorderStyle.None; Boxes[i].Font = Theme.Body; Boxes[i].TextAlign = HorizontalAlignment.Center;
            frames[i] = new Frame(Boxes[i], true);
            frames[i].Pad = Theme.S(5);
            Controls.Add(Caps[i]); Controls.Add(frames[i]);
        }
        Size = new Size(Theme.S(500), Theme.S(38));      // last: setting the size runs OnLayout, which needs every child above to exist
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (frames[2] == null) return;
        Swatch.SetBounds(0, (Height - Theme.S(28)) / 2, Theme.S(46), Theme.S(28));
        NameLab.SetBounds(Theme.S(56), 0, Theme.S(140), Height);
        int x = Theme.S(200);
        for (int i = 0; i < 3; i++)
        {
            Caps[i].SetBounds(x, 0, Theme.S(40), Height);
            x += Theme.S(44);
            frames[i].SetBounds(x, (Height - Theme.S(30)) / 2, Theme.S(58), Theme.S(30));
            x += Theme.S(58) + Theme.S(8);
        }
    }
}

/// <summary>The Face / Hair and Eyes / Face Shape / Body pages of the builder, and the Look debug tools. Every field is a FaceParam byte
/// shown under a straightforward name (the game's own field name is in the tooltip); a blank box keeps the base face's value.</summary>
internal sealed partial class BuilderForm
{
    readonly Dictionary<string, TextBox> faceBox = new Dictionary<string, TextBox>();
    readonly Dictionary<string, UiSlider> faceBar = new Dictionary<string, UiSlider>();
    readonly Dictionary<string, UiButton> swatch = new Dictionary<string, UiButton>();
    readonly Dictionary<string, string> swatchName = new Dictionary<string, string>();     // colour prefix -> "Hair Color"
    bool lookBusy;

    UiCheck dbgVerbose, dbgRotate;
    TextBox dbgSpare, dbgRow;
    UiCombo dbgField;
    NoteLabel dbgLast;
    System.Windows.Forms.Timer lookTimer;

    // ------------------------------------------------------------------ pages
    void BuildLookPages()
    {
        foreach (LookPreset p in LookPresets.All) preset.Items.Add(p.Name);
        preset.SelectedIndex = 0;
        BuildLookPage(pgFace, "face", "Face: head, skin, age / gender, makeup, tattoo (face paint), scar, accessories.   Blank = keep the base face's value, otherwise 0-255.");
        BuildLookPage(pgHair, "hair", "Hair, beard, eyebrows, eyelashes and eyes.   Blank = keep the base face's value, otherwise 0-255.   A Style box is a style number (Files and Debug > Values in use lists the real ones).");
        BuildLookPage(pgShape, "shape", "The face-shape sliders of the character creator, left/right asymmetry and face texture.   Blank = keep the base face's value.");
        BuildLookPage(pgBody, "body", "The body size sliders (head, chest, abdomen, arms, legs) and body hair.   Blank = keep.   Use 'Fill from game' to see the normal size.");
    }

    void BuildLookPage(ScrollPage page, string tab, string hintText)
    {
        NoteLabel hint = new NoteLabel(hintText);
        page.Content.Controls.Add(hint);
        foreach (string sec in LookDefs.SectionsOf(tab))
        {
            List<FaceField> fl = LookDefs.InSection(tab, sec);
            if (fl.Count == 0) continue;
            Card card = kit.AddCard(page.Content, sec, null, null);
            FlowRow fr = kit.Row(card);
            fr.HGap = Theme.S(16);
            List<FaceField> singles = new List<FaceField>();
            for (int i = 0; i < fl.Count; i++)
            {
                FaceField f = fl[i];
                if (f.IsR && i + 2 < fl.Count && fl[i + 1].Name == f.ColorPrefix + "_G" && fl[i + 2].Name == f.ColorPrefix + "_B")
                {
                    AddRgb(fr, f, fl[i + 1], fl[i + 2]);
                    i += 2;
                }
                else singles.Add(f);
            }
            foreach (FaceField sf in singles) AddSingle(fr, sf);
        }
    }

    string FieldTip(FaceField f)
    {
        return f.Label + "   (game field " + f.Name + ", FaceParam +0x" + f.Off.ToString("X2") + ", one byte 0-255).   Blank = keep the base face's value.";
    }

    void AddSingle(FlowRow fr, FaceField f)
    {
        LookRow row = new LookRow(f.Label);
        fr.Controls.Add(row);
        string tt = FieldTip(f);
        foreach (Control c in row.Hosts) tip.SetToolTip(c, tt);
        tip.SetToolTip(row.Box, tt);
        string nm = f.Name;
        row.Bar.ValueChanged += delegate { OnFaceBar(nm); };
        row.Box.TextChanged += delegate { OnFaceText(nm); };
        faceBox[nm] = row.Box; faceBar[nm] = row.Bar;
    }

    /// <summary>A colour is three consecutive bytes (Red, Green, Blue): one row with a swatch, the colour's name and the three boxes.</summary>
    void AddRgb(FlowRow fr, FaceField f0, FaceField f1, FaceField f2)
    {
        string prefix = f0.ColorPrefix;
        string cname = f0.ColorLabel;
        RgbRow row = new RgbRow(cname);
        fr.Controls.Add(row);
        tip.SetToolTip(row.Swatch, cname + ": click to pick a colour (writes " + f0.Label + ", " + f1.Label + ", " + f2.Label + ").");
        row.Swatch.Click += delegate { PickColor(prefix); };
        swatch[prefix] = row.Swatch;
        swatchName[prefix] = cname;
        tip.SetToolTip(row.NameLab, cname + "   (game fields " + f0.Name + ", " + f1.Name + ", " + f2.Name + ")");
        FaceField[] fs = new FaceField[] { f0, f1, f2 };
        for (int i = 0; i < 3; i++)
        {
            string tt = FieldTip(fs[i]);
            tip.SetToolTip(row.Caps[i], tt); tip.SetToolTip(row.Boxes[i], tt);
            string nm = fs[i].Name;
            row.Boxes[i].TextChanged += delegate { OnFaceText(nm); };
            faceBox[nm] = row.Boxes[i];
        }
    }

    // ------------------------------------------------------------------ editing
    static string PrefixOf(string name)
    {
        if (name.Length > 2 && (name.EndsWith("_R") || name.EndsWith("_G") || name.EndsWith("_B"))) return name.Substring(0, name.Length - 2);
        return null;
    }

    void MarkSlider(string name, int? value)
    {
        UiSlider tb;
        if (!faceBar.TryGetValue(name, out tb)) return;
        tb.Dim = !value.HasValue;
        tb.Value = value.HasValue ? value.Value : 0;
        tb.Invalidate();
    }

    void OnFaceBar(string name)
    {
        if (lookBusy) return;
        SetFaceValue(name, faceBar[name].Value);
    }

    void OnFaceText(string name)
    {
        if (lookBusy) return;
        int? v = CnInt(faceBox[name].Text.Trim());
        if (v.HasValue)
        {
            int c = Math.Max(0, Math.Min(255, v.Value));
            editing.Face[name] = c;
            lookBusy = true;
            try { MarkSlider(name, c); } finally { lookBusy = false; }
        }
        else
        {
            editing.Face.Remove(name);
            lookBusy = true;
            try { MarkSlider(name, null); } finally { lookBusy = false; }
        }
        RefreshSwatch(PrefixOf(name));
        RefreshLookInfo();
    }

    void SetFaceValue(string name, int? v)
    {
        TextBox tx;
        if (!faceBox.TryGetValue(name, out tx)) return;
        lookBusy = true;
        try
        {
            if (v.HasValue)
            {
                int c = Math.Max(0, Math.Min(255, v.Value));
                editing.Face[name] = c;
                tx.Text = c.ToString();
                MarkSlider(name, c);
            }
            else
            {
                editing.Face.Remove(name);
                tx.Text = "";
                MarkSlider(name, null);
            }
        }
        finally { lookBusy = false; }
        RefreshSwatch(PrefixOf(name));
        RefreshLookInfo();
    }

    void RefreshSwatch(string prefix)
    {
        UiButton sw;
        if (prefix == null || !swatch.TryGetValue(prefix, out sw)) return;
        int r, g, b;
        if (editing.Face.TryGetValue(prefix + "_R", out r) && editing.Face.TryGetValue(prefix + "_G", out g) && editing.Face.TryGetValue(prefix + "_B", out b))
        {
            sw.BackColor = Color.FromArgb(r, g, b);
            sw.Text = "";
        }
        else
        {
            sw.BackColor = Theme.Raised;
            sw.Text = "?";
        }
        sw.Invalidate();
    }

    void PickColor(string prefix)
    {
        ColorDialog cd = new ColorDialog();
        cd.FullOpen = true; cd.AnyColor = true;
        int r, g, b;
        if (editing.Face.TryGetValue(prefix + "_R", out r) && editing.Face.TryGetValue(prefix + "_G", out g) && editing.Face.TryGetValue(prefix + "_B", out b))
            cd.Color = Color.FromArgb(r, g, b);
        if (cd.ShowDialog(this) != DialogResult.OK) return;
        SetFaceValue(prefix + "_R", cd.Color.R);
        SetFaceValue(prefix + "_G", cd.Color.G);
        SetFaceValue(prefix + "_B", cd.Color.B);
        string cn2;
        Status((swatchName.TryGetValue(prefix, out cn2) ? cn2 : prefix) + " set to " + cd.Color.R + ", " + cd.Color.G + ", " + cd.Color.B + ".", "good");
    }

    /// <summary>Puts editing.Face / editing.FaceBase into every box, bar and swatch.</summary>
    void SyncLookUi()
    {
        if (faceBox.Count == 0) return;
        lookBusy = true;
        try
        {
            foreach (FaceField f in LookDefs.All)
            {
                TextBox tx;
                if (!faceBox.TryGetValue(f.Name, out tx)) continue;
                int v;
                if (editing.Face.TryGetValue(f.Name, out v)) { tx.Text = v.ToString(); MarkSlider(f.Name, Math.Max(0, Math.Min(255, v))); }
                else { tx.Text = ""; MarkSlider(f.Name, null); }
            }
            faceBase.Text = editing.FaceBase.HasValue ? editing.FaceBase.Value.ToString() : "";
            foreach (string pfx in new List<string>(swatch.Keys)) RefreshSwatch(pfx);
        }
        finally { lookBusy = false; }
        RefreshLookInfo();
    }

    void RefreshLookInfo()
    {
        if (lookInfo == null) return;
        int n = editing.Face.Count;
        lookInfo.Text = n == 0 && !editing.FaceBase.HasValue
            ? "No look set: the AI profile's own face and body are used."
            : string.Format("{0} of {1} face values set{2}", n, LookDefs.All.Length, editing.FaceBase.HasValue ? " + base row" : "");
        lookInfo.Tone = n == 0 && !editing.FaceBase.HasValue ? Theme.TextMute : Theme.Accent;
        tip.SetToolTip(lookInfo, n == 0 && !editing.FaceBase.HasValue
            ? "No face / body values: the AI profile's own face and body are used."
            : string.Format("{0} of {1} face / body values set{2}. Save writes the missing ones from the game's base face (game attached), so custom_npc.json keeps the full face.", n, LookDefs.All.Length, editing.FaceBase.HasValue ? ", base face row " + editing.FaceBase.Value : ""));
    }

    void OnFaceBaseText()
    {
        if (lookBusy) return;
        int? v = CnInt(faceBase.Text.Trim());
        editing.FaceBase = (v.HasValue && v.Value > 0) ? v : null;
        RefreshLookInfo();
    }

    void ApplyPreset()
    {
        int i = preset.SelectedIndex;
        if (i < 0 || i >= LookPresets.All.Count) { Status("Pick a preset first.", "bad"); return; }
        LookPreset p = LookPresets.All[i];
        editing.Face = new Dictionary<string, int>(p.V);
        editing.FaceBase = null;
        SyncLookUi();
        Status(p.Name + ": " + p.Note, "good");
    }

    void ClearLook()
    {
        editing.Face = new Dictionary<string, int>();
        editing.FaceBase = null;
        SyncLookUi();
        Status("Look cleared: the AI profile's own face and body will be used.", "good");
    }

    void FillFromGame()
    {
        if (cn.E == null) { Status("The game is not attached, so there is no face to read. Load into the world first.", "bad"); return; }
        ReadForm();
        string info;
        Dictionary<string, int> v = cn.ReadBaseFace(editing, out info);
        if (v == null) { Status("Could not read the base face: " + info, "bad"); return; }
        editing.Face = v;
        SyncLookUi();
        Status("Filled from the game: " + info + ". Every field now holds that face's real value; change what you want.", "good");
    }

    // ------------------------------------------------------------------ debug page
    void BuildDebugGroup(ScrollPage pg)
    {
        Card cd = kit.AddCard(pg.Content, "Look debug (face and body)", "Tools to find out why a look does or does not show in the game.", Ic.Info);
        FlowRow r = kit.Row(cd);
        dbgVerbose = kit.Check(r, "Log every field that is written", cn.LookVerbose, null);
        dbgRotate = kit.Check(r, "Fresh spare face row on every summon", cn.LookRotate,
            "Use this if a changed look does not show when you summon the same NPC again (the game may keep the first face it built for a row).");
        dbgSpare = kit.Field(r, "Spare face row", cn.FaceSpareOverride.HasValue ? cn.FaceSpareOverride.Value.ToString() : "", 130, "auto",
            "The FaceParam row that is borrowed for the look. Blank = the highest row that no game NPC uses.");
        r = kit.Row(cd);
        Act(r, "Check face table", BtnKind.Secondary, null, "FaceParam found? row size, spare rows, what each spare CharaInit row points at, last apply result.",
            delegate { ShowLook("ERedits - Look check", cn.LookCheckReport(ReadForm())); });
        Act(r, "Face rows", BtnKind.Secondary, null, "Every FaceParam row with its main values and which game CharaInit rows use it. Pick one as 'Base face row'.",
            delegate { Cursor = Cursors.WaitCursor; try { ShowLook("ERedits - Face rows", cn.FaceRowsReport()); } finally { Cursor = Cursors.Default; } });
        Act(r, "Last apply log", BtnKind.Secondary, null, "What happened each time a build with a look was written into the game.",
            delegate { ShowLook("ERedits - Look apply log", cn.LookLogText()); });
        Act(r, "Save log to file", BtnKind.Secondary, Ic.Save, "Writes the check and the log to ERedits_look_debug.txt next to ERedits.exe.", delegate
        {
            string p = cn.LookDebugFile(ReadForm());
            Status(p.StartsWith("ERROR") ? "Could not write the log: " + p : "Look log written to " + p, p.StartsWith("ERROR") ? "bad" : "good");
        });
        r = kit.Row(cd);
        dbgField = kit.Combo(r, "Values in use for field", 300, null);
        dbgField.DropDownHeight = Theme.S(24 * 17);
        foreach (FaceField f in LookDefs.All) dbgField.Items.Add(f.Label);
        dbgField.SelectedIndex = 0;
        Act(r, "Values in use", BtnKind.Secondary, null,
            "Which numbers the game's own face rows use for this field (and the most common one). Use it to find real Hair Style / Beard Style / Tattoo Style numbers and the normal body size.",
            delegate
            {
                Cursor = Cursors.WaitCursor;
                try { ShowLook("ERedits - Values in use: " + dbgField.Text, cn.FaceValuesReport(dbgField.Text)); } finally { Cursor = Cursors.Default; }
            });
        dbgRow = kit.Field(r, "Dump face row id", "", 150, "row id", null);
        Act(r, "Dump row", BtnKind.Secondary, null, "Every FaceParam field of one row, under its straightforward name.", delegate
        {
            int? id = CnInt(dbgRow.Text.Trim());
            if (!id.HasValue) { Status("Type a FaceParam row id (see Face rows).", "bad"); return; }
            ShowLook("ERedits - FaceParam row " + id.Value, cn.FaceDumpReport(id.Value));
        });
        r = kit.Row(cd);
        kit.Note(r, "How it works: when a build with a look is summoned, a spare FaceParam row is filled (start = the AI profile's face or the Base face row, then your values on top) " +
                    "and the build's spare CharaInit row is pointed at it with npcPlayerFaceGenId (+A4). 'Restore game rows' (or closing ERedits) puts every row back.");
        kit.Note(r, "If nothing changes in the game: run 'Check face table' (is FaceParam found, is the row size 240?), summon, then read 'Last apply log' (row write must say 'identical'). " +
                    "If the log says applied but the face is unchanged, tick 'Fresh spare face row on every summon', or type another row in 'Spare face row'.");
        dbgLast = kit.Note(r, "Last apply: (none yet)");
        dbgLast.NoteFont = Theme.Body;
        dbgLast.Tone = Theme.TextDim;

        EventHandler opts = delegate
        {
            if (busy) return;
            cn.SetLookOptions(dbgVerbose.Checked, dbgRotate.Checked, dbgSpare.Text);
        };
        dbgVerbose.CheckedChanged += opts;
        dbgRotate.CheckedChanged += opts;
        dbgSpare.TextChanged += opts;

        lookTimer = new System.Windows.Forms.Timer();
        lookTimer.Interval = 1000;
        lookTimer.Tick += delegate
        {
            string l = cn.LastLookLine;
            dbgLast.Text = "Last apply: " + (string.IsNullOrEmpty(l) ? "(none yet)" : (l.Length > 170 ? l.Substring(0, 170) + "..." : l));
        };
        lookTimer.Start();
        FormClosed += delegate { lookTimer.Stop(); lookTimer.Dispose(); };
    }

    void ShowLook(string caption, string text)
    {
        MainForm.ShowText(this, caption, text);
    }
}
