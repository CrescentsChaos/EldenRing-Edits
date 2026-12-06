using System.Globalization;

namespace ERNPCedits;

/// <summary>Player tab > Spawn Items: pick something from your json lists (or type an id) and put it into the inventory.</summary>
internal sealed class SpawnItemsForm : Form
{
    static readonly string[][] Cats = new string[][]
    {
        new string[] { "Weapons", "weapons" }, new string[] { "Shields", "shields" }, new string[] { "Armor", "armors" },
        new string[] { "Talismans", "talismans" }, new string[] { "Items", "items" }, new string[] { "Spells", "spells" },
        new string[] { "Incantations", "incantations" }, new string[] { "Ashes of War", "ashes" }
    };
    static readonly string[] RawCats = new string[] { "Weapon / shield", "Armor", "Talisman", "Item / spell", "Ash of War" };

    readonly ToolHost host;
    readonly ToolTip tip = Theme.MakeTip();
    readonly Kit kit;
    UiCombo cat, rawCat;
    TextBox search, qty, level, rawId, rawQty, rawLevel;
    UiListBox list;
    NoteLabel status, listInfo;
    readonly List<PickEntry> shown = new List<PickEntry>();
    bool filling;

    public SpawnItemsForm(ToolHost host)
    {
        this.host = host;
        kit = new Kit(tip);
        Theme.StyleForm(this);
        Text = "Spawn Items - ERedits";
        Rectangle wa = Screen.PrimaryScreen != null ? Screen.PrimaryScreen.WorkingArea : new Rectangle(0, 0, 1920, 1080);
        ClientSize = new Size(Math.Min(Theme.S(760), wa.Width - Theme.S(40)), Math.Min(Theme.S(780), wa.Height - Theme.S(80)));
        MinimumSize = new Size(Math.Min(Theme.S(560), wa.Width - Theme.S(20)), Math.Min(Theme.S(560), wa.Height - Theme.S(20)));
        StartPosition = FormStartPosition.CenterParent;

        ScrollPage page = new ScrollPage();
        page.Dock = DockStyle.Fill;
        Controls.Add(page);
        Stack c = page.Content;

        Card cp = kit.AddCard(c, "Pick from your lists", "Lists come from weapons.json, shields.json, armors.json ... in your data folder.", Ic.Search);
        FlowRow r = kit.Row(cp);
        cat = kit.Combo(r, "Category", 200, "What kind of item to look for.");
        foreach (string[] k in Cats) cat.Items.Add(k[0]);
        cat.SelectedIndex = 0;
        search = kit.Field(r, "Search", "", 260, "name or id...", "Filter the list by part of a name or by an id.");
        UiButton reload = kit.Button(r, "Reload lists", BtnKind.Ghost, 0, Ic.Reload, "Read the json files again.");
        listInfo = kit.Note(cp, "");
        list = new UiListBox();
        Frame lf = new Frame(list, false);
        lf.Pad = Theme.S(3);
        lf.Height = Theme.S(300);
        cp.Body.Controls.Add(lf);
        r = kit.Row(cp);
        qty = kit.Field(r, "Quantity", "1", 100, "Only used for items, spells and ashes; weapons, armor and talismans are added once.");
        level = kit.Field(r, "Upgrade level", "0", 110, "Weapons and shields only: 0-25 for normal weapons, 0-10 for somber ones. A level the weapon does not have is refused.");
        UiButton add = kit.Button(r, "Add to inventory", BtnKind.Primary, 0, Ic.Plus, "Adds the selected entry (double-click an entry does the same).");

        Card cr = kit.AddCard(c, "Or type an id", "For anything that is not in your lists. Use the param row id (for example 1000000 is the Dagger).", Ic.Wrench);
        r = kit.Row(cr);
        rawCat = kit.Combo(r, "Type", 200, "Which part of the game the id belongs to.");
        foreach (string s in RawCats) rawCat.Items.Add(s);
        rawCat.SelectedIndex = 0;
        rawId = kit.Field(r, "Id", "", 140, "number", "The param row id.");
        rawQty = kit.Field(r, "Quantity", "1", 100, "How many (items, spells, ashes).");
        rawLevel = kit.Field(r, "Upgrade level", "0", 110, "Weapons only.");
        UiButton addRaw = kit.Button(r, "Add id", BtnKind.Secondary, "Adds the id to the inventory. A wrong id can crash the game, so only use ids you know.");

        Card cs = kit.AddCard(c, "Result", null, Ic.Info);
        status = kit.Note(cs, "Pick an entry and press Add to inventory. You must be in the game world.");
        status.Tone = Theme.TextDim;
        status.NoteFont = Theme.Body;

        cat.SelectedIndexChanged += delegate { if (!filling) Refill(); };
        search.TextChanged += delegate { if (!filling) Refill(); };
        reload.Click += delegate { ReloadLists(); };
        add.Click += delegate { AddSelected(); };
        list.DoubleClick += delegate { AddSelected(); };
        addRaw.Click += delegate { AddRaw(); };
        Refill();
    }

    CustomNpc Cn { get { return host.Cn != null ? host.Cn() : null; } }

    void Say(string msg, string kind)
    {
        status.Text = msg;
        status.Tone = kind == "bad" ? Theme.Bad : (kind == "good" ? Theme.Good : Theme.TextDim);
        if (kind == "good" || kind == "bad") Toast.Show(this, msg, kind);
    }

    void ReloadLists()
    {
        CustomNpc cn = Cn;
        if (cn == null) return;
        try { cn.LoadAll(cn.Folder ?? ""); } catch (Exception ex) { Say("Could not read the lists: " + ex.Message, "bad"); return; }
        Refill();
        Say("Lists reloaded from " + (string.IsNullOrEmpty(cn.Folder) ? "the current folder" : cn.Folder) + ".", null);
    }

    string Kind { get { return cat.SelectedIndex >= 0 ? Cats[cat.SelectedIndex][1] : "weapons"; } }

    void Refill()
    {
        filling = true;
        try
        {
            list.Items.Clear();
            shown.Clear();
            CustomNpc cn = Cn;
            PickCat pc;
            string kind = Kind;
            if (cn == null || !cn.Cat.TryGetValue(kind, out pc) || pc.List.Count == 0)
            {
                listInfo.Text = CustomNpc.FILES[kind] + " was not found or is empty (folder: " + (cn == null || string.IsNullOrEmpty(cn.Folder) ? "?" : cn.Folder) + "). Put it in the data folder and press Reload lists, or use 'Or type an id'.";
                return;
            }
            string q = search.Text.Trim().ToLowerInvariant();
            int total = 0;
            foreach (PickEntry e in pc.List)
            {
                if (q != "" && !e.LName.Contains(q) && !e.Id.ToString().Contains(q)) continue;
                total++;
                if (shown.Count >= 600) continue;
                shown.Add(e);
                list.Items.Add(string.Format("{0}   [{1}]", e.Name, e.Id));
            }
            listInfo.Text = total > shown.Count ? ("Showing the first " + shown.Count + " of " + total + " matches: type more of the name to narrow it down.") : (total + " entries.");
        }
        finally { filling = false; }
    }

    static int? ParseInt(string s)
    {
        double? d = MainForm.ParseNum(s);
        if (!d.HasValue || d.Value != Math.Floor(d.Value) || d.Value < 0 || d.Value > int.MaxValue) return null;
        return (int)d.Value;
    }

    void AddSelected()
    {
        int i = list.SelectedIndex;
        if (i < 0 || i >= shown.Count) { Say("Click an entry in the list first.", "bad"); return; }
        string kind = Kind;
        uint category; bool weapon = false;
        switch (kind)
        {
            case "weapons": case "shields": category = GameTools.CatWeapon; weapon = true; break;
            case "armors": category = GameTools.CatArmor; break;
            case "talismans": category = GameTools.CatTalisman; break;
            case "ashes": category = GameTools.CatAshOfWar; break;
            default: category = GameTools.CatGoods; break;
        }
        bool counted = category == GameTools.CatGoods || category == GameTools.CatAshOfWar;
        Add(category, shown[i].Id, shown[i].Name, weapon, counted, qty.Text, level.Text);
    }

    void AddRaw()
    {
        int? id = ParseInt(rawId.Text);
        if (!id.HasValue || id.Value <= 0) { Say("Type the id (a whole number) first.", "bad"); return; }
        uint category;
        switch (rawCat.SelectedIndex)
        {
            case 1: category = GameTools.CatArmor; break;
            case 2: category = GameTools.CatTalisman; break;
            case 3: category = GameTools.CatGoods; break;
            case 4: category = GameTools.CatAshOfWar; break;
            default: category = GameTools.CatWeapon; break;
        }
        bool weapon = category == GameTools.CatWeapon;
        bool counted = category == GameTools.CatGoods || category == GameTools.CatAshOfWar;
        Add(category, id.Value, "id " + id.Value, weapon, counted, rawQty.Text, rawLevel.Text);
    }

    void Add(uint category, int id, string name, bool weapon, bool counted, string qtyText, string levelText)
    {
        GameTools t = host.Tools != null ? host.Tools() : null;
        if (t == null) { Say("ERedits is not attached to the game.", "bad"); return; }
        int q = 1;
        if (counted)
        {
            int? qq = ParseInt(qtyText);
            if (!qq.HasValue || qq.Value < 1 || qq.Value > 999) { Say("Quantity must be a whole number from 1 to 999.", "bad"); return; }
            q = qq.Value;
        }
        int lvl = 0;
        if (weapon)
        {
            int? ll = ParseInt(levelText);
            if (!ll.HasValue || ll.Value > 25) { Say("Upgrade level must be a whole number from 0 to 25.", "bad"); return; }
            lvl = ll.Value;
        }
        int finalId = id + lvl;
        // refuse ids the game does not have as a weapon / ash row: adding one could crash the game
        try
        {
            if (weapon && t.Prm != null)
            {
                Dictionary<int, long> rows = t.Prm.Rows(0);
                if (rows != null && !rows.ContainsKey(finalId))
                {
                    Say(lvl > 0 ? name + " has no +" + lvl + " level (somber weapons stop at +10). Nothing was added." : name + " (" + finalId + ") is not a weapon row in this game. Nothing was added.", "bad");
                    return;
                }
            }
            if (category == GameTools.CatAshOfWar && t.Prm != null)
            {
                Dictionary<int, long> gems = t.Prm.Rows(154);
                if (gems != null && !gems.ContainsKey(id)) { Say(name + " is not an Ash of War row in this game. Nothing was added.", "bad"); return; }
            }
        }
        catch (Exception) { }
        string err = t.AddItem(category, finalId, q);
        if (err != null) { Say("Could not add " + name + ": " + err, "bad"); return; }
        Say("Added " + name + (weapon && lvl > 0 ? " +" + lvl : "") + (counted && q > 1 ? " x" + q : "") + ". It may show up after you open the inventory.", "good");
    }
}

/// <summary>Player tab > Edit Stats: level, attributes, runes, NG+ and more, written straight into the player's save data.</summary>
internal sealed class EditStatsForm : Form
{
    static readonly string[] AttrNames = new string[] { "Vigor", "Mind", "Endurance", "Strength", "Dexterity", "Intelligence", "Faith", "Arcane" };
    const int AttrBase = 0x3C, LevelOff = 0x68, RunesOff = 0x6C, ScadutreeOff = 0xFC, SpiritAshOff = 0xFD;
    const int NgOff = 0x120, DeathsOff = 0x94;         // these two are relative to [GameDataMan], not to the player data

    readonly ToolHost host;
    readonly ToolTip tip = Theme.MakeTip();
    readonly Kit kit;
    readonly TextBox[] attr = new TextBox[8];
    TextBox runes, ng, deaths, scad, spirit;
    NoteLabel levelNote, status;
    UiCheck uncap;
    bool loading;

    public EditStatsForm(ToolHost host)
    {
        this.host = host;
        kit = new Kit(tip);
        Theme.StyleForm(this);
        Text = "Edit Stats - ERedits";
        Rectangle wa = Screen.PrimaryScreen != null ? Screen.PrimaryScreen.WorkingArea : new Rectangle(0, 0, 1920, 1080);
        ClientSize = new Size(Math.Min(Theme.S(700), wa.Width - Theme.S(40)), Math.Min(Theme.S(760), wa.Height - Theme.S(80)));
        MinimumSize = new Size(Math.Min(Theme.S(520), wa.Width - Theme.S(20)), Math.Min(Theme.S(520), wa.Height - Theme.S(20)));
        StartPosition = FormStartPosition.CenterParent;

        ScrollPage page = new ScrollPage();
        page.Dock = DockStyle.Fill;
        Controls.Add(page);
        Stack c = page.Content;

        Card ca = kit.AddCard(c, "Attributes", "The level is worked out from the attributes (their total minus 79), like the game does.", Ic.Stats);
        FlowRow r = kit.Row(ca);
        for (int i = 0; i < 8; i++)
        {
            attr[i] = kit.Field(r, AttrNames[i], "", 110, "number", AttrNames[i] + " (1 - 999).");
            attr[i].TextChanged += delegate { if (!loading) UpdateLevel(); };
        }
        r = kit.Row(ca);
        levelNote = kit.Note(r, "");
        levelNote.Tone = Theme.TextDim;
        levelNote.NoteFont = Theme.Body;
        uncap = kit.Check(r, "Raise the level-up cap from 99 to 1000", false,
            "The table's Uncap Stats: lets the level-up screen go past 99 per attribute.");
        uncap.CheckedChanged += delegate { if (!loading) ToggleUncap(); };

        Card cm = kit.AddCard(c, "Other numbers", null, Ic.Wrench);
        r = kit.Row(cm);
        runes = kit.Field(r, "Runes held", "", 150, "number", "Runes you are carrying (0 - 999,999,999).");
        ng = kit.Field(r, "NG+ cycle", "", 100, "number", "0 = first playthrough, 1 = NG+ ...");
        deaths = kit.Field(r, "Death count", "", 110, "number", "The death counter.");
        scad = kit.Field(r, "Scadutree Blessing", "", 150, "number", "DLC: 0 - 20.");
        spirit = kit.Field(r, "Revered Spirit Ash", "", 150, "number", "DLC: 0 - 10.");

        Card cb = kit.AddCard(c, null, null, null);
        r = kit.Row(cb);
        UiButton read = kit.Button(r, "Read from game", BtnKind.Secondary, 0, Ic.Reload, "Fills the boxes with what your character has now.");
        UiButton apply = kit.Button(r, "Apply", BtnKind.Primary, 0, Ic.Check, "Writes the boxes into the game.");
        status = kit.Note(cb, "HP, FP and stamina limits are recalculated by the game the next time you level up, rest at a grace or change equipment.");
        status.Tone = Theme.TextDim;
        status.NoteFont = Theme.Body;
        read.Click += delegate { ReadFromGame(); };
        apply.Click += delegate { ApplyToGame(); };
        Shown += delegate { ReadFromGame(); };
    }

    void Say(string msg, string kind)
    {
        status.Text = msg;
        status.Tone = kind == "bad" ? Theme.Bad : (kind == "good" ? Theme.Good : Theme.TextDim);
        if (kind == "good" || kind == "bad") Toast.Show(this, msg, kind);
    }

    GameTools Tools { get { return host.Tools != null ? host.Tools() : null; } }

    static int? ParseInt(string s)
    {
        double? d = MainForm.ParseNum(s);
        if (!d.HasValue || d.Value != Math.Floor(d.Value) || d.Value < 0 || d.Value > int.MaxValue) return null;
        return (int)d.Value;
    }

    void UpdateLevel()
    {
        int sum = 0;
        for (int i = 0; i < 8; i++)
        {
            int? v = ParseInt(attr[i].Text);
            if (!v.HasValue) { levelNote.Text = "Level: -"; return; }
            sum += v.Value;
        }
        levelNote.Text = "Level will be " + Math.Max(1, sum - 79);
    }

    public void ReadFromGame()
    {
        GameTools t = Tools;
        if (t == null) { Say("ERedits is not attached to the game.", "bad"); return; }
        long pgd = t.PlayerGameData(), man = t.GameDataManPtr();
        if (pgd == 0 || man == 0) { Say("Load into the game world first.", "bad"); return; }
        loading = true;
        try
        {
            for (int i = 0; i < 8; i++) { int? v = t.G.ReadI32(pgd + AttrBase + 4 * i); attr[i].Text = v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : ""; }
            int? rn = t.G.ReadI32(pgd + RunesOff); runes.Text = rn.HasValue ? rn.Value.ToString(CultureInfo.InvariantCulture) : "";
            int? n = t.G.ReadI32(man + NgOff); ng.Text = n.HasValue ? n.Value.ToString(CultureInfo.InvariantCulture) : "";
            int? d = t.G.ReadI32(man + DeathsOff); deaths.Text = d.HasValue ? d.Value.ToString(CultureInfo.InvariantCulture) : "";
            byte? sc = t.G.ReadU8(pgd + ScadutreeOff); scad.Text = sc.HasValue ? sc.Value.ToString(CultureInfo.InvariantCulture) : "";
            byte? sp = t.G.ReadU8(pgd + SpiritAshOff); spirit.Text = sp.HasValue ? sp.Value.ToString(CultureInfo.InvariantCulture) : "";
            bool? u = t.UncapState();
            uncap.Enabled = u.HasValue;
            uncap.Checked = u == true;
        }
        finally { loading = false; }
        UpdateLevel();
        Say("Read from the game.", null);
    }

    void ToggleUncap()
    {
        GameTools t = Tools;
        if (t == null) return;
        bool want = uncap.Checked;
        if (!t.SetUncap(want))
        {
            loading = true; uncap.Checked = !want; loading = false;
            Say("The level-cap code was not found in this game build.", "bad");
            return;
        }
        Say("Level-up cap " + (want ? "raised to 1000." : "back to 99."), null);
    }

    void ApplyToGame()
    {
        GameTools t = Tools;
        if (t == null) { Say("ERedits is not attached to the game.", "bad"); return; }
        long pgd = t.PlayerGameData(), man = t.GameDataManPtr();
        if (pgd == 0 || man == 0) { Say("Load into the game world first.", "bad"); return; }
        int[] a = new int[8];
        int sum = 0;
        for (int i = 0; i < 8; i++)
        {
            int? v = ParseInt(attr[i].Text);
            if (!v.HasValue || v.Value < 1 || v.Value > 999) { Say(AttrNames[i] + " must be a whole number from 1 to 999.", "bad"); return; }
            a[i] = v.Value; sum += v.Value;
        }
        int? rn = ParseInt(runes.Text), n = ParseInt(ng.Text), d = ParseInt(deaths.Text), sc = ParseInt(scad.Text), sp = ParseInt(spirit.Text);
        if (!rn.HasValue || rn.Value > 999999999) { Say("Runes must be a whole number from 0 to 999,999,999.", "bad"); return; }
        if (!n.HasValue || n.Value > 7) { Say("NG+ cycle must be a whole number from 0 to 7.", "bad"); return; }
        if (!d.HasValue) { Say("Death count must be a whole number.", "bad"); return; }
        if (!sc.HasValue || sc.Value > 20) { Say("Scadutree Blessing must be a whole number from 0 to 20.", "bad"); return; }
        if (!sp.HasValue || sp.Value > 10) { Say("Revered Spirit Ash must be a whole number from 0 to 10.", "bad"); return; }
        bool ok = true;
        for (int i = 0; i < 8; i++) ok &= t.G.WriteI32(pgd + AttrBase + 4 * i, a[i]);
        ok &= t.G.WriteI32(pgd + LevelOff, Math.Max(1, sum - 79));
        ok &= t.G.WriteI32(pgd + RunesOff, rn.Value);
        ok &= t.G.WriteI32(man + NgOff, n.Value);
        ok &= t.G.WriteI32(man + DeathsOff, d.Value);
        ok &= t.G.WriteU8(pgd + ScadutreeOff, (byte)sc.Value);
        ok &= t.G.WriteU8(pgd + SpiritAshOff, (byte)sp.Value);
        if (!ok) { Say("Some values could not be written to the game.", "bad"); return; }
        Say("Stats written. Level " + Math.Max(1, sum - 79) + ". Rest at a grace or level up once so the game recalculates HP, FP and stamina.", "good");
    }
}
