namespace ERNPCedits;

/// <summary>The "Hitboxes" tab. View A and View B are the two debug-sphere switches of the table's "Damage management by inuNorii"
/// group (DamageCtrl +A0 and +A1). The second card holds the other hit-related draw bytes the table has.
/// All of them are single bytes, read back twice a second.</summary>
internal sealed class HitboxesTool : ToolPage
{
    DrawSwitches sw;

    public HitboxesTool()
    {
        Name = "Hitboxes";
        Title = "Hitboxes";
        Subtitle = "Draw the game's own hit spheres and attack information in the world.";
        Icon = Ic.Hitbox;
    }

    public override SymDef[] Symbols { get { return new SymDef[] { DrawSyms.DamageCtrl, DrawSyms.ChrDbg }; } }

    public override void Build(Stack content)
    {
        sw = new DrawSwitches(Host);
        Kit kit = Host.Kit;

        Card c = kit.AddCard(content, "Hitbox views", "Switches the game's debug drawing on. Load into the world first. They are read back from the game, so they show the real state.", Ic.Hitbox);
        FlowRow r = kit.Row(c);
        sw.Add(r, "View A", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.DamageCtrl, 0xA0, scan); },
            "Draws the game's debug hit spheres (the table's Damage management > Debug sphere display, DamageCtrl +A0).");
        sw.Add(r, "View B", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.DamageCtrl, 0xA1, scan); },
            "The second debug hit sphere display (the table's Debug sphere display 2, DamageCtrl +A1).");

        Card m = kit.AddCard(content, "More hit draws from the table", "Other switches in the Hexinton table that draw hits. Try them if View A / View B do not show what you want.", Ic.Eye);
        r = kit.Row(m);
        sw.Add(r, "Attack Info", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.DamageCtrl, 0xA2, scan); },
            "Shows debug information about attacks (the table's Display debug information, DamageCtrl +A2).");
        sw.Add(r, "Farthest Attack Point", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.DamageCtrl, 0xA3, scan); },
            "Marks the farthest point an attack reaches (the table's Display the farthest attack arrival point, DamageCtrl +A3).");
        sw.Add(r, "Head Hitbox", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.ChrDbg, 0x67, scan); },
            "Draws the head hitboxes of characters (the table's ChrDbg > Headhitbox draw, CHR_DBG +67).");
        sw.Add(r, "Head Draw", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.ChrDbg, 0x100, scan); },
            "The table's ChrDbg > Head Draw (CHR_DBG +100).");
        kit.Note(m, "These are debug switches the game ships with. What each one draws depends on the game build; the tick always shows the real byte.");
    }

    public override void OnAttach(GameTools t) { t.Prewarm(Symbols); }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 == 0 && sw != null) sw.Tick(t);
    }
}
