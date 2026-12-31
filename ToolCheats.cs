using System.Globalization;
using System.Text;

namespace ERNPCedits;

/// <summary>A very small x64 assembler for the code caves: raw bytes, labels, rel32 jumps / conditional jumps and rip-relative operands.</summary>
internal sealed class Asm
{
    sealed class Fix
    {
        public int At, End;                 // position of the rel32, position right after the whole instruction
        public string Label;
        public long Abs;
    }

    readonly List<byte> b = new List<byte>();
    readonly Dictionary<string, int> labels = new Dictionary<string, int>();
    readonly List<Fix> fixes = new List<Fix>();
    readonly long baseAddr;

    public Asm(long baseAddr) { this.baseAddr = baseAddr; }

    public int Pos { get { return b.Count; } }

    public Asm Raw(params byte[] x) { b.AddRange(x); return this; }
    public Asm Mark(string name) { labels[name] = b.Count; return this; }
    public int PosOf(string name) { int p; return labels.TryGetValue(name, out p) ? p : -1; }
    public Asm Df(float v) { b.AddRange(BitConverter.GetBytes(v)); return this; }

    /// <summary>A rel32 that points at a label inside this cave. `tail` = bytes of the instruction that follow the rel32 (an immediate).</summary>
    public Asm Rel(string label, int tail)
    {
        Fix f = new Fix();
        f.At = b.Count; f.End = b.Count + 4 + tail; f.Label = label;
        fixes.Add(f);
        b.AddRange(new byte[4]);
        return this;
    }

    /// <summary>A rel32 that points at an absolute address (a global, or back into the game's code).</summary>
    public Asm RelAbs(long target, int tail)
    {
        Fix f = new Fix();
        f.At = b.Count; f.End = b.Count + 4 + tail; f.Abs = target;
        fixes.Add(f);
        b.AddRange(new byte[4]);
        return this;
    }

    public Asm Jmp(string label) { Raw(0xE9); return Rel(label, 0); }
    public Asm Jcc(byte cc, string label) { Raw(0x0F, cc); return Rel(label, 0); }       // 84 je, 85 jne, 82 jb, 8C jl
    public Asm JmpAbs(long target) { Raw(0xE9); return RelAbs(target, 0); }

    /// <summary>The finished code, or null when a jump does not fit in 32 bits / a label is missing.</summary>
    public byte[] ToArray()
    {
        byte[] r = b.ToArray();
        foreach (Fix f in fixes)
        {
            long target;
            if (f.Label != null)
            {
                int p;
                if (!labels.TryGetValue(f.Label, out p)) return null;
                target = baseAddr + p;
            }
            else target = f.Abs;
            long rel = target - (baseAddr + f.End);
            if (rel < int.MinValue || rel > int.MaxValue) return null;
            Array.Copy(BitConverter.GetBytes((int)rel), 0, r, f.At, 4);
        }
        return r;
    }
}

/// <summary>The "Cheats" tab: the table's player cheats that are not plain CHR_DBG flags, ported from the Hexinton table's scripts
/// (No Weight, Unlimited Arrows / Physick, Super Poise, parry helpers, No Hitbox / Reflect, infinite jumps, spirit ashes anywhere,
/// resistances, apply effect, play animation, bullet spawn, eyes / frenzy flags, change class).
/// Code patches are written like the table's [ENABLE] / [DISABLE]: the original bytes are saved and put back when the switch is turned
/// off and when ERedits closes. Every signature is the table's own; if this game build differs the switch says so and changes nothing.</summary>
internal sealed class CheatsTool : ToolPage
{
    // ---------------------------------------------------------------- signatures (the table's AOBs)
    static readonly SymDef SNoWeight = SymDef.Func("Cheat_NoWeight", "FF C3 83 FB ?? 7C ?? 4C 8D 5C 24");
    static readonly SymDef SSuperPoise = SymDef.Func("Cheat_SuperPoise", "F3 0F 10 40 ?? EB ?? 0F 57 C0 F3 0F 58 F0");
    static readonly SymDef SPhysick = SymDef.Func("Cheat_Physick", "F3 0F 11 43 ?? 48 8D 4B ?? E8 ?? ?? ?? ?? 80 63");
    static readonly SymDef SEasyParry1 = SymDef.Func("Cheat_EasyParry1", "4C 89 61 ?? C1 E0 ?? 09 81 ?? ?? ?? ?? 0F 10 05");
    static readonly SymDef SEasyParry2 = SymDef.Func("Cheat_EasyParry2", "49 8B 8E ?? ?? ?? ?? 48 8B 41 ?? F6 40");
    static readonly SymDef SGlobalParry = SymDef.Func("Cheat_GlobalParry",
        "0F B6 1D ?? ?? ?? ?? 48 8B 86 90 01 00 00 48 8B 48 08 48 8B 41 40 48 C1 E8 24 A8 01 74 09");
    static readonly SymDef SAutoParry = SymDef.Func("Cheat_AutoParry", "48 8B 86 90 01 00 00 48 8B 48 08 48");
    static readonly SymDef SOnAttack = SymDef.Func("Cheat_OnAttack", "45 0F B6 CE 4C 8B C3 48 8B D6 48 8B CF E8");
    static readonly SymDef SHorseJump = SymDef.Func("Cheat_HorseJump", "88 87 ?? ?? ?? ?? 48 8B 83 ?? ?? ?? ?? 48 8B 48 ?? 80 B9");
    static readonly SymDef SHorseJump2 = SymDef.Func("Cheat_HorseJump2", "88 87 ?? ?? ?? ?? 48 8B 83 ?? ?? ?? ?? 48 8B 48 ?? E8 ?? ?? ?? ?? 88 87");
    static readonly SymDef SInfJump = SymDef.Func("Cheat_InfJump", "83 EC ?? 80 B9 D1 01 00 00 00 74 ?? 48");
    static readonly SymDef SSpiritAnywhere = SymDef.Func("Cheat_SpiritAnywhere", "48 8B 47 ?? F3 0F 10 90 ?? ?? ?? ?? 0F 2F D0");
    static readonly SymDef SApplyEffect = SymDef.Func("Cheat_ApplyEffectFn",
        "48 89 6C 24 10 48 89 74 24 18 57 41 56 41 57 48 83 EC 60 0F B6 84 24 B0 00 00 00 49 8B F1 88 44 24 20 4D 8B F0 8B EA 4C 8B F9 E8 ?? ?? ?? ?? 84 C0 0F 84 ?? ?? ?? ?? 48 83 CF FF 48 89 9C 24 80 00 00 00 48 8B DF");
    static readonly SymDef SPlayAnim = SymDef.Func("Cheat_PlayAnimFn", "74 ?? 48 85 D2 74 ?? 48 8D 4C 24 50");        // the function starts 0xD bytes before the match
    static readonly SymDef SBulletSpawn = SymDef.Func("Cheat_BulletSpawnFn", "40 53 55 56 57 48 81 EC 98 07 00 00 48 C7 44 24 ?? ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4");
    static readonly SymDef SBulletMan = SymDef.Global("Bullet_Man",
        "48 8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8D 44 24 ?? 48 89 44 24 ?? 48 89 7C 24 ?? C7 44 24 ?? ?? ?? ?? ?? 48", 3, 7);
    static readonly SymDef SEventFlagMan = SymDef.Global("EventFlagMan", "48 8B 3D ???????? 48 85 FF ???? 32 C0 E9", 3, 7);

    // resistance module floats ([[player modules]+20] + offset): "Immunity Max (Poison)" ... the table's Resistance Multipliers
    static readonly string[] ResNames = new string[] { "Poison", "Scarlet Rot", "Hemorrhage", "Frostbite", "Sleep", "Madness", "Deathblight" };
    static readonly int[] ResOff = new int[] { 0x9C, 0xA0, 0xA4, 0xAC, 0xB0, 0xB4, 0xA8 };

    sealed class Hook
    {
        public long Site, Mem;
        public byte[] Orig;
        public bool On;
    }

    sealed class ClassPreset
    {
        public string Name;
        public int Class, Level;
        public int[] Stats = new int[8];            // vigor, mind, endurance, strength, dexterity, intelligence, faith, arcane
    }

    readonly Dictionary<string, Hook> hooks = new Dictionary<string, Hook>();
    readonly List<UiCheck> hookChecks = new List<UiCheck>();
    readonly List<ClassPreset> classes = new List<ClassPreset>();
    FlagSwitches sw;
    UiCheck chkNoHitbox, chkReflect, chkNeverBuild;
    UiCheck chkDragon, chkBlood, chkFrenzyBody, chkFrenzyEyes, chkGlobalParry;
    readonly TextBox[] resBox = new TextBox[7];
    TextBox resMult, effectId, animName, bulletId, bulletUp;
    UiCombo classBox;
    NoteLabel classNote;
    bool syncing;
    long globalParryAddr, easy2Site;
    long reflectAddr;

    public CheatsTool()
    {
        Name = "Cheats";
        Title = "Cheats";
        Subtitle = "No Weight, unlimited arrows and physick, parry helpers, No Hitbox, spirit ashes anywhere, effects, bullets, class change ...";
        Icon = Ic.Sliders;
    }

    public override SymDef[] Symbols
    {
        get
        {
            return new SymDef[] { GameTools.ChrDbgFlags, GameTools.GameDataMan, SNoWeight, SSuperPoise, SPhysick, SEasyParry1, SEasyParry2, SGlobalParry,
                SAutoParry, SOnAttack, SHorseJump, SHorseJump2, SInfJump, SSpiritAnywhere, SApplyEffect, SPlayAnim, SBulletSpawn, SBulletMan, SEventFlagMan };
        }
    }

    // ================================================================== layout
    public override void Build(Stack content)
    {
        sw = new FlagSwitches(Host);
        Kit kit = Host.Kit;

        Card c = kit.AddCard(content, "Player", "Switches for your own character. Code switches change the game's code like the table's scripts do and are put back when turned off or when ERedits closes.", Ic.Player);
        FlowRow r = kit.Row(c);
        Hk(r, "No Weight", "Equipment weight counts as 0 (the table's No Weight).", "noweight", NoWeightOn);
        sw.Add(r, "Unlimited Arrows and Bolts", GameTools.FlagNoArrow, "Arrows and bolts are not used up (the table's own flag: CHR_DBG_FLAGS + 6).");
        Hk(r, "Unlimited Wondrous Physick", "The Flask of Wondrous Physick never runs out of its tears' charges.", "physick", PhysickOn);
        Hk(r, "Super Poise", "Armor poise becomes huge (the table's Super Poise rewrites the armor poise value each time it is read).", "superpoise", SuperPoiseOn);
        r = kit.Row(c);
        sw.Add(r, "Hide From Enemies", GameTools.FlagHide, "Enemies do not notice you (the table's flag: CHR_DBG_FLAGS + 8).");
        sw.Add(r, "Silence", GameTools.FlagSilence, "You make no noise (the table's flag: CHR_DBG_FLAGS + 9).");
        Hk(r, "Infinite Player / Horse Jumps", "Jump again and again in the air, on foot and on Torrent.", "jumps", JumpsOn);
        Hk(r, "Summon Spirit Ashes Anywhere", "Spirit ashes can be summoned in places where it is normally not allowed.", "spirit", SpiritOn);

        c = kit.AddCard(content, "Parry", "Easy Parry, Global Parry and AutoParry from the table.", Ic.Player);
        r = kit.Row(c);
        Hk(r, "Easy Parry", "Makes it much easier to parry (the table's Easy Parry: widens the parry window and skips two checks).", "easyparry", EasyParryOn);
        chkGlobalParry = kit.Check(r, "Global Parry", false, "Everything that can be parried can be parried (the table's Global Parry flag).");
        chkGlobalParry.CheckedChanged += delegate { if (!syncing) GlobalParryToggled(); };
        Hk(r, "AutoParry", "You parry automatically (the table's AutoParry).", "autoparry", AutoParryOn);

        c = kit.AddCard(content, "Attacks", "The table's NoHitbox + ReflectAttack hook on the 'an attack is created' call.", Ic.Player);
        r = kit.Row(c);
        chkNoHitbox = kit.Check(r, "No Hitbox", false, "Your attacks create no hitbox: nothing you swing can hit anything.");
        chkNoHitbox.CheckedChanged += delegate { if (!syncing) HitboxToggled(chkNoHitbox); };
        chkReflect = kit.Check(r, "Reflect Attack", false, "Your attacks are turned back on the one who is attacked (the table's ReflectAttack).");
        chkReflect.CheckedChanged += delegate { if (!syncing) HitboxToggled(chkReflect); };

        c = kit.AddCard(content, "Eyes and body", "Event flags in the game's event-flag memory (the table's records at [[EventFlagMan]+28] + 49A / 49B).", Ic.Eye);
        r = kit.Row(c);
        chkDragon = Bit(r, "Dragon Eyes", 0x49B, 6, "The Dragon Eyes flag (byte +49B, bit 6).");
        chkBlood = Bit(r, "Blood Eyes", 0x49B, 7, "The Blood Eyes flag (byte +49B, bit 7).");
        chkFrenzyBody = Bit(r, "Frenzied Body", 0x49A, 1, "The Frenzied Body flag (byte +49A, bit 1).");
        chkFrenzyEyes = Bit(r, "Give Yourself Frenzied Eyes", 0x49A, 0, "The Frenzied Eyes flag (byte +49A, bit 0). The table writes the whole 4-byte value 1 there; only this one bit is set here so the other flags are left alone.");

        c = kit.AddCard(content, "Resistances", "The resistance module of your character: the 'Max' values of Immunity, Robustness, Focus and Vitality (floats), as in the table's Resistance Multipliers.", Ic.Player);
        r = kit.Row(c);
        for (int i = 0; i < 7; i++) resBox[i] = kit.Field(r, ResNames[i], "", 96, "value", "Max value for " + ResNames[i] + " resistance.");
        r = kit.Row(c);
        UiButton bRead = kit.Button(r, "Read values", BtnKind.Secondary, 0, Ic.Reload, "Fill the boxes with the values your character has now.");
        bRead.Click += delegate { ResRead(); };
        UiButton bSet = kit.Button(r, "Apply values", BtnKind.Primary, 0, Ic.Check, "Write the numbers in the boxes (blank boxes are left alone).");
        bSet.Click += delegate { ResApply(); };
        resMult = kit.Field(r, "Multiply all by", "2", 90, "x", "Multiplies the seven values your character has now by this number.");
        UiButton bMul = kit.Button(r, "Multiply", BtnKind.Secondary, 0, Ic.Plus, "Multiply every resistance max by the number.");
        bMul.Click += delegate { ResMultiply(); };
        chkNeverBuild = kit.Check(r, "Never build up status", false, "Keeps every status bar full (current = max) so poison, rot, bleed, frost, sleep, madness and deathblight never build up.");
        chkNeverBuild.CheckedChanged += delegate { if (!syncing) NeverBuildToggled(); };

        c = kit.AddCard(content, "Effects, animation, bullets", "Calls into the game's own functions (like Cheat Engine's create-thread scripts).", Ic.Wrench);
        r = kit.Row(c);
        effectId = kit.Field(r, "Effect ID", "110", 110, "special effect id", "Any SpEffect id; it is applied to your own character (the table's ApplyEffect).");
        UiButton bEff = kit.Button(r, "Apply effect to me", BtnKind.Primary, 0, Ic.Plus, "Gives your character the special effect.");
        bEff.Click += delegate { ApplyEffectClicked(); };
        r = kit.Row(c);
        animName = kit.Field(r, "Animation / event name", "", 240, "e.g. W_Event20000", "The name that is played on your character (the table's PlayAnimation).");
        UiButton bAnim = kit.Button(r, "Play animation", BtnKind.Primary, 0, Ic.Plus, "Plays the animation on your character.");
        bAnim.Click += delegate { PlayAnimClicked(); };
        r = kit.Row(c);
        bulletId = kit.Field(r, "Bullet ID", "10401000", 130, "bullet id", "The bullet that is spawned at your position (the table's Bullet Spawn default is 10401000).");
        bulletUp = kit.Field(r, "Height above you (m)", "0", 130, "0", "Added to your height. 0 = exactly where you stand, like the table.");
        UiButton bBul = kit.Button(r, "Spawn bullet", BtnKind.Primary, 0, Ic.Plus, "Spawns the bullet at your position.");
        bBul.Click += delegate { BulletClicked(); };

        c = kit.AddCard(content, "Change class / reset stats", "Writes the class, level and the eight stats of the chosen class into your save data (the table's Change Class / Reset your Stats). Levels, stats and class only: your gear and runes are not touched.", Ic.Player);
        r = kit.Row(c);
        classBox = kit.Combo(r, "Class", 260, "From data\\classes.json.");
        UiButton bCls = kit.Button(r, "Set class and stats", BtnKind.Danger, 0, Ic.Check, "Overwrites your level and stats with the class values.");
        bCls.Click += delegate { SetClassClicked(); };
        UiButton bClsReload = kit.Button(r, "Reload classes.json", BtnKind.Ghost, 0, Ic.Reload, "Reads data\\classes.json again.");
        bClsReload.Click += delegate { LoadClasses(true); };
        r = kit.Row(c);
        classNote = kit.Note(r, "");
        classNote.Tone = Theme.TextDim;
        classNote.NoteFont = Theme.Body;
        LoadClasses(false);
    }

    // ================================================================== helpers
    static int? ParseInt(string s)
    {
        int v;
        return int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? (int?)v : null;
    }

    static void Put(List<byte> l, params byte[] b) { l.AddRange(b); }
    static void PutQ(List<byte> l, long v) { l.AddRange(BitConverter.GetBytes(v)); }
    static void PutD(List<byte> l, int v) { l.AddRange(BitConverter.GetBytes(v)); }

    void Revert(UiCheck c, bool want)
    {
        syncing = true;
        try { c.Checked = !want; } finally { syncing = false; }
    }

    bool NotAttached()
    {
        if (T != null) return false;
        Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad");
        return true;
    }

    /// <summary>A switch that runs `on` / `off`; they return null on success or the reason it failed.</summary>
    UiCheck Hk(FlowRow r, string text, string tip, string key, Func<GameTools, string> on)
    {
        UiCheck c = Host.Kit.Check(r, text, false, tip);
        hookChecks.Add(c);
        c.CheckedChanged += delegate
        {
            if (syncing) return;
            bool want = c.Checked;
            GameTools t = T;
            if (t == null) { Revert(c, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
            string err;
            try { err = want ? on(t) : Off(t, key); }
            catch (Exception ex) { err = ex.Message; }
            if (err != null) { Revert(c, want); Say(text + ": " + err, "bad"); return; }
            Say(text + (want ? " is ON." : " is off."), null);
        };
        return c;
    }

    /// <summary>Writes a jump to a new code cave over `len` bytes at `site`. The cave is built by `cave(caveAddress, site, originalBytes)`.
    /// absJump12 = the table's 12-byte "mov rax,imm64 / jmp rax" instead of a 5-byte jump.</summary>
    string Install(GameTools t, string key, long site, int len, Func<long, long, byte[], Asm> cave, bool absJump12)
    {
        Hook h;
        if (!hooks.TryGetValue(key, out h)) { h = new Hook(); hooks[key] = h; }
        if (h.On) return null;
        byte[] orig = t.G.Read(site, len);
        if (orig == null) return "the game's code could not be read.";
        if (orig[0] == 0xE9 || (absJump12 && len >= 12 && orig[0] == 0x48 && orig[1] == 0xB8 && orig[10] == 0xFF && orig[11] == 0xE0))
            return "this code is already patched (by another tool?).";
        long mem = h.Mem != 0 ? h.Mem : t.G.AllocNear(site, 0x400);
        if (mem == 0) return "could not allocate memory next to the game's code.";
        Asm a = cave(mem, site, orig);
        byte[] code = a.ToArray();
        if (code == null) return "internal error: a jump in the code cave does not fit.";
        if (code.Length > 0x400) return "internal error: the code cave is too large.";
        if (!t.G.Write(mem, code)) return "could not write the code cave.";
        byte[] patch = new byte[len];
        for (int i = 0; i < len; i++) patch[i] = 0x90;
        if (absJump12)
        {
            patch[0] = 0x48; patch[1] = 0xB8;
            Array.Copy(BitConverter.GetBytes(mem), 0, patch, 2, 8);
            patch[10] = 0xFF; patch[11] = 0xE0;
        }
        else
        {
            long rel = mem - (site + 5);
            if (rel < int.MinValue || rel > int.MaxValue) return "the code cave is too far from the game's code.";
            patch[0] = 0xE9;
            Array.Copy(BitConverter.GetBytes((int)rel), 0, patch, 1, 4);
        }
        if (!t.G.WriteCode(site, patch)) return "the game's code could not be patched.";
        h.Site = site; h.Mem = mem; h.Orig = orig; h.On = true;
        return null;
    }

    string Remove(GameTools t, string key)
    {
        Hook h;
        if (!hooks.TryGetValue(key, out h) || !h.On) return null;
        if (!t.G.WriteCode(h.Site, h.Orig)) return "the original code could not be put back.";
        h.On = false;
        return null;
    }

    string Off(GameTools t, string key)
    {
        string e = Remove(t, key);
        if (e != null) return e;
        if (key == "easyparry" && easy2Site != 0)
        {
            t.G.WriteCode(easy2Site + 0xF, new byte[] { 0x0F, 0x85 });
            t.G.WriteCode(easy2Site + 0x47, new byte[] { 0x0F, 0x84 });
            easy2Site = 0;
        }
        if (key == "jumps") return JumpsOff(t);
        return null;
    }

    string NotFound() { return "its code was not found in this game build (the table's signature does not match)."; }

    // ================================================================== code switches
    string NoWeightOn(GameTools t)
    {
        long m = t.Sym(SNoWeight);
        if (m == 0) return NotFound();
        return Install(t, "noweight", m, 5, delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(0x0F, 0x57, 0xF6);                          // xorps xmm6,xmm6
            a.Raw(o);                                         // the original 5 bytes
            a.JmpAbs(site + 5);
            return a;
        }, false);
    }

    string SuperPoiseOn(GameTools t)
    {
        long m = t.Sym(SSuperPoise);
        if (m == 0) return NotFound();
        return Install(t, "superpoise", m, 5, delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(0xC7, 0x40, o[4], 0x00, 0x00, 0xA0, 0x40);  // mov dword [rax+disp8],5.0
            a.Raw(o);                                         // movss xmm0,[rax+disp8]
            a.JmpAbs(site + 5);
            return a;
        }, false);
    }

    string PhysickOn(GameTools t)
    {
        long m = t.Sym(SPhysick);
        if (m == 0) return NotFound();
        return Install(t, "physick", m, 5, delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(0x41, 0x81, 0xFA, 0xFF, 0x00, 0x00, 0x00); a.Jcc(0x85, "code");     // cmp r10d,0FF / jne code
            a.Raw(0x41, 0x83, 0xFB, 0xFF); a.Jcc(0x85, "code");                        // cmp r11d,-1 / jne code
            a.Raw(0xF3, 0x0F, 0x10, 0x73, 0x40);                                       // movss xmm6,[rbx+40]
            a.Raw(0x0F, 0x2F, 0x73, 0x48); a.Jcc(0x84, "code");                        // comiss xmm6,[rbx+48] / je code
            a.Raw(0x48, 0x8B, 0x4F, 0x10);                                             // mov rcx,[rdi+10]
            a.Raw(0x83, 0x79, 0x0C, 0xFF); a.Jcc(0x85, "code");                        // cmp dword [rcx+0C],-1 / jne code
            a.Raw(0xF3, 0x0F, 0x10, 0x73, 0x48);                                       // movss xmm6,[rbx+48]
            a.Raw(0x0F, 0x2F, 0x35); a.Rel("exit2", 0); a.Jcc(0x82, "code");           // comiss xmm6,[exit2] / jb code
            a.Raw(0x48, 0x8B, 0x0B);                                                   // mov rcx,[rbx]
            a.Raw(0x81, 0xB9, 0x28, 0x01, 0x00, 0x00, 0xF9, 0x01, 0x00, 0x00); a.Jcc(0x84, "code");   // cmp dword [rcx+128],1F9 / je code
            a.Raw(0xF3, 0x0F, 0x10, 0x43, 0x48);                                       // movss xmm0,[rbx+48]
            a.Raw(0xF3, 0x0F, 0x11, 0x43, 0x44);                                       // movss [rbx+44],xmm0
            a.JmpAbs(site + 5);
            a.Mark("code"); a.Raw(o); a.JmpAbs(site + 5);
            a.Mark("exit2"); a.Df(10.0f);
            return a;
        }, false);
    }

    string SpiritOn(GameTools t)
    {
        long m = t.Sym(SSpiritAnywhere);
        if (m == 0) return NotFound();
        return Install(t, "spirit", m, 12, delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(o[0], o[1], o[2], o[3]);                                             // mov rax,[rdi+28]
            a.Raw(0x81, 0x38, 0xD0, 0x07, 0x00, 0x00); a.Jcc(0x85, "code");            // cmp dword [rax],7D0 / jne code
            a.Raw(0xF3, 0x0F, 0x10, 0x15); a.Rel("big", 0);                            // movss xmm2,[big]
            a.JmpAbs(site + 12);
            a.Mark("code");
            a.Raw(o[4], o[5], o[6], o[7], o[8], o[9], o[10], o[11]);                   // movss xmm2,[rax+disp32]
            a.JmpAbs(site + 12);
            a.Mark("big"); a.Df(1000.0f);
            return a;
        }, false);
    }

    // ---- Easy Parry: or r12d,200 hook + two conditional jumps turned into "never jump"
    string EasyParryOn(GameTools t)
    {
        long m1 = t.Sym(SEasyParry1), m2 = t.Sym(SEasyParry2);
        if (m1 == 0 || m2 == 0) return NotFound();
        byte[] j1 = t.G.Read(m2 + 0xF, 2), j2 = t.G.Read(m2 + 0x47, 2);
        if (j1 == null || j2 == null || j1[0] != 0x0F || j1[1] != 0x85 || j2[0] != 0x0F || j2[1] != 0x84)
            return "the parry code looks different in this game build (nothing was changed).";
        string e = Install(t, "easyparry", m1, 7, delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(0x41, 0x81, 0xCC, 0x00, 0x02, 0x00, 0x00);                           // or r12d,200
            a.Raw(o);                                                                  // the original 7 bytes
            a.JmpAbs(site + 7);
            return a;
        }, false);
        if (e != null) return e;
        easy2Site = m2;
        t.G.WriteCode(m2 + 0xF, new byte[] { 0xEB, 0x04 });                            // jne rel32 -> jmp over it
        t.G.WriteCode(m2 + 0x47, new byte[] { 0xEB, 0x04 });                           // je rel32  -> jmp over it
        return null;
    }

    string AutoParryOn(GameTools t)
    {
        long m = t.Sym(SAutoParry);
        if (m == 0) return NotFound();
        long wcm = t.W.WorldChrManAddr;
        if (wcm == 0) return "the game's WorldChrMan was not found yet (load into the world first).";
        int holder = t.W.O.PlayerPtr;
        return Install(t, "autoparry", m, 7, delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(0x48, 0x8B, 0x05); a.RelAbs(wcm, 0);                                 // mov rax,[WorldChrMan]
            a.Raw(0x48, 0x8B, 0x80); a.Raw(BitConverter.GetBytes(holder));             // mov rax,[rax+PlayerHolder]
            a.Raw(0x48, 0x39, 0x30);                                                   // cmp [rax],rsi
            a.Raw(0x0F, 0x94, 0xC3);                                                   // sete bl
            a.Raw(o);                                                                  // mov rax,[rsi+190]
            a.JmpAbs(site + 7);
            return a;
        }, false);
    }

    // ---- Infinite jumps: two "mov al,1" hooks and one compare byte
    long infJumpByte;
    byte infJumpOrig;

    string JumpsOn(GameTools t)
    {
        long a1 = t.Sym(SHorseJump), a2 = t.Sym(SHorseJump2), a3 = t.Sym(SInfJump);
        if (a1 == 0 || a2 == 0 || a3 == 0) return NotFound();
        byte? ob = t.G.ReadU8(a3 + 9);
        if (!ob.HasValue) return "the game's code could not be read.";
        Func<long, long, byte[], Asm> cave = delegate (long mem, long site, byte[] o)
        {
            Asm a = new Asm(mem);
            a.Raw(0xB0, 0x01);                                                         // mov al,1
            a.Raw(o);                                                                  // mov [rdi+disp32],al
            a.JmpAbs(site + 6);
            return a;
        };
        string e = Install(t, "jump1", a1, 6, cave, false);
        if (e != null) return e;
        e = Install(t, "jump2", a2, 6, cave, false);
        if (e != null) { Remove(t, "jump1"); return e; }
        infJumpByte = a3 + 9; infJumpOrig = ob.Value;
        if (!t.G.WriteCode(infJumpByte, new byte[] { 0x92 }))
        {
            Remove(t, "jump1"); Remove(t, "jump2");
            return "the game's code could not be patched.";
        }
        return null;
    }

    string JumpsOff(GameTools t)
    {
        string e = Remove(t, "jump1");
        string e2 = Remove(t, "jump2");
        if (infJumpByte != 0) { t.G.WriteCode(infJumpByte, new byte[] { infJumpOrig }); infJumpByte = 0; }
        return e ?? e2;
    }

    // ---- Global Parry: one byte
    void GlobalParryToggled()
    {
        bool want = chkGlobalParry.Checked;
        GameTools t = T;
        if (t == null) { Revert(chkGlobalParry, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        if (globalParryAddr == 0)
        {
            long m = t.Sym(SGlobalParry);
            int? disp = m == 0 ? null : t.G.ReadI32(m + 3);
            if (m == 0 || !disp.HasValue) { Revert(chkGlobalParry, want); Say("Global Parry: " + NotFound(), "bad"); return; }
            globalParryAddr = m + 7 + disp.Value;
        }
        if (!t.G.WriteU8(globalParryAddr, (byte)(want ? 1 : 0))) { Revert(chkGlobalParry, want); Say("Global Parry could not be written.", "bad"); return; }
        Say("Global Parry " + (want ? "ON." : "off."), null);
    }

    // ---- No Hitbox / Reflect Attack: one hook, one byte inside the cave
    void HitboxToggled(UiCheck who)
    {
        GameTools t = T;
        bool want = who.Checked;
        if (t == null) { Revert(who, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        string err = null;
        try { err = HitboxApply(t); } catch (Exception ex) { err = ex.Message; }
        if (err != null)
        {
            Revert(who, want);
            Say((who == chkReflect ? "Reflect Attack" : "No Hitbox") + ": " + err, "bad");
            return;
        }
        Say((who == chkReflect ? "Reflect Attack" : "No Hitbox") + (want ? " is ON." : " is off."), null);
    }

    string HitboxApply(GameTools t)
    {
        bool need = chkNoHitbox.Checked || chkReflect.Checked;
        Hook h;
        bool installed = hooks.TryGetValue("hitbox", out h) && h.On;
        if (!need)
        {
            reflectAddr = 0;
            return Remove(t, "hitbox");
        }
        if (!installed)
        {
            long m = t.Sym(SOnAttack);
            if (m == 0) return NotFound();
            long wcm = t.W.WorldChrManAddr;
            if (wcm == 0) return "the game's WorldChrMan was not found yet (load into the world first).";
            int direct = t.W.O.PlayerDirect;
            int refl = -1;
            string e = Install(t, "hitbox", m, 12, delegate (long mem, long site, byte[] o)
            {
                Asm a = new Asm(mem);
                a.Raw(0x48, 0xBA); a.Raw(BitConverter.GetBytes(wcm));                  // mov rdx,&WorldChrMan
                a.Raw(0x48, 0x8B, 0x12);                                               // mov rdx,[rdx]
                a.Raw(0x48, 0x81, 0xFA, 0x00, 0x00, 0x01, 0x00); a.Jcc(0x8C, "goback");  // cmp rdx,10000 / jl goback
                a.Raw(0x48, 0x8B, 0x92); a.Raw(BitConverter.GetBytes(direct));         // mov rdx,[rdx+PlayerDirect]
                a.Raw(0x48, 0x3B, 0x57, 0x08); a.Jcc(0x85, "goback");                  // cmp rdx,[rdi+8] / jne goback
                a.Raw(0x80, 0x3D); a.Rel("reflect", 1); a.Raw(0x00);                   // cmp byte [reflect],0
                a.Jcc(0x84, "done");                                                   // je done  (no hitbox: skip the call)
                a.Raw(0x48, 0xBA); a.Raw(BitConverter.GetBytes(site + 0xE));           // mov rdx,OnAttack+E
                a.Raw(0x8B, 0x02);                                                     // mov eax,[rdx]
                a.Raw(0x48, 0x98);                                                     // cdqe
                a.Raw(0x48, 0x8D, 0x44, 0x02, 0x04);                                   // lea rax,[rdx+rax+4]
                a.Raw(0x45, 0x0F, 0xB6, 0xCE);                                         // movzx r9d,r14l
                a.Raw(0x4C, 0x8B, 0xC3);                                               // mov r8,rbx
                a.Raw(0x48, 0x8B, 0xD6);                                               // mov rdx,rsi
                a.Raw(0x4C, 0x8B, 0x77, 0x08);                                         // mov r14,[rdi+8]
                a.Raw(0x48, 0x89, 0x57, 0x08);                                         // mov [rdi+8],rdx
                a.Raw(0x48, 0x8B, 0xCF);                                               // mov rcx,rdi
                a.Raw(0xFF, 0xD0);                                                     // call rax
                a.Raw(0x4C, 0x89, 0x77, 0x08);                                         // mov [rdi+8],r14
                a.Mark("done"); a.JmpAbs(site + 0x12);
                a.Mark("goback");
                a.Raw(0x45, 0x0F, 0xB6, 0xCE);                                         // movzx r9d,r14l
                a.Raw(0x4C, 0x8B, 0xC3);                                               // mov r8,rbx
                a.Raw(0x48, 0x8B, 0xD6);                                               // mov rdx,rsi
                a.Raw(0x48, 0x8B, 0xCF);                                               // mov rcx,rdi
                a.JmpAbs(site + 0xD);                                                  // back to the original call
                a.Mark("reflect"); a.Raw((byte)(chkReflect.Checked ? 1 : 0));
                refl = a.PosOf("reflect");
                return a;
            }, true);
            if (e != null) return e;
            reflectAddr = hooks["hitbox"].Mem + refl;
            return null;
        }
        if (reflectAddr != 0) t.G.WriteU8(reflectAddr, (byte)(chkReflect.Checked ? 1 : 0));
        return null;
    }

    // ================================================================== eyes / frenzy flags (event-flag memory)
    sealed class BitRef { public int Off, Bit; }
    readonly Dictionary<UiCheck, BitRef> bits = new Dictionary<UiCheck, BitRef>();

    UiCheck Bit(FlowRow r, string text, int off, int bit, string tip)
    {
        UiCheck c = Host.Kit.Check(r, text, false, tip);
        BitRef br = new BitRef(); br.Off = off; br.Bit = bit;
        bits[c] = br;
        c.CheckedChanged += delegate
        {
            if (syncing) return;
            bool want = c.Checked;
            GameTools t = T;
            if (t == null) { Revert(c, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
            long fb = EfBase(t, true);
            if (fb == 0) { Revert(c, want); Say(text + ": the game's event flags (EventFlagMan) are not available yet. Wait a few seconds after loading in.", "bad"); return; }
            byte? v = t.G.ReadU8(fb + br.Off);
            if (!v.HasValue) { Revert(c, want); Say(text + " could not be read.", "bad"); return; }
            int nv = want ? (v.Value | (1 << br.Bit)) : (v.Value & ~(1 << br.Bit));
            if (!t.G.WriteU8(fb + br.Off, (byte)nv)) { Revert(c, want); Say(text + " could not be written.", "bad"); return; }
            Say(text + (want ? " is ON." : " is off."), null);
        };
        return c;
    }

    /// <summary>[[EventFlagMan]+28]: the start of the event-flag memory. 0 = not available. scan = false never scans (safe for the timer).</summary>
    long EfBase(GameTools t, bool scan)
    {
        long g = scan ? t.Sym(SEventFlagMan) : t.Peek(SEventFlagMan);
        if (g == 0) return 0;
        long p = t.G.ReadPtr(g);
        if (p == 0) return 0;
        return t.G.ReadPtr(p + 0x28);
    }

    // ================================================================== resistances
    long ResModule(GameTools t)
    {
        long chr = t.W.PlayerChr;
        if (chr == 0) return 0;
        long mods = t.G.ReadPtr(chr + t.W.O.Modules);
        return mods == 0 ? 0 : t.G.ReadPtr(mods + 0x20);
    }

    void ResRead()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        long rm = ResModule(t);
        if (rm == 0) { Say("Load into the game world first.", "bad"); return; }
        for (int i = 0; i < 7; i++)
        {
            float? v = t.G.ReadF32(rm + ResOff[i]);
            resBox[i].Text = v.HasValue ? v.Value.ToString("0.##", CultureInfo.InvariantCulture) : "";
        }
        Say("Resistance values read.", "good");
    }

    void ResApply()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        long rm = ResModule(t);
        if (rm == 0) { Say("Load into the game world first.", "bad"); return; }
        int n = 0;
        for (int i = 0; i < 7; i++)
        {
            string s = resBox[i].Text.Trim();
            if (s == "") continue;
            double? v = MainForm.ParseNum(s);
            if (!v.HasValue) { Say(ResNames[i] + ": '" + s + "' is not a number.", "bad"); return; }
            if (t.G.WriteF32(rm + ResOff[i], (float)v.Value)) n++;
        }
        Say(n > 0 ? n + " resistance value(s) written." : "Nothing to write: fill in at least one box.", n > 0 ? "good" : "bad");
    }

    void ResMultiply()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        long rm = ResModule(t);
        if (rm == 0) { Say("Load into the game world first.", "bad"); return; }
        double? m = MainForm.ParseNum(resMult.Text);
        if (!m.HasValue || m.Value <= 0) { Say("Type a multiplier above 0.", "bad"); return; }
        for (int i = 0; i < 7; i++)
        {
            float? v = t.G.ReadF32(rm + ResOff[i]);
            if (v.HasValue) t.G.WriteF32(rm + ResOff[i], (float)(v.Value * m.Value));
        }
        ResRead();
        Say("Every resistance max was multiplied by " + m.Value.ToString("0.##", CultureInfo.InvariantCulture) + ".", "good");
    }

    void KeepResist(GameTools t)
    {
        long rm = ResModule(t);
        if (rm == 0) return;
        byte[] mx = t.G.Read(rm + 0x2C, 28);                  // the seven current-capacity max values ...
        if (mx != null) t.G.Write(rm + 0x10, mx);             // ... copied over the seven current values
    }

    void NeverBuildToggled()
    {
        bool want = chkNeverBuild.Checked;
        GameTools t = T;
        if (t == null) { Revert(chkNeverBuild, want); Say("Start Elden Ring first - ERedits is not attached to the game yet.", "bad"); return; }
        t.SetKeeper("cheats.nobuild", want ? (Action)delegate { KeepResist(t); } : null);
        Say("Never build up status is " + (want ? "ON." : "off."), null);
    }

    // ================================================================== calls into the game
    void ApplyEffectClicked()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        int? id = ParseInt(effectId.Text);
        if (!id.HasValue) { Say("Type a numeric effect id.", "bad"); return; }
        long fn = t.Sym(SApplyEffect);
        if (fn == 0) { Say("Apply effect: the game's effect function was not found in this build.", "bad"); return; }
        long chr = t.W.PlayerChr;
        if (chr == 0) { Say("Load into the game world first.", "bad"); return; }
        int eid = id.Value;
        string err = t.RunRemote(delegate (long blk)
        {
            List<byte> c = new List<byte>();
            Put(c, 0x48, 0x83, 0xEC, 0x38);                       // sub rsp,38
            Put(c, 0x48, 0xB9); PutQ(c, chr);                     // mov rcx,player
            Put(c, 0x48, 0x8B, 0x89); PutD(c, 0x178);             // mov rcx,[rcx+178]   (the effect list)
            Put(c, 0xBA); PutD(c, eid);                           // mov edx,effect id
            Put(c, 0x49, 0xB8); PutQ(c, chr);                     // mov r8,player
            Put(c, 0x4D, 0x89, 0xC1);                             // mov r9,r8
            Put(c, 0xC7, 0x44, 0x24, 0x20, 0x00, 0x00, 0x80, 0x3F);   // mov dword [rsp+20],1.0f
            Put(c, 0x48, 0xB8); PutQ(c, fn);                      // mov rax,function
            Put(c, 0xFF, 0xD0);                                   // call rax
            Put(c, 0x48, 0x83, 0xC4, 0x38);                       // add rsp,38
            Put(c, 0x31, 0xC0);                                   // xor eax,eax
            Put(c, 0xC3);                                         // ret
            return c.ToArray();
        }, 0);
        Say(err != null ? "Apply effect: " + err : "Effect " + eid + " applied to you.", err != null ? "bad" : "good");
    }

    void PlayAnimClicked()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        string nm = animName.Text.Trim();
        if (nm == "") { Say("Type the animation / event name first.", "bad"); return; }
        if (nm.Length > 120) { Say("That name is too long.", "bad"); return; }
        long hit = t.Sym(SPlayAnim);
        if (hit == 0) { Say("Play animation: the game's function was not found in this build.", "bad"); return; }
        long fn = hit - 0xD;
        long chr = t.W.PlayerChr;
        if (chr == 0) { Say("Load into the game world first.", "bad"); return; }
        long mods = t.G.ReadPtr(chr + t.W.O.Modules);
        long bm = mods == 0 ? 0 : t.G.ReadPtr(mods + 0x28);
        long l5 = bm == 0 ? 0 : t.G.ReadPtr(bm + 0x10);
        if (l5 == 0) { Say("Play animation: your character's behavior module is not available yet.", "bad"); return; }
        long ptr = l5 + 0x30;
        byte[] text = Encoding.UTF8.GetBytes(nm);
        string err = t.RunRemote(delegate (long blk)
        {
            byte[] img = new byte[0x200];
            Array.Copy(text, 0, img, 0x100, text.Length);         // the name, zero-terminated (the image is zero-filled)
            List<byte> c = new List<byte>();
            Put(c, 0x48, 0x83, 0xEC, 0x28);                       // sub rsp,28
            Put(c, 0x48, 0xB9); PutQ(c, ptr);                     // mov rcx,character behavior object
            Put(c, 0x48, 0xBA); PutQ(c, blk + 0x100);             // mov rdx,name
            Put(c, 0x48, 0xB8); PutQ(c, fn);                      // mov rax,function
            Put(c, 0xFF, 0xD0);                                   // call rax
            Put(c, 0x48, 0x83, 0xC4, 0x28);                       // add rsp,28
            Put(c, 0x31, 0xC0);
            Put(c, 0xC3);
            byte[] code = c.ToArray();
            Array.Copy(code, 0, img, 0, code.Length);
            return img;
        }, 0);
        Say(err != null ? "Play animation: " + err : "Animation '" + nm + "' sent.", err != null ? "bad" : "good");
    }

    void BulletClicked()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        int? id = ParseInt(bulletId.Text);
        if (!id.HasValue) { Say("Type a numeric bullet id.", "bad"); return; }
        double? up = MainForm.ParseNum(bulletUp.Text);
        float dy = up.HasValue ? (float)up.Value : 0f;
        long fn = t.Sym(SBulletSpawn), man = t.Sym(SBulletMan);
        if (fn == 0 || man == 0) { Say("Bullet spawn: the game's bullet function / manager was not found in this build.", "bad"); return; }
        if (t.G.ReadPtr(man) == 0) { Say("Bullet spawn: load into the game world first.", "bad"); return; }
        long chr = t.W.PlayerChr;
        long mods = chr == 0 ? 0 : t.G.ReadPtr(chr + t.W.O.Modules);
        long phys = mods == 0 ? 0 : t.G.ReadPtr(mods + 0x68);
        byte[] pos = phys == 0 ? null : t.G.Read(phys + 0x70, 12);
        if (pos == null) { Say("Bullet spawn: your position could not be read.", "bad"); return; }
        float py = BitConverter.ToSingle(pos, 4) + dy;
        Array.Copy(BitConverter.GetBytes(py), 0, pos, 4, 4);
        int bid = id.Value;
        string err = t.RunRemote(delegate (long blk)
        {
            // layout: 000 output (0x300) | 300 bullet request (0x600) | 900 handle | A00 code
            byte[] img = new byte[0xB00];
            Array.Copy(BitConverter.GetBytes(bid), 0, img, 0x300 + 0x14, 4);        // BulletManAob+14: the bullet id
            Array.Copy(pos, 0, img, 0x300 + 0x80, 12);                              // BulletManAob+80: x, y, z
            List<byte> c = new List<byte>();
            Put(c, 0x48, 0x83, 0xEC, 0x28);                       // sub rsp,28
            Put(c, 0x48, 0xB8); PutQ(c, man);                     // mov rax,&BulletMan
            Put(c, 0x48, 0x8B, 0x08);                             // mov rcx,[rax]
            Put(c, 0x48, 0xBA); PutQ(c, blk + 0x900);             // mov rdx,handle
            Put(c, 0x49, 0xB8); PutQ(c, blk + 0x300);             // mov r8,request
            Put(c, 0x49, 0xB9); PutQ(c, blk + 0x000);             // mov r9,output
            Put(c, 0x48, 0xB8); PutQ(c, fn);                      // mov rax,function
            Put(c, 0xFF, 0xD0);                                   // call rax
            Put(c, 0x48, 0x83, 0xC4, 0x28);                       // add rsp,28
            Put(c, 0x31, 0xC0);
            Put(c, 0xC3);
            byte[] code = c.ToArray();
            Array.Copy(code, 0, img, 0xA00, code.Length);
            return img;
        }, 0xA00);
        Say(err != null ? "Bullet spawn: " + err : "Bullet " + bid + " spawned.", err != null ? "bad" : "good");
    }

    // ================================================================== class change (data\classes.json)
    void LoadClasses(bool say)
    {
        classes.Clear();
        string app = Settings.AppDir();
        List<string> dirs = new List<string>();
        dirs.Add(Path.Combine(app, "data"));
        dirs.Add(app);
        try
        {
            CustomNpc cn = Host.Cn != null ? Host.Cn() : null;
            if (cn != null && !string.IsNullOrEmpty(cn.Folder)) dirs.Add(cn.Folder);
        }
        catch (Exception) { }
        string found = null;
        foreach (string d in dirs)
        {
            if (string.IsNullOrEmpty(d)) continue;
            string p = Path.Combine(d, "classes.json");
            if (File.Exists(p)) { found = p; break; }
        }
        string[] keys = new string[] { "vigor", "mind", "endurance", "strength", "dexterity", "intelligence", "faith", "arcane" };
        string msg;
        if (found == null) msg = "classes.json was not found. Put it in the data folder next to ERedits.exe (" + Path.Combine(app, "data") + ") and press Reload.";
        else
        {
            try
            {
                List<object> arr = Json.Parse(File.ReadAllText(found, Encoding.UTF8)) as List<object>;
                if (arr == null) throw new FormatException("the file must be a list of classes");
                foreach (object o in arr)
                {
                    if (!Json.IsObj(o)) continue;
                    string nm = Json.Get(o, "name") as string;
                    int? cl = Json.Int(Json.Get(o, "class")), lv = Json.Int(Json.Get(o, "level"));
                    if (nm == null || !cl.HasValue || !lv.HasValue) continue;
                    ClassPreset p = new ClassPreset();
                    p.Name = nm; p.Class = cl.Value; p.Level = lv.Value;
                    bool ok = true;
                    for (int i = 0; i < 8; i++)
                    {
                        int? v = Json.Int(Json.Get(o, keys[i]));
                        if (!v.HasValue) { ok = false; break; }
                        p.Stats[i] = v.Value;
                    }
                    if (ok) classes.Add(p);
                }
                msg = "classes.json loaded: " + classes.Count + " classes.";
            }
            catch (Exception ex) { msg = "classes.json could not be read: " + ex.Message; }
        }
        if (classBox != null)
        {
            classBox.Items.Clear();
            foreach (ClassPreset p in classes) classBox.Items.Add(p.Name + "  (level " + p.Level + ")");
            if (classes.Count > 0) classBox.SelectedIndex = 0;
        }
        if (classNote != null) classNote.Text = msg;
        if (say) Say(msg, classes.Count > 0 ? "good" : "bad");
    }

    void SetClassClicked()
    {
        GameTools t = T;
        if (t == null) { NotAttached(); return; }
        int ix = classBox != null ? classBox.SelectedIndex : -1;
        if (ix < 0 || ix >= classes.Count) { Say("Pick a class first (data\\classes.json).", "bad"); return; }
        long pgd = t.PlayerGameData();
        if (pgd == 0) { Say("Load into the game world first.", "bad"); return; }
        ClassPreset p = classes[ix];
        bool ok = t.G.WriteU8(pgd + 0xBF, (byte)p.Class);                  // the table writes 4 bytes here and would overwrite the next fields
        ok &= t.G.WriteI32(pgd + 0x68, p.Level);
        for (int i = 0; i < 8; i++) ok &= t.G.WriteI32(pgd + 0x3C + 4 * i, p.Stats[i]);
        Say(ok ? "Class set to " + p.Name + " (level " + p.Level + "). Level up or reload the area to see HP / FP / stamina update." : "The class could not be written.", ok ? "good" : "bad");
    }

    // ================================================================== attach / tick / close
    public override void OnAttach(GameTools t)
    {
        hooks.Clear();
        globalParryAddr = 0; easy2Site = 0; reflectAddr = 0; infJumpByte = 0;
        syncing = true;
        try
        {
            foreach (UiCheck c in hookChecks) c.Checked = false;
            if (chkNoHitbox != null) chkNoHitbox.Checked = false;
            if (chkReflect != null) chkReflect.Checked = false;
            if (chkNeverBuild != null) chkNeverBuild.Checked = false;
            if (chkGlobalParry != null) chkGlobalParry.Checked = false;
        }
        finally { syncing = false; }
        t.Prewarm(Symbols);
    }

    public override void OnDetach()
    {
        hooks.Clear();
        globalParryAddr = 0; easy2Site = 0; reflectAddr = 0; infJumpByte = 0;
    }

    public override void OnClose()
    {
        GameTools t = T;
        if (t == null) return;
        try
        {
            t.SetKeeper("cheats.nobuild", null);
            List<string> keys = new List<string>(hooks.Keys);
            foreach (string k in keys) Off(t, k);
            if (infJumpByte != 0) JumpsOff(t);
            if (globalParryAddr != 0 && chkGlobalParry != null && chkGlobalParry.Checked) t.G.WriteU8(globalParryAddr, 0);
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
            long fb = EfBase(t, false);
            if (fb != 0)
                foreach (KeyValuePair<UiCheck, BitRef> kv in bits)
                {
                    byte? v = t.G.ReadU8(fb + kv.Value.Off);
                    if (!v.HasValue) continue;
                    bool on = ((v.Value >> kv.Value.Bit) & 1) != 0;
                    if (on != kv.Key.Checked) kv.Key.Checked = on;
                }
            if (globalParryAddr != 0)
            {
                byte? g = t.G.ReadU8(globalParryAddr);
                if (g.HasValue && (g.Value != 0) != chkGlobalParry.Checked) chkGlobalParry.Checked = g.Value != 0;
            }
        }
        finally { syncing = false; }
    }
}
