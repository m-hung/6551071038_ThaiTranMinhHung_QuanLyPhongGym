using System.Drawing.Drawing2D;

namespace QLGYM.UI
{
    internal static class NavIcons
    {
        public static Bitmap CreateIcon(string key, Color color, int size = 20)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var pen = new Pen(color, 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var brush = new SolidBrush(color);

            switch (key)
            {
                case "dashboard":
                    g.DrawRectangle(pen, 2, 2, 7, 7);
                    g.DrawRectangle(pen, 11, 2, 7, 5);
                    g.DrawRectangle(pen, 11, 9, 7, 9);
                    g.DrawRectangle(pen, 2, 11, 7, 7);
                    break;

                case "members":
                    g.DrawEllipse(pen, 6, 2, 6, 6);
                    g.DrawArc(pen, 2, 10, 14, 10, 180, 180);
                    g.DrawLine(pen, 16, 6, 16, 10);
                    g.DrawLine(pen, 14, 8, 18, 8);
                    break;

                case "packages":
                    g.DrawPolygon(pen, [new Point(10, 2), new Point(18, 6), new Point(18, 14), new Point(10, 18), new Point(2, 14), new Point(2, 6)]);
                    g.DrawLine(pen, 2, 6, 10, 10);
                    g.DrawLine(pen, 18, 6, 10, 10);
                    g.DrawLine(pen, 10, 10, 10, 18);
                    break;

                case "trainers":
                    // Dumbbell icon
                    g.DrawLine(pen, 5, 10, 15, 10);
                    g.FillRectangle(brush, 3, 5, 3, 10);
                    g.FillRectangle(brush, 14, 5, 3, 10);
                    g.DrawLine(pen, 1, 7, 1, 13);
                    g.DrawLine(pen, 19, 7, 19, 13);
                    break;

                case "staff":
                    // ID badge / shield
                    g.DrawRectangle(pen, 3, 3, 14, 14);
                    g.DrawEllipse(pen, 7, 6, 6, 5);
                    g.DrawLine(pen, 6, 14, 14, 14);
                    break;

                case "equipment":
                    // Gear / Wrench style
                    g.DrawEllipse(pen, 6, 6, 8, 8);
                    g.DrawLine(pen, 10, 2, 10, 4);
                    g.DrawLine(pen, 10, 16, 10, 18);
                    g.DrawLine(pen, 2, 10, 4, 10);
                    g.DrawLine(pen, 16, 10, 18, 10);
                    g.DrawLine(pen, 4, 4, 6, 6);
                    g.DrawLine(pen, 14, 14, 16, 16);
                    g.DrawLine(pen, 16, 4, 14, 6);
                    g.DrawLine(pen, 6, 14, 4, 16);
                    break;

                case "invoices":
                    // Receipt / Bill
                    g.DrawRectangle(pen, 4, 2, 12, 16);
                    g.DrawLine(pen, 7, 6, 13, 6);
                    g.DrawLine(pen, 7, 10, 13, 10);
                    g.DrawLine(pen, 7, 14, 11, 14);
                    break;

                case "checkin":
                    // Checkmark in circle
                    g.DrawEllipse(pen, 2, 2, 16, 16);
                    g.DrawLines(pen, [new Point(6, 10), new Point(9, 13), new Point(14, 7)]);
                    break;

                case "reports":
                    // Bar chart
                    g.DrawLine(pen, 2, 17, 18, 17);
                    g.FillRectangle(brush, 4, 10, 3, 7);
                    g.FillRectangle(brush, 9, 5, 3, 12);
                    g.FillRectangle(brush, 14, 8, 3, 9);
                    break;

                case "settings":
                    // Sliders
                    g.DrawLine(pen, 2, 5, 18, 5);
                    g.FillEllipse(brush, 6, 3, 4, 4);
                    g.DrawLine(pen, 2, 10, 18, 10);
                    g.FillEllipse(brush, 12, 8, 4, 4);
                    g.DrawLine(pen, 2, 15, 18, 15);
                    g.FillEllipse(brush, 5, 13, 4, 4);
                    break;

                case "logout":
                    g.DrawLines(pen, [new Point(11, 3), new Point(4, 3), new Point(4, 17), new Point(11, 17)]);
                    g.DrawLine(pen, 8, 10, 17, 10);
                    g.DrawLines(pen, [new Point(14, 7), new Point(17, 10), new Point(14, 13)]);
                    break;

                case "menu":
                    g.DrawLine(pen, 3, 5, 17, 5);
                    g.DrawLine(pen, 3, 10, 17, 10);
                    g.DrawLine(pen, 3, 15, 17, 15);
                    break;
            }

            return bmp;
        }

        public static Icon CreateAppIcon()
        {
            using var bmp = new Bitmap(32, 32);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var bgBrush = new SolidBrush(Theme.SidebarBg);
            g.FillEllipse(bgBrush, 1, 1, 30, 30);

            using var accentBrush = new SolidBrush(Theme.Primary);
            using var pen = new Pen(Theme.Primary, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, 8, 16, 24, 16);
            g.FillRectangle(accentBrush, 6, 10, 4, 12);
            g.FillRectangle(accentBrush, 22, 10, 4, 12);

            return Icon.FromHandle(bmp.GetHicon());
        }
    }
}
