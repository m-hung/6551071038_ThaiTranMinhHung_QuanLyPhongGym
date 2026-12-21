using System.Data;
using System.Drawing.Drawing2D;
using QLGYM.Data;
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
            var db = JsonDataStore.Data;
            int totalMembers = db.HoiViens.Count;
            int activeMembers = db.HoiViens.Count(h => h.TrangThai == "Đang tập");
            decimal totalRev = db.HoaDons.Where(h => h.TrangThai == "Đã thanh toán").Sum(h => h.TongTien);
            int maintEquip = db.ThietBis.Count(t => t.TinhTrang != "Hoạt động tốt");

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 124));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            root.Controls.Add(Theme.CreatePageHeader("Tổng quan hệ thống", "Thống kê nhanh hoạt động phòng tập từ dữ liệu JSON"), 0, 0);

            var kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 0, 0, 12) };
            for (int i = 0; i < 4; i++) kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            double activePct = totalMembers > 0 ? activeMembers * 100.0 / totalMembers : 0;
            kpiGrid.Controls.Add(Theme.CreateKpiCard("Tổng số hội viên", totalMembers.ToString(), "Dữ liệu thực tế từ CSDL", Theme.Info), 0, 0);
            kpiGrid.Controls.Add(Theme.CreateKpiCard("Hội viên đang tập", activeMembers.ToString(), $"{activePct:F1}% tổng hội viên", Theme.Success), 1, 0);
            kpiGrid.Controls.Add(Theme.CreateKpiCard("Tổng doanh thu đã thu", $"{totalRev / 1_000_000m:F1}M đ", "Từ hóa đơn đã thanh toán", Theme.Primary), 2, 0);
            var lastKpi = Theme.CreateKpiCard("Thiết bị cần bảo trì", maintEquip.ToString(), "Cần kiểm tra / sửa chữa", Theme.Warning);
            lastKpi.Margin = new Padding(0);
            kpiGrid.Controls.Add(lastKpi, 3, 0);
            root.Controls.Add(kpiGrid, 0, 1);

            var midGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 12) };
            midGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            midGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

            // Expiring members
            var expCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            expCard.Margin = new Padding(0, 0, 12, 0);
            var lblExp = new Label { Text = "Hội viên sắp hết hạn / Đã hết hạn", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, Dock = DockStyle.Top, Height = 30 };
            var dgvExp = Theme.CreateStyledGrid();
            dgvExp.Columns.Add("MaHV", "Mã HV");
            dgvExp.Columns.Add("HoTen", "Họ và tên");
            dgvExp.Columns.Add("NgayHH", "Ngày hết hạn");
            dgvExp.Columns.Add("TrangThai", "Trạng thái");
            foreach (var h in db.HoiViens.Where(x => x.TrangThai == "Sắp hết hạn" || x.TrangThai == "Đã hết hạn").OrderBy(x => x.NgayHetHan).Take(10))
                dgvExp.Rows.Add(h.MaHV, h.HoTen, h.NgayHetHan?.ToString("dd/MM/yyyy") ?? "", h.TrangThai);
            expCard.Controls.Add(dgvExp);
            expCard.Controls.Add(lblExp);

            // Packages summary
            var pkgCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblPkg = new Label { Text = "Số hội viên theo Gói tập", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, Dock = DockStyle.Top, Height = 30 };
            var dgvPkg = Theme.CreateStyledGrid();
            dgvPkg.Columns.Add("TenGoi", "Tên gói tập");
            dgvPkg.Columns.Add("SoLuong", "Số hội viên");
            var pkgStats = db.GoiTaps
                .Select(g => new { g.TenGoi, SL = db.HoiViens.Count(h => h.MaGoi == g.MaGoi) })
                .OrderByDescending(x => x.SL);
            foreach (var p in pkgStats)
                dgvPkg.Rows.Add(p.TenGoi, p.SL);
            pkgCard.Controls.Add(dgvPkg);
            pkgCard.Controls.Add(lblPkg);

            midGrid.Controls.Add(expCard, 0, 0);
            midGrid.Controls.Add(pkgCard, 1, 0);
            root.Controls.Add(midGrid, 0, 2);

            // Monthly Revenue
            var bottomCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblRevenue = new Label { Text = $"Doanh thu theo tháng trong năm {DateTime.Now.Year}", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, Dock = DockStyle.Top, Height = 30 };
            var dgvRevenue = Theme.CreateStyledGrid();
            dgvRevenue.Columns.Add("Thang", "Tháng");
            dgvRevenue.Columns.Add("SoHD", "Số hóa đơn");
            dgvRevenue.Columns.Add("DoanhThu", "Doanh thu (VNĐ)");
            var revByMonth = db.HoaDons
                .Where(h => h.NgayLap.Year == DateTime.Now.Year)
                .GroupBy(h => h.NgayLap.Month)
                .Select(g => new { Thang = g.Key, SoHD = g.Count(), DoanhThu = g.Sum(x => x.TongTien) })
                .OrderBy(x => x.Thang);
            foreach (var r in revByMonth)
                dgvRevenue.Rows.Add($"Tháng {r.Thang}", r.SoHD, $"{r.DoanhThu:N0} đ");
            bottomCard.Controls.Add(dgvRevenue);
            bottomCard.Controls.Add(lblRevenue);

            root.Controls.Add(bottomCard, 0, 3);
            Controls.Add(root);
        }
    }
}
