using System.Globalization;

namespace ERNPCedits;

/// <summary>The Face / Hair and Eyes / Face Shape / Body tabs of the builder, and the Look debug tools. Every field is a FaceParam byte
/// shown under a straightforward name (the game's own field name is in the tooltip); a blank box keeps the base face's value.</summary>
internal sealed partial class BuilderForm
{
    readonly Dictionary<string, TextBox> faceBox = new Dictionary<string, TextBox>();
    readonly Dictionary<string, TrackBar> faceBar = new Dictionary<string, TrackBar>();
    readonly Dictionary<string, Button> swatch = new Dictionary<string, Button>();
    readonly Dictionary<string, string> swatchName = new Dictionary<string, string>();     // colour prefix -> "Hair Color"
    bool lookBusy;

    CheckBox dbgVerbose, dbgRotate;
    TextBox dbgSpare, dbgRow;
    ComboBox dbgField;
    Label dbgLast;
    System.Windows.Forms.Timer lookTimer;

    // ------------------------------------------------------------------ pages
    void BuildLookPages()
    {
        foreach (LookPreset p in LookPresets.All) preset.Items.Add(p.Name);
        preset.SelectedIndex = 0;
        BuildLookPage(tpFace, "face", "Face: head, skin, age / gender, makeup, tattoo (face paint), scar, accessories.   Blank = keep the base face's value, otherwise 0-255.");
        BuildLookPage(tpHair, "hair", "Hair, beard, eyebrows, eyelashes and eyes.   Blank = keep the base face's value, otherwise 0-255.   A Style box is a style number (Files and Debug > Values in use lists the real ones).");
        BuildLookPage(tpShape, "shape", "The face-shape sliders of the character creator, left/right asymmetry and face texture.   Blank = keep the base face's value.");
        BuildLookPage(tpBody, "body", "The body size sliders (head, chest, abdomen, arms, legs) and body hair.   Blank = keep.   Use 'Fill from game' to see the normal size.");
    }

    void BuildLookPage(TabPage tp, string tab, string hintText)
    {
        Panel pan = new Panel();
        pan.Dock = DockStyle.Fill; pan.AutoScroll = true;
        tp.Controls.Add(pan);                                   // added first, so the top strip below docks before it
        Panel top = new Panel();
        top.Dock = DockStyle.Top; top.Height = 24;
        tp.Controls.Add(top);
        Label hint = new Label();
        hint.Text = hintText; hint.AutoSize = true; hint.Left = 8; hint.Top = 5; hint.ForeColor = MainForm.COL_DIM;
        top.Controls.Add(hint);

        int y = 6;
        foreach (string sec in LookDefs.SectionsOf(tab))
        {
            List<FaceField> fl = LookDefs.InSection(tab, sec);
            if (fl.Count == 0) continue;
            Label h = new Label();
            h.Text = sec; h.AutoSize = false; h.UseMnemonic = false;
            h.Font = new Font(Font, FontStyle.Bold); h.ForeColor = MainForm.COL_TITLE_BG;
            h.SetBounds(6, y, 900, 18);
            pan.Controls.Add(h);
            y += 22;
            List<FaceField> singles = new List<FaceField>();
            for (int i = 0; i < fl.Count; i++)
            {
                FaceField f = fl[i];
                if (f.IsR && i + 2 < fl.Count && fl[i + 1].Name == f.ColorPrefix + "_G" && fl[i + 2].Name == f.ColorPrefix + "_B")
                {
                    AddRgb(pan, f, fl[i + 1], fl[i + 2], y);
                    y += 30;
                    i += 2;
                }
                else singles.Add(f);
            }
            for (int i = 0; i < singles.Count; i++)
            {
                int col = i % 2;
                AddSingle(pan, singles[i], 6 + col * 470, y);
                if (col == 1 || i == singles.Count - 1) y += 30;
            }
            y += 10;
        }
    }

    string FieldTip(FaceField f)
    {
        return f.Label + "   (game field " + f.Name + ", FaceParam +0x" + f.Off.ToString("X2") + ", one byte 0-255).   Blank = keep the base face's value.";
    }

    void AddSingle(Panel pan, FaceField f, int x, int y)
    {
        Label lab = new Label();
        lab.AutoSize = false; lab.UseMnemonic = false; lab.Text = f.Label;
        lab.SetBounds(x, y + 5, 176, 17);
        TrackBar tb = new TrackBar();
        tb.AutoSize = false; tb.Minimum = 0; tb.Maximum = 255; tb.TickStyle = TickStyle.None; tb.SmallChange = 1; tb.LargeChange = 10;
        tb.SetBounds(x + 178, y, 200, 26);
        TextBox tx = new TextBox();
        tx.SetBounds(x + 382, y + 2, 44, 22);
        pan.Controls.Add(lab); pan.Controls.Add(tb); pan.Controls.Add(tx);
        string tt = FieldTip(f);
        tip.SetToolTip(lab, tt); tip.SetToolTip(tb, tt); tip.SetToolTip(tx, tt);
        string nm = f.Name;
        tb.ValueChanged += delegate { OnFaceBar(nm); };
        tx.TextChanged += delegate { OnFaceText(nm); };
        faceBox[nm] = tx; faceBar[nm] = tb;
    }

    /// <summary>A colour is three consecutive bytes (Red, Green, Blue): one row with a swatch, the colour's name and the three boxes.</summary>
    void AddRgb(Panel pan, FaceField fr, FaceField fg, FaceField fb, int y)
    {
        Button sw = new Button();
        sw.SetBounds(6, y, 34, 24);
        sw.FlatStyle = FlatStyle.Flat; sw.UseVisualStyleBackColor = false; sw.BackColor = MainForm.C_TABOFF; sw.Text = "";
        pan.Controls.Add(sw);
        string prefix = fr.ColorPrefix;
        string cname = fr.ColorLabel;
        tip.SetToolTip(sw, cname + ": click to pick a colour (writes " + fr.Label + ", " + fg.Label + ", " + fb.Label + ").");
        sw.Click += delegate { PickColor(prefix); };
        swatch[prefix] = sw;
        swatchName[prefix] = cname;
        Label grp = new Label();
        grp.AutoSize = false; grp.UseMnemonic = false; grp.Text = cname;
        grp.SetBounds(48, y + 5, 190, 17);
        pan.Controls.Add(grp);
        tip.SetToolTip(grp, cname + "   (game fields " + fr.Name + ", " + fg.Name + ", " + fb.Name + ")");
        int x = 244;
        string[] chan = new string[] { "Red", "Green", "Blue" };
        int ci = 0;
        foreach (FaceField f in new FaceField[] { fr, fg, fb })
        {
            Label lab = new Label();
            string ct = chan[ci++];
            lab.AutoSize = false; lab.UseMnemonic = false; lab.Text = ct;
            int w = Tw(ct) + 4;
            lab.SetBounds(x, y + 5, w, 17);
            x += w + 2;
            TextBox tx = new TextBox();
            tx.SetBounds(x, y + 2, 38, 22);
            x += 38 + 16;
            pan.Controls.Add(lab); pan.Controls.Add(tx);
            string tt = FieldTip(f);
            tip.SetToolTip(lab, tt); tip.SetToolTip(tx, tt);
            string nm = f.Name;
            tx.TextChanged += delegate { OnFaceText(nm); };
            faceBox[nm] = tx;
        }
    }

    // ------------------------------------------------------------------ editing
    static string PrefixOf(string name)
    {
        if (name.Length > 2 && (name.EndsWith("_R") || name.EndsWith("_G") || name.EndsWith("_B"))) return name.Substring(0, name.Length - 2);
        return null;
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
            TrackBar tb;
            if (faceBar.TryGetValue(name, out tb))
            {
                lookBusy = true;
                try { tb.Value = c; } finally { lookBusy = false; }
            }
        }
        else editing.Face.Remove(name);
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
            TrackBar tb;
            faceBar.TryGetValue(name, out tb);
            if (v.HasValue)
            {
                int c = Math.Max(0, Math.Min(255, v.Value));
                editing.Face[name] = c;
                tx.Text = c.ToString();
                if (tb != null) tb.Value = c;
            }
            else
            {
                editing.Face.Remove(name);
                tx.Text = "";
                if (tb != null) tb.Value = 0;
            }
        }
        finally { lookBusy = false; }
        RefreshSwatch(PrefixOf(name));
        RefreshLookInfo();
    }

    void RefreshSwatch(string prefix)
    {
        Button sw;
        if (prefix == null || !swatch.TryGetValue(prefix, out sw)) return;
        int r, g, b;
        if (editing.Face.TryGetValue(prefix + "_R", out r) && editing.Face.TryGetValue(prefix + "_G", out g) && editing.Face.TryGetValue(prefix + "_B", out b))
        {
            sw.BackColor = Color.FromArgb(r, g, b);
            sw.Text = "";
        }
        else
        {
            sw.BackColor = MainForm.C_TABOFF;
            sw.Text = "?";
        }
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
                TrackBar tb;
                faceBar.TryGetValue(f.Name, out tb);
                int v;
                if (editing.Face.TryGetValue(f.Name, out v)) { tx.Text = v.ToString(); if (tb != null) tb.Value = Math.Max(0, Math.Min(255, v)); }
                else { tx.Text = ""; if (tb != null) tb.Value = 0; }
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
            ? "no look set"
            : string.Format("{0} of {1} face values set{2}", n, LookDefs.All.Length, editing.FaceBase.HasValue ? " + base row" : "");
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

    // ------------------------------------------------------------------ debug
    void BuildDebugGroup(TabPage tp)
    {
        GroupBox g = Group(tp, "Look debug (face and body)", 4, 80, 960, 250);
        Row r = new Row(g, 4); r.X = 12;
        dbgVerbose = new CheckBox();
        dbgVerbose.Text = "Log every field that is written"; dbgVerbose.Checked = cn.LookVerbose;
        Put(r, dbgVerbose, Tw(dbgVerbose.Text) + 30, 0, 2);
        dbgRotate = new CheckBox();
        dbgRotate.Text = "Fresh spare face row on every summon"; dbgRotate.Checked = cn.LookRotate;
        Put(r, dbgRotate, Tw(dbgRotate.Text) + 30, 0, 2);
        Tip(dbgRotate, "Use this if a changed look does not show when you summon the same NPC again (the game may keep the first face it built for a row).");
        Lbl(r, "Spare face row (blank = auto):", false);
        dbgSpare = Tip(Edit(r, cn.FaceSpareOverride.HasValue ? cn.FaceSpareOverride.Value.ToString() : "", 70),
            "The FaceParam row that is borrowed for the look. Blank = the highest row that no game NPC uses.");

        r = new Row(g, 38); r.X = 12;
        Button bCheck = Tip(Btn(r, "Check face table"), "FaceParam found? row size, spare rows, what each spare CharaInit row points at, last apply result.");
        Button bRows = Tip(Btn(r, "Face rows"), "Every FaceParam row with its main values and which game CharaInit rows use it. Pick one as 'Base face row'.");
        Button bLog = Tip(Btn(r, "Last apply log"), "What happened each time a build with a look was written into the game.");
        Button bSaveLog = Tip(Btn(r, "Save log to file"), "Writes the check and the log to summoner_look_debug.txt next to Summoner.exe.");

        r = new Row(g, 74); r.X = 12;
        Lbl(r, "Values in use for field:", false);
        dbgField = Cmb(r, 280);
        dbgField.DropDownHeight = 24 * 17;
        foreach (FaceField f in LookDefs.All) dbgField.Items.Add(f.Label);
        dbgField.SelectedIndex = 0;
        Button bVals = Tip(Btn(r, "Values in use"), "Which numbers the game's own face rows use for this field (and the most common one). Use it to find real Hair Style / Beard Style / Tattoo Style numbers and the normal body size.");
        r.X += 20;
        Lbl(r, "Dump face row id:", false);
        dbgRow = Edit(r, "", 80);
        Button bDump = Tip(Btn(r, "Dump row"), "Every FaceParam field of one row, under its straightforward name.");

        Label h1 = new Label();
        h1.AutoSize = true; h1.Left = 12; h1.Top = 116 + GDY; h1.ForeColor = MainForm.COL_DIM;
        h1.Text = "How it works: when a build with a look is summoned, a spare FaceParam row is filled (start = the AI profile's face or the Base face row, then your values on top)\r\n" +
                  "and the build's spare CharaInit row is pointed at it with npcPlayerFaceGenId (+A4). 'Restore game rows' (or closing Summoner) puts every row back.";
        g.Controls.Add(h1);
        Label h2 = new Label();
        h2.AutoSize = true; h2.Left = 12; h2.Top = 156 + GDY; h2.ForeColor = MainForm.COL_DIM;
        h2.Text = "If nothing changes in the game: run 'Check face table' (is FaceParam found, is the row size 240?), summon, then read 'Last apply log' (row write must say 'identical').\r\n" +
                  "If the log says applied but the face is unchanged, tick 'Fresh spare face row on every summon', or type another row in 'Spare face row'.";
        g.Controls.Add(h2);

        dbgLast = new Label();
        dbgLast.AutoSize = true; dbgLast.Left = 12; dbgLast.Top = 206 + GDY; dbgLast.ForeColor = MainForm.COL_INFO;
        dbgLast.Text = "Last apply: (none yet)";
        g.Controls.Add(dbgLast);

        EventHandler opts = delegate
        {
            if (busy) return;
            cn.SetLookOptions(dbgVerbose.Checked, dbgRotate.Checked, dbgSpare.Text);
        };
        dbgVerbose.CheckedChanged += opts;
        dbgRotate.CheckedChanged += opts;
        dbgSpare.TextChanged += opts;

        bCheck.Click += delegate { ShowLook("Summoner - Look check", cn.LookCheckReport(ReadForm())); };
        bRows.Click += delegate { Cursor = Cursors.WaitCursor; try { ShowLook("Summoner - Face rows", cn.FaceRowsReport()); } finally { Cursor = Cursors.Default; } };
        bLog.Click += delegate { ShowLook("Summoner - Look apply log", cn.LookLogText()); };
        bSaveLog.Click += delegate
        {
            string p = cn.LookDebugFile(ReadForm());
            Status(p.StartsWith("ERROR") ? "Could not write the log: " + p : "Look log written to " + p, p.StartsWith("ERROR") ? "bad" : "good");
        };
        bVals.Click += delegate { Cursor = Cursors.WaitCursor; try { ShowLook("Summoner - Values in use: " + dbgField.Text, cn.FaceValuesReport(dbgField.Text)); } finally { Cursor = Cursors.Default; } };
        bDump.Click += delegate
        {
            int? id = CnInt(dbgRow.Text.Trim());
            if (!id.HasValue) { Status("Type a FaceParam row id (see Face rows).", "bad"); return; }
            ShowLook("Summoner - FaceParam row " + id.Value, cn.FaceDumpReport(id.Value));
        };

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
