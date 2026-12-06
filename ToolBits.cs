namespace ERNPCedits;

/// <summary>A group of check boxes that each own one byte of the table's CHR_DBG_FLAGS block. They write when ticked and are
/// read back twice a second, so they always show the real state of the game (also when the Hexinton table changed a flag).</summary>
internal sealed class FlagSwitches
{
    readonly ToolHost host;
    readonly Dictionary<UiCheck, int> checks = new Dictionary<UiCheck, int>();
    bool syncing;

    public FlagSwitches(ToolHost host) { this.host = host; }

    public UiCheck Add(FlowRow r, string text, int flag, string tip)
    {
        UiCheck c = host.Kit.Check(r, text, false, tip);
        checks[c] = flag;
        c.CheckedChanged += delegate { if (!syncing) Toggled(c, text, flag); };
        return c;
    }

    void Toggled(UiCheck c, string text, int flag)
    {
        bool want = c.Checked;
        GameTools t = host.Tools != null ? host.Tools() : null;
        if (t == null) { Revert(c, want); host.Status("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        if (!t.SetFlag(flag, want))
        {
            Revert(c, want);
            host.Status(text + " could not be changed: the game's CHR_DBG_FLAGS were not found yet (wait a few seconds after attaching). Player tab > Show addresses says more.", "bad");
            return;
        }
        host.Status(text + (want ? " is ON." : " is off."), null);
    }

    void Revert(UiCheck c, bool want)
    {
        syncing = true;
        try { c.Checked = !want; } finally { syncing = false; }
    }

    public void Tick(GameTools t)
    {
        syncing = true;
        try
        {
            foreach (KeyValuePair<UiCheck, int> kv in checks)
            {
                int v = t.GetFlag(kv.Value);
                if (v >= 0 && (v == 1) != kv.Key.Checked) kv.Key.Checked = v == 1;
            }
        }
        finally { syncing = false; }
    }
}
