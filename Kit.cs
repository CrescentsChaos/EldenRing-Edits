namespace ERNPCedits;

/// <summary>A label above an input; the input and label always follow the host's width (so fields can stretch / shrink with the row).</summary>
internal sealed class FieldHost : Panel
{
    public Control Input;
    public Label Lab;
    public int LabelH;

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (Input != null) { Input.Width = Width; Input.Top = LabelH; }
        if (Lab != null) Lab.Width = Width;
    }
}

/// <summary>Builds the standard pieces of every page with one consistent look: cards, wrapping rows, fields with a label above,
/// drop-downs, check boxes and buttons. All widths are given at 96 dpi and scaled here.</summary>
internal sealed class Kit
{
    public readonly ToolTip Tip;

    public Kit(ToolTip tip) { Tip = tip; }

    void SetTip(Control c, string tip)
    {
        if (!string.IsNullOrEmpty(tip)) Tip.SetToolTip(c, tip);
    }

    // ---------------------------------------------------------------- structure
    public Card AddCard(Control parent, string title, string subtitle, Ic? icon)
    {
        Card c = new Card(title, subtitle, icon);
        parent.Controls.Add(c);
        return c;
    }

    public Card AddCard(Control parent, string title, string subtitle, Ic? icon, int column)
    {
        Card c = AddCard(parent, title, subtitle, icon);
        c.Tag = column;
        return c;
    }

    public FlowRow Row(Card c)
    {
        FlowRow r = new FlowRow();
        c.Body.Controls.Add(r);
        return r;
    }

    public NoteLabel Note(FlowRow r, string text)
    {
        NoteLabel n = new NoteLabel(text);
        r.AddFull(n);
        return n;
    }

    public NoteLabel Note(Card c, string text)
    {
        NoteLabel n = new NoteLabel(text);
        c.Body.Controls.Add(n);
        return n;
    }

    /// <summary>A small heading line that spans the row (section titles on long pages).</summary>
    public NoteLabel Heading(Control parentStackOrRow, string text)
    {
        NoteLabel n = new NoteLabel(text);
        n.NoteFont = Theme.CaptionSemi;
        n.Tone = Theme.Accent;
        FlowRow fr = parentStackOrRow as FlowRow;
        if (fr != null) fr.AddFull(n); else parentStackOrRow.Controls.Add(n);
        return n;
    }

    // ---------------------------------------------------------------- inputs
    Label Lab(string text, int w)
    {
        Label l = new Label();
        l.Text = text;
        l.Font = Theme.Caption;
        l.ForeColor = Theme.TextDim;
        l.AutoSize = false;
        l.UseMnemonic = false;
        l.TextAlign = ContentAlignment.BottomLeft;
        l.Size = new Size(w, Theme.S(18));
        l.Location = new Point(Theme.S(1), 0);
        return l;
    }

    FieldHost Host(int w, int h, Control input, Label lab, int labelH)
    {
        FieldHost p = new FieldHost();
        p.Size = new Size(w, h);
        p.Input = input; p.Lab = lab; p.LabelH = labelH;
        return p;
    }

    public TextBox Field(FlowRow r, string label, string text, int w, string tip)
    {
        TextBox tb = new TextBox();
        tb.BorderStyle = BorderStyle.None;
        tb.Font = Theme.Body;
        tb.Text = text ?? "";
        Frame fr = new Frame(tb, true);
        int fw = Theme.S(w);
        fr.Size = new Size(fw, Theme.S(32));
        int lh = string.IsNullOrEmpty(label) ? 0 : Theme.S(20);
        Label fl = lh > 0 ? Lab(label, fw) : null;
        FieldHost host = Host(fw, lh + fr.Height, fr, fl, lh);
        if (fl != null) { host.Controls.Add(fl); SetTip(fl, tip); }
        fr.Location = new Point(0, lh);
        host.Controls.Add(fr);
        r.Controls.Add(host);
        SetTip(tb, tip); SetTip(fr, tip);
        return tb;
    }

    /// <summary>Field with a grey hint shown while empty.</summary>
    public TextBox Field(FlowRow r, string label, string text, int w, string placeholder, string tip)
    {
        TextBox tb = Field(r, label, text, w, tip);
        try { tb.PlaceholderText = placeholder; } catch (Exception) { }
        return tb;
    }

    public UiCombo Combo(FlowRow r, string label, int w, string tip)
    {
        UiCombo cb = new UiCombo();
        int fw = Theme.S(w);
        cb.Width = fw;
        cb.DropDownWidth = Math.Max(fw, Theme.S(320));
        int lh = string.IsNullOrEmpty(label) ? 0 : Theme.S(20);
        Label cl = lh > 0 ? Lab(label, fw) : null;
        FieldHost host = Host(fw, lh + cb.Height, cb, cl, lh);
        if (cl != null) { host.Controls.Add(cl); SetTip(cl, tip); }
        cb.Location = new Point(0, lh);
        host.Controls.Add(cb);
        r.Controls.Add(host);
        SetTip(cb, tip);
        return cb;
    }

    public UiCheck Check(FlowRow r, string text, bool on, string tip)
    {
        UiCheck c = new UiCheck();
        c.Text = text;
        c.Checked = on;
        c.Size = new Size(Theme.TextWidth(text, Theme.Body) + Theme.S(40), Theme.S(32));
        r.Controls.Add(c);
        SetTip(c, tip);
        return c;
    }

    public UiButton Button(FlowRow r, string text, BtnKind kind, int w, Ic? icon, string tip)
    {
        UiButton b = new UiButton();
        b.Text = text;
        b.Kind = kind;
        b.Icon = icon;
        int h = Theme.S(32);
        int tw = Theme.TextWidth(text, (kind == BtnKind.Primary || kind == BtnKind.Ally || kind == BtnKind.Enemy || kind == BtnKind.Indep) ? Theme.Semi : Theme.Body);
        int lead = icon.HasValue ? Theme.S(23) : ((kind == BtnKind.Ally || kind == BtnKind.Enemy || kind == BtnKind.Indep) ? Theme.S(15) : 0);
        b.Size = new Size(w > 0 ? Theme.S(w) : tw + lead + Theme.S(34), h);
        r.Controls.Add(b);
        SetTip(b, tip);
        return b;
    }

    public UiButton Button(FlowRow r, string text, BtnKind kind) { return Button(r, text, kind, 0, null, null); }

    public UiButton Button(FlowRow r, string text, BtnKind kind, string tip) { return Button(r, text, kind, 0, null, tip); }

    /// <summary>Small inline text between controls (for example "Locked-on target").</summary>
    public Label Caption(FlowRow r, string text)
    {
        Label l = new Label();
        l.Text = text;
        l.Font = Theme.Body;
        l.ForeColor = Theme.TextDim;
        l.AutoSize = false;
        l.UseMnemonic = false;
        l.TextAlign = ContentAlignment.MiddleLeft;
        l.Size = new Size(Theme.TextWidth(text, Theme.Body) + Theme.S(6), Theme.S(32));
        r.Controls.Add(l);
        return l;
    }

    /// <summary>A multi-line monospace editor spanning the row.</summary>
    public TextBox Memo(FlowRow r, string text, int heightPx)
    {
        TextBox tb = new TextBox();
        tb.Multiline = true;
        tb.ScrollBars = ScrollBars.Vertical;
        tb.AcceptsReturn = true;
        tb.BorderStyle = BorderStyle.None;
        tb.Font = Theme.Mono;
        tb.Text = text ?? "";
        Frame fr = new Frame(tb, false);
        fr.Height = Theme.S(heightPx);
        r.AddFull(fr);
        Theme.DarkNative(tb, "DarkMode_Explorer");
        return tb;
    }

    /// <summary>A coloured swatch button (face colours). Its BackColor is the colour shown.</summary>
    public UiButton Swatch(Control parent, int x, int y, int w, int h, string tip)
    {
        UiButton b = new UiButton();
        b.Kind = BtnKind.Swatch;
        b.BackColor = Theme.Raised;
        b.SetBounds(x, y, w, h);
        parent.Controls.Add(b);
        SetTip(b, tip);
        return b;
    }
}
