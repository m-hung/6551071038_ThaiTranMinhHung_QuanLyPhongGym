using System.Data;
using System.Drawing.Drawing2D;
using System.Text;
using Microsoft.Data.SqlClient;
using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcReports : UserControl
    {
        private ComboBox _cbYear = null!;
        private DataGridView _dgv = null!;
        private Panel _chartCanvas = null!;
        private Label _lblChart = null!;
        private Label _lblTotal = null!;
        private readonly decimal[] _monthlyRevenue = new decimal[12];

        public UcReports()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadReportData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Báo cáo & Thống kê", "Tổng hợp doanh thu 12 tháng, số hóa đơn và hội viên mới theo năm");

            int curYear = DateTime.Now.Year;
            _cbYear = Theme.CreateComboBox([$"Năm {curYear}", $"Năm {curYear - 1}", $"Năm {curYear - 2}"], 140);
            _cbYear.SelectedIndexChanged += (s, e) => LoadReportData();

            var btnRefresh = Theme.CreateButton("Làm mới", Theme.Info, Color.White, 105, 34);
            btnRefresh.Click += (s, e) => LoadReportData();

            var btnExport = Theme.CreateButton("Xuất Excel", Theme.Success, Color.White, 115, 34);
            btnExport.Click += BtnExport_Click;

            _lblTotal = new Label
            {
                Text = "Tổng doanh thu năm: 0 đ",
                Font = Theme.FontSection,
                ForeColor = Theme.Primary,
                AutoSize = true,
                Padding = new Padding(8, 6, 0, 0)
            };

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [_cbYear, btnRefresh, _lblTotal],
                [btnExport]);

            var contentSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            contentSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            contentSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

            var chartCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            chartCard.Margin = new Padding(0, 0, 0, 12);
            _lblChart = new Label
            {
                Text = $"Biểu đồ doanh thu 12 tháng (Năm {curYear})",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 30
            };

            _chartCanvas = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            _chartCanvas.Paint += ChartCanvas_Paint;
            _chartCanvas.Resize += (s, e) => _chartCanvas.Invalidate();
            chartCard.Controls.Add(_chartCanvas);
            chartCard.Controls.Add(_lblChart);

            var tableCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblTable = new Label
            {
                Text = "Bảng chi tiết doanh thu 12 tháng",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 30
            };

            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("Thang", "Tháng");
            _dgv.Columns.Add("SoHD", "Số hóa đơn");
            _dgv.Columns.Add("HoiVienMoi", "Hội viên mới");
            _dgv.Columns.Add("TongDoanhThu", "Tổng doanh thu (VNĐ)");

            tableCard.Controls.Add(_dgv);
            tableCard.Controls.Add(lblTable);

            contentSplit.Controls.Add(chartCard, 0, 0);
            contentSplit.Controls.Add(tableCard, 0, 1);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([contentSplit, spacer, toolbarCard, header]);
        }

        private int GetSelectedYear()
        {
            string text = _cbYear.Text.Replace("Năm ", "").Trim();
            return int.TryParse(text, out int y) ? y : DateTime.Now.Year;
        }

        private void LoadReportData()
        {
            int year = GetSelectedYear();
            _lblChart.Text = $"Biểu đồ doanh thu 12 tháng (Năm {year})";

            Array.Clear(_monthlyRevenue, 0, 12);
            int[] invoiceCounts = new int[12];
            int[] newMembers = new int[12];

            var dtRev = DbHelper.Query(
                @"SELECT MONTH(NgayLap) AS Thang, COUNT(*) AS SoHD, ISNULL(SUM(TongTien), 0) AS DoanhThu
                  FROM dbo.HoaDon
                  WHERE YEAR(NgayLap) = @y
                  GROUP BY MONTH(NgayLap)",
                new SqlParameter("@y", year));

            foreach (DataRow r in dtRev.Rows)
            {
                int m = Convert.ToInt32(r["Thang"]);
                if (m >= 1 && m <= 12)
                {
                    invoiceCounts[m - 1] = Convert.ToInt32(r["SoHD"]);
                    _monthlyRevenue[m - 1] = Convert.ToDecimal(r["DoanhThu"]);
                }
            }

            var dtMem = DbHelper.Query(
                @"SELECT MONTH(NgayBatDau) AS Thang, COUNT(*) AS SoHV
                  FROM dbo.HoiVien
                  WHERE YEAR(NgayBatDau) = @y
                  GROUP BY MONTH(NgayBatDau)",
                new SqlParameter("@y", year));

            foreach (DataRow r in dtMem.Rows)
            {
                int m = Convert.ToInt32(r["Thang"]);
                if (m >= 1 && m <= 12)
                    newMembers[m - 1] = Convert.ToInt32(r["SoHV"]);
            }

            _dgv.Rows.Clear();
            decimal totalYear = 0;
            for (int m = 1; m <= 12; m++)
            {
                decimal rev = _monthlyRevenue[m - 1];
                totalYear += rev;
                _dgv.Rows.Add($"Tháng {m:00}/{year}", invoiceCounts[m - 1], newMembers[m - 1], $"{rev:N0} đ");
            }

            _lblTotal.Text = $"Tổng doanh thu năm {year}: {totalYear:N0} đ";
            _chartCanvas.Invalidate();
        }

        private void ChartCanvas_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padLeft = 70, padRight = 20, padTop = 26, padBottom = 32;
            int w = _chartCanvas.Width - padLeft - padRight;
            int h = _chartCanvas.Height - padTop - padBottom;
            if (w <= 60 || h <= 40) return;

            decimal maxVal = _monthlyRevenue.Max();
            if (maxVal <= 0) maxVal = 1_000_000;

            using var gridPen = new Pen(Color.FromArgb(230, 234, 240), 1);
            using var font = new Font("Segoe UI", 8.5F);
            using var valFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            using var txtBrush = new SolidBrush(Theme.TextSecondary);
            using var barBrush = new SolidBrush(Theme.Primary);

            // Horizontal grid lines
            int steps = 4;
            for (int i = 0; i <= steps; i++)
            {
                int y = padTop + h - (int)((double)i / steps * h);
                g.DrawLine(gridPen, padLeft, y, padLeft + w, y);
                decimal labelVal = maxVal * i / steps;
                string labelText = labelVal >= 1_000_000 ? $"{labelVal / 1_000_000:0.#}M" : $"{labelVal / 1_000:0}K";
                g.DrawString(labelText, font, txtBrush, 6, y - 7);
            }

            int colW = w / 12;
            int barW = Math.Max(14, Math.Min(36, colW - 14));

            for (int i = 0; i < 12; i++)
            {
                int x = padLeft + i * colW + (colW - barW) / 2;
                int barH = (int)((double)(_monthlyRevenue[i] / maxVal) * h);
                int y = padTop + h - barH;

                if (barH > 0)
                    g.FillRectangle(barBrush, x, y, barW, barH);

                string mLabel = $"T{i + 1}";
                var mSize = g.MeasureString(mLabel, font);
                g.DrawString(mLabel, font, txtBrush, x + (barW - mSize.Width) / 2, padTop + h + 6);

                if (_monthlyRevenue[i] > 0)
                {
                    string vLabel = _monthlyRevenue[i] >= 1_000_000
                        ? $"{_monthlyRevenue[i] / 1_000_000:0.#}M"
                        : $"{_monthlyRevenue[i] / 1_000:0}K";
                    var vSize = g.MeasureString(vLabel, valFont);
                    g.DrawString(vLabel, valFont, txtBrush, x + (barW - vSize.Width) / 2, Math.Max(2, y - 16));
                }
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            int year = GetSelectedYear();
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất báo cáo doanh thu ra Excel",
                Filter = "Excel CSV (*.csv)|*.csv",
                FileName = $"BaoCaoDoanhThu_{year}.csv"
            };
            if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

            var sb = new StringBuilder();
            // Header
            for (int c = 0; c < _dgv.Columns.Count; c++)
            {
                if (c > 0) sb.Append(',');
                sb.Append(EscapeCsv(_dgv.Columns[c].HeaderText));
            }
            sb.AppendLine();

            // Rows
            foreach (DataGridViewRow row in _dgv.Rows)
            {
                if (row.IsNewRow) continue;
                for (int c = 0; c < _dgv.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(',');
                    sb.Append(EscapeCsv(row.Cells[c].Value?.ToString() ?? ""));
                }
                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show($"Đã xuất báo cáo thành công:\n{sfd.FileName}", "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
