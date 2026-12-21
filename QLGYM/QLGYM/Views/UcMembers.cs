using QLGYM.Data;
using QLGYM.Forms;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcMembers : UserControl
    {
        private DataGridView _dgv = null!;
        private TextBox _txtSearch = null!;
        private ComboBox _cbStatus = null!;
        private ComboBox _cbPkg = null!;

        public UcMembers()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadPackagesFilter();
            LoadData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Hội viên", "Danh sách hội viên đăng ký, theo dõi gói tập và tình trạng thẻ");

            _txtSearch = Theme.CreateTextBox("Tìm theo mã, tên, SĐT...", 210);
            _cbStatus = Theme.CreateComboBox(["Tất cả trạng thái", "Đang tập", "Sắp hết hạn", "Đã hết hạn", "Tạm bảo lưu"], 150);
            _cbPkg = Theme.CreateComboBox(["Tất cả gói tập"], 160);

            _txtSearch.TextChanged += (s, e) => LoadData();
            _cbStatus.SelectedIndexChanged += (s, e) => LoadData();
            _cbPkg.SelectedIndexChanged += (s, e) => LoadData();

            var btnAdd = Theme.CreateButton("+ Thêm hội viên", Theme.Primary, Color.White, 132);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 75);
            var btnRenew = Theme.CreateButton("Gia hạn", Theme.Success, Color.White, 85);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            btnAdd.Click += (s, e) =>
            {
                using var frm = new FrmMemberDetail("Thêm hội viên mới");
                if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadData();
            };

            btnEdit.Click += (s, e) =>
            {
                if (_dgv.CurrentRow == null) return;
                string maHV = _dgv.CurrentRow.Cells["MaHV"].Value?.ToString() ?? "";
                using var frm = new FrmMemberDetail("Cập nhật thông tin hội viên", maHV);
                if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadData();
            };

            btnRenew.Click += BtnRenew_Click;
            btnDelete.Click += BtnDelete_Click;

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [_txtSearch, _cbStatus, _cbPkg],
                [btnAdd, btnEdit, btnRenew, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("MaHV", "Mã HV");
            _dgv.Columns.Add("HoTen", "Họ và tên");
            _dgv.Columns.Add("GioiTinh", "Giới tính");
            _dgv.Columns.Add("SDT", "Số điện thoại");
            _dgv.Columns.Add("GoiTap", "Gói tập hiện tại");
            _dgv.Columns.Add("NgayBD", "Ngày bắt đầu");
            _dgv.Columns.Add("NgayHH", "Ngày hết hạn");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(toolbarCard);
            Controls.Add(header);
        }

        private void LoadPackagesFilter()
        {
            _cbPkg.Items.Clear();
            _cbPkg.Items.Add("Tất cả gói tập");
            foreach (var g in JsonDataStore.Data.GoiTaps.OrderBy(x => x.MaGoi))
                _cbPkg.Items.Add(g.TenGoi);
            _cbPkg.SelectedIndex = 0;
        }

        private void LoadData()
        {
            var db = JsonDataStore.Data;
            string kw = _txtSearch.Text.Trim();
            string status = _cbStatus.SelectedIndex > 0 ? _cbStatus.Text : "";
            string pkg = _cbPkg.SelectedIndex > 0 ? _cbPkg.Text : "";

            var list = db.HoiViens
                .Where(hv =>
                {
                    string tenGoi = db.GoiTaps.FirstOrDefault(g => g.MaGoi == hv.MaGoi)?.TenGoi ?? "Chưa đăng ký";
                    bool matchKw = string.IsNullOrEmpty(kw)
                        || hv.MaHV.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || hv.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || hv.SDT.Contains(kw, StringComparison.OrdinalIgnoreCase);
                    bool matchSt = string.IsNullOrEmpty(status) || hv.TrangThai == status;
                    bool matchPkg = string.IsNullOrEmpty(pkg) || tenGoi == pkg;
                    return matchKw && matchSt && matchPkg;
                })
                .OrderBy(hv => hv.MaHV);

            _dgv.Rows.Clear();
            foreach (var hv in list)
            {
                string tenGoi = db.GoiTaps.FirstOrDefault(g => g.MaGoi == hv.MaGoi)?.TenGoi ?? "Chưa đăng ký";
                _dgv.Rows.Add(
                    hv.MaHV, hv.HoTen, hv.GioiTinh, hv.SDT, tenGoi,
                    hv.NgayBatDau?.ToString("dd/MM/yyyy") ?? "",
                    hv.NgayHetHan?.ToString("dd/MM/yyyy") ?? "",
                    hv.TrangThai);
            }
        }

        private void BtnRenew_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maHV = _dgv.CurrentRow.Cells["MaHV"].Value?.ToString() ?? "";
            string hoTen = _dgv.CurrentRow.Cells["HoTen"].Value?.ToString() ?? "";

            if (MessageBox.Show($"Gia hạn thêm 30 ngày cho hội viên {hoTen} ({maHV})?", "Xác nhận gia hạn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var hv = JsonDataStore.Data.HoiViens.FirstOrDefault(x => x.MaHV == maHV);
            if (hv != null)
            {
                var baseDate = hv.NgayHetHan.HasValue && hv.NgayHetHan.Value > DateTime.Today ? hv.NgayHetHan.Value : DateTime.Today;
                hv.NgayHetHan = baseDate.AddDays(30);
                hv.TrangThai = "Đang tập";
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maHV = _dgv.CurrentRow.Cells["MaHV"].Value?.ToString() ?? "";
            string hoTen = _dgv.CurrentRow.Cells["HoTen"].Value?.ToString() ?? "";

            if (MessageBox.Show($"Xóa hội viên {hoTen} ({maHV})? Các hóa đơn và lịch sử điểm danh liên quan cũng sẽ bị xóa.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            JsonDataStore.Data.HoaDons.RemoveAll(x => x.MaHV == maHV);
            JsonDataStore.Data.HoiViens.RemoveAll(x => x.MaHV == maHV);
            JsonDataStore.Save();
            LoadData();
        }
    }
}
