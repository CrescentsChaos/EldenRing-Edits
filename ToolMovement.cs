using System.Globalization;
using System.Runtime.InteropServices;

namespace ERNPCedits;

/// <summary>Keyboard state for No Clip (like the table's GetAsyncKeyState loop), only while the game window is in front.</summary>
internal static class KeyState
{
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

    public static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }

    public static bool GameInFront(int pid)
    {
        uint p;
        GetWindowThreadProcessId(GetForegroundWindow(), out p);
        return p == (uint)pid;
    }
}

/// <summary>The table's NoClip hooks: one stores the follow camera's address, the other stops the game from writing the player's
/// position while No Clip is on. Same signatures and logic as the table's "NoClip/Freecam" script.</summary>
internal sealed class NoClipHook
{
    const string PatCam = "F3 0F 10 93 60 01 00 00 F3 0F 10 9B";
    const string PatVec = "0F 11 43 70 C7 43 7C 00 00 80 3F";
    static readonly byte[] OrigCam = new byte[] { 0xF3, 0x0F, 0x10, 0x93, 0x60, 0x01, 0x00, 0x00 };
    static readonly byte[] OrigVec = new byte[] { 0x0F, 0x11, 0x43, 0x70, 0xC7, 0x43, 0x7C, 0x00, 0x00, 0x80, 0x3F };

    readonly Game g;
    long siteCam, siteVec, cave;                      // cave: +0 pCam (qword), +8 bNoClip (byte), +0x40 camera code, +0x100 vector code

    public NoClipHook(Game g) { this.g = g; }

    public bool Installed { get { return cave != 0; } }
    public long Camera { get { return cave == 0 ? 0 : g.ReadPtr(cave); } }

    public void SetActive(bool on) { if (cave != 0) g.WriteU8(cave + 8, (byte)(on ? 1 : 0)); }

    static bool Rel(long from, long to, out int rel)
    {
        long r = to - from;
        rel = (int)r;
        return r >= int.MinValue && r <= int.MaxValue;
    }

    /// <summary>Null = installed, else the reason it was not.</summary>
    public string Install(long wcmGlobal, int playerPtrOffset)
    {
        if (cave != 0) return null;
        List<long> a = Aob.Scan(g, PatCam, 2, false), b = Aob.Scan(g, PatVec, 2, false);
        if (a.Count == 0) return "No Clip: the camera code was not found in this game build.";
        if (b.Count == 0) return "No Clip: the position-write code was not found in this game build.";
        siteCam = a[0]; siteVec = b[0];
        long c = g.AllocNear(siteCam, 4096);
        if (c == 0) return "No Clip: could not allocate memory near eldenring.exe.";
        int rel;

        // camera hook:  mov [pCam],rbx / movss xmm2,[rbx+160] / jmp back
        List<byte> k1 = new List<byte>();
        k1.AddRange(new byte[] { 0x48, 0x89, 0x1D });
        if (!Rel(c + 0x40 + 7, c, out rel)) { g.Free(c); return "No Clip: hook out of range."; }
        k1.AddRange(BitConverter.GetBytes(rel));
        k1.AddRange(OrigCam);
        k1.Add(0xE9);
        if (!Rel(c + 0x40 + k1.Count + 4, siteCam + 8, out rel)) { g.Free(c); return "No Clip: hook out of range."; }
        k1.AddRange(BitConverter.GetBytes(rel));

        // vector hook: skip the game's write of the player's position while No Clip is on and rbx is the player's physics module
        List<byte> k2 = new List<byte>();
        List<int> fix = new List<int>();
        k2.Add(0x50);                                                                   // push rax
        k2.AddRange(new byte[] { 0x48, 0xB8 }); k2.AddRange(BitConverter.GetBytes(wcmGlobal));   // mov rax,&WorldChrMan
        k2.AddRange(new byte[] { 0x48, 0x8B, 0x00 });                                   // mov rax,[rax]
        k2.AddRange(new byte[] { 0x48, 0x85, 0xC0, 0x74, 0x00 }); fix.Add(k2.Count - 1);
        k2.AddRange(new byte[] { 0x48, 0x8B, 0x80 }); k2.AddRange(BitConverter.GetBytes(playerPtrOffset));   // mov rax,[rax+PlayerPtr]
        k2.AddRange(new byte[] { 0x48, 0x85, 0xC0, 0x74, 0x00 }); fix.Add(k2.Count - 1);
        k2.AddRange(new byte[] { 0x48, 0x8B, 0x00 });                                   // mov rax,[rax]  (player)
        k2.AddRange(new byte[] { 0x48, 0x85, 0xC0, 0x74, 0x00 }); fix.Add(k2.Count - 1);
        k2.AddRange(new byte[] { 0x48, 0x8B, 0x80, 0x90, 0x01, 0x00, 0x00 });           // mov rax,[rax+190]
        k2.AddRange(new byte[] { 0x48, 0x85, 0xC0, 0x74, 0x00 }); fix.Add(k2.Count - 1);
        k2.AddRange(new byte[] { 0x48, 0x8B, 0x40, 0x68 });                             // mov rax,[rax+68]
        k2.AddRange(new byte[] { 0x48, 0x39, 0xD8, 0x75, 0x00 }); fix.Add(k2.Count - 1);   // cmp rax,rbx / jne skip
        k2.AddRange(new byte[] { 0x48, 0xB8 }); k2.AddRange(BitConverter.GetBytes(c + 8));  // mov rax,&bNoClip
        k2.AddRange(new byte[] { 0x80, 0x38, 0x00, 0x74, 0x00 }); fix.Add(k2.Count - 1);   // cmp byte [rax],0 / je skip
        k2.Add(0x58);                                                                   // pop rax
        k2.AddRange(new byte[] { 0xC7, 0x43, 0x7C, 0x00, 0x00, 0x80, 0x3F });           // mov dword [rbx+7C],3F800000
        k2.Add(0xE9);
        if (!Rel(c + 0x100 + k2.Count + 4, siteVec + 11, out rel)) { g.Free(c); return "No Clip: hook out of range."; }
        k2.AddRange(BitConverter.GetBytes(rel));
        int skip = k2.Count;
        foreach (int pos in fix) k2[pos] = (byte)(skip - (pos + 1));
        k2.Add(0x58);                                                                   // skip: pop rax
        k2.AddRange(new byte[] { 0x0F, 0x11, 0x43, 0x70 });                             // movups [rbx+70],xmm0
        k2.AddRange(new byte[] { 0xC7, 0x43, 0x7C, 0x00, 0x00, 0x80, 0x3F });
        k2.Add(0xE9);
        if (!Rel(c + 0x100 + k2.Count + 4, siteVec + 11, out rel)) { g.Free(c); return "No Clip: hook out of range."; }
        k2.AddRange(BitConverter.GetBytes(rel));

        byte[] blob = new byte[0x100 + k2.Count];
        k1.CopyTo(blob, 0x40);
        k2.CopyTo(blob, 0x100);
        if (!g.Write(c, blob)) { g.Free(c); return "No Clip: could not write the hook code."; }

        byte[] j1 = new byte[8]; j1[0] = 0xE9;
        if (!Rel(siteCam + 5, c + 0x40, out rel)) { g.Free(c); return "No Clip: hook out of range."; }
        Array.Copy(BitConverter.GetBytes(rel), 0, j1, 1, 4); j1[5] = j1[6] = j1[7] = 0x90;
        byte[] j2 = new byte[11]; j2[0] = 0xE9;
        if (!Rel(siteVec + 5, c + 0x100, out rel)) { g.Free(c); return "No Clip: hook out of range."; }
        Array.Copy(BitConverter.GetBytes(rel), 0, j2, 1, 4);
        for (int i = 5; i < 11; i++) j2[i] = 0x90;
        cave = c;
        if (!g.WriteCode(siteCam, j1) || !g.WriteCode(siteVec, j2))
        {
            g.WriteCode(siteCam, OrigCam); g.WriteCode(siteVec, OrigVec);
            cave = 0; g.Free(c);
            return "No Clip: patching the game code failed.";
        }
        return null;
    }

    public void Uninstall()
    {
        if (cave == 0) return;
        g.WriteCode(siteCam, OrigCam);
        g.WriteCode(siteVec, OrigVec);
        Thread.Sleep(100);                                 // let a thread that is inside the cave leave it
        g.Free(cave);
        cave = 0;
    }
}

/// <summary>The "Movement" tab: No Gravity, No Map Collision, No Clip (WASD + Space / Ctrl, camera-relative, like the table) and
/// the Forward / +X -X +Y -Y +Z -Z nudge buttons. Free Camera and Player control come in a later part.</summary>
internal sealed class MovementTool : ToolPage
{
    UiCheck chkGravity, chkCollision, chkNoClip;
    TextBox stepBox, speedBox;
    NoteLabel posNote;
    bool syncing;
    NoClipHook clip;
    volatile bool clipRun;
    Thread clipThread;
    short clipSavedFlags;
    long clipPhys;
    float clipSpeed = 1f;

    public MovementTool()
    {
        Name = "Movement";
        Title = "Movement";
        Subtitle = "Gravity, collision, No Clip and quick position nudges for your character.";
        Icon = Ic.Move;
    }

    public override void Build(Stack content)
    {
        Kit kit = Host.Kit;
        Card c = kit.AddCard(content, "Movement", "Gravity and collision are read back from the game, so they show the real state.", Ic.Move);
        FlowRow r = kit.Row(c);
        chkGravity = kit.Check(r, "No Gravity", false, "You float: gravity is switched off for your character.");
        chkGravity.CheckedChanged += delegate { if (!syncing) GravityToggled(); };
        chkCollision = kit.Check(r, "No Map Collision", false, "You pass through floors and walls.");
        chkCollision.CheckedChanged += delegate { if (!syncing) CollisionToggled(); };
        chkNoClip = kit.Check(r, "No Clip", false,
            "Fly with W A S D, Space (up) and Ctrl (down), steered by the camera. Works while the game window is in front (the table's NoClip).");
        chkNoClip.CheckedChanged += delegate { if (!syncing) NoClipToggled(); };
        speedBox = kit.Field(r, "No Clip speed", "1", 110, "number", "How fast No Clip flies (the table's Speed, default 1). Takes effect at once.");

        Card cn = kit.AddCard(content, "Nudge", "Moves your character by the step below. Hold Ctrl (x5), Shift (x20) or Alt (x100) while clicking to go further.", Ic.Bring);
        r = kit.Row(cn);
        stepBox = kit.Field(r, "Step (metres)", "2", 110, "number", "How far one click moves you.");
        UiButton fwd = kit.Button(r, "Forward", BtnKind.Primary, 0, null, "Moves you in the direction your character is facing.");
        fwd.Click += delegate { Nudge("f"); };
        r = kit.Row(cn);
        string[] names = new string[] { "+X", "-X", "+Y", "-Y", "+Z", "-Z" };
        string[] tips = new string[] { "Along the X axis.", "Against the X axis.", "Up.", "Down.", "Along the Z axis.", "Against the Z axis." };
        for (int i = 0; i < names.Length; i++)
        {
            string code = names[i];
            UiButton b = kit.Button(r, names[i], BtnKind.Secondary, 0, null, tips[i]);
            b.Click += delegate { Nudge(code); };
        }
        r = kit.Row(cn);
        posNote = kit.Note(r, "");
        posNote.Tone = Theme.TextDim;
        posNote.NoteFont = Theme.Body;
    }

    // ------------------------------------------------------------------ player structures
    static long Phys(GameTools t)
    {
        long chr = t.W.PlayerChr; if (chr == 0) return 0;
        long mods = t.G.ReadPtr(chr + t.W.O.Modules); if (mods == 0) return 0;
        return t.G.ReadPtr(mods + 0x68);
    }

    static long Mod58(GameTools t)
    {
        long chr = t.W.PlayerChr; if (chr == 0) return 0;
        return t.G.ReadPtr(chr + 0x58);
    }

    void Revert(UiCheck c, bool want)
    {
        syncing = true;
        try { c.Checked = !want; } finally { syncing = false; }
    }

    bool Ready(out GameTools t)
    {
        t = T;
        if (t == null) { Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return false; }
        if (t.W.PlayerChr == 0) { Say("Load into the game world first.", "bad"); return false; }
        return true;
    }

    // ------------------------------------------------------------------ gravity / collision
    void GravityToggled()
    {
        bool want = chkGravity.Checked;
        GameTools t;
        if (!Ready(out t)) { Revert(chkGravity, want); return; }
        long p = Phys(t);
        if (p == 0 || !t.G.WriteU8(p + 0x1D3, (byte)(want ? 1 : 0))) { Revert(chkGravity, want); Say("No Gravity could not be changed.", "bad"); return; }
        Say("No Gravity " + (want ? "ON." : "off."), null);
    }

    void CollisionToggled()
    {
        bool want = chkCollision.Checked;
        GameTools t;
        if (!Ready(out t)) { Revert(chkCollision, want); return; }
        long m = Mod58(t);
        byte? v = m == 0 ? (byte?)null : t.G.ReadU8(m + 0xF0);
        if (!v.HasValue) { Revert(chkCollision, want); Say("No Map Collision could not be read from the game.", "bad"); return; }
        byte nv = want ? (byte)(v.Value | 0x08) : (byte)(v.Value & ~0x08);
        if (!t.G.WriteU8(m + 0xF0, nv)) { Revert(chkCollision, want); Say("No Map Collision could not be changed.", "bad"); return; }
        Say("No Map Collision " + (want ? "ON." : "off."), null);
    }

    // ------------------------------------------------------------------ No Clip
    void NoClipToggled()
    {
        bool want = chkNoClip.Checked;
        GameTools t;
        if (!Ready(out t)) { Revert(chkNoClip, want); return; }
        if (want)
        {
            if (clip == null) clip = new NoClipHook(t.G);
            string err = clip.Install(t.W.WorldChrManAddr, t.W.O.PlayerPtr);
            if (err != null) { Revert(chkNoClip, want); Say(err, "bad"); return; }
            clipPhys = Phys(t);
            short? f = clipPhys == 0 ? (short?)null : t.G.ReadI16(clipPhys + 0x92);
            clipSavedFlags = f ?? 0;
            clip.SetActive(true);
            clipRun = true;
            clipThread = new Thread(delegate () { ClipLoop(t); });
            clipThread.IsBackground = true;
            clipThread.Start();
            Say("No Clip ON: fly with W A S D, Space and Ctrl (game window in front).", null);
        }
        else
        {
            StopClip(t);
            Say("No Clip off.", null);
        }
    }

    void StopClip(GameTools t)
    {
        clipRun = false;
        Thread th = clipThread;
        if (th != null) { try { th.Join(500); } catch (Exception) { } }
        if (clip != null)
        {
            clip.SetActive(false);
            try { if (clipPhys != 0 && t != null) t.G.WriteI16(clipPhys + 0x92, clipSavedFlags); } catch (Exception) { }
            clip.Uninstall();
        }
    }

    void ClipLoop(GameTools t)
    {
        while (clipRun)
        {
            try
            {
                Thread.Sleep(16);
                long phys = Phys(t);
                long cam = clip != null ? clip.Camera : 0;
                if (phys == 0 || cam == 0) continue;
                if (phys != clipPhys) clipPhys = phys;
                t.G.WriteI16(phys + 0x92, 0x0101);                         // the table's "mov word [rsi+92],0101"
                if (!KeyState.GameInFront(t.G.Proc.Id)) continue;
                float? yaw = t.G.ReadF32(cam + 0x15C), pitch = t.G.ReadF32(cam + 0x160);
                float? x = t.G.ReadF32(phys + 0x70), h = t.G.ReadF32(phys + 0x74), z = t.G.ReadF32(phys + 0x78);
                if (yaw == null || pitch == null || x == null || h == null || z == null) continue;
                float s = clipSpeed / 10f;
                double hor = yaw.Value, ver = pitch.Value;
                double nx = x.Value, nh = h.Value, nz = z.Value;
                bool moved = false;
                if (KeyState.Down(0x57)) { nx += Math.Sin(hor) * s; nh -= Math.Sin(ver) * s; nz += Math.Cos(hor) * s; moved = true; }      // W
                if (KeyState.Down(0x53)) { nx -= Math.Sin(hor) * s; nh += Math.Sin(ver) * s; nz -= Math.Cos(hor) * s; moved = true; }      // S
                double side = hor - Math.PI / 2;
                if (KeyState.Down(0x41)) { nx += Math.Sin(side) * s; nz += Math.Cos(side) * s; moved = true; }                              // A
                if (KeyState.Down(0x44)) { nx -= Math.Sin(side) * s; nz -= Math.Cos(side) * s; moved = true; }                              // D
                if (KeyState.Down(0x20)) { nh += s; moved = true; }                                                                         // Space
                if (KeyState.Down(0x11)) { nh -= s; moved = true; }                                                                         // Ctrl
                if (moved)
                {
                    t.G.WriteF32(phys + 0x70, (float)nx);
                    t.G.WriteF32(phys + 0x74, (float)nh);
                    t.G.WriteF32(phys + 0x78, (float)nz);
                }
            }
            catch (Exception) { }
        }
    }

    // ------------------------------------------------------------------ nudge
    void Nudge(string dir)
    {
        GameTools t;
        if (!Ready(out t)) return;
        double? step = MainForm.ParseNum(stepBox.Text);
        if (!step.HasValue || step.Value <= 0 || step.Value > 100000) { Say("Type a step in metres (a number above 0) first.", "bad"); return; }
        double d = step.Value;
        Keys mod = Control.ModifierKeys;
        if ((mod & Keys.Alt) == Keys.Alt) d *= 100; else if ((mod & Keys.Shift) == Keys.Shift) d *= 20; else if ((mod & Keys.Control) == Keys.Control) d *= 5;
        long p = Phys(t);
        if (p == 0) { Say("Could not find your character's position.", "bad"); return; }
        float? x = t.G.ReadF32(p + 0x70), h = t.G.ReadF32(p + 0x74), z = t.G.ReadF32(p + 0x78);
        if (x == null || h == null || z == null) { Say("Could not read your position.", "bad"); return; }
        double nx = x.Value, nh = h.Value, nz = z.Value;
        switch (dir)
        {
            case "+X": nx += d; break;
            case "-X": nx -= d; break;
            case "+Y": nh += d; break;
            case "-Y": nh -= d; break;
            case "+Z": nz += d; break;
            case "-Z": nz -= d; break;
            default:
                float? cs = t.G.ReadF32(p + 0x54), sn = t.G.ReadF32(p + 0x5C);      // cos / sin of half the facing angle
                if (cs == null || sn == null) { Say("Could not read the direction you are facing.", "bad"); return; }
                double az = 2.0 * Math.Atan2(sn.Value, cs.Value);
                nx += Math.Sin(az) * d; nz += Math.Cos(az) * d;
                break;
        }
        t.G.WriteF32(p + 0x70, (float)nx);
        t.G.WriteF32(p + 0x74, (float)nh);
        t.G.WriteF32(p + 0x78, (float)nz);
        Say("Moved " + dir + " by " + d.ToString("0.#", CultureInfo.InvariantCulture) + " m.", null);
    }

    // ------------------------------------------------------------------ attach / tick
    public override void OnDetach()
    {
        if (clipRun || (clip != null && clip.Installed)) { syncing = true; try { chkNoClip.Checked = false; } finally { syncing = false; } }
        clipRun = false;
        clip = null;
    }

    public override void OnClose()
    {
        GameTools t = T;
        try { if (clipRun || (clip != null && clip.Installed)) StopClip(t); } catch (Exception) { }
    }

    public override void Tick(GameTools t, int tick)
    {
        double? sp = MainForm.ParseNum(speedBox.Text);
        if (sp.HasValue && sp.Value > 0 && sp.Value < 1000) clipSpeed = (float)sp.Value;
        if (tick % 5 != 0) return;
        syncing = true;
        try
        {
            long p = Phys(t);
            if (p != 0)
            {
                byte? g = t.G.ReadU8(p + 0x1D3);
                if (g.HasValue && (g.Value != 0) != chkGravity.Checked) chkGravity.Checked = g.Value != 0;
                float? x = t.G.ReadF32(p + 0x70), y = t.G.ReadF32(p + 0x74), z = t.G.ReadF32(p + 0x78);
                if (x.HasValue && y.HasValue && z.HasValue)
                    posNote.Text = string.Format(CultureInfo.InvariantCulture, "Position   X {0:0.0}    Y (height) {1:0.0}    Z {2:0.0}", x.Value, y.Value, z.Value);
            }
            else posNote.Text = "Load into the game world to see your position.";
            long m = Mod58(t);
            if (m != 0)
            {
                byte? v = t.G.ReadU8(m + 0xF0);
                if (v.HasValue && ((v.Value & 0x08) != 0) != chkCollision.Checked) chkCollision.Checked = (v.Value & 0x08) != 0;
            }
        }
        finally { syncing = false; }
    }
}
