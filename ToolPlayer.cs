using System.Globalization;

namespace ERNPCedits;

/// <summary>The "Player" tab: No Death, 1 HP, Max HP, Inf Stam, Inf FP, Inf Consum., Inf Poise, Rune Arc, One-Shot and the
/// Spawn Items / Edit Stats / Add 1M Runes / Set HP / Die buttons. The switches use the Hexinton table's own CHR_DBG_FLAGS bytes.</summary>
internal sealed class PlayerTool : ToolPage
{
    const float BigPoise = 9999f;
    const int RuneArcOffset = 0xFF;                  // PlayerGameData + 0xFF (the table's "Rune Arc [ON/OFF]")

    UiCheck chkNoDeath, chk1Hp, chkMaxHp, chkStam, chkFp, chkConsum, chkPoise, chkRuneArc, chkOneShot;
    TextBox hpBox;
    NoteLabel live;
    SpawnItemsForm spawnForm;
    EditStatsForm statsForm;
    bool syncing;
    readonly Dictionary<UiCheck, int> flagChecks = new Dictionary<UiCheck, int>();

    // Inf Poise remembers what it changed so unticking puts it back
    long poiseAddr;
    float poiseOrigMax;
    readonly object poiseLock = new object();

    public PlayerTool()
    {
        Name = "Player";
        Title = "Player";
        Subtitle = "Invincibility, unlimited resources, runes, items and stats for your own character.";
        Icon = Ic.Player;
    }

    public override SymDef[] Symbols
    {
        get
        {
            return new SymDef[] { GameTools.ChrDbgFlags, GameTools.GameDataMan, GameTools.MapItemMan, GameTools.ItemAddFn, GameTools.AddSoulFn, GameTools.UncapOff };
        }
    }

    // ------------------------------------------------------------------ build
    public override void Build(Stack content)
    {
        Kit kit = Host.Kit;

        Card cl = kit.AddCard(content, "Live", "What your character has right now (updates twice a second).", Ic.Info);
        FlowRow r = kit.Row(cl);
        live = kit.Note(r, "Start Elden Ring offline and load into the world.");
        live.Tone = Theme.TextDim;
        live.NoteFont = Theme.Body;

        Card cp = kit.AddCard(content, "Player", "Switches stay on until you untick them. They are read back from the game, so they always show the real state.", Ic.Player);
        r = kit.Row(cp);
        kit.Heading(r, "Survival");
        chkNoDeath = FlagCheck(r, "No Death", GameTools.FlagPlayerNoDead,
            "Your HP cannot drop to 0 (the table's PlayerNoDead flag).");
        chk1Hp = kit.Check(r, "1 HP", false,
            "Keeps your HP at 1 while ticked. Combine it with No Death to survive anything. Cannot be ticked together with Max HP.");
        chkMaxHp = kit.Check(r, "Max HP", false,
            "Refills your HP to the maximum as soon as it drops. Cannot be ticked together with 1 HP.");
        chk1Hp.CheckedChanged += delegate { if (syncing) return; if (chk1Hp.Checked) SetSilently(chkMaxHp, false); UpdateKeepers(); };
        chkMaxHp.CheckedChanged += delegate { if (syncing) return; if (chkMaxHp.Checked) SetSilently(chk1Hp, false); UpdateKeepers(); };

        r = kit.Row(cp);
        kit.Heading(r, "Unlimited");
        chkStam = FlagCheck(r, "Inf Stam", GameTools.FlagNoStamina, "Actions cost no stamina (the table's Unlimited Stamina).");
        chkFp = FlagCheck(r, "Inf FP", GameTools.FlagNoFp, "Spells and skills cost no FP (the table's Unlimited FP).");
        chkConsum = FlagCheck(r, "Inf Consum.", GameTools.FlagNoGoods, "Using a consumable does not use it up (the table's Unlimited Consumables).");
        chkPoise = kit.Check(r, "Inf Poise", false,
            "Holds your poise at a very high value so hits do not stagger you. Unticking puts your maximum poise back.");
        chkPoise.CheckedChanged += delegate { if (syncing) return; PoiseToggled(); };

        r = kit.Row(cp);
        kit.Heading(r, "Combat and runes");
        chkOneShot = FlagCheck(r, "One-Shot", GameTools.FlagExterminate, "Everything you hit dies in one hit (the table's One Hit Kill Everything).");
        chkRuneArc = kit.Check(r, "Rune Arc", false,
            "Switches the Rune Arc (great rune) effect on or off: the same byte the table's 'Rune Arc [ON/OFF]' changes.");
        chkRuneArc.CheckedChanged += delegate { if (syncing) return; RuneArcToggled(); };

        Card ca = kit.AddCard(content, "Actions", "One-off buttons.", Ic.Wrench);
        r = kit.Row(ca);
        Act(r, "Spawn Items", BtnKind.Primary, Ic.Plus, "Opens a window to put any weapon, armor, talisman, item, spell or Ash of War into your inventory.", OpenSpawn);
        Act(r, "Edit Stats", BtnKind.Secondary, Ic.Stats, "Opens a window to edit level, attributes, runes and more.", OpenStats);
        Act(r, "Add 1M Runes", BtnKind.Secondary, Ic.Plus, "Adds 1,000,000 runes (the table's Add Runes function).", AddMillion);
        r = kit.Row(ca);
        hpBox = kit.Field(r, "HP value", "1000", 120, "number", "The HP that Set HP gives you. A value above your maximum also raises the maximum.");
        Act(r, "Set HP", BtnKind.Secondary, null, "Sets your current HP to the value in the box.", SetHp);
        Act(r, "Die", BtnKind.Danger, Ic.Kill, "Kills your character (works even with No Death ticked).", DieNow);

        Card cd = kit.AddCard(content, "Diagnostics", "If something does not work, this shows what ERedits found in the game.", Ic.Info);
        r = kit.Row(cd);
        Act(r, "Show addresses", BtnKind.Ghost, Ic.Search, "Lists every game address ERedits found for the tools, and the ones it could not find.", ShowAddresses);
    }

    UiButton Act(FlowRow r, string text, BtnKind kind, Ic? icon, string tipText, Action action)
    {
        UiButton b = Host.Kit.Button(r, text, kind, 0, icon, tipText);
        b.Click += delegate { action(); };
        return b;
    }

    UiCheck FlagCheck(FlowRow r, string text, int flag, string tipText)
    {
        UiCheck c = Host.Kit.Check(r, text, false, tipText);
        flagChecks[c] = flag;
        c.CheckedChanged += delegate { if (syncing) return; FlagToggled(c, text, flag); };
        return c;
    }

    void SetSilently(UiCheck c, bool on)
    {
        bool old = syncing;
        syncing = true;
        try { if (c.Checked != on) c.Checked = on; }
        finally { syncing = old; }
    }

    // ------------------------------------------------------------------ switches
    void FlagToggled(UiCheck c, string text, int flag)
    {
        bool want = c.Checked;
        GameTools t = T;
        if (t == null) { SetSilently(c, !want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        if (!t.SetFlag(flag, want))
        {
            SetSilently(c, !want);
            Say(text + " could not be changed: the game's CHR_DBG_FLAGS were not found yet (wait a few seconds after attaching) or the write failed. 'Show addresses' on this tab says more.", "bad");
            return;
        }
        Say(text + (want ? " is ON." : " is off."), null);
    }

    void RuneArcToggled()
    {
        bool want = chkRuneArc.Checked;
        GameTools t = T;
        if (t == null) { SetSilently(chkRuneArc, !want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long pgd = t.PlayerGameData();
        if (pgd == 0 || !t.G.WriteU8(pgd + RuneArcOffset, (byte)(want ? 1 : 0)))
        {
            SetSilently(chkRuneArc, !want);
            Say("Rune Arc could not be changed: load into the game world first.", "bad");
            return;
        }
        Say("Rune Arc " + (want ? "ON." : "off."), null);
    }

    void PoiseToggled()
    {
        GameTools t = T;
        if (t == null) { SetSilently(chkPoise, false); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        if (chkPoise.Checked && t.PlayerChr == 0)
        {
            SetSilently(chkPoise, false);
            Say("Inf Poise needs your character in the world: load into the game first.", "bad");
            return;
        }
        UpdateKeepers();
        if (!chkPoise.Checked) RestorePoise(t);
        Say("Inf Poise " + (chkPoise.Checked ? "ON." : "off."), null);
    }

    /// <summary>Registers / removes the background loops that hold a value (1 HP, Max HP, Inf Poise) to match the ticks.</summary>
    void UpdateKeepers()
    {
        GameTools t = T;
        if (t == null) return;
        bool one = chk1Hp.Checked, max = chkMaxHp.Checked, poise = chkPoise.Checked;
        t.SetKeeper("player.1hp", one ? (Action)delegate { KeepOneHp(t); } : null);
        t.SetKeeper("player.maxhp", max ? (Action)delegate { KeepMaxHp(t); } : null);
        t.SetKeeper("player.poise", poise ? (Action)delegate { KeepPoise(t); } : null);
        if (one || max) Say((one ? "1 HP" : "Max HP") + " is ON.", null);
    }

    static void KeepOneHp(GameTools t)
    {
        long d = t.PlayerData();
        if (d == 0) return;
        int? hp = t.G.ReadI32(d + t.W.O.Hp);
        if (hp.HasValue && hp.Value > 1) t.G.WriteI32(d + t.W.O.Hp, 1);
    }

    static void KeepMaxHp(GameTools t)
    {
        long d = t.PlayerData();
        if (d == 0) return;
        int? hp = t.G.ReadI32(d + t.W.O.Hp), max = t.G.ReadI32(d + t.W.O.MaxHp);
        if (hp.HasValue && max.HasValue && hp.Value > 0 && hp.Value < max.Value) t.G.WriteI32(d + t.W.O.Hp, max.Value);
    }

    long PoiseModule(GameTools t)
    {
        long chr = t.W.PlayerChr;
        if (chr == 0) return 0;
        long mods = t.G.ReadPtr(chr + t.W.O.Modules);
        if (mods == 0) return 0;
        return t.G.ReadPtr(mods + t.W.O.SuperArmor);
    }

    void KeepPoise(GameTools t)
    {
        long sa = PoiseModule(t);
        if (sa == 0) return;
        float? max = t.G.ReadF32(sa + t.W.O.MaxPoise), cur = t.G.ReadF32(sa + t.W.O.Poise);
        if (max == null || cur == null) return;
        lock (poiseLock)
        {
            if (poiseAddr != sa)
            {
                poiseAddr = sa;
                poiseOrigMax = max.Value < BigPoise - 1f ? max.Value : 0f;     // 0 = we never saw the real value, nothing to restore
            }
            else if (max.Value < BigPoise - 1f && poiseOrigMax == 0f) poiseOrigMax = max.Value;
        }
        if (max.Value < BigPoise) t.G.WriteF32(sa + t.W.O.MaxPoise, BigPoise);
        if (cur.Value < BigPoise) t.G.WriteF32(sa + t.W.O.Poise, BigPoise);
    }

    void RestorePoise(GameTools t)
    {
        long sa; float orig;
        lock (poiseLock) { sa = poiseAddr; orig = poiseOrigMax; poiseAddr = 0; poiseOrigMax = 0f; }
        if (sa == 0 || orig <= 0f) return;
        if (sa != PoiseModule(t)) return;                    // another character / a reload: nothing of ours is left there
        t.G.WriteF32(sa + t.W.O.MaxPoise, orig);
        t.G.WriteF32(sa + t.W.O.Poise, orig);
    }

    // ------------------------------------------------------------------ buttons
    void OpenSpawn()
    {
        if (T == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        if (spawnForm != null && !spawnForm.IsDisposed) { spawnForm.Show(); spawnForm.BringToFront(); return; }
        spawnForm = new SpawnItemsForm(Host);
        spawnForm.Show(Host.Main);
    }

    void OpenStats()
    {
        if (T == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        if (statsForm != null && !statsForm.IsDisposed) { statsForm.Show(); statsForm.BringToFront(); statsForm.ReadFromGame(); return; }
        statsForm = new EditStatsForm(Host);
        statsForm.Show(Host.Main);
    }

    void AddMillion()
    {
        GameTools t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        string err = t.AddRunes(1000000);
        if (err != null) Say("Add 1M Runes failed: " + err, "bad");
        else Say("Added 1,000,000 runes.", "good");
    }

    void SetHp()
    {
        GameTools t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        double? v = MainForm.ParseNum(hpBox.Text);
        if (!v.HasValue || v.Value < 1 || v.Value > 99999999) { Say("Type the HP you want (a whole number from 1 up) in the HP value box.", "bad"); return; }
        long d = t.PlayerData();
        if (d == 0) { Say("Set HP needs your character in the world: load into the game first.", "bad"); return; }
        int want = (int)Math.Floor(v.Value);
        int? max = t.G.ReadI32(d + t.W.O.MaxHp);
        bool raised = false;
        if (max.HasValue && want > max.Value) { t.G.WriteI32(d + t.W.O.MaxHp, want); raised = true; }
        if (!t.G.WriteI32(d + t.W.O.Hp, want)) { Say("Set HP failed: the game did not accept the write.", "bad"); return; }
        Say("HP set to " + want.ToString("N0", CultureInfo.InvariantCulture) + (raised ? " (maximum HP raised to match)." : "."), "good");
    }

    void DieNow()
    {
        GameTools t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long d = t.PlayerData();
        if (d == 0) { Say("Die needs your character in the world: load into the game first.", "bad"); return; }
        bool wasNoDead = t.GetFlag(GameTools.FlagPlayerNoDead) == 1;
        if (wasNoDead) t.SetFlag(GameTools.FlagPlayerNoDead, false);
        t.G.WriteI32(d + t.W.O.Hp, 0);
        Say("Your character dies.", null);
        if (wasNoDead)                                       // put No Death back once the death has started
            Task.Run(delegate
            {
                Thread.Sleep(2500);
                try { t.SetFlag(GameTools.FlagPlayerNoDead, true); } catch (Exception) { }
            });
    }

    void ShowAddresses()
    {
        GameTools t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        Task.Run(delegate
        {
            string text;
            try
            {
                foreach (SymDef d in Symbols) t.Sym(d);
                text = t.AddressReport();
            }
            catch (Exception ex) { text = "Could not build the report: " + ex.Message; }
            try { Host.Main.BeginInvoke(new Action(delegate { MainForm.ShowText(Host.Main, "ERedits - tool addresses", text); })); }
            catch (Exception) { }
        });
    }

    // ------------------------------------------------------------------ attach / tick
    public override void OnAttach(GameTools t)
    {
        UpdateKeepers();                                     // ticks that were left on carry over to a restarted game
        t.Prewarm(Symbols);
    }

    public override void OnDetach()
    {
        lock (poiseLock) { poiseAddr = 0; poiseOrigMax = 0f; }
        if (live != null) live.Text = "Start Elden Ring offline and load into the world.";
    }

    public override void OnClose()
    {
        GameTools t = T;
        if (t == null) return;
        t.SetKeeper("player.1hp", null);
        t.SetKeeper("player.maxhp", null);
        t.SetKeeper("player.poise", null);
        if (chkPoise != null && chkPoise.Checked) RestorePoise(t);
    }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 != 0) return;                           // twice a second
        syncing = true;
        try
        {
            foreach (KeyValuePair<UiCheck, int> kv in flagChecks)
            {
                int v = t.GetFlag(kv.Value);
                if (v >= 0 && (v == 1) != kv.Key.Checked) kv.Key.Checked = v == 1;
            }
            long pgd = t.PlayerGameDataQuiet();
            if (pgd != 0)
            {
                byte? ra = t.G.ReadU8(pgd + RuneArcOffset);
                if (ra.HasValue && (ra.Value != 0) != chkRuneArc.Checked) chkRuneArc.Checked = ra.Value != 0;
            }
        }
        finally { syncing = false; }
        UpdateLive(t);
    }

    void UpdateLive(GameTools t)
    {
        if (live == null) return;
        long d = t.PlayerData();
        if (d == 0)
        {
            live.Text = "Attached. Load into the game world to see your character.";
            return;
        }
        int? hp = t.G.ReadI32(d + t.W.O.Hp), mhp = t.G.ReadI32(d + t.W.O.MaxHp);
        int? fp = t.G.ReadI32(d + t.W.O.Fp), mfp = t.G.ReadI32(d + t.W.O.MaxFp);
        int? sp = t.G.ReadI32(d + t.W.O.Sp), msp = t.G.ReadI32(d + t.W.O.MaxSp);
        string runes = "?";
        long pgd = t.PlayerGameDataQuiet();
        if (pgd != 0) { int? rn = t.G.ReadI32(pgd + 0x6C); if (rn.HasValue) runes = rn.Value.ToString("N0", CultureInfo.InvariantCulture); }
        live.Text = string.Format("HP {0} / {1}      FP {2} / {3}      Stamina {4} / {5}      Runes {6}",
            Num(hp), Num(mhp), Num(fp), Num(mfp), Num(sp), Num(msp), runes);
    }

    static string Num(int? v) { return v.HasValue ? v.Value.ToString("N0", CultureInfo.InvariantCulture) : "?"; }
}
