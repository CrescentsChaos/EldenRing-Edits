using System.Drawing.Drawing2D;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ERNPCedits;

internal enum BtnKind { Secondary, Primary, Ghost, Danger, Ally, Enemy, Indep, Swatch }

/// <summary>A flat, custom-drawn button with hover / press feedback, an optional icon and a keyboard focus ring.</summary>
internal sealed class UiButton : Button
{
    public BtnKind Kind = BtnKind.Secondary;
    public Ic? Icon;
    float hover;
    bool over, down, animating;

    public UiButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Theme.Body;
        TabStop = true;
    }

    void Kick()
    {
        if (animating) return;
        animating = true;
        Fx.Run(delegate
        {
            if (IsDisposed) { animating = false; return false; }
            float t = (over && Enabled) ? 1f : 0f;
            hover += (t - hover) * 0.34f;
            if (Math.Abs(t - hover) < 0.03f) { hover = t; animating = false; Invalidate(); return false; }
            Invalidate();
            return true;
        });
    }

    protected override void OnMouseEnter(EventArgs e) { over = true; Kick(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; down = false; Kick(); Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Kick(); Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    bool IsSide { get { return Kind == BtnKind.Ally || Kind == BtnKind.Enemy || Kind == BtnKind.Indep; } }

    Color SideColor
    {
        get { return Kind == BtnKind.Ally ? Theme.Ally : (Kind == BtnKind.Enemy ? Theme.Enemy : Theme.Indep); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        RectangleF rc = new RectangleF(0, 0, Width, Height);
        float rad = Theme.Sf(6);
        bool en = Enabled;
        float h = en ? hover : 0f;
        float pr = (down && en) ? 1f : 0f;
        Color fill, border = Color.Empty, fore;
        bool hasBorder = true;
        switch (Kind)
        {
            case BtnKind.Primary:
                fill = Theme.Mix(Theme.Mix(Theme.Accent, Theme.AccentHover, h), Theme.AccentPress, pr);
                fore = Theme.OnAccent; hasBorder = false;
                break;
            case BtnKind.Ghost:
                fill = Theme.Mix(pbg, Theme.Hover, h);
                fore = Theme.Mix(Theme.TextDim, Theme.Text, h); hasBorder = false;
                break;
            case BtnKind.Danger:
                fill = Theme.Mix(Theme.Raised, Theme.Mix(Theme.Raised, Theme.Enemy, 0.22f), h);
                border = Theme.Mix(Theme.BorderStrong, Theme.Enemy, 0.5f + 0.3f * h);
                fore = Theme.Enemy;
                break;
            case BtnKind.Ally:
            case BtnKind.Enemy:
            case BtnKind.Indep:
                {
                    Color sc = SideColor;
                    fill = Theme.Mix(Theme.Mix(Theme.Raised, sc, 0.10f), Theme.Mix(Theme.Raised, sc, 0.26f), h);
                    border = Theme.Mix(Theme.BorderStrong, sc, 0.30f + 0.45f * h);
                    fore = Theme.Text;
                    break;
                }
            case BtnKind.Swatch:
                fill = BackColor;
                border = Theme.Mix(Theme.BorderStrong, Theme.Text, 0.5f * h);
                fore = Theme.Text;
                break;
            default:
                fill = Theme.Mix(Theme.Raised, Theme.Hover, h);
                border = Theme.Mix(Theme.BorderStrong, Theme.TextMute, 0.6f * h);
                fore = Theme.Text;
                break;
        }
        if (pr > 0 && Kind != BtnKind.Primary && Kind != BtnKind.Swatch) fill = Theme.Mix(fill, Color.Black, 0.14f);
        if (!en && Kind != BtnKind.Swatch)
        {
            fill = Kind == BtnKind.Ghost ? pbg : Theme.Mix(pbg, Theme.Raised, 0.55f);
            border = Theme.Border;
            fore = Theme.TextMute;
        }
        Theme.FillRound(g, fill, rc, rad);
        if (hasBorder) Theme.StrokeRound(g, border, rc, rad, 1f);

        Font f = (Kind == BtnKind.Primary || IsSide) ? Theme.Semi : Font;
        string text = Text ?? "";
        int gap = Theme.S(7);
        int iconSize = Theme.S(16);
        bool dot = IsSide && !Icon.HasValue && en;
        bool hasIcon = Icon.HasValue;
        int lead = hasIcon ? iconSize : (dot ? Theme.S(8) : 0);
        int tw = Theme.TextWidth(text, f);
        int avail = Width - Theme.S(20) - (lead > 0 ? lead + gap : 0);
        int shown = Math.Min(tw, Math.Max(10, avail));
        int total = shown + (lead > 0 && text.Length > 0 ? lead + gap : (lead > 0 ? lead : 0));
        int x = (Width - total) / 2;
        if (lead > 0)
        {
            Rectangle ir = new Rectangle(x, (Height - lead) / 2, lead, lead);
            if (hasIcon) Icons.Draw(g, Icon.Value, ir, fore, 1.7f);
            else
            {
                using (SolidBrush b = new SolidBrush(SideColor)) g.FillEllipse(b, ir.X, ir.Y, lead, lead);
            }
            x += lead + (text.Length > 0 ? gap : 0);
        }
        if (text.Length > 0)
            TextRenderer.DrawText(g, text, f, new Rectangle(x, 0, shown + 2, Height), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        if (Focused && ShowFocusCues)
            Theme.StrokeRound(g, Kind == BtnKind.Primary ? Theme.Text : Theme.Accent, rc, rad, 1.6f);
    }
}

/// <summary>Check box with a rounded square, accent fill when ticked and a focus ring.</summary>
internal sealed class UiCheck : CheckBox
{
    bool over;

    /// <summary>When true the text wraps onto more lines instead of being cut with "..." (the owner makes the control tall enough).</summary>
    public bool WrapText;

    /// <summary>Height the text needs when this control is `width` wide (only meaningful with WrapText).</summary>
    public int HeightForWidth(int width)
    {
        int tx = Theme.S(1) + Theme.S(16) + Theme.S(9);
        return Math.Max(Theme.S(32), Theme.TextHeight(Text ?? "", Font, Math.Max(10, width - tx)) + Theme.S(10));
    }

    public UiCheck()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Font = Theme.Body;
        Cursor = Cursors.Hand;
        AutoSize = false;
        UseMnemonic = false;
    }

    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        int bs = Theme.S(16);
        RectangleF box = new RectangleF(Theme.S(1), (Height - bs) / 2f, bs, bs);
        bool en = Enabled;
        if (Checked)
        {
            Theme.FillRound(g, en ? (over ? Theme.AccentHover : Theme.Accent) : Theme.Mix(pbg, Theme.Accent, 0.35f), box, Theme.Sf(4));
            Icons.Draw(g, Ic.Check, Rectangle.Round(RectangleF.Inflate(box, -Theme.Sf(1.5f), -Theme.Sf(1.5f))), Theme.OnAccent, 2.4f);
        }
        else
        {
            Theme.FillRound(g, en ? Theme.Raised : Theme.Mix(pbg, Theme.Raised, 0.5f), box, Theme.Sf(4));
            Theme.StrokeRound(g, en ? Theme.Mix(Theme.BorderStrong, Theme.Accent, over ? 0.7f : 0f) : Theme.Border, box, Theme.Sf(4), 1f);
        }
        if (Focused && ShowFocusCues)
            Theme.StrokeRound(g, Theme.Accent, RectangleF.Inflate(box, Theme.Sf(2.5f), Theme.Sf(2.5f)), Theme.Sf(6), 1.5f);
        int tx = (int)box.Right + Theme.S(9);
        TextFormatFlags tf = WrapText
            ? (TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding)
            : (TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        TextRenderer.DrawText(g, Text ?? "", Font, new Rectangle(tx, 0, Math.Max(10, Width - tx), Height), en ? Theme.Text : Theme.TextMute, tf);
    }
}

/// <summary>A rounded input frame around a native control (text box, list box ...): border turns gold while it has focus.</summary>
internal sealed class Frame : Panel
{
    public readonly Control Inner;
    readonly bool center;
    bool focused, over;
    public int Pad = Theme.S(10);

    public Frame(Control inner, bool centerVertically)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Raised;
        Inner = inner;
        center = centerVertically;
        inner.BackColor = Theme.Raised;
        inner.ForeColor = Theme.Text;
        Controls.Add(inner);
        inner.Enter += delegate { focused = true; Invalidate(); };
        inner.Leave += delegate { focused = false; Invalidate(); };
        inner.MouseEnter += delegate { over = true; Invalidate(); };
        inner.MouseLeave += delegate { over = false; Invalidate(); };
    }

    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (Inner == null) return;
        if (center)
        {
            Inner.Left = Pad;
            Inner.Width = Math.Max(10, Width - 2 * Pad);
            Inner.Top = Math.Max(0, (Height - Inner.Height) / 2);
        }
        else
        {
            int p = Math.Max(2, Pad / 3);
            Inner.SetBounds(p, p, Math.Max(10, Width - 2 * p), Math.Max(10, Height - 2 * p));
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        RectangleF rc = new RectangleF(0, 0, Width, Height);
        Color fill = Enabled ? Theme.Raised : Theme.Mix(pbg, Theme.Raised, 0.5f);
        Theme.FillRound(g, fill, rc, Theme.Sf(6));
        Color border = focused ? Theme.Accent : Theme.Mix(Theme.BorderStrong, Theme.TextMute, over ? 0.35f : 0f);
        if (!Enabled) border = Theme.Border;
        Theme.StrokeRound(g, border, rc, Theme.Sf(6), focused ? 1.5f : 1f);
    }
}

/// <summary>Drop-down list painted entirely by us (closed state, chevron, border); the popup rows are owner-drawn too.</summary>
internal sealed class UiCombo : ComboBox
{
    bool over;

    [StructLayout(LayoutKind.Sequential)]
    struct RECT { public int left, top, right, bottom; }

    [StructLayout(LayoutKind.Sequential)]
    struct PAINTSTRUCT
    {
        public IntPtr hdc;
        public int fErase;
        public RECT rcPaint;
        public int fRestore;
        public int fIncUpdate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] rgbReserved;
    }

    [DllImport("user32.dll")]
    static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT ps);

    [DllImport("user32.dll")]
    static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);

    public UiCombo()
    {
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = Theme.S(26);
        MaxDropDownItems = 14;
        IntegralHeight = false;
        FlatStyle = FlatStyle.Flat;
        Font = Theme.Body;
        BackColor = Theme.Raised;
        ForeColor = Theme.Text;
        Cursor = Cursors.Hand;
        Theme.DarkNative(this, "DarkMode_CFD");
    }

    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnSelectedIndexChanged(EventArgs e) { Invalidate(); base.OnSelectedIndexChanged(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnDropDownClosed(EventArgs e) { Invalidate(); base.OnDropDownClosed(e); }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        // a wheel turn over a closed list must not change the value by accident
        HandledMouseEventArgs h = e as HandledMouseEventArgs;
        if (!DroppedDown) { if (h != null) h.Handled = true; return; }
        base.OnMouseWheel(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (DropDownStyle == ComboBoxStyle.DropDownList)
        {
            if (m.Msg == 0x000F)                       // WM_PAINT
            {
                PAINTSTRUCT ps;
                IntPtr hdc = BeginPaint(Handle, out ps);
                try { PaintFace(hdc); }
                finally { EndPaint(Handle, ref ps); }
                m.Result = IntPtr.Zero;
                return;
            }
            if (m.Msg == 0x0014)                       // WM_ERASEBKGND
            {
                m.Result = (IntPtr)1;
                return;
            }
        }
        base.WndProc(ref m);
    }

    void PaintFace(IntPtr hdc)
    {
        if (Width < 4 || Height < 4) return;
        using (Graphics g = Graphics.FromHdc(hdc))
        using (Bitmap bmp = new Bitmap(Width, Height))
        {
            using (Graphics gb = Graphics.FromImage(bmp)) DrawFace(gb);
            g.DrawImageUnscaled(bmp, 0, 0);
        }
    }

    void DrawFace(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        RectangleF rc = new RectangleF(0, 0, Width, Height);
        bool en = Enabled;
        bool focus = Focused || DroppedDown;
        Theme.FillRound(g, en ? Theme.Raised : Theme.Mix(pbg, Theme.Raised, 0.5f), rc, Theme.Sf(6));
        Color border = focus ? Theme.Accent : Theme.Mix(Theme.BorderStrong, Theme.TextMute, over ? 0.35f : 0f);
        if (!en) border = Theme.Border;
        Theme.StrokeRound(g, border, rc, Theme.Sf(6), focus ? 1.5f : 1f);
        string txt = "";
        if (SelectedIndex >= 0 && SelectedIndex < Items.Count) txt = GetItemText(Items[SelectedIndex]);
        int right = Theme.S(30);
        TextRenderer.DrawText(g, txt, Font, new Rectangle(Theme.S(10), 0, Math.Max(10, Width - Theme.S(10) - right), Height),
            en ? Theme.Text : Theme.TextMute,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        int cs = Theme.S(14);
        Icons.Draw(g, Ic.Chevron, new Rectangle(Width - Theme.S(10) - cs, (Height - cs) / 2, cs, cs), en ? Theme.TextDim : Theme.TextMute, 1.8f);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        Graphics g = e.Graphics;
        Rectangle r = e.Bounds;
        bool sel = (e.State & DrawItemState.Selected) != 0;
        using (SolidBrush b = new SolidBrush(sel ? Theme.Mix(Theme.Raised, Theme.Accent, 0.20f) : Theme.Raised)) g.FillRectangle(b, r);
        if (sel)
            using (SolidBrush a = new SolidBrush(Theme.Accent)) g.FillRectangle(a, r.X, r.Y + Theme.S(4), Theme.S(3), Math.Max(2, r.Height - Theme.S(8)));
        TextRenderer.DrawText(g, GetItemText(Items[e.Index]), Font, new Rectangle(r.X + Theme.S(10), r.Y, Math.Max(10, r.Width - Theme.S(14)), r.Height), Theme.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}

/// <summary>Owner-drawn list box: accent bar on the selected row, hover highlight, a trailing "[id]" shown dimmed.</summary>
internal sealed class UiListBox : ListBox
{
    int hot = -1;

    public UiListBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = Theme.S(28);
        BorderStyle = BorderStyle.None;
        IntegralHeight = false;
        BackColor = Theme.Raised;
        ForeColor = Theme.Text;
        Font = Theme.Body;
        Theme.DarkNative(this, "DarkMode_Explorer");
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = IndexFromPoint(e.Location);
        if (i != hot) { int old = hot; hot = i; Redraw(old); Redraw(hot); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        int old = hot; hot = -1; Redraw(old);
        base.OnMouseLeave(e);
    }

    void Redraw(int i)
    {
        if (i < 0 || i >= Items.Count) return;
        Invalidate(GetItemRectangle(i));
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count) return;
        Graphics g = e.Graphics;
        Rectangle r = e.Bounds;
        bool sel = (e.State & DrawItemState.Selected) != 0;
        Color bg = sel ? Theme.Mix(Theme.Raised, Theme.Accent, 0.20f) : (e.Index == hot ? Theme.Hover : Theme.Raised);
        using (SolidBrush b = new SolidBrush(bg)) g.FillRectangle(b, r);
        if (sel)
            using (SolidBrush a = new SolidBrush(Theme.Accent)) g.FillRectangle(a, r.X, r.Y + Theme.S(4), Theme.S(3), Math.Max(2, r.Height - Theme.S(8)));
        string full = GetItemText(Items[e.Index]);
        string main = full, tail = "";
        int k = full.LastIndexOf("   [", StringComparison.Ordinal);
        if (k > 0 && full.EndsWith("]")) { main = full.Substring(0, k); tail = full.Substring(k + 3); }
        TextFormatFlags fl = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        int tailW = tail.Length > 0 ? Theme.TextWidth(tail, Theme.Caption) + Theme.S(12) : 0;
        TextRenderer.DrawText(g, main, Font, new Rectangle(r.X + Theme.S(10), r.Y, Math.Max(10, r.Width - Theme.S(14) - tailW), r.Height), Theme.Text, fl);
        if (tail.Length > 0)
            TextRenderer.DrawText(g, tail, Theme.Caption, new Rectangle(r.Right - tailW - Theme.S(6), r.Y, tailW, r.Height), Theme.TextMute,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}

/// <summary>Slim slider (replaces TrackBar): accent fill up to the thumb, keyboard and mouse control, dimmed while the value is unset.</summary>
internal sealed class UiSlider : Control
{
    int val, min, max = 255;
    bool drag, over;
    public bool Dim;                                      // true = this value is not set (blank), drawn greyed
    public event EventHandler ValueChanged;

    public UiSlider()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
        Height = Theme.S(26);
        Cursor = Cursors.Hand;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Minimum { get { return min; } set { min = value; Value = val; } }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Maximum { get { return max; } set { max = value; Value = val; } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value
    {
        get { return val; }
        set
        {
            int v = Math.Max(min, Math.Min(max, value));
            if (v == val) { Invalidate(); return; }
            val = v;
            Invalidate();
            if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }
    }

    int TrackL { get { return Theme.S(8); } }
    int TrackR { get { return Math.Max(TrackL + 10, Width - Theme.S(8)); } }

    void SetFromX(int x)
    {
        double t = (double)(x - TrackL) / Math.Max(1, TrackR - TrackL);
        Value = (int)Math.Round(min + t * (max - min));
    }

    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { Focus(); drag = true; SetFromX(e.X); }
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (drag) SetFromX(e.X);
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e) { drag = false; base.OnMouseUp(e); }

    protected override bool IsInputKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Left: case Keys.Right: case Keys.Up: case Keys.Down:
            case Keys.Home: case Keys.End: case Keys.PageUp: case Keys.PageDown:
                return true;
        }
        return base.IsInputKey(keyData);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Left: case Keys.Down: Value = val - 1; e.Handled = true; break;
            case Keys.Right: case Keys.Up: Value = val + 1; e.Handled = true; break;
            case Keys.PageDown: Value = val - 10; e.Handled = true; break;
            case Keys.PageUp: Value = val + 10; e.Handled = true; break;
            case Keys.Home: Value = min; e.Handled = true; break;
            case Keys.End: Value = max; e.Handled = true; break;
        }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        int cy = Height / 2;
        int th = Math.Max(3, Theme.S(4));
        double t = max > min ? (double)(val - min) / (max - min) : 0;
        int tx = (int)Math.Round(TrackL + t * (TrackR - TrackL));
        Color fillCol = (Dim || !Enabled) ? Theme.BorderStrong : Theme.Accent;
        Theme.FillRound(g, Theme.Border, new RectangleF(TrackL, cy - th / 2f, TrackR - TrackL, th), th / 2f);
        if (tx > TrackL) Theme.FillRound(g, fillCol, new RectangleF(TrackL, cy - th / 2f, tx - TrackL, th), th / 2f);
        int d = Theme.S(14);
        RectangleF thumb = new RectangleF(tx - d / 2f, cy - d / 2f, d, d);
        Color tc = (Dim || !Enabled) ? Theme.TextMute : Theme.Text;
        if (over || drag) tc = Dim ? Theme.TextDim : Theme.Text;
        using (SolidBrush b = new SolidBrush(tc)) g.FillEllipse(b, thumb);
        if (Focused && ShowFocusCues)
            using (Pen p = new Pen(Theme.Accent, 1.6f)) g.DrawEllipse(p, thumb.X - 2.5f, thumb.Y - 2.5f, thumb.Width + 5, thumb.Height + 5);
    }
}

/// <summary>Number box with - / + buttons (replaces NumericUpDown, which cannot be themed dark).</summary>
internal sealed class UiNumeric : Panel
{
    readonly TextBox box = new TextBox();
    readonly Frame frame;
    readonly UiButton minus = new UiButton();
    readonly UiButton plus = new UiButton();
    decimal val, min, max = 100, inc = 1;
    int dec;
    bool settingText;
    public event EventHandler ValueChanged;

    public UiNumeric()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        box.BorderStyle = BorderStyle.None;
        box.Font = Theme.Body;
        box.TextAlign = HorizontalAlignment.Center;
        frame = new Frame(box, true);
        minus.Text = "-"; minus.Kind = BtnKind.Secondary; minus.TabStop = false;
        plus.Text = "+"; plus.Kind = BtnKind.Secondary; plus.TabStop = false;
        Controls.Add(frame); Controls.Add(minus); Controls.Add(plus);
        minus.Click += delegate { Step(-1); };
        plus.Click += delegate { Step(1); };
        box.Leave += delegate { Commit(); };
        box.KeyDown += delegate (object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { Commit(); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Up) { Step(1); e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.Down) { Step(-1); e.SuppressKeyPress = true; }
        };
        ShowText();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Minimum { get { return min; } set { min = value; if (val < min) Value = min; } }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Maximum { get { return max; } set { max = value; if (val > max) Value = max; } }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Increment { get { return inc; } set { inc = value; } }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int DecimalPlaces { get { return dec; } set { dec = value; ShowText(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Value
    {
        get { return val; }
        set
        {
            decimal v = Math.Max(min, Math.Min(max, value));
            v = Math.Round(v, Math.Max(0, dec));
            bool changed = v != val;
            val = v;
            ShowText();
            if (changed && ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }
    }

    void ShowText()
    {
        settingText = true;
        try { box.Text = val.ToString("F" + Math.Max(0, dec), System.Globalization.CultureInfo.InvariantCulture); }
        finally { settingText = false; }
    }

    void Step(decimal dir) { Value = val + dir * inc; }

    void Commit()
    {
        if (settingText) return;
        decimal d;
        if (decimal.TryParse(box.Text.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) Value = d;
        else ShowText();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        int bw = Theme.S(30), gap = Theme.S(4);
        minus.SetBounds(0, 0, bw, Height);
        plus.SetBounds(Math.Max(bw, Width - bw), 0, bw, Height);
        frame.SetBounds(bw + gap, 0, Math.Max(20, Width - 2 * bw - 2 * gap), Height);
    }
}
