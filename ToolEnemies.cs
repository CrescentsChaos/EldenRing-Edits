namespace ERNPCedits;

/// <summary>The "Enemies" tab: the table's All No Dead and All No Update AI flags, which apply to every character except you.</summary>
internal sealed class EnemiesTool : ToolPage
{
    FlagSwitches sw;

    public EnemiesTool()
    {
        Name = "Enemies";
        Title = "Enemies";
        Subtitle = "Switches that change how every enemy in the world behaves.";
        Icon = Ic.Enemy;
    }

    public override SymDef[] Symbols { get { return new SymDef[] { GameTools.ChrDbgFlags }; } }

    public override void Build(Stack content)
    {
        sw = new FlagSwitches(Host);
        Kit kit = Host.Kit;
        Card c = kit.AddCard(content, "Enemies", "These use the Hexinton table's own flags. They are read back from the game, so they always show the real state.", Ic.Enemy);
        FlowRow r = kit.Row(c);
        sw.Add(r, "No Death", GameTools.FlagAllNoDead, "Enemies cannot die: their HP stops at 1 (the table's All No Dead).");
        sw.Add(r, "Disable AI", GameTools.FlagAllNoUpdateAi, "Enemies stop thinking: they stand still and do nothing (the table's All No Update AI).");
        kit.Note(c, "Repeat Last Action and No Rykard Mega Attack are not part of the Hexinton table, so they are not in ERedits yet.");
    }

    public override void OnAttach(GameTools t) { t.Prewarm(Symbols); }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 == 0 && sw != null) sw.Tick(t);
    }
}
