using System.Globalization;

namespace ERNPCedits;

/// <summary>"Custom NPC builder": weapons, armor, spells, items, stats, face / body and a name for a humanoid summon (port of CN.openBuilder).</summary>
internal sealed partial class BuilderForm : Form
{
    const int GDY = 16;

    static Build editing;                                 // CN.edit: the build being edited survives closing the window

    readonly MainForm main;
    readonly CustomNpc cn;
    readonly ToolTip tip = new ToolTip();

    TextBox name, aiSearch, level, hp, npcId, team, search, up, countBox, cid, folder, faceBase;
    TabControl tabs;
    TabPage tpFace, tpHair, tpShape, tpBody;
    Label lookInfo;
    readonly Dictionary<string, TextBox> stat = new Dictionary<string, TextBox>();
    ComboBox saved, ai, catBox, preset;
    ListView slots;
    ListBox list;
    Label files, status;

    int sel;
    bool busy;
    List<AiEntry> aiAll = new List<AiEntry>();
    List<AiEntry> aiList = new List<AiEntry>();
    List<PickEntry> res = new List<PickEntry>();

    public BuilderForm(MainForm main, CustomNpc cn)
    {
        this.main = main;
        this.cn = cn;
        if (editing == null) editing = CustomNpc.NewBuild("My NPC");
        Text = "Custom NPC builder - Summoner " + MainForm.VERSION;
        Font = new Font("Segoe UI", 9f);
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(1000, 762);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        tip.ShowAlways = true;
        Build_();
        Reload();
        sel = 0;
        RefreshCats();
        Status("Build a character, press Save to keep it in custom_npc.json, or summon it straight away.", null);
    }

    // ------------------------------------------------------------------ helpers
    int Tw(string s) { return TextRenderer.MeasureText(s, Font, new Size(int.MaxValue, 0), TextFormatFlags.NoPadding).Width; }

    static int Dy(Control p) { return p is GroupBox ? GDY : 0; }

    T Put<T>(Row r, T c, int w, int h, int dy) where T : Control
    {
        c.Left = r.X; c.Top = r.Y + dy + Dy(r.P); c.Width = w;
        if (h > 0) c.Height = h;
        r.P.Controls.Add(c);
        r.X += w + 8;
        return c;
    }

    Label Lbl(Row r, string text, bool dim)
    {
        Label l = new Label();
        l.AutoSize = false; l.Height = 17; l.Text = text; l.UseMnemonic = false;
        if (dim) l.ForeColor = MainForm.COL_DIM;
        Put(r, l, Tw(text) + 2, 0, 5);
        r.X -= 5;
        return l;
    }

    TextBox Edit(Row r, string text, int w) { TextBox e = new TextBox(); e.Text = text; return Put(r, e, w, 0, 0); }

    Button Btn(Row r, string text, int w, bool bold, int h)
    {
        Button b = new Button();
        b.Text = text; b.UseVisualStyleBackColor = true;
        if (bold) b.Font = new Font(Font, FontStyle.Bold);
        return Put(r, b, w > 0 ? w : Tw(text) + 28, h > 0 ? h : 28, 0);
    }

    Button Btn(Row r, string text) { return Btn(r, text, 0, false, 0); }

    ComboBox Cmb(Row r, int w) { ComboBox c = new ComboBox(); c.DropDownStyle = ComboBoxStyle.DropDownList; return Put(r, c, w, 0, 0); }

    GroupBox Group(string caption, int x, int y, int w, int h) { return Group(this, caption, x, y, w, h); }

    GroupBox Group(Control parent, string caption, int x, int y, int w, int h)
    {
        GroupBox g = new GroupBox();
        g.Text = caption; g.SetBounds(x, y, w, h);
        parent.Controls.Add(g);
        return g;
    }

    T Tip<T>(T c, string text) where T : Control { tip.SetToolTip(c, text); return c; }

    void Status(string msg, string kind)
    {
        status.Text = msg;
        status.ForeColor = kind == "bad" ? MainForm.COL_BAD : (kind == "good" ? MainForm.COL_GOOD : MainForm.COL_INFO);
    }

    static int? CnInt(string s)
    {
        double? d = MainForm.ParseNum(s);
        return d.HasValue ? (int)Math.Floor(d.Value) : (int?)null;
    }

    // ------------------------------------------------------------------ layout
    void Build_()
    {
        Panel hdr = new Panel();
        hdr.BackColor = MainForm.COL_TITLE_BG;
        hdr.SetBounds(0, 0, 1000, 38);
        Controls.Add(hdr);
        Label hl = new Label();
        hl.Text = "CUSTOM NPC BUILDER"; hl.AutoSize = true; hl.Left = 14; hl.Top = 8;
        hl.Font = new Font("Segoe UI", 12f, FontStyle.Bold); hl.ForeColor = Color.White;
        hdr.Controls.Add(hl);
        Label hs = new Label();
        hs.Text = "weapons, armor, spells, items, stats, face and body for a humanoid summon"; hs.AutoSize = true; hs.Left = 250; hs.Top = 12;
        hs.ForeColor = MainForm.C_SUB;
        hdr.Controls.Add(hs);

        GroupBox g = Group("Identity and look", 10, 46, 980, 84);
        Row r = new Row(g, 4); r.X = 12;
        Lbl(r, "Name:", false);
        name = Edit(r, "", 200);
        Lbl(r, "Saved builds:", false);
        saved = Cmb(r, 230);
        Button bLoad = Tip(Btn(r, "Load"), "Load the selected saved build into the editor.");
        Button bSave = Tip(Btn(r, "Save"), "Save this build (equipment, face and body) to custom_npc.json. Every saved NPC gets its full face written: values it does not have yet are read from the game (be in the world), so nothing is lost.");
        Button bDel = Btn(r, "Delete");
        Button bNew = Btn(r, "New");
        r = new Row(g, 34); r.X = 12;
        Lbl(r, "Look preset:", false);
        preset = Cmb(r, 150);
        Button bPreset = Tip(Btn(r, "Apply preset"), "Replaces the face and body values of this build with the preset's.");
        Button bClearLook = Tip(Btn(r, "Clear look"), "Removes every face and body value: the AI profile's own face and body are used.");
        Button bFill = Tip(Btn(r, "Fill from game"), "Reads the real FaceParam values of the face this build starts from, so the sliders show the game's numbers.");
        Lbl(r, "Base face row (FaceParam id):", false);
        faceBase = Tip(Edit(r, "", 70), "Blank = start from the AI profile's own face. A FaceParam row id = start from that row (Files and Debug > Face rows lists them).");
        lookInfo = new Label();
        lookInfo.AutoSize = true; lookInfo.ForeColor = MainForm.COL_DIM; lookInfo.Left = r.X + 4; lookInfo.Top = r.Y + GDY + 5;
        g.Controls.Add(lookInfo);

        tabs = new TabControl();
        tabs.SetBounds(10, 134, 980, 524);
        Controls.Add(tabs);
        TabPage tpEquip = AddTab("Equipment");
        tpFace = AddTab("Face");
        tpHair = AddTab("Hair and Eyes");
        tpShape = AddTab("Face Shape");
        tpBody = AddTab("Body");
        TabPage tpDebug = AddTab("Files and Debug");

        // ---- Equipment tab
        g = Group(tpEquip, "AI and stats", 4, 2, 960, 86);
        r = new Row(g, 4); r.X = 12;
        Lbl(r, "AI (NPC row):", false);
        aiSearch = Tip(Edit(r, "", 80), "Type words to filter the AI list.");
        ai = Cmb(r, 300);
        ai.DropDownHeight = 24 * 17;
        Lbl(r, "Level:", false);
        level = Edit(r, "", 46);
        Lbl(r, "HP x", false);
        hp = Edit(r, "1", 50);
        Lbl(r, "NPC id (override):", false);
        npcId = Tip(Edit(r, "", 90), "An exact NpcParam id. It wins over the AI picked in the list.");
        r = new Row(g, 36); r.X = 12;
        Lbl(r, "Stats:", false);
        foreach (string[] st in CustomNpc.STATS)
        {
            Lbl(r, st[1], false);
            stat[st[0]] = Edit(r, "", 40);
        }
        Lbl(r, "Team ID:", false);
        team = Edit(r, "", 44);

        Label hint = new Label();
        hint.Text = "Pick a slot on the left, search on the right, then double-click an entry (or press Set slot).   Blank level / stats = keep the AI row's own.";
        hint.AutoSize = true; hint.Left = 8; hint.Top = 92; hint.ForeColor = MainForm.COL_DIM;
        tpEquip.Controls.Add(hint);

        g = Group(tpEquip, "Equipment slots", 4, 112, 480, 372);
        slots = new ListView();
        slots.View = View.Details; slots.FullRowSelect = true; slots.GridLines = true; slots.HideSelection = false; slots.MultiSelect = false;
        slots.SetBounds(8, 2 + GDY, 462, 344);
        foreach (object[] c in new object[][] { new object[] { "Slot", 90 }, new object[] { "Item", 200 }, new object[] { "ID", 62 }, new object[] { "Ash of War", 110 } })
        {
            ColumnHeader ch = new ColumnHeader();
            ch.Text = (string)c[0]; ch.Width = (int)c[1];
            slots.Columns.Add(ch);
        }
        g.Controls.Add(slots);

        g = Group(tpEquip, "Pick an item", 488, 112, 470, 372);
        r = new Row(g, 4); r.X = 10;
        Lbl(r, "Search:", false);
        search = Edit(r, "", 170);
        catBox = Cmb(r, 160);
        list = new ListBox();
        list.SetBounds(10, 38 + GDY, 446, 178);
        g.Controls.Add(list);
        r = new Row(g, 222); r.X = 10;
        Lbl(r, "Upgrade +", false);
        up = Edit(r, "0", 38);
        Lbl(r, "Count", false);
        countBox = Edit(r, "1", 38);
        Button bSet = Btn(r, "Set slot", 90, true, 0);
        Button bClear = Btn(r, "Clear slot");
        r = new Row(g, 256); r.X = 10;
        Lbl(r, "Custom ID:", false);
        cid = Tip(Edit(r, "", 110), "A game id, used exactly as typed.");
        Button bCid = Btn(r, "Set ID");
        Button bClearAll = Btn(r, "Clear all slots");
        r = new Row(g, 290); r.X = 10;
        Button bClearAsh = Btn(r, "Clear Ash of War");
        Button bAshDbg = Tip(Btn(r, "Ash debug"), "Shows what the game's weapon rows really contain.");
        Label h1 = new Label();
        h1.Text = "Weapons: base id + upgrade (somber max +10). Custom ID = as typed.";
        h1.AutoSize = true; h1.Left = 10; h1.Top = 322 + GDY; h1.ForeColor = MainForm.COL_DIM;
        g.Controls.Add(h1);
        Label h2 = new Label();
        h2.Text = "Ash of War: select a weapon/shield slot, then the 'Ashes of War' list.";
        h2.AutoSize = true; h2.Left = 10; h2.Top = 337 + GDY; h2.ForeColor = MainForm.COL_DIM;
        g.Controls.Add(h2);

        // ---- Face / Hair and Eyes / Face Shape / Body tabs (BuilderLook.cs) and the Files and Debug tab
        BuildLookPages();

        g = Group(tpDebug, "Game files", 4, 2, 960, 72);
        r = new Row(g, 4); r.X = 12;
        Lbl(r, "Folder:", false);
        folder = Edit(r, cn.Folder ?? "", 560);
        Button bReload = Btn(r, "Reload files");
        Button bRestore = Tip(Btn(r, "Restore game rows"), "Puts every game row this tool borrowed back to its original value (equipment, names, Ash of War, face and body).");
        files = new Label();
        files.AutoSize = true; files.Left = 12; files.Top = 36 + GDY; files.Text = ""; files.ForeColor = MainForm.COL_DIM;
        g.Controls.Add(files);
        BuildDebugGroup(tpDebug);

        g = Group("Summon this build", 10, 662, 980, 58);
        r = new Row(g, 4); r.X = 12;
        Button sAlly = Btn(r, "ALLY", 150, true, 32);
        Button sEnemy = Btn(r, "ENEMY", 150, true, 32);
        Button sIndep = Btn(r, "INDEPENDENT", 170, true, 32);
        r.Y += 2;
        Lbl(r, "uses Count / Distance / Invincible from the main window", true);

        status = new Label();
        status.AutoSize = false; status.SetBounds(14, 724, 972, 34); status.Text = "";      // long notes wrap onto a second line
        Controls.Add(status);

        // ---- events
        slots.SelectedIndexChanged += delegate
        {
            if (busy || slots.SelectedIndices.Count == 0) return;
            int ix = slots.SelectedIndices[0];
            if (ix != sel) { sel = ix; RefreshCats(); }
        };
        search.TextChanged += delegate { if (!busy) RefreshResults(); };
        catBox.SelectedIndexChanged += delegate { if (!busy) RefreshResults(); };
        ai.SelectedIndexChanged += delegate { OnAiPick(); };
        aiSearch.TextChanged += delegate { FillAi(); };
        bSet.Click += delegate { PickResult(); };
        list.DoubleClick += delegate { PickResult(); };
        bClear.Click += delegate
        {
            int i = sel;
            if (i < 0 || i >= CustomNpc.SL.Count) return;
            editing.S.Remove(i); editing.C.Remove(i); editing.A.Remove(i);
            RefreshSlots();
            Status(CustomNpc.SL[i].Label + " cleared.", "good");
        };
        bAshDbg.Click += delegate
        {
            string text = cn.E != null ? cn.AshReport(ReadForm()) : "The game is not attached, so there are no weapon rows to check.";
            MainForm.ShowText(this, "Summoner - Ash of War check", text);
        };
        bClearAsh.Click += delegate
        {
            int i = sel;
            if (i < 0 || i >= CustomNpc.SL.Count) return;
            editing.A.Remove(i);
            RefreshSlots();
            Status(CustomNpc.SL[i].Label + ": Ash of War cleared.", "good");
        };
        bClearAll.Click += delegate
        {
            editing.S = new Dictionary<int, int>(); editing.C = new Dictionary<int, int>(); editing.A = new Dictionary<int, int>();
            RefreshSlots();
            Status("All slots cleared.", "good");
        };
        bCid.Click += delegate
        {
            int? id = CnInt(cid.Text.Trim());
            if (!id.HasValue || id.Value < 0) { Status("Type a numeric game ID.", "bad"); return; }
            SetSlot(id.Value, (int)Math.Floor(Num(countBox, 1)));
        };
        bNew.Click += delegate
        {
            editing = CustomNpc.NewBuild("My NPC");
            WriteForm(); RefreshSlots();
            Status("New empty build.", "good");
        };
        bLoad.Click += delegate
        {
            int i = saved.SelectedIndex;
            string nm = (i >= 0 && i < cn.Names.Count) ? cn.Names[i] : null;
            Build b = null;
            if (nm != null) cn.Builds.TryGetValue(nm, out b);
            if (b == null) { Status("No saved build selected.", "bad"); return; }
            editing = b.Copy();
            WriteForm(); RefreshSlots();
            Status("Loaded '" + nm + "'.", "good");
        };
        bSave.Click += delegate
        {
            Build b = ReadForm();
            if (b.Name == "") { Status("Give the build a name first.", "bad"); return; }
            string err, note;
            if (cn.Template(b, out err, out note) == null) { Status("Pick an AI profile first.", "bad"); return; }
            cn.AddBuild(b.Copy());
            string result;
            bool ok = cn.SaveBuilds(out result);
            try { cn.PrewarmName(b); } catch (Exception) { }
            Build savedCopy;
            if (cn.Builds.TryGetValue(b.Name, out savedCopy) && savedCopy.Face.Count != editing.Face.Count)
            {
                editing.Face = new Dictionary<string, int>(savedCopy.Face);       // the full face that was just written: show it in the sliders
                SyncLookUi();
            }
            RefreshSaved(); main.RefreshCnMain();
            if (ok) Status("Saved '" + b.Name + "' to " + result + (cn.LastFaceNote != null ? "   |   face: " + cn.LastFaceNote : ""), "good");
            else Status("Could not write " + CustomNpc.FILES["builds"] + ": " + result, "bad");
        };
        bDel.Click += delegate
        {
            int i = saved.SelectedIndex;
            string nm = (i >= 0 && i < cn.Names.Count) ? cn.Names[i] : null;
            if (nm == null) { Status("No saved build selected.", "bad"); return; }
            cn.RemoveBuild(nm);
            string result;
            bool ok = cn.SaveBuilds(out result);
            RefreshSaved(); main.RefreshCnMain();
            Status(ok ? "Deleted '" + nm + "'." : "Deleted in memory, but the file could not be written: " + result, ok ? "good" : "bad");
        };
        bReload.Click += delegate
        {
            Reload();
            Status("Files reloaded from " + (!string.IsNullOrEmpty(cn.Folder) ? cn.Folder : "the current folder") + ".", "good");
        };
        bRestore.Click += delegate
        {
            int n = cn.RestoreAll();
            Status(n > 0 ? string.Format("Restored {0} borrowed game row(s) to their original values.", n) : "Nothing to restore.", "good");
        };
        sAlly.Click += delegate { Go("ally"); };
        sEnemy.Click += delegate { Go("enemy"); };
        sIndep.Click += delegate { Go("indep"); };
        bPreset.Click += delegate { ApplyPreset(); };
        bClearLook.Click += delegate { ClearLook(); };
        bFill.Click += delegate { FillFromGame(); };
        faceBase.TextChanged += delegate { OnFaceBaseText(); };
    }

    TabPage AddTab(string title)
    {
        TabPage p = new TabPage(title);
        p.UseVisualStyleBackColor = true;
        tabs.TabPages.Add(p);
        return p;
    }

    static double Num(TextBox b, double def)
    {
        double? d = MainForm.ParseNum(b.Text);
        return d.HasValue ? d.Value : def;
    }

    void Go(string mode)
    {
        Build b = ReadForm();
        main.SummonBuild(b, mode);
    }

    // ------------------------------------------------------------------ form <-> build
    void WriteForm()
    {
        Build b = editing;
        name.Text = b.Name ?? "";
        level.Text = b.Level.HasValue ? b.Level.Value.ToString() : "";
        hp.Text = b.Hp.ToString(CultureInfo.InvariantCulture);
        team.Text = b.Team.HasValue ? b.Team.Value.ToString() : "";
        foreach (string[] st in CustomNpc.STATS)
        {
            int v;
            stat[st[0]].Text = b.Stats.TryGetValue(st[0], out v) ? v.ToString() : "";
        }
        npcId.Text = b.Npc.HasValue ? b.Npc.Value.ToString() : "";
        FillAi();
        SyncLookUi();
    }

    /// <summary>The AI combo shows aiAll filtered by the search words; the selection follows the build / override box.</summary>
    void FillAi()
    {
        List<string> words = new List<string>();
        foreach (string w in aiSearch.Text.Trim().ToLowerInvariant().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)) words.Add(w);
        aiList = new List<AiEntry>();
        busy = true;
        ai.Items.Clear();
        int? over = CnInt(npcId.Text.Trim());
        Profile p = cn.ProfileOf(editing);
        int selIdx = -1;
        foreach (AiEntry e in aiAll)
        {
            string lab = e.Label.ToLowerInvariant();
            bool ok = true;
            foreach (string w in words) if (!lab.Contains(w)) { ok = false; break; }
            if (!ok) continue;
            aiList.Add(e);
            ai.Items.Add(e.Label);
            int idx = aiList.Count - 1;
            if (selIdx < 0)
            {
                if (over.HasValue) { if (e.Param == over.Value) selIdx = idx; }
                else if (e.Kind == "profile" && p != null && e.Name == p.Name) selIdx = idx;
            }
        }
        try { ai.SelectedIndex = selIdx; } catch (Exception) { }
        busy = false;
    }

    void OnAiPick()                                        // picking a row copies its id into the override box
    {
        if (busy) return;
        int ix = ai.SelectedIndex;
        if (ix < 0 || ix >= aiList.Count) return;
        AiEntry e = aiList[ix];
        if (e.Kind == "profile")
        {
            editing.Ai = e.Name; editing.Npc = null; editing.Think = null;
            npcId.Text = "";
        }
        else npcId.Text = e.Param.ToString();
    }

    Build ReadForm()
    {
        Build b = editing;
        b.Name = name.Text.Trim();
        int? over = CnInt(npcId.Text.Trim());
        if (over.HasValue && over.Value > 0)               // a typed / picked NPC id wins over the profile
        {
            if (b.Npc != over) b.Think = null;
            b.Npc = over; b.Ai = null;
        }
        else                                               // no id: the profile picked in the list (kept in b.Ai)
        {
            if (b.Npc.HasValue) b.Think = null;
            b.Npc = null;
            if (b.Ai == null) b.Ai = CustomNpc.DEFAULT_AI;
        }
        b.Level = CnInt(level.Text.Trim());
        b.Team = CnInt(team.Text.Trim());
        if (b.Team.HasValue) b.Team = Math.Max(0, Math.Min(63, b.Team.Value));
        double? h = MainForm.ParseNum(hp.Text);
        b.Hp = h ?? 1;
        if (b.Hp <= 0) b.Hp = 1;
        foreach (string[] st in CustomNpc.STATS)
        {
            int? v = CnInt(stat[st[0]].Text.Trim());
            if (v.HasValue) b.Stats[st[0]] = v.Value; else b.Stats.Remove(st[0]);
        }
        return b;
    }

    public void RefreshSaved()
    {
        busy = true;
        saved.Items.Clear();
        int idx = 0, i = 0;
        foreach (string n in cn.Names)
        {
            saved.Items.Add(n);
            if (n == editing.Name) idx = i;
            i++;
        }
        if (cn.Names.Count > 0) saved.SelectedIndex = idx;
        busy = false;
    }

    void RefreshSlots()
    {
        int keep = sel;
        busy = true;
        slots.BeginUpdate();
        slots.Items.Clear();
        for (int i = 0; i < CustomNpc.SL.Count; i++)
        {
            SlotDef d = CustomNpc.SL[i];
            ListViewItem it = new ListViewItem(d.Label);
            int id, ash;
            int ashId = (d.Kind == "hand" && editing.A.TryGetValue(i, out ash)) ? ash : 0;
            string ashText = ashId != 0 ? cn.AshName(ashId) : "";
            if (editing.S.TryGetValue(i, out id))
            {
                string nm = cn.NameOf(d, id);
                if (d.Kind == "item")
                {
                    int cnt;
                    nm += "   x" + (editing.C.TryGetValue(i, out cnt) ? cnt : 1);
                }
                it.SubItems.Add(nm);
                it.SubItems.Add(id.ToString());
                it.SubItems.Add(ashText);
            }
            else
            {
                it.SubItems.Add("-");
                it.SubItems.Add("");
                it.SubItems.Add(ashText);
            }
            slots.Items.Add(it);
        }
        slots.EndUpdate();
        sel = keep;
        if (keep >= 0 && keep < slots.Items.Count) slots.Items[keep].Selected = true;
        busy = false;
    }

    void RefreshResults()
    {
        list.Items.Clear();
        res = new List<PickEntry>();
        if (sel < 0 || sel >= CustomNpc.SL.Count) return;
        SlotDef d = CustomNpc.SL[sel];
        List<string[]> cats = CustomNpc.CatsOf(d, true);
        int ci = catBox.SelectedIndex < 0 ? 0 : catBox.SelectedIndex;
        if (ci >= cats.Count) return;
        string kind = cats[ci][1];
        PickCat cat;
        bool hasCat = cn.Cat.TryGetValue(kind, out cat);
        List<PickEntry> srcList = hasCat ? cat.List : null;
        if (kind == "ashes")                               // ashes_of_war.json + unique_ash_of_war.json (+ a game scan when no unique file)
        {
            srcList = new List<PickEntry>();
            if (hasCat) srcList.AddRange(cat.List);
            if (cn.Cat.ContainsKey("uniques")) srcList.AddRange(cn.JsonUniques());
            else if (cn.E != null)
            {
                int miss;
                PickCat u = cn.BuildUniques(out miss);
                if (u != null) srcList.AddRange(u.List);
            }
            hasCat = srcList.Count > 0;
        }
        if (!hasCat || srcList == null)
        {
            list.Items.Add("(" + CustomNpc.FILES[kind] + " not found - set the folder below, or use Custom ID)");
            return;
        }
        List<string> words = new List<string>();
        foreach (string w in search.Text.Trim().ToLowerInvariant().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)) words.Add(w);
        int n = 0;
        list.BeginUpdate();
        foreach (PickEntry e in srcList)
        {
            if (d.Part != null && e.Slot != d.Part) continue;
            bool ok = true;
            foreach (string w in words)
                if (!e.LName.Contains(w) && e.Id.ToString() != w) { ok = false; break; }
            if (!ok) continue;
            n++;
            list.Items.Add(string.Format("{0}   [{1}]", e.Name, e.Id));
            res.Add(e);
            if (n >= 400) break;
        }
        list.EndUpdate();
    }

    void RefreshCats()
    {
        if (sel < 0 || sel >= CustomNpc.SL.Count) { catBox.Items.Clear(); return; }
        SlotDef d = CustomNpc.SL[sel];
        busy = true;
        catBox.Items.Clear();
        foreach (string[] c in CustomNpc.CatsOf(d, true)) catBox.Items.Add(c[0]);
        catBox.SelectedIndex = (d.Kind == "hand" && d.K.StartsWith("left")) ? 1 : 0;
        busy = false;
        RefreshResults();
    }

    void SetSlot(int id, int count)
    {
        int i = sel;
        if (i < 0 || i >= CustomNpc.SL.Count) { Status("Pick a slot on the left first.", "bad"); return; }
        SlotDef d = CustomNpc.SL[i];
        editing.S[i] = id;
        if (d.Kind == "item") editing.C[i] = Math.Max(1, Math.Min(99, count));
        RefreshSlots();
        Status(string.Format("{0}: {1}", d.Label, cn.NameOf(d, id)), "good");
    }

    void PickResult()
    {
        int ix = list.SelectedIndex;
        if (ix < 0 || ix >= res.Count) { Status("Pick an entry from the list first.", "bad"); return; }
        PickEntry e = res[ix];
        int i = sel;
        SlotDef d = (i >= 0 && i < CustomNpc.SL.Count) ? CustomNpc.SL[i] : null;
        int id = e.Id;
        if (d != null)
        {
            List<string[]> cats = CustomNpc.CatsOf(d, true);
            int ci = catBox.SelectedIndex < 0 ? 0 : catBox.SelectedIndex;
            if (ci < cats.Count && cats[ci][1] == "ashes")
            {
                editing.A[i] = id;
                RefreshSlots();
                Status(string.Format("{0}: Ash of War {1}", d.Label, e.Name), "good");
                return;
            }
            if (d.Kind == "hand" && id % 100 == 0)
                id += Math.Max(0, Math.Min(25, (int)Math.Floor(Num(up, 0))));
        }
        SetSlot(id, (int)Math.Floor(Num(countBox, 1)));
    }

    /// <summary>Reload the pick lists, profiles and saved builds from the folder box (CN.loadAll + ui.reload).</summary>
    void Reload()
    {
        string msg = cn.LoadAll(folder.Text);
        folder.Text = cn.Folder ?? "";
        files.Text = msg;
        aiAll = cn.BuildAiList();
        WriteForm(); RefreshSaved(); RefreshSlots(); RefreshCats(); main.RefreshCnMain();
    }
}
