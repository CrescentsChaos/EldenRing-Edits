using System.Globalization;
using System.Text;

namespace ERNPCedits;

internal sealed class EngineOptions
{
    public double AllyTeam = 47, IndepTeam = 29;
    public double? EnemyTeam;
    public bool Follow = true;
    public double FollowDist = 30;
    public bool AutoRev;
    public double AutoRevSec = 5;
    public bool Phase = true;
    public bool Finish = true;                   // finish bosses that are held at 1 HP so their next phase can start
    public bool Ignore;
    public bool RecordAnims;                     // write the animations a summon plays into npc.json (named, per character)
}

internal sealed class JobOpts
{
    public double Dist = 8;
    public double Ang;
    public bool God;
    public double? HpMult;
    public double? Team;
    public StatProfile Stats;                    // Stats tab: stats for these summons
}

internal sealed class AnimEntry { public int Id; public int T; public bool Forced; }

internal sealed class AnimState
{
    public int Born, Since, Idx;
    public List<AnimEntry> Log = new List<AnimEntry>();
    public AnimSpec List;
    public int? Last;
    public int? Playing;
    public int PlayAt;
    public bool Started;
    public float[] Ref;
    public List<int> Seen = new List<int>();     // every animation id this character played, in order (no repeats)
    public HashSet<int> SeenSet = new HashSet<int>();
    public HashSet<int> Queued = new HashSet<int>();
}

internal sealed class SummonJob
{
    public string Id;
    public int ChrNum;
    public int Param;
    public int Think;
    public Build Custom;
    public int? Init, Entity, Talk;
    public string Name;
    public string Mode;
    public double? HpMult;
    public Mult Mult;
    public bool God;
    public AnimSpec Anim;
    public Phase2 Phase2;
    public double? Team;
    public StatProfile Stats;
    public List<NpcEntry> With;
    public double Dist = 8;
    public double Ang;
    public bool Companion;
    public SummonJob OwnerJob;
    public Fighter Row;
    public Fighter OwnerF;
    public Fighter Replace;
    public double? Ax, Ay, Az;
    public string Kind;
    public string RootName;                      // npc.json entry this job came from (where its animations are kept)
    public int PhaseNo = 1;                      // 1 = the entry itself, 2 = phase2 ...
    public string WithName;                      // companion name inside that entry

    public SummonJob CopyJob()
    {
        SummonJob n = (SummonJob)MemberwiseClone();
        n.Replace = null; n.Ax = null; n.Ay = null; n.Az = null; n.Kind = null;
        return n;
    }
}

internal sealed class Fighter
{
    public long Chr;
    public int? Handle;
    public int Orig;
    public string Mode;
    public string Id, Name;
    public SummonJob Job, Cur;
    public int Phase = 1;
    public double? HpMult;
    public Mult Mult;
    public bool God;
    public bool Companion;
    public double? Team;                         // a team id typed for this character wins over its side
    public StatProfile Stats;                    // custom stats (Stats tab)
    public int StatsFix;                         // ticks left in which the live stats are re-asserted
    public double? Scale;                        // custom NPC size (model scale); re-asserted while the character lives
    public Fighter Owner;
    public bool Seen;
    public int DeadTicks;
    public int? DeadAt;
    public bool Pending;
    public float[] LastPos;
    public int? BaseMaxHp;
    public int? HpTarget;
    public int HpFix;
    public double HpApplied = 1;                 // the HP multiplier that is already in the character's max HP
    public int OneHpTicks, Finishing;
    public Dictionary<string, double> StatBase;
    public int StatFix;
    public AnimState An;
}

internal sealed class SpawnCur
{
    public SummonJob Job;
    public double Ex, Ey, Ez;
    public int Ticks;
}

/// <summary>Port of summoner.lua's runtime: the summon list, the spawn queue / state machine (step), the 100 ms monitor,
/// teams, HP and stat multipliers, follow, revive / phase 2 chaining, provoke and the stuck-animation rescue.
/// Everything runs on the window's 100 ms timer (Tick), exactly like the script's timer.</summary>
internal sealed class Engine
{
    // ---- constants (K.*)
    public const int MAX_COPIES = 40;
    public const double DEFAULT_DIST = 8;
    public const int FOLLOW_RING = 4;
    /// <summary>Metres between neighbours when copies are placed on a ring (a ring that would be more crowded is split into outer rings).</summary>
    public const double RING_SPACING = 2.6;
    public const int LURE_TICKS = 40;
    public const int LURE_GAP = 3;
    public const int SPAWN_WAIT_TICKS = 120;
    public const int COMPANION_SPACING = 4;
    public const int DEATH_CONFIRM_TICKS = 5;
    public const int ONE_HP_TICKS = 20;                    // 2 s at 1 HP = held there by a phase script
    public const int HP_ENFORCE_TICKS = 120;               // how long a max-HP change is defended against a game recompute
    public const int HPFIX_TICKS = 30;
    public const int TEAM_ALLY = 47, TEAM_INDEP = 29, TEAM_ENEMY = 6;
    const int ANIM_STUCK_TICKS = 25, ANIM_WATCH_TICKS = 300, ANIM_PLAY_TICKS = 40, ANIM_LOG_TICKS = 900, ANIM_LOG_MAX = 120;
    static readonly HashSet<int> Friendly = new HashSet<int> { 1, 2, 8, 12, 14, 15, 19, 20, 26, 28, 29, 47 };

    public readonly World W;
    public readonly Game G;
    public readonly Offsets O;
    public readonly ParamTables Prm;
    public readonly Catalog Cat;
    public readonly CustomNpc CN;
    public readonly LockOnHook Hook;
    public readonly StatApplier Stats;
    public AnimStore Store;                      // the animation library inside npc.json (set by the window)
    public Func<StatProfile> StatsProvider;      // the Stats tab: stats for new summons (null = none)
    public readonly EngineOptions Opt = new EngineOptions();

    public Action<string, string> StatusCb;
    public Action ListCb;

    // ---- S.*
    public List<Fighter> Summons = new List<Fighter>();
    public List<SummonJob> Jobs = new List<SummonJob>();
    public SpawnCur Current;
    public bool Spawning;
    public int TickCount;
    public int LureUntil;
    int ring;
    readonly Dictionary<long, int?> claimed = new Dictionary<long, int?>();
    bool errShown;

    Dictionary<int, long> npcRows, thinkRows;

    public Engine(World w, ParamTables prm, Catalog cat, CustomNpc cn, LockOnHook hook)
    {
        W = w; G = w.G; O = w.O; Prm = prm; Cat = cat; CN = cn; Hook = hook;
        CN.BuildInUse = BuildInUse;
        Stats = new StatApplier(this);
    }

    void SetStatus(string msg, string kind) { if (StatusCb != null) StatusCb(msg, kind); }
    void UpdateList() { if (ListCb != null) ListCb(); }

    // ---------------------------------------------------------------- timer body
    public void Tick()
    {
        TickCount++;
        try
        {
            // A teleport, a grace or a loading screen: wait. Summons are not judged dead, queued spawns keep their place,
            // and nothing is written until the character is back.
            if (W.PlayerChr == 0 && W.RecentlyInWorld) return;
            if (TickCount % 10 == 0) CN.ReassertNames();
            if (Store != null) Store.Tick(TickCount);
            if (Spawning) Step();
            if (Summons.Count > 0) { Monitor(); ApplyTeams(); }
            if (TickCount < LureUntil && TickCount % 5 == 0) LureStep();
        }
        catch (Exception ex)
        {
            if (!errShown) { errShown = true; SetStatus("Internal error: " + ex.Message, "bad"); }
        }
    }

    public int QueueLength { get { return Jobs.Count + (Current != null ? 1 : 0); } }

    // ---------------------------------------------------------------- live NpcParam variants
    public void ResetParamCache() { npcRows = null; thinkRows = null; Prm.ClearCache(); }

    public bool LoadParamRows()
    {
        if (npcRows != null) return true;
        try
        {
            npcRows = Prm.Rows(6);       // NpcParam
            thinkRows = Prm.Rows(9);     // NpcThinkParam
        }
        catch (Exception) { }
        return npcRows != null;
    }

    public Dictionary<int, long> NpcRows { get { return npcRows; } }

    public sealed class RowInfoData { public int Id, Hp, Fx, Soul; }

    /// <summary>HP / SpEffect count / souls of one NpcParam row (null if the row does not exist).</summary>
    public RowInfoData RowInfo(int id)
    {
        if (!LoadParamRows()) return null;
        long a;
        if (!npcRows.TryGetValue(id, out a)) return null;
        int fx = 0;
        for (int i = 0; i < 8; i++)
        {
            int? v = G.ReadI32(a + 0x4C + 4 * i);
            if (v.HasValue && v.Value > 0) fx++;
        }
        return new RowInfoData { Id = id, Hp = G.ReadI32(a + 0x24) ?? 0, Fx = fx, Soul = G.ReadI32(a + 0x2C) ?? 0 };
    }

    /// <summary>A think row that really exists, so a variant never ends up with no AI.</summary>
    public int ResolveThink(int param, int baseId)
    {
        if (thinkRows == null) return param;
        if (thinkRows.ContainsKey(param)) return param;
        if (thinkRows.ContainsKey(baseId)) return baseId;
        return param;
    }

    // ---------------------------------------------------------------- basics
    public bool Alive(Fighter f)
    {
        if (!W.LooksLikeChr(f.Chr)) return false;
        if (f.Handle.HasValue && W.Handle(f.Chr) != f.Handle) return false;      // address reused by another character
        int h, m;
        return W.Hp(f.Chr, out h, out m) && h > 0;
    }

    public int ClampTeam(double v)
    {
        int n = (int)Math.Floor(v);
        if (n < 0) n = 0;
        if (n > O.MaxTeamValue) n = O.MaxTeamValue;
        return n;
    }

    public string SummonLabel(Fighter f)
    {
        SummonJob cj = f.Cur ?? f.Job;
        string tag = cj != null && cj.Param != 0 ? "  #" + cj.Param : "";
        if (f.Name != null && f.Id != null && f.Name != f.Id) return f.Name + " (" + f.Id + ")" + tag;
        return (f.Name ?? f.Id ?? "?") + tag;
    }

    // ---------------------------------------------------------------- AI target / flags / HP
    long AiTargetAddr(long chr)               // the table's "Target HandleID": [[[chr+0x570]+0xC0]+0xC950]+0x320
    {
        long p = G.ReadPtr(chr + 0x570); if (p == 0) return 0;
        p = G.ReadPtr(p + 0xC0); if (p == 0) return 0;
        p = G.ReadPtr(p + 0xC950); if (p == 0) return 0;
        return p + 0x320;
    }

    void ClearTarget(long chr) { long a = AiTargetAddr(chr); if (a != 0) G.WriteI32(a, -1); }

    bool TargetsPlayer(long chr, int? myHandle)
    {
        long a = AiTargetAddr(chr);
        if (a == 0 || !myHandle.HasValue) return false;
        return G.ReadI32(a) == myHandle;
    }

    public bool SetGod(long chr, bool on)                 // NoDead + NoDamage on the data module
    {
        long d = W.ChrData(chr); if (d == 0) return false;
        byte? b = G.ReadU8(d + O.Flags); if (!b.HasValue) return false;
        int v = b.Value;
        v = on ? (v | 0x03) : (v & 0xFC);
        G.WriteU8(d + O.Flags, (byte)(v & 0xFF));
        return true;
    }

    public bool HealOne(Fighter f)
    {
        long d = W.ChrData(f.Chr); if (d == 0) return false;
        int[][] pairs = new int[][] { new int[] { O.MaxHp, O.Hp }, new int[] { O.MaxFp, O.Fp }, new int[] { O.MaxSp, O.Sp } };
        foreach (int[] p in pairs)
        {
            int? mx = G.ReadI32(d + p[0]);
            if (mx.HasValue && mx.Value > 0) G.WriteI32(d + p[1], mx.Value);
        }
        return true;
    }

    /// <summary>Gives the character max HP = (its max HP without any multiplier) x f.HpMult. It works from what the character has now
    /// and from the multiplier that is already in it (HpApplied), so repeating it never compounds, and fractions (0.5) halve it.
    /// The character's other max-HP fields are scaled by the same factor, not overwritten: the game derives its max HP from them.</summary>
    /// <summary>The table's "Model depth (Character Size)": three floats (x, height, z) at [character + 58] + 2D4 / 2D8 / 2DC.
    /// The game resets them on some animations, so this is repeated while the character lives.</summary>
    void ApplyScale(Fighter f)
    {
        if (!f.Scale.HasValue) return;
        long m = G.ReadPtr(f.Chr + 0x58);
        if (m == 0) return;
        float s = (float)f.Scale.Value;
        for (int i = 0; i < 3; i++)
        {
            long a = m + 0x2D4 + 4 * i;
            float? v = G.ReadF32(a);
            if (!v.HasValue || Math.Abs(v.Value - s) > 0.0001f) G.WriteF32(a, s);
        }
    }

    public bool ApplyHpScale(Fighter f, bool keepRatio)
    {
        long d = W.ChrData(f.Chr); if (d == 0) return false;
        int? mh = G.ReadI32(d + O.MaxHp);
        if (!mh.HasValue || mh.Value <= 0) return false;
        double m = f.HpMult ?? 1;
        if (m <= 0) m = 1;
        double applied = f.HpApplied > 0 ? f.HpApplied : 1;
        double r = m / applied;
        if (Math.Abs(r - 1) < 0.0005 && !f.HpTarget.HasValue) return true;
        if (Math.Abs(r - 1) < 0.0005) r = 1;
        long nh = (long)Math.Floor(mh.Value * r + 0.5);
        if (nh > 2000000000L) nh = 2000000000L;
        if (nh < 1) nh = 1;
        if (!f.BaseMaxHp.HasValue) f.BaseMaxHp = (int)Math.Max(1, Math.Min(2000000000L, (long)Math.Floor(mh.Value / applied + 0.5)));
        int? cur = G.ReadI32(d + O.Hp);
        long newHp = nh;
        if (keepRatio && cur.HasValue && cur.Value > 0)
            newHp = Math.Max(1L, (long)Math.Floor(nh * Math.Min(1.0, (double)cur.Value / mh.Value) + 0.5));
        G.WriteI32(d + O.MaxHp, (int)nh); G.WriteI32(d + O.Hp, (int)newHp);
        foreach (int off in new int[] { 0x140, 0x144 })
        {
            int? b = G.ReadI32(d + off);
            if (b.HasValue && b.Value > 0)
                G.WriteI32(d + off, (int)Math.Max(1L, Math.Min(2000000000L, (long)Math.Floor(b.Value * r + 0.5))));
        }
        f.HpApplied = m;
        f.HpTarget = (int)nh; f.HpFix = HP_ENFORCE_TICKS;
        return true;
    }

    void EnforceHp(Fighter f)                    // the game can recompute max HP right after a spawn
    {
        long d = W.ChrData(f.Chr); if (d == 0) return;
        int? mh = G.ReadI32(d + O.MaxHp);
        if (mh.HasValue && mh.Value > 0 && f.HpTarget.HasValue && mh.Value != f.HpTarget.Value)
        {
            int cur = G.ReadI32(d + O.Hp) ?? 0;
            G.WriteI32(d + O.MaxHp, f.HpTarget.Value);
            if (cur >= mh.Value) G.WriteI32(d + O.Hp, f.HpTarget.Value);
        }
    }

    void IntStat(Fighter f, long d, string key, int offMax, int offCur, double? mult, bool reassert)
    {
        if (!mult.HasValue) return;
        int? mx = G.ReadI32(d + offMax);
        if (!mx.HasValue || mx.Value <= 0) return;
        if (!f.StatBase.ContainsKey(key)) f.StatBase[key] = mx.Value;
        long nv = Math.Max(1L, Math.Min(2000000000L, (long)Math.Floor(f.StatBase[key] * mult.Value + 0.5)));
        if (mx.Value != nv)
        {
            G.WriteI32(d + offMax, (int)nv);
            if (!reassert) G.WriteI32(d + offCur, (int)nv);
            int? cur = G.ReadI32(d + offCur);
            if (reassert && cur.HasValue && cur.Value >= mx.Value) G.WriteI32(d + offCur, (int)nv);
        }
    }

    void StatScale(Fighter f, bool reassert)     // FP / stamina / poise multipliers from npc.json
    {
        Mult m = f.Mult;
        if (m == null || !(m.Fp.HasValue || m.Sp.HasValue || m.Poise.HasValue)) return;
        long d = W.ChrData(f.Chr); if (d == 0) return;
        if (f.StatBase == null) f.StatBase = new Dictionary<string, double>();
        IntStat(f, d, "fp", O.MaxFp, O.Fp, m.Fp, reassert);
        IntStat(f, d, "sp", O.MaxSp, O.Sp, m.Sp, reassert);
        if (m.Poise.HasValue)
        {
            long mods = G.ReadPtr(f.Chr + O.Modules);
            long pm = mods == 0 ? 0 : G.ReadPtr(mods + O.SuperArmor);
            float? mx = pm == 0 ? (float?)null : G.ReadF32(pm + O.MaxPoise);
            if (mx.HasValue && !float.IsNaN(mx.Value) && mx.Value > 0)
            {
                if (!f.StatBase.ContainsKey("poise")) f.StatBase["poise"] = mx.Value;
                double nv = f.StatBase["poise"] * m.Poise.Value;
                if (Math.Abs(mx.Value - nv) > 0.01)
                {
                    G.WriteF32(pm + O.MaxPoise, (float)nv);
                    G.WriteF32(pm + O.Poise, (float)nv);
                }
            }
        }
    }

    public bool KillOne(Fighter f)
    {
        if (!Alive(f)) return false;
        return FinishOff(f);
    }

    /// <summary>NoDead / NoDamage off, HP 0 and the table's "Kill Character" flag.</summary>
    bool FinishOff(Fighter f)
    {
        long d = W.ChrData(f.Chr); if (d == 0) return false;
        SetGod(f.Chr, false);
        G.WriteI32(d + O.Hp, 0);
        byte? b = G.ReadU8(f.Chr + 0x1C5);                        // the table's "Kill Character" flag (bit 7)
        if (b.HasValue) G.WriteU8(f.Chr + 0x1C5, (byte)(b.Value | 0x80));
        return true;
    }

    /// <summary>The team a character really belongs to; a character that just spawned can read team 0.</summary>
    public int OrigTeam(long cur, int? param)
    {
        int? t = W.Team(cur);
        if (t.HasValue && t.Value > 0 && t.Value <= O.MaxTeamValue) return t.Value;
        long row;
        if (param.HasValue && LoadParamRows() && npcRows.TryGetValue(param.Value, out row))
        {
            byte? nt = G.ReadU8(row + 0x133);
            if (nt.HasValue && nt.Value > 0 && nt.Value <= O.MaxTeamValue) return nt.Value;
        }
        return t ?? 0;
    }

    // ---------------------------------------------------------------- teams
    public int ModeTeam(Fighter f)
    {
        if (f.Team.HasValue) return ClampTeam(f.Team.Value);          // a team id typed for this character wins over its side
        if (f.Mode == "ally") return ClampTeam(Opt.AllyTeam);
        if (f.Mode == "indep") return ClampTeam(Opt.IndepTeam);
        if (Opt.EnemyTeam.HasValue) return ClampTeam(Opt.EnemyTeam.Value);
        int o = f.Orig;
        if (o == 0 || Friendly.Contains(o)) return TEAM_ENEMY;           // friendly NPCs are turned into plain enemies
        return o;
    }

    void ApplyTeams()
    {
        foreach (Fighter f in Summons)
        {
            if (!Alive(f)) continue;
            int want = ModeTeam(f);
            int? have = W.Team(f.Chr);
            if (have != want) W.SetTeam(f.Chr, want);
        }
    }

    public void SetMode(Fighter f, string mode)
    {
        f.Mode = mode; f.Team = null;
        if (W.LooksLikeChr(f.Chr))
        {
            W.SetTeam(f.Chr, ModeTeam(f));
            ClearTarget(f.Chr);                                   // make the AI choose again
        }
    }

    public void SetTeamOf(Fighter f, double? v)
    {
        f.Team = v.HasValue ? (double?)ClampTeam(v.Value) : null;
        if (W.LooksLikeChr(f.Chr))
        {
            W.SetTeam(f.Chr, ModeTeam(f));
            ClearTarget(f.Chr);
        }
    }

    /// <summary>Gives every character its own team back and forgets them.</summary>
    public int ReleaseAll()
    {
        foreach (Fighter f in Summons)
            if (W.LooksLikeChr(f.Chr)) W.SetTeam(f.Chr, f.Orig);
        int n = Summons.Count;
        Summons = new List<Fighter>();
        return n;
    }

    public void CancelQueue() { Jobs = new List<SummonJob>(); Current = null; Spawning = false; }

    /// <summary>Takes ONE character off the list: its own team is restored, the character itself stays in the world.</summary>
    public void RemoveFighter(Fighter f)
    {
        if (W.LooksLikeChr(f.Chr) && (!f.Handle.HasValue || W.Handle(f.Chr) == f.Handle))
        {
            W.SetTeam(f.Chr, f.Orig);
            AnimRelease(f.Chr);
        }
        for (int i = Jobs.Count - 1; i >= 0; i--)
        {
            SummonJob j = Jobs[i];
            if (j.Replace == f || j.OwnerF == f) Jobs.RemoveAt(i);
        }
        if (Current != null && Current.Job != null && Current.Job.Replace == f) Current = null;
        foreach (Fighter o in Summons) if (o.Owner == f) o.Owner = null;
        Summons.Remove(f);
        if (Store != null) Store.Flush();
    }

    /// <summary>Dead / unloaded entries (not the ones being respawned).</summary>
    public int ClearFallen()
    {
        List<Fighter> list = new List<Fighter>();
        foreach (Fighter f in Summons) if (!f.Pending && !Alive(f)) list.Add(f);
        foreach (Fighter f in list) RemoveFighter(f);
        return list.Count;
    }

    public int KillAndClearAll()
    {
        int n = 0;
        foreach (Fighter f in Summons) if (KillOne(f)) n++;
        Summons = new List<Fighter>();
        Jobs = new List<SummonJob>(); Current = null; Spawning = false;
        return n;
    }

    // ---------------------------------------------------------------- jobs
    public SummonJob JobFrom(NpcEntry t, string mode, JobOpts o)
    {
        int chrNum = t.ChrNum ?? (Npcs.IsNine(t.Param) ? 0 : t.Param / 10000);
        int thinkIn = t.Think != 0 ? t.Think : t.Param;
        int think = ResolveThink(thinkIn, chrNum * 10000);
        Mult mult = t.Mult;
        double? hpm = o.HpMult;
        if ((!hpm.HasValue || Math.Abs(hpm.Value - 1) < 0.001) && mult != null && mult.Hp.HasValue) hpm = mult.Hp;
        SummonJob j = new SummonJob();
        j.Id = Npcs.ChrStr(chrNum); j.ChrNum = chrNum; j.Param = t.Param; j.Think = think; j.Custom = t.Custom;
        j.Init = t.Init; j.Entity = t.Entity; j.Talk = t.Talk;
        j.Name = t.Name ?? Npcs.ChrStr(chrNum);
        j.RootName = t.Name; j.Mode = mode; j.HpMult = hpm; j.Mult = mult; j.God = o.God; j.Anim = t.Anim; j.Phase2 = t.Phase2; j.Team = o.Team;
        j.With = t.With; j.Dist = o.Dist; j.Ang = o.Ang; j.Stats = o.Stats;
        return j;
    }

    SummonJob CompanionJob(NpcEntry w, string mode, string ownerName, JobOpts o, double ang, string ownerRoot = null, int ownerPhase = 1)
    {
        if (w == null || w.Param == 0) return null;
        int chrNum = w.ChrNum ?? (Npcs.IsNine(w.Param) ? 0 : w.Param / 10000);
        if (Npcs.IsBlocked(chrNum)) return null;
        NpcEntry t = new NpcEntry();
        t.Name = w.Name ?? (ownerName + " companion");
        t.Param = w.Param; t.Think = w.Think; t.ChrNum = chrNum;
        t.Init = w.Init; t.Entity = w.Entity; t.Talk = w.Talk; t.Mult = w.Mult; t.Anim = w.Anim;
        JobOpts oo = new JobOpts();
        oo.Dist = o.Dist; oo.Ang = ang; oo.God = o.God; oo.Team = o.Team;
        oo.HpMult = (w.Mult != null) ? w.Mult.Hp : null;
        SummonJob j = JobFrom(t, mode, oo);
        j.Companion = true;
        j.RootName = ownerRoot ?? ownerName; j.PhaseNo = ownerPhase; j.WithName = t.Name;
        return j;
    }

    public bool EnsureSpawner()
    {
        if (W.WorldChrMan == 0)
        {
            SetStatus("WorldChrMan not found. Start Elden Ring (offline, EAC off) and load into the game world first.", "bad");
            return false;
        }
        return true;
    }

    /// <summary>Queue `count` copies of template t in the given mode, on a ring around the player.</summary>
    /// <summary>Where copy number i0 (0-based) of count goes: rings of about RING_SPACING metres between neighbours, the first ring at dist,
    /// further rings 2.6 m farther out. Up to a dozen copies at 8 m this is the same single ring as before.</summary>
    public static void RingSlot(int i0, int count, double dist, out double ang, out double radius)
    {
        count = Math.Max(1, count);
        i0 = Math.Max(0, Math.Min(count - 1, i0));
        int start = 0, ringNo = 0;
        while (true)
        {
            double r = dist + ringNo * RING_SPACING;
            int cap = Math.Max(1, (int)Math.Floor(2 * Math.PI * r / RING_SPACING));
            int inRing = Math.Min(cap, count - start);
            if (i0 < start + inRing)
            {
                ang = (i0 - start) * 2 * Math.PI / inRing + ringNo * 0.5;
                radius = r;
                return;
            }
            start += inRing;
            ringNo++;
        }
    }

    public void QueueSummon(NpcEntry t, string mode, int count, JobOpts o)
    {
        count = Math.Max(1, Math.Min(MAX_COPIES, count));
        if (o.Stats == null && StatsProvider != null) o.Stats = StatsProvider();
        LoadParamRows();
        ring++;
        double baseAng = ring * 0.9;
        for (int i = 1; i <= count; i++)
        {
            double ringAng, ringRadius;
            RingSlot(i - 1, count, o.Dist, out ringAng, out ringRadius);
            double ang = baseAng + ringAng;
            JobOpts oo = new JobOpts();
            oo.Dist = ringRadius; oo.Ang = ang; oo.God = o.God; oo.HpMult = o.HpMult; oo.Team = o.Team; oo.Stats = o.Stats;
            SummonJob bossJob = JobFrom(t, mode, oo);
            Jobs.Add(bossJob);
            if (t.With != null)
            {
                int ci = 0;
                foreach (NpcEntry w in t.With)
                {
                    ci++;
                    SummonJob cj = CompanionJob(w, mode, t.Name, oo, ang + 0.3 * ci, t.Name, 1);
                    if (cj != null) { cj.OwnerJob = bossJob; Jobs.Add(cj); }
                }
            }
        }
        Spawning = true;
    }

    DateTime nameHoldSince = DateTime.MinValue;

    /// <summary>A custom NPC's name has to be in the game's texts BEFORE the character is created, otherwise it appears with the
    /// AI's (or the spare row's) name. The first time a name is used the search takes a few seconds: hold the spawn until it ends
    /// (at most 45 s, then spawn anyway).</summary>
    bool NameNotReady(SummonJob j)
    {
        if (j.Custom == null) return false;
        try { CN.PrewarmName(j.Custom); } catch (Exception) { }
        if (!CN.NameSearching) { nameHoldSince = DateTime.MinValue; return false; }
        if (nameHoldSince == DateTime.MinValue)
        {
            nameHoldSince = DateTime.UtcNow;
            SetStatus("Writing the custom name into the game's texts (first time only), the summon follows in a moment...", "info");
        }
        if ((DateTime.UtcNow - nameHoldSince).TotalSeconds > 45) { nameHoldSince = DateTime.MinValue; return false; }
        return true;
    }

    // ---------------------------------------------------------------- spawn state machine (from Boss Brawl)
    bool WriteJob(SummonJob j, out double ex, out double ey, out double ez)
    {
        ex = ey = ez = 0;
        if (W.SpawnStruct == 0) return false;
        if (j.Custom != null)
        {
            string err; int? npcSlot;
            int? slot = CN.Apply(j.Custom, out err, out npcSlot);
            if (!slot.HasValue) { CN.LastErr = err; return false; }
            j.Init = slot;                                         // this build's CharaInit row
            if (npcSlot.HasValue) j.Param = npcSlot.Value;         // this build's own NpcParam row (own name text)
        }
        if (j.Stats != null && j.Stats.Any)                        // after the custom build's own NpcParam row was chosen
        {
            string sn = Stats.ApplyNpc(j.Param, j.Stats);
            if (sn != null) SetStatus(sn, "info");
        }
        return W.WriteSpawn(j.Id, j.Param, j.Think != 0 ? j.Think : j.Param, j.Init, j.Entity, j.Talk,
                            j.Dist, j.Ang, j.Ax.HasValue, j.Ax ?? 0, j.Ay ?? 0, j.Az ?? 0, out ex, out ey, out ez);
    }

    /// <summary>True while a character of this custom build is alive, being respawned, or waiting in the queue.</summary>
    bool BuildInUse(string name)
    {
        foreach (SummonJob q in Jobs)
            if (q.Custom != null && q.Custom.Name == name) return true;
        if (Current != null && Current.Job != null && Current.Job.Custom != null && Current.Job.Custom.Name == name) return true;
        foreach (Fighter f in Summons)
        {
            SummonJob q = f.Cur ?? f.Job;
            if (q == null || q.Custom == null || q.Custom.Name != name) continue;
            if (f.Pending || Alive(f)) return true;
        }
        return false;
    }

    bool IsClaimed(long c)
    {
        int? hc = W.Handle(c);
        foreach (Fighter f in Summons)
            if (f.Chr == c && (!f.Handle.HasValue || f.Handle == hc)) return true;
        int? h;
        if (!claimed.TryGetValue(c, out h)) return false;
        if (!h.HasValue) return true;
        return h == hc;
    }

    public void Claim(long chr)
    {
        int? h = W.Handle(chr);
        claimed[chr] = h;
    }

    // ---------------------------------------------------------------- animations
    long AnimAddr(long chr, int o0, int o1)
    {
        long mods = G.ReadPtr(chr + O.Modules);
        long m = mods == 0 ? 0 : G.ReadPtr(mods + o0);
        return m == 0 ? 0 : m + o1;
    }

    public int? AnimCur(long chr)                      // id of the animation that is playing now (null if unreadable)
    {
        long a = AnimAddr(chr, 0x18, 0x40);
        return a == 0 ? (int?)null : G.ReadI32(a);
    }

    public bool AnimPlay(long chr, int id)             // force an animation through the table's "Animation Override"
    {
        long a = AnimAddr(chr, 0x58, 0x18);
        if (a == 0) return false;
        G.WriteI32(a, id);
        return true;
    }

    public void AnimRelease(long chr)
    {
        long a = AnimAddr(chr, 0x58, 0x18);
        if (a != 0) G.WriteI32(a, -1);
    }

    void AnimRegister(Fighter f, SummonJob j)
    {
        AnimState a = new AnimState();
        a.Born = TickCount; a.Since = TickCount; a.Idx = 0;
        a.List = j != null ? j.Anim : null;
        f.An = a;
    }

    void AnimTick(Fighter f)
    {
        AnimState a = f.An;
        if (a == null) return;
        int? curN = AnimCur(f.Chr);
        if (!curN.HasValue) return;
        int cur = curN.Value;
        int tick = TickCount;
        if (Opt.RecordAnims && !a.Queued.Contains(cur)) NoteAnim(f, a, cur);
        if (!a.Last.HasValue || cur != a.Last.Value)
        {
            a.Last = cur; a.Since = tick;
            NoteAnim(f, a, cur);
            if (a.Log.Count < ANIM_LOG_MAX && tick - a.Born <= ANIM_LOG_TICKS)
                a.Log.Add(new AnimEntry { Id = cur, T = tick - a.Born, Forced = a.Playing.HasValue && a.Playing.Value == cur });
        }
        if (a.Playing.HasValue)
        {
            if (cur == a.Playing.Value) a.Started = true;
            if ((a.Started && cur != a.Playing.Value) || tick - a.PlayAt >= ANIM_PLAY_TICKS)
            {
                AnimRelease(f.Chr);
                a.Playing = null; a.Started = false; a.Since = tick;
            }
            return;
        }
        AnimSpec spec = a.List;
        if (spec == null || a.Idx >= spec.List.Count) return;
        int age = tick - a.Born;
        if (age > ANIM_WATCH_TICKS || age < spec.Delay * 10) return;
        bool stuck;
        if (spec.Stuck != null) stuck = spec.Stuck.Contains(cur);
        else
        {
            if (tick % 5 == 0)
            {
                float x, y, z;
                if (W.GetPos(f.Chr, out x, out y, out z))
                {
                    float[] r = a.Ref;
                    if (r != null && (x - r[0]) * (x - r[0]) + (z - r[2]) * (z - r[2]) > 0.0625) a.Since = tick;
                    a.Ref = new float[] { x, y, z };
                }
            }
            stuck = tick - a.Since >= ANIM_STUCK_TICKS;
        }
        if (!stuck) return;
        int id = spec.List[a.Idx];
        if (AnimPlay(f.Chr, id))
        {
            a.Idx++;
            a.Playing = id; a.PlayAt = tick; a.Started = false;
            SetStatus(string.Format("{0} looked stuck (animation {1}): playing animation {2}  ({3}/{4}).",
                SummonLabel(f), cur, id, a.Idx, spec.List.Count), null);
        }
    }

    // ---------------------------------------------------------------- animation library (npc.json "anim" > "saved")
    /// <summary>Which npc.json object a summon's animations belong to (null: not from npc.json - a custom build or a locked-on character).</summary>
    public AnimTarget TargetOf(Fighter f)
    {
        SummonJob j = f != null ? (f.Cur ?? f.Job) : null;
        if (j == null || j.Custom != null || string.IsNullOrEmpty(j.RootName)) return null;
        AnimTarget t = new AnimTarget();
        t.Root = j.RootName; t.Phase = j.PhaseNo; t.With = j.WithName;
        t.Param = j.Param; t.Think = j.Think; t.Chr = j.ChrNum;
        return t;
    }

    void NoteAnim(Fighter f, AnimState a, int id)
    {
        if (a.SeenSet.Add(id)) a.Seen.Add(id);
        if (!Opt.RecordAnims || Store == null || a.Queued.Contains(id)) return;
        AnimTarget t = TargetOf(f);
        if (t == null) return;
        a.Queued.Add(id);
        Store.Queue(t, id);
    }

    /// <summary>"Save seen anims": every animation this character played so far goes into npc.json.</summary>
    public string SaveSeen(Fighter f)
    {
        AnimTarget t = TargetOf(f);
        if (t == null) return SummonLabel(f) + " does not come from npc.json (custom build or locked-on), so it has no entry to keep animations in.";
        if (Store == null) return "The animation store is not ready.";
        if (f.An == null || f.An.Seen.Count == 0) return "No animation seen on " + SummonLabel(f) + " yet.";
        List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();
        foreach (int id in f.An.Seen) { items.Add(new KeyValuePair<int, string>(id, null)); f.An.Queued.Add(id); }
        string msg;
        Store.Add(t, items, out msg);
        return msg;
    }

    /// <summary>"Save anim": one animation id with an optional name.</summary>
    public string SaveOne(Fighter f, int id, string name)
    {
        AnimTarget t = TargetOf(f);
        if (t == null) return SummonLabel(f) + " does not come from npc.json (custom build or locked-on), so it has no entry to keep animations in.";
        if (Store == null) return "The animation store is not ready.";
        string msg;
        Store.Add(t, new List<KeyValuePair<int, string>> { new KeyValuePair<int, string>(id, name) }, out msg);
        return msg;
    }

    /// <summary>"Play on selected" accepts a saved name too.</summary>
    public int? IdFromName(Fighter f, string text)
    {
        AnimTarget t = TargetOf(f);
        return (t != null && Store != null) ? Store.IdByName(t, text) : null;
    }

    /// <summary>"Lock / unlock saving": flips "locked" in the character's anim object in npc.json.</summary>
    public string ToggleLock(Fighter f)
    {
        AnimTarget t = TargetOf(f);
        if (t == null) return SummonLabel(f) + " does not come from npc.json (custom build or locked-on), so it has no entry to lock.";
        if (Store == null) return "The animation store is not ready.";
        string msg;
        Store.SetLocked(t, !Store.IsLocked(t), out msg);
        return msg;
    }

    /// <summary>The drop-down list of the Manage tab: saved animations plus the ones only seen so far, sorted by id.
    /// Name: "" = saved without a name, null = seen but not saved.</summary>
    public List<KeyValuePair<int, string>> AnimChoices(Fighter f)
    {
        SortedDictionary<int, string> m = new SortedDictionary<int, string>();
        AnimTarget t = TargetOf(f);
        if (t != null && Store != null) foreach (SavedAnim a in Store.Read(t)) m[a.Id] = a.Name;
        if (f != null && f.An != null) foreach (int id in f.An.Seen) if (!m.ContainsKey(id)) m[id] = null;
        return new List<KeyValuePair<int, string>>(m);
    }

    public string SavedReport(Fighter f)
    {
        AnimTarget t = TargetOf(f);
        if (t == null) return SummonLabel(f) + " does not come from npc.json, so it has no saved animations.";
        List<SavedAnim> l = Store != null ? Store.Read(t) : new List<SavedAnim>();
        List<string> o = new List<string>();
        o.Add(t.Label + "   (" + (Store != null ? Store.FilePath() : "npc.json") + ")" + (Store != null && Store.IsLocked(t) ? "   [LOCKED]" : ""));
        o.Add("");
        if (l.Count == 0) o.Add("Nothing saved yet. Turn on \"Record animations\" (Manage > Behaviour) or press \"Save seen anims\".");
        foreach (SavedAnim a in l) o.Add(string.Format("  {0,-9} {1}", a.Id, a.Name != "" ? a.Name : "(no name yet)"));
        if (f.An != null)
        {
            List<string> notYet = new List<string>();
            HashSet<int> have = new HashSet<int>();
            foreach (SavedAnim a in l) have.Add(a.Id);
            List<int> seenSorted = new List<int>(f.An.Seen); seenSorted.Sort();
            foreach (int id in seenSorted) if (!have.Contains(id)) notYet.Add(id.ToString());
            if (notYet.Count > 0) { o.Add(""); o.Add("Seen but not saved: " + string.Join(", ", notYet)); }
        }
        o.Add("");
        o.Add("Name one: type the id in \"Animation ID\", the name in \"Name\", press \"Save anim\". Play it later by id or by name.");
        return string.Join("\n", o);
    }

    public string AnimReport()
    {
        List<string> o = new List<string>();
        int i = 0;
        foreach (Fighter f in Summons)
        {
            i++;
            AnimState a = f.An;
            o.Add(i + ". " + SummonLabel(f) + (f.Companion ? "   [companion]" : "") + (Alive(f) ? "" : "   (not alive)"));
            if (a != null && a.Log.Count > 0)
            {
                List<string> seq = new List<string>();
                AnimTarget rt = TargetOf(f);
                Dictionary<int, string> nm = (rt != null && Store != null) ? Store.Names(rt) : new Dictionary<int, string>();
                foreach (AnimEntry e in a.Log)
                    seq.Add(e.Id + (nm.ContainsKey(e.Id) ? "(" + nm[e.Id] + ")" : "") + "@" + (e.T / 10.0).ToString("F1", CultureInfo.InvariantCulture) + "s" + (e.Forced ? "*" : ""));
                o.Add("     animations seen (id@seconds after it appeared, * = forced by this script):");
                o.Add("     " + string.Join("  ", seq));
                o.Add(string.Format("     the first one, {0}, is normally the spawn animation  ->  \"stuck\": [{0}]", a.Log[0].Id));
            }
            else o.Add("     (nothing recorded yet)");
            o.Add("");
        }
        if (o.Count == 0) o.Add("No summons yet.");
        return string.Join("\n", o);
    }

    /// <summary>"Play on selected": force an animation and let the monitor release it.</summary>
    public bool PlayOn(Fighter f, int id)
    {
        if (!AnimPlay(f.Chr, id)) return false;
        if (f.An == null)
        {
            f.An = new AnimState();
            f.An.Born = TickCount; f.An.Since = TickCount;
        }
        f.An.Playing = id; f.An.PlayAt = TickCount; f.An.Started = false;
        return true;
    }

    public int ReleaseAnims(Fighter only)
    {
        int n = 0;
        List<Fighter> list = new List<Fighter>();
        if (only != null) list.Add(only); else list.AddRange(Summons);
        foreach (Fighter f in list)
            if (W.LooksLikeChr(f.Chr))
            {
                AnimRelease(f.Chr);
                if (f.An != null) { f.An.Playing = null; f.An.Started = false; }
                n++;
            }
        return n;
    }

    // ---------------------------------------------------------------- registering a spawned character
    Fighter RegisterSummon(long cur, SummonJob j)
    {
        Fighter f = j.Replace;
        if (f != null)                                      // revive / phase 2: same list row, new character
        {
            f.Chr = cur; f.Orig = OrigTeam(cur, j.Param); f.Pending = false;
            f.Seen = false; f.DeadTicks = 0; f.DeadAt = null;
            f.BaseMaxHp = null; f.HpTarget = null; f.StatBase = null; f.HpApplied = 1; f.OneHpTicks = 0; f.Finishing = 0;
            f.HpMult = j.HpMult; f.Mult = j.Mult; f.God = j.God; f.Team = j.Team;
            if (j.Kind == "phase")
            {
                f.Cur = j; f.Phase = f.Phase + 1; f.Id = j.Id; f.Name = j.Name;
            }
            else
            {
                f.Cur = f.Job; f.Phase = 1;
                if (f.Job != null) { f.Id = f.Job.Id; f.Name = f.Job.Name; }
            }
        }
        else
        {
            f = new Fighter();
            f.Chr = cur; f.Orig = OrigTeam(cur, j.Param); f.Mode = j.Mode; f.Id = j.Id; f.Name = j.Name; f.Job = j; f.Cur = j;
            f.Phase = 1; f.HpMult = j.HpMult; f.Mult = j.Mult; f.God = j.God; f.Companion = j.Companion; f.Team = j.Team;
            f.Owner = j.OwnerF ?? (j.OwnerJob != null ? j.OwnerJob.Row : null);
            Summons.Add(f);
        }
        f.Handle = W.Handle(cur);
        j.Row = f;
        AnimRegister(f, j);
        claimed[cur] = f.Handle;
        W.SetTeam(cur, ModeTeam(f));                        // the side is set the moment it appears
        ApplyHpScale(f, false);
        StatScale(f, false); f.StatFix = HPFIX_TICKS;
        f.Stats = j.Stats; f.StatsFix = HPFIX_TICKS;
        f.Scale = (j.Custom != null && j.Custom.Scale.HasValue && Math.Abs(j.Custom.Scale.Value - 1.0) > 0.0005) ? j.Custom.Scale : null;
        if (f.Scale.HasValue) ApplyScale(f);
        if (f.Stats != null && f.Stats.Any) Stats.ApplyLive(f, true);
        if (f.God) SetGod(cur, true);
        return f;
    }

    void Step()
    {
        if (Current == null)
        {
            SummonJob j = Jobs.Count > 0 ? Jobs[0] : null;
            if (j == null)
            {
                Spawning = false;
                UpdateList();
                return;
            }
            if (NameNotReady(j)) return;                       // a custom name is still being written into the game's texts
            Jobs.RemoveAt(0);
            W.Poll();
            double ex, ey, ez;
            bool okw = WriteJob(j, out ex, out ey, out ez);
            if (!okw)
            {
                Jobs = new List<SummonJob>(); Spawning = false;
                SetStatus(CN.LastErr ?? ("Could not write spawn data for " + j.Id + " (not in the game world yet?)."), "bad");
                CN.LastErr = null;
                if (j.Replace != null) j.Replace.Pending = false;
                return;
            }
            W.Snapshot();
            if (!W.Trigger())
            {
                Jobs = new List<SummonJob>(); Spawning = false;
                SetStatus("Could not trigger the spawn of " + j.Id + " (not in the game world yet?).", "bad");
                if (j.Replace != null) j.Replace.Pending = false;
                return;
            }
            SpawnCur sc = new SpawnCur();
            sc.Job = j; sc.Ex = ex; sc.Ey = ey; sc.Ez = ez; sc.Ticks = SPAWN_WAIT_TICKS;
            Current = sc;
            return;
        }

        W.Poll();
        long cur = W.FindSpawned(Current.Ex, Current.Ey, Current.Ez, IsClaimed, Current.Ticks <= SPAWN_WAIT_TICKS / 2);
        if (cur != 0)
        {
            SummonJob j = Current.Job;
            Fighter f = RegisterSummon(cur, j);
            Current = null;
            UpdateList();
            SetStatus(string.Format("{0}: {1} summoned ({2} left in the queue).{3}", Catalog.ModeName(j.Mode), SummonLabel(f), Jobs.Count,
                CN.PendingName != null ? "  " + CN.PendingName : ""), "good");
            CN.PendingName = null;
            return;
        }
        Current.Ticks--;
        if (Current.Ticks <= 0)
        {
            SummonJob j = Current.Job;
            SetStatus("Spawn of " + j.Id + " did not register in time (skipped).", "bad");
            if (j.Replace != null) j.Replace.Pending = false;
            Current = null;
        }
    }

    // ---------------------------------------------------------------- revive / phase 2 / dismiss
    bool FallbackSpot(out double x, out double y, out double z)
    {
        float px, py, pz;
        x = y = z = 0;
        if (!W.PlayerPos(out px, out py, out pz)) return false;
        x = px + DEFAULT_DIST; y = py; z = pz;
        return true;
    }

    bool QueueRespawn(Fighter f, SummonJob job, string kind)
    {
        if (f.Pending) return false;
        double ax, ay, az;
        if (f.LastPos != null) { ax = f.LastPos[0]; ay = f.LastPos[1]; az = f.LastPos[2]; }
        else if (!FallbackSpot(out ax, out ay, out az)) return false;
        if (!EnsureSpawner()) return false;
        LoadParamRows();
        SummonJob j = job.CopyJob();
        j.Mode = f.Mode;                                    // keeps the side it had when it fell
        j.Ax = ax; j.Ay = ay + 0.3; j.Az = az; j.Replace = f; j.Kind = kind;
        f.Pending = true;
        Jobs.Add(j);
        if (job.With != null && kind != "companion")
        {
            int ci = 0;
            foreach (NpcEntry w in job.With)
            {
                ci++;
                JobOpts oo = new JobOpts();
                oo.Dist = DEFAULT_DIST; oo.God = f.God;
                SummonJob cj = CompanionJob(w, f.Mode, job.Name, oo, 0, job.RootName, job.PhaseNo);
                if (cj == null) continue;
                Fighter row = null;
                foreach (Fighter o in Summons)
                    if (o.Owner == f && o.Job != null && o.Job.Param == cj.Param) { row = o; break; }
                if (!(row != null && (row.Pending || Alive(row))))
                {
                    cj.Ax = ax + ci * COMPANION_SPACING; cj.Ay = ay + 0.3; cj.Az = az; cj.Kind = "companion";
                    cj.OwnerF = f;
                    if (row != null) { cj.Replace = row; row.Pending = true; }
                    Jobs.Add(cj);
                }
            }
        }
        Spawning = true;
        return true;
    }

    /// <summary>The job of the phase that follows the one that just fell: phase 2 is the first link of the chain read from npc.json
    /// ("phase2"), phase 3 the next link ("phase3"), and so on.</summary>
    SummonJob PhaseJobFor(Fighter f)
    {
        SummonJob oj = f.Job ?? f.Cur;
        Phase2 p2 = oj != null ? oj.Phase2 : null;
        for (int i = 1; i < f.Phase && p2 != null; i++) p2 = p2.Next;
        if (p2 == null || p2.None) return null;
        SummonJob cj = f.Cur ?? oj;
        int chrNum = p2.ChrNum ?? (Npcs.IsNine(p2.Param) ? 0 : p2.Param / 10000);
        if (Npcs.IsBlocked(chrNum)) return null;
        Mult mult = p2.Mult ?? (cj != null ? cj.Mult : null);
        SummonJob j = new SummonJob();
        j.Id = Npcs.ChrStr(chrNum); j.ChrNum = chrNum; j.Param = p2.Param;
        j.Think = ResolveThink(p2.Think ?? p2.Param, chrNum * 10000);
        j.Init = p2.Init; j.Entity = p2.Entity; j.Talk = p2.Talk;
        j.Name = (oj.Name ?? Npcs.ChrStr(oj.ChrNum)) + " (phase " + (f.Phase + 1) + ")";
        j.Mode = f.Mode; j.God = f.God; j.Mult = mult; j.Stats = f.Stats;
        j.HpMult = (p2.Mult != null && p2.Mult.Hp.HasValue) ? p2.Mult.Hp : f.HpMult;
        j.Anim = p2.Anim; j.With = p2.With;
        j.RootName = oj.RootName; j.PhaseNo = f.Phase + 1;
        return j;
    }

    public string ReviveOne(Fighter f)
    {
        if (Alive(f)) return "alive";
        if (f.Pending) return "pending";
        if (f.Job == null) return "nojob";
        return QueueRespawn(f, f.Job, "revive") ? "queued" : "failed";
    }

    void OnDeath(Fighter f)
    {
        f.DeadAt = TickCount;
        if (Opt.Phase)
        {
            SummonJob pj = PhaseJobFor(f);
            if (pj != null && QueueRespawn(f, pj, "phase"))
            {
                SetStatus(string.Format("{0} fell: spawning its next phase ({1})...", SummonLabel(f), pj.Id), "good");
                return;
            }
        }
        SetStatus(SummonLabel(f) + " has fallen." + (f.Job != null ? "  Use Revive to bring it back." : ""), "info");
    }

    // ---------------------------------------------------------------- positioning
    double[] PlayerRingPos(int index, int count)
    {
        float px, py, pz;
        if (!W.PlayerPos(out px, out py, out pz)) return null;
        double ang, radius;
        RingSlot(index - 1, count, FOLLOW_RING, out ang, out radius);
        return new double[] { px + radius * Math.Cos(ang), py + 0.3, pz + radius * Math.Sin(ang) };
    }

    public int BringToPlayer(List<Fighter> list)
    {
        int n = 0;
        for (int i = 0; i < list.Count; i++)
        {
            Fighter f = list[i];
            if (!Alive(f)) continue;
            double[] r = PlayerRingPos(i + 1, list.Count);
            if (r != null) { W.SetPos(f.Chr, r[0], r[1], r[2]); n++; }
        }
        return n;
    }

    double[] NearestOpponent(Fighter f)
    {
        float fx, fy, fz;
        if (!W.GetPos(f.Chr, out fx, out fy, out fz)) return null;
        double[] best = null;
        double bd = 0;
        foreach (Fighter o in Summons)
        {
            if (o == f || o.Mode == f.Mode || !Alive(o)) continue;
            float x, y, z;
            if (!W.GetPos(o.Chr, out x, out y, out z)) continue;
            double d = (x - fx) * (double)(x - fx) + (z - fz) * (double)(z - fz);
            if (best == null || d < bd) { best = new double[] { x, y, z }; bd = d; }
        }
        return best;
    }

    void LureStep()                            // stand next to the nearest opposing summon so the AI notices it
    {
        foreach (Fighter f in Summons)
        {
            if (!Alive(f)) continue;
            double[] o = NearestOpponent(f);
            if (o != null) W.SetPos(f.Chr, o[0] + LURE_GAP, o[1], o[2]);
        }
    }

    public void Provoke() { LureUntil = TickCount + LURE_TICKS; }

    public double? DistToPlayer(Fighter f)
    {
        float px, py, pz, x, y, z;
        if (!W.PlayerPos(out px, out py, out pz) || !W.GetPos(f.Chr, out x, out y, out z)) return null;
        return Math.Sqrt((x - (double)px) * (x - (double)px) + (z - (double)pz) * (z - (double)pz));
    }

    // ---------------------------------------------------------------- monitor (every 100 ms)
    void Monitor()
    {
        int tick = TickCount;
        int? myHandle = null;
        long me = W.PlayerChr;
        if (me != 0) myHandle = W.Handle(me);
        bool doFollow = Opt.Follow && tick % 15 == 0;
        double followDist = Opt.FollowDist;
        double revDelay = Math.Max(0, Opt.AutoRevSec) * 10;
        List<Fighter> allies = new List<Fighter>();
        foreach (Fighter f in Summons) if (f.Mode == "ally" && Alive(f)) allies.Add(f);
        int allyIdx = 0;

        foreach (Fighter f in new List<Fighter>(Summons))
        {
            if (f.Pending) continue;
            if (Alive(f))
            {
                f.Seen = true; f.DeadTicks = 0; f.DeadAt = null;
                float x, y, z;
                if (W.GetPos(f.Chr, out x, out y, out z)) f.LastPos = new float[] { x, y, z };
                AnimTick(f);
                if (Opt.Finish && !f.God)
                {
                    int h1, m1;
                    if (f.Finishing > 0) { f.Finishing--; FinishOff(f); }
                    else if (W.Hp(f.Chr, out h1, out m1) && h1 <= 1 && m1 > 1)
                    {
                        if (++f.OneHpTicks >= ONE_HP_TICKS)
                        {
                            f.OneHpTicks = 0; f.Finishing = 8;
                            FinishOff(f);
                            SetStatus(SummonLabel(f) + " was held at 1 HP by its phase script: finishing it so the next phase can start.", "info");
                        }
                    }
                    else f.OneHpTicks = 0;
                }
                if (f.HpTarget.HasValue && f.HpFix > 0) { f.HpFix--; EnforceHp(f); }
                if (f.StatFix > 0) { f.StatFix--; StatScale(f, true); }
                if (f.StatsFix > 0 && f.Stats != null) { f.StatsFix--; Stats.ApplyLive(f, f.StatsFix >= HPFIX_TICKS - 2); }
                if (f.Scale.HasValue && tick % 5 == 0) ApplyScale(f);
                if (f.God && tick % 5 == 0) SetGod(f.Chr, true);
                if (f.Mode == "indep" && Opt.Ignore && TargetsPlayer(f.Chr, myHandle)) ClearTarget(f.Chr);
                if (f.Mode == "ally")
                {
                    allyIdx++;
                    if (doFollow && tick >= LureUntil)
                    {
                        double? d = DistToPlayer(f);
                        if (d.HasValue && d.Value > followDist)
                        {
                            double[] r = PlayerRingPos(allyIdx, allies.Count);
                            if (r != null) W.SetPos(f.Chr, r[0], r[1], r[2]);
                        }
                    }
                }
            }
            else if (f.Seen)
            {
                f.DeadTicks++;
                if (f.DeadTicks == DEATH_CONFIRM_TICKS) OnDeath(f);
                if (f.DeadAt.HasValue && !f.Pending && f.Mode == "ally" && Opt.AutoRev && f.Job != null
                    && tick - f.DeadAt.Value >= revDelay)
                {
                    if (QueueRespawn(f, f.Job, "revive")) SetStatus("Auto-reviving " + SummonLabel(f) + "...", "good");
                }
            }
        }
    }

    // ---------------------------------------------------------------- locked-on target
    /// <summary>"Locked-on target" buttons: turn the character you are locked on to into an ally / enemy / independent.</summary>
    public void LockedAs(string mode)
    {
        string err = Hook.Install();
        if (err != null) { SetStatus("Lock-on hook failed: " + err, "bad"); return; }
        long c = Hook.Target;
        if (c == 0 || !W.LooksLikeChr(c))
        {
            SetStatus("Lock on to a character first (the lock-on hook is on now).", "bad");
            return;
        }
        if (c == W.PlayerChr) { SetStatus("That is you.", "bad"); return; }
        int? h = W.Handle(c);
        foreach (Fighter f in Summons)
        {
            if (f.Chr == c && f.Handle == h)
            {
                SetMode(f, mode);
                UpdateList();
                SetStatus(SummonLabel(f) + " is now " + Catalog.ModeName(mode) + ".", "good");
                return;
            }
        }
        int? npcId = null;
        long p = G.ReadPtr(c + 0x28);
        if (p != 0) npcId = G.ReadI32(p + 0x124);
        string nm = npcId.HasValue ? "NPC " + npcId.Value : "chr " + c.ToString("X");
        if (npcId.HasValue)
            foreach (NpcEntry t in Cat.Items) if (t.Param == npcId.Value) { nm = t.Name; break; }
        Fighter nf = new Fighter();
        nf.Chr = c; nf.Handle = h; nf.Orig = OrigTeam(c, npcId); nf.Mode = mode; nf.Id = "locked-on"; nf.Name = nm;
        nf.Seen = true; nf.Phase = 1; nf.HpMult = 1;
        AnimRegister(nf, null);
        claimed[c] = h;
        Summons.Add(nf);
        SetMode(nf, mode);
        UpdateList();
        SetStatus(string.Format("{0} added as {1} (locked-on characters cannot be revived).", nm, Catalog.ModeName(mode)), "good");
    }
}
