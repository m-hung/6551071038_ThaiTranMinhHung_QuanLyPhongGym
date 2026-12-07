using System.Drawing.Drawing2D;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcReports : UserControl
    {
        public UcReports()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Báo cáo & Thống kê", "Tổng hợp doanh thu, tăng trưởng hội viên và hiệu suất gói tập theo thời gian");

            var cbType = Theme.CreateComboBox(["Báo cáo doanh thu", "Thống kê hội viên mới", "Tỷ lệ gói tập phổ biến"], 195);
            var cbPeriod = Theme.CreateComboBox(["Năm 2026", "Quý 4 / 2026", "Tháng 12 / 2026"], 155);
            var btnFilter = Theme.CreateButton("Xem báo cáo", Theme.Info, Color.White, 115, 34);

            var btnExport = Theme.CreateButton("Xuất Excel", Theme.Success, Color.White, 110);
            var btnPrint = Theme.CreateButton("In báo cáo", Theme.Primary, Color.White, 105);

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [cbType, cbPeriod, btnFilter],
                [btnExport, btnPrint]);

            // Split: Top chart + Bottom summary table
            var contentSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            contentSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            contentSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

            var chartCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            chartCard.Margin = new Padding(0, 0, 0, 12);
            var lblChart = new Label
            {
                Text = "Cơ cấu doanh thu theo loại gói tập (Năm 2026)",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 30
            };

            var chartCanvas = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            chartCanvas.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                string[] cats = ["Gói 12 Tháng VIP", "Gói PT 1-1", "Gói 6 Tháng", "Gói 3 Tháng", "Gói 1 Tháng", "Yoga & Zumba"];
                int[] vals = [420, 380, 290, 210, 145, 160];
                Color[] colors = [Theme.Primary, Theme.Info, Theme.Success, Theme.Warning, Color.FromArgb(139, 92, 246), Color.FromArgb(236, 72, 153)];
                int maxVal = 450;

                int padLeft = 140, padRight = 60, padTop = 12, padBottom = 12;
                int w = chartCanvas.Width - padLeft - padRight;
                int h = chartCanvas.Height - padTop - padBottom;
                if (w <= 40 || h <= 40) return;

                int rowH = h / cats.Length;
                int barH = Math.Min(26, Math.Max(14, rowH - 12));
                using var font = new Font("Segoe UI", 9F);
                using var txtBrush = new SolidBrush(Theme.TextPrimary);

                for (int i = 0; i < cats.Length; i++)
                {
                    int y = padTop + i * rowH + (rowH - barH) / 2;
                    int barW = (int)((double)vals[i] / maxVal * w);

                    g.DrawString(cats[i], font, txtBrush, 8, y + 3);
                    using var b = new SolidBrush(colors[i]);
                    g.FillRectangle(b, padLeft, y, barW, barH);
                    g.DrawString(vals[i] + "M đ", font, txtBrush, padLeft + barW + 8, y + 3);
                }
            };
            chartCanvas.Resize += (s, e) => chartCanvas.Invalidate();
            chartCard.Controls.Add(chartCanvas);
            chartCard.Controls.Add(lblChart);

            var tableCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblTable = new Label
            {
                Text = "Bảng chi tiết doanh thu theo tháng",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 30
            };

            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("Thang", "Tháng");
            dgv.Columns.Add("HoiVienMoi", "Hội viên mới");
            dgv.Columns.Add("GiaHan", "Lượt gia hạn");
            dgv.Columns.Add("DoanhThuGoi", "Doanh thu gói tập");
            dgv.Columns.Add("DoanhThuPT", "Doanh thu PT");
            dgv.Columns.Add("TongDoanhThu", "Tổng doanh thu");

            dgv.Rows.Add("Tháng 12/2026", "42", "35", "118.500.000 đ", "67.000.000 đ", "185.500.000 đ");
            dgv.Rows.Add("Tháng 11/2026", "36", "31", "105.000.000 đ", "60.000.000 đ", "165.000.000 đ");
            dgv.Rows.Add("Tháng 10/2026", "34", "28", "102.000.000 đ", "56.000.000 đ", "158.000.000 đ");
            dgv.Rows.Add("Tháng 09/2026", "29", "24", "88.000.000 đ", "48.000.000 đ", "136.000.000 đ");

            tableCard.Controls.Add(dgv);
            tableCard.Controls.Add(lblTable);

            contentSplit.Controls.Add(chartCard, 0, 0);
            contentSplit.Controls.Add(tableCard, 0, 1);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([contentSplit, spacer, toolbarCard, header]);
        }
    }
}
