namespace ERNPCedits;

/// <summary>Resolves the game's global pointers by signature, so any game build that keeps these code patterns works
/// (the patterns are the Hexinton table's own). Nothing is hard-coded to one game version.</summary>
internal sealed class Sigs
{
    public long WorldChrMan;       // address of the global WorldChrMan pointer
    public long ParamPtr;          // address of the global SoloParamRepository pointer
    public long ChrSpawnFlag;      // the "is the world busy" byte the table's GetPtr_3 gated on (optional)
    public List<long> WorldChrManAll = new List<long>();   // every global the WorldChrMan pattern points at (first one is the default)
    public List<string> Report = new List<string>();

    sealed class Def
    {
        public string Name; public string[] Patterns; public int Disp; public int Add; public bool Required;
    }

    static readonly Def[] Defs = new Def[]
    {
        new Def { Name = "WorldChrMan", Required = true, Disp = 3, Add = 7,
            Patterns = new string[] { "48 8B 05 ?? ?? ?? ?? 48 85 C0 74 0F 48 39 88" } },
        new Def { Name = "WorldChrManB", Required = false, Disp = 10, Add = 14,      // the table's WorldChrManFinder (same global, other code)
            Patterns = new string[] { "48 8B FA 0F 11 41 70 48 8B 05" } },
        new Def { Name = "ParamPtr", Required = true, Disp = 3, Add = 7,
            Patterns = new string[] {
                "48 8B 0D ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 85 C0 0F 84 ?? ?? ?? ?? 48 8B 80 80 00 00 00 48 8B 90 80 00 00 00",
                "48 8B 0D ?? ?? ?? ?? 48 85 C9 0F 84 ?? ?? ?? ?? 45 33 C0 BA 8E 00 00 00" } },
        new Def { Name = "ChrSpawnFlag", Required = false, Disp = 2, Add = 7,
            Patterns = new string[] { "80 3D xx xx xx xx 00 0F 28 F0 74 xx 0F 57 C9" } },
    };

    public static Sigs Resolve(Game g)
    {
        Sigs s = new Sigs();
        foreach (Def d in Defs)
        {
            long found = 0;
            string note = "NOT FOUND";
            foreach (string pat in d.Patterns)
            {
                List<long> hits = Aob.Scan(g, pat, 8, d.Name == "ParamPtr" ? true : false);
                if (hits.Count == 0) continue;
                int? disp = g.ReadI32(hits[0] + d.Disp);
                if (disp == null) continue;
                found = hits[0] + d.Add + disp.Value;
                if (d.Name == "WorldChrMan" || d.Name == "WorldChrManB")
                    foreach (long h in hits)
                    {
                        int? dd = g.ReadI32(h + d.Disp);
                        if (dd != null) { long t = h + d.Add + dd.Value; if (!s.WorldChrManAll.Contains(t)) s.WorldChrManAll.Add(t); }
                    }
                note = string.Format("0x{0:X}  (eldenring.exe+0x{1:X}, {2} match{3})", found, found - g.Base, hits.Count, hits.Count == 1 ? "" : "es");
                break;
            }
            s.Report.Add((d.Required ? "" : "(optional) ") + d.Name + ": " + note);
            if (d.Name == "WorldChrMan") s.WorldChrMan = found;
            else if (d.Name == "WorldChrManB") { if (s.WorldChrMan == 0) s.WorldChrMan = found; }
            else if (d.Name == "ParamPtr") s.ParamPtr = found;
            else if (d.Name == "ChrSpawnFlag") s.ChrSpawnFlag = found;
        }
        return s;
    }

    public bool Ok { get { return WorldChrMan != 0 && ParamPtr != 0; } }
}
