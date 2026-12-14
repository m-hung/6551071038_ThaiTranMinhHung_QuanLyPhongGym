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
            int totalMembers = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM dbo.HoiVien") ?? 0);
            int activeMembers = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM dbo.HoiVien WHERE TrangThai = N'Đang tập'") ?? 0);
            decimal totalRev = Convert.ToDecimal(DbHelper.Scalar("SELECT ISNULL(SUM(TongTien), 0) FROM dbo.HoaDon WHERE TrangThai = N'Đã thanh toán'") ?? 0);
            int maintEquip = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM dbo.ThietBi WHERE TinhTrang <> N'Hoạt động tốt'") ?? 0);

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

            root.Controls.Add(Theme.CreatePageHeader("Tổng quan hệ thống", "Thống kê nhanh hoạt động phòng tập từ dữ liệu SQL Server"), 0, 0);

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
            var dtExp = DbHelper.Query("SELECT TOP 10 MaHV, HoTen, NgayHetHan, TrangThai FROM dbo.HoiVien WHERE TrangThai IN (N'Sắp hết hạn', N'Đã hết hạn') ORDER BY NgayHetHan");
            foreach (DataRow r in dtExp.Rows)
                dgvExp.Rows.Add(r["MaHV"], r["HoTen"], r["NgayHetHan"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgayHetHan"]).ToString("dd/MM/yyyy"), r["TrangThai"]);
            expCard.Controls.Add(dgvExp);
            expCard.Controls.Add(lblExp);

            // Packages summary
            var pkgCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblPkg = new Label { Text = "Số hội viên theo Gói tập", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, Dock = DockStyle.Top, Height = 30 };
            var dgvPkg = Theme.CreateStyledGrid();
            dgvPkg.Columns.Add("TenGoi", "Tên gói tập");
            dgvPkg.Columns.Add("SoLuong", "Số hội viên");
            var dtPkg = DbHelper.Query("SELECT gt.TenGoi, COUNT(hv.MaHV) AS SL FROM dbo.GoiTap gt LEFT JOIN dbo.HoiVien hv ON gt.MaGoi = hv.MaGoi GROUP BY gt.TenGoi ORDER BY SL DESC");
            foreach (DataRow r in dtPkg.Rows)
                dgvPkg.Rows.Add(r["TenGoi"], r["SL"]);
            pkgCard.Controls.Add(dgvPkg);
            pkgCard.Controls.Add(lblPkg);

            midGrid.Controls.Add(expCard, 0, 0);
            midGrid.Controls.Add(pkgCard, 1, 0);
            root.Controls.Add(midGrid, 0, 2);

            // Recent Check-ins
            var bottomCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblRecent = new Label { Text = "Lượt Check-in gần đây", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, Dock = DockStyle.Top, Height = 30 };
            var dgvRecent = Theme.CreateStyledGrid();
            dgvRecent.Columns.Add("ThoiGian", "Thời gian");
            dgvRecent.Columns.Add("MaHV", "Mã HV");
            dgvRecent.Columns.Add("HoTen", "Họ và tên");
            dgvRecent.Columns.Add("TrangThai", "Trạng thái");
            var dtRecent = DbHelper.Query("SELECT TOP 10 dd.ThoiGian, dd.MaHV, hv.HoTen, dd.TrangThai FROM dbo.DiemDanh dd JOIN dbo.HoiVien hv ON dd.MaHV = hv.MaHV ORDER BY dd.ThoiGian DESC");
            foreach (DataRow r in dtRecent.Rows)
                dgvRecent.Rows.Add(Convert.ToDateTime(r["ThoiGian"]).ToString("dd/MM/yyyy HH:mm"), r["MaHV"], r["HoTen"], r["TrangThai"]);
            bottomCard.Controls.Add(dgvRecent);
            bottomCard.Controls.Add(lblRecent);

            root.Controls.Add(bottomCard, 0, 3);
            Controls.Add(root);
        }
    }
}
