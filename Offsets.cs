using System.Text.Json;

namespace ERNPCedits;

/// <summary>Struct offsets inside the game's objects. Defaults are the ones summoner.lua uses (game 1.17.1).
/// If a game update moves one, put just that field in offsets.json next to the exe, e.g. { "SpawnStruct": 125000 }
/// (decimal, JSON has no hex) and nothing needs recompiling.</summary>
internal sealed class Offsets
{
    public int SpawnStruct = 0x1E648;      // WorldChrMan -> spawn request struct
    public int PlayerPtr = 0x10EF8;        // WorldChrMan -> holder -> player ChrIns
    public int PlayerDirect = 0x1E508;     // WorldChrMan -> player ChrIns (fallback, used by the table)
    public int CharArrayHolder = 0x1E268;  // WorldChrMan -> character list owner
    public int CharArray = 0x18;           // owner -> array of 0x10-byte entries
    public int Team = 0x6C;
    public int Modules = 0x190;
    public int Hp = 0x138, MaxHp = 0x13C;
    public int Handle = 0x08;
    public int Fp = 0x148, MaxFp = 0x14C;
    public int Sp = 0x154, MaxSp = 0x158;
    public int Flags = 0x19B;              // data module: bit0 NoDead, bit1 NoDamage
    public int SuperArmor = 0x40;          // modules -> poise module
    public int Poise = 0x10, MaxPoise = 0x14;
    public int MaxTeamValue = 63;

    public static Offsets Load(string path)
    {
        Offsets o = new Offsets();
        try
        {
            if (File.Exists(path))
            {
                JsonSerializerOptions opt = new JsonSerializerOptions();
                opt.IncludeFields = true;
                opt.PropertyNameCaseInsensitive = true;
                opt.AllowTrailingCommas = true;
                opt.ReadCommentHandling = JsonCommentHandling.Skip;
                Offsets over = JsonSerializer.Deserialize<Offsets>(File.ReadAllText(path), opt);
                if (over != null) o = over;
            }
        }
        catch (Exception) { /* a broken offsets.json is ignored; the built-in offsets are used */ }
        return o;
    }
}
