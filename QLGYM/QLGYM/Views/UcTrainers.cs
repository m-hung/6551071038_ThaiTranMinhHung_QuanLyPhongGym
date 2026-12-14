using System.Data;
using Microsoft.Data.SqlClient;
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
            _dgv.Columns.Add("HocVien", "Số học viên");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }

        private void LoadData()
        {
            string kw = _txtSearch.Text.Trim();
            string spec = _cbSpec.SelectedIndex > 0 ? _cbSpec.Text : "";
            var dt = DbHelper.Query(
                @"SELECT MaPT, HoTen, SDT, ChuyenMon, KinhNghiem, SoHocVien, TrangThai FROM dbo.HuanLuyenVien
                  WHERE (@kw = '' OR HoTen LIKE @kwLike OR SDT LIKE @kwLike OR MaPT LIKE @kwLike)
                    AND (@sp = '' OR ChuyenMon = @sp)
                  ORDER BY MaPT",
                new SqlParameter("@kw", kw),
                new SqlParameter("@kwLike", $"%{kw}%"),
                new SqlParameter("@sp", spec));

            _dgv.Rows.Clear();
            foreach (DataRow r in dt.Rows)
                _dgv.Rows.Add(r["MaPT"], r["HoTen"], r["SDT"], r["ChuyenMon"], r["KinhNghiem"], r["SoHocVien"], r["TrangThai"]);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string nextId = DbHelper.NextCode("dbo.HuanLuyenVien", "MaPT", "PT", 2);
            using var dlg = new CrudDialog("Thêm Huấn luyện viên (PT)", [
                new CrudField { Key = "MaPT", Label = "Mã PT", Value = nextId, ReadOnly = true },
                new CrudField { Key = "HoTen", Label = "Họ và tên *" },
                new CrudField { Key = "SDT", Label = "Số điện thoại *" },
                new CrudField { Key = "ChuyenMon", Label = "Chuyên môn", Options = ["Gym / Thể hình", "Yoga / Pilates", "Boxing / Kickfit", "Cardio / Giảm cân", "Zumba / Fitness"], Value = "Gym / Thể hình" },
                new CrudField { Key = "KinhNghiem", Label = "Kinh nghiệm", Value = "2 năm" },
                new CrudField { Key = "SoHocVien", Label = "Số học viên", Value = "0" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đang làm việc", "Nghỉ phép"], Value = "Đang làm việc" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;
            int.TryParse(dlg.GetValue("SoHocVien"), out int hv);

            DbHelper.Execute(
                "INSERT INTO dbo.HuanLuyenVien (MaPT, HoTen, SDT, ChuyenMon, KinhNghiem, SoHocVien, TrangThai) VALUES (@id, @ten, @sdt, @cm, @kn, @hv, @st)",
                new SqlParameter("@id", dlg.GetValue("MaPT")),
                new SqlParameter("@ten", dlg.GetValue("HoTen")),
                new SqlParameter("@sdt", dlg.GetValue("SDT")),
                new SqlParameter("@cm", dlg.GetValue("ChuyenMon")),
                new SqlParameter("@kn", dlg.GetValue("KinhNghiem")),
                new SqlParameter("@hv", hv),
                new SqlParameter("@st", dlg.GetValue("TrangThai")));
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
                new CrudField { Key = "SoHocVien", Label = "Số học viên", Value = _dgv.CurrentRow.Cells["HocVien"].Value?.ToString() ?? "0" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đang làm việc", "Nghỉ phép"], Value = _dgv.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "Đang làm việc" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;
            int.TryParse(dlg.GetValue("SoHocVien"), out int hv);

            DbHelper.Execute(
                "UPDATE dbo.HuanLuyenVien SET HoTen=@ten, SDT=@sdt, ChuyenMon=@cm, KinhNghiem=@kn, SoHocVien=@hv, TrangThai=@st WHERE MaPT=@id",
                new SqlParameter("@id", maPT),
                new SqlParameter("@ten", dlg.GetValue("HoTen")),
                new SqlParameter("@sdt", dlg.GetValue("SDT")),
                new SqlParameter("@cm", dlg.GetValue("ChuyenMon")),
                new SqlParameter("@kn", dlg.GetValue("KinhNghiem")),
                new SqlParameter("@hv", hv),
                new SqlParameter("@st", dlg.GetValue("TrangThai")));
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maPT = _dgv.CurrentRow.Cells["MaPT"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa PT {maPT}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DbHelper.Execute("DELETE FROM dbo.HuanLuyenVien WHERE MaPT=@id", new SqlParameter("@id", maPT));
            LoadData();
        }
    }
}
