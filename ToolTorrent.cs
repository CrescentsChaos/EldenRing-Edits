namespace ERNPCedits;

/// <summary>The "Torrent" tab: No Death (CHR_DBG flag), Torrent Anywhere (the table's Ride Anywhere code patch),
/// and No Gravity / No Map Collision for the horse's own character.</summary>
internal sealed class TorrentTool : ToolPage
{
    // the table's "Ride Anywhere": cmp byte [rcx+36],0 / setne al  ->  mov byte [rcx+36],0 / mov al,0 / nop
    static readonly SymDef RideOff = SymDef.Func("RideAnywhere_off", "80 79 36 00 0F 95 C0 48 83 C4 28 C3");
    static readonly SymDef RideOn = SymDef.Func("RideAnywhere_on", "C6 41 36 00 B0 00 90 48 83 C4 28 C3");
    static readonly byte[] RideOrig = new byte[] { 0x80, 0x79, 0x36, 0x00, 0x0F, 0x95, 0xC0 };
    static readonly byte[] RidePatch = new byte[] { 0xC6, 0x41, 0x36, 0x00, 0xB0, 0x00, 0x90 };

    FlagSwitches sw;
    UiCheck chkAnywhere, chkGravity, chkCollision;
    NoteLabel horseNote;
    bool syncing;
    long horse;                                   // the horse's character, found by looking for a ride module that says "I am a horse"
    DateTime lastSearch = DateTime.MinValue;
    readonly object horseLock = new object();

    public TorrentTool()
    {
        Name = "Torrent";
        Title = "Torrent";
        Subtitle = "Your horse: make it unkillable, summon it anywhere, let it fly through walls.";
        Icon = Ic.Horse;
    }

    public override SymDef[] Symbols { get { return new SymDef[] { GameTools.ChrDbgFlags, RideOff, RideOn }; } }

    public override void Build(Stack content)
    {
        sw = new FlagSwitches(Host);
        Kit kit = Host.Kit;
        Card c = kit.AddCard(content, "Torrent", "Mount Torrent first for No Gravity and No Map Collision: they are applied to the horse that is found in the world.", Ic.Horse);
        FlowRow r = kit.Row(c);
        sw.Add(r, "No Death", GameTools.FlagHorseNoDead, "Torrent cannot die (the table's PlayerHorseNoDead).");
        chkAnywhere = kit.Check(r, "Torrent Anywhere", false,
            "Lets you summon and ride Torrent in places where it is normally not allowed (the table's Ride Anywhere code patch).");
        chkAnywhere.CheckedChanged += delegate { if (!syncing) AnywhereToggled(); };
        chkGravity = kit.Check(r, "No Gravity", false, "Torrent floats: gravity is switched off for the horse.");
        chkGravity.CheckedChanged += delegate { if (!syncing) HorseSwitch("torrent.gravity", chkGravity, "No Gravity"); };
        chkCollision = kit.Check(r, "No Map Collision", false, "Torrent passes through the map (floors and walls).");
        chkCollision.CheckedChanged += delegate { if (!syncing) HorseSwitch("torrent.collision", chkCollision, "No Map Collision"); };
        r = kit.Row(c);
        horseNote = kit.Note(r, "");
        horseNote.Tone = Theme.TextDim;
        horseNote.NoteFont = Theme.Body;
    }

    // ------------------------------------------------------------------ Torrent Anywhere
    long RideSite(GameTools t)
    {
        long s = t.Sym(RideOff);
        if (s == 0) s = t.Sym(RideOn);
        return s;
    }

    void AnywhereToggled()
    {
        bool want = chkAnywhere.Checked;
        GameTools t = T;
        if (t == null) { Revert(chkAnywhere, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long s = RideSite(t);
        if (s == 0 || !t.G.WriteCode(s, want ? RidePatch : RideOrig))
        {
            Revert(chkAnywhere, want);
            Say("Torrent Anywhere: the ride-check code was not found in this game build (or could not be written).", "bad");
            return;
        }
        Say("Torrent Anywhere " + (want ? "ON." : "off."), null);
    }

    void Revert(UiCheck c, bool want)
    {
        syncing = true;
        try { c.Checked = !want; } finally { syncing = false; }
    }

    // ------------------------------------------------------------------ horse character
    static long Modules(GameTools t, long chr) { return chr == 0 ? 0 : t.G.ReadPtr(chr + t.W.O.Modules); }

    bool IsHorse(GameTools t, long chr)
    {
        if (chr == 0 || chr == t.W.PlayerChr) return false;
        long mods = Modules(t, chr); if (mods == 0) return false;
        long rm = t.G.ReadPtr(mods + 0xE8); if (rm == 0) return false;
        byte? h = t.G.ReadU8(rm + 0x33);                    // the table's "IsItAHorse?"
        return h.HasValue && h.Value == 1;
    }

    /// <summary>Finds the horse among the characters the game lists (the same list the NPC spawner uses). Cached; searched at most twice a second.</summary>
    long FindHorse(GameTools t)
    {
        lock (horseLock)
        {
            if (horse != 0 && IsHorse(t, horse)) return horse;
            horse = 0;
            if ((DateTime.UtcNow - lastSearch).TotalMilliseconds < 500) return 0;
            lastSearch = DateTime.UtcNow;
            long arr = t.W.CharArray;
            if (arr == 0) return 0;
            for (int i = 0; i < 64; i++)
            {
                long p = t.G.ReadPtr(arr + i * 0x10L);
                if (p != 0 && IsHorse(t, p)) { horse = p; break; }
            }
            return horse;
        }
    }

    void SetGravity(GameTools t, long h, bool off)
    {
        long mods = Modules(t, h); if (mods == 0) return;
        long phys = t.G.ReadPtr(mods + 0x68); if (phys == 0) return;
        byte? v = t.G.ReadU8(phys + 0x1D3);                   // the table's "Disable Gravity"
        if (v.HasValue && (v.Value != 0) != off) t.G.WriteU8(phys + 0x1D3, (byte)(off ? 1 : 0));
    }

    void SetCollision(GameTools t, long h, bool off)
    {
        long m = t.G.ReadPtr(h + 0x58); if (m == 0) return;
        byte? v = t.G.ReadU8(m + 0xF0);                       // the table's "Disable Map Collision" (bit 3)
        if (!v.HasValue) return;
        byte nv = off ? (byte)(v.Value | 0x08) : (byte)(v.Value & ~0x08);
        if (nv != v.Value) t.G.WriteU8(m + 0xF0, nv);
    }

    void HorseSwitch(string key, UiCheck chk, string text)
    {
        GameTools t = T;
        bool want = chk.Checked;
        if (t == null) { Revert(chk, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        bool gravity = key == "torrent.gravity";
        if (want)
            t.SetKeeper(key, delegate
            {
                long h = FindHorse(t);
                if (h == 0) return;
                if (gravity) SetGravity(t, h, true); else SetCollision(t, h, true);
            });
        else
        {
            t.SetKeeper(key, null);
            long h = FindHorse(t);
            if (h != 0) { if (gravity) SetGravity(t, h, false); else SetCollision(t, h, false); }
        }
        Say(text + (want ? " is ON (applies while Torrent is out)." : " is off."), null);
    }

    // ------------------------------------------------------------------ attach / tick
    public override void OnAttach(GameTools t)
    {
        t.Prewarm(Symbols);
        if (chkGravity != null && chkGravity.Checked) HorseSwitch("torrent.gravity", chkGravity, "No Gravity");
        if (chkCollision != null && chkCollision.Checked) HorseSwitch("torrent.collision", chkCollision, "No Map Collision");
    }

    public override void OnDetach() { lock (horseLock) { horse = 0; } }

    public override void OnClose()
    {
        GameTools t = T;
        if (t == null) return;
        t.SetKeeper("torrent.gravity", null);
        t.SetKeeper("torrent.collision", null);
    }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 != 0) return;
        if (sw != null) sw.Tick(t);
        syncing = true;
        try
        {
            long on = t.Peek(RideOn), off = t.Peek(RideOff);
            long s = off != 0 ? off : on;
            if (s != 0)
            {
                byte? b = t.G.ReadU8(s);
                if (b.HasValue)
                {
                    bool patched = b.Value == 0xC6;
                    if (patched != chkAnywhere.Checked) chkAnywhere.Checked = patched;
                }
            }
        }
        finally { syncing = false; }
        long h;
        lock (horseLock) { h = horse; }
        horseNote.Text = h != 0 ? "Torrent found in the world." : ((chkGravity.Checked || chkCollision.Checked) ? "Waiting for Torrent: mount or summon it." : "");
    }
}
