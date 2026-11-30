using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    public enum VectorIcon
    {
        None, Book, Heart, Trophy, Eye, LogOut, Search, Refresh, User, Lock, IdCard, Calendar, Check, Printer,
        Home, Arrow, Warning, Clock, Archive, Plus, Returns, Chart, Grid, List
    }

    internal static class VectorIconRenderer
    {
        public static void Draw(Graphics g, VectorIcon icon, Rectangle bounds, Color color, float width = 1.8f, bool filled = false)
        {
            if (icon == VectorIcon.None || bounds.Width < 5 || bounds.Height < 5) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, width) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            float x = bounds.X, y = bounds.Y, w = bounds.Width, h = bounds.Height;
            float cx = x + w / 2f, cy = y + h / 2f;
            switch (icon)
            {
                case VectorIcon.Grid:
                    g.DrawRectangle(pen,x+w*.12f,y+h*.12f,w*.3f,h*.3f);g.DrawRectangle(pen,x+w*.58f,y+h*.12f,w*.3f,h*.3f);
                    g.DrawRectangle(pen,x+w*.12f,y+h*.58f,w*.3f,h*.3f);g.DrawRectangle(pen,x+w*.58f,y+h*.58f,w*.3f,h*.3f);break;
                case VectorIcon.List:
                    g.DrawLine(pen,x+w*.12f,y+h*.22f,x+w*.88f,y+h*.22f);g.DrawLine(pen,x+w*.12f,cy,x+w*.88f,cy);g.DrawLine(pen,x+w*.12f,y+h*.78f,x+w*.88f,y+h*.78f);break;
                case VectorIcon.Home:
                    g.DrawLines(pen, new[] { new PointF(x+w*.1f,y+h*.45f),new PointF(cx,y+h*.1f),new PointF(x+w*.9f,y+h*.45f) });
                    g.DrawRectangle(pen,x+w*.23f,y+h*.43f,w*.54f,h*.47f);
                    g.DrawRectangle(pen,x+w*.43f,y+h*.62f,w*.17f,h*.28f); break;
                case VectorIcon.Arrow:
                    g.DrawLine(pen,x+w*.12f,cy,x+w*.85f,cy);
                    g.DrawLines(pen,new[]{new PointF(x+w*.57f,y+h*.22f),new PointF(x+w*.85f,cy),new PointF(x+w*.57f,y+h*.78f)}); break;
                case VectorIcon.Warning:
                    g.DrawPolygon(pen,new[]{new PointF(cx,y+h*.08f),new PointF(x+w*.94f,y+h*.9f),new PointF(x+w*.06f,y+h*.9f)});
                    g.DrawLine(pen,cx,y+h*.36f,cx,y+h*.59f);g.DrawLine(pen,cx,y+h*.73f,cx,y+h*.76f);break;
                case VectorIcon.Clock:
                    g.DrawEllipse(pen,x+w*.12f,y+h*.12f,w*.76f,h*.76f);
                    g.DrawLines(pen,new[]{new PointF(cx,y+h*.27f),new PointF(cx,cy),new PointF(x+w*.68f,y+h*.63f)});break;
                case VectorIcon.Archive:
                    g.DrawRectangle(pen,x+w*.12f,y+h*.14f,w*.76f,h*.24f);g.DrawRectangle(pen,x+w*.2f,y+h*.38f,w*.6f,h*.5f);
                    g.DrawLine(pen,x+w*.42f,y+h*.55f,x+w*.58f,y+h*.55f);break;
                case VectorIcon.Plus:
                    g.DrawLine(pen,cx,y+h*.15f,cx,y+h*.85f);g.DrawLine(pen,x+w*.15f,cy,x+w*.85f,cy);break;
                case VectorIcon.Returns:
                    g.DrawLine(pen,x+w*.15f,y+h*.3f,x+w*.85f,y+h*.3f);
                    g.DrawLines(pen,new[]{new PointF(x+w*.65f,y+h*.1f),new PointF(x+w*.85f,y+h*.3f),new PointF(x+w*.65f,cy)});
                    g.DrawLine(pen,x+w*.85f,y+h*.7f,x+w*.15f,y+h*.7f);
                    g.DrawLines(pen,new[]{new PointF(x+w*.35f,cy),new PointF(x+w*.15f,y+h*.7f),new PointF(x+w*.35f,y+h*.9f)});break;
                case VectorIcon.Chart:
                    g.DrawLine(pen,x+w*.18f,y+h*.45f,x+w*.18f,y+h*.85f);
                    g.DrawLine(pen,x+w*.4f,y+h*.15f,x+w*.4f,y+h*.85f);
                    g.DrawLine(pen,x+w*.62f,y+h*.55f,x+w*.62f,y+h*.85f);
                    g.DrawLine(pen,x+w*.84f,y+h*.3f,x+w*.84f,y+h*.85f);break;
                case VectorIcon.Book:
                    g.DrawRectangle(pen, x + w * .18f, y + h * .13f, w * .65f, h * .74f);
                    g.DrawLine(pen, x + w * .34f, y + h * .14f, x + w * .34f, y + h * .86f);
                    g.DrawLine(pen, x + w * .46f, y + h * .37f, x + w * .70f, y + h * .37f);
                    g.DrawLine(pen, x + w * .46f, y + h * .52f, x + w * .70f, y + h * .52f);
                    break;
                case VectorIcon.Heart:
                    using (var path = new GraphicsPath())
                    {
                        path.StartFigure();
                        path.AddBezier(x + w * .5f, y + h * .84f, x + w * .42f, y + h * .77f, x + w * .12f, y + h * .57f, x + w * .12f, y + h * .34f);
                        path.AddBezier(x + w * .12f, y + h * .34f, x + w * .12f, y + h * .10f, x + w * .40f, y + h * .09f, x + w * .5f, y + h * .30f);
                        path.AddBezier(x + w * .5f, y + h * .30f, x + w * .60f, y + h * .09f, x + w * .88f, y + h * .10f, x + w * .88f, y + h * .34f);
                        path.AddBezier(x + w * .88f, y + h * .34f, x + w * .88f, y + h * .57f, x + w * .58f, y + h * .77f, x + w * .5f, y + h * .84f);
                        if (filled) { using var fill = new SolidBrush(color); g.FillPath(fill, path); }
                        g.DrawPath(pen, path);
                    }
                    break;
                case VectorIcon.Trophy:
                    g.DrawArc(pen, x + w * .15f, y + h * .10f, w * .70f, h * .52f, 0, 180);
                    g.DrawLine(pen, x + w * .15f, y + h * .35f, x + w * .32f, y + h * .35f);
                    g.DrawLine(pen, x + w * .85f, y + h * .35f, x + w * .68f, y + h * .35f);
                    g.DrawArc(pen, x + w * .02f, y + h * .16f, w * .32f, h * .40f, 275, 185);
                    g.DrawArc(pen, x + w * .66f, y + h * .16f, w * .32f, h * .40f, 80, 185);
                    g.DrawLine(pen, cx, y + h * .62f, cx, y + h * .82f);
                    g.DrawLine(pen, x + w * .34f, y + h * .88f, x + w * .66f, y + h * .88f);
                    g.DrawLine(pen, x + w * .40f, y + h * .82f, x + w * .60f, y + h * .82f);
                    break;
                case VectorIcon.Eye:
                    using (var path = new GraphicsPath())
                    {
                        path.AddBezier(x + w * .06f, cy, x + w * .27f, y + h * .18f,
                            x + w * .72f, y + h * .18f, x + w * .94f, cy);
                        path.AddBezier(x + w * .94f, cy, x + w * .72f, y + h * .82f,
                            x + w * .27f, y + h * .82f, x + w * .06f, cy);
                        g.DrawPath(pen, path);
                    }
                    g.DrawEllipse(pen, x + w * .39f, y + h * .34f, w * .22f, h * .32f);
                    break;
                case VectorIcon.LogOut:
                    g.DrawLine(pen, x + w * .13f, y + h * .14f, x + w * .13f, y + h * .86f);
                    g.DrawLine(pen, x + w * .13f, y + h * .14f, x + w * .48f, y + h * .14f);
                    g.DrawLine(pen, x + w * .13f, y + h * .86f, x + w * .48f, y + h * .86f);
                    g.DrawLine(pen, x + w * .38f, cy, x + w * .90f, cy);
                    g.DrawLine(pen, x + w * .70f, y + h * .30f, x + w * .90f, cy);
                    g.DrawLine(pen, x + w * .70f, y + h * .70f, x + w * .90f, cy);
                    break;
                case VectorIcon.Search:
                    g.DrawEllipse(pen, x + w * .10f, y + h * .08f, w * .58f, h * .58f);
                    g.DrawLine(pen, x + w * .60f, y + h * .60f, x + w * .90f, y + h * .90f);
                    break;
                case VectorIcon.Refresh:
                    g.DrawArc(pen, x + w * .14f, y + h * .14f, w * .70f, h * .70f, 210, 245);
                    g.DrawLine(pen, x + w * .12f, y + h * .20f, x + w * .12f, y + h * .48f);
                    g.DrawLine(pen, x + w * .12f, y + h * .20f, x + w * .40f, y + h * .20f);
                    break;
                case VectorIcon.User:
                    g.DrawEllipse(pen, x + w * .36f, y + h * .08f, w * .28f, h * .30f);
                    g.DrawArc(pen, x + w * .15f, y + h * .42f, w * .70f, h * .52f, 180, 180);
                    break;
                case VectorIcon.Lock:
                    using (var shackle = new GraphicsPath())
                    {
                        shackle.AddArc(x + w * .27f, y + h * .07f, w * .46f, h * .53f, 180, 180);
                        g.DrawPath(pen, shackle);
                    }
                    using (var body = DrawingHelpers.RoundedRectangle(new RectangleF(x + w * .15f, y + h * .42f, w * .70f, h * .49f), Math.Min(w, h) * .08f))
                        g.DrawPath(pen, body);
                    break;
                case VectorIcon.IdCard:
                    using (var card = DrawingHelpers.RoundedRectangle(new RectangleF(x + w * .08f, y + h * .18f, w * .84f, h * .64f), Math.Min(w, h) * .08f))
                        g.DrawPath(pen, card);
                    g.DrawEllipse(pen, x + w * .20f, y + h * .34f, w * .22f, h * .22f);
                    g.DrawArc(pen, x + w * .15f, y + h * .53f, w * .32f, h * .23f, 180, 180);
                    g.DrawLine(pen, x + w * .56f, y + h * .38f, x + w * .82f, y + h * .38f);
                    g.DrawLine(pen, x + w * .56f, y + h * .58f, x + w * .82f, y + h * .58f);
                    break;
                case VectorIcon.Calendar:
                    using (var calendar = DrawingHelpers.RoundedRectangle(new RectangleF(x + w * .12f, y + h * .20f, w * .76f, h * .70f), Math.Min(w, h) * .08f))
                        g.DrawPath(pen, calendar);
                    g.DrawLine(pen, x + w * .12f, y + h * .40f, x + w * .88f, y + h * .40f);
                    g.DrawLine(pen, x + w * .32f, y + h * .10f, x + w * .32f, y + h * .30f);
                    g.DrawLine(pen, x + w * .68f, y + h * .10f, x + w * .68f, y + h * .30f);
                    break;
                case VectorIcon.Check:
                    g.DrawLines(pen, new[] { new PointF(x + w * .14f, y + h * .52f), new PointF(x + w * .40f, y + h * .78f), new PointF(x + w * .88f, y + h * .22f) });
                    break;
                case VectorIcon.Printer:
                    g.DrawRectangle(pen, x + w * .25f, y + h * .10f, w * .50f, h * .30f);
                    g.DrawRectangle(pen, x + w * .12f, y + h * .36f, w * .76f, h * .38f);
                    g.DrawRectangle(pen, x + w * .25f, y + h * .62f, w * .50f, h * .28f);
                    g.DrawLine(pen, x + w * .64f, y + h * .48f, x + w * .74f, y + h * .48f);
                    break;
            }
        }
    }
}
