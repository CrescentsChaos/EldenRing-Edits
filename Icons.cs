using System.Drawing.Drawing2D;

namespace ERNPCedits;

internal enum Ic
{
    Summon, Batch, Manage, Stats, Builder, Heal, Revive, Bring, Kill, Remove, Folder, Search,
    Check, Info, Warn, Error, Chevron, Plus, Copy, Reload, Save, Close, Dot,
    Player, Horse, Enemy, Move, Teleport, Hitbox, Mesh, Eye, Sliders, Wrench
}

/// <summary>Small line icons on a 24 x 24 grid, drawn with round caps so they look the same at every size and DPI.</summary>
internal static class Icons
{
    public static void Draw(Graphics g, Ic ic, Rectangle r, Color c)
    {
        Draw(g, ic, r, c, 1.7f);
    }

    public static void Draw(Graphics g, Ic ic, Rectangle r, Color c, float lineWidth)
    {
        GraphicsState st = g.Save();
        SmoothingMode oldSm = g.SmoothingMode;
        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = Math.Min(r.Width, r.Height) / 24f;
            g.TranslateTransform(r.X + (r.Width - 24f * s) / 2f, r.Y + (r.Height - 24f * s) / 2f);
            g.ScaleTransform(s, s);
            using (Pen p = new Pen(c, lineWidth))
            using (SolidBrush b = new SolidBrush(c))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                Shape(g, ic, p, b);
            }
        }
        finally
        {
            g.Restore(st);
            g.SmoothingMode = oldSm;
        }
    }

    static void Shape(Graphics g, Ic ic, Pen p, Brush b)
    {
        switch (ic)
        {
            case Ic.Summon:
                g.DrawPolygon(p, new PointF[]
                {
                    new PointF(12, 2.5f), new PointF(14.6f, 9.4f), new PointF(21.5f, 12), new PointF(14.6f, 14.6f),
                    new PointF(12, 21.5f), new PointF(9.4f, 14.6f), new PointF(2.5f, 12), new PointF(9.4f, 9.4f)
                });
                break;
            case Ic.Batch:
                g.DrawLine(p, 9, 6, 21, 6); g.DrawLine(p, 9, 12, 21, 12); g.DrawLine(p, 9, 18, 21, 18);
                g.FillEllipse(b, 3f, 4.6f, 2.8f, 2.8f); g.FillEllipse(b, 3f, 10.6f, 2.8f, 2.8f); g.FillEllipse(b, 3f, 16.6f, 2.8f, 2.8f);
                break;
            case Ic.Manage:
                g.DrawLine(p, 3, 6, 21, 6); g.DrawLine(p, 3, 12, 21, 12); g.DrawLine(p, 3, 18, 21, 18);
                g.FillEllipse(b, 6f, 3.6f, 4.8f, 4.8f); g.FillEllipse(b, 13.5f, 9.6f, 4.8f, 4.8f); g.FillEllipse(b, 8f, 15.6f, 4.8f, 4.8f);
                break;
            case Ic.Stats:
                g.DrawLine(p, 6, 21, 6, 13); g.DrawLine(p, 12, 21, 12, 8); g.DrawLine(p, 18, 21, 18, 3);
                break;
            case Ic.Builder:
                g.DrawPolygon(p, new PointF[] { new PointF(12, 2.5f), new PointF(20.5f, 7.2f), new PointF(20.5f, 16.8f), new PointF(12, 21.5f), new PointF(3.5f, 16.8f), new PointF(3.5f, 7.2f) });
                g.DrawLine(p, 12, 12, 12, 21.5f); g.DrawLine(p, 12, 12, 3.5f, 7.2f); g.DrawLine(p, 12, 12, 20.5f, 7.2f);
                break;
            case Ic.Heal:
            case Ic.Plus:
                g.DrawLine(p, 12, 5, 12, 19); g.DrawLine(p, 5, 12, 19, 12);
                break;
            case Ic.Revive:
            case Ic.Reload:
                g.DrawArc(p, 5, 5, 14, 14, -50, 290);
                g.DrawLine(p, 16.5f, 3.5f, 17.2f, 7.4f); g.DrawLine(p, 17.2f, 7.4f, 13.3f, 8f);
                break;
            case Ic.Bring:
                g.DrawEllipse(p, 6, 6, 12, 12);
                g.DrawLine(p, 12, 2, 12, 6); g.DrawLine(p, 12, 18, 12, 22); g.DrawLine(p, 2, 12, 6, 12); g.DrawLine(p, 18, 12, 22, 12);
                g.FillEllipse(b, 10.6f, 10.6f, 2.8f, 2.8f);
                break;
            case Ic.Kill:
            case Ic.Close:
                g.DrawLine(p, 6, 6, 18, 18); g.DrawLine(p, 18, 6, 6, 18);
                break;
            case Ic.Remove:
                g.DrawLine(p, 5, 12, 19, 12);
                break;
            case Ic.Folder:
                g.DrawPolygon(p, new PointF[] { new PointF(3, 7), new PointF(9, 7), new PointF(11, 9.5f), new PointF(21, 9.5f), new PointF(21, 19), new PointF(3, 19) });
                break;
            case Ic.Search:
                g.DrawEllipse(p, 4, 4, 11, 11); g.DrawLine(p, 13.2f, 13.2f, 20, 20);
                break;
            case Ic.Check:
                g.DrawLines(p, new PointF[] { new PointF(5, 12.5f), new PointF(10, 17.5f), new PointF(19, 7) });
                break;
            case Ic.Info:
                g.DrawEllipse(p, 3, 3, 18, 18); g.DrawLine(p, 12, 11, 12, 16.5f); g.FillEllipse(b, 10.8f, 6.6f, 2.4f, 2.4f);
                break;
            case Ic.Warn:
                g.DrawPolygon(p, new PointF[] { new PointF(12, 3.5f), new PointF(21.5f, 19.5f), new PointF(2.5f, 19.5f) });
                g.DrawLine(p, 12, 9.5f, 12, 14); g.FillEllipse(b, 10.9f, 15.4f, 2.2f, 2.2f);
                break;
            case Ic.Error:
                g.DrawEllipse(p, 3, 3, 18, 18); g.DrawLine(p, 8.5f, 8.5f, 15.5f, 15.5f); g.DrawLine(p, 15.5f, 8.5f, 8.5f, 15.5f);
                break;
            case Ic.Chevron:
                g.DrawLines(p, new PointF[] { new PointF(6, 9), new PointF(12, 15), new PointF(18, 9) });
                break;
            case Ic.Copy:
                g.DrawRectangle(p, 8, 8, 12, 12);
                g.DrawLines(p, new PointF[] { new PointF(4, 16), new PointF(4, 4), new PointF(16, 4) });
                break;
            case Ic.Save:
                g.DrawRectangle(p, 4, 4, 16, 16); g.DrawRectangle(p, 8, 4, 8, 5); g.DrawRectangle(p, 7.5f, 13, 9, 7);
                break;
            case Ic.Dot:
                g.FillEllipse(b, 8, 8, 8, 8);
                break;
            case Ic.Player:
                g.DrawEllipse(p, 8, 3, 8, 8);
                g.DrawArc(p, 4, 14, 16, 14, 180, 180);
                break;
            case Ic.Horse:
                g.DrawLines(p, new PointF[] { new PointF(4, 20), new PointF(6, 11), new PointF(12, 6), new PointF(17, 4), new PointF(19, 8), new PointF(15, 10), new PointF(14, 20) });
                g.FillEllipse(b, 15.4f, 5.4f, 1.8f, 1.8f);
                break;
            case Ic.Enemy:
                g.DrawLines(p, new PointF[] { new PointF(4, 5), new PointF(4, 13), new PointF(8, 20), new PointF(16, 20), new PointF(20, 13), new PointF(20, 5) });
                g.DrawLine(p, 9, 11, 9, 13); g.DrawLine(p, 15, 11, 15, 13);
                break;
            case Ic.Move:
                g.DrawLine(p, 12, 3, 12, 21); g.DrawLine(p, 3, 12, 21, 12);
                g.DrawLines(p, new PointF[] { new PointF(9, 6), new PointF(12, 3), new PointF(15, 6) });
                g.DrawLines(p, new PointF[] { new PointF(9, 18), new PointF(12, 21), new PointF(15, 18) });
                g.DrawLines(p, new PointF[] { new PointF(6, 9), new PointF(3, 12), new PointF(6, 15) });
                g.DrawLines(p, new PointF[] { new PointF(18, 9), new PointF(21, 12), new PointF(18, 15) });
                break;
            case Ic.Teleport:
                g.DrawEllipse(p, 4, 4, 16, 16); g.DrawEllipse(p, 8.5f, 8.5f, 7, 7);
                g.FillEllipse(b, 10.9f, 10.9f, 2.2f, 2.2f);
                break;
            case Ic.Hitbox:
                g.DrawRectangle(p, 4, 6, 16, 12);
                g.DrawLine(p, 4, 12, 20, 12); g.DrawLine(p, 12, 6, 12, 18);
                break;
            case Ic.Mesh:
                g.DrawPolygon(p, new PointF[] { new PointF(12, 3), new PointF(21, 8), new PointF(21, 16), new PointF(12, 21), new PointF(3, 16), new PointF(3, 8) });
                g.DrawLine(p, 3, 8, 12, 13); g.DrawLine(p, 21, 8, 12, 13); g.DrawLine(p, 12, 13, 12, 21);
                break;
            case Ic.Eye:
                g.DrawArc(p, 2, 5, 20, 14, 200, 140); g.DrawArc(p, 2, 5, 20, 14, 20, 140);
                g.DrawEllipse(p, 9, 9, 6, 6);
                break;
            case Ic.Sliders:
                g.DrawLine(p, 4, 7, 20, 7); g.DrawLine(p, 4, 17, 20, 17);
                g.FillEllipse(b, 14, 4.6f, 4.8f, 4.8f); g.FillEllipse(b, 6, 14.6f, 4.8f, 4.8f);
                break;
            case Ic.Wrench:
                g.DrawLine(p, 5, 19, 14, 10);
                g.DrawEllipse(p, 12, 3, 8, 8);
                break;
        }
    }
}
