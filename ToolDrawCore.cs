namespace ERNPCedits;

/// <summary>The game addresses behind the Hitboxes and Mesh Viewers tabs (Part 4). Every signature is copied from the Hexinton
/// table's aobList / scripts, nothing is guessed:
///   DamageCtrl   global pointer; "Damage management by inuNorii" keeps its debug switches at +A0 .. +A3
///   CHR_DBG      global pointer; ChrDbg > All Draw Hit (+66), Headhitbox draw (+67), Head Draw (+100)
///   GroupMask    address of an array of 18 draw-group bytes (GroupMask/Hitbox by Pavuk): Show All, Show Map, Show Geom Lv1-11,
///                Show Chr, Show VFX, Show Cutscene, Show Unk, Show Grass. The byte the signature points at is "Show Geom Lv5".</summary>
internal static class DrawSyms
{
    public static readonly SymDef DamageCtrl = SymDef.Global("DamageCtrl", "48 8B 05 ?? ?? ?? ?? 49 8B D9 49 8B F8 48 8B F2 48 85 C0 75 2E", 3, 7);
    public static readonly SymDef ChrDbg = SymDef.Global("CHR_DBG", "48 8B 05 ?? ?? ?? ?? 41 83 FF 02 ?? ?? 48 85 C0", 3, 7);

    // two signatures that lead to the same byte (Pavuk's and Phokz's scripts); whichever matches this game build is used
    public static readonly SymDef GroupMaskA = SymDef.Global("GroupMask", "F3 0F 7F 4D D0 80 3D ?? ?? ?? ?? 00 74 1F BA 05", 7, 12);
    public static readonly SymDef GroupMaskB = SymDef.Global("GroupMask_B", "80 3D ?? ?? ?? ?? 00 ?? ?? BA 05 00 00 00 48", 2, 7);

    /// <summary>The table's names of the 18 draw-group bytes, in memory order: index i sits at GroupMask + (i - 9).</summary>
    public static readonly string[] GroupNames = new string[]
    {
        "Show All", "Show Map", "Show Geom Lv2", "Show Geom Lv3", "Show Geom Lv4", "Show Geom Lv9", "Show Geom Lv10", "Show Geom Lv11",
        "Show Geom Lv1", "Show Geom Lv5", "Show Geom Lv6", "Show Geom Lv7", "Show Geom Lv8", "Show Chr", "Show VFX", "Show Cutscene",
        "Show Unk", "Show Grass"
    };

    /// <summary>The address of a signature: scan = true may search the game (a click), false only uses what is already known (the timer).</summary>
    public static long Global(GameTools t, SymDef d, bool scan)
    {
        return scan ? t.Sym(d) : t.Peek(d);
    }

    /// <summary>[global] + off, for a signature that leads to a pointer (DamageCtrl, CHR_DBG). 0 = not available yet.</summary>
    public static long Field(GameTools t, SymDef d, int off, bool scan)
    {
        long g = Global(t, d, scan);
        if (g == 0) return 0;
        long p = t.G.ReadPtr(g);
        return p == 0 ? 0 : p + off;
    }

    /// <summary>GroupMask + off (off runs from -9 to +8). 0 = not found.</summary>
    public static long Mask(GameTools t, int off, bool scan)
    {
        long g = Global(t, GroupMaskA, scan);
        if (g == 0) g = Global(t, GroupMaskB, scan);
        return g == 0 ? 0 : g + off;
    }
}

/// <summary>A group of check boxes that each own one byte somewhere in the game. They write 1 / 0 when clicked and are read back
/// twice a second, so they always show the real state (also when the Hexinton table changed the byte).</summary>
internal sealed class DrawSwitches
{
    sealed class Item
    {
        public UiCheck Check;
        public string Text;
        public Func<GameTools, bool, long> Where;      // (game, may scan) -> address of the byte, 0 = not known yet
    }

    readonly ToolHost host;
    readonly List<Item> items = new List<Item>();
    bool syncing;

    public DrawSwitches(ToolHost host) { this.host = host; }

    public UiCheck Add(FlowRow r, string text, Func<GameTools, bool, long> where, string tip)
    {
        Item it = new Item();
        it.Text = text;
        it.Where = where;
        it.Check = host.Kit.Check(r, text, false, tip);
        items.Add(it);
        it.Check.CheckedChanged += delegate { if (!syncing) Toggled(it); };
        return it.Check;
    }

    void Toggled(Item it)
    {
        bool want = it.Check.Checked;
        GameTools t = host.Tools != null ? host.Tools() : null;
        if (t == null) { Revert(it, want); host.Status("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long a = it.Where(t, true);
        if (a == 0 || !t.G.WriteU8(a, (byte)(want ? 1 : 0)))
        {
            Revert(it, want);
            host.Status(it.Text + " could not be changed: its game address was not found (load into the world and wait a few seconds; Player tab > Show addresses says more).", "bad");
            return;
        }
        host.Status(it.Text + (want ? " is ON." : " is off."), null);
    }

    void Revert(Item it, bool want)
    {
        syncing = true;
        try { it.Check.Checked = !want; } finally { syncing = false; }
    }

    public void Tick(GameTools t)
    {
        syncing = true;
        try
        {
            foreach (Item it in items)
            {
                long a = it.Where(t, false);
                if (a == 0) continue;
                byte? v = t.G.ReadU8(a);
                if (v.HasValue && (v.Value != 0) != it.Check.Checked) it.Check.Checked = v.Value != 0;
            }
        }
        finally { syncing = false; }
    }
}
