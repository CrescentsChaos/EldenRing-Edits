namespace ERNPCedits;

/// <summary>The table's "Hit Collision Display" code patch (Phokz), ported like Torrent Anywhere: one byte in the game's code is changed
/// in place and put back when switched off or when ERedits closes.
///   original   mov byte ptr [rbx+0D78],FF        C6 83 78 0D 00 00 FF     (no collision display)
///   patched    mov byte ptr [rbx+0D78],01 / 02   C6 83 78 0D 00 00 01/02  (01 = blue = mesh A, 02 = green = mesh B)
/// The 7th byte is the table's "Color" field. The game code just before the site writes 01 / 02 for its own two display flags,
/// so 01 and 02 are the game's two collision displays.</summary>
internal static class CollisionPatch
{
    // The table's own signature is only the 7 bytes "C6 83 78 0D 00 00 FF". The code that follows that instruction (taken from the table's
    // own listing of it) is added here, and the last byte is a wildcard so the same pattern finds the site whether it is patched or not.
    // If a game update changes the code around it, nothing is patched and the tab says so - writing to a wrong place could crash the game.
    public static readonly SymDef Code = SymDef.Func("HitCollision",
        "C6 83 78 0D 00 00 ?? F3 41 0F 10 4E 08 48 8B 8B 60 0D 00 00");

    public static long Site(GameTools t, bool scan)
    {
        return scan ? t.Sym(Code) : t.Peek(Code);
    }

    static bool LooksRight(GameTools t, long site)
    {
        byte[] b = t.G.Read(site, 7);
        return b != null && b[0] == 0xC6 && b[1] == 0x83 && b[2] == 0x78 && b[3] == 0x0D && b[4] == 0x00 && b[5] == 0x00;
    }

    /// <summary>0 = off, 1 = blue (A), 2 = green (B), -1 = unknown.</summary>
    public static int Mode(GameTools t, long site)
    {
        if (!LooksRight(t, site)) return -1;
        byte? v = t.G.ReadU8(site + 6);
        if (!v.HasValue) return -1;
        if (v.Value == 0xFF) return 0;
        if (v.Value == 1 || v.Value == 2) return v.Value;
        return -1;
    }

    public static bool Set(GameTools t, long site, int mode)
    {
        if (!LooksRight(t, site)) return false;
        byte b = mode == 1 ? (byte)1 : (mode == 2 ? (byte)2 : (byte)0xFF);
        return t.G.WriteCode(site + 6, new byte[] { b });
    }
}

/// <summary>The "Mesh Viewers" tab: Character Mesh, Collision Mesh A / B with Change Colours, and Hide Models.</summary>
internal sealed class MeshViewersTool : ToolPage
{
    // Hide Models writes 0 to these draw-group bytes (offsets from GroupMask): Show Map, every Show Geom Lv, Show Chr and Show Grass
    static readonly int[] HideOffsets = new int[] { -8, -7, -6, -5, -4, -3, -2, -1, 0, 1, 2, 3, 4, 8 };

    // Hide my character only: the table's "Model depth (Character Size)" - three floats (x, height, z) at [character + 58] + 2D4 / 2D8 / 2DC -
    // is written to a tiny value for the player's character alone. The game resets it on some animations (and a new character appears after a
    // teleport or a load), so a keeper writes it again about 40 times a second. The original values are put back when unticked / on close.
    const int SizeBase = 0x2D4;
    const float HiddenSize = 0.0001f;
    const string PlayerKeeper = "meshviewers.hideplayer";
    readonly float[] playerSize = new float[] { 1f, 1f, 1f };
    volatile bool playerHidden;

    DrawSwitches sw;
    UiCheck chkA, chkB, chkHide, chkHidePlayer;
    bool syncing;
    bool patchedByUs;
    readonly Dictionary<int, byte> hidden = new Dictionary<int, byte>();

    public MeshViewersTool()
    {
        Name = "Mesh Viewers";
        Title = "Mesh Viewers";
        Subtitle = "Draw character and collision meshes, and hide the normal models so the meshes stand out.";
        Icon = Ic.Mesh;
    }

    public override SymDef[] Symbols
    {
        get
        {
            return new SymDef[] { DrawSyms.ChrDbg, DrawSyms.GroupMaskA, DrawSyms.GroupMaskB, CollisionPatch.Code };
        }
    }

    public override void Build(Stack content)
    {
        sw = new DrawSwitches(Host);
        Kit kit = Host.Kit;

        Card cc = kit.AddCard(content, "Character mesh", "Draws the hit shape of every character.", Ic.Mesh);
        FlowRow r = kit.Row(cc);
        sw.Add(r, "Character Mesh", delegate (GameTools t, bool scan) { return DrawSyms.Field(t, DrawSyms.ChrDbg, 0x66, scan); },
            "Draws the hit shape of every character (the table's ChrDbg > All Draw Hit, CHR_DBG +66).");

        Card cm = kit.AddCard(content, "Collision meshes", "The game draws one collision display at a time: A (blue) or B (green). This is the table's Hit Collision Display code patch; it is put back when you untick it or close ERedits.", Ic.Mesh);
        r = kit.Row(cm);
        chkA = kit.Check(r, "Collision Mesh A", false, "Draws the map's collision in blue (the table's Hit Collision Display with Color = Blue).");
        chkA.CheckedChanged += delegate { CollisionToggled(chkA, 1); };
        chkB = kit.Check(r, "Collision Mesh B", false, "Draws the map's collision in green (the table's Hit Collision Display with Color = Green).");
        chkB.CheckedChanged += delegate { CollisionToggled(chkB, 2); };
        UiButton swap = kit.Button(r, "Change Colours", BtnKind.Secondary, 0, null,
            "Switches the collision display between blue (A) and green (B). Turn one of them on first.");
        swap.Click += delegate { ChangeColours(); };

        Card ch = kit.AddCard(content, "Hide models", "Hides the normal models so only the debug drawing is left. Your character can disappear too.", Ic.Eye);
        r = kit.Row(ch);
        chkHide = kit.Check(r, "Hide Models", false,
            "Sets the table's draw-group bytes Show Map, Show Geom Lv1 - Lv11, Show Chr and Show Grass to 0 and puts them back when unticked.");
        chkHide.CheckedChanged += delegate { HideToggled(); };
        chkHidePlayer = kit.Check(r, "Hide my character only", false,
            "Hides only your own character's model (enemies, NPCs, summons and the map stay visible). It shrinks your character's model with the table's \"Model depth (Character Size)\" values and keeps them there; unticking puts the old size back. Load into the world first.");
        chkHidePlayer.CheckedChanged += delegate { HidePlayerToggled(); };

        Card cg = kit.AddCard(content, "Draw groups", "Every draw-group byte of the table's GroupMask/Hitbox by Pavuk. Ticked = the byte is not 0 (shown). Use these to hide or show one kind of thing.", Ic.Sliders);
        r = kit.Row(cg);
        for (int i = 0; i < DrawSyms.GroupNames.Length; i++)
        {
            int off = i - 9;
            sw.Add(r, DrawSyms.GroupNames[i], delegate (GameTools t, bool scan) { return DrawSyms.Mask(t, off, scan); },
                "The table's \"" + DrawSyms.GroupNames[i] + "\" (GroupMask " + (off < 0 ? "-" + (-off) : "+" + off) + ").");
        }
    }

    void Revert(UiCheck c, bool want)
    {
        syncing = true;
        try { c.Checked = !want; } finally { syncing = false; }
    }

    // ------------------------------------------------------------------ collision meshes
    void ShowModeInBoxes(int mode)
    {
        syncing = true;
        try { chkA.Checked = mode == 1; chkB.Checked = mode == 2; }
        finally { syncing = false; }
    }

    void CollisionToggled(UiCheck me, int mode)
    {
        if (syncing) return;
        bool want = me.Checked;
        GameTools t = T;
        if (t == null) { Revert(me, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long site = CollisionPatch.Site(t, true);
        if (site == 0) { Revert(me, want); Say("Collision Mesh: the display code was not found in this game build.", "bad"); return; }
        int target = want ? mode : 0;
        if (!CollisionPatch.Set(t, site, target))
        {
            Revert(me, want);
            Say("Collision Mesh could not be changed: the game code at the expected place is not what the table expects.", "bad");
            return;
        }
        patchedByUs = true;
        ShowModeInBoxes(target);
        Say(target == 0 ? "Collision mesh display is off." : (target == 1 ? "Collision Mesh A (blue) is ON." : "Collision Mesh B (green) is ON."), null);
    }

    void ChangeColours()
    {
        GameTools t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long site = CollisionPatch.Site(t, true);
        if (site == 0) { Say("Collision Mesh: the display code was not found in this game build.", "bad"); return; }
        int now = CollisionPatch.Mode(t, site);
        if (now != 1 && now != 2) { Say("Turn Collision Mesh A or B on first, then Change Colours switches between them.", "bad"); return; }
        int next = now == 1 ? 2 : 1;
        if (!CollisionPatch.Set(t, site, next)) { Say("Change Colours could not write to the game code.", "bad"); return; }
        patchedByUs = true;
        ShowModeInBoxes(next);
        Say(next == 1 ? "Collision mesh is now blue (A)." : "Collision mesh is now green (B).", null);
    }

    // ------------------------------------------------------------------ hide models
    void HideToggled()
    {
        if (syncing) return;
        bool want = chkHide.Checked;
        GameTools t = T;
        if (t == null) { Revert(chkHide, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long gm = DrawSyms.Mask(t, 0, true);
        if (gm == 0) { Revert(chkHide, want); Say("Hide Models: the draw-group bytes were not found in this game build.", "bad"); return; }
        bool ok = true;
        if (want)
        {
            hidden.Clear();
            foreach (int off in HideOffsets)
            {
                byte? v = t.G.ReadU8(gm + off);
                if (!v.HasValue) { ok = false; continue; }
                if (v.Value != 0) hidden[off] = v.Value;                 // remember only what is shown now
                if (!t.G.WriteU8(gm + off, 0)) ok = false;
            }
        }
        else
        {
            if (hidden.Count == 0)
            {
                foreach (int off in HideOffsets) if (!t.G.WriteU8(gm + off, 1)) ok = false;
            }
            else
            {
                foreach (KeyValuePair<int, byte> kv in hidden) if (!t.G.WriteU8(gm + kv.Key, kv.Value)) ok = false;
            }
            hidden.Clear();
        }
        Say(ok ? ("Hide Models " + (want ? "ON." : "off.")) : ("Hide Models " + (want ? "ON" : "off") + ", but some bytes could not be read or written."), ok ? null : "bad");
    }

    // ------------------------------------------------------------------ hide my character only
    static long ModelOf(GameTools t, long chr)
    {
        return chr == 0 ? 0 : t.G.ReadPtr(chr + 0x58);
    }

    void HidePlayerToggled()
    {
        if (syncing) return;
        bool want = chkHidePlayer.Checked;
        GameTools t = T;
        if (t == null) { Revert(chkHidePlayer, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        long chr = t.W.PlayerChr;
        long m = ModelOf(t, chr);
        if (m == 0) { Revert(chkHidePlayer, want); Say("Hide my character: load into the game world first (your character's model was not found).", "bad"); return; }
        if (want)
        {
            float[] now = new float[3];
            for (int i = 0; i < 3; i++)
            {
                float? v = t.G.ReadF32(m + SizeBase + 4 * i);
                if (!v.HasValue) { Revert(chkHidePlayer, want); Say("Hide my character: the model size could not be read.", "bad"); return; }
                now[i] = v.Value;
            }
            if (!playerHidden)                                       // keep the real size, never the already-shrunk one
                for (int i = 0; i < 3; i++) playerSize[i] = (now[i] > 0.01f && now[i] < 100f) ? now[i] : 1f;
            playerHidden = true;
            t.SetKeeper(PlayerKeeper, delegate { KeepPlayerHidden(t); });
            KeepPlayerHidden(t);
            Say("Your character is hidden (only your model; everything else is drawn as usual).", null);
        }
        else
        {
            playerHidden = false;
            t.SetKeeper(PlayerKeeper, null);
            RestorePlayerSize(t);
            Say("Your character is visible again.", null);
        }
    }

    void KeepPlayerHidden(GameTools t)
    {
        if (!playerHidden) return;
        long m = ModelOf(t, t.W.PlayerChr);
        if (m == 0) return;                                          // teleport / loading screen: try again next time
        for (int i = 0; i < 3; i++)
        {
            long a = m + SizeBase + 4 * i;
            float? v = t.G.ReadF32(a);
            if (!v.HasValue || Math.Abs(v.Value - HiddenSize) > 0.00001f) t.G.WriteF32(a, HiddenSize);
        }
    }

    void RestorePlayerSize(GameTools t)
    {
        long m = ModelOf(t, t.W.PlayerChr);
        if (m == 0) return;
        for (int i = 0; i < 3; i++) t.G.WriteF32(m + SizeBase + 4 * i, playerSize[i]);
    }

    // ------------------------------------------------------------------ attach / tick / close
    public override void OnAttach(GameTools t) { t.Prewarm(Symbols); }

    public override void OnDetach()
    {
        patchedByUs = false;
        playerHidden = false;
        hidden.Clear();
    }

    public override void OnClose()
    {
        GameTools t = T;
        if (t == null) return;
        try
        {
            if (playerHidden)
            {
                playerHidden = false;
                t.SetKeeper(PlayerKeeper, null);
                RestorePlayerSize(t);
            }
        }
        catch (Exception) { }
        try
        {
            long site = CollisionPatch.Site(t, false);
            if (site != 0 && patchedByUs && CollisionPatch.Mode(t, site) > 0) CollisionPatch.Set(t, site, 0);
        }
        catch (Exception) { }
        try
        {
            if (chkHide != null && chkHide.Checked)
            {
                long gm = DrawSyms.Mask(t, 0, false);
                if (gm != 0)
                {
                    if (hidden.Count == 0) { foreach (int off in HideOffsets) t.G.WriteU8(gm + off, 1); }
                    else { foreach (KeyValuePair<int, byte> kv in hidden) t.G.WriteU8(gm + kv.Key, kv.Value); }
                }
            }
        }
        catch (Exception) { }
    }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 != 0) return;
        if (sw != null) sw.Tick(t);
        syncing = true;
        try
        {
            if (chkHidePlayer.Checked != playerHidden) chkHidePlayer.Checked = playerHidden;
            long site = CollisionPatch.Site(t, false);
            if (site != 0)
            {
                int mode = CollisionPatch.Mode(t, site);
                if (mode >= 0)
                {
                    if (chkA.Checked != (mode == 1)) chkA.Checked = mode == 1;
                    if (chkB.Checked != (mode == 2)) chkB.Checked = mode == 2;
                }
            }
            long gm = DrawSyms.Mask(t, 0, false);
            if (gm != 0)
            {
                bool all = true, readOk = true;
                foreach (int off in HideOffsets)
                {
                    byte? v = t.G.ReadU8(gm + off);
                    if (!v.HasValue) { readOk = false; break; }
                    if (v.Value != 0) all = false;
                }
                if (readOk && all != chkHide.Checked) chkHide.Checked = all;
            }
        }
        finally { syncing = false; }
    }
}
