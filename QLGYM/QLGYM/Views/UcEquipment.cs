using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcEquipment : UserControl
    {
        private DataGridView _dgv = null!;
        private TextBox _txtSearch = null!;
        private ComboBox _cbArea = null!;
        private ComboBox _cbState = null!;

        public UcEquipment()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Thiết bị & Cơ sở vật chất", "Theo dõi tình trạng máy móc, lịch bảo trì định kỳ và khu vực lắp đặt");

            _txtSearch = Theme.CreateTextBox("Tìm mã TB, tên thiết bị...", 200);
            _cbArea = Theme.CreateComboBox(["Tất cả khu vực", "Khu Cardio", "Khu Tạ tự do", "Khu Máy khối", "Phòng Yoga"], 145);
            _cbState = Theme.CreateComboBox(["Tất cả tình trạng", "Hoạt động tốt", "Cần bảo trì", "Đang hư hỏng"], 145);

            _txtSearch.TextChanged += (s, e) => LoadData();
            _cbArea.SelectedIndexChanged += (s, e) => LoadData();
            _cbState.SelectedIndexChanged += (s, e) => LoadData();

            var btnAdd = Theme.CreateButton("+ Thêm thiết bị", Theme.Primary, Color.White, 128);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 70);
            var btnMaint = Theme.CreateButton("Báo bảo trì", Theme.Warning, Color.White, 105);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnMaint.Click += BtnMaint_Click;
            btnDelete.Click += BtnDelete_Click;

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [_txtSearch, _cbArea, _cbState],
                [btnAdd, btnEdit, btnMaint, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("MaTB", "Mã TB");
            _dgv.Columns.Add("TenTB", "Tên thiết bị");
            _dgv.Columns.Add("Loai", "Loại thiết bị");
            _dgv.Columns.Add("KhuVuc", "Khu vực");
            _dgv.Columns.Add("NgayNhap", "Ngày nhập");
            _dgv.Columns.Add("HanBaoTri", "Bảo trì kế tiếp");
            _dgv.Columns.Add("TinhTrang", "Tình trạng");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }

        private void LoadData()
        {
            string kw = _txtSearch.Text.Trim();
            string area = _cbArea.SelectedIndex > 0 ? _cbArea.Text : "";
            string state = _cbState.SelectedIndex > 0 ? _cbState.Text : "";

            var list = JsonDataStore.Data.ThietBis
                .Where(t => (string.IsNullOrEmpty(kw) || t.MaTB.Contains(kw, StringComparison.OrdinalIgnoreCase) || t.TenTB.Contains(kw, StringComparison.OrdinalIgnoreCase))
                         && (string.IsNullOrEmpty(area) || t.KhuVuc == area)
                         && (string.IsNullOrEmpty(state) || t.TinhTrang == state))
                .OrderBy(t => t.MaTB);

            _dgv.Rows.Clear();
            foreach (var r in list)
            {
                _dgv.Rows.Add(
                    r.MaTB, r.TenTB, r.Loai, r.KhuVuc,
                    r.NgayNhap?.ToString("dd/MM/yyyy") ?? "",
                    r.HanBaoTri?.ToString("dd/MM/yyyy") ?? "",
                    r.TinhTrang);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string nextId = JsonDataStore.NextCode(JsonDataStore.Data.ThietBis.Select(x => x.MaTB), "TB", 2);
            using var dlg = new CrudDialog("Thêm thiết bị mới", [
                new CrudField { Key = "MaTB", Label = "Mã TB", Value = nextId, ReadOnly = true },
                new CrudField { Key = "TenTB", Label = "Tên thiết bị *" },
                new CrudField { Key = "Loai", Label = "Loại thiết bị", Options = ["Cardio", "Máy khối", "Tạ tự do", "Phụ kiện"], Value = "Cardio" },
                new CrudField { Key = "KhuVuc", Label = "Khu vực", Options = ["Khu Cardio", "Khu Tạ tự do", "Khu Máy khối", "Phòng Yoga"], Value = "Khu Cardio" },
                new CrudField { Key = "NgayNhap", Label = "Ngày nhập", IsDate = true, Value = DateTime.Today.ToString("yyyy-MM-dd") },
                new CrudField { Key = "HanBaoTri", Label = "Bảo trì kế tiếp", IsDate = true, Value = DateTime.Today.AddMonths(6).ToString("yyyy-MM-dd") },
                new CrudField { Key = "TinhTrang", Label = "Tình trạng", Options = ["Hoạt động tốt", "Cần bảo trì", "Đang hư hỏng"], Value = "Hoạt động tốt" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            JsonDataStore.Data.ThietBis.Add(new ThietBi
            {
                MaTB = dlg.GetValue("MaTB"),
                TenTB = dlg.GetValue("TenTB"),
                Loai = dlg.GetValue("Loai"),
                KhuVuc = dlg.GetValue("KhuVuc"),
                NgayNhap = DateTime.Parse(dlg.GetValue("NgayNhap")),
                HanBaoTri = DateTime.Parse(dlg.GetValue("HanBaoTri")),
                TinhTrang = dlg.GetValue("TinhTrang")
            });
            JsonDataStore.Save();
            LoadData();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maTB = _dgv.CurrentRow.Cells["MaTB"].Value?.ToString() ?? "";
            using var dlg = new CrudDialog("Cập nhật thiết bị", [
                new CrudField { Key = "MaTB", Label = "Mã TB", Value = maTB, ReadOnly = true },
                new CrudField { Key = "TenTB", Label = "Tên thiết bị *", Value = _dgv.CurrentRow.Cells["TenTB"].Value?.ToString() ?? "" },
                new CrudField { Key = "Loai", Label = "Loại thiết bị", Options = ["Cardio", "Máy khối", "Tạ tự do", "Phụ kiện"], Value = _dgv.CurrentRow.Cells["Loai"].Value?.ToString() ?? "" },
                new CrudField { Key = "KhuVuc", Label = "Khu vực", Options = ["Khu Cardio", "Khu Tạ tự do", "Khu Máy khối", "Phòng Yoga"], Value = _dgv.CurrentRow.Cells["KhuVuc"].Value?.ToString() ?? "" },
                new CrudField { Key = "TinhTrang", Label = "Tình trạng", Options = ["Hoạt động tốt", "Cần bảo trì", "Đang hư hỏng"], Value = _dgv.CurrentRow.Cells["TinhTrang"].Value?.ToString() ?? "" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            var tb = JsonDataStore.Data.ThietBis.FirstOrDefault(x => x.MaTB == maTB);
            if (tb != null)
            {
                tb.TenTB = dlg.GetValue("TenTB");
                tb.Loai = dlg.GetValue("Loai");
                tb.KhuVuc = dlg.GetValue("KhuVuc");
                tb.TinhTrang = dlg.GetValue("TinhTrang");
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnMaint_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maTB = _dgv.CurrentRow.Cells["MaTB"].Value?.ToString() ?? "";
            var tb = JsonDataStore.Data.ThietBis.FirstOrDefault(x => x.MaTB == maTB);
            if (tb != null)
            {
                tb.TinhTrang = "Cần bảo trì";
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maTB = _dgv.CurrentRow.Cells["MaTB"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa thiết bị {maTB}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            JsonDataStore.Data.ThietBis.RemoveAll(x => x.MaTB == maTB);
            JsonDataStore.Save();
            LoadData();
        }
    }
}
