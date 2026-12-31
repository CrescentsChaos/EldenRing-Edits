using System.Text;

namespace ERNPCedits;

/// <summary>Creates a "data" folder next to the exe with a short README and examples the first time the program runs.
/// The JSON files (npc.json, weapons.json ...) can live there or next to the exe; the window's boxes can point anywhere.</summary>
internal static class DataFolder
{
    public static void Ensure()
    {
        try
        {
            string dir = Path.Combine(Settings.AppDir(), "data");
            Directory.CreateDirectory(dir);
            WriteIfMissing(dir, "README.txt", Readme);
            WriteIfMissing(dir, "npc.example.json", NpcExample);
            WriteIfMissing(dir, "squad.example.txt", SquadExample);
        }
        catch (Exception) { }
    }

    static void WriteIfMissing(string dir, string name, string text)
    {
        string p = Path.Combine(dir, name);
        if (!File.Exists(p)) File.WriteAllText(p, text, new UTF8Encoding(false));
    }

    const string Readme =
"ERedits data folder\r\n" +
"===================\r\n" +
"Put your JSON files here (or next to ERedits.exe). The window finds them by itself; the 'npc.json' box on the\r\n" +
"Manage tab and the 'Folder' box of the Custom NPC builder can point anywhere else.\r\n\r\n" +
"npc.json               characters you can summon by name (same format as Boss Brawl / the Lua script)\r\n" +
"ai_profiles.json       AI choices (and 'role': 'npc' names) for the custom NPC builder\r\n" +
"custom_ui.json         your own buttons / switches / number boxes (the Custom tab writes it; you can also edit it by hand)\r\n" +
"icon.ico / icon.png    the app icon (or choose one on the Custom tab > App icon)\r\n" +
"custom_slots.json      spare rows the builder borrows: { \"charaInit\": [ids], \"npcSlots\": [ { \"id\": id, \"text\": name text } ] }\r\n" +
"blocked.json           characters that must never be summoned (crash the game): [ chr numbers ]\r\n" +
"bosses.json            boss revival data for the Bosses tab: every boss with its flag bit in the game's event-flag memory (made from the Hexinton table;\r\n" +
"                       offsets are hex strings, e.g. { \"name\": \"Margit the Fell Omen\", \"flag\": { \"offset\": \"0x151C39\", \"bit\": 7 } })\r\n" +
"custom_npc.json        saved custom NPC builds (written by the builder's Save button; every NPC keeps its full face, named like\r\n" +
"                       'Skin Color Red', 'Hair Style', 'Brow Ridge Height', 'Head Size', grouped by the builder's tabs)\r\n" +
"unique_ash_of_war.json [ { \"id\": <weapon id>, \"name\": <skill name>, \"weaponID\": <optional> }, ... ]\r\n" +
"                       id = the weapon the skill is read from. weaponID (optional) = the weapon whose behaviour set (behaviorVariationId)\r\n" +
"                       is copied onto the weapon wearing the skill, so the skill's attacks actually hit. Left out = same as id;\r\n" +
"                       0 = do not touch the weapon's own behaviour set.\r\n" +
"weapons.json shields.json armors.json spells.json incantations.json items.json talismans.json ashes_of_war.json\r\n\r\n" +
"                       Animations: every entry (and each phase / companion) can hold  \"anim\": { \"saved\": [ { \"id\": 3000, \"name\": \"Spawn\" } ] }.\r\n" +
"                       ERedits fills it (Manage > Record animations, or Save seen anims) and you give the animations names: play them by id or name.\r\n" +
"npc.json examples (see npc.example.json):\r\n" +
"  { \"Blaidd\": [20100000, 20100000, \"c2010\"] }\r\n" +
"  { \"Malenia\": { \"param\": 21200000, \"chr\": \"c2120\", \"hp\": 2, \"phase2\": 21201000 } }\r\n" +
"  { \"Boss with 3 phases\": { \"param\": 1, \"chr\": \"c0001\", \"phase2\": { \"param\": 2, \"chr\": \"c0002\" }, \"phase3\": { \"param\": 3, \"chr\": \"c0003\" } } }   (format only; phase4 ... or a \"phases\": [..] list work too)\r\n" +
"  { \"Duo\": { \"param\": 30000000, \"chr\": \"c3000\", \"with\": [ { \"name\": \"Buddy\", \"param\": 30100000, \"chr\": \"c3010\" } ] } }\r\n\r\n" +
"Batch lines (Batch tab, see squad.example.txt):  ally: Blaidd x2     enemy: Malenia *3     indep: c4760:47600000\r\n";

    const string NpcExample =
"{\r\n" +
"  \"Example Blaidd\": [20100000, 20100000, \"c2010\"],\r\n" +
"  \"Example tougher boss\": { \"param\": 21200000, \"chr\": \"c2120\", \"hp\": 2, \"fp\": 2, \"stamina\": 2, \"poise\": 3 }\r\n" +
"}\r\n";

    const string SquadExample =
"# one summon per line:  mode: name  [xCOPIES]  [*HP multiplier]\r\n" +
"ally: Blaidd\r\n" +
"enemy: Crucible Knight x2 *1.5\r\n" +
"indep: c4760:47600000\r\n";
}
