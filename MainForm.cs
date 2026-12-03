using System.Globalization;

namespace ERNPCedits;

/// <summary>ListView without flicker.</summary>
internal sealed class DbListView : ListView
{
    public DbListView() { DoubleBuffered = true; }
}

/// <summary>Layout cursor, like the script's newRow(): controls are placed left to right.</summary>
internal sealed class Row
{
    public Control P;
    public int X = 14, Y;
    public Row(Control p, int y) { P = p; Y = y; }
}

/// <summary>The Summoner window. Same layout, texts and behaviour as the window summoner.lua builds inside Cheat Engine.</summary>
internal sealed class MainForm : Form
{
    public const string VERSION = "1.4";

    // colours (the script's BGR values converted)
    public static readonly Color COL_TITLE_BG = Color.FromArgb(0x1A, 0x1F, 0x2A);
    public static readonly Color COL_GOOD = Color.FromArgb(0x32, 0x7D, 0x2E);
    public static readonly Color COL_BAD = Color.FromArgb(0xC0, 0x1C, 0x1C);
    public static readonly Color COL_INFO = Color.FromArgb(0x40, 0x40, 0x40);
    public static readonly Color COL_DIM = Color.FromArgb(0x70, 0x70, 0x70);
    public static readonly Color C_PAGE = Color.FromArgb(0xF0, 0xF0, 0xF0);
    public static readonly Color C_TABOFF = Color.FromArgb(0xDC, 0xDC, 0xDC);
    public static readonly Color C_ACCENT = Color.FromArgb(0xC8, 0x96, 0x32);
    public static readonly Color C_LIGHT = Color.FromArgb(0xE6, 0xE6, 0xE6);
    public static readonly Color C_SUB = Color.FromArgb(0xC8, 0xC8, 0xC8);
    public static readonly Color C_HDR = Color.FromArgb(0xE6, 0xE6, 0xE6);
    static readonly Color C_ALLY = Color.FromArgb(0x46, 0xA0, 0x5A);
    static readonly Color C_ENEMY = Color.FromArgb(0xC8, 0x46, 0x46);
    static readonly Color C_INDEP = Color.FromArgb(0xE1, 0xA0, 0x28);
    static readonly Color C_DOTGOOD = Color.FromArgb(0x50, 0xC8, 0x78);
    static readonly Color C_DOTWARN = Color.FromArgb(0xF0, 0xB4, 0x28);
    static readonly Color C_DOTBAD = Color.FromArgb(0xDC, 0x3C, 0x3C);
    const int TAB_H = 352;
    const int GDY = 16;                    // a WinForms group box has its caption inside the client area

    // runtime
    Game game;
    Engine eng;
    LockOnHook hook;
    bool hookTried;
    bool attaching;
    int preferPid;                       // an eldenring.exe known to be in the world (when there are several)
    bool repicking;
    DateTime notInWorldSince = DateTime.MinValue;
    string lastAttachErr;
    string lastWorldDiag;
    List<string> lastSigReport = new List<string>();
    int uiTick;
    int retryAt;
    readonly Catalog cat = new Catalog();
    readonly CustomNpc cn = new CustomNpc();
    BuilderForm builder;
    readonly ToolTip tip = new ToolTip();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

    // controls
    Panel title, tabBar, listHdr, bar, dot;
    Label chip, qLbl, statusLbl, loadLbl, listHdrLbl, listHdrHint;
    readonly Panel[] tabs = new Panel[3];
    readonly Label[] tabBtns = new Label[3];
    readonly Panel[] tabStrip = new Panel[3];
    readonly List<GroupBox> grp = new List<GroupBox>();
    TextBox search, custom, count, dist, hpBox, team, followDist, batch, selHp, selTeam, animId, autoRevSec, allyTeam, enemyTeam, indepTeam, path, cnSearch;
    ComboBox combo, variant, cnCombo;
    CheckBox god, follow, autoRev, phase, ignore, bossBar;
    DbListView lv;
    readonly List<ColumnHeader> cols = new List<ColumnHeader>();
    static readonly double[] COL_FRAC = new double[] { 0.04, 0.30, 0.10, 0.15, 0.11, 0.07, 0.13, 0.07 };

    int selIdx = -1;
    List<NpcEntry> shown = new List<NpcEntry>();
    List<int> variants = new List<int>();
    bool fillingCombo;

    public MainForm()
    {
        Text = "Summoner " + VERSION + " - Elden Ring";
        Font = new Font("Segoe UI", 9f);
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(1040, 780);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(916, 659);
        DoubleBuffered = true;
        tip.ShowAlways = true;

        DataFolder.Ensure();
        BuildTitle();
        BuildTabStrip();
        BuildTab1();
        BuildTab2();
        BuildTab3();
        BuildListAndStatus();
        Resize += delegate { Relayout(); };
        FormClosing += OnClosing;

        cn.NpcPathText = delegate { return path.Text; };
        cat.Build();
        ReloadNpc(true);
        try { cn.LoadAll(""); RefreshCnMain(); } catch (Exception) { }
        if (cat.Items.Count > 0 && shown.Count == 0) RefreshCombo();
        ShowTab(0);
        Relayout();
        UpdateList();
        RefreshChip();
        SetStatus("Pick a character and press SUMMON ALLY / ENEMY / INDEPENDENT. Start Elden Ring offline and load into the game world.", null);

        timer.Interval = 100;
        timer.Tick += delegate { OnTimer(); };
        timer.Start();
    }

    // ------------------------------------------------------------------ small helpers
    public int Tw(string s)
    {
        return TextRenderer.MeasureText(s, Font, new Size(int.MaxValue, 0), TextFormatFlags.NoPadding).Width;
    }

    static int GroupDy(Control p) { return p is GroupBox ? GDY : 0; }

    T Put<T>(Row r, T c, int w, int h, int dy) where T : Control
    {
        c.Left = r.X;
        c.Top = r.Y + dy + GroupDy(r.P);
        c.Width = w;
        if (h > 0) c.Height = h;
        r.P.Controls.Add(c);
        r.X += w + 8;
        return c;
    }

    Label Lbl(Row r, string text, bool dim)
    {
        Label l = new Label();
        l.AutoSize = false;
        l.Height = 17;
        l.Text = text;
        l.UseMnemonic = false;
        if (dim) l.ForeColor = COL_DIM;
        Put(r, l, Tw(text) + 2, 0, 5);
        r.X -= 5;
        return l;
    }

    TextBox Edit(Row r, string text, int w)
    {
        TextBox e = new TextBox();
        e.Text = text;
        return Put(r, e, w, 0, 0);
    }

    Button Btn(Row r, string text, int w, bool bold, int h)
    {
        Button b = new Button();
        b.Text = text;
        b.UseVisualStyleBackColor = true;
        if (bold) b.Font = new Font(Font, FontStyle.Bold);
        return Put(r, b, w > 0 ? w : Tw(text) + 28, h > 0 ? h : 28, 0);
    }

    Button Btn(Row r, string text) { return Btn(r, text, 0, false, 0); }

    CheckBox Chk(Row r, string text, bool on)
    {
        CheckBox c = new CheckBox();
        c.Text = text;
        c.AutoSize = false;
        c.Checked = on;
        c.UseMnemonic = false;
        return Put(r, c, Tw(text) + 30, 20, 3);
    }

    ComboBox Cmb(Row r, int w)
    {
        ComboBox c = new ComboBox();
        c.DropDownStyle = ComboBoxStyle.DropDownList;
        return Put(r, c, w, 0, 0);
    }

    public GroupBox Group(Control parent, string caption, int x, int y, int w, int h, bool reg)
    {
        GroupBox g = new GroupBox();
        g.Text = caption;
        g.SetBounds(x, y, w, h);
        parent.Controls.Add(g);
        if (reg) grp.Add(g);
        return g;
    }

    T Tip<T>(T c, string text) where T : Control
    {
        tip.SetToolTip(c, text);
        return c;
    }

    static Panel MkPanel(Control parent)
    {
        Panel p = new Panel();
        p.BorderStyle = BorderStyle.None;
        if (parent != null) parent.Controls.Add(p);
        return p;
    }

    public static double? ParseNum(string s)
    {
        double d;
        if (s != null && double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return d;
        return null;
    }

    static double NumOf(TextBox box, double def)
    {
        double? n = ParseNum(box != null ? box.Text : "");
        return n.HasValue ? n.Value : def;
    }

    public void SetStatus(string msg, string kind)
    {
        if (msg == null) return;
        statusLbl.Text = msg;
        statusLbl.ForeColor = kind == "bad" ? COL_BAD : (kind == "good" ? COL_GOOD : COL_INFO);
    }

    public static void ShowText(IWin32Window owner, string caption, string text)
    {
        Form f = new Form();
        f.Text = caption;
        f.StartPosition = FormStartPosition.CenterParent;
        f.ClientSize = new Size(760, 520);
        f.Font = new Font("Consolas", 9.5f);
        TextBox t = new TextBox();
        t.Multiline = true; t.ReadOnly = true; t.ScrollBars = ScrollBars.Both; t.WordWrap = false;
        t.Dock = DockStyle.Fill;
        t.Text = (text ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");
        f.Controls.Add(t);
        t.SelectionStart = 0; t.SelectionLength = 0;
        f.Show(owner);
    }

    // ------------------------------------------------------------------ window parts
    void BuildTitle()
    {
        title = MkPanel(this);
        title.BackColor = COL_TITLE_BG;
        Label tl = new Label();
        tl.Text = "SUMMONER"; tl.AutoSize = true; tl.Left = 16; tl.Top = 4;
        tl.Font = new Font("Segoe UI", 16f, FontStyle.Bold); tl.ForeColor = Color.White;
        title.Controls.Add(tl);
        Label ts = new Label();
        ts.Text = "Version " + VERSION + "   -   summon characters as ally, enemy or independent   -   offline play only";
        ts.AutoSize = true; ts.Left = 18; ts.Top = 34; ts.ForeColor = C_SUB;
        title.Controls.Add(ts);
        dot = MkPanel(title);
        dot.Width = 12; dot.Height = 12; dot.BackColor = C_DOTBAD;
        chip = new Label();
        chip.AutoSize = true; chip.Text = ""; chip.Font = new Font(Font, FontStyle.Bold); chip.ForeColor = C_LIGHT;
        title.Controls.Add(chip);
        qLbl = new Label();
        qLbl.AutoSize = true; qLbl.Text = ""; qLbl.ForeColor = C_SUB;
        title.Controls.Add(qLbl);
    }

    void BuildTabStrip()
    {
        tabBar = MkPanel(this);
        tabBar.BackColor = C_TABOFF;
        for (int i = 0; i < 3; i++)
        {
            tabs[i] = MkPanel(this);
            tabs[i].BackColor = C_PAGE;
        }
        string[] caps = new string[] { "Summon", "Batch", "Manage and options" };
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            Label b = new Label();
            b.Text = caps[i];
            b.AutoSize = false;
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.SetBounds(10 + i * 176, 4, 170, 32);
            b.ForeColor = Color.FromArgb(0x30, 0x30, 0x30);
            b.Cursor = Cursors.Hand;
            b.Click += delegate { ShowTab(idx); };
            Panel s = MkPanel(b);
            s.SetBounds(0, 0, 170, 3);
            s.BackColor = C_ACCENT;
            s.Click += delegate { ShowTab(idx); };
            tabBar.Controls.Add(b);
            tabBtns[i] = b; tabStrip[i] = s;
        }
    }

    void ShowTab(int n)
    {
        for (int i = 0; i < 3; i++)
        {
            tabs[i].Visible = (i == n);
            tabBtns[i].BackColor = (i == n) ? C_PAGE : C_TABOFF;
            tabBtns[i].Font = new Font(Font, (i == n) ? FontStyle.Bold : FontStyle.Regular);
            tabStrip[i].Visible = (i == n);
        }
    }

    // ------------------------------------------------------------------ tab 1 - summon
    void BuildTab1()
    {
        Panel p = tabs[0];
        GroupBox g = Group(p, "Character", 10, 4, 1020, 108, true);
        Row r = new Row(g, 4); r.X = 12;
        Lbl(r, "Search:", false);
        search = Tip(Edit(r, "", 170), "Type part of a name to filter the character list.");
        Lbl(r, "Character:", false);
        combo = Cmb(r, 640);
        r = new Row(g, 36); r.X = 12;
        Lbl(r, "Row:", false);
        variant = Tip(Cmb(r, 360), "Live NpcParam rows of the chosen character (with their HP), to summon an exact variant.");
        Lbl(r, "Custom:", false);
        custom = Tip(Edit(r, "", 380), "Optional. When filled it overrides the character and row above.");
        r = new Row(g, 68); r.X = 12;
        Lbl(r, "Custom accepts a name, c4760, 47600000, 47600000=47600010 or c4760:47600000=47600010.", true);

        g = Group(p, "Options", 10, 116, 1020, 86, true);
        r = new Row(g, 4); r.X = 12;
        Lbl(r, "Count:", false);
        count = Tip(Edit(r, "1", 44), "How many copies to summon (up to " + Engine.MAX_COPIES + ").");
        Lbl(r, "Distance from me (m):", false);
        dist = Tip(Edit(r, "8", 50), "How far from you the summons appear.");
        Lbl(r, "HP multiplier (x):", false);
        hpBox = Tip(Edit(r, "1", 56), "Multiplies the maximum HP of the summon.");
        Lbl(r, "Team ID:", false);
        team = Tip(Edit(r, "", 44), "Optional. Forces this team id; blank = the team of the chosen side.");
        god = Tip(Chk(r, "Invincible (no damage, cannot die)", false), "The summon takes no damage and cannot die.");
        r = new Row(g, 38); r.X = 12;
        follow = Tip(Chk(r, "Teleport allies to me when they are farther than", true),
            "Allies that wander farther than this distance are put next to you. Untick to let them stay where they are.");
        followDist = Edit(r, "30", 40);
        Lbl(r, "m   (untick: allies stay wherever they are)", true);
        r.X += 16;
        bossBar = Tip(Chk(r, "Show boss health bar on summons", Settings.Get("bossbar") == "1"),
            "Shows the big boss health bar at the bottom of the screen for the summoned character (uses the game's own boss bar call; one bar at a time). Untick to summon without it.");
        bossBar.CheckedChanged += delegate { Settings.Set("bossbar", bossBar.Checked ? "1" : "0"); if (eng != null) eng.BossBarOn = bossBar.Checked; };

        g = Group(p, "Summon as", 10, 206, 1020, 72, true);
        r = new Row(g, 4); r.X = 12;
        Button bAlly, bEnemy, bIndep;
        Accent(g, r, C_ALLY);
        bAlly = Tip(Btn(r, "SUMMON  ALLY", 150, true, 36), "Fights for you (spirit-summon team), follows you.");
        Accent(g, r, C_ENEMY);
        bEnemy = Tip(Btn(r, "SUMMON  ENEMY", 150, true, 36), "Hostile to you; keeps its own enemy team.");
        Accent(g, r, C_INDEP);
        bIndep = Tip(Btn(r, "SUMMON  INDEPENDENT", 200, true, 36), "Its own faction: attacks allies, enemies and other independents.");
        r.X += 20;
        r.Y += 4;
        Lbl(r, "Locked-on target:", false);
        Button lAlly = Tip(Btn(r, "Ally"), "Make the character you are locked on to an ally.");
        Button lEnemy = Tip(Btn(r, "Enemy"), "Make the character you are locked on to an enemy.");
        Button lIndep = Tip(Btn(r, "Independent"), "Make the character you are locked on to independent.");
        bAlly.Click += delegate { DoSummon("ally"); };
        bEnemy.Click += delegate { DoSummon("enemy"); };
        bIndep.Click += delegate { DoSummon("indep"); };
        lAlly.Click += delegate { if (NeedEngine()) eng.LockedAs("ally"); };
        lEnemy.Click += delegate { if (NeedEngine()) eng.LockedAs("enemy"); };
        lIndep.Click += delegate { if (NeedEngine()) eng.LockedAs("indep"); };

        g = Group(p, "Custom NPC", 10, 282, 1020, 58, true);
        r = new Row(g, 4); r.X = 12;
        Lbl(r, "Saved build:", false);
        cnSearch = Tip(Edit(r, "", 110), "Type to filter the saved builds.");
        cnCombo = Cmb(r, 260);
        Button cAlly = Btn(r, "Ally");
        Button cEnemy = Btn(r, "Enemy");
        Button cIndep = Btn(r, "Independent");
        Button cBuilder = Tip(Btn(r, "Builder...", 0, true, 0), "Open the custom NPC builder (weapons, armor, spells, stats, name).");
        Button cDelete = Tip(Btn(r, "Delete saved"), "Delete the selected saved build from custom_npc.json.");
        cAlly.Click += delegate { SummonSaved("ally"); };
        cEnemy.Click += delegate { SummonSaved("enemy"); };
        cIndep.Click += delegate { SummonSaved("indep"); };
        cBuilder.Click += delegate { OpenBuilder(); };
        cnSearch.TextChanged += delegate { RefreshCnMain(); };
        cDelete.Click += delegate { DeleteSaved(); };

        search.TextChanged += delegate { RefreshCombo(); };
        combo.SelectedIndexChanged += delegate { if (!fillingCombo) RefreshVariants(); };
    }

    void Accent(Control g, Row r, Color col)
    {
        Panel a = MkPanel(g);
        a.BackColor = col;
        Put(r, a, 6, 36, 0);
        r.X -= 4;
    }

    // ------------------------------------------------------------------ tab 2 - batch
    void BuildTab2()
    {
        Panel p = tabs[1];
        GroupBox g = Group(p, "Batch squad", 10, 4, 1020, 330, true);
        Row r = new Row(g, 4); r.X = 12;
        Lbl(r, "One summon per line:   ally: Blaidd x2     enemy: Malenia *3     indep: c4760:47600000     (x2 = copies, *3 = HP multiplier, # = comment)", true);
        batch = new TextBox();
        batch.Multiline = true; batch.ScrollBars = ScrollBars.Vertical; batch.AcceptsReturn = true;
        batch.SetBounds(12, 30 + GDY, 990, 230);
        batch.Text = "# example squad\r\nally: Blaidd\r\nenemy: Maliketh\r\nindep: Morgott";
        g.Controls.Add(batch);
        r = new Row(g, 268); r.X = 12;
        Button bBatch = Tip(Btn(r, "Summon batch", 160, true, 0), "Summon every line of the box above.");
        Button bSave = Btn(r, "Save squad...");
        Button bLoad = Btn(r, "Load squad...");
        Button bClear = Btn(r, "Clear box");
        bBatch.Click += delegate { DoBatch(); };
        bSave.Click += delegate { SaveSquad(); };
        bLoad.Click += delegate { LoadSquad(); };
        bClear.Click += delegate { batch.Text = ""; };
    }

    // ------------------------------------------------------------------ tab 3 - manage & options
    void BuildTab3()
    {
        Panel p = tabs[2];
        GroupBox g = Group(p, "Selected character", 10, 4, 1020, 90, true);
        Row r = new Row(g, 4); r.X = 12;
        Lbl(r, "Set side:", false);
        Button sAlly = Btn(r, "-> Ally");
        Button sEnemy = Btn(r, "-> Enemy");
        Button sIndep = Btn(r, "-> Independent");
        r.X += 16;
        Button sHeal = Btn(r, "Heal");
        Button sRevive = Tip(Btn(r, "Revive"), "Respawn the selected character where it fell.");
        Button sBring = Btn(r, "Bring to me");
        Button sKill = Btn(r, "Kill");
        Button sGod = Btn(r, "Toggle invincible");
        r = new Row(g, 36); r.X = 12;
        Lbl(r, "HP x", false);
        selHp = Edit(r, "2", 50);
        Button bHp = Tip(Btn(r, "Set HP"), "Set the maximum HP of the selected character to this multiple of its base HP.");
        r.X += 12;
        Lbl(r, "Team ID:", false);
        selTeam = Tip(Edit(r, "", 44), "Blank = back to the team of its side.");
        Button bTeam = Btn(r, "Set team");
        r.X += 12;
        Lbl(r, "Anim ID:", false);
        animId = Edit(r, "", 70);
        Button bPlay = Btn(r, "Play on selected");
        Button bRelease = Btn(r, "Release anim");
        Button bLog = Tip(Btn(r, "Anim log"), "Shows every animation id the summons played (to find the ids of a stuck spawn).");

        sAlly.Click += delegate { SelMode("ally"); };
        sEnemy.Click += delegate { SelMode("enemy"); };
        sIndep.Click += delegate { SelMode("indep"); };
        sHeal.Click += delegate { SelHeal(); };
        sRevive.Click += delegate { SelRevive(); };
        sBring.Click += delegate { SelBring(); };
        sKill.Click += delegate { SelKill(); };
        sGod.Click += delegate { SelGod(); };
        bHp.Click += delegate { SelSetHp(); };
        bTeam.Click += delegate { SelSetTeam(); };
        bPlay.Click += delegate { SelPlay(); };
        bRelease.Click += delegate { SelRelease(); };
        bLog.Click += delegate { ShowText(this, "Summoner - animations seen", eng != null ? eng.AnimReport() : "No summons yet."); };

        g = Group(p, "Everyone and list", 10, 98, 1020, 90, true);
        r = new Row(g, 4); r.X = 12;
        Lbl(r, "Everyone:", false);
        Button aHeal = Btn(r, "Heal all");
        Button aRevive = Btn(r, "Revive all");
        Button aBring = Btn(r, "Bring all to me");
        Button aProvoke = Tip(Btn(r, "Provoke"), "Puts opposing summons point-blank next to each other for a few seconds.");
        Button aKill = Btn(r, "Kill all");
        Button aRelease = Tip(Btn(r, "Release all (restore teams)"), "Gives every character its own team back and empties the list.");
        r = new Row(g, 36); r.X = 12;
        Lbl(r, "List:", false);
        Button rmSel = Tip(Btn(r, "Remove selected"), "Takes the character off the list; it stays in the world with its own team.");
        Button rmDead = Btn(r, "Clear fallen");
        Button rmKill = Tip(Btn(r, "Kill and clear all"), "Kills everyone, empties the list and cancels pending summons.");
        aHeal.Click += delegate { AllHeal(); };
        aRevive.Click += delegate { AllRevive(); };
        aBring.Click += delegate { AllBring(); };
        aProvoke.Click += delegate { AllProvoke(); };
        aKill.Click += delegate { AllKill(); };
        aRelease.Click += delegate { AllRelease(); };
        rmSel.Click += delegate { RemoveSel(); };
        rmDead.Click += delegate { RemoveDead(); };
        rmKill.Click += delegate { KillClear(); };

        g = Group(p, "Behaviour, teams and files", 10, 192, 1020, 156, true);
        r = new Row(g, 4); r.X = 12;
        autoRev = Chk(r, "Auto-revive fallen allies after", false);
        autoRevSec = Edit(r, "5", 36);
        Lbl(r, "s", false);
        r.X += 24;
        phase = Chk(r, "Chain phase 2 from npc.json when a boss falls", true);
        r = new Row(g, 36); r.X = 12;
        ignore = Chk(r, "Independents ignore me (experimental: clears their target when it is me)", false);
        r = new Row(g, 68); r.X = 12;
        Lbl(r, "Ally team", false);
        allyTeam = Edit(r, "47", 44);
        r.X += 12;
        Lbl(r, "Enemy team (blank = its own, friendly NPCs become 6)", false);
        enemyTeam = Edit(r, "", 44);
        r.X += 12;
        Lbl(r, "Independent team", false);
        indepTeam = Edit(r, "29", 44);
        r = new Row(g, 102); r.X = 12;
        Lbl(r, "npc.json (optional):", false);
        path = Edit(r, "", 440);
        Button bBrowse = Btn(r, "Browse...");
        Button bReload = Btn(r, "Reload");
        loadLbl = new Label();
        loadLbl.AutoSize = true; loadLbl.Text = "";
        loadLbl.Left = r.X; loadLbl.Top = r.Y + 5 + GDY;
        g.Controls.Add(loadLbl);
        bBrowse.Click += delegate { BrowseNpc(); };
        bReload.Click += delegate { ReloadNpc(false); };
    }

    // ------------------------------------------------------------------ list + status bar
    void BuildListAndStatus()
    {
        lv = new DbListView();
        lv.View = View.Details; lv.FullRowSelect = true; lv.GridLines = true; lv.HideSelection = false; lv.MultiSelect = false;
        lv.SelectedIndexChanged += delegate { if (lv.SelectedIndices.Count > 0) selIdx = lv.SelectedIndices[0]; };
        foreach (string c in new string[] { "#", "Character", "Mode", "HP", "Team (now / orig)", "Dist", "State", "Anim" })
        {
            ColumnHeader h = new ColumnHeader();
            h.Text = c; h.Width = 80;
            lv.Columns.Add(h);
            cols.Add(h);
        }
        Controls.Add(lv);

        listHdr = MkPanel(this);
        listHdr.BackColor = C_HDR;
        listHdrLbl = new Label();
        listHdrLbl.Text = "Summoned characters"; listHdrLbl.AutoSize = true; listHdrLbl.Left = 12; listHdrLbl.Top = 4;
        listHdrLbl.Font = new Font(Font, FontStyle.Bold);
        listHdr.Controls.Add(listHdrLbl);
        listHdrHint = new Label();
        listHdrHint.Text = "Click a row to select it, then use the Manage tab."; listHdrHint.AutoSize = true;
        listHdrHint.Left = 190; listHdrHint.Top = 5; listHdrHint.ForeColor = COL_DIM;
        listHdr.Controls.Add(listHdrHint);

        bar = MkPanel(this);
        bar.BackColor = Color.FromArgb(0xEF, 0xEF, 0xEF);
        statusLbl = new Label();
        statusLbl.AutoSize = true; statusLbl.Left = 10; statusLbl.Top = 7; statusLbl.Text = "";
        bar.Controls.Add(statusLbl);
    }

    void Relayout()
    {
        if (title == null || bar == null) return;
        int W = ClientSize.Width, H = ClientSize.Height;
        title.SetBounds(0, 0, W, 54);
        dot.Left = W - 262; dot.Top = 11;
        chip.Left = W - 244; chip.Top = 8;
        qLbl.Left = W - 244; qLbl.Top = 29;
        tabBar.SetBounds(0, 54, W, 36);
        for (int i = 0; i < 3; i++) tabs[i].SetBounds(0, 90, W, TAB_H);
        foreach (GroupBox g in grp) g.Width = W - 20;
        if (batch != null) batch.Width = Math.Max(200, W - 20 - 30);
        int top = 90 + TAB_H + 4;
        listHdr.SetBounds(0, top, W, 24);
        lv.SetBounds(10, top + 26, W - 20, Math.Max(60, H - (top + 26) - 36));
        bar.SetBounds(0, H - 30, W, 30);
        int usable = W - 20 - 24;
        for (int i = 0; i < cols.Count; i++) cols[i].Width = (int)Math.Floor(usable * COL_FRAC[i]);
    }

    // ------------------------------------------------------------------ live state
    void RefreshChip()
    {
        string txt; Color col;
        if (game == null) { txt = "Game: start Elden Ring"; col = C_DOTBAD; }
        else if (eng == null) { txt = "Game: attaching..."; col = C_DOTWARN; }
        else if (eng.W.WorldChrMan == 0 || eng.W.PlayerChr == 0)
        {
            txt = "Game: not in the world yet"; col = C_DOTWARN;
            if (notInWorldSince == DateTime.MinValue) notInWorldSince = DateTime.UtcNow;
            else if ((DateTime.UtcNow - notInWorldSince).TotalSeconds > 8 && !repicking) RepickProcess();
            eng.W.StartDiscovery();
            string dg = eng.W.Diag();
            if (dg != lastWorldDiag)
            {
                lastWorldDiag = dg;
                string rp = Path.Combine(Settings.AppDir(), "summoner_debug.txt");
                eng.W.WriteReport(rp, lastSigReport);
                SetStatus("Not in the world yet: " + dg + "   (details: summoner_debug.txt)", "info");
            }
        }
        else
        {
            txt = "Game: in the world - ready"; col = C_DOTGOOD;
            notInWorldSince = DateTime.MinValue;
            if (!hookTried)                                   // the table has its lock-on hook on by default
            {
                hookTried = true;
                try { hook.Install(); } catch (Exception) { }
            }
        }
        chip.Text = txt;
        dot.BackColor = col;
        int up = 0, total = 0, queue = 0;
        if (eng != null)
        {
            total = eng.Summons.Count; queue = eng.QueueLength;
            foreach (Fighter f in eng.Summons) if (eng.Alive(f)) up++;
        }
        qLbl.Text = string.Format("Summons {0} ({1} alive)   |   Queue {2}", total, up, queue);
    }

    int GetSel()
    {
        if (lv.SelectedIndices.Count > 0) selIdx = lv.SelectedIndices[0];
        return selIdx;
    }

    public void UpdateList()
    {
        int keep = GetSel();
        lv.BeginUpdate();
        lv.Items.Clear();
        int n = 0;
        if (eng != null)
        {
            Engine e = eng;
            foreach (Fighter f in e.Summons)
            {
                n++;
                ListViewItem it = new ListViewItem(n.ToString());
                bool isChr = e.W.LooksLikeChr(f.Chr);
                int h, m;
                string hpText = "-";
                if (isChr && e.W.Hp(f.Chr, out h, out m)) hpText = h + " / " + m;
                it.SubItems.Add(e.SummonLabel(f));
                it.SubItems.Add(Catalog.ModeName(f.Mode));
                it.SubItems.Add(hpText);
                int? tnow = isChr ? e.W.Team(f.Chr) : null;
                it.SubItems.Add(isChr ? (tnow.HasValue ? tnow.Value.ToString() : "nil") + " / " + f.Orig : "-");
                double? d = isChr ? e.DistToPlayer(f) : null;
                it.SubItems.Add(d.HasValue ? d.Value.ToString("F1", CultureInfo.InvariantCulture) : "-");
                it.SubItems.Add(e.Alive(f) ? "alive" + (f.God ? "  (invincible)" : "") : (f.Pending ? "respawning..." : "dead / unloaded"));
                int? an = isChr ? e.AnimCur(f.Chr) : null;
                it.SubItems.Add(isChr ? (an.HasValue ? an.Value.ToString() : "-") : "-");
                lv.Items.Add(it);
            }
        }
        lv.EndUpdate();
        if (keep >= 0 && keep < n)
        {
            selIdx = keep;
            lv.Items[keep].Selected = true;
        }
        else selIdx = -1;
    }

    bool NeedEngine()
    {
        if (eng != null) { eng.BossBarOn = bossBar != null && bossBar.Checked; return true; }
        SetStatus("The game is not attached yet. Start Elden Ring (offline, EAC off) and load into the game world first.", "bad");
        return false;
    }

    Fighter Selected()
    {
        int i = GetSel();
        Fighter f = (eng != null && i >= 0 && i < eng.Summons.Count) ? eng.Summons[i] : null;
        if (f == null) SetStatus("Click a character in the list first.", "bad");
        return f;
    }

    // ------------------------------------------------------------------ catalog UI
    void RefreshVariants()
    {
        variants = new List<int>();
        variant.Items.Clear();
        int ci = combo.SelectedIndex;
        NpcEntry t = (ci >= 0 && ci < shown.Count) ? shown[ci] : null;
        if (t == null) return;
        variant.Items.Add(string.Format("Default  ({0})", t.Param));
        variants.Add(t.Param);
        if (eng != null && !Npcs.IsNine(t.Param) && t.ChrNum.HasValue && t.ChrNum.Value > 0 && eng.LoadParamRows())
        {
            int lo = t.ChrNum.Value * 10000, hi = lo + 9999;
            List<int> ids = new List<int>();
            foreach (int id in eng.NpcRows.Keys) if (id >= lo && id <= hi && id != t.Param) ids.Add(id);
            ids.Sort();
            foreach (int id in ids)
            {
                Engine.RowInfoData v = eng.RowInfo(id);
                variant.Items.Add(string.Format("{0}    HP {1}    effects {2}", id, v != null ? v.Hp : 0, v != null ? v.Fx : 0));
                variants.Add(id);
            }
        }
        variant.SelectedIndex = 0;
    }

    void RefreshCombo()
    {
        NpcEntry keep = (combo.SelectedIndex >= 0 && combo.SelectedIndex < shown.Count) ? shown[combo.SelectedIndex] : null;
        shown = new List<NpcEntry>();
        string filter = search.Text.Trim().ToLowerInvariant();
        foreach (NpcEntry t in cat.Items)
        {
            string label = string.Format("{0}  (c{1:D4} / {2}){3}", t.Name, t.ChrNum ?? 0, t.Param, t.Src == "json" ? "  [json]" : "");
            if (filter == "" || label.ToLowerInvariant().Contains(filter))
            {
                t.Label = label;
                shown.Add(t);
            }
        }
        fillingCombo = true;
        combo.BeginUpdate();
        combo.Items.Clear();
        int idx = 0;
        for (int i = 0; i < shown.Count; i++)
        {
            combo.Items.Add(shown[i].Label);
            if (keep != null && object.ReferenceEquals(shown[i], keep)) idx = i;
        }
        combo.EndUpdate();
        if (shown.Count > 0) combo.SelectedIndex = idx;
        fillingCombo = false;
        RefreshVariants();
    }

    NpcEntry TemplateFromUI(out string err)
    {
        err = null;
        string txt = custom.Text.Trim();
        if (txt != "") return cat.Resolve(txt, out err);
        int ci = combo.SelectedIndex;
        NpcEntry t = (ci >= 0 && ci < shown.Count) ? shown[ci] : null;
        if (t == null) { err = "Pick a character first (or type one into Custom)."; return null; }
        int vi = variant.SelectedIndex < 0 ? 0 : variant.SelectedIndex;
        if (vi < variants.Count && variants[vi] != t.Param)
        {
            NpcEntry c = t.Clone();
            c.Param = variants[vi]; c.Think = variants[vi]; c.Phase2 = null;
            c.Name = t.Name + " #" + variants[vi];
            return c;
        }
        return t;
    }

    // ------------------------------------------------------------------ npc.json file
    List<string> CandidatePaths()
    {
        List<string> list = new List<string>();
        Action<string> add = delegate (string p) { if (!string.IsNullOrEmpty(p)) list.Add(p); };
        add(Settings.Get("npcjson"));
        string app = Settings.AppDir();
        add(Path.Combine(app, "npc.json"));
        add(Path.Combine(app, "data", "npc.json"));
        add("npc.json");
        string home = Environment.GetEnvironmentVariable("USERPROFILE");
        if (!string.IsNullOrEmpty(home))
            foreach (string d in new string[] { "Desktop", "Documents", "Downloads" }) add(Path.Combine(home, d, "npc.json"));
        return list;
    }

    void SetLoadMsg(string msg, string kind)
    {
        loadLbl.Text = msg;
        loadLbl.ForeColor = kind == "bad" ? COL_BAD : (kind == "good" ? COL_GOOD : COL_DIM);
    }

    bool ReloadNpc(bool silent)
    {
        string typed = path.Text.Trim();
        List<string> list = typed != "" ? new List<string> { typed } : CandidatePaths();
        foreach (string p in list)
        {
            if (!File.Exists(p)) continue;
            int skipped, noChr; string error;
            List<NpcEntry> db = Npcs.LoadFile(p, out skipped, out noChr, out error);
            if (db != null)
            {
                if (typed != p) path.Text = p;
                Settings.Set("npcjson", p);
                cat.NpcDb = db;
                cat.Build();
                RefreshCombo();
                SetLoadMsg(string.Format("{0} from npc.json{1}", db.Count, skipped > 0 ? "  (" + skipped + " skipped)" : ""), "good");
                return true;
            }
            if (!silent) SetLoadMsg("Could not read file: " + error, "bad");
            return false;
        }
        if (!silent) SetLoadMsg("npc.json not found (it is optional).", "bad");
        return false;
    }

    void BrowseNpc()
    {
        using (OpenFileDialog dlg = new OpenFileDialog())
        {
            dlg.Title = "Select npc.json";
            dlg.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            if (dlg.ShowDialog(this) == DialogResult.OK) { path.Text = dlg.FileName; ReloadNpc(false); }
        }
    }

    // ------------------------------------------------------------------ summon actions
    JobOpts UiOpts()
    {
        JobOpts o = new JobOpts();
        o.Dist = Math.Max(2, NumOf(dist, Engine.DEFAULT_DIST));
        o.God = god.Checked;
        return o;
    }

    int CountValue() { return (int)Math.Floor(NumOf(count, 1)); }

    void DoSummon(string mode)
    {
        if (!NeedEngine() || !eng.EnsureSpawner()) return;
        string err;
        NpcEntry t = TemplateFromUI(out err);
        if (t == null) { SetStatus(err ?? "Pick a character first.", "bad"); return; }
        double hm = NumOf(hpBox, 1);
        if (hm <= 0) hm = 1;
        JobOpts o = UiOpts();
        o.HpMult = hm;
        o.Team = ParseNum(team.Text);
        int cnt = CountValue();
        eng.QueueSummon(t, mode, cnt, o);
        SetStatus(string.Format("Summoning {0} x {1} as {2}{3}...", Math.Max(1, Math.Min(Engine.MAX_COPIES, cnt)), t.Name,
            Catalog.ModeName(mode), o.Team.HasValue ? " on team " + eng.ClampTeam(o.Team.Value) : ""), null);
    }

    void DoBatch()
    {
        if (!NeedEngine() || !eng.EnsureSpawner()) return;
        List<string> bad;
        List<BatchEntry> list = cat.ParseBatch(batch.Text, out bad);
        string badTxt = bad.Count > 0 ? "  Problem: " + string.Join("; ", bad) : "";
        if (list.Count == 0) { SetStatus("Nothing to summon." + badTxt, "bad"); return; }
        double d = Math.Max(2, NumOf(dist, Engine.DEFAULT_DIST));
        int total = 0;
        foreach (BatchEntry e in list)
        {
            JobOpts o = new JobOpts();
            o.Dist = d; o.HpMult = e.Hp ?? 1; o.God = god.Checked;
            eng.QueueSummon(e.T, e.Mode, e.Count, o);
            total += e.Count;
        }
        SetStatus(string.Format("Summoning {0} character(s) from the batch...{1}", total, badTxt), bad.Count > 0 ? "bad" : null);
    }

    void SaveSquad()
    {
        using (SaveFileDialog dlg = new SaveFileDialog())
        {
            dlg.Title = "Save squad";
            dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            dlg.DefaultExt = "txt";
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try { File.WriteAllText(dlg.FileName, batch.Text); SetStatus("Squad saved to " + dlg.FileName, "good"); }
            catch (Exception) { SetStatus("Could not write " + dlg.FileName, "bad"); }
        }
    }

    void LoadSquad()
    {
        using (OpenFileDialog dlg = new OpenFileDialog())
        {
            dlg.Title = "Load squad";
            dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                batch.Text = File.ReadAllText(dlg.FileName).Replace("\r\n", "\n").Replace("\n", "\r\n");
                SetStatus("Squad loaded.", "good");
            }
            catch (Exception) { SetStatus("Could not read " + dlg.FileName, "bad"); }
        }
    }

    // ------------------------------------------------------------------ custom NPC (saved builds on the Summon tab)
    public void RefreshCnMain()
    {
        if (cnCombo == null) return;
        string keep = (cnCombo.SelectedIndex >= 0 && cnCombo.SelectedIndex < cn.ShownNames.Count) ? cn.ShownNames[cnCombo.SelectedIndex] : null;
        string filter = cnSearch != null ? cnSearch.Text.Trim().ToLowerInvariant() : "";
        cn.ShownNames = new List<string>();
        cnCombo.Items.Clear();
        int idx = 0;
        foreach (string n in cn.Names)
        {
            if (filter == "" || n.ToLowerInvariant().Contains(filter))
            {
                cn.ShownNames.Add(n);
                cnCombo.Items.Add(n);
                if (n == keep) idx = cn.ShownNames.Count - 1;
            }
        }
        if (cn.ShownNames.Count > 0) cnCombo.SelectedIndex = idx;
    }

    void SummonSaved(string mode)
    {
        int i = cnCombo.SelectedIndex;
        string name = (i >= 0 && i < cn.ShownNames.Count) ? cn.ShownNames[i] : null;
        Build b = null;
        if (name != null) cn.Builds.TryGetValue(name, out b);
        if (b == null) { SetStatus("No saved custom NPC selected. Open the builder, make one and press Save.", "bad"); return; }
        SummonBuild(b, mode);
    }

    /// <summary>CN.summon with the main window's Count / Distance / Invincible / Team boxes.</summary>
    public void SummonBuild(Build b, string mode)
    {
        if (!NeedEngine()) return;
        cn.Summon(b, mode, Math.Max(2, NumOf(dist, Engine.DEFAULT_DIST)), god.Checked, ParseNum(team.Text), CountValue());
        UpdateList();
    }

    void DeleteSaved()
    {
        int i = cnCombo.SelectedIndex;
        string name = (i >= 0 && i < cn.ShownNames.Count) ? cn.ShownNames[i] : null;
        if (name == null) { SetStatus("No saved custom NPC selected.", "bad"); return; }
        cn.RemoveBuild(name);
        string res;
        bool ok = cn.SaveBuilds(out res);
        RefreshCnMain();
        if (builder != null && !builder.IsDisposed) builder.RefreshSaved();
        SetStatus(ok ? "Deleted saved custom NPC '" + name + "'."
                     : "Removed in memory, but " + CustomNpc.FILES["builds"] + " could not be written: " + res, ok ? "good" : "bad");
    }

    public string BossBarReport()
    {
        return eng != null ? eng.Bar.Text() : "The game is not attached, so nothing can be checked.";
    }

    void OpenBuilder()
    {
        if (builder != null && !builder.IsDisposed) { builder.Show(); builder.BringToFront(); return; }
        builder = new BuilderForm(this, cn);
        builder.Show(this);
    }

    // ------------------------------------------------------------------ manage actions
    void SelMode(string mode)
    {
        Fighter f = Selected(); if (f == null) return;
        eng.SetMode(f, mode);
        UpdateList();
        SetStatus(eng.SummonLabel(f) + " is now " + Catalog.ModeName(mode) + ".", "good");
    }

    void SelHeal()
    {
        Fighter f = Selected(); if (f == null) return;
        if (eng.Alive(f) && eng.HealOne(f)) SetStatus(eng.SummonLabel(f) + " healed.", "good"); else SetStatus("Not alive.", "bad");
        UpdateList();
    }

    void SelRevive()
    {
        Fighter f = Selected(); if (f == null) return;
        string r = eng.ReviveOne(f);
        if (r == "alive") { eng.HealOne(f); SetStatus(eng.SummonLabel(f) + " is alive: healed instead.", "good"); }
        else if (r == "queued") SetStatus("Reviving " + eng.SummonLabel(f) + " where it fell...", "good");
        else if (r == "pending") SetStatus("That one is already respawning.", null);
        else if (r == "nojob") SetStatus("A locked-on character cannot be respawned.", "bad");
        else SetStatus("Could not respawn it (is the player loaded?).", "bad");
        UpdateList();
    }

    void SelBring()
    {
        Fighter f = Selected(); if (f == null) return;
        if (eng.BringToPlayer(new List<Fighter> { f }) > 0) SetStatus(eng.SummonLabel(f) + " is next to you.", "good");
        else SetStatus("Not alive.", "bad");
    }

    void SelKill()
    {
        Fighter f = Selected(); if (f == null) return;
        if (eng.KillOne(f)) SetStatus("Killed " + eng.SummonLabel(f) + ".", "good"); else SetStatus("Not alive.", "bad");
    }

    void SelGod()
    {
        Fighter f = Selected(); if (f == null) return;
        f.God = !f.God;
        if (eng.Alive(f)) eng.SetGod(f.Chr, f.God);
        UpdateList();
        SetStatus(eng.SummonLabel(f) + (f.God ? " is invincible." : " is vulnerable again."), "good");
    }

    void SelSetHp()
    {
        Fighter f = Selected(); if (f == null) return;
        double? m = ParseNum(selHp.Text);
        if (!m.HasValue || m.Value <= 0) { SetStatus("Type a multiplier above 0.", "bad"); return; }
        if (!eng.Alive(f)) { SetStatus("Not alive. Revive it first.", "bad"); return; }
        f.HpMult = m;
        if (eng.ApplyHpScale(f, true))
            SetStatus(string.Format("{0}: max HP is now x{1}.", eng.SummonLabel(f), m.Value.ToString(CultureInfo.InvariantCulture)), "good");
        else SetStatus("Could not read its HP.", "bad");
        UpdateList();
    }

    void SelSetTeam()
    {
        Fighter f = Selected(); if (f == null) return;
        double? v = ParseNum(selTeam.Text);
        eng.SetTeamOf(f, v);
        UpdateList();
        SetStatus(v.HasValue ? string.Format("{0} is now on team {1}.", eng.SummonLabel(f), eng.ClampTeam(v.Value))
                             : eng.SummonLabel(f) + " is back on the team of its side.", "good");
    }

    void SelPlay()
    {
        Fighter f = Selected(); if (f == null) return;
        int? id = Npcs.AnimId(animId.Text.Trim());
        if (!id.HasValue) { SetStatus("Type an animation id first.", "bad"); return; }
        if (!eng.Alive(f)) { SetStatus("Not alive.", "bad"); return; }
        if (eng.PlayOn(f, id.Value)) SetStatus(string.Format("Playing animation {0} on {1}.", id.Value, eng.SummonLabel(f)), "good");
        else SetStatus("Could not reach that character's animation module.", "bad");
    }

    void SelRelease()
    {
        if (!NeedEngine()) return;
        int i = GetSel();
        Fighter sel = (i >= 0 && i < eng.Summons.Count) ? eng.Summons[i] : null;
        int n = eng.ReleaseAnims(sel);
        SetStatus(string.Format("Animation override released on {0} character(s).", n), n > 0 ? "good" : "bad");
    }

    void AllHeal()
    {
        if (!NeedEngine()) return;
        int n = 0;
        foreach (Fighter f in eng.Summons) if (eng.Alive(f) && eng.HealOne(f)) n++;
        UpdateList();
        SetStatus(n > 0 ? string.Format("Healed {0}.", n) : "Nobody alive to heal.", n > 0 ? "good" : "bad");
    }

    void AllRevive()
    {
        if (!NeedEngine()) return;
        int q = 0, busy = 0, nojob = 0;
        foreach (Fighter f in new List<Fighter>(eng.Summons))
        {
            string r = eng.ReviveOne(f);
            if (r == "queued") q++; else if (r == "pending") busy++; else if (r == "nojob") nojob++;
        }
        UpdateList();
        if (q > 0) SetStatus(string.Format("Reviving {0} fallen character(s)...", q), "good");
        else if (busy > 0) SetStatus("Respawns are already in progress.", null);
        else if (nojob > 0) SetStatus("Locked-on characters cannot be respawned.", "bad");
        else SetStatus("Nobody has fallen.", "bad");
    }

    void AllBring()
    {
        if (!NeedEngine()) return;
        int n = eng.BringToPlayer(eng.Summons);
        SetStatus(n > 0 ? string.Format("{0} character(s) moved next to you.", n) : "Nobody alive.", n > 0 ? "good" : "bad");
    }

    void AllProvoke()
    {
        if (!NeedEngine()) return;
        if (eng.Summons.Count < 2) { SetStatus("Provoke needs at least two summons on different sides.", "bad"); return; }
        eng.Provoke();
        SetStatus("Provoked: summons stand point-blank next to the nearest opposing side for a few seconds.", "good");
    }

    void AllKill()
    {
        if (!NeedEngine()) return;
        int n = 0;
        foreach (Fighter f in eng.Summons) if (eng.KillOne(f)) n++;
        SetStatus(n > 0 ? string.Format("Killed {0}.", n) : "Nobody alive.", n > 0 ? "good" : "bad");
    }

    void AllRelease()
    {
        if (!NeedEngine()) return;
        int n = eng.ReleaseAll();
        eng.CancelQueue();
        UpdateList();
        SetStatus(string.Format("Released {0} character(s): original teams restored, list cleared.", n), "good");
    }

    void RemoveSel()
    {
        Fighter f = Selected(); if (f == null) return;
        string name = eng.SummonLabel(f);
        eng.RemoveFighter(f);
        selIdx = -1;
        UpdateList();
        SetStatus(name + " removed from the list.", "good");
    }

    void RemoveDead()
    {
        if (!NeedEngine()) return;
        int n = eng.ClearFallen();
        selIdx = -1;
        UpdateList();
        SetStatus(n > 0 ? string.Format("Cleared {0} fallen character(s) from the list.", n) : "Nobody has fallen.", n > 0 ? "good" : "bad");
    }

    void KillClear()
    {
        if (!NeedEngine()) return;
        int n = eng.KillAndClearAll();
        selIdx = -1;
        UpdateList();
        SetStatus(string.Format("Killed {0} and cleared the list (pending summons cancelled).", n), "good");
    }

    // ------------------------------------------------------------------ timer, attaching the game
    void SyncOptions()
    {
        EngineOptions o = eng.Opt;
        o.AllyTeam = NumOf(allyTeam, Engine.TEAM_ALLY);
        o.IndepTeam = NumOf(indepTeam, Engine.TEAM_INDEP);
        o.EnemyTeam = ParseNum(enemyTeam.Text);
        o.Follow = follow.Checked;
        o.FollowDist = NumOf(followDist, 30);
        o.AutoRev = autoRev.Checked;
        o.AutoRevSec = NumOf(autoRevSec, 5);
        o.Phase = phase.Checked;
        o.Ignore = ignore.Checked;
    }

    void OnTimer()
    {
        uiTick++;
        try
        {
            if (game == null)
            {
                if (!attaching && uiTick >= retryAt && uiTick % 5 == 0) TryAttach();
            }
            else if (!attaching && !game.Alive) Detach();

            if (eng != null)
            {
                SyncOptions();
                eng.Tick();
            }
            if (uiTick % 5 == 0) RefreshChip();
            if (eng != null && (eng.Spawning || eng.Summons.Count > 0) && uiTick % 10 == 0) UpdateList();
        }
        catch (Exception ex)
        {
            SetStatus("Internal error: " + ex.Message, "bad");
        }
    }

    void TryAttach()
    {
        Game g;
        try { g = Game.Attach(preferPid); }
        catch (Exception ex)
        {
            if (lastAttachErr != ex.Message) { lastAttachErr = ex.Message; SetStatus(ex.Message, "bad"); }
            retryAt = uiTick + 50;
            return;
        }
        if (g == null) return;
        attaching = true;
        game = g;
        SetStatus("Found eldenring.exe - scanning for the game's structures...", null);
        System.Threading.Tasks.Task.Run(delegate
        {
            Sigs s = null; Exception err = null; Game use = g;
            try
            {
                s = Sigs.Resolve(g);
                // several eldenring.exe running and this one has no world: look for the one that does
                if (s.Ok && g.ReadPtr(s.WorldChrMan) == 0)
                    foreach (System.Diagnostics.Process p in Game.Candidates())
                    {
                        if (p.Id == g.Proc.Id) continue;
                        Game g2 = null;
                        try
                        {
                            g2 = Game.Open(p);
                            Sigs s2 = Sigs.Resolve(g2);
                            if (s2.Ok && g2.ReadPtr(s2.WorldChrMan) != 0) { use = g2; s = s2; break; }
                        }
                        catch (Exception) { }
                        finally { if (g2 != null && g2 != use) g2.Dispose(); }
                    }
                if (use != g) g.Dispose();
            }
            catch (Exception e) { err = e; }
            try
            {
                if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(delegate { FinishAttach(use, s, err); }));
            }
            catch (Exception) { }
        });
    }

    void FinishAttach(Game g, Sigs s, Exception err)
    {
        attaching = false;
        game = g;
        if (err != null || s == null || !s.Ok)
        {
            g.Dispose();
            game = null;
            retryAt = uiTick + 100;
            string detail = err != null ? err.Message : (s != null ? string.Join("; ", s.Report) : "");
            SetStatus("Could not find the game's structures - this game build differs from the table's patterns. " + detail, "bad");
            return;
        }
        string dataDir = Path.Combine(Settings.AppDir(), "data");
        string op = Path.Combine(dataDir, "offsets.json");
        if (!File.Exists(op)) op = Path.Combine(Settings.AppDir(), "offsets.json");
        lastSigReport = s.Report;
        Offsets offs = Offsets.Load(op);
        ParamTables prm = new ParamTables(g, s.ParamPtr);
        hook = new LockOnHook(g);
        hookTried = false;
        World w = new World(g, s, offs);
        eng = new Engine(w, prm, cat, cn, hook);
        eng.StatusCb = delegate (string m, string k) { SetStatus(m, k); };
        eng.ListCb = delegate { UpdateList(); };
        cn.E = eng;
        RefreshVariants();
        SetStatus("Attached to eldenring.exe (version " + g.Version + "). Load into the game world, then summon.", "good");
    }

    /// <summary>The attached eldenring.exe has no world for a while: if another eldenring.exe is running, check whether
    /// that one is the game in the world and switch to it.</summary>
    void RepickProcess()
    {
        if (game == null) { return; }
        int myPid = game.Proc.Id;
        if (Game.Candidates().Count < 2) { notInWorldSince = DateTime.UtcNow; return; }
        repicking = true;
        System.Threading.Tasks.Task.Run(delegate
        {
            int found = 0;
            try
            {
                foreach (System.Diagnostics.Process p in Game.Candidates())
                {
                    if (p.Id == myPid) continue;
                    Game g2 = null;
                    try
                    {
                        g2 = Game.Open(p);
                        Sigs s2 = Sigs.Resolve(g2);
                        if (s2.Ok && g2.ReadPtr(s2.WorldChrMan) != 0) { found = p.Id; break; }
                    }
                    catch (Exception) { }
                    finally { if (g2 != null) g2.Dispose(); }
                }
            }
            catch (Exception) { }
            try
            {
                if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(delegate
                {
                    repicking = false;
                    notInWorldSince = DateTime.UtcNow;                  // look again in 8 s if nothing was found
                    if (found != 0 && game != null && game.Proc.Id != found)
                    {
                        preferPid = found;
                        Detach();
                        retryAt = uiTick;
                        SetStatus("Switching to the eldenring.exe that is in the world (pid " + found + ")...", "info");
                    }
                }));
            }
            catch (Exception) { }
        });
    }

    void Detach()
    {
        try { cn.ForgetGame(); } catch (Exception) { }
        eng = null; hook = null;
        if (game != null) game.Dispose();
        game = null;
        retryAt = uiTick + 20;
        UpdateList();
        RefreshChip();
        SetStatus("The game closed.", "info");
    }

    void OnClosing(object sender, FormClosingEventArgs e)
    {
        timer.Stop();
        try { if (builder != null && !builder.IsDisposed) builder.Close(); } catch (Exception) { }
        try { if (eng != null) cn.RestoreAll(); } catch (Exception) { }
        try { if (hook != null) hook.Uninstall(); } catch (Exception) { }
        try { if (game != null) game.Dispose(); } catch (Exception) { }
    }
}
