using System.Diagnostics;
using System.Globalization;

namespace ERNPCedits;

/// <summary>The "Custom" tab: UI elements you add yourself (button, toggle, number box, live value, note) that read / write game memory,
/// kept in data\custom_ui.json, plus the choice of the app icon.
///
/// An address is written like Cheat Engine's:  eldenring.exe+3D5DF38  (a pointer chain adds offsets after commas:
/// eldenring.exe+3D5DF38,10,20 = read the pointer at the first address, add 10, read the pointer there, add 20).
/// All numbers in addresses are hexadecimal. Value types: byte, short, int, float, long.</summary>
internal sealed class CustomUiTool : ToolPage
{
    sealed class El
    {
        public string Type = "button", Title = "", Tip = "", Addr = "", VType = "int", Value = "1", Off = "0";
    }

    sealed class LiveItem
    {
        public El E;
        public UiCheck Check;          // toggles
        public NoteLabel Label;        // live values
    }

    static readonly string[] Types = new string[] { "Button", "Toggle", "Number box", "Live value", "Note" };
    static readonly string[] TypeKeys = new string[] { "button", "toggle", "number", "live", "note" };
    static readonly string[] VTypes = new string[] { "byte", "short", "int", "float", "long" };

    readonly List<El> els = new List<El>();
    readonly List<LiveItem> lives = new List<LiveItem>();
    Card listCard;
    NoteLabel iconNote;
    bool syncing;

    TextBox fTitle, fAddr, fValue, fOff, fTip;
    UiCombo cType, cVType;

    public CustomUiTool()
    {
        Name = "Custom";
        Title = "Custom";
        Subtitle = "Add your own buttons and switches, and choose the app icon.";
        Icon = Ic.Sliders;
    }

    static string FilePath()
    {
        return Path.Combine(Settings.AppDir(), "data", "custom_ui.json");
    }

    // ------------------------------------------------------------------ build
    public override void Build(Stack content)
    {
        Kit kit = Host.Kit;
        Load();

        Card ci = kit.AddCard(content, "App icon", "The icon of the window and the taskbar. Pick any .ico or .png file; it is remembered.", Ic.Eye);
        FlowRow r = kit.Row(ci);
        iconNote = kit.Note(r, IconText());
        iconNote.Tone = Theme.TextDim;
        iconNote.NoteFont = Theme.Body;
        r = kit.Row(ci);
        UiButton pick = kit.Button(r, "Choose icon...", BtnKind.Secondary, 0, Ic.Folder, "Pick an .ico or .png file.");
        UiButton def = kit.Button(r, "Use default icon", BtnKind.Ghost, 0, Ic.Reload, "Go back to the built-in icon (or to icon.ico / icon.png in the data folder, if you put one there).");
        pick.Click += delegate { PickIcon(); };
        def.Click += delegate { DefaultIcon(); };
        kit.Note(ci, "You can also drop a file named icon.ico or icon.png into the data folder (or next to ERedits.exe): it is used at the next start.");

        Card ca = kit.AddCard(content, "Add an element", "It appears in the list below at once and is saved in data\\custom_ui.json.", Ic.Plus);
        r = kit.Row(ca);
        cType = kit.Combo(r, "Type", 160, "Button: writes the value when pressed. Toggle: writes the On value when ticked and the Off value when not (and shows the real state). Number box: writes what you type. Live value: shows the value in the game. Note: plain text.");
        foreach (string t in Types) cType.Items.Add(t);
        cType.SelectedIndex = 0;
        fTitle = kit.Field(r, "Title", "", 220, "text shown on the element", "The text of the button / switch / label.");
        r = kit.Row(ca);
        fAddr = kit.Field(r, "Address", "", 300, "eldenring.exe+3D5DF38,10,20", "module+hex offset, then optional pointer offsets after commas (all hexadecimal). 'eldenring.exe' or 'base' is the game's base address.");
        cVType = kit.Combo(r, "Value type", 120, "How many bytes: byte 1, short 2, int 4, float 4 (decimal), long 8.");
        foreach (string t in VTypes) cVType.Items.Add(t);
        cVType.SelectedIndex = 2;
        r = kit.Row(ca);
        fValue = kit.Field(r, "Value / On value", "1", 130, "1", "Button: the value written. Toggle: the value when ticked. Number box: the starting text. Use 0x... for hex.");
        fOff = kit.Field(r, "Off value (toggle)", "0", 130, "0", "Toggle only: the value written when the switch is unticked.");
        fTip = kit.Field(r, "Tooltip (optional)", "", 260, "what it does", "Shown when the mouse rests on the element.");
        r = kit.Row(ca);
        UiButton add = kit.Button(r, "Add element", BtnKind.Primary, 0, Ic.Plus, "Adds the element to the list below.");
        UiButton open = kit.Button(r, "Open custom_ui.json", BtnKind.Ghost, 0, Ic.Folder, "Opens the file so you can edit it by hand. Use Reload afterwards.");
        UiButton reload = kit.Button(r, "Reload from file", BtnKind.Ghost, 0, Ic.Reload, "Reads custom_ui.json again.");
        add.Click += delegate { AddFromForm(); };
        open.Click += delegate { OpenFile(); };
        reload.Click += delegate { Load(); Rebuild(); Say("custom_ui.json loaded (" + els.Count + " element(s)).", "good"); };

        listCard = kit.AddCard(content, "Your elements", "Addresses are read and written in the running game. Elements stay put when you teleport or load.", Ic.Sliders);
        Rebuild();
    }

    // ------------------------------------------------------------------ app icon
    static string IconText()
    {
        string p = Settings.Get("icon");
        return string.IsNullOrWhiteSpace(p) ? "Icon: the built-in one (or icon.ico / icon.png from the data folder)." : "Icon file: " + p;
    }

    void PickIcon()
    {
        try
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Choose the app icon";
                d.Filter = "Icons and images (*.ico;*.png)|*.ico;*.png";
                if (d.ShowDialog() != DialogResult.OK) return;
                Settings.Set("icon", d.FileName);
                Theme.ResetIcon();
                System.Drawing.Icon ic = Theme.AppIcon();
                if (ic != null && Host.Main != null) Host.Main.Icon = ic;
                iconNote.Text = IconText();
                Say("App icon changed.", "good");
            }
        }
        catch (Exception ex) { Say("Could not use that icon: " + ex.Message, "bad"); }
    }

    void DefaultIcon()
    {
        try
        {
            Settings.Set("icon", "");
            Theme.ResetIcon();
            System.Drawing.Icon ic = Theme.AppIcon();
            if (ic != null && Host.Main != null) Host.Main.Icon = ic;
            iconNote.Text = IconText();
            Say("Back to the default icon.", "good");
        }
        catch (Exception ex) { Say("Could not change the icon: " + ex.Message, "bad"); }
    }

    // ------------------------------------------------------------------ the saved list
    void Load()
    {
        els.Clear();
        try
        {
            string p = FilePath();
            if (!File.Exists(p)) return;
            object root = Json.Parse(File.ReadAllText(p));
            object arr = root;
            if (Json.IsObj(root)) arr = Json.First(root, "elements", "items");
            List<object> list = arr as List<object>;
            if (list == null) return;
            foreach (object o in list)
            {
                if (!Json.IsObj(o)) continue;
                El e = new El();
                e.Type = (Json.Text(Json.Get(o, "type")) ?? "button").ToLowerInvariant();
                e.Title = Json.Text(Json.Get(o, "title")) ?? "";
                e.Tip = Json.Text(Json.Get(o, "tip")) ?? "";
                e.Addr = Json.Text(Json.Get(o, "addr")) ?? "";
                e.VType = (Json.Text(Json.Get(o, "vtype")) ?? "int").ToLowerInvariant();
                e.Value = Json.Text(Json.Get(o, "value")) ?? "1";
                e.Off = Json.Text(Json.Get(o, "off")) ?? "0";
                if (Array.IndexOf(TypeKeys, e.Type) < 0) e.Type = "button";
                if (Array.IndexOf(VTypes, e.VType) < 0) e.VType = "int";
                els.Add(e);
            }
        }
        catch (Exception ex)
        {
            Say("custom_ui.json could not be read: " + ex.Message, "bad");
        }
    }

    bool Save()
    {
        try
        {
            List<object> list = new List<object>();
            foreach (El e in els)
            {
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["type"] = e.Type; d["title"] = e.Title; d["tip"] = e.Tip; d["addr"] = e.Addr;
                d["vtype"] = e.VType; d["value"] = e.Value; d["off"] = e.Off;
                list.Add(d);
            }
            Dictionary<string, object> root = new Dictionary<string, object>();
            root["elements"] = list;
            string p = FilePath();
            Directory.CreateDirectory(Path.GetDirectoryName(p));
            File.WriteAllText(p, Json.Enc(root, ""), new System.Text.UTF8Encoding(false));
            return true;
        }
        catch (Exception ex)
        {
            Say("custom_ui.json could not be saved: " + ex.Message, "bad");
            return false;
        }
    }

    void OpenFile()
    {
        try
        {
            if (!File.Exists(FilePath())) Save();
            Process.Start(new ProcessStartInfo(FilePath()) { UseShellExecute = true });
        }
        catch (Exception ex) { Say("Could not open the file: " + ex.Message, "bad"); }
    }

    void AddFromForm()
    {
        El e = new El();
        e.Type = TypeKeys[Math.Max(0, cType.SelectedIndex)];
        e.Title = (fTitle.Text ?? "").Trim();
        e.Addr = (fAddr.Text ?? "").Trim();
        e.VType = VTypes[Math.Max(0, cVType.SelectedIndex)];
        e.Value = (fValue.Text ?? "").Trim();
        e.Off = (fOff.Text ?? "").Trim();
        e.Tip = (fTip.Text ?? "").Trim();
        if (e.Title == "") { Say("Give the element a title first.", "bad"); return; }
        if (e.Type != "note")
        {
            string err; long a;
            // the syntax is checked now; the pointers are followed later, in the game
            if (!ParseAddr(e.Addr, out a, out err, null)) { Say(err, "bad"); return; }
            if ((e.Type == "button" || e.Type == "toggle") && !CheckValue(e.VType, e.Value)) { Say("The value '" + e.Value + "' is not a valid " + e.VType + ".", "bad"); return; }
            if (e.Type == "toggle" && !CheckValue(e.VType, e.Off)) { Say("The off value '" + e.Off + "' is not a valid " + e.VType + ".", "bad"); return; }
        }
        els.Add(e);
        if (Save()) Say("Element '" + e.Title + "' added.", "good");
        fTitle.Text = "";
        Rebuild();
    }

    // ------------------------------------------------------------------ the list on screen
    void Rebuild()
    {
        lives.Clear();
        foreach (Control c in listCard.Body.Controls.Cast<Control>().ToList())
        {
            listCard.Body.Controls.Remove(c);
            c.Dispose();
        }
        Kit kit = Host.Kit;
        if (els.Count == 0)
        {
            kit.Note(listCard, "Nothing here yet. Add an element above: for example a Button with address eldenring.exe+3D5DF38,10 and value 1.");
        }
        foreach (El e in els)
        {
            El el = e;
            FlowRow r = kit.Row(listCard);
            string tip = string.IsNullOrEmpty(el.Tip) ? (el.Type == "note" ? null : el.Addr + "  (" + el.VType + ")") : el.Tip;
            if (el.Type == "button")
            {
                UiButton b = kit.Button(r, el.Title, BtnKind.Secondary, 0, null, tip);
                b.Click += delegate { Run(el, el.Value); };
            }
            else if (el.Type == "toggle")
            {
                UiCheck c = kit.Check(r, el.Title, false, tip);
                LiveItem li = new LiveItem(); li.E = el; li.Check = c;
                lives.Add(li);
                c.CheckedChanged += delegate { if (!syncing) Run(el, c.Checked ? el.Value : el.Off, c); };
            }
            else if (el.Type == "number")
            {
                TextBox tb = kit.Field(r, el.Title, el.Value, 150, "value", tip);
                UiButton b = kit.Button(r, "Set", BtnKind.Secondary, 0, Ic.Check, "Writes the typed value into the game.");
                b.Click += delegate { Run(el, tb.Text); };
            }
            else if (el.Type == "live")
            {
                NoteLabel n = kit.Note(r, el.Title + ": -");
                n.Tone = Theme.Text;
                n.NoteFont = Theme.Body;
                LiveItem li = new LiveItem(); li.E = el; li.Label = n;
                lives.Add(li);
            }
            else
            {
                NoteLabel n = kit.Note(r, el.Title);
                n.Tone = Theme.TextDim;
                n.NoteFont = Theme.Body;
            }
            UiButton rm = kit.Button(r, "Remove", BtnKind.Ghost, 0, Ic.Remove, "Takes this element out of the list.");
            rm.Click += delegate
            {
                els.Remove(el);
                Save();
                Rebuild();
            };
        }
        listCard.PerformLayout();
        if (listCard.Parent != null) listCard.Parent.PerformLayout();
    }

    // ------------------------------------------------------------------ talking to the game
    void Run(El e, string text) { Run(e, text, null); }

    void Run(El e, string text, UiCheck revert)
    {
        GameTools t = T;
        string err;
        if (t == null) { Fail(revert, "Start Elden Ring first - ERedits is not attached to the game yet."); return; }
        if (t.W.PlayerChr == 0) { Fail(revert, "Load into the game world first (the game may be loading)."); return; }
        long a;
        if (!ParseAddr(e.Addr, out a, out err, t.G)) { Fail(revert, err); return; }
        if (!WriteVal(t.G, a, e.VType, text, out err)) { Fail(revert, err); return; }
        Say(e.Title + ": wrote " + text + " (" + e.VType + ") to 0x" + a.ToString("X") + ".", "good");
    }

    void Fail(UiCheck revert, string msg)
    {
        if (revert != null)
        {
            syncing = true;
            try { revert.Checked = !revert.Checked; } finally { syncing = false; }
        }
        Say(msg, "bad");
    }

    public override void Tick(GameTools t, int tick)
    {
        if (tick % 5 != 0 || lives.Count == 0) return;
        foreach (LiveItem li in lives)
        {
            try
            {
                long a; string err;
                double? v = null;
                if (ParseAddr(li.E.Addr, out a, out err, t.G)) v = ReadVal(t.G, a, li.E.VType);
                if (li.Label != null)
                    li.Label.Text = li.E.Title + ": " + (v.HasValue ? v.Value.ToString("0.####", CultureInfo.InvariantCulture) : "-");
                if (li.Check != null && v.HasValue)
                {
                    double on;
                    if (TryNum(li.E.Value, out on))
                    {
                        bool isOn = Math.Abs(v.Value - on) < 0.0001;
                        if (isOn != li.Check.Checked)
                        {
                            syncing = true;
                            try { li.Check.Checked = isOn; } finally { syncing = false; }
                        }
                    }
                }
            }
            catch (Exception) { }
        }
    }

    // ------------------------------------------------------------------ address and value helpers
    static bool TryHex(string s, out long v)
    {
        v = 0;
        s = (s ?? "").Trim();
        bool neg = false;
        if (s.StartsWith("-")) { neg = true; s = s.Substring(1).Trim(); }
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
        if (s.Length == 0) return false;
        if (!long.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v)) return false;
        if (neg) v = -v;
        return true;
    }

    /// <summary>Works out the address. With g = null only the syntax is checked; with a game the pointer chain is followed.</summary>
    static bool ParseAddr(string spec, out long addr, out string err, Game g)
    {
        addr = 0; err = null;
        if (string.IsNullOrWhiteSpace(spec)) { err = "Type an address first, for example eldenring.exe+3D5DF38,10."; return false; }
        string[] parts = spec.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) { err = "Type an address first."; return false; }
        string first = parts[0].Trim();
        int plus = first.IndexOf('+');
        string head = plus >= 0 ? first.Substring(0, plus).Trim() : first;
        string rest = plus >= 0 ? first.Substring(plus + 1).Trim() : "";
        long baseAddr;
        if (head.Equals("eldenring.exe", StringComparison.OrdinalIgnoreCase) || head.Equals("base", StringComparison.OrdinalIgnoreCase))
            baseAddr = g != null ? g.Base : 0;
        else if (!TryHex(head, out baseAddr)) { err = "The address must start with eldenring.exe or a hexadecimal number: '" + head + "'."; return false; }
        long off = 0;
        if (rest != "" && !TryHex(rest, out off)) { err = "'" + rest + "' is not a hexadecimal offset."; return false; }
        long cur = baseAddr + off;
        for (int i = 1; i < parts.Length; i++)
        {
            long o;
            if (!TryHex(parts[i], out o)) { err = "'" + parts[i].Trim() + "' is not a hexadecimal offset."; return false; }
            if (g == null) continue;
            long p = g.ReadPtr(cur);
            if (p == 0) { err = "The pointer chain is not ready yet (not in the world, or the address is wrong)."; return false; }
            cur = p + o;
        }
        addr = cur;
        return true;
    }

    static bool TryNum(string s, out double d)
    {
        d = 0;
        s = (s ?? "").Trim();
        if (s.Length == 0) return false;
        long n;
        string h = s.StartsWith("-") ? s.Substring(1) : s;
        if (h.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            if (!TryHex(s, out n)) return false;
            d = n;
            return true;
        }
        return double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out d);
    }

    static bool CheckValue(string vtype, string text)
    {
        double d;
        return TryNum(text, out d);
    }

    static bool WriteVal(Game g, long a, string vtype, string text, out string err)
    {
        err = null;
        double d;
        if (!TryNum(text, out d)) { err = "'" + text + "' is not a number."; return false; }
        bool ok;
        switch (vtype)
        {
            case "byte": ok = g.WriteU8(a, (byte)(long)d); break;
            case "short": ok = g.WriteI16(a, (short)(long)d); break;
            case "float": ok = g.WriteF32(a, (float)d); break;
            case "long": ok = g.Write(a, BitConverter.GetBytes((long)d)); break;
            default: ok = g.WriteI32(a, (int)(long)d); break;
        }
        if (!ok) err = "Writing to 0x" + a.ToString("X") + " failed (wrong address?).";
        return ok;
    }

    static double? ReadVal(Game g, long a, string vtype)
    {
        switch (vtype)
        {
            case "byte": { byte? v = g.ReadU8(a); return v.HasValue ? (double?)v.Value : null; }
            case "short": { short? v = g.ReadI16(a); return v.HasValue ? (double?)v.Value : null; }
            case "float": { float? v = g.ReadF32(a); return v.HasValue ? (double?)v.Value : null; }
            case "long": { byte[] b = g.Read(a, 8); return b == null ? null : (double?)BitConverter.ToInt64(b, 0); }
            default: { int? v = g.ReadI32(a); return v.HasValue ? (double?)v.Value : null; }
        }
    }
}
