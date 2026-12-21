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
                Filter = "Excel (*.xls)|*.xls",
                FileName = $"BaoCaoDoanhThu_{year}.xls"
            };
            if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
            sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
            sb.AppendLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
            sb.AppendLine(" <Styles>");
            sb.AppendLine("  <Style ss:ID=\"Title\"><Font ss:Bold=\"1\" ss:Size=\"14\" ss:Color=\"#1E3A8A\"/></Style>");
            sb.AppendLine("  <Style ss:ID=\"Section\"><Font ss:Bold=\"1\" ss:Size=\"11\" ss:Color=\"#1E40AF\"/></Style>");
            sb.AppendLine("  <Style ss:ID=\"Header\"><Font ss:Bold=\"1\" ss:Color=\"#FFFFFF\"/><Interior ss:Color=\"#2563EB\" ss:Pattern=\"Solid\"/><Borders><Border ss:Position=\"Bottom\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/><Border ss:Position=\"Top\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/><Border ss:Position=\"Left\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/><Border ss:Position=\"Right\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/></Borders></Style>");
            sb.AppendLine("  <Style ss:ID=\"Cell\"><Borders><Border ss:Position=\"Bottom\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\" ss:Color=\"#CBD5E1\"/><Border ss:Position=\"Top\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\" ss:Color=\"#CBD5E1\"/><Border ss:Position=\"Left\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\" ss:Color=\"#CBD5E1\"/><Border ss:Position=\"Right\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\" ss:Color=\"#CBD5E1\"/></Borders></Style>");
            sb.AppendLine("  <Style ss:ID=\"Total\"><Font ss:Bold=\"1\"/><Interior ss:Color=\"#EFF6FF\" ss:Pattern=\"Solid\"/><Borders><Border ss:Position=\"Bottom\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/><Border ss:Position=\"Top\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/><Border ss:Position=\"Left\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/><Border ss:Position=\"Right\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/></Borders></Style>");
            sb.AppendLine(" </Styles>");
            sb.AppendLine($" <Worksheet ss:Name=\"BaoCao_{year}\">");
            sb.AppendLine("  <Table>");
            sb.AppendLine("   <Column ss:Width=\"110\"/>");
            sb.AppendLine("   <Column ss:Width=\"100\"/>");
            sb.AppendLine("   <Column ss:Width=\"95\"/>");
            sb.AppendLine("   <Column ss:Width=\"150\"/>");
            sb.AppendLine("   <Column ss:Width=\"210\"/>");
            sb.AppendLine("   <Column ss:Width=\"115\"/>");
            sb.AppendLine("   <Column ss:Width=\"115\"/>");
            sb.AppendLine("   <Column ss:Width=\"130\"/>");

            // Title
            sb.AppendLine($"   <Row><Cell ss:StyleID=\"Title\"><Data ss:Type=\"String\">BÁO CÁO DOANH THU NĂM {year}</Data></Cell></Row>");
            sb.AppendLine($"   <Row><Cell><Data ss:Type=\"String\">Ngày xuất:</Data></Cell><Cell><Data ss:Type=\"String\">{DateTime.Now:dd/MM/yyyy HH:mm}</Data></Cell></Row>");
            sb.AppendLine("   <Row/>");

            // I. Bảng doanh thu các tháng
            sb.AppendLine("   <Row><Cell ss:StyleID=\"Section\"><Data ss:Type=\"String\">I. BẢNG DOANH THU CÁC THÁNG</Data></Cell></Row>");
            sb.Append("   <Row>");
            for (int c = 0; c < _dgv.Columns.Count; c++)
                sb.Append($"<Cell ss:StyleID=\"Header\"><Data ss:Type=\"String\">{EscXml(_dgv.Columns[c].HeaderText)}</Data></Cell>");
            sb.AppendLine("</Row>");

            foreach (DataGridViewRow row in _dgv.Rows)
            {
                if (row.IsNewRow) continue;
                sb.Append("   <Row>");
                for (int c = 0; c < _dgv.Columns.Count; c++)
                    sb.Append($"<Cell ss:StyleID=\"Cell\"><Data ss:Type=\"String\">{EscXml(row.Cells[c].Value?.ToString() ?? "")}</Data></Cell>");
                sb.AppendLine("</Row>");
            }
            sb.AppendLine($"   <Row><Cell ss:StyleID=\"Total\"><Data ss:Type=\"String\">Tổng cộng</Data></Cell><Cell ss:StyleID=\"Total\"/><Cell ss:StyleID=\"Total\"/><Cell ss:StyleID=\"Total\"><Data ss:Type=\"String\">{_monthlyRevenue.Sum():N0} đ</Data></Cell></Row>");
            sb.AppendLine("   <Row/>");

            // II. Bảng chi tiết các khoản thu
            sb.AppendLine("   <Row><Cell ss:StyleID=\"Section\"><Data ss:Type=\"String\">II. BẢNG CHI TIẾT CÁC KHOẢN THU</Data></Cell></Row>");
            string[] detailHeaders = ["Mã HĐ", "Ngày lập", "Mã HV", "Hội viên", "Nội dung", "Phương thức", "Trạng thái", "Số tiền (VNĐ)"];
            sb.Append("   <Row>");
            foreach (var h in detailHeaders)
                sb.Append($"<Cell ss:StyleID=\"Header\"><Data ss:Type=\"String\">{EscXml(h)}</Data></Cell>");
            sb.AppendLine("</Row>");

            var dtDetails = DbHelper.Query(
                @"SELECT hd.MaHD, hd.NgayLap, hd.MaHV, hv.HoTen, hd.NoiDung, hd.PhuongThuc, hd.TrangThai, hd.TongTien
                  FROM dbo.HoaDon hd
                  LEFT JOIN dbo.HoiVien hv ON hd.MaHV = hv.MaHV
                  WHERE YEAR(hd.NgayLap) = @y
                  ORDER BY hd.NgayLap ASC, hd.MaHD ASC",
                new SqlParameter("@y", year));

            foreach (DataRow r in dtDetails.Rows)
            {
                string ngay = r["NgayLap"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy");
                string tien = $"{Convert.ToDecimal(r["TongTien"]):N0} đ";
                string[] vals =
                [
                    r["MaHD"]?.ToString() ?? "",
                    ngay,
                    r["MaHV"]?.ToString() ?? "",
                    r["HoTen"]?.ToString() ?? "",
                    r["NoiDung"]?.ToString() ?? "",
                    r["PhuongThuc"]?.ToString() ?? "",
                    r["TrangThai"]?.ToString() ?? "",
                    tien
                ];
                sb.Append("   <Row>");
                foreach (var v in vals)
                    sb.Append($"<Cell ss:StyleID=\"Cell\"><Data ss:Type=\"String\">{EscXml(v)}</Data></Cell>");
                sb.AppendLine("</Row>");
            }

            sb.AppendLine("  </Table>");
            sb.AppendLine(" </Worksheet>");
            sb.AppendLine("</Workbook>");

            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show($"Đã xuất báo cáo thành công:\n{sfd.FileName}", "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscXml(string value) =>
            System.Security.SecurityElement.Escape(value) ?? "";
    }
}
