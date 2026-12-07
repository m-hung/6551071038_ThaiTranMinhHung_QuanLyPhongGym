using System.Drawing.Drawing2D;

namespace QLGYM.UI
{
    internal static class Theme
    {
        // Brand & Surface Colors
        public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);        // #0F172A
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);     // #1E293B
        public static readonly Color SidebarActive = Color.FromArgb(249, 115, 22);  // #F97316 (Gym Orange)
        public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);   // #CBD5E1
        public static readonly Color SidebarMuted = Color.FromArgb(100, 116, 139);  // #64748B

        public static readonly Color CanvasBg = Color.FromArgb(241, 245, 249);      // #F1F5F9
        public static readonly Color CardBg = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);    // #E2E8F0

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);      // #0F172A
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139); // #64748B

        // Semantic Colors
        public static readonly Color Primary = Color.FromArgb(249, 115, 22);        // #F97316
        public static readonly Color PrimaryHover = Color.FromArgb(234, 88, 12);    // #EA580C
        public static readonly Color Info = Color.FromArgb(37, 99, 235);            // #2563EB
        public static readonly Color Success = Color.FromArgb(16, 185, 129);        // #10B981
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);        // #F59E0B
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);          // #EF4444
        public static readonly Color SecondaryBtn = Color.FromArgb(226, 232, 240);  // #E2E8F0

        // Fonts
        public static readonly Font FontTitle = new("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontSubtitle = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontSection = new("Segoe UI", 11.5F, FontStyle.Bold);
        public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBodyBold = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontKpiValue = new("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font FontSmall = new("Segoe UI", 8.5F, FontStyle.Regular);

        public static Panel CreateCard(DockStyle dock = DockStyle.Fill, Padding? padding = null)
        {
            var panel = new Panel
            {
                BackColor = CardBg,
                Dock = dock,
                Padding = padding ?? new Padding(16)
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            return panel;
        }

        public static Panel CreateKpiCard(string title, string value, string trendText, Color accentColor)
        {
            var card = new Panel
            {
                BackColor = CardBg,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(16, 12, 12, 12)
            };

            card.Paint += (s, e) =>
            {
                using var pen = new Pen(CardBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using var accentBrush = new SolidBrush(accentColor);
                e.Graphics.FillRectangle(accentBrush, 0, 0, 5, card.Height);
            };

            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 26));

            var lblTitle = new Label
            {
                Text = title,
                Font = FontBody,
                ForeColor = TextSecondary,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.BottomLeft
            };

            var lblValue = new Label
            {
                Text = value,
                Font = FontKpiValue,
                ForeColor = TextPrimary,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblTrend = new Label
            {
                Text = trendText,
                Font = FontSmall,
                ForeColor = accentColor,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.TopLeft
            };

            stack.Controls.Add(lblTitle, 0, 0);
            stack.Controls.Add(lblValue, 0, 1);
            stack.Controls.Add(lblTrend, 0, 2);
            card.Controls.Add(stack);
            return card;
        }

        public static Button CreateButton(string text, Color bgColor, Color? fgColor = null, int width = 120, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = bgColor,
                ForeColor = fgColor ?? Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FontBodyBold,
                Size = new Size(width, height),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static TextBox CreateTextBox(string placeholder, int width = 240)
        {
            return new TextBox
            {
                PlaceholderText = placeholder,
                Font = FontBody,
                Size = new Size(width, 32),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static ComboBox CreateComboBox(string[] items, int width = 160)
        {
            var cb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = FontBody,
                Size = new Size(width, 32)
            };
            cb.Items.AddRange(items);
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            return cb;
        }

        public static DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = CardBg,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                GridColor = CardBorder,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = FontBody,
                RowTemplate = { Height = 38 }
            };

            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = TextSecondary,
                Font = FontBodyBold,
                Padding = new Padding(8, 0, 8, 0),
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = TextSecondary
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CardBg,
                ForeColor = TextPrimary,
                Padding = new Padding(8, 0, 8, 0),
                SelectionBackColor = Color.FromArgb(255, 237, 213), // soft orange tint
                SelectionForeColor = TextPrimary
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = TextPrimary,
                Padding = new Padding(8, 0, 8, 0),
                SelectionBackColor = Color.FromArgb(255, 237, 213),
                SelectionForeColor = TextPrimary
            };

            return dgv;
        }

        public static Panel CreatePageHeader(string title, string subtitle)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 10)
            };

            var stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = FontTitle,
                ForeColor = TextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 2)
            };

            var lblSub = new Label
            {
                Text = subtitle,
                Font = FontSubtitle,
                ForeColor = TextSecondary,
                AutoSize = true,
                Margin = new Padding(2, 0, 0, 0)
            };

            stack.Controls.Add(lblTitle);
            stack.Controls.Add(lblSub);
            header.Controls.Add(stack);
            return header;
        }

        public static Panel CreateResponsiveToolbar(Control[] leftControls, Control[] rightControls)
        {
            var card = CreateCard(DockStyle.Top, new Padding(12, 10, 12, 10));
            card.AutoSize = true;
            card.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0)
            };

            foreach (var c in leftControls)
            {
                c.Margin = new Padding(0, 4, 8, 4);
                flow.Controls.Add(c);
            }

            var spacer = new Panel
            {
                Width = 16,
                Height = 1,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };
            flow.Controls.Add(spacer);

            foreach (var c in rightControls)
            {
                c.Margin = new Padding(0, 3, 8, 3);
                flow.Controls.Add(c);
            }

            card.Controls.Add(flow);
            return card;
        }

        public static void DrawRoundedBar(Graphics g, Rectangle rect, Color color, int radius = 6)
        {
            using var path = new GraphicsPath();
            int d = radius * 2;
            if (rect.Height < d) d = rect.Height;
            if (rect.Width < d) d = rect.Width;
            if (d <= 0)
            {
                using var b = new SolidBrush(color);
                g.FillRectangle(b, rect);
                return;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            using var brush = new SolidBrush(color);
            g.FillPath(brush, path);
        }
    }
}
