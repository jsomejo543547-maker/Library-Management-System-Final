using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls;

/// <summary>A font-independent heart icon. Clicking requests a like; only bound data changes its state.</summary>
public class CatalogHeartButton : Button
{
    private bool _isLiked, _hovered;

    public CatalogHeartButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        ForeColor = Color.FromArgb(128, 0, 32);
        UseVisualStyleBackColor = false;
        Size = new Size(32, 32);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
        AccessibleName = "Like this book";
    }

    [Category("Appearance"), DefaultValue(false)]
    public bool IsLiked
    {
        get => _isLiked;
        set
        {
            _isLiked = value;
            AccessibleName = value ? "Unlike this book" : "Like this book";
            AccessibleDescription = value ? "Remove this book from your liked books." : "Add this book to your liked books.";
            Invalidate();
        }
    }

    private Color ResolveSurfaceColor()
    {
        if (BackColor.A == 255) return BackColor;
        // Native Designer painting of transparent nested buttons can copy sibling
        // text into their background. Paint the actual surface instead.
        for (Control? ancestor = Parent; ancestor != null; ancestor = ancestor.Parent)
            if (ancestor is Guna.UI2.WinForms.Guna2Panel panel) return panel.FillColor;
        return Color.White;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => e.Graphics.Clear(ResolveSurfaceColor());

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(ResolveSurfaceColor());
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float diameter = Math.Min(Width, Height) - 2F;
        if (diameter <= 0) return;
        var circle = new RectangleF((Width - diameter) / 2F, (Height - diameter) / 2F, diameter, diameter);
        var box = RectangleF.Inflate(circle, -diameter * .19F, -diameter * .19F);
        float x = box.X, y = box.Y, w = box.Width, h = box.Height;
        using var heart = new GraphicsPath();
        heart.AddBezier(x + w * .5F, y + h * .90F, x + w * .30F, y + h * .72F, x, y + h * .49F, x, y + h * .28F);
        heart.AddBezier(x, y + h * .28F, x, y - h * .02F, x + w * .36F, y - h * .06F, x + w * .5F, y + h * .22F);
        heart.AddBezier(x + w * .5F, y + h * .22F, x + w * .64F, y - h * .06F, x + w, y - h * .02F, x + w, y + h * .28F);
        heart.AddBezier(x + w, y + h * .28F, x + w, y + h * .49F, x + w * .70F, y + h * .72F, x + w * .5F, y + h * .90F);
        heart.CloseFigure();
        Color color = Enabled ? (_hovered ? ControlPaint.Light(ForeColor) : ForeColor) : Color.FromArgb(170, 145, 150);
        using var outline = new Pen(color, Math.Max(1.5F, diameter / 18F)) { LineJoin = LineJoin.Round };
        if (_isLiked)
        {
            Color fillColor = Enabled ? Color.FromArgb(212, 80, 96) : Color.FromArgb(170, 145, 150);
            if (_hovered && Enabled) fillColor = ControlPaint.Light(fillColor);
            using var fill = new SolidBrush(fillColor);
            g.FillPath(fill, heart);
        }
        g.DrawPath(outline, heart);
        if (Focused && ShowFocusCues)
        {
            using var focus = new Pen(ForeColor, Math.Max(1F, diameter / 24F)) { DashStyle = DashStyle.Dot };
            g.DrawEllipse(focus, RectangleF.Inflate(circle, -2, -2));
        }
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
}
