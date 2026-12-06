using System.Globalization;
using System.Text;

namespace ERNPCedits;

/// <summary>How a stat is written into the game.</summary>
internal enum SK
{
    None,       // live character only (no param field)
    NpcF32,     // NpcParam float
    NpcI32,     // NpcParam int
    NpcI16,     // NpcParam short
    NpcU8,      // NpcParam byte
    NpcBit,     // NpcParam one bit of a byte
    NegPct,     // NpcParam float "damage taken" rate, typed as a negation percentage (rate = 1 - pct / 100)
    Parts,      // several NpcParam floats at once
    Eff         // a rate in a borrowed SpEffectParam row that is attached to the NPC (attack power)
}

/// <summary>One customisable stat. Label is the name shown (and the key in stat_profiles.json); Field is the game's own name.</summary>
internal sealed class StatDef
{
    public string Label, Group, Unit, Hint, Field;
    public SK Kind;
    public int Off, Bit;
    public int[] Offs;
    public string Live;                 // key of the live (character) write, or null
    public string Eff;                  // SpEffect rate key: all / phys / magic / fire / thunder / dark / sa
    public double Min, Max, Step, Def;
    public int Dec;
}

/// <summary>A set of stat values. Only the stats that are present are written; everything else keeps the game's own value.</summary>
internal sealed class StatProfile
{
    public Dictionary<string, double> V = new Dictionary<string, double>();
    public bool Any { get { return V.Count > 0; } }

    public StatProfile Copy()
    {
        StatProfile n = new StatProfile();
        foreach (KeyValuePair<string, double> kv in V) n.V[kv.Key] = kv.Value;
        return n;
    }

    public double? Get(string label)
    {
        double d;
        return V.TryGetValue(label, out d) ? d : (double?)null;
    }
}

internal static class StatLib
{
    public static readonly List<StatDef> All = new List<StatDef>();
    public static readonly string[] Groups = new string[]
    {
        "Health and resources", "Attack power", "Defense", "Damage negation", "Poise and stance", "Status resistance",
        "Body parts and parry", "Scaling"
    };

    static StatDef Add(string label, string group, SK kind, int off, string field, string unit, double min, double max, double step, int dec, double def, string hint)
    {
        StatDef d = new StatDef();
        d.Label = label; d.Group = group; d.Kind = kind; d.Off = off; d.Field = field; d.Unit = unit;
        d.Min = min; d.Max = max; d.Step = step; d.Dec = dec; d.Def = def; d.Hint = hint;
        All.Add(d);
        return d;
    }

    static StatLib()
    {
        string G1 = Groups[0], G2 = Groups[1], G3 = Groups[2], G4 = Groups[3], G5 = Groups[4], G6 = Groups[5], G7 = Groups[6], G8 = Groups[7];
        // ---- health and resources
        Add("HP", G1, SK.None, 0, "ChrIns HP", "", 1, 2000000000, 100, 0, 1000,
            "Current HP right after the summon appears (it cannot be above Max HP).").Live = "hp";
        Add("Max HP", G1, SK.NpcI32, 0x24, "HP (NpcParam +24) and the character's max HP", "", 1, 2000000000, 100, 0, 1000,
            "Maximum HP. Also fills HP unless HP is set too.").Live = "maxhp";
        Add("Max FP", G1, SK.NpcI32, 0x28, "MP (NpcParam +28) and the character's max FP", "", 0, 2000000000, 10, 0, 100, "Maximum FP.").Live = "maxfp";
        Add("Max Stamina", G1, SK.NpcI16, 0xF4, "stamina (NpcParam +F4) and the character's max stamina", "", 0, 32767, 10, 0, 100, "Maximum stamina.").Live = "maxsp";

        // ---- attack power (a borrowed SpEffect row, rate 1.0 = unchanged)
        Add("Attack Power (all types)", G2, SK.Eff, 0, "physicsAttackPowerRate, magicAttackPowerRate, fireAttackPowerRate, thunderAttackPowerRate, darkAttackPowerRate (SpEffectParam)", "x", 0, 100, 0.1, 2, 1,
            "Multiplies every damage type the summon deals. A type typed below replaces this for that type.").Eff = "all";
        Add("Physical Attack Power", G2, SK.Eff, 0, "physicsAttackPowerRate (SpEffectParam +48)", "x", 0, 100, 0.1, 2, 1, "Physical damage dealt.").Eff = "phys";
        Add("Magic Attack Power", G2, SK.Eff, 0, "magicAttackPowerRate (SpEffectParam +4C)", "x", 0, 100, 0.1, 2, 1, "Magic damage dealt.").Eff = "magic";
        Add("Fire Attack Power", G2, SK.Eff, 0, "fireAttackPowerRate (SpEffectParam +50)", "x", 0, 100, 0.1, 2, 1, "Fire damage dealt.").Eff = "fire";
        Add("Lightning Attack Power", G2, SK.Eff, 0, "thunderAttackPowerRate (SpEffectParam +54)", "x", 0, 100, 0.1, 2, 1, "Lightning damage dealt.").Eff = "thunder";
        Add("Holy Attack Power", G2, SK.Eff, 0, "darkAttackPowerRate (SpEffectParam +1E0)", "x", 0, 100, 0.1, 2, 1, "Holy damage dealt (the game calls holy 'dark').").Eff = "dark";
        Add("Poise Damage", G2, SK.Eff, 0, "saAttackPowerRate (SpEffectParam +334)", "x", 0, 100, 0.1, 2, 1,
            "Poise / stance damage the summon deals to what it hits.").Eff = "sa";

        // ---- defense (flat numbers)
        Add("Physical Defense", G3, SK.NpcI16, 0xF8, "def_phys", "", 0, 32767, 10, 0, 100, "Flat physical defense.");
        Add("Strike Defense", G3, SK.NpcI16, 0xFC, "def_blow", "", 0, 32767, 10, 0, 100, "Flat defense against strike damage.");
        Add("Slash Defense", G3, SK.NpcI16, 0xFA, "def_slash", "", 0, 32767, 10, 0, 100, "Flat defense against slash damage.");
        Add("Pierce Defense", G3, SK.NpcI16, 0xFE, "def_thrust", "", 0, 32767, 10, 0, 100, "Flat defense against pierce damage.");
        Add("Magic Defense", G3, SK.NpcI16, 0x100, "def_mag", "", 0, 32767, 10, 0, 100, "Flat magic defense.");
        Add("Fire Defense", G3, SK.NpcI16, 0x102, "def_fire", "", 0, 32767, 10, 0, 100, "Flat fire defense.");
        Add("Lightning Defense", G3, SK.NpcI16, 0x104, "def_thunder", "", 0, 32767, 10, 0, 100, "Flat lightning defense.");
        Add("Holy Defense", G3, SK.NpcI16, 0x15E, "def_dark", "", 0, 32767, 10, 0, 100, "Flat holy defense (the game calls holy 'dark').");

        // ---- damage negation (percent; the game stores 'damage taken' = 1 - percent / 100)
        string nh = "Percent of damage ignored. 0 = normal, 50 = takes half, 100 = takes none, negative = takes extra.";
        Add("Physical Damage Negation", G4, SK.NegPct, 0x1A4, "neutralDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Strike Damage Negation", G4, SK.NegPct, 0x1AC, "blowDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Slash Damage Negation", G4, SK.NegPct, 0x1A8, "slashDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Pierce Damage Negation", G4, SK.NegPct, 0x1B0, "thrustDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Magic Damage Negation", G4, SK.NegPct, 0x1B4, "magicDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Fire Damage Negation", G4, SK.NegPct, 0x1B8, "fireDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Lightning Damage Negation", G4, SK.NegPct, 0x1BC, "thunderDamageCutRate", "%", -500, 100, 5, 1, 0, nh);
        Add("Holy Damage Negation", G4, SK.NegPct, 0x1C0, "darkDamageCutRate", "%", -500, 100, 5, 1, 0, nh);

        // ---- poise and stance
        Add("Poise", G5, SK.NpcI32, 0x19C, "toughness (NpcParam +19C) and the character's poise module", "", 0, 100000, 5, 0, 100,
            "Poise points (resistance to being staggered by hits).").Live = "poise";
        Add("Poise Recovery", G5, SK.NpcF32, 0x1A0, "toughnessRecoverCorrection", "x", 0, 100, 0.1, 2, 1, "How fast poise comes back (1 = normal).");
        Add("Poise Recovery Delay", G5, SK.None, 0, "poise module recoverTime", "s", 0, 600, 0.5, 1, 5, "Seconds before poise starts to come back.").Live = "poisedelay";
        Add("Stance", G5, SK.NpcF32, 0x2A8, "superArmorDurability (NpcParam +2A8) and the character's stance module", "", 0, 100000, 10, 0, 100,
            "Stance (the bar that, when emptied, leaves the character open to a critical hit).").Live = "stance";
        Add("Stance Recovery", G5, SK.NpcF32, 0x2AC, "saRecoveryRate", "x", 0, 100, 0.1, 2, 1, "How fast stance comes back (1 = normal).");
        Add("Stance Damage Negation", G5, SK.NegPct, 0x2B0, "saGuardCutRate", "%", -500, 100, 5, 1, 0, "Percent of stance damage ignored (100 = stance never breaks).");
        Add("Hyper Armor", G5, SK.NpcBit, 0x149, "isNoDamageMotion (NpcParam +149 bit 5)", "", 0, 1, 1, 0, 1, "1 = the character does not flinch or stagger from hits.").Bit = 5;

        // ---- status resistance (build-up needed before it triggers; big number = effectively immune)
        string rh = "Build-up needed before the effect triggers (bigger = harder). 99999 is practically immune.";
        Add("Poison Resistance", G6, SK.NpcI16, 0x108, "resist_poison (NpcParam) and the character's max poison", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.poison";
        Add("Scarlet Rot Resistance", G6, SK.NpcI16, 0x10A, "resist_desease (NpcParam) and the character's max scarlet rot", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.rot";
        Add("Hemorrhage Resistance", G6, SK.NpcI16, 0x10C, "resist_blood (NpcParam) and the character's max hemorrhage", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.bleed";
        Add("Frost Resistance", G6, SK.NpcI16, 0x1E0, "resist_freeze (NpcParam) and the character's max frostbite", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.frost";
        Add("Sleep Resistance", G6, SK.NpcI16, 0x126, "resist_sleep (NpcParam) and the character's max sleep", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.sleep";
        Add("Madness Resistance", G6, SK.NpcI16, 0x128, "resist_madness (NpcParam) and the character's max madness", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.madness";
        Add("Deathblight Resistance", G6, SK.NpcI16, 0x10E, "resist_curse (NpcParam) and the character's max deathblight", "", 0, 2000000000, 50, 0, 500, rh).Live = "res.blight";

        // ---- damage taken by body part (the param table does not say which part is which: Head / Body / Limb assume parts 1 / 2 / 3-8)
        string ph = "Damage taken multiplier (1 = normal). The param table does not name the parts; this assumes the usual order.";
        Add("Weakspot Multiplier", G7, SK.NpcF32, 0xE8, "weakPartsDamageRate", "x", 0, 100, 0.1, 2, 1, "Extra damage taken when a weak spot is hit.");
        Add("Head Damage Multiplier", G7, SK.NpcF32, 0xC8, "partsDamageRate1 (assumed head)", "x", 0, 100, 0.1, 2, 1, ph);
        Add("Body Damage Multiplier", G7, SK.NpcF32, 0xCC, "partsDamageRate2 (assumed body)", "x", 0, 100, 0.1, 2, 1, ph);
        StatDef limb = Add("Limb Damage Multiplier", G7, SK.Parts, 0, "partsDamageRate3 to partsDamageRate8 (assumed limbs)", "x", 0, 100, 0.1, 2, 1, ph);
        limb.Offs = new int[] { 0xD0, 0xD4, 0xD8, 0xDC, 0xE0, 0xE4 };
        for (int i = 1; i <= 8; i++)
            Add("Body Part " + i + " Damage Multiplier", G7, SK.NpcF32, 0xC8 + 4 * (i - 1), "partsDamageRate" + i, "x", 0, 100, 0.1, 2, 1,
                "Damage taken by the model's damage part " + i + " (overrides Head / Body / Limb above for this part).");
        Add("Parry Vulnerability", G7, SK.NpcU8, 0x143, "parryDefence (NpcParam +143)", "", 0, 255, 1, 0, 0,
            "The game's parry-defence byte (its exact meaning is not documented in the table). Try values and see.");

        // ---- scaling
        Add("Multiplayer Scaling", G8, SK.NpcI32, 0x1D8, "multiPlayCorrectionParamId", "", -1, 2000000000, 1, 0, -1,
            "Id of the multiplayer-scaling row this NPC uses. -1 = none (no multiplayer scaling).");
        Add("NG+ Scaling", G8, SK.NpcI32, 0x6C, "GameClearSpEffectID", "", -1, 2000000000, 1, 0, -1,
            "SpEffect that scales the NPC for New Game+. -1 = none (no NG+ scaling). The NG+ ladder is usually 7000 (NG) to 7007 (NG+7); not verified here.");
    }

    public static StatDef Find(string label)
    {
        foreach (StatDef d in All) if (d.Label == label) return d;
        return null;
    }

    // ---------------------------------------------------------------- presets (start points, edit them freely)
    public static readonly string[] PresetNames = new string[] { "Tank", "Glass cannon", "Immune to status effects", "Never staggers", "No damage scaling" };

    public static StatProfile Preset(string name)
    {
        StatProfile p = new StatProfile();
        if (name == "Tank")
        {
            p.V["Max HP"] = 20000; p.V["HP"] = 20000;
            foreach (string t in new string[] { "Physical", "Strike", "Slash", "Pierce", "Magic", "Fire", "Lightning", "Holy" }) p.V[t + " Damage Negation"] = 40;
            p.V["Poise"] = 200; p.V["Stance"] = 400;
        }
        else if (name == "Glass cannon")
        {
            p.V["Max HP"] = 600; p.V["HP"] = 600;
            p.V["Attack Power (all types)"] = 3; p.V["Poise Damage"] = 2;
            p.V["Poise"] = 0; p.V["Stance"] = 20;
        }
        else if (name == "Immune to status effects")
        {
            foreach (string t in new string[] { "Poison", "Scarlet Rot", "Hemorrhage", "Frost", "Sleep", "Madness", "Deathblight" }) p.V[t + " Resistance"] = 99999;
        }
        else if (name == "Never staggers")
        {
            p.V["Hyper Armor"] = 1; p.V["Poise"] = 500; p.V["Stance Damage Negation"] = 100;
        }
        else if (name == "No damage scaling")
        {
            p.V["Multiplayer Scaling"] = -1; p.V["NG+ Scaling"] = -1;
        }
        return p;
    }

    // ---------------------------------------------------------------- saved profiles (stat_profiles.json)
    public static string FilePath()
    {
        string dir = Path.Combine(Settings.AppDir(), "data");
        try { Directory.CreateDirectory(dir); } catch (Exception) { }
        return Path.Combine(dir, "stat_profiles.json");
    }

    public static Dictionary<string, StatProfile> LoadProfiles()
    {
        Dictionary<string, StatProfile> res = new Dictionary<string, StatProfile>();
        try
        {
            string path = FilePath();
            if (!File.Exists(path)) return res;
            object root = Json.Parse(File.ReadAllText(path, Encoding.UTF8));
            Dictionary<string, object> obj = root as Dictionary<string, object>;
            if (obj == null) return res;
            foreach (KeyValuePair<string, object> kv in obj)
            {
                Dictionary<string, object> vals = kv.Value as Dictionary<string, object>;
                if (vals == null) continue;
                StatProfile p = new StatProfile();
                foreach (KeyValuePair<string, object> sv in vals)
                {
                    double? n = Json.Num(sv.Value);
                    if (n.HasValue && Find(sv.Key) != null) p.V[sv.Key] = n.Value;
                }
                res[kv.Key] = p;
            }
        }
        catch (Exception) { }
        return res;
    }

    public static bool SaveProfiles(Dictionary<string, StatProfile> all, out string result)
    {
        try
        {
            List<string> names = new List<string>(all.Keys);
            names.Sort(StringComparer.OrdinalIgnoreCase);
            OrderedObject top = new OrderedObject();
            foreach (string n in names)
            {
                OrderedObject o = new OrderedObject();
                foreach (StatDef d in All)                        // the editor's order: group by group
                {
                    double v;
                    if (all[n].V.TryGetValue(d.Label, out v)) o[d.Label] = v;
                }
                top[n] = o;
            }
            string path = FilePath();
            File.WriteAllText(path, Json.Enc(top, "") + "\n", new UTF8Encoding(false));
            result = path;
            return true;
        }
        catch (Exception ex) { result = ex.Message; return false; }
    }

    public static string Describe(StatProfile p)
    {
        if (p == null || !p.Any) return "nothing set (the game's own values are used)";
        List<string> parts = new List<string>();
        foreach (StatDef d in All)
        {
            double v;
            if (p.V.TryGetValue(d.Label, out v))
                parts.Add(d.Label + " " + v.ToString("0.##", CultureInfo.InvariantCulture) + (d.Unit == "%" ? "%" : d.Unit == "x" ? "x" : ""));
        }
        return parts.Count + " set: " + string.Join(", ", parts);
    }
}
