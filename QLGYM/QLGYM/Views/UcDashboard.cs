using System.Drawing.Drawing2D;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcDashboard : UserControl
    {
        public UcDashboard()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));   // Header
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 124));  // KPIs
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));    // Chart + Expiring
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));    // Recent Check-ins

            root.Controls.Add(Theme.CreatePageHeader("Tổng quan hệ thống", "Thống kê nhanh hoạt động phòng tập trong ngày và tháng hiện tại"), 0, 0);

            // Row 1: 4 KPI Cards
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12)
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            kpiGrid.Controls.Add(Theme.CreateKpiCard("Tổng số hội viên", "486", "+18 hội viên mới tháng này", Theme.Info), 0, 0);
            kpiGrid.Controls.Add(Theme.CreateKpiCard("Hội viên đang hoạt động", "412", "84.7% tổng hội viên", Theme.Success), 1, 0);
            kpiGrid.Controls.Add(Theme.CreateKpiCard("Doanh thu tháng 12", "185.5M đ", "+12.4% so với tháng trước", Theme.Primary), 2, 0);
            var lastKpi = Theme.CreateKpiCard("Thiết bị cần bảo trì", "3", "2 máy chạy bộ, 1 giàn tạ", Theme.Warning);
            lastKpi.Margin = new Padding(0);
            kpiGrid.Controls.Add(lastKpi, 3, 0);
            root.Controls.Add(kpiGrid, 0, 1);

            // Row 2: Chart (left 60%) + Expiring Members (right 40%)
            var midGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12)
            };
            midGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            midGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

            midGrid.Controls.Add(CreateRevenueChartCard(), 0, 0);
            midGrid.Controls.Add(CreateExpiringMembersCard(), 1, 0);
            root.Controls.Add(midGrid, 0, 2);

            // Row 3: Recent Check-ins
            root.Controls.Add(CreateRecentCheckInCard(), 0, 3);

            Controls.Add(root);
        }

        private Panel CreateRevenueChartCard()
        {
            var card = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            card.Margin = new Padding(0, 0, 12, 0);

            var lbl = new Label
            {
                Text = "Biểu đồ doanh thu 6 tháng gần nhất (triệu đồng)",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 30
            };

            var chartPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            chartPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                string[] months = ["Thg 7", "Thg 8", "Thg 9", "Thg 10", "Thg 11", "Thg 12"];
                int[] values = [128, 142, 136, 158, 165, 186];
                int maxVal = 200;

                int padLeft = 42, padBottom = 28, padTop = 18, padRight = 16;
                int w = chartPanel.Width - padLeft - padRight;
                int h = chartPanel.Height - padTop - padBottom;
                if (w <= 40 || h <= 40) return;

                using var gridPen = new Pen(Theme.CardBorder, 1) { DashStyle = DashStyle.Dash };
                using var axisFont = new Font("Segoe UI", 8F);
                using var textBrush = new SolidBrush(Theme.TextSecondary);
                using var valBrush = new SolidBrush(Theme.TextPrimary);

                for (int i = 0; i <= 4; i++)
                {
                    int y = padTop + (h * i / 4);
                    g.DrawLine(gridPen, padLeft, y, padLeft + w, y);
                    int labelVal = maxVal - (maxVal * i / 4);
                    g.DrawString(labelVal.ToString(), axisFont, textBrush, 4, y - 7);
                }

                int slotW = w / months.Length;
                int barW = Math.Min(42, Math.Max(18, slotW - 24));

                for (int i = 0; i < months.Length; i++)
                {
                    int barH = (int)((double)values[i] / maxVal * h);
                    int x = padLeft + i * slotW + (slotW - barW) / 2;
                    int y = padTop + h - barH;

                    var barColor = i == months.Length - 1 ? Theme.Primary : Theme.Info;
                    Theme.DrawRoundedBar(g, new Rectangle(x, y, barW, barH), barColor, 5);

                    var valStr = values[i] + "M";
                    var valSize = g.MeasureString(valStr, axisFont);
                    g.DrawString(valStr, axisFont, valBrush, x + (barW - valSize.Width) / 2, y - 16);

                    var mSize = g.MeasureString(months[i], axisFont);
                    g.DrawString(months[i], axisFont, textBrush, x + (barW - mSize.Width) / 2, padTop + h + 6);
                }
            };
            chartPanel.Resize += (s, e) => chartPanel.Invalidate();

            card.Controls.Add(chartPanel);
            card.Controls.Add(lbl);
            return card;
        }

        private Panel CreateExpiringMembersCard()
        {
            var card = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            card.Margin = new Padding(0);

            var lbl = new Label
            {
                Text = "Hội viên sắp hết hạn gói tập",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 32
            };

            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaHV", "Mã HV");
            dgv.Columns.Add("HoTen", "Họ tên");
            dgv.Columns.Add("GoiTap", "Gói tập");
            dgv.Columns.Add("ConLai", "Còn lại");

            dgv.Rows.Add("HV004", "Phạm Minh Đức", "Gói 3 Tháng", "2 ngày");
            dgv.Rows.Add("HV012", "Nguyễn Thị Lan", "Gói 1 Tháng", "3 ngày");
            dgv.Rows.Add("HV019", "Lê Quốc Bảo", "Gói 6 Tháng", "5 ngày");
            dgv.Rows.Add("HV027", "Võ Thanh Tùng", "Gói PT 1-1", "6 ngày");
            dgv.Rows.Add("HV033", "Đặng Ngọc Hân", "Gói 1 Tháng", "7 ngày");

            card.Controls.Add(dgv);
            card.Controls.Add(lbl);
            return card;
        }

        private Panel CreateRecentCheckInCard()
        {
            var card = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            card.Margin = new Padding(0);

            var lbl = new Label
            {
                Text = "Lịch sử Check-in gần đây hôm nay",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 32
            };

            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("ThoiGian", "Thời gian");
            dgv.Columns.Add("MaHV", "Mã HV");
            dgv.Columns.Add("HoTen", "Họ tên hội viên");
            dgv.Columns.Add("GoiTap", "Gói tập");
            dgv.Columns.Add("TrangThai", "Trạng thái thẻ");

            dgv.Rows.Add("09:32", "HV001", "Trần Văn An", "Gói 12 Tháng VIP", "Hợp lệ");
            dgv.Rows.Add("09:18", "HV008", "Nguyễn Hoàng Phúc", "Gói 6 Tháng", "Hợp lệ");
            dgv.Rows.Add("09:05", "HV014", "Lý Mỹ Linh", "Gói Yoga & Zumba", "Hợp lệ");
            dgv.Rows.Add("08:47", "HV004", "Phạm Minh Đức", "Gói 3 Tháng", "Sắp hết hạn");
            dgv.Rows.Add("08:30", "HV021", "Bùi Tiến Dũng", "Gói PT 1-1", "Hợp lệ");

            card.Controls.Add(dgv);
            card.Controls.Add(lbl);
            return card;
        }
    }
}
