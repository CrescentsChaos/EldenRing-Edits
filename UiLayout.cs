using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace ERNPCedits;

/// <summary>A control whose height depends on the width it is given (wrapped text).</summary>
internal interface IAutoHeight
{
    int HeightFor(int width);
}

/// <summary>Muted, word-wrapped paragraph used for hints and descriptions.</summary>
internal sealed class NoteLabel : Control, IAutoHeight
{
    Color tone = Theme.TextMute;
    Font noteFont = Theme.Caption;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Tone { get { return tone; } set { tone = value; Invalidate(); } }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Font NoteFont { get { return noteFont; } set { noteFont = value; Invalidate(); if (Parent != null) Parent.PerformLayout(); } }

    public NoteLabel(string text)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Text = text;
        TabStop = false;
    }

    public int HeightFor(int width) { return Theme.TextHeight(Text, noteFont, width) + Theme.S(2); }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); if (Parent != null) Parent.PerformLayout(); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        e.Graphics.Clear(pbg);
        TextRenderer.DrawText(e.Graphics, Text ?? "", noteFont, new Rectangle(0, 0, Width, Height), tone,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
    }
}

/// <summary>Vertical stack: every child gets the full width, in the order added. Grows to fit its children.</summary>
internal sealed class Stack : Panel
{
    public int Gap = Theme.S(12);
    public int PadL, PadT, PadR, PadB;
    public bool AutoHeight = true;
    bool laying;

    public Stack() { SetStyle(ControlStyles.OptimizedDoubleBuffer, true); }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        e.Control.SizeChanged += ChildChanged;
        e.Control.VisibleChanged += ChildChanged;
        PerformLayout();
    }

    void ChildChanged(object sender, EventArgs e) { if (!laying) PerformLayout(); }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (laying) return;
        laying = true;
        try
        {
            int w = Math.Max(10, ClientSize.Width - PadL - PadR);
            int y = PadT;
            int shown = 0;
            foreach (Control c in Controls)
            {
                if (!c.Visible) continue;
                IAutoHeight ah = c as IAutoHeight;
                int h = ah != null ? ah.HeightFor(w) : c.Height;
                c.SetBounds(PadL, y, w, h);
                c.PerformLayout();
                y += c.Height + Gap;
                shown++;
            }
            int total = (shown > 0 ? y - Gap : y) + PadB;
            if (AutoHeight && Height != total) Height = total;
        }
        finally { laying = false; }
    }
}

/// <summary>Left-to-right row that wraps onto more lines when it is too narrow. Children are bottom-aligned on a line.</summary>
internal sealed class FlowRow : Panel
{
    public int HGap = Theme.S(12), VGap = Theme.S(10);
    readonly HashSet<Control> full = new HashSet<Control>();
    bool laying;

    public FlowRow() { SetStyle(ControlStyles.OptimizedDoubleBuffer, true); }

    /// <summary>Adds a control that takes the whole line.</summary>
    public void AddFull(Control c) { full.Add(c); Controls.Add(c); }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        e.Control.SizeChanged += ChildChanged;
        e.Control.VisibleChanged += ChildChanged;
        PerformLayout();
    }

    void ChildChanged(object sender, EventArgs e) { if (!laying) PerformLayout(); }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (laying) return;
        int W = ClientSize.Width;
        if (W < 20) return;
        laying = true;
        try
        {
            List<Control> line = new List<Control>();
            List<int> xs = new List<int>();
            int x = 0, y = 0, rowH = 0;
            foreach (Control c in Controls)
            {
                if (!c.Visible) continue;
                bool isFull = full.Contains(c);
                IAutoHeight ah = c as IAutoHeight;
                int cw = isFull ? W : Math.Min(c.Width, W);
                int ch = (isFull && ah != null) ? ah.HeightFor(cw) : c.Height;
                if (x > 0 && (x + cw > W || isFull))
                {
                    Place(line, xs, y, rowH, W);
                    y += rowH + VGap;
                    x = 0; rowH = 0;
                    line = new List<Control>(); xs = new List<int>();
                }
                if (isFull) { c.Width = cw; if (ah != null) c.Height = ch; }
                line.Add(c); xs.Add(x);
                x += cw + HGap;
                rowH = Math.Max(rowH, ch);
                if (isFull)
                {
                    Place(line, xs, y, rowH, W);
                    y += rowH + VGap;
                    x = 0; rowH = 0;
                    line = new List<Control>(); xs = new List<int>();
                }
            }
            if (line.Count > 0) { Place(line, xs, y, rowH, W); y += rowH + VGap; }
            int total = Math.Max(0, y - VGap);
            if (Height != total) Height = total;
        }
        finally { laying = false; }
    }

    void Place(List<Control> line, List<int> xs, int y, int rowH, int W)
    {
        for (int i = 0; i < line.Count; i++)
        {
            Control c = line[i];
            bool isFull = full.Contains(c);
            c.SetBounds(xs[i], y + (rowH - c.Height), isFull ? W : Math.Min(c.Width, W), c.Height);
        }
    }
}

/// <summary>Two columns of cards when the window is wide (a child's Tag = 0 or 1 picks the column, no Tag = full width), one column when narrow.</summary>
internal sealed class Grid2 : Panel
{
    public int Gap = Theme.S(14);
    public int TwoColumnsFrom = Theme.S(880);
    bool laying;

    public Grid2() { SetStyle(ControlStyles.OptimizedDoubleBuffer, true); }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        e.Control.SizeChanged += ChildChanged;
        e.Control.VisibleChanged += ChildChanged;
        PerformLayout();
    }

    void ChildChanged(object sender, EventArgs e) { if (!laying) PerformLayout(); }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (laying) return;
        int W = ClientSize.Width;
        if (W < 20) return;
        laying = true;
        try
        {
            bool two = W >= TwoColumnsFrom;
            int colW = (W - Gap) / 2;
            int y0 = 0, y1 = 0;
            foreach (Control c in Controls)
            {
                if (!c.Visible) continue;
                int col = (c.Tag is int) ? (int)c.Tag : -1;
                if (!two || col < 0)
                {
                    int y = Math.Max(y0, y1);
                    c.SetBounds(0, y, W, c.Height);
                    c.PerformLayout();
                    y0 = y1 = y + c.Height + Gap;
                }
                else if (col == 0)
                {
                    c.SetBounds(0, y0, colW, c.Height);
                    c.PerformLayout();
                    y0 += c.Height + Gap;
                }
                else
                {
                    c.SetBounds(colW + Gap, y1, W - colW - Gap, c.Height);
                    c.PerformLayout();
                    y1 += c.Height + Gap;
                }
            }
            int total = Math.Max(0, Math.Max(y0, y1) - Gap);
            if (Height != total) Height = total;
        }
        finally { laying = false; }
    }
}

/// <summary>A page: scrolls vertically when its content is taller than the window.</summary>
internal sealed class ScrollPage : Panel
{
    public readonly Stack Content = new Stack();

    public ScrollPage()
    {
        SetStyle(ControlStyles.Selectable, true);
        TabStop = false;
        AutoScroll = true;
        BackColor = Theme.Bg;
        Content.Gap = Theme.S(14);
        Content.PadL = Theme.S(24); Content.PadR = Theme.S(24); Content.PadT = Theme.S(6); Content.PadB = Theme.S(24);
        Controls.Add(Content);
        Content.SizeChanged += delegate { SyncScroll(); };
        Theme.DarkNative(this, "DarkMode_Explorer");
    }

    void SyncScroll()
    {
        int w = Math.Max(10, ClientSize.Width);
        if (Content.Width != w) Content.Width = w;
        AutoScrollMinSize = new Size(0, Content.Height);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        SyncScroll();
    }

    protected override void OnMouseDown(MouseEventArgs e) { Focus(); base.OnMouseDown(e); }
}

/// <summary>Titled surface that groups related controls. Its Body stack grows with the content.</summary>
internal sealed class Card : Panel
{
    public string Title, Subtitle;
    public Ic? Icon;
    public readonly Stack Body = new Stack();
    int headerH;
    bool laying;

    public Card(string title, string subtitle, Ic? icon)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Title = title; Subtitle = subtitle; Icon = icon;
        Body.Gap = Theme.S(12);
        Body.PadL = Theme.S(18); Body.PadR = Theme.S(18); Body.PadB = Theme.S(18);
        Controls.Add(Body);
        Body.SizeChanged += delegate { if (!laying) PerformLayout(); };
        headerH = HeaderHeight();
    }

    int HeaderHeight()
    {
        if (string.IsNullOrEmpty(Title)) return 0;
        return string.IsNullOrEmpty(Subtitle) ? Theme.S(46) : Theme.S(60);
    }

    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (laying) return;
        laying = true;
        try
        {
            headerH = HeaderHeight();
            Body.PadT = headerH > 0 ? Theme.S(14) : Theme.S(18);
            Body.SetBounds(0, headerH, Width, Body.Height);
            Body.PerformLayout();
            int h = headerH + Body.Height;
            if (Height != h) Height = h;
        }
        finally { laying = false; }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        RectangleF rc = new RectangleF(0, 0, Width, Height);
        Theme.FillRound(g, Theme.Surface, rc, Theme.Sf(8));
        Theme.StrokeRound(g, Theme.Border, rc, Theme.Sf(8), 1f);
        if (headerH > 0)
        {
            int x = Theme.S(18);
            if (Icon.HasValue)
            {
                Icons.Draw(g, Icon.Value, new Rectangle(x, Theme.S(14), Theme.S(18), Theme.S(18)), Theme.Accent, 1.7f);
                x += Theme.S(28);
            }
            TextRenderer.DrawText(g, Title, Theme.H2, new Rectangle(x, Theme.S(12), Width - x - Theme.S(18), Theme.S(22)), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            if (!string.IsNullOrEmpty(Subtitle))
                TextRenderer.DrawText(g, Subtitle, Theme.Caption, new Rectangle(Theme.S(18), Theme.S(35), Width - Theme.S(36), Theme.S(18)), Theme.TextMute,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, Theme.S(1), headerH - 1, Width - Theme.S(2), headerH - 1);
        }
    }
}

/// <summary>Sidebar navigation entry.</summary>
internal sealed class NavItem : Control
{
    public Ic? Icon;
    public string Shortcut;
    public bool Compact;
    bool selected, over;

    public NavItem(string text, Ic? icon)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Text = text; Icon = icon;
        Height = Theme.S(40);
        Cursor = Cursors.Hand;
        TabStop = true;
        Font = Theme.Body;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected { get { return selected; } set { selected = value; Invalidate(); } }

    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override bool IsInputKey(Keys keyData)
    {
        if ((keyData & Keys.KeyCode) == Keys.Enter || (keyData & Keys.KeyCode) == Keys.Space) return true;
        return base.IsInputKey(keyData);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Sidebar;
        g.Clear(pbg);
        RectangleF rc = new RectangleF(Theme.S(8), Theme.S(2), Width - Theme.S(16), Height - Theme.S(4));
        if (selected) Theme.FillRound(g, Theme.Mix(pbg, Theme.Accent, 0.13f), rc, Theme.Sf(6));
        else if (over) Theme.FillRound(g, Theme.Hover, rc, Theme.Sf(6));
        if (selected)
            Theme.FillRound(g, Theme.Accent, new RectangleF(rc.X + Theme.Sf(1), Height / 2f - Theme.Sf(9), Theme.Sf(3), Theme.Sf(18)), Theme.Sf(1.5f));
        int isz = Theme.S(18);
        int ix = Compact ? (Width - isz) / 2 : Theme.S(24);
        Color ic = selected ? Theme.Accent : (over ? Theme.Text : Theme.TextDim);
        if (Icon.HasValue) Icons.Draw(g, Icon.Value, new Rectangle(ix, (Height - isz) / 2, isz, isz), ic, 1.7f);
        if (!Compact)
        {
            int tx = Icon.HasValue ? Theme.S(54) : Theme.S(24);
            int right = string.IsNullOrEmpty(Shortcut) ? Theme.S(14) : Theme.TextWidth(Shortcut, Theme.Caption) + Theme.S(24);
            TextRenderer.DrawText(g, Text, selected ? Theme.Semi : Font, new Rectangle(tx, 0, Math.Max(10, Width - tx - right), Height),
                selected ? Theme.Text : (over ? Theme.Text : Theme.TextDim),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            if (!string.IsNullOrEmpty(Shortcut))
                TextRenderer.DrawText(g, Shortcut, Theme.Caption, new Rectangle(Width - right - Theme.S(8), 0, right, Height), Theme.TextMute,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
        if (Focused && ShowFocusCues) Theme.StrokeRound(g, Theme.Accent, rc, Theme.Sf(6), 1.5f);
    }
}

/// <summary>Horizontal tabs with an accent underline (builder pages).</summary>
internal sealed class TabStrip : Control
{
    public readonly List<string> Items = new List<string>();
    int sel, hot = -1;
    public event EventHandler SelectedChanged;

    public TabStrip()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Height = Theme.S(40);
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get { return sel; }
        set
        {
            if (value < 0 || value >= Items.Count || value == sel) return;
            sel = value;
            Invalidate();
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }
    }

    /// <summary>Padding added to each tab's text: 32 px normally, less when the strip is too narrow to show every tab.</summary>
    int TabPad()
    {
        int pad = Theme.S(32);
        if (Items.Count == 0 || Width < 40) return pad;
        int text = 0;
        for (int i = 0; i < Items.Count; i++) text += Theme.TextWidth(Items[i], Theme.Semi);
        int fit = (Width - text) / Items.Count;
        return Math.Max(Theme.S(12), Math.Min(pad, fit));
    }

    int TabWidth(int i) { return Theme.TextWidth(Items[i], Theme.Semi) + TabPad(); }

    int IndexAt(int x)
    {
        int cx = 0;
        for (int i = 0; i < Items.Count; i++)
        {
            int w = TabWidth(i);
            if (x >= cx && x < cx + w) return i;
            cx += w;
        }
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = IndexAt(e.X);
        if (i != hot) { hot = i; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e) { hot = -1; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        int i = IndexAt(e.X);
        if (i >= 0) { Focus(); SelectedIndex = i; }
        base.OnMouseDown(e);
    }

    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override bool IsInputKey(Keys keyData)
    {
        Keys k = keyData & Keys.KeyCode;
        if (k == Keys.Left || k == Keys.Right) return true;
        return base.IsInputKey(keyData);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Left) { SelectedIndex = sel - 1; e.Handled = true; }
        else if (e.KeyCode == Keys.Right) { SelectedIndex = sel + 1; e.Handled = true; }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, 0, Height - 1, Width, Height - 1);
        int x = 0;
        for (int i = 0; i < Items.Count; i++)
        {
            int w = TabWidth(i);
            bool on = i == sel;
            TextRenderer.DrawText(g, Items[i], on ? Theme.Semi : Theme.Body, new Rectangle(x, 0, w, Height - 2),
                on ? Theme.Text : (i == hot ? Theme.Text : Theme.TextDim),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            if (on)
                using (SolidBrush b = new SolidBrush(Theme.Accent)) g.FillRectangle(b, x + Theme.S(10), Height - Theme.S(3), w - Theme.S(20), Theme.S(3));
            if (on && Focused && ShowFocusCues)
                using (Pen p = new Pen(Theme.Accent, 1.5f)) g.DrawRectangle(p, x + 2, 3, w - 5, Height - 8);
            x += w;
        }
    }
}

/// <summary>Round status light; its colour is the control's BackColor, with a soft halo.</summary>
internal sealed class StatusDot : Panel
{
    public StatusDot()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnBackColorChanged(EventArgs e) { Invalidate(); base.OnBackColorChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        int d = Math.Min(Width, Height);
        using (SolidBrush halo = new SolidBrush(Theme.Mix(pbg, BackColor, 0.22f)))
            g.FillEllipse(halo, (Width - d) / 2f, (Height - d) / 2f, d, d);
        float inner = d * 0.52f;
        using (SolidBrush b = new SolidBrush(BackColor))
            g.FillEllipse(b, (Width - inner) / 2f, (Height - inner) / 2f, inner, inner);
    }
}

/// <summary>Small rotating arc shown while something is being waited for.</summary>
internal sealed class Spinner : Control
{
    bool active;
    float angle;

    public Spinner()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(Theme.S(16), Theme.S(16));
        Visible = false;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active
    {
        get { return active; }
        set
        {
            if (value == active) return;
            active = value;
            Visible = value;
            if (value)
                Fx.Run(delegate
                {
                    if (!active || IsDisposed) return false;
                    angle = (angle + 14f) % 360f;
                    Invalidate();
                    return true;
                });
        }
    }

    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        RectangleF r = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
        using (Pen track = new Pen(Theme.Border, Theme.Sf(2))) g.DrawEllipse(track, r);
        using (Pen arc = new Pen(Theme.Accent, Theme.Sf(2)))
        {
            arc.StartCap = LineCap.Round; arc.EndCap = LineCap.Round;
            g.DrawArc(arc, r, angle, 100);
        }
    }
}

/// <summary>Centered icon + message for lists with nothing in them (and for "waiting for the game").</summary>
internal sealed class EmptyState : Panel
{
    string title = "", hint = "";
    bool busy;
    float angle;
    public Ic Icon = Ic.Summon;

    public EmptyState()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
    }

    public void SetState(string t, string h, bool isBusy)
    {
        title = t ?? ""; hint = h ?? "";
        bool start = isBusy && !busy;
        busy = isBusy;
        Invalidate();
        if (start)
            Fx.Run(delegate
            {
                if (!busy || IsDisposed) return false;
                if (Visible) { angle = (angle + 10f) % 360f; Invalidate(); }
                return true;
            });
    }

    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Surface);
        int bw = Math.Min(Width - Theme.S(32), Theme.S(420));
        int hintH = Theme.TextHeight(hint, Theme.Caption, bw);
        int d = Theme.S(52);
        int total = d + Theme.S(14) + Theme.S(22) + Theme.S(4) + hintH;
        int y = Math.Max(Theme.S(6), (Height - total) / 2);
        int cx = Width / 2;
        RectangleF circ = new RectangleF(cx - d / 2f, y, d, d);
        using (Pen p = new Pen(Theme.Border, Theme.Sf(1.5f))) g.DrawEllipse(p, circ);
        if (busy)
            using (Pen arc = new Pen(Theme.Accent, Theme.Sf(2.2f)))
            {
                arc.StartCap = LineCap.Round; arc.EndCap = LineCap.Round;
                g.DrawArc(arc, circ, angle, 90);
            }
        Icons.Draw(g, Icon, new Rectangle(cx - Theme.S(11), y + d / 2 - Theme.S(11), Theme.S(22), Theme.S(22)), busy ? Theme.TextDim : Theme.TextMute, 1.6f);
        y += d + Theme.S(14);
        TextRenderer.DrawText(g, title, Theme.H2, new Rectangle(cx - bw / 2, y, bw, Theme.S(22)), Theme.TextDim,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        y += Theme.S(26);
        TextRenderer.DrawText(g, hint, Theme.Caption, new Rectangle(cx - bw / 2, y, bw, hintH + 2), Theme.TextMute,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.WordBreak);
    }
}

/// <summary>Page title + one line of description.</summary>
internal sealed class HeaderBar : Control
{
    public string Title = "", Subtitle = "";

    public HeaderBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = Theme.S(74);
        TabStop = false;
    }

    public void SetText(string t, string s) { Title = t; Subtitle = s; Invalidate(); }

    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Theme.Bg);
        TextRenderer.DrawText(g, Title, Theme.H1, new Rectangle(Theme.S(24), Theme.S(14), Width - Theme.S(48), Theme.S(30)), Theme.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, Subtitle, Theme.Body, new Rectangle(Theme.S(24), Theme.S(46), Width - Theme.S(48), Theme.S(20)), Theme.TextMute,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }
}

/// <summary>Small rounded label (counts, tags).</summary>
internal sealed class Pill : Control
{
    public Color Tone = Theme.TextDim;

    public Pill()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = Theme.S(22);
        TabStop = false;
    }

    public void SetText(string t, Color tone)
    {
        Text = t; Tone = tone;
        Width = Theme.TextWidth(t, Theme.CaptionSemi) + Theme.S(18);
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs pevent) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color pbg = Parent != null ? Parent.BackColor : Theme.Bg;
        g.Clear(pbg);
        RectangleF rc = new RectangleF(0, 0, Width, Height);
        Theme.FillRound(g, Theme.Mix(pbg, Tone, 0.16f), rc, Height / 2f);
        TextRenderer.DrawText(g, Text ?? "", Theme.CaptionSemi, new Rectangle(0, 0, Width, Height), Tone,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}
