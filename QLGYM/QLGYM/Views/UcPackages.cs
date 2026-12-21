using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcPackages : UserControl
    {
        private DataGridView _dgv = null!;
        private TextBox _txtSearch = null!;
        private ComboBox _cbStatus = null!;

        public UcPackages()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Gói tập", "Thiết lập danh mục gói tập, thời hạn, giá niêm yết và quyền lợi đi kèm");

            _txtSearch = Theme.CreateTextBox("Tìm tên gói tập...", 220);
            _cbStatus = Theme.CreateComboBox(["Tất cả trạng thái", "Đang mở bán", "Ngừng kinh doanh"], 165);
            _txtSearch.TextChanged += (s, e) => LoadData();
            _cbStatus.SelectedIndexChanged += (s, e) => LoadData();

            var btnAdd = Theme.CreateButton("+ Thêm gói tập", Theme.Primary, Color.White, 130);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 80);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 80);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            var toolbarCard = Theme.CreateResponsiveToolbar([_txtSearch, _cbStatus], [btnAdd, btnEdit, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("MaGoi", "Mã gói");
            _dgv.Columns.Add("TenGoi", "Tên gói tập");
            _dgv.Columns.Add("ThoiHan", "Thời hạn (ngày)");
            _dgv.Columns.Add("Gia", "Giá niêm yết");
            _dgv.Columns.Add("QuyenLoi", "Quyền lợi / Mô tả");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }

        private void LoadData()
        {
            string kw = _txtSearch.Text.Trim();
            string st = _cbStatus.SelectedIndex > 0 ? _cbStatus.Text : "";
            var list = JsonDataStore.Data.GoiTaps
                .Where(g => (string.IsNullOrEmpty(kw) || g.TenGoi.Contains(kw, StringComparison.OrdinalIgnoreCase) || g.MaGoi.Contains(kw, StringComparison.OrdinalIgnoreCase))
                         && (string.IsNullOrEmpty(st) || g.TrangThai == st))
                .OrderBy(g => g.MaGoi);

            _dgv.Rows.Clear();
            foreach (var r in list)
                _dgv.Rows.Add(r.MaGoi, r.TenGoi, r.ThoiHanNgay, $"{r.Gia:N0} đ", r.QuyenLoi, r.TrangThai);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string nextId = JsonDataStore.NextCode(JsonDataStore.Data.GoiTaps.Select(x => x.MaGoi), "GT", 2);
            using var dlg = new CrudDialog("Thêm gói tập mới", [
                new CrudField { Key = "MaGoi", Label = "Mã gói", Value = nextId, ReadOnly = true },
                new CrudField { Key = "TenGoi", Label = "Tên gói tập *" },
                new CrudField { Key = "ThoiHan", Label = "Thời hạn (ngày) *", Value = "30" },
                new CrudField { Key = "Gia", Label = "Giá niêm yết (VNĐ) *", Value = "500000" },
                new CrudField { Key = "QuyenLoi", Label = "Quyền lợi / Mô tả" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đang mở bán", "Ngừng kinh doanh"], Value = "Đang mở bán" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            if (!int.TryParse(dlg.GetValue("ThoiHan"), out int days) || !decimal.TryParse(dlg.GetValue("Gia"), out decimal gia))
            {
                MessageBox.Show("Thời hạn và Giá phải là số hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            JsonDataStore.Data.GoiTaps.Add(new GoiTap
            {
                MaGoi = dlg.GetValue("MaGoi"),
                TenGoi = dlg.GetValue("TenGoi"),
                ThoiHanNgay = days,
                Gia = gia,
                QuyenLoi = dlg.GetValue("QuyenLoi"),
                TrangThai = dlg.GetValue("TrangThai")
            });
            JsonDataStore.Save();
            LoadData();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maGoi = _dgv.CurrentRow.Cells["MaGoi"].Value?.ToString() ?? "";
            string giaRaw = (_dgv.CurrentRow.Cells["Gia"].Value?.ToString() ?? "0").Replace(" đ", "").Replace(",", "").Replace(".", "");

            using var dlg = new CrudDialog("Cập nhật gói tập", [
                new CrudField { Key = "MaGoi", Label = "Mã gói", Value = maGoi, ReadOnly = true },
                new CrudField { Key = "TenGoi", Label = "Tên gói tập *", Value = _dgv.CurrentRow.Cells["TenGoi"].Value?.ToString() ?? "" },
                new CrudField { Key = "ThoiHan", Label = "Thời hạn (ngày) *", Value = _dgv.CurrentRow.Cells["ThoiHan"].Value?.ToString() ?? "30" },
                new CrudField { Key = "Gia", Label = "Giá niêm yết (VNĐ) *", Value = giaRaw },
                new CrudField { Key = "QuyenLoi", Label = "Quyền lợi / Mô tả", Value = _dgv.CurrentRow.Cells["QuyenLoi"].Value?.ToString() ?? "" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đang mở bán", "Ngừng kinh doanh"], Value = _dgv.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "Đang mở bán" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            if (!int.TryParse(dlg.GetValue("ThoiHan"), out int days) || !decimal.TryParse(dlg.GetValue("Gia"), out decimal gia))
            {
                MessageBox.Show("Thời hạn và Giá phải là số hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var gt = JsonDataStore.Data.GoiTaps.FirstOrDefault(x => x.MaGoi == maGoi);
            if (gt != null)
            {
                gt.TenGoi = dlg.GetValue("TenGoi");
                gt.ThoiHanNgay = days;
                gt.Gia = gia;
                gt.QuyenLoi = dlg.GetValue("QuyenLoi");
                gt.TrangThai = dlg.GetValue("TrangThai");
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maGoi = _dgv.CurrentRow.Cells["MaGoi"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa gói tập {maGoi}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                JsonDataStore.Data.GoiTaps.RemoveAll(x => x.MaGoi == maGoi);
                JsonDataStore.Save();
                LoadData();
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể xóa gói tập đang có hội viên sử dụng!", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
