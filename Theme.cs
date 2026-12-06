using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace ERNPCedits;

/// <summary>The design system: colours, type scale, spacing and a few drawing helpers shared by every window.
/// Dark, neutral surfaces with ONE accent (a muted gold) and three semantic side colours (ally / enemy / independent).</summary>
internal static class Theme
{
    // ---- surfaces (darkest to lightest)
    public static readonly Color Bg = Color.FromArgb(14, 16, 19);
    public static readonly Color Sidebar = Color.FromArgb(18, 21, 26);
    public static readonly Color Surface = Color.FromArgb(23, 27, 33);
    public static readonly Color Raised = Color.FromArgb(30, 35, 43);
    public static readonly Color Hover = Color.FromArgb(38, 44, 54);
    public static readonly Color Border = Color.FromArgb(39, 45, 55);
    public static readonly Color BorderStrong = Color.FromArgb(58, 66, 80);

    // ---- text
    public static readonly Color Text = Color.FromArgb(231, 233, 237);
    public static readonly Color TextDim = Color.FromArgb(163, 170, 182);
    public static readonly Color TextMute = Color.FromArgb(110, 118, 131);

    // ---- accent and semantic colours
    public static readonly Color Accent = Color.FromArgb(212, 169, 79);
    public static readonly Color AccentHover = Color.FromArgb(226, 188, 105);
    public static readonly Color AccentPress = Color.FromArgb(185, 143, 58);
    public static readonly Color OnAccent = Color.FromArgb(24, 20, 10);
    public static readonly Color Ally = Color.FromArgb(76, 183, 130);
    public static readonly Color Enemy = Color.FromArgb(229, 100, 106);
    public static readonly Color Indep = Color.FromArgb(227, 163, 59);
    public static readonly Color Info = Color.FromArgb(111, 163, 232);
    public static readonly Color Good = Ally;
    public static readonly Color Bad = Enemy;
    public static readonly Color Warn = Indep;

    // ---- DPI: all pixel constants go through S()
    public static float Scale = 1f;

    public static int S(int px) { return (int)Math.Round(px * Scale); }
    public static float Sf(float px) { return px * Scale; }

    public static void InitDpi()
    {
        try
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) Scale = Math.Max(1f, g.DpiX / 96f);
        }
        catch (Exception) { Scale = 1f; }
    }

    // ---- type scale (points scale with the system DPI by themselves)
    public static readonly Font Body = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Semi = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Caption = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font CaptionSemi = new Font("Segoe UI Semibold", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font H1 = new Font("Segoe UI Semibold", 15f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font H2 = new Font("Segoe UI Semibold", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Brand = new Font("Segoe UI Semibold", 12f, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font Mono = new Font("Consolas", 10f, FontStyle.Regular, GraphicsUnit.Point);

    public static Color KindColor(string kind)
    {
        if (kind == "good") return Good;
        if (kind == "bad") return Bad;
        if (kind == "info") return Info;
        return TextMute;
    }

    public static Color SideColor(string mode)
    {
        if (mode == "ally") return Ally;
        if (mode == "enemy") return Enemy;
        if (mode == "indep") return Indep;
        return TextMute;
    }

    public static Color Mix(Color a, Color b, float t)
    {
        if (t < 0) t = 0;
        if (t > 1) t = 1;
        return Color.FromArgb(
            (int)Math.Round(a.R + (b.R - a.R) * t),
            (int)Math.Round(a.G + (b.G - a.G) * t),
            (int)Math.Round(a.B + (b.B - a.B) * t));
    }

    public static int TextWidth(string s, Font f)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        return TextRenderer.MeasureText(s, f, new Size(int.MaxValue / 2, 0), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
    }

    public static int TextHeight(string s, Font f, int maxWidth)
    {
        if (string.IsNullOrEmpty(s)) return f.Height;
        return TextRenderer.MeasureText(s, f, new Size(Math.Max(10, maxWidth), 0), TextFormatFlags.NoPadding | TextFormatFlags.WordBreak).Height;
    }

    // ---- rounded rectangles
    public static GraphicsPath RoundPath(RectangleF r, float radius)
    {
        GraphicsPath p = new GraphicsPath();
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0.5f) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void FillRound(Graphics g, Color c, RectangleF r, float radius)
    {
        using (GraphicsPath p = RoundPath(r, radius))
        using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
    }

    /// <summary>A 1px outline that sits INSIDE the rectangle.</summary>
    public static void StrokeRound(Graphics g, Color c, RectangleF r, float radius, float width)
    {
        RectangleF q = new RectangleF(r.X + width / 2f, r.Y + width / 2f, r.Width - width, r.Height - width);
        using (GraphicsPath p = RoundPath(q, Math.Max(0, radius - width / 2f)))
        using (Pen pen = new Pen(c, width)) g.DrawPath(pen, p);
    }

    // ---- native helpers (all best-effort: a failure only means a lighter look)
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

    /// <summary>Dark title bar (and, on Windows 11, a title bar in the window colour).</summary>
    public static void DarkTitle(Form f)
    {
        try
        {
            if (!f.IsHandleCreated) return;
            int on = 1;
            DwmSetWindowAttribute(f.Handle, 20, ref on, 4);
            DwmSetWindowAttribute(f.Handle, 19, ref on, 4);
            int cap = ColorTranslator.ToWin32(Bg);
            DwmSetWindowAttribute(f.Handle, 35, ref cap, 4);
            int txt = ColorTranslator.ToWin32(Text);
            DwmSetWindowAttribute(f.Handle, 36, ref txt, 4);
            int brd = ColorTranslator.ToWin32(Border);
            DwmSetWindowAttribute(f.Handle, 34, ref brd, 4);
        }
        catch (Exception) { }
    }

    /// <summary>Dark scroll bars / native parts for a control ("DarkMode_Explorer", or "DarkMode_CFD" for combo boxes).</summary>
    public static void DarkNative(Control c, string theme)
    {
        EventHandler apply = delegate
        {
            try { SetWindowTheme(c.Handle, theme, null); } catch (Exception) { }
        };
        if (c.IsHandleCreated) apply(c, EventArgs.Empty);
        c.HandleCreated += apply;
    }

    public static ToolTip MakeTip()
    {
        ToolTip t = new ToolTip();
        t.OwnerDraw = true;
        t.ShowAlways = true;
        t.AutoPopDelay = 20000;
        t.InitialDelay = 450;
        t.ReshowDelay = 120;
        t.Popup += delegate (object s, PopupEventArgs e)
        {
            string text = t.GetToolTip(e.AssociatedControl) ?? "";
            int maxW = S(380);
            int w = Math.Min(maxW, TextWidth(text, Caption) + S(4));
            int h = TextHeight(text, Caption, w);
            e.ToolTipSize = new Size(w + S(22), h + S(16));
        };
        t.Draw += delegate (object s, DrawToolTipEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Raised);
            using (Pen p = new Pen(BorderStrong)) g.DrawRectangle(p, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
            Rectangle r = new Rectangle(S(11), S(8), e.Bounds.Width - S(22), e.Bounds.Height - S(16));
            TextRenderer.DrawText(g, e.ToolTipText, Caption, r, Text, TextFormatFlags.NoPadding | TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top);
        };
        return t;
    }

    /// <summary>The brand mark (a four-point gold spark on a dark tile), used for the taskbar icon and the sidebar.</summary>
    public static void DrawMark(Graphics g, RectangleF r, bool tile)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (tile) FillRound(g, Color.FromArgb(24, 28, 36), r, r.Width * 0.22f);
        float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f;
        float R = r.Width * (tile ? 0.34f : 0.5f), k = R * 0.26f;
        PointF[] pts = new PointF[]
        {
            new PointF(cx, cy - R), new PointF(cx + k, cy - k), new PointF(cx + R, cy), new PointF(cx + k, cy + k),
            new PointF(cx, cy + R), new PointF(cx - k, cy + k), new PointF(cx - R, cy), new PointF(cx - k, cy - k)
        };
        using (SolidBrush b = new SolidBrush(Accent)) g.FillPolygon(b, pts);
    }

    static Icon customIcon;
    static bool customIconTried;

    /// <summary>Forgets the loaded icon so the next AppIcon() call reads the icon file again (after the user picked another one).</summary>
    public static void ResetIcon() { customIcon = null; customIconTried = false; }

    /// <summary>The icon file in use: the path saved as "icon" in ERedits.cfg, else icon.ico / ERedits.ico / icon.png / ERedits.png
    /// in the data folder or next to the exe. Null = none (the drawn mark is used).</summary>
    static Icon LoadCustomIcon()
    {
        List<string> paths = new List<string>();
        string saved = Settings.Get("icon");
        if (!string.IsNullOrWhiteSpace(saved)) paths.Add(saved.Trim());
        string app = Settings.AppDir();
        foreach (string dir in new string[] { Path.Combine(app, "data"), app })
            foreach (string nm in new string[] { "icon.ico", "ERedits.ico", "icon.png", "ERedits.png" })
                paths.Add(Path.Combine(dir, nm));
        foreach (string p in paths)
        {
            try
            {
                if (!File.Exists(p)) continue;
                if (p.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    using (Bitmap src = new Bitmap(p))
                    using (Bitmap bmp = new Bitmap(src, new Size(64, 64)))
                    {
                        IntPtr h = bmp.GetHicon();
                        return (Icon)Icon.FromHandle(h).Clone();
                    }
                }
                return new Icon(p);
            }
            catch (Exception) { }
        }
        return null;
    }

    public static Icon AppIcon()
    {
        if (!customIconTried)
        {
            customIconTried = true;
            customIcon = LoadCustomIcon();
        }
        if (customIcon != null) return (Icon)customIcon.Clone();
        try
        {
            using (Bitmap bmp = new Bitmap(64, 64))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    DrawMark(g, new RectangleF(2, 2, 60, 60), true);
                }
                IntPtr h = bmp.GetHicon();
                Icon ic = Icon.FromHandle(h);
                return (Icon)ic.Clone();
            }
        }
        catch (Exception) { return null; }
    }

    /// <summary>Common form setup: window colour, font, dark title bar, icon.</summary>
    public static void StyleForm(Form f)
    {
        f.BackColor = Bg;
        f.ForeColor = Text;
        f.Font = Body;
        f.AutoScaleMode = AutoScaleMode.None;
        Icon ic = AppIcon();
        if (ic != null) f.Icon = ic;
        f.HandleCreated += delegate { DarkTitle(f); };
        f.Shown += delegate { DarkTitle(f); };
    }
}

/// <summary>One shared 15 ms animation clock. A step returns true while it wants to keep running.</summary>
internal static class Fx
{
    static readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    static readonly List<Func<bool>> steps = new List<Func<bool>>();
    static bool inTick;
    static readonly List<Func<bool>> added = new List<Func<bool>>();

    static Fx()
    {
        timer.Interval = 15;
        timer.Tick += delegate { Tick(); };
    }

    public static void Run(Func<bool> step)
    {
        if (inTick) added.Add(step); else steps.Add(step);
        if (!timer.Enabled) timer.Start();
    }

    static void Tick()
    {
        inTick = true;
        try
        {
            for (int i = steps.Count - 1; i >= 0; i--)
            {
                bool keep = false;
                try { keep = steps[i](); } catch (Exception) { keep = false; }
                if (!keep) steps.RemoveAt(i);
            }
        }
        finally { inTick = false; }
        if (added.Count > 0) { steps.AddRange(added); added.Clear(); }
        if (steps.Count == 0) timer.Stop();
    }
}
