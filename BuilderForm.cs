using System.Globalization;

namespace ERNPCedits;

/// <summary>"Custom NPC builder": weapons, armor, spells, items, stats, face / body and a name for a humanoid summon.
/// Same data and behaviour as before; the window is resizable and built from the shared design system.</summary>
internal sealed partial class BuilderForm : Form
{
    static Build editing;                                 // the build being edited survives closing the window

    readonly MainForm main;
    readonly CustomNpc cn;
    readonly ToolTip tip = Theme.MakeTip();
    Kit kit;

    TextBox name, aiSearch, level, hp, npcId, team, scale, search, up, countBox, cid, folder, faceBase;
    TabStrip tabs;
    NoteLabel lookInfo;
    readonly Dictionary<string, TextBox> stat = new Dictionary<string, TextBox>();
    UiCombo saved, ai, catBox, preset;
    UiListView slots;
    UiListBox list;
    Frame listFrame;
    NoteLabel files, status;

    // shell
    HeaderBar header;
    Stack topStack, aiStack;
    BufPanel pagesHost, bottomBar, equipPage;
    ScrollPage pgFace, pgHair, pgShape, pgBody, pgDebug;
    readonly List<Control> tabPages = new List<Control>();
    RoundPanel slotsPanel, pickPanel;
    Label slotsTitle, pickTitle;
    FlowRow pickTop, pickBottom;
    UiButton sAlly, sEnemy, sIndep;

    int sel;
    bool busy;
    int layoutDepth;                                        // LayoutAll is re-entered by the resizes it causes itself
    bool layoutAgain, autoMax;
    List<AiEntry> aiAll = new List<AiEntry>();
    List<AiEntry> aiList = new List<AiEntry>();
    List<PickEntry> res = new List<PickEntry>();

    public BuilderForm(MainForm main, CustomNpc cn)
    {
        this.main = main;
        this.cn = cn;
        if (editing == null) editing = CustomNpc.NewBuild("My NPC");
        Theme.StyleForm(this);
        Text = "Custom NPC builder - ERedits " + MainForm.VERSION;
        // The size is the OUTER size (title bar included), so the window always fits the screen it opens on - the screen of the main
        // window, not just the primary one. FitMinimum() later raises the minimum to what the Equipment page really needs.
        Rectangle wa = WorkArea(main);
        int outerW = Math.Min(Theme.S(1180), wa.Width - Theme.S(20));
        int outerH = Math.Min(Theme.S(940), wa.Height - Theme.S(20));
        StartPosition = FormStartPosition.Manual;
        Size = new Size(outerW, outerH);
        Location = new Point(wa.X + (wa.Width - outerW) / 2, wa.Y + (wa.Height - outerH) / 2);
        MinimumSize = new Size(Math.Min(Theme.S(1000), wa.Width), Math.Min(Theme.S(700), wa.Height));
        kit = new Kit(tip);
        Build_();
        Reload();
        sel = 0;
        RefreshCats();
        LayoutAll();
        SetTab(0);
        Status("Build a character, press Save to keep it in custom_npc.json, or summon it straight away.", null);
    }

    // ------------------------------------------------------------------ helpers
    static Rectangle WorkArea(Control near)
    {
        try
        {
            Screen sc = (near != null && near.IsHandleCreated) ? Screen.FromControl(near) : Screen.PrimaryScreen;
            if (sc != null) return sc.WorkingArea;
        }
        catch (Exception) { }
        return new Rectangle(0, 0, 1920, 1080);
    }

    void Status(string msg, string kind)
    {
        if (status == null || msg == null) return;
        status.Text = msg;
        status.Tone = kind == "bad" ? Theme.Bad : (kind == "good" ? Theme.Good : Theme.TextDim);
        if (kind == "good" || kind == "bad") Toast.Show(this, msg, kind);
    }

    static int? CnInt(string s)
    {
        double? d = MainForm.ParseNum(s);
        return d.HasValue ? (int)Math.Floor(d.Value) : (int?)null;
    }

    UiButton Act(FlowRow r, string text, BtnKind kind, Ic? icon, string tipText, Action action)
    {
        UiButton b = kit.Button(r, text, kind, 0, icon, tipText);
        b.Click += delegate { action(); };
        return b;
    }

    // ------------------------------------------------------------------ layout
    void Build_()
    {
        header = new HeaderBar();
        header.Height = Theme.S(64);
        header.SetText("Custom NPC builder", "Weapons, armor, spells, items, stats, face and body for a humanoid summon.");
        Controls.Add(header);

        // ---- identity and look (always visible)
        topStack = new Stack();
        topStack.PadL = Theme.S(20); topStack.PadR = Theme.S(20); topStack.PadT = Theme.S(2); topStack.PadB = Theme.S(8);
        topStack.BackColor = Theme.Bg;
        Controls.Add(topStack);
        Card ci = kit.AddCard(topStack, null, null, null);
        FlowRow r = kit.Row(ci);
        name = kit.Field(r, "Name", "", 230, "Name of the character (also shown above its head).");
        saved = kit.Combo(r, "Saved builds", 250, "Builds stored in custom_npc.json.");
        UiButton bLoad = kit.Button(r, "Load", BtnKind.Secondary, "Load the selected saved build into the editor.");
        UiButton bSave = kit.Button(r, "Save", BtnKind.Primary, 0, Ic.Save,
            "Save this build (equipment, face and body) to custom_npc.json. Every saved NPC gets its full face written: values it does not have yet are read from the game (be in the world), so nothing is lost.");
        UiButton bDel = kit.Button(r, "Delete", BtnKind.Danger, "Delete the selected saved build.");
        UiButton bNew = kit.Button(r, "New", BtnKind.Ghost, "Start an empty build.");
        r = kit.Row(ci);
        preset = kit.Combo(r, "Look preset", 200, "Ready-made face and body values.");
        UiButton bPreset = kit.Button(r, "Apply preset", BtnKind.Secondary, "Replaces the face and body values of this build with the preset's.");
        UiButton bClearLook = kit.Button(r, "Clear look", BtnKind.Ghost, "Removes every face and body value: the AI profile's own face and body are used.");
        UiButton bFill = kit.Button(r, "Fill from game", BtnKind.Secondary, "Reads the real FaceParam values of the face this build starts from, so the sliders show the game's numbers.");
        faceBase = kit.Field(r, "Base face row", "", 110, "AI's own",
            "Blank = start from the AI profile's own face. A FaceParam row id = start from that row (Files and Debug > Face rows lists them).");
        lookInfo = new NoteLabel("");
        lookInfo.Size = new Size(Theme.S(300), Theme.S(34));
        r.Controls.Add(lookInfo);

        // ---- tabs
        tabs = new TabStrip();
        foreach (string t in new string[] { "Equipment", "Face", "Hair and Eyes", "Face Shape", "Body", "Files and Debug" }) tabs.Items.Add(t);
        tabs.SelectedChanged += delegate { SetTab(tabs.SelectedIndex); };
        Controls.Add(tabs);

        pagesHost = new BufPanel();
        pagesHost.BackColor = Theme.Bg;
        Controls.Add(pagesHost);

        BuildEquipPage();
        pgFace = NewPage(); pgHair = NewPage(); pgShape = NewPage(); pgBody = NewPage(); pgDebug = NewPage();
        tabPages.Add(equipPage); tabPages.Add(pgFace); tabPages.Add(pgHair); tabPages.Add(pgShape); tabPages.Add(pgBody); tabPages.Add(pgDebug);

        // ---- Face / Hair and Eyes / Face Shape / Body pages (BuilderLook.cs)
        BuildLookPages();

        // ---- Files and Debug page
        Card cf = kit.AddCard(pgDebug.Content, "Game files", "Where the pick lists, AI profiles and saved builds are read from.", Ic.Folder);
        r = kit.Row(cf);
        folder = kit.Field(r, "Folder", cn.Folder ?? "", 560, "Folder with weapons.json, armors.json, custom_npc.json ...");
        Act(r, "Reload files", BtnKind.Secondary, Ic.Reload, null, delegate
        {
            Reload();
            Status("Files reloaded from " + (!string.IsNullOrEmpty(cn.Folder) ? cn.Folder : "the current folder") + ".", "good");
        });
        Act(r, "Restore game rows", BtnKind.Secondary, null,
            "Puts every game row this tool borrowed back to its original value (equipment, names, Ash of War, face and body).", delegate
        {
            int n = cn.RestoreAll();
            Status(n > 0 ? string.Format("Restored {0} borrowed game row(s) to their original values.", n) : "Nothing to restore.", "good");
        });
        r = kit.Row(cf);
        files = kit.Note(r, "");
        BuildDebugGroup(pgDebug);

        // ---- bottom bar: summon + status
        bottomBar = new BufPanel();
        bottomBar.BackColor = Theme.Sidebar;
        Controls.Add(bottomBar);
        bottomBar.Paint += delegate (object s, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border)) e.Graphics.DrawLine(p, 0, 0, bottomBar.Width, 0);
        };
        sAlly = new UiButton(); sAlly.Text = "Summon ally"; sAlly.Kind = BtnKind.Ally;
        sEnemy = new UiButton(); sEnemy.Text = "Summon enemy"; sEnemy.Kind = BtnKind.Enemy;
        sIndep = new UiButton(); sIndep.Text = "Summon independent"; sIndep.Kind = BtnKind.Indep;
        foreach (UiButton b in new UiButton[] { sAlly, sEnemy, sIndep })
        {
            b.Size = new Size(Theme.S(190), Theme.S(40));
            bottomBar.Controls.Add(b);
        }
        tip.SetToolTip(sAlly, "Summon this build as an ally. Uses Count / Distance / Invincible from the main window.");
        tip.SetToolTip(sEnemy, "Summon this build as an enemy. Uses Count / Distance / Invincible from the main window.");
        tip.SetToolTip(sIndep, "Summon this build as independent. Uses Count / Distance / Invincible from the main window.");
        status = new NoteLabel("");
        status.NoteFont = Theme.Body;
        status.Tone = Theme.TextDim;
        bottomBar.Controls.Add(status);

        Resize += delegate { LayoutAll(); };
        topStack.SizeChanged += delegate { LayoutAll(); };          // the top card wraps / grows: the tab strip below it has to follow
        Shown += delegate { LayoutAll(); BeginInvoke(new Action(LayoutAll)); };   // once more when the window is really on screen
        equipPage.Resize += delegate { LayoutEquip(); };
        aiStack.SizeChanged += delegate { LayoutEquip(); };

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
        list.DoubleClick += delegate { PickResult(); };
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
        sAlly.Click += delegate { Go("ally"); };
        sEnemy.Click += delegate { Go("enemy"); };
        sIndep.Click += delegate { Go("indep"); };
        bPreset.Click += delegate { ApplyPreset(); };
        bClearLook.Click += delegate { ClearLook(); };
        bFill.Click += delegate { FillFromGame(); };
        faceBase.TextChanged += delegate { OnFaceBaseText(); };
    }

    ScrollPage NewPage()
    {
        ScrollPage p = new ScrollPage();
        p.Content.PadL = Theme.S(20); p.Content.PadR = Theme.S(20);
        pagesHost.Controls.Add(p);
        return p;
    }

    // ---- Equipment page: AI and stats on top, slot list on the left, item picker on the right
    void BuildEquipPage()
    {
        equipPage = new BufPanel();
        equipPage.BackColor = Theme.Bg;
        pagesHost.Controls.Add(equipPage);

        aiStack = new Stack();
        aiStack.PadL = Theme.S(20); aiStack.PadR = Theme.S(20); aiStack.PadT = Theme.S(4); aiStack.PadB = 0;
        aiStack.BackColor = Theme.Bg;
        equipPage.Controls.Add(aiStack);
        Card ca = kit.AddCard(aiStack, null, null, null);
        FlowRow r = kit.Row(ca);
        aiSearch = kit.Field(r, "AI filter", "", 130, "words...", "Type words to filter the AI list.");
        ai = kit.Combo(r, "AI (NPC row)", 360, "The NPC row the build uses for its behaviour, think and base stats.");
        ai.DropDownHeight = Theme.S(24 * 17);
        level = kit.Field(r, "Level", "", 70, "AI's", "Blank = keep the AI row's own level.");
        hp = kit.Field(r, "HP x", "1", 70, null);
        npcId = kit.Field(r, "NPC id (override)", "", 130, "none", "An exact NpcParam id. It wins over the AI picked in the list.");
        team = kit.Field(r, "Team ID", "", 80, "auto", "Optional team id for this build.");
        scale = kit.Field(r, "Size x", "", 80, "1", "Makes the NPC bigger or smaller: 1 = normal, 0.5 = half size, 2 = double. The model is scaled in the game and the hitbox (the NPC row's hit height / radius) is scaled with it.");
        r = kit.Row(ca);
        foreach (string[] st in CustomNpc.STATS)
            stat[st[0]] = kit.Field(r, st[1], "", 72, "AI's", "Blank = keep the AI row's own value.");
        r = kit.Row(ca);
        kit.Note(r, "Pick a slot on the left, search on the right, then double-click an entry (or press Set slot).  Blank level / stats = keep the AI row's own.");

        slotsPanel = new RoundPanel();
        slotsPanel.BackColor = Theme.Surface;
        equipPage.Controls.Add(slotsPanel);
        slotsTitle = new Label();
        slotsTitle.Text = "Equipment slots"; slotsTitle.Font = Theme.H2; slotsTitle.ForeColor = Theme.Text; slotsTitle.AutoSize = true;
        slotsPanel.Controls.Add(slotsTitle);
        slots = new UiListView();
        slots.RowHeight = Theme.S(32);
        foreach (string c in new string[] { "Slot", "Item", "ID", "Ash of War" })
        {
            ColumnHeader ch = new ColumnHeader();
            ch.Text = c; ch.Width = 100;
            slots.Columns.Add(ch);
        }
        slots.Painter = delegate (Graphics g, Rectangle rc, ListViewItem it, int col, bool sl, bool hot)
        {
            TextFormatFlags fl = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            Rectangle tr = new Rectangle(rc.X + Theme.S(12), rc.Y, Math.Max(4, rc.Width - Theme.S(16)), rc.Height - 1);
            string t = it.SubItems[col].Text;
            if (col == 0) { TextRenderer.DrawText(g, t, Theme.Semi, tr, Theme.Text, fl); return true; }
            if (col == 3 && t != "") { TextRenderer.DrawText(g, t, Theme.Body, tr, Theme.Accent, fl); return true; }
            if (col == 2 && t != "") { TextRenderer.DrawText(g, t, Theme.Mono, tr, Theme.TextDim, fl); return true; }
            return false;
        };
        slotsPanel.Controls.Add(slots);

        pickPanel = new RoundPanel();
        pickPanel.BackColor = Theme.Surface;
        equipPage.Controls.Add(pickPanel);
        pickTitle = new Label();
        pickTitle.Text = "Pick an item"; pickTitle.Font = Theme.H2; pickTitle.ForeColor = Theme.Text; pickTitle.AutoSize = true;
        pickPanel.Controls.Add(pickTitle);
        pickTop = new FlowRow();
        pickTop.BackColor = Theme.Surface;
        pickPanel.Controls.Add(pickTop);
        search = kit.Field(pickTop, "Search", "", 220, "name or id...", "Filter the list below by name or exact id.");
        catBox = kit.Combo(pickTop, "List", 200, "Which list to pick from.");
        list = new UiListBox();
        listFrame = new Frame(list, false);
        listFrame.Pad = Theme.S(3);
        pickPanel.Controls.Add(listFrame);
        pickBottom = new FlowRow();
        pickBottom.BackColor = Theme.Surface;
        pickPanel.Controls.Add(pickBottom);
        up = kit.Field(pickBottom, "Upgrade +", "0", 80, "Weapons: base id + upgrade level (somber max +10).");
        countBox = kit.Field(pickBottom, "Count", "1", 70, "Item count (1-99).");
        Act(pickBottom, "Set slot", BtnKind.Primary, Ic.Check, "Put the selected list entry into the selected slot (or double-click it).", delegate { PickResult(); });
        Act(pickBottom, "Clear slot", BtnKind.Secondary, null, null, delegate
        {
            int i = sel;
            if (i < 0 || i >= CustomNpc.SL.Count) return;
            editing.S.Remove(i); editing.C.Remove(i); editing.A.Remove(i);
            RefreshSlots();
            Status(CustomNpc.SL[i].Label + " cleared.", "good");
        });
        cid = kit.Field(pickBottom, "Custom ID", "", 130, "any game id", "A game id, used exactly as typed.");
        Act(pickBottom, "Set ID", BtnKind.Secondary, null, null, delegate
        {
            int? id = CnInt(cid.Text.Trim());
            if (!id.HasValue || id.Value < 0) { Status("Type a numeric game ID.", "bad"); return; }
            SetSlot(id.Value, (int)Math.Floor(Num(countBox, 1)));
        });
        Act(pickBottom, "Clear all slots", BtnKind.Ghost, null, null, delegate
        {
            editing.S = new Dictionary<int, int>(); editing.C = new Dictionary<int, int>(); editing.A = new Dictionary<int, int>();
            RefreshSlots();
            Status("All slots cleared.", "good");
        });
        Act(pickBottom, "Clear Ash of War", BtnKind.Ghost, null, null, delegate
        {
            int i = sel;
            if (i < 0 || i >= CustomNpc.SL.Count) return;
            editing.A.Remove(i);
            RefreshSlots();
            Status(CustomNpc.SL[i].Label + ": Ash of War cleared.", "good");
        });
        Act(pickBottom, "Ash debug", BtnKind.Ghost, null, "Shows what the game's weapon rows really contain.", delegate
        {
            string text = cn.E != null ? cn.AshReport(ReadForm()) : "The game is not attached, so there are no weapon rows to check.";
            MainForm.ShowText(this, "ERedits - Ash of War check", text);
        });
        NoteLabel h1 = new NoteLabel("Weapons: base id + upgrade (somber max +10). Custom ID = as typed.  Ash of War: select a weapon or shield slot, then the 'Ashes of War' list.");
        pickBottom.AddFull(h1);
    }

    void SetTab(int i)
    {
        for (int k = 0; k < tabPages.Count; k++) tabPages[k].Visible = k == i;
        if (tabs.SelectedIndex != i) tabs.SelectedIndex = i;
        LayoutAll();
    }

    void LayoutAll()
    {
        if (layoutDepth > 0) { layoutAgain = true; return; }
        layoutDepth++;
        try
        {
            int guard = 0;
            do { layoutAgain = false; LayoutAllCore(); } while (layoutAgain && ++guard < 3);
        }
        finally { layoutDepth--; }
    }

    /// <summary>The Equipment page does not scroll, so the window must not become shorter than that page needs (below that its lists were
    /// cut off until the window was enlarged). On a screen too small for it the window opens maximized.</summary>
    void FitMinimum()
    {
        if (equipPage == null || aiStack == null || pickTop == null || pickBottom == null) return;
        if (WindowState == FormWindowState.Minimized) return;
        Rectangle wa = WorkArea(this);
        int pageNeed = aiStack.Height + Theme.S(4)
                     + Math.Max(Theme.S(240), Theme.S(44) + pickTop.Height + Theme.S(10) + Theme.S(110) + Theme.S(10) + pickBottom.Height + Theme.S(14))
                     + Theme.S(12);
        int clientNeed = header.Height + topStack.Height + Theme.S(44) + pageNeed + Theme.S(100);
        int outerNeed = clientNeed + (Height - ClientSize.Height);
        int minW = Math.Min(Theme.S(1000), wa.Width);
        int minH = Math.Min(outerNeed, wa.Height);
        if (MinimumSize.Width != minW || MinimumSize.Height != minH) MinimumSize = new Size(minW, minH);
        if (outerNeed > wa.Height && WindowState == FormWindowState.Normal && !autoMax)
        {
            autoMax = true;
            WindowState = FormWindowState.Maximized;
        }
    }

    void LayoutAllCore()
    {
        if (header == null || topStack == null || tabs == null || pagesHost == null || bottomBar == null) return;
        int W = ClientSize.Width, H = ClientSize.Height;
        header.SetBounds(0, 0, W, header.Height);
        topStack.SetBounds(0, header.Height, W, topStack.Height);
        topStack.PerformLayout();
        int y = header.Height + topStack.Height;
        tabs.SetBounds(Theme.S(20), y, Math.Max(100, W - Theme.S(40)), Theme.S(40));
        y += Theme.S(44);
        int bh = Theme.S(100);
        bottomBar.SetBounds(0, H - bh, W, bh);
        int bx = Theme.S(20), by = Theme.S(12);
        foreach (UiButton b in new UiButton[] { sAlly, sEnemy, sIndep }) { b.Location = new Point(bx, by); bx += b.Width + Theme.S(10); }
        status.SetBounds(Theme.S(20), by + Theme.S(40) + Theme.S(8), Math.Max(100, W - Theme.S(40)), bh - by - Theme.S(48) - Theme.S(6));
        pagesHost.SetBounds(0, y, W, Math.Max(10, H - bh - y));
        foreach (Control p in tabPages) p.SetBounds(0, 0, pagesHost.Width, pagesHost.Height);
        LayoutEquip();
        FitMinimum();
    }

    void LayoutEquip()
    {
        if (equipPage == null || aiStack == null || slotsPanel == null || pickPanel == null || pickBottom == null) return;
        int W = equipPage.ClientSize.Width, H = equipPage.ClientSize.Height;
        if (W < 100) return;
        aiStack.SetBounds(0, 0, W, aiStack.Height);
        aiStack.PerformLayout();
        int y = aiStack.Height + Theme.S(4);
        int m = Theme.S(20), gap = Theme.S(14);
        int h = Math.Max(Theme.S(220), H - y - Theme.S(12));
        int lw = (int)((W - 2 * m - gap) * 0.44);
        int rw = W - 2 * m - gap - lw;
        slotsPanel.SetBounds(m, y, lw, h);
        pickPanel.SetBounds(m + lw + gap, y, rw, h);

        slotsTitle.Location = new Point(Theme.S(18), Theme.S(13));
        slots.SetBounds(Theme.S(8), Theme.S(46), Math.Max(50, lw - Theme.S(16)), Math.Max(50, h - Theme.S(54)));
        double[] frac = new double[] { 0.22, 0.44, 0.15, 0.19 };
        int usable = Math.Max(100, slots.Width - SystemInformation.VerticalScrollBarWidth - Theme.S(2));
        for (int i = 0; i < slots.Columns.Count && i < frac.Length; i++) slots.Columns[i].Width = (int)Math.Floor(usable * frac[i]);

        pickTitle.Location = new Point(Theme.S(18), Theme.S(13));
        int ix = Theme.S(16), iw = Math.Max(50, rw - Theme.S(32));
        pickTop.SetBounds(ix, Theme.S(44), iw, pickTop.Height);
        pickTop.PerformLayout();
        pickBottom.SetBounds(ix, 0, iw, pickBottom.Height);
        pickBottom.PerformLayout();
        int by = h - pickBottom.Height - Theme.S(14);
        pickBottom.Top = by;
        int ly = pickTop.Bottom + Theme.S(10);
        listFrame.SetBounds(ix, ly, iw, Math.Max(Theme.S(70), by - ly - Theme.S(10)));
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
        scale.Text = b.Scale.HasValue ? b.Scale.Value.ToString("0.####", CultureInfo.InvariantCulture) : "";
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
        double? sz = MainForm.ParseNum(scale.Text);
        b.Scale = (sz.HasValue && sz.Value > 0 && Math.Abs(sz.Value - 1.0) > 0.0005) ? (double?)Math.Max(0.05, Math.Min(20.0, sz.Value)) : null;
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
