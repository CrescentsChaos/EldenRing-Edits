using System.Globalization;

namespace ERNPCedits;

/// <summary>The "Teleport" tab: the table's AOB Teleport. Coordinates are the world ("global") coordinates read from NetManImp;
/// teleporting converts them to the local coordinates the character is moved with, exactly like the table's InvokeTP script.</summary>
internal sealed class TeleportTool : ToolPage
{
    static readonly SymDef NetMan = SymDef.Global("NetManImp", "48 8B 05 ???????? 80 78 ?? 00 ???? 48 8D 9F ???????? 48 8B 03", 3, 7);
    const int Slots = 5;

    TextBox fx, fy, fz;
    UiCombo slotBox;
    NoteLabel posNote;
    readonly string[] slots = new string[Slots];       // "x;y;z" in invariant culture, or null

    public TeleportTool()
    {
        Name = "Teleport";
        Title = "Teleport";
        Subtitle = "Read your coordinates, jump to typed ones, keep positions you want to come back to.";
        Icon = Ic.Teleport;
    }

    public override SymDef[] Symbols { get { return new SymDef[] { NetMan }; } }

    public override void Build(Stack content)
    {
        Kit kit = Host.Kit;
        for (int i = 0; i < Slots; i++) slots[i] = Settings.Get("tpslot" + (i + 1));

        Card cp = kit.AddCard(content, "Where you are", "World coordinates, the same ones the Hexinton table's Teleport uses.", Ic.Teleport);
        FlowRow r = kit.Row(cp);
        posNote = kit.Note(r, "Load into the game world to see your coordinates.");
        posNote.Tone = Theme.TextDim;
        posNote.NoteFont = Theme.Body;

        Card ct = kit.AddCard(content, "Teleport to coordinates", "Type a position and press Teleport. 'Use current position' fills the boxes with where you stand.", Ic.Bring);
        r = kit.Row(ct);
        fx = kit.Field(r, "X", "", 130, "number", "World X.");
        fy = kit.Field(r, "Y (height)", "", 130, "number", "World height.");
        fz = kit.Field(r, "Z", "", 130, "number", "World Z.");
        r = kit.Row(ct);
        UiButton use = kit.Button(r, "Use current position", BtnKind.Secondary, 0, Ic.Reload, "Copies your current world coordinates into the boxes.");
        UiButton go = kit.Button(r, "Teleport", BtnKind.Primary, 0, Ic.Teleport, "Moves you to the coordinates in the boxes.");
        use.Click += delegate { UseCurrent(); };
        go.Click += delegate { Go(); };

        Card cs = kit.AddCard(content, "Saved positions", "Five slots. They are kept in ERedits.cfg, so they survive a restart.", Ic.Save);
        r = kit.Row(cs);
        slotBox = kit.Combo(r, "Slot", 220, "Which slot to use.");
        RefreshSlotNames();
        slotBox.SelectedIndex = 0;
        UiButton save = kit.Button(r, "Save here", BtnKind.Secondary, 0, Ic.Save, "Stores your current position in the slot.");
        UiButton load = kit.Button(r, "Teleport to slot", BtnKind.Primary, 0, Ic.Teleport, "Moves you to the position stored in the slot.");
        save.Click += delegate { SaveSlot(); };
        load.Click += delegate { LoadSlot(); };
    }

    void RefreshSlotNames()
    {
        int sel = slotBox.SelectedIndex;
        slotBox.Items.Clear();
        for (int i = 0; i < Slots; i++)
            slotBox.Items.Add("Slot " + (i + 1) + (slots[i] != null ? "  (saved)" : "  (empty)"));
        if (sel >= 0 && sel < Slots) slotBox.SelectedIndex = sel;
    }

    // ------------------------------------------------------------------ the table's pointer chains
    /// <summary>[[[[[[NetManImp]+80]+E0]+80]+20]+98]: the block that holds the world coordinates (+28 X, +1C height, +2C Z).</summary>
    long GlobalBlock(GameTools t, bool scan)
    {
        long g = scan ? t.Sym(NetMan) : t.Peek(NetMan);
        if (g == 0) return 0;
        long p = t.G.ReadPtr(g);
        int[] offs = new int[] { 0x80, 0xE0, 0x80, 0x20, 0x98 };
        foreach (int o in offs)
        {
            if (p == 0) return 0;
            p = t.G.ReadPtr(p + o);
        }
        return p;
    }

    static long Phys(GameTools t)
    {
        long chr = t.W.PlayerChr; if (chr == 0) return 0;
        long mods = t.G.ReadPtr(chr + t.W.O.Modules); if (mods == 0) return 0;
        return t.G.ReadPtr(mods + 0x68);
    }

    bool Current(GameTools t, bool scan, out float x, out float y, out float z)
    {
        x = y = z = 0;
        long gb = GlobalBlock(t, scan);
        if (gb == 0) return false;
        float? a = t.G.ReadF32(gb + 0x28), b = t.G.ReadF32(gb + 0x1C), c = t.G.ReadF32(gb + 0x2C);
        if (a == null || b == null || c == null) return false;
        x = a.Value; y = b.Value; z = c.Value;
        return true;
    }

    // ------------------------------------------------------------------ actions
    bool Ready(out GameTools t)
    {
        t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return false; }
        if (t.W.PlayerChr == 0) { Say("Load into the game world first.", "bad"); return false; }
        return true;
    }

    static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }

    void UseCurrent()
    {
        GameTools t; float x, y, z;
        if (!Ready(out t)) return;
        if (!Current(t, true, out x, out y, out z)) { Say("Your world coordinates could not be read (NetManImp chain not available yet).", "bad"); return; }
        fx.Text = F(x); fy.Text = F(y); fz.Text = F(z);
        Say("Current position copied.", null);
    }

    void Go()
    {
        double? x = MainForm.ParseNum(fx.Text), y = MainForm.ParseNum(fy.Text), z = MainForm.ParseNum(fz.Text);
        if (!x.HasValue || !y.HasValue || !z.HasValue) { Say("Type X, Y and Z (numbers) first.", "bad"); return; }
        TeleportTo(x.Value, y.Value, z.Value);
    }

    void TeleportTo(double x, double y, double z)
    {
        GameTools t;
        if (!Ready(out t)) return;
        long gb = GlobalBlock(t, true), p = Phys(t);
        if (gb == 0 || p == 0) { Say("Teleport failed: your coordinates could not be read.", "bad"); return; }
        float? gx = t.G.ReadF32(gb + 0x28), gy = t.G.ReadF32(gb + 0x1C), gz = t.G.ReadF32(gb + 0x2C);
        float? lx = t.G.ReadF32(p + 0x70), ly = t.G.ReadF32(p + 0x74), lz = t.G.ReadF32(p + 0x78);
        if (gx == null || gy == null || gz == null || lx == null || ly == null || lz == null) { Say("Teleport failed: could not read your position.", "bad"); return; }
        // the table's InvokeTP:  new = target - (global - local);  the third axis is  (target - (global + local)) * -1
        float nx = (float)(x - (gx.Value - lx.Value));
        float ny = (float)(y - (gy.Value - ly.Value));
        float nz = (float)((z - (gz.Value + lz.Value)) * -1.0);
        byte? oldGrav = t.G.ReadU8(p + 0x1D3);
        t.G.WriteU8(p + 0x1D3, 1);                          // gravity off while moving, like the table
        t.G.WriteF32(p + 0x70, nx);
        t.G.WriteF32(p + 0x74, ny);
        t.G.WriteF32(p + 0x78, nz);
        Task.Run(delegate
        {
            Thread.Sleep(60);
            try
            {
                // only put the gravity byte back if it is still the same character: a teleport can start a loading screen
                // that replaces the player's physics block, and nothing must be written into the old one then
                if (Phys(t) == p) t.G.WriteU8(p + 0x1D3, oldGrav.HasValue ? oldGrav.Value : (byte)0);
            }
            catch (Exception) { }
        });
        Say("Teleported.", "good");
    }

    int Slot { get { return slotBox.SelectedIndex < 0 ? 0 : slotBox.SelectedIndex; } }

    void SaveSlot()
    {
        GameTools t; float x, y, z;
        if (!Ready(out t)) return;
        if (!Current(t, true, out x, out y, out z)) { Say("Your world coordinates could not be read.", "bad"); return; }
        int i = Slot;
        slots[i] = F(x) + ";" + F(y) + ";" + F(z);
        Settings.Set("tpslot" + (i + 1), slots[i]);
        RefreshSlotNames();
        Say("Position saved in slot " + (i + 1) + ".", "good");
    }

    void LoadSlot()
    {
        int i = Slot;
        if (slots[i] == null) { Say("Slot " + (i + 1) + " is empty.", "bad"); return; }
        string[] p = slots[i].Split(';');
        double? x = p.Length == 3 ? MainForm.ParseNum(p[0]) : null, y = p.Length == 3 ? MainForm.ParseNum(p[1]) : null, z = p.Length == 3 ? MainForm.ParseNum(p[2]) : null;
        if (!x.HasValue || !y.HasValue || !z.HasValue) { Say("Slot " + (i + 1) + " holds something ERedits cannot read.", "bad"); return; }
        TeleportTo(x.Value, y.Value, z.Value);
    }

    public override void OnAttach(GameTools t) { t.Prewarm(Symbols); }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 != 0) return;
        float x, y, z;
        if (t.W.PlayerChr != 0 && Current(t, false, out x, out y, out z))
            posNote.Text = "World   X " + F(x) + "    Y (height) " + F(y) + "    Z " + F(z);
        else
            posNote.Text = "Load into the game world to see your coordinates.";
    }
}
