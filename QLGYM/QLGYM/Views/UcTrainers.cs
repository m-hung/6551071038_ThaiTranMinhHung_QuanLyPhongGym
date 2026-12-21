using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcTrainers : UserControl
    {
        private DataGridView _dgv = null!;
        private TextBox _txtSearch = null!;
        private ComboBox _cbSpec = null!;

        public UcTrainers()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Huấn luyện viên (PT)", "Quản lý danh sách PT, chuyên môn, lịch dạy và số học viên phụ trách");

            _txtSearch = Theme.CreateTextBox("Tìm tên PT, SĐT...", 210);
            _cbSpec = Theme.CreateComboBox(["Tất cả chuyên môn", "Gym / Thể hình", "Yoga / Pilates", "Boxing / Kickfit", "Cardio / Giảm cân", "Zumba / Fitness"], 175);
            _txtSearch.TextChanged += (s, e) => LoadData();
            _cbSpec.SelectedIndexChanged += (s, e) => LoadData();

            var btnAdd = Theme.CreateButton("+ Thêm PT", Theme.Primary, Color.White, 115);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 75);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            var toolbarCard = Theme.CreateResponsiveToolbar([_txtSearch, _cbSpec], [btnAdd, btnEdit, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("MaPT", "Mã PT");
            _dgv.Columns.Add("HoTen", "Họ và tên");
            _dgv.Columns.Add("SDT", "Số điện thoại");
            _dgv.Columns.Add("ChuyenMon", "Chuyên môn");
            _dgv.Columns.Add("KinhNghiem", "Kinh nghiệm");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }

        private void LoadData()
        {
            string kw = _txtSearch.Text.Trim();
            string spec = _cbSpec.SelectedIndex > 0 ? _cbSpec.Text : "";
            var list = JsonDataStore.Data.HuanLuyenViens
                .Where(p => (string.IsNullOrEmpty(kw) || p.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase) || p.SDT.Contains(kw, StringComparison.OrdinalIgnoreCase) || p.MaPT.Contains(kw, StringComparison.OrdinalIgnoreCase))
                         && (string.IsNullOrEmpty(spec) || p.ChuyenMon == spec))
                .OrderBy(p => p.MaPT);

            _dgv.Rows.Clear();
            foreach (var r in list)
                _dgv.Rows.Add(r.MaPT, r.HoTen, r.SDT, r.ChuyenMon, r.KinhNghiem, r.TrangThai);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string nextId = JsonDataStore.NextCode(JsonDataStore.Data.HuanLuyenViens.Select(x => x.MaPT), "PT", 2);
            using var dlg = new CrudDialog("Thêm Huấn luyện viên (PT)", [
                new CrudField { Key = "MaPT", Label = "Mã PT", Value = nextId, ReadOnly = true },
                new CrudField { Key = "HoTen", Label = "Họ và tên *" },
                new CrudField { Key = "SDT", Label = "Số điện thoại *" },
                new CrudField { Key = "ChuyenMon", Label = "Chuyên môn", Options = ["Gym / Thể hình", "Yoga / Pilates", "Boxing / Kickfit", "Cardio / Giảm cân", "Zumba / Fitness"], Value = "Gym / Thể hình" },
                new CrudField { Key = "KinhNghiem", Label = "Kinh nghiệm", Value = "2 năm" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đang làm việc", "Nghỉ phép"], Value = "Đang làm việc" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            JsonDataStore.Data.HuanLuyenViens.Add(new HuanLuyenVien
            {
                MaPT = dlg.GetValue("MaPT"),
                HoTen = dlg.GetValue("HoTen"),
                SDT = dlg.GetValue("SDT"),
                ChuyenMon = dlg.GetValue("ChuyenMon"),
                KinhNghiem = dlg.GetValue("KinhNghiem"),
                SoHocVien = 0,
                TrangThai = dlg.GetValue("TrangThai")
            });
            JsonDataStore.Save();
            LoadData();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maPT = _dgv.CurrentRow.Cells["MaPT"].Value?.ToString() ?? "";
            using var dlg = new CrudDialog("Cập nhật Huấn luyện viên", [
                new CrudField { Key = "MaPT", Label = "Mã PT", Value = maPT, ReadOnly = true },
                new CrudField { Key = "HoTen", Label = "Họ và tên *", Value = _dgv.CurrentRow.Cells["HoTen"].Value?.ToString() ?? "" },
                new CrudField { Key = "SDT", Label = "Số điện thoại *", Value = _dgv.CurrentRow.Cells["SDT"].Value?.ToString() ?? "" },
                new CrudField { Key = "ChuyenMon", Label = "Chuyên môn", Options = ["Gym / Thể hình", "Yoga / Pilates", "Boxing / Kickfit", "Cardio / Giảm cân", "Zumba / Fitness"], Value = _dgv.CurrentRow.Cells["ChuyenMon"].Value?.ToString() ?? "" },
                new CrudField { Key = "KinhNghiem", Label = "Kinh nghiệm", Value = _dgv.CurrentRow.Cells["KinhNghiem"].Value?.ToString() ?? "" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đang làm việc", "Nghỉ phép"], Value = _dgv.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "Đang làm việc" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            var pt = JsonDataStore.Data.HuanLuyenViens.FirstOrDefault(x => x.MaPT == maPT);
            if (pt != null)
            {
                pt.HoTen = dlg.GetValue("HoTen");
                pt.SDT = dlg.GetValue("SDT");
                pt.ChuyenMon = dlg.GetValue("ChuyenMon");
                pt.KinhNghiem = dlg.GetValue("KinhNghiem");
                pt.TrangThai = dlg.GetValue("TrangThai");
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maPT = _dgv.CurrentRow.Cells["MaPT"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa PT {maPT}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            JsonDataStore.Data.HuanLuyenViens.RemoveAll(x => x.MaPT == maPT);
            JsonDataStore.Save();
            LoadData();
        }
    }
}
