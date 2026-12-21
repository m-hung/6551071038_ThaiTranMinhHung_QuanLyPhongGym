using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcStaff : UserControl
    {
        private DataGridView _dgv = null!;
        private TextBox _txtSearch = null!;
        private ComboBox _cbRole = null!;

        public UcStaff()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Nhân viên & Tài khoản", "Phân quyền tài khoản đăng nhập, quản lý ca làm việc của nhân viên");

            _txtSearch = Theme.CreateTextBox("Tìm mã NV, họ tên, username...", 215);
            _cbRole = Theme.CreateComboBox(["Tất cả vai trò", "Admin", "Lễ tân", "Kế toán", "Bảo vệ"], 155);
            _txtSearch.TextChanged += (s, e) => LoadData();
            _cbRole.SelectedIndexChanged += (s, e) => LoadData();

            var btnAdd = Theme.CreateButton("+ Thêm nhân viên", Theme.Primary, Color.White, 138);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 75);
            var btnReset = Theme.CreateButton("Đổi mật khẩu", Theme.Warning, Color.White, 112);
            var btnLock = Theme.CreateButton("Khóa Mở TK", Theme.Danger, Color.White, 105);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnReset.Click += BtnReset_Click;
            btnLock.Click += BtnLock_Click;

            var toolbarCard = Theme.CreateResponsiveToolbar([_txtSearch, _cbRole], [btnAdd, btnEdit, btnReset, btnLock]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("MaNV", "Mã NV");
            _dgv.Columns.Add("HoTen", "Họ và tên");
            _dgv.Columns.Add("Username", "Tên đăng nhập");
            _dgv.Columns.Add("VaiTro", "Vai trò");
            _dgv.Columns.Add("SDT", "Số điện thoại");
            _dgv.Columns.Add("CaLam", "Ca làm việc");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }

        private void LoadData()
        {
            string kw = _txtSearch.Text.Trim();
            string role = _cbRole.SelectedIndex > 0 ? _cbRole.Text : "";
            var list = JsonDataStore.Data.TaiKhoans
                .Where(t => (string.IsNullOrEmpty(kw) || t.MaNV.Contains(kw, StringComparison.OrdinalIgnoreCase) || t.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase) || t.Username.Contains(kw, StringComparison.OrdinalIgnoreCase))
                         && (string.IsNullOrEmpty(role) || t.VaiTro == role))
                .OrderBy(t => t.MaNV);

            _dgv.Rows.Clear();
            foreach (var r in list)
                _dgv.Rows.Add(r.MaNV, r.HoTen, r.Username, r.VaiTro, r.SDT, r.CaLam, r.TrangThai);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string nextId = JsonDataStore.NextCode(JsonDataStore.Data.TaiKhoans.Select(x => x.MaNV), "NV", 2);
            using var dlg = new CrudDialog("Thêm nhân viên & tài khoản", [
                new CrudField { Key = "MaNV", Label = "Mã NV", Value = nextId, ReadOnly = true },
                new CrudField { Key = "HoTen", Label = "Họ và tên *" },
                new CrudField { Key = "Username", Label = "Tên đăng nhập *" },
                new CrudField { Key = "Password", Label = "Mật khẩu *", Value = "123456", IsPassword = true },
                new CrudField { Key = "VaiTro", Label = "Vai trò", Options = ["Admin", "Lễ tân", "Kế toán", "Bảo vệ"], Value = "Lễ tân" },
                new CrudField { Key = "SDT", Label = "Số điện thoại" },
                new CrudField { Key = "CaLam", Label = "Ca làm việc", Value = "Ca sáng (06:00 - 14:00)" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            string u = dlg.GetValue("Username").Trim();
            if (JsonDataStore.Data.TaiKhoans.Any(x => x.Username.Equals(u, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            JsonDataStore.Data.TaiKhoans.Add(new TaiKhoan
            {
                MaNV = dlg.GetValue("MaNV"),
                HoTen = dlg.GetValue("HoTen"),
                Username = u,
                PasswordHash = DbHelper.HashPassword(dlg.GetValue("Password")),
                VaiTro = dlg.GetValue("VaiTro"),
                SDT = dlg.GetValue("SDT"),
                CaLam = dlg.GetValue("CaLam"),
                TrangThai = "Đang hoạt động"
            });
            JsonDataStore.Save();
            LoadData();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maNV = _dgv.CurrentRow.Cells["MaNV"].Value?.ToString() ?? "";
            using var dlg = new CrudDialog("Cập nhật nhân viên", [
                new CrudField { Key = "MaNV", Label = "Mã NV", Value = maNV, ReadOnly = true },
                new CrudField { Key = "HoTen", Label = "Họ và tên *", Value = _dgv.CurrentRow.Cells["HoTen"].Value?.ToString() ?? "" },
                new CrudField { Key = "VaiTro", Label = "Vai trò", Options = ["Admin", "Lễ tân", "Kế toán", "Bảo vệ"], Value = _dgv.CurrentRow.Cells["VaiTro"].Value?.ToString() ?? "" },
                new CrudField { Key = "SDT", Label = "Số điện thoại", Value = _dgv.CurrentRow.Cells["SDT"].Value?.ToString() ?? "" },
                new CrudField { Key = "CaLam", Label = "Ca làm việc", Value = _dgv.CurrentRow.Cells["CaLam"].Value?.ToString() ?? "" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            var nv = JsonDataStore.Data.TaiKhoans.FirstOrDefault(x => x.MaNV == maNV);
            if (nv != null)
            {
                nv.HoTen = dlg.GetValue("HoTen");
                nv.VaiTro = dlg.GetValue("VaiTro");
                nv.SDT = dlg.GetValue("SDT");
                nv.CaLam = dlg.GetValue("CaLam");
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maNV = _dgv.CurrentRow.Cells["MaNV"].Value?.ToString() ?? "";
            using var dlg = new CrudDialog("Đổi mật khẩu tài khoản", [
                new CrudField { Key = "MaNV", Label = "Mã NV", Value = maNV, ReadOnly = true },
                new CrudField { Key = "NewPass", Label = "Mật khẩu mới *", IsPassword = true }
            ]);
            dlg.Size = new Size(dlg.Width + 100, dlg.Height + 60);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;
            string newPass = dlg.GetValue("NewPass");
            if (string.IsNullOrEmpty(newPass)) return;

            var nv = JsonDataStore.Data.TaiKhoans.FirstOrDefault(x => x.MaNV == maNV);
            if (nv != null)
            {
                nv.PasswordHash = DbHelper.HashPassword(newPass);
                JsonDataStore.Save();
            }
            MessageBox.Show("Đã cập nhật mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLock_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maNV = _dgv.CurrentRow.Cells["MaNV"].Value?.ToString() ?? "";
            string cur = _dgv.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "";
            string next = cur == "Đang hoạt động" ? "Tạm khóa" : "Đang hoạt động";

            var nv = JsonDataStore.Data.TaiKhoans.FirstOrDefault(x => x.MaNV == maNV);
            if (nv != null)
            {
                nv.TrangThai = next;
                JsonDataStore.Save();
            }
            LoadData();
        }
    }
}
