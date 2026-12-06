using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace ERNPCedits;

/// <summary>What the summons table needs to draw a row (set on ListViewItem.Tag).</summary>
internal sealed class RowTag
{
    public string Mode;
    public double HpRatio = -1;
    public string State = "";
    public bool Alive, Pending, God;
}

internal delegate bool CellPainter(Graphics g, Rectangle r, ListViewItem item, int col, bool selected, bool hot);

/// <summary>Details list drawn by us: quiet header, subtle row dividers, accent bar on the selected row, hover row, dark scroll bars.
/// An optional Painter draws chosen cells (side dot, HP bar, state pill); everything else is plain text.</summary>
internal sealed class UiListView : ListView
{
    int hot = -1;
    ImageList rowImages;
    public CellPainter Painter;

    public UiListView()
    {
        View = View.Details;
        FullRowSelect = true;
        HideSelection = false;
        MultiSelect = false;
        BorderStyle = BorderStyle.None;
        OwnerDraw = true;
        DoubleBuffered = true;
        GridLines = false;
        HeaderStyle = ColumnHeaderStyle.Nonclickable;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        Font = Theme.Body;
        RowHeight = Theme.S(36);
        Theme.DarkNative(this, "DarkMode_Explorer");
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int RowHeight
    {
        set
        {
            if (rowImages != null) rowImages.Dispose();
            rowImages = new ImageList();
            rowImages.ImageSize = new Size(1, Math.Max(16, value));
            SmallImageList = rowImages;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        ListViewItem it = GetItemAt(e.X, e.Y);
        int idx = it == null ? -1 : it.Index;
        if (idx != hot)
        {
            int old = hot;
            hot = idx;
            if (old >= 0 && old < Items.Count) RedrawItems(old, old, false);
            if (hot >= 0 && hot < Items.Count) RedrawItems(hot, hot, false);
        }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        int old = hot;
        hot = -1;
        if (old >= 0 && old < Items.Count) RedrawItems(old, old, false);
        base.OnMouseLeave(e);
    }

    protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
    {
        Graphics g = e.Graphics;
        Rectangle r = e.Bounds;
        using (SolidBrush b = new SolidBrush(Theme.Mix(Theme.Surface, Theme.Bg, 0.5f))) g.FillRectangle(b, r);
        using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
        TextRenderer.DrawText(g, e.Header.Text, Theme.CaptionSemi, new Rectangle(r.X + Theme.S(12), r.Y, Math.Max(4, r.Width - Theme.S(16)), r.Height), Theme.TextMute,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }

    protected override void OnDrawItem(DrawListViewItemEventArgs e)
    {
        e.DrawDefault = false;
    }

    protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
    {
        Graphics g = e.Graphics;
        Rectangle r = e.Bounds;
        int col = e.ColumnIndex;
        if (col == 0 && Columns.Count > 0) r = new Rectangle(r.X, r.Y, Columns[0].Width, r.Height);
        bool sel = e.Item.Selected;
        bool hotRow = e.ItemIndex == hot;
        Color bg = sel ? Theme.Mix(Theme.Surface, Theme.Accent, 0.14f) : (hotRow ? Theme.Raised : Theme.Surface);
        using (SolidBrush b = new SolidBrush(bg)) g.FillRectangle(b, r);
        using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
        if (sel && col == 0)
            using (SolidBrush a = new SolidBrush(Theme.Accent)) g.FillRectangle(a, r.X, r.Y + Theme.S(6), Theme.S(3), Math.Max(2, r.Height - Theme.S(12)));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Painter != null && Painter(g, r, e.Item, col, sel, hotRow)) return;
        string t = e.SubItem != null ? e.SubItem.Text : "";
        Color fore = (t == "-" || t == "") ? Theme.TextMute : (col == 0 ? Theme.TextDim : Theme.Text);
        TextRenderer.DrawText(g, t, Font, new Rectangle(r.X + Theme.S(12), r.Y, Math.Max(4, r.Width - Theme.S(16)), r.Height - 1), fore,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}

/// <summary>Draggable divider between the page area and the summons table.</summary>
internal sealed class HSplit : Control
{
    bool drag, over;
    int startY, startVal;
    public int Value;                                    // height of the lower panel
    public event EventHandler Moved;

    public HSplit()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.HSplit;
        Height = Theme.S(8);
        TabStop = false;
    }

    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { drag = true; startY = Cursor.Position.Y; startVal = Value; Capture = true; }
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (drag)
        {
            Value = startVal - (Cursor.Position.Y - startY);
            if (Moved != null) Moved(this, EventArgs.Empty);
        }
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e) { drag = false; Capture = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Bg);
        Color c = (over || drag) ? Theme.Accent : Theme.BorderStrong;
        int cx = Width / 2, cy = Height / 2;
        using (SolidBrush b = new SolidBrush(c))
            for (int i = -1; i <= 1; i++) g.FillEllipse(b, (float)(cx + i * Theme.S(9) - Theme.S(2)), cy - Theme.Sf(1.5f), (float)Theme.S(4), (float)Theme.S(3));
    }
}

/// <summary>Short message that fades in at the bottom-right of the window and out again; never takes focus.</summary>
internal sealed class Toast : Form
{
    static Toast current;
    readonly Form host;
    readonly string msg;
    readonly Color tone;
    readonly Ic icon;
    readonly int ms;
    bool closing;

    public static void Show(Form owner, string msg, string kind)
    {
        try
        {
            if (owner == null || owner.IsDisposed || !owner.Visible || owner.WindowState == FormWindowState.Minimized) return;
            if (string.IsNullOrEmpty(msg)) return;
            if (current != null && !current.IsDisposed) { Toast old = current; current = null; old.Dismiss(true); }
            Toast t = new Toast(owner, msg, kind);
            current = t;
            t.Present();
        }
        catch (Exception) { }
    }

    Toast(Form owner, string message, string kind)
    {
        host = owner;
        msg = message;
        tone = kind == "bad" ? Theme.Bad : (kind == "good" ? Theme.Good : Theme.Info);
        icon = kind == "bad" ? Ic.Error : (kind == "good" ? Ic.Check : Ic.Info);
        ms = kind == "bad" ? 6000 : 3400;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Theme.Raised;
        Font = Theme.Body;
        Opacity = 0;
        int maxText = Theme.S(380);
        int tw = Math.Min(maxText, Theme.TextWidth(msg, Theme.Body) + Theme.S(4));
        int th = Theme.TextHeight(msg, Theme.Body, tw);
        ClientSize = new Size(tw + Theme.S(62), Math.Max(Theme.S(48), th + Theme.S(26)));
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        host.LocationChanged += Reposition;
        host.SizeChanged += Reposition;
        Click += delegate { Dismiss(false); };
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080;        // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
            return cp;
        }
    }

    void Reposition(object sender, EventArgs e)
    {
        if (IsDisposed || host.IsDisposed) return;
        Rectangle r = host.RectangleToScreen(host.ClientRectangle);
        Location = new Point(r.Right - Width - Theme.S(22), r.Bottom - Height - Theme.S(46));
    }

    void Present()
    {
        Reposition(null, EventArgs.Empty);
        Show(host);
        Fx.Run(delegate
        {
            if (IsDisposed || closing) return false;
            double o = Opacity + 0.12;
            if (o >= 0.97) { Opacity = 0.97; return false; }
            Opacity = o;
            return true;
        });
        System.Windows.Forms.Timer life = new System.Windows.Forms.Timer();
        life.Interval = ms;
        life.Tick += delegate { life.Stop(); life.Dispose(); Dismiss(false); };
        life.Start();
    }

    void Dismiss(bool immediately)
    {
        if (closing || IsDisposed) return;
        closing = true;
        if (current == this) current = null;
        if (immediately) { Detach(); Close(); return; }
        Fx.Run(delegate
        {
            if (IsDisposed) return false;
            double o = Opacity - 0.1;
            if (o <= 0.02) { Detach(); Close(); return false; }
            Opacity = o;
            return true;
        });
    }

    void Detach()
    {
        host.LocationChanged -= Reposition;
        host.SizeChanged -= Reposition;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Raised);
        using (Pen p = new Pen(Theme.BorderStrong)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        using (SolidBrush b = new SolidBrush(tone)) g.FillRectangle(b, 0, 0, Theme.S(3), Height);
        int isz = Theme.S(18);
        Icons.Draw(g, icon, new Rectangle(Theme.S(16), (Height - isz) / 2, isz, isz), tone, 1.8f);
        TextRenderer.DrawText(g, msg, Theme.Body, new Rectangle(Theme.S(46), Theme.S(10), Width - Theme.S(58), Height - Theme.S(20)), Theme.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
    }
}

internal sealed class DarkColors : ProfessionalColorTable
{
    public override Color ToolStripDropDownBackground { get { return Theme.Raised; } }
    public override Color ImageMarginGradientBegin { get { return Theme.Raised; } }
    public override Color ImageMarginGradientMiddle { get { return Theme.Raised; } }
    public override Color ImageMarginGradientEnd { get { return Theme.Raised; } }
    public override Color MenuBorder { get { return Theme.BorderStrong; } }
    public override Color MenuItemBorder { get { return Theme.Hover; } }
    public override Color MenuItemSelected { get { return Theme.Hover; } }
    public override Color MenuItemSelectedGradientBegin { get { return Theme.Hover; } }
    public override Color MenuItemSelectedGradientEnd { get { return Theme.Hover; } }
    public override Color SeparatorDark { get { return Theme.Border; } }
    public override Color SeparatorLight { get { return Theme.Border; } }
}

internal sealed class DarkRenderer : ToolStripProfessionalRenderer
{
    public DarkRenderer() : base(new DarkColors()) { RoundedEdges = false; }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? Theme.Text : Theme.TextMute;
        base.OnRenderItemText(e);
    }
}

/// <summary>Read-only monospace viewer for reports and logs, with Copy.</summary>
internal sealed class TextViewer : Form
{
    readonly TextBox box = new TextBox();
    readonly Frame frame;
    readonly UiButton copy = new UiButton();
    readonly UiButton close = new UiButton();
    readonly Label head = new Label();

    public TextViewer(string caption, string text)
    {
        Theme.StyleForm(this);
        Text = caption;
        ClientSize = new Size(Theme.S(820), Theme.S(560));
        MinimumSize = new Size(Theme.S(480), Theme.S(320));
        StartPosition = FormStartPosition.CenterParent;
        KeyPreview = true;

        head.Text = caption; head.Font = Theme.H2; head.ForeColor = Theme.Text; head.AutoSize = false;
        head.TextAlign = ContentAlignment.MiddleLeft;
        box.Multiline = true; box.ReadOnly = true; box.ScrollBars = ScrollBars.Both; box.WordWrap = false;
        box.BorderStyle = BorderStyle.None; box.Font = Theme.Mono;
        box.Text = (text ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");
        frame = new Frame(box, false);
        Theme.DarkNative(box, "DarkMode_Explorer");
        copy.Text = "Copy all"; copy.Icon = Ic.Copy; copy.Kind = BtnKind.Secondary;
        close.Text = "Close"; close.Kind = BtnKind.Primary;
        copy.Click += delegate { try { Clipboard.SetText(box.Text); } catch (Exception) { } };
        close.Click += delegate { Close(); };
        Controls.Add(head); Controls.Add(frame); Controls.Add(copy); Controls.Add(close);
        KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; } };
        Resize += delegate { LayoutAll(); };
        Shown += delegate { box.SelectionStart = 0; box.SelectionLength = 0; };
        LayoutAll();
    }

    void LayoutAll()
    {
        int m = Theme.S(20), w = ClientSize.Width, h = ClientSize.Height;
        head.SetBounds(m, Theme.S(14), w - 2 * m, Theme.S(32));
        close.SetBounds(w - m - Theme.S(100), h - m - Theme.S(34) + Theme.S(10), Theme.S(100), Theme.S(34));
        copy.SetBounds(w - m - Theme.S(100) - Theme.S(10) - Theme.S(120), close.Top, Theme.S(120), Theme.S(34));
        frame.SetBounds(m, Theme.S(54), w - 2 * m, Math.Max(40, close.Top - Theme.S(54) - Theme.S(14)));
    }
}
