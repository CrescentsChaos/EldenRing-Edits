using System.Drawing.Drawing2D;
using System.Globalization;

namespace ERNPCedits;

/// <summary>Panel that paints without flicker.</summary>
internal sealed class BufPanel : Panel
{
    public BufPanel()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }
}

/// <summary>Rounded filled panel (the connection card in the sidebar). BackColor is the fill, so children blend in.</summary>
internal sealed class RoundPanel : Panel
{
    public Color Edge = Theme.Border;

    public RoundPanel()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
        RectangleF rc = new RectangleF(0, 0, Width, Height);
        Theme.FillRound(g, BackColor, rc, Theme.Sf(8));
        Theme.StrokeRound(g, Edge, rc, Theme.Sf(8), 1f);
    }
}

/// <summary>The ERedits window: a sidebar for the pages, cards inside each page, the summons table underneath (resizable) and a status bar.
/// Every control the summon / manage logic uses keeps its name; only the presentation is new.</summary>
internal sealed class MainForm : Form
{
    public const string VERSION = "2.0";

    // colours other windows still refer to (mapped onto the design system)
    public static readonly Color COL_TITLE_BG = Theme.Bg;
    public static readonly Color COL_GOOD = Theme.Good;
    public static readonly Color COL_BAD = Theme.Bad;
    public static readonly Color COL_INFO = Theme.TextDim;
    public static readonly Color COL_DIM = Theme.TextMute;
    public static readonly Color C_PAGE = Theme.Bg;
    public static readonly Color C_TABOFF = Theme.Raised;
    public static readonly Color C_ACCENT = Theme.Accent;
    public static readonly Color C_LIGHT = Theme.Text;
    public static readonly Color C_SUB = Theme.TextDim;
    public static readonly Color C_HDR = Theme.Surface;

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
    readonly StatsUi statsUi = new StatsUi();
    NoteLabel statsSummary;
    UiCheck statsUse;
    BuilderForm builder;
    readonly ToolTip tip = Theme.MakeTip();
    Kit kit;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

    // shell
    BufPanel sidebar, pageHost, listPanel, statusBar;
    RoundPanel connCard;
    HeaderBar header;
    HSplit split;
    const int BASE = 4;                                  // Summon, Batch, Manage, Stats; the tool tabs come after them
    readonly List<ScrollPage> pages = new List<ScrollPage>();
    readonly List<NavItem> nav = new List<NavItem>();
    readonly List<ToolPage> tools = new List<ToolPage>();
    GameTools gt;
    ToolHost toolHost;
    NavItem navBuilder;
    int navDivY, navDiv2Y;
    int curTab;

    // status bar / connection
    Panel dot;                           // connection light in the sidebar card (BackColor = state colour)
    Label chip, qLbl;
    StatusDot statusDot;
    Label statusLbl, verLbl;
    Spinner busy;

    // list area
    Label listTitle;
    Pill listPill;
    readonly List<UiButton> listTools = new List<UiButton>();
    UiListView lv;
    EmptyState empty;
    ContextMenuStrip rowMenu;
    readonly List<ColumnHeader> cols = new List<ColumnHeader>();
    static readonly double[] COL_FRAC = new double[] { 0.05, 0.27, 0.12, 0.15, 0.11, 0.07, 0.16, 0.07 };

    // inputs (names are used by the logic below)
    TextBox search, custom, count, dist, hpBox, team, followDist, batch, selHp, selTeam, animId, animName, autoRevSec, allyTeam, enemyTeam, indepTeam, path, cnSearch;
    UiCombo combo, variant, cnCombo;
    UiCheck god, follow, autoRev, phase, ignore, finish, recAnim;
    readonly AnimStore animStore = new AnimStore();
    UiCombo animPick;
    bool fillingPick;
    readonly List<KeyValuePair<int, string>> pickItems = new List<KeyValuePair<int, string>>();
    NoteLabel loadLbl;

    int selIdx = -1;
    List<NpcEntry> shown = new List<NpcEntry>();
    List<int> variants = new List<int>();
    bool fillingCombo;

    public MainForm()
    {
        Theme.InitDpi();
        Theme.StyleForm(this);
        Text = "ERedits " + VERSION + " - Elden Ring";
        ClientSize = new Size(Theme.S(1200), Theme.S(820));
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(Theme.S(940), Theme.S(660));
        DoubleBuffered = true;
        kit = new Kit(tip);
        toolHost = new ToolHost();
        toolHost.Kit = kit; toolHost.Tip = tip; toolHost.Main = this;
        toolHost.Tools = delegate { return gt; };
        toolHost.Cn = delegate { return cn; };
        toolHost.Status = delegate (string m, string k) { SetStatus(m, k); };
        tools.AddRange(ToolRegistry.Create());
        foreach (ToolPage tp in tools) tp.Host = toolHost;

        DataFolder.Ensure();
        BuildShell();
        BuildSidebar();
        BuildPageSummon();
        BuildPageBatch();
        BuildPageManage();
        BuildPageStats();
        BuildToolPages();
        BuildListArea();
        BuildStatusBar();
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
        SetStatus("Pick a character and press Summon ally, enemy or independent. Start Elden Ring offline and load into the game world.", null);

        timer.Interval = 100;
        timer.Tick += delegate { OnTimer(); };
        timer.Start();
        Shown += delegate { Relayout(); pages[curTab].Focus(); };
    }

    // ------------------------------------------------------------------ small helpers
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
        if (msg == null || statusLbl == null) return;
        statusLbl.Text = msg;
        statusLbl.ForeColor = kind == "bad" ? Theme.Bad : (kind == "good" ? Theme.Good : Theme.TextDim);
        statusDot.BackColor = Theme.KindColor(kind);
        tip.SetToolTip(statusLbl, msg);
        if (kind == "good" || kind == "bad") Toast.Show(this, msg, kind);
    }

    public static void ShowText(IWin32Window owner, string caption, string text)
    {
        TextViewer v = new TextViewer(caption, text);
        Form f = owner as Form;
        if (f != null) v.Show(f); else v.Show();
    }

    UiButton Act(FlowRow r, string text, BtnKind kind, Ic? icon, string tipText, Action action)
    {
        UiButton b = kit.Button(r, text, kind, 0, icon, tipText);
        b.Click += delegate { action(); };
        return b;
    }

    // ------------------------------------------------------------------ shell: sidebar, header, pages, list, status bar
    void BuildShell()
    {
        header = new HeaderBar();
        Controls.Add(header);
        pageHost = new BufPanel();
        pageHost.BackColor = Theme.Bg;
        Controls.Add(pageHost);
        for (int i = 0; i < BASE; i++)
        {
            ScrollPage sp = new ScrollPage();
            pages.Add(sp);
            pageHost.Controls.Add(sp);
        }
    }

    void BuildSidebar()
    {
        sidebar = new BufPanel();
        sidebar.BackColor = Theme.Sidebar;
        Controls.Add(sidebar);
        sidebar.Paint += PaintSidebar;
        string[] names = new string[] { "Summon", "Batch", "Manage", "Stats" };
        Ic[] icons = new Ic[] { Ic.Summon, Ic.Batch, Ic.Manage, Ic.Stats };
        for (int i = 0; i < BASE; i++)
        {
            int idx = i;
            NavItem n = new NavItem(names[i], icons[i]);
            n.Shortcut = "Ctrl+" + (i + 1);
            n.Click += delegate { ShowTab(idx); };
            sidebar.Controls.Add(n);
            tip.SetToolTip(n, names[i] + "   (Ctrl+" + (i + 1) + ")");
            nav.Add(n);
        }
        navBuilder = new NavItem("Custom NPC builder", Ic.Builder);
        navBuilder.Shortcut = "Ctrl+B";
        navBuilder.Click += delegate { OpenBuilder(); };
        sidebar.Controls.Add(navBuilder);
        tip.SetToolTip(navBuilder, "Open the custom NPC builder: weapons, armor, spells, stats, face and body   (Ctrl+B)");

        connCard = new RoundPanel();
        connCard.BackColor = Theme.Raised;
        sidebar.Controls.Add(connCard);
        dot = new StatusDot();
        dot.BackColor = Theme.Bad;
        connCard.Controls.Add(dot);
        chip = new Label();
        chip.AutoSize = false; chip.AutoEllipsis = true; chip.UseMnemonic = false;
        chip.Font = Theme.Semi; chip.ForeColor = Theme.Text; chip.TextAlign = ContentAlignment.MiddleLeft;
        connCard.Controls.Add(chip);
        qLbl = new Label();
        qLbl.AutoSize = false; qLbl.UseMnemonic = false;
        qLbl.Font = Theme.Caption; qLbl.ForeColor = Theme.TextMute;
        connCard.Controls.Add(qLbl);
        tip.SetToolTip(connCard, "Connection to Elden Ring and the number of characters you have summoned.");
    }

    void PaintSidebar(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool compact = sidebar.Width < Theme.S(120);
        int ms = Theme.S(30);
        float mx = compact ? (sidebar.Width - ms) / 2f : Theme.S(20);
        Theme.DrawMark(g, new RectangleF(mx, Theme.S(20), ms, ms), true);
        if (!compact)
        {
            TextRenderer.DrawText(g, "ERedits", Theme.Brand, new Rectangle(Theme.S(58), Theme.S(17), sidebar.Width - Theme.S(66), Theme.S(22)), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, "Elden Ring  -  offline", Theme.Caption, new Rectangle(Theme.S(58), Theme.S(38), sidebar.Width - Theme.S(66), Theme.S(16)), Theme.TextMute,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
        using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
        if (navDivY > 0)
            using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, Theme.S(16), navDivY, sidebar.Width - Theme.S(16), navDivY);
        if (navDiv2Y > 0 && tools.Count > 0)
        {
            using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, Theme.S(16), navDiv2Y, sidebar.Width - Theme.S(16), navDiv2Y);
            if (!compact)
                TextRenderer.DrawText(g, "TOOLS", Theme.CaptionSemi, new Rectangle(Theme.S(24), navDiv2Y + Theme.S(4), sidebar.Width - Theme.S(32), Theme.S(16)), Theme.TextMute,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }

    // ------------------------------------------------------------------ tool tabs (Player, ...)
    void BuildToolPages()
    {
        for (int i = 0; i < tools.Count; i++)
        {
            ToolPage tp = tools[i];
            int idx = BASE + i;
            ScrollPage sp = new ScrollPage();
            pages.Add(sp);
            pageHost.Controls.Add(sp);
            NavItem n = new NavItem(tp.Name, tp.Icon);
            if (idx < 9) n.Shortcut = "Ctrl+" + (idx + 1);
            n.Click += delegate { ShowTab(idx); };
            sidebar.Controls.Add(n);
            tip.SetToolTip(n, tp.Name + (idx < 9 ? "   (Ctrl+" + (idx + 1) + ")" : ""));
            nav.Add(n);
            tp.Build(sp.Content);
        }
    }

    // ------------------------------------------------------------------ page: Summon
    void BuildPageSummon()
    {
        Stack c = pages[0].Content;
        Grid2 grid = new Grid2();
        c.Controls.Add(grid);

        Card cc = kit.AddCard(grid, "Character", "Who to bring into the world.", Ic.Search, 0);
        FlowRow r = kit.Row(cc);
        search = kit.Field(r, "Search", "", 170, "Filter characters...", "Type part of a name to filter the character list.");
        r = kit.Row(cc);
        combo = kit.Combo(r, "Character", 2000, "Every character you can summon: your npc.json entries and the built-in list.");
        r = kit.Row(cc);
        variant = kit.Combo(r, "Row (variant)", 2000, "Live NpcParam rows of the chosen character (with their HP), to summon an exact variant.");
        r = kit.Row(cc);
        custom = kit.Field(r, "Custom", "", 2000, "name, c4760, 47600000 ...", "Optional. When filled it overrides the character and row above.");
        kit.Note(r, "Custom accepts a name, c4760, 47600000, 47600000=47600010 or c4760:47600000=47600010.");

        Card co = kit.AddCard(grid, "Options", "Applied to the next summons.", Ic.Manage, 1);
        r = kit.Row(co);
        count = kit.Field(r, "Count", "1", 70, "How many copies to summon (up to " + Engine.MAX_COPIES + ").");
        dist = kit.Field(r, "Distance (m)", "8", 100, "How far from you the summons appear.");
        hpBox = kit.Field(r, "HP multiplier", "1", 100, "Multiplies the maximum HP of the summon.");
        team = kit.Field(r, "Team ID", "", 90, "auto", "Optional. Forces this team id; blank = the team of the chosen side.");
        r = kit.Row(co);
        god = kit.Check(r, "Invincible (no damage, cannot die)", false, "The summon takes no damage and cannot die.");
        r = kit.Row(co);
        follow = kit.Check(r, "Teleport allies to me when farther than", true,
            "Allies that wander farther than this distance are put next to you. Untick to let them stay where they are.");
        followDist = kit.Field(r, "", "30", 64, null);
        kit.Caption(r, "m");

        Card cs = kit.AddCard(grid, "Summon as", "The side decides who the character fights for.", Ic.Summon);
        r = kit.Row(cs);
        UiButton bAlly = Act(r, "Summon ally", BtnKind.Ally, null, "Fights for you (spirit-summon team), follows you.", delegate { DoSummon("ally"); });
        UiButton bEnemy = Act(r, "Summon enemy", BtnKind.Enemy, null, "Hostile to you; keeps its own enemy team.", delegate { DoSummon("enemy"); });
        UiButton bIndep = Act(r, "Summon independent", BtnKind.Indep, null, "Its own faction: attacks allies, enemies and other independents.", delegate { DoSummon("indep"); });
        foreach (UiButton b in new UiButton[] { bAlly, bEnemy, bIndep }) { b.Size = new Size(Theme.S(210), Theme.S(44)); }
        r = kit.Row(cs);
        kit.Caption(r, "Locked-on target");
        Act(r, "Ally", BtnKind.Ally, null, "Make the character you are locked on to an ally.", delegate { if (NeedEngine()) eng.LockedAs("ally"); });
        Act(r, "Enemy", BtnKind.Enemy, null, "Make the character you are locked on to an enemy.", delegate { if (NeedEngine()) eng.LockedAs("enemy"); });
        Act(r, "Independent", BtnKind.Indep, null, "Make the character you are locked on to independent.", delegate { if (NeedEngine()) eng.LockedAs("indep"); });

        Card cu = kit.AddCard(grid, "Custom NPC", "Builds you saved in the builder (custom_npc.json).", Ic.Builder);
        r = kit.Row(cu);
        cnSearch = kit.Field(r, "Filter", "", 150, "Filter builds...", "Type to filter the saved builds.");
        cnCombo = kit.Combo(r, "Saved build", 300, "A build saved in custom_npc.json.");
        Act(r, "Ally", BtnKind.Ally, null, "Summon the saved build as an ally.", delegate { SummonSaved("ally"); });
        Act(r, "Enemy", BtnKind.Enemy, null, "Summon the saved build as an enemy.", delegate { SummonSaved("enemy"); });
        Act(r, "Independent", BtnKind.Indep, null, "Summon the saved build as independent.", delegate { SummonSaved("indep"); });
        Act(r, "Open builder", BtnKind.Secondary, Ic.Builder, "Open the custom NPC builder (weapons, armor, spells, stats, name, face and body).", delegate { OpenBuilder(); });
        Act(r, "Delete saved", BtnKind.Danger, null, "Delete the selected saved build from custom_npc.json.", delegate { DeleteSaved(); });

        cnSearch.TextChanged += delegate { RefreshCnMain(); };
        search.TextChanged += delegate { RefreshCombo(); };
        combo.SelectedIndexChanged += delegate { if (!fillingCombo) RefreshVariants(); };
    }

    // ------------------------------------------------------------------ page: Batch
    void BuildPageBatch()
    {
        Stack c = pages[1].Content;
        Card cb = kit.AddCard(c, "Batch squad", "Queue several summons at once, one per line.", Ic.Batch);
        FlowRow r = kit.Row(cb);
        kit.Note(r, "Format:   side: name   [xCOPIES]   [*HP multiplier]        ally: Blaidd x2      enemy: Malenia *3      indep: c4760:47600000        # starts a comment");
        r = kit.Row(cb);
        batch = kit.Memo(r, "# example squad\r\nally: Blaidd\r\nenemy: Maliketh\r\nindep: Morgott", 300);
        r = kit.Row(cb);
        Act(r, "Summon batch", BtnKind.Primary, Ic.Summon, "Summon every line of the box above.", delegate { DoBatch(); });
        Act(r, "Save squad...", BtnKind.Secondary, Ic.Save, "Save the lines to a text file.", delegate { SaveSquad(); });
        Act(r, "Load squad...", BtnKind.Secondary, Ic.Folder, "Load lines from a text file.", delegate { LoadSquad(); });
        Act(r, "Clear box", BtnKind.Ghost, null, null, delegate { batch.Text = ""; });
    }

    // ------------------------------------------------------------------ page: Manage
    void BuildPageManage()
    {
        Stack c = pages[2].Content;
        Grid2 grid = new Grid2();
        c.Controls.Add(grid);

        Card cs = kit.AddCard(grid, "Selected character", "Pick a row in the table below first.", Ic.Manage, 0);
        FlowRow r = kit.Row(cs);
        kit.Caption(r, "Side");
        Act(r, "Ally", BtnKind.Ally, null, null, delegate { SelMode("ally"); });
        Act(r, "Enemy", BtnKind.Enemy, null, null, delegate { SelMode("enemy"); });
        Act(r, "Independent", BtnKind.Indep, null, null, delegate { SelMode("indep"); });
        r = kit.Row(cs);
        Act(r, "Heal", BtnKind.Secondary, Ic.Heal, null, delegate { SelHeal(); });
        Act(r, "Revive", BtnKind.Secondary, Ic.Revive, "Respawn the selected character where it fell.", delegate { SelRevive(); });
        Act(r, "Bring to me", BtnKind.Secondary, Ic.Bring, null, delegate { SelBring(); });
        Act(r, "Toggle invincible", BtnKind.Secondary, null, null, delegate { SelGod(); });
        Act(r, "Kill", BtnKind.Danger, Ic.Kill, null, delegate { SelKill(); });
        r = kit.Row(cs);
        selHp = kit.Field(r, "HP multiplier", "2", 100, null);
        Act(r, "Set HP", BtnKind.Secondary, null, "Set the maximum HP of the selected character to this multiple of its base HP.", delegate { SelSetHp(); });
        selTeam = kit.Field(r, "Team ID", "", 90, "auto", "Blank = back to the team of its side.");
        Act(r, "Set team", BtnKind.Secondary, null, null, delegate { SelSetTeam(); });
        r = kit.Row(cs);
        animPick = kit.Combo(r, "Saved animations", 270, "Open the list to pick one of this character's animations (sorted by id): it fills the id and name boxes. Animations that were only seen are marked.");
        animPick.DropDown += delegate { FillAnimPick(); };
        animPick.SelectedIndexChanged += delegate { PickAnim(); };
        animId = kit.Field(r, "Animation ID or name", "", 150, null, "An animation id (20010, a000_020010) or the name you saved for it.");
        Act(r, "Play on selected", BtnKind.Secondary, null, null, delegate { SelPlay(); });
        Act(r, "Release anim", BtnKind.Secondary, null, null, delegate { SelRelease(); });
        Act(r, "Anim log", BtnKind.Ghost, null, "Shows every animation id the summons played (to find the ids of a stuck spawn).",
            delegate { ShowText(this, "ERedits - animations seen", eng != null ? eng.AnimReport() : "No summons yet."); });
        r = kit.Row(cs);
        animName = kit.Field(r, "Name", "", 170, "e.g. Spawn, Thrust", "A name for the animation id above. It is kept in npc.json, so you can play it by name later.");
        Act(r, "Save anim", BtnKind.Secondary, null, "Keeps the id (and name) in this character's entry in npc.json.", delegate { SelSaveAnim(); });
        Act(r, "Save seen anims", BtnKind.Secondary, null, "Keeps every animation this character played so far in its entry in npc.json (unnamed; name them afterwards).", delegate { SelSaveSeen(); });
        Act(r, "Saved anims", BtnKind.Ghost, null, "Lists what npc.json holds for the selected character.", delegate { SelShowSaved(); });
        Act(r, "Lock / unlock saving", BtnKind.Ghost, null, "Sets \"locked\" in this character's anim object in npc.json. While it is locked nothing is added or renamed there (also by Record animations).", delegate { SelToggleLock(); });

        Card ce = kit.AddCard(grid, "Everyone and the list", "Actions for all summoned characters.", Ic.Batch, 1);
        r = kit.Row(ce);
        kit.Caption(r, "Everyone");
        Act(r, "Heal all", BtnKind.Secondary, Ic.Heal, null, delegate { AllHeal(); });
        Act(r, "Revive all", BtnKind.Secondary, Ic.Revive, null, delegate { AllRevive(); });
        Act(r, "Bring all to me", BtnKind.Secondary, Ic.Bring, null, delegate { AllBring(); });
        Act(r, "Provoke", BtnKind.Secondary, null, "Puts opposing summons point-blank next to each other for a few seconds.", delegate { AllProvoke(); });
        Act(r, "Release all", BtnKind.Secondary, null, "Gives every character its own team back and empties the list.", delegate { AllRelease(); });
        Act(r, "Kill all", BtnKind.Danger, Ic.Kill, null, delegate { AllKill(); });
        r = kit.Row(ce);
        kit.Caption(r, "List");
        Act(r, "Remove selected", BtnKind.Secondary, Ic.Remove, "Takes the character off the list; it stays in the world with its own team.", delegate { RemoveSel(); });
        Act(r, "Clear fallen", BtnKind.Secondary, null, null, delegate { RemoveDead(); });
        Act(r, "Kill and clear all", BtnKind.Danger, null, "Kills everyone, empties the list and cancels pending summons.", delegate { KillClear(); });

        Card cbh = kit.AddCard(grid, "Behaviour", "How summons act while they are out.", Ic.Check, 0);
        r = kit.Row(cbh);
        autoRev = kit.Check(r, "Auto-revive fallen allies after", false, "Allies that fall are respawned where they fell after this many seconds.");
        autoRevSec = kit.Field(r, "", "5", 56, null);
        kit.Caption(r, "s");
        r = kit.Row(cbh);
        phase = kit.Check(r, "Chain the next phases (phase2, phase3 ...) from npc.json when a boss falls", true, null);
        r = kit.Row(cbh);
        ignore = kit.Check(r, "Independents ignore me (experimental: clears their target when it is me)", false, null);
        r = kit.Row(cbh);
        finish = kit.Check(r, "Finish bosses held at 1 HP (their phase script never runs here)", true,
            "Many bosses are kept at 1 HP, unkillable, until a phase script in their arena runs. Summoned elsewhere that never happens, so after 2 seconds at 1 HP the boss is finished and its next phase (npc.json) starts.");

        r = kit.Row(cbh);
        recAnim = kit.Check(r, "Record animations in npc.json while summons fight", false,
            "Every animation a summon plays is added to its entry in npc.json (\"anim\" > \"saved\", with an empty name you can fill in). Phases and companions keep their own lists. Off = nothing is written unless you press Save seen anims.");

        Card ct = kit.AddCard(grid, "Teams", "Team numbers the sides are put on.", Ic.Info, 1);
        r = kit.Row(ct);
        allyTeam = kit.Field(r, "Ally team", "47", 90, null);
        enemyTeam = kit.Field(r, "Enemy team", "", 110, "own", null);
        indepTeam = kit.Field(r, "Independent team", "29", 130, null);
        kit.Note(r, "Enemy team: blank = the character's own team (friendly NPCs become team 6).");

        Card cf = kit.AddCard(grid, "Files", "Where the character list comes from.", Ic.Folder);
        r = kit.Row(cf);
        path = kit.Field(r, "npc.json (optional)", "", 520, "path to npc.json", "Characters you can summon by name. Found automatically when it sits next to ERedits.exe or in the data folder.");
        Act(r, "Browse...", BtnKind.Secondary, Ic.Folder, null, delegate { BrowseNpc(); });
        Act(r, "Reload", BtnKind.Secondary, Ic.Reload, null, delegate { ReloadNpc(false); });
        r = kit.Row(cf);
        loadLbl = kit.Note(r, "");
    }

    // ------------------------------------------------------------------ page: Stats
    void BuildPageStats()
    {
        statsUi.GetEng = delegate { return eng; };
        statsUi.GetSel = delegate
        {
            int i = GetSel();
            return (eng != null && i >= 0 && i < eng.Summons.Count) ? eng.Summons[i] : null;
        };
        statsUi.Status = delegate (string m, string k) { SetStatus(m, k); };
        statsUi.Changed = delegate { UpdateStatsSummary(); };

        Stack c = pages[3].Content;
        Card cs = kit.AddCard(c, "Summon stats", "HP, attack power, defense, negations, poise, stance, resistances, body parts, scaling.", Ic.Stats);
        FlowRow r = kit.Row(cs);
        kit.Note(r, "Every stat is optional: only the ones you tick in the editor are changed, the rest keep the game's own values.");
        r = kit.Row(cs);
        Act(r, "Open stats editor", BtnKind.Primary, Ic.Stats,
            "One page per group: Health, Attack power, Defense, Damage negation, Poise and stance, Status resistance, Body parts, Scaling.",
            delegate { statsUi.OpenEditor(); });
        statsUse = kit.Check(r, "Use these stats for new summons", false,
            "Every summon you queue from now on (character list, saved custom NPCs, batch) gets the stats of the editor.");
        statsUse.CheckedChanged += delegate { statsUi.UseForNew = statsUse.Checked; };

        Card cl = kit.AddCard(c, "Live characters", "Work with a summon that is already out.", Ic.Manage);
        r = kit.Row(cl);
        Act(r, "Read from selected summon", BtnKind.Secondary, null, "Fill the editor with what the character selected in the list has right now.", delegate { statsUi.ReadFromSelected(); });
        Act(r, "Apply to selected summon", BtnKind.Secondary, null,
            "Give the stats of the editor to the character selected in the list (live stats at once; param stats are shared with every summon of the same NPC).",
            delegate { statsUi.ApplyToSelected(); });
        Act(r, "Restore game rows", BtnKind.Ghost, Ic.Reload, "Put every borrowed / edited game param row back to its original values.", delegate { statsUi.RestoreRows(); });

        Card cd = kit.AddCard(c, "In the editor now", null, Ic.Info);
        r = kit.Row(cd);
        statsSummary = kit.Note(r, "");
        statsSummary.Tone = Theme.TextDim;
        statsSummary.NoteFont = Theme.Body;
        UpdateStatsSummary();
    }

    void UpdateStatsSummary()
    {
        if (statsSummary != null) statsSummary.Text = StatLib.Describe(statsUi.Working);
    }

    // ------------------------------------------------------------------ summons table
    void BuildListArea()
    {
        split = new HSplit();
        split.Value = Theme.S(320);
        split.Moved += delegate { Relayout(); };
        Controls.Add(split);
        tip.SetToolTip(split, "Drag to resize the table.");

        listPanel = new BufPanel();
        listPanel.BackColor = Theme.Surface;
        Controls.Add(listPanel);
        listPanel.Paint += delegate (object s, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border)) e.Graphics.DrawLine(p, 0, Theme.S(52) - 1, listPanel.Width, Theme.S(52) - 1);
        };

        listTitle = new Label();
        listTitle.Text = "Summoned characters"; listTitle.Font = Theme.H2; listTitle.ForeColor = Theme.Text;
        listTitle.AutoSize = true; listTitle.UseMnemonic = false;
        listPanel.Controls.Add(listTitle);
        listPill = new Pill();
        listPanel.Controls.Add(listPill);
        listPill.SetText("0", Theme.TextDim);

        MakeTool("Heal", Ic.Heal, BtnKind.Ghost, "Heal the selected character.", delegate { SelHeal(); });
        MakeTool("Revive", Ic.Revive, BtnKind.Ghost, "Respawn the selected character where it fell.", delegate { SelRevive(); });
        MakeTool("Bring", Ic.Bring, BtnKind.Ghost, "Move the selected character next to you.", delegate { SelBring(); });
        MakeTool("Kill", Ic.Kill, BtnKind.Danger, "Kill the selected character.", delegate { SelKill(); });
        MakeTool("Remove", Ic.Remove, BtnKind.Ghost, "Take the selected character off the list (it stays in the world).   Del", delegate { RemoveSel(); });

        lv = new UiListView();
        lv.RowHeight = Theme.S(38);
        lv.SelectedIndexChanged += delegate { if (lv.SelectedIndices.Count > 0) selIdx = lv.SelectedIndices[0]; };
        lv.KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.Delete) { RemoveSel(); e.Handled = true; } };
        foreach (string c in new string[] { "#", "Character", "Mode", "HP", "Team (now / orig)", "Dist", "State", "Anim" })
        {
            ColumnHeader h = new ColumnHeader();
            h.Text = c; h.Width = 80;
            lv.Columns.Add(h);
            cols.Add(h);
        }
        lv.Painter = PaintCell;
        listPanel.Controls.Add(lv);

        empty = new EmptyState();
        listPanel.Controls.Add(empty);
        empty.BringToFront();

        rowMenu = new ContextMenuStrip();
        rowMenu.Renderer = new DarkRenderer();
        rowMenu.BackColor = Theme.Raised; rowMenu.ForeColor = Theme.Text; rowMenu.Font = Theme.Body;
        rowMenu.ShowImageMargin = false;
        rowMenu.Items.Add("Heal", null, delegate { SelHeal(); });
        rowMenu.Items.Add("Revive", null, delegate { SelRevive(); });
        rowMenu.Items.Add("Bring to me", null, delegate { SelBring(); });
        rowMenu.Items.Add("Toggle invincible", null, delegate { SelGod(); });
        rowMenu.Items.Add("Kill", null, delegate { SelKill(); });
        rowMenu.Items.Add(new ToolStripSeparator());
        rowMenu.Items.Add("Make ally", null, delegate { SelMode("ally"); });
        rowMenu.Items.Add("Make enemy", null, delegate { SelMode("enemy"); });
        rowMenu.Items.Add("Make independent", null, delegate { SelMode("indep"); });
        rowMenu.Items.Add(new ToolStripSeparator());
        rowMenu.Items.Add("Remove from list", null, delegate { RemoveSel(); });
        lv.ContextMenuStrip = rowMenu;
    }

    void MakeTool(string text, Ic icon, BtnKind kind, string tipText, Action act)
    {
        UiButton b = new UiButton();
        b.Text = text; b.Icon = icon; b.Kind = kind;
        b.Size = new Size(Theme.TextWidth(text, Theme.Body) + Theme.S(46), Theme.S(30));
        b.Click += delegate { act(); };
        tip.SetToolTip(b, tipText);
        listPanel.Controls.Add(b);
        listTools.Add(b);
    }

    bool PaintCell(Graphics g, Rectangle r, ListViewItem it, int col, bool sel, bool hot)
    {
        RowTag t = it.Tag as RowTag;
        if (t == null) return false;
        TextFormatFlags fl = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        Rectangle tr = new Rectangle(r.X + Theme.S(12), r.Y, Math.Max(4, r.Width - Theme.S(16)), r.Height - 1);
        if (col == 1)
        {
            TextRenderer.DrawText(g, it.SubItems[1].Text, Theme.Semi, tr, t.Alive || t.Pending ? Theme.Text : Theme.TextDim, fl);
            return true;
        }
        if (col == 2)
        {
            int d = Theme.S(8);
            using (SolidBrush b = new SolidBrush(Theme.SideColor(t.Mode))) g.FillEllipse(b, r.X + Theme.S(12), r.Y + (r.Height - d) / 2f, d, d);
            TextRenderer.DrawText(g, it.SubItems[2].Text, Theme.Body, new Rectangle(tr.X + Theme.S(16), tr.Y, Math.Max(4, tr.Width - Theme.S(16)), tr.Height), Theme.Text, fl);
            return true;
        }
        if (col == 3)
        {
            string txt = it.SubItems[3].Text;
            if (t.HpRatio < 0)
            {
                TextRenderer.DrawText(g, txt, Theme.Body, tr, Theme.TextMute, fl);
                return true;
            }
            TextRenderer.DrawText(g, txt, Theme.Body, new Rectangle(tr.X, tr.Y - Theme.S(4), tr.Width, tr.Height), Theme.Text, fl);
            int bw = Math.Max(10, r.Width - Theme.S(28));
            int by = r.Bottom - Theme.S(11);
            Theme.FillRound(g, Theme.Border, new RectangleF(r.X + Theme.S(12), by, bw, Theme.S(3)), Theme.Sf(1.5f));
            double q = Math.Max(0, Math.Min(1, t.HpRatio));
            Color hc = q > 0.5 ? Theme.Good : (q > 0.25 ? Theme.Warn : Theme.Bad);
            if (q > 0) Theme.FillRound(g, hc, new RectangleF(r.X + Theme.S(12), by, (float)(bw * q), Theme.S(3)), Theme.Sf(1.5f));
            return true;
        }
        if (col == 6)
        {
            Color sc = t.Alive ? Theme.Good : (t.Pending ? Theme.Warn : Theme.Bad);
            int d = Theme.S(7);
            using (SolidBrush b = new SolidBrush(sc)) g.FillEllipse(b, r.X + Theme.S(12), r.Y + (r.Height - d) / 2f, d, d);
            TextRenderer.DrawText(g, it.SubItems[6].Text, Theme.Body, new Rectangle(tr.X + Theme.S(15), tr.Y, Math.Max(4, tr.Width - Theme.S(15)), tr.Height), sc, fl);
            return true;
        }
        return false;
    }

    void BuildStatusBar()
    {
        statusBar = new BufPanel();
        statusBar.BackColor = Theme.Sidebar;
        Controls.Add(statusBar);
        statusBar.Paint += delegate (object s, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border)) e.Graphics.DrawLine(p, 0, 0, statusBar.Width, 0);
        };
        statusDot = new StatusDot();
        statusDot.BackColor = Theme.TextMute;
        statusBar.Controls.Add(statusDot);
        statusLbl = new Label();
        statusLbl.AutoSize = false; statusLbl.AutoEllipsis = true; statusLbl.UseMnemonic = false;
        statusLbl.Font = Theme.Body; statusLbl.ForeColor = Theme.TextDim; statusLbl.TextAlign = ContentAlignment.MiddleLeft;
        statusBar.Controls.Add(statusLbl);
        busy = new Spinner();
        statusBar.Controls.Add(busy);
        verLbl = new Label();
        verLbl.AutoSize = false; verLbl.Font = Theme.Caption; verLbl.ForeColor = Theme.TextMute; verLbl.TextAlign = ContentAlignment.MiddleRight;
        verLbl.Text = "v" + VERSION;
        statusBar.Controls.Add(verLbl);
    }

    // ------------------------------------------------------------------ layout
    void ShowTab(int n)
    {
        string[] t = new string[] { "Summon", "Batch squad", "Manage and options", "Stats" };
        string[] s = new string[]
        {
            "Bring any character into the world as an ally, an enemy or an independent.",
            "Queue several summons at once from a few lines of text.",
            "Control the characters you summoned and tune how they behave.",
            "Optional stat overrides for new summons and for ones that are already out."
        };
        curTab = n;
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Visible = i == n;
            nav[i].Selected = i == n;
        }
        bool toolPage = n >= BASE;
        if (split != null) split.Visible = !toolPage;
        if (listPanel != null) listPanel.Visible = !toolPage;
        if (toolPage) header.SetText(tools[n - BASE].Title, tools[n - BASE].Subtitle);
        else header.SetText(t[n], s[n]);
        Relayout();
        pages[n].Focus();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if ((keyData & Keys.Control) == Keys.Control)
        {
            Keys k = keyData & ~Keys.Control;
            if (k >= Keys.D1 && k <= Keys.D9 && (k - Keys.D1) < pages.Count) { ShowTab(k - Keys.D1); return true; }
            if (k == Keys.B) { OpenBuilder(); return true; }
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    void Relayout()
    {
        if (sidebar == null || statusBar == null || lv == null) return;
        int W = ClientSize.Width, H = ClientSize.Height;
        bool compact = W < Theme.S(1040);
        int sbW = compact ? Theme.S(68) : Theme.S(236);
        sidebar.SetBounds(0, 0, sbW, H);

        int y = Theme.S(78);
        int connTop = compact ? H - Theme.S(54) : H - Theme.S(104);
        int count = BASE + 1 + tools.Count;
        int extra = Theme.S(16) + (tools.Count > 0 ? Theme.S(16) + Theme.S(22) : 0);
        int avail = connTop - Theme.S(8) - y - extra;
        int step = Math.Max(Theme.S(28), Math.Min(Theme.S(42), avail / count));
        int ih = Math.Max(Theme.S(26), step - Theme.S(2));
        for (int i = 0; i < BASE; i++) { nav[i].Compact = compact; nav[i].SetBounds(0, y, sbW, ih); y += step; }
        y += Theme.S(8);
        navDivY = y;
        y += Theme.S(8);
        navBuilder.Compact = compact;
        navBuilder.SetBounds(0, y, sbW, ih);
        y += step;
        navDiv2Y = 0;
        if (tools.Count > 0)
        {
            y += Theme.S(8);
            navDiv2Y = y;
            y += Theme.S(8) + Theme.S(22);
            for (int i = BASE; i < nav.Count; i++) { nav[i].Compact = compact; nav[i].SetBounds(0, y, sbW, ih); y += step; }
        }
        if (compact)
        {
            connCard.SetBounds(Theme.S(10), H - Theme.S(54), sbW - Theme.S(20), Theme.S(40));
            dot.SetBounds((connCard.Width - Theme.S(14)) / 2, Theme.S(13), Theme.S(14), Theme.S(14));
            chip.Visible = false; qLbl.Visible = false;
        }
        else
        {
            connCard.SetBounds(Theme.S(12), H - Theme.S(104), sbW - Theme.S(24), Theme.S(90));
            dot.SetBounds(Theme.S(12), Theme.S(15), Theme.S(14), Theme.S(14));
            chip.SetBounds(Theme.S(32), Theme.S(11), connCard.Width - Theme.S(42), Theme.S(22));
            qLbl.SetBounds(Theme.S(14), Theme.S(40), connCard.Width - Theme.S(26), Theme.S(40));
            chip.Visible = true; qLbl.Visible = true;
        }
        sidebar.Invalidate();

        int rx = sbW, rw = W - sbW;
        int sbarH = Theme.S(32);
        int bodyH = H - sbarH;
        int headH = Theme.S(74);
        statusBar.SetBounds(rx, bodyH, rw, sbarH);
        statusDot.SetBounds(Theme.S(18), (sbarH - Theme.S(12)) / 2, Theme.S(12), Theme.S(12));
        verLbl.SetBounds(rw - Theme.S(60), 0, Theme.S(48), sbarH);
        busy.SetBounds(rw - Theme.S(60) - Theme.S(26), (sbarH - busy.Height) / 2, busy.Width, busy.Height);
        statusLbl.SetBounds(Theme.S(38), 0, Math.Max(40, rw - Theme.S(38) - Theme.S(100)), sbarH);

        int minList = Theme.S(170), minPage = Theme.S(200);
        int listH = Math.Max(minList, Math.Min(split.Value, bodyH - headH - minPage));
        split.Value = listH;
        header.SetBounds(rx, 0, rw, headH);
        if (curTab >= BASE) pageHost.SetBounds(rx, headH, rw, Math.Max(10, bodyH - headH));       // tool tabs use the whole height
        else pageHost.SetBounds(rx, headH, rw, Math.Max(10, bodyH - listH - split.Height - headH));
        for (int i = 0; i < pages.Count; i++) pages[i].SetBounds(0, 0, pageHost.Width, pageHost.Height);
        split.SetBounds(rx, bodyH - listH - split.Height, rw, split.Height);
        listPanel.SetBounds(rx, bodyH - listH, rw, listH);

        int lhH = Theme.S(52);
        listTitle.Location = new Point(Theme.S(24), (lhH - listTitle.Height) / 2);
        listPill.Location = new Point(listTitle.Right + Theme.S(10), (lhH - listPill.Height) / 2);
        int bx = rw - Theme.S(16);
        for (int i = listTools.Count - 1; i >= 0; i--)
        {
            UiButton b = listTools[i];
            bx -= b.Width;
            b.Location = new Point(bx, (lhH - b.Height) / 2);
            bx -= Theme.S(4);
            b.Visible = bx > listPill.Right;
        }
        lv.SetBounds(0, lhH, rw, Math.Max(20, listH - lhH));
        empty.SetBounds(0, lhH, rw, Math.Max(20, listH - lhH));
        int usable = Math.Max(200, lv.Width - SystemInformation.VerticalScrollBarWidth - Theme.S(2));
        for (int i = 0; i < cols.Count; i++) cols[i].Width = (int)Math.Floor(usable * COL_FRAC[i]);
    }

    // ------------------------------------------------------------------ live state
    void RefreshChip()
    {
        string txt; Color col;
        string emptyTitle, emptyHint; bool emptyBusy;
        if (game == null)
        {
            txt = "Game: start Elden Ring"; col = Theme.Bad;
            emptyTitle = "Waiting for Elden Ring"; emptyHint = "Start the game offline (EasyAntiCheat off). ERedits connects by itself and shows the state in the sidebar."; emptyBusy = true;
        }
        else if (eng == null)
        {
            txt = "Game: attaching..."; col = Theme.Warn;
            emptyTitle = "Connecting to the game"; emptyHint = "Scanning the game's memory for the structures ERedits needs."; emptyBusy = true;
        }
        else if ((eng.W.WorldChrMan == 0 || eng.W.PlayerChr == 0) && eng.W.RecentlyInWorld)
        {
            // a teleport, a grace or a loading screen: the connection is kept and comes back by itself (nothing is re-attached)
            txt = "Game: loading - reconnects by itself"; col = Theme.Warn;
            emptyTitle = "Loading the area"; emptyHint = "The game is loading (teleport, grace or loading screen). ERedits stays connected and carries on as soon as your character is back."; emptyBusy = true;
            notInWorldSince = DateTime.MinValue;
        }
        else if (eng.W.WorldChrMan == 0 || eng.W.PlayerChr == 0)
        {
            txt = "Game: not in the world yet"; col = Theme.Warn;
            emptyTitle = "Load into the game world"; emptyHint = "ERedits is attached. Load a save and walk around: the summon and tool controls work as soon as your character is in the world."; emptyBusy = true;
            if (notInWorldSince == DateTime.MinValue) notInWorldSince = DateTime.UtcNow;
            else if ((DateTime.UtcNow - notInWorldSince).TotalSeconds > 8 && !repicking && !eng.W.EverInWorld) RepickProcess();   // never leave a game that has been in the world
            eng.W.StartDiscovery();
            string dg = eng.W.Diag();
            if (dg != lastWorldDiag)
            {
                lastWorldDiag = dg;
                string rp = Path.Combine(Settings.AppDir(), "ERedits_debug.txt");
                eng.W.WriteReport(rp, lastSigReport);
                SetStatus("Not in the world yet: " + dg + "   (details: ERedits_debug.txt)", "info");
            }
        }
        else
        {
            txt = "Game: in the world - ready"; col = Theme.Good;
            emptyTitle = "No summons yet"; emptyHint = "Pick a character on the Summon page and press Summon ally, enemy or independent."; emptyBusy = false;
            notInWorldSince = DateTime.MinValue;
            if (!hookTried)                                   // the table has its lock-on hook on by default
            {
                hookTried = true;
                try { hook.Install(); } catch (Exception) { }
            }
        }
        chip.Text = txt;
        dot.BackColor = col;
        empty.SetState(emptyTitle, emptyHint, emptyBusy);
        int up = 0, total = 0, queue = 0;
        if (eng != null)
        {
            total = eng.Summons.Count; queue = eng.QueueLength;
            foreach (Fighter f in eng.Summons) if (eng.Alive(f)) up++;
        }
        qLbl.Text = string.Format("Summons {0} ({1} alive)\r\nQueue {2}", total, up, queue);
        busy.Active = attaching || (eng != null && queue > 0);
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
        int n = 0, alive = 0;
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
                RowTag tag = new RowTag();
                tag.Mode = f.Mode; tag.God = f.God; tag.Pending = f.Pending;
                if (isChr && e.W.Hp(f.Chr, out h, out m))
                {
                    hpText = h + " / " + m;
                    if (m > 0) tag.HpRatio = (double)h / m;
                }
                it.SubItems.Add(e.SummonLabel(f));
                it.SubItems.Add(Catalog.ModeName(f.Mode));
                it.SubItems.Add(hpText);
                int? tnow = isChr ? e.W.Team(f.Chr) : null;
                it.SubItems.Add(isChr ? (tnow.HasValue ? tnow.Value.ToString() : "nil") + " / " + f.Orig : "-");
                double? d = isChr ? e.DistToPlayer(f) : null;
                it.SubItems.Add(d.HasValue ? d.Value.ToString("F1", CultureInfo.InvariantCulture) : "-");
                bool isAlive = e.Alive(f);
                tag.Alive = isAlive;
                if (isAlive) alive++;
                it.SubItems.Add(isAlive ? "alive" + (f.God ? "  (invincible)" : "") : (f.Pending ? "respawning..." : "dead / unloaded"));
                int? an = isChr ? e.AnimCur(f.Chr) : null;
                it.SubItems.Add(isChr ? (an.HasValue ? an.Value.ToString() : "-") : "-");
                it.Tag = tag;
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
        empty.Visible = n == 0;
        listPill.SetText(n == 0 ? "0" : n + "  -  " + alive + " alive", n == 0 ? Theme.TextDim : Theme.Accent);
        if (listPill.Parent != null) listPill.Left = listTitle.Right + Theme.S(10);
    }

    bool NeedEngine()
    {
        if (eng != null) return true;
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
    /// <summary>The npc.json that animations are written to: the one in the box, else the first one found, else data\npc.json next to the exe.</summary>
    string AnimFilePath()
    {
        string typed = path != null ? path.Text.Trim() : "";
        if (typed != "") return typed;
        foreach (string p in CandidatePaths()) if (File.Exists(p)) return p;
        return Path.Combine(Settings.AppDir(), "data", "npc.json");
    }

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
        loadLbl.Tone = kind == "bad" ? Theme.Bad : (kind == "good" ? Theme.Good : Theme.TextMute);
    }

    bool ReloadNpc(bool silent)
    {
        string typed = path.Text.Trim();
        List<string> list = typed != "" ? new List<string> { typed } : CandidatePaths();
        foreach (string p in list)
        {
            if (!File.Exists(p)) continue;
            int skipped, noChr; string error;
            Npcs.LoadBlocked(new List<string> { Path.GetDirectoryName(Path.GetFullPath(p)), Settings.AppDir(), Path.Combine(Settings.AppDir(), "data") });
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
        SetStatus(string.Format("Summoning {0} x {1} as {2}{3}...{4}", Math.Max(1, Math.Min(Engine.MAX_COPIES, cnt)), t.Name,
            Catalog.ModeName(mode), o.Team.HasValue ? " on team " + eng.ClampTeam(o.Team.Value) : "",
            cnt > Engine.MAX_COPIES ? "  (one request is capped at " + Engine.MAX_COPIES + " copies; press Summon again for more)" : ""), null);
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

    void OpenBuilder()
    {
        if (builder != null && !builder.IsDisposed) { builder.Show(); builder.BringToFront(); return; }
        try
        {
            builder = new BuilderForm(this, cn);
            builder.Show(this);
        }
        catch (Exception e)
        {
            builder = null;
            ShowText(this, "Custom NPC builder error", e.ToString());
        }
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
        string typedAnim = animId.Text.Trim();
        int? id = typedAnim == "" ? null : (eng.IdFromName(f, typedAnim) ?? Npcs.AnimId(typedAnim));
        if (!id.HasValue) { SetStatus(typedAnim == "" ? "Type an animation id or a saved name first." : "\"" + typedAnim + "\" is not an animation id or a saved name of this character.", "bad"); return; }
        if (!eng.Alive(f)) { SetStatus("Not alive.", "bad"); return; }
        if (eng.PlayOn(f, id.Value)) SetStatus(string.Format("Playing animation {0} on {1}.", id.Value, eng.SummonLabel(f)), "good");
        else SetStatus("Could not reach that character's animation module.", "bad");
    }

    void FillAnimPick()
    {
        if (fillingPick) return;
        fillingPick = true;
        try
        {
            int i = GetSel();
            Fighter f = (eng != null && i >= 0 && i < eng.Summons.Count) ? eng.Summons[i] : null;
            pickItems.Clear();
            animPick.BeginUpdate();
            animPick.Items.Clear();
            if (f != null) pickItems.AddRange(eng.AnimChoices(f));
            foreach (KeyValuePair<int, string> kv in pickItems)
                animPick.Items.Add(kv.Key + "   " + (kv.Value == null ? "(seen, not saved)" : (kv.Value == "" ? "(no name)" : kv.Value)));
            if (pickItems.Count == 0) animPick.Items.Add(f == null ? "(pick a character in the list first)" : "(no animations saved or seen yet)");
            animPick.EndUpdate();
        }
        finally { fillingPick = false; }
    }

    void PickAnim()
    {
        if (fillingPick) return;
        int k = animPick.SelectedIndex;
        if (k < 0 || k >= pickItems.Count) return;
        animId.Text = pickItems[k].Key.ToString();
        animName.Text = pickItems[k].Value ?? "";
    }

    void SelToggleLock()
    {
        Fighter f = Selected(); if (f == null) return;
        string msg = eng.ToggleLock(f);
        SetStatus(msg, msg.IndexOf("LOCKED", StringComparison.Ordinal) >= 0 || msg.IndexOf("unlocked", StringComparison.Ordinal) >= 0 ? "good" : "bad");
    }

    void SelSaveAnim()
    {
        Fighter f = Selected(); if (f == null) return;
        string typedAnim = animId.Text.Trim();
        int? id = typedAnim == "" ? null : (eng.IdFromName(f, typedAnim) ?? Npcs.AnimId(typedAnim));
        if (!id.HasValue) { SetStatus("Type the animation id first (and the name if you want one).", "bad"); return; }
        string nm = animName.Text.Trim();
        string msg = eng.SaveOne(f, id.Value, nm);
        SetStatus(msg, msg.IndexOf("saved to", StringComparison.Ordinal) >= 0 || msg.StartsWith("Nothing new", StringComparison.Ordinal) ? "good" : "bad");
    }

    void SelSaveSeen()
    {
        Fighter f = Selected(); if (f == null) return;
        string msg = eng.SaveSeen(f);
        SetStatus(msg, msg.IndexOf("saved to", StringComparison.Ordinal) >= 0 || msg.StartsWith("Nothing new", StringComparison.Ordinal) ? "good" : "bad");
    }

    void SelShowSaved()
    {
        Fighter f = Selected(); if (f == null) return;
        ShowText(this, "ERedits - saved animations", eng.SavedReport(f));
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
        o.Finish = finish.Checked;
        o.Ignore = ignore.Checked;
        o.RecordAnims = recAnim.Checked;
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
            if (gt != null)
                foreach (ToolPage tp in tools)
                {
                    try { tp.Tick(gt, uiTick); } catch (Exception) { }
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
        animStore.PathProvider = AnimFilePath;
        animStore.Say = delegate (string m, string k) { SetStatus(m, k); };
        eng.Store = animStore;
        eng.StatusCb = delegate (string m, string k) { SetStatus(m, k); };
        eng.ListCb = delegate { UpdateList(); };
        eng.StatsProvider = delegate { return statsUi.ForNew(); };
        cn.E = eng;
        gt = new GameTools(g, w, prm);
        foreach (ToolPage tp in tools)
        {
            try { tp.OnAttach(gt); } catch (Exception) { }
        }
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
        if (gt != null)
        {
            foreach (ToolPage tp in tools) { try { tp.OnDetach(); } catch (Exception) { } }
            gt.Dispose(); gt = null;
        }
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
        try { if (eng != null && eng.Store != null) eng.Store.Flush(); } catch (Exception) { }
        try { foreach (ToolPage tp in tools) tp.OnClose(); } catch (Exception) { }
        try { if (gt != null) gt.Dispose(); } catch (Exception) { }
        try { if (builder != null && !builder.IsDisposed) builder.Close(); } catch (Exception) { }
        try { if (eng != null) cn.RestoreAll(); } catch (Exception) { }
        try { if (eng != null) eng.Stats.RestoreAll(); } catch (Exception) { }
        try { if (statsUi.Form != null && !statsUi.Form.IsDisposed) statsUi.Form.Close(); } catch (Exception) { }
        try { if (hook != null) hook.Uninstall(); } catch (Exception) { }
        try { if (game != null) game.Dispose(); } catch (Exception) { }
    }
}
