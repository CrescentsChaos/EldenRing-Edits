namespace ERNPCedits;

/// <summary>The tool tabs shown in the sidebar, in order. Each new part of ERedits adds one line here.</summary>
internal static class ToolRegistry
{
    public static List<ToolPage> Create()
    {
        List<ToolPage> l = new List<ToolPage>();
        l.Add(new PlayerTool());          // part 1
        l.Add(new TorrentTool());         // part 2
        l.Add(new EnemiesTool());         // part 2
        l.Add(new MovementTool());        // part 3
        l.Add(new TeleportTool());        // part 3
        l.Add(new BossesTool());          // boss revival (data\bosses.json)
        l.Add(new HitboxesTool());        // part 4
        l.Add(new MeshViewersTool());     // part 4
        l.Add(new CheatsTool());          // the table's player cheats (code patches, game calls, flags)
        l.Add(new CustomUiTool());        // custom elements + app icon
        return l;
    }
}
