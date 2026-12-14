using System.Data;
using Microsoft.Data.SqlClient;
using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcInvoices : UserControl
    {
        private DataGridView _dgv = null!;
        private TextBox _txtSearch = null!;
        private DateTimePicker _dtFrom = null!;
        private DateTimePicker _dtTo = null!;
        private ComboBox _cbMethod = null!;

        public UcInvoices()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Hóa đơn & Thanh toán", "Quản lý phiếu thu, hóa đơn đăng ký gói tập, thuê PT và gia hạn");

            _txtSearch = Theme.CreateTextBox("Tìm mã HĐ, tên hội viên...", 190);
            _dtFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 105, Font = Theme.FontBody, Value = new DateTime(2026, 1, 1) };
            var lblTo = new Label { Text = "đến", AutoSize = true, Font = Theme.FontBody, ForeColor = Theme.TextSecondary, Padding = new Padding(0, 6, 0, 0) };
            _dtTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 105, Font = Theme.FontBody, Value = DateTime.Today.AddDays(1) };
            _cbMethod = Theme.CreateComboBox(["Tất cả PTTT", "Tiền mặt", "Chuyển khoản", "Thẻ"], 125);

            _txtSearch.TextChanged += (s, e) => LoadData();
            _dtFrom.ValueChanged += (s, e) => LoadData();
            _dtTo.ValueChanged += (s, e) => LoadData();
            _cbMethod.SelectedIndexChanged += (s, e) => LoadData();

            var btnAdd = Theme.CreateButton("+ Tạo hóa đơn", Theme.Primary, Color.White, 125);
            var btnConfirm = Theme.CreateButton("Xác nhận TT", Theme.Success, Color.White, 110);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            btnAdd.Click += BtnAdd_Click;
            btnConfirm.Click += BtnConfirm_Click;
            btnDelete.Click += BtnDelete_Click;

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [_txtSearch, _dtFrom, lblTo, _dtTo, _cbMethod],
                [btnAdd, btnConfirm, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("MaHD", "Mã HĐ");
            _dgv.Columns.Add("HoiVien", "Hội viên");
            _dgv.Columns.Add("NoiDung", "Nội dung thanh toán");
            _dgv.Columns.Add("TongTien", "Tổng tiền");
            _dgv.Columns.Add("PhuongThuc", "Phương thức");
            _dgv.Columns.Add("NgayLap", "Ngày lập");
            _dgv.Columns.Add("NguoiLap", "Người lập");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            gridCard.Controls.Add(_dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }

        private void LoadData()
        {
            string kw = _txtSearch.Text.Trim();
            string method = _cbMethod.SelectedIndex > 0 ? _cbMethod.Text : "";
            var dt = DbHelper.Query(
                @"SELECT hd.MaHD, hv.HoTen, hd.NoiDung, hd.TongTien, hd.PhuongThuc, hd.NgayLap, hd.NguoiLap, hd.TrangThai
                  FROM dbo.HoaDon hd
                  JOIN dbo.HoiVien hv ON hd.MaHV = hv.MaHV
                  WHERE (@kw = '' OR hd.MaHD LIKE @kwLike OR hv.HoTen LIKE @kwLike)
                    AND (@m = '' OR hd.PhuongThuc = @m)
                    AND hd.NgayLap BETWEEN @from AND @to
                  ORDER BY hd.NgayLap DESC, hd.MaHD DESC",
                new SqlParameter("@kw", kw),
                new SqlParameter("@kwLike", $"%{kw}%"),
                new SqlParameter("@m", method),
                new SqlParameter("@from", _dtFrom.Value.Date),
                new SqlParameter("@to", _dtTo.Value.Date));

            _dgv.Rows.Clear();
            foreach (DataRow r in dt.Rows)
            {
                decimal tien = Convert.ToDecimal(r["TongTien"]);
                _dgv.Rows.Add(
                    r["MaHD"], r["HoTen"], r["NoiDung"], $"{tien:N0} đ",
                    r["PhuongThuc"], Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy"),
                    r["NguoiLap"], r["TrangThai"]);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var membersDt = DbHelper.Query("SELECT MaHV FROM dbo.HoiVien ORDER BY MaHV");
            var memberIds = membersDt.Rows.Cast<DataRow>().Select(r => r["MaHV"].ToString()!).ToArray();
            if (memberIds.Length == 0)
            {
                MessageBox.Show("Chưa có hội viên nào trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nextId = "HD" + DateTime.Now.ToString("yyyyMMddHHmm");
            using var dlg = new CrudDialog("Tạo hóa đơn mới", [
                new CrudField { Key = "MaHD", Label = "Mã hóa đơn", Value = nextId, ReadOnly = true },
                new CrudField { Key = "MaHV", Label = "Mã hội viên *", Options = memberIds, Value = memberIds[0] },
                new CrudField { Key = "NoiDung", Label = "Nội dung thanh toán *", Value = "Gia hạn gói tập" },
                new CrudField { Key = "TongTien", Label = "Tổng tiền (VNĐ) *", Value = "500000" },
                new CrudField { Key = "PhuongThuc", Label = "Phương thức", Options = ["Tiền mặt", "Chuyển khoản", "Thẻ"], Value = "Tiền mặt" },
                new CrudField { Key = "TrangThai", Label = "Trạng thái", Options = ["Đã thanh toán", "Chờ xác nhận"], Value = "Đã thanh toán" }
            ]);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            if (!decimal.TryParse(dlg.GetValue("TongTien"), out decimal tien))
            {
                MessageBox.Show("Tổng tiền phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DbHelper.Execute(
                @"INSERT INTO dbo.HoaDon (MaHD, MaHV, NoiDung, TongTien, PhuongThuc, NgayLap, NguoiLap, TrangThai)
                  VALUES (@id, @hv, @nd, @tien, @pt, @ngay, @nl, @tt)",
                new SqlParameter("@id", dlg.GetValue("MaHD")),
                new SqlParameter("@hv", dlg.GetValue("MaHV")),
                new SqlParameter("@nd", dlg.GetValue("NoiDung")),
                new SqlParameter("@tien", tien),
                new SqlParameter("@pt", dlg.GetValue("PhuongThuc")),
                new SqlParameter("@ngay", DateTime.Today),
                new SqlParameter("@nl", SessionContext.HoTen),
                new SqlParameter("@tt", dlg.GetValue("TrangThai")));
            LoadData();
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maHD = _dgv.CurrentRow.Cells["MaHD"].Value?.ToString() ?? "";
            DbHelper.Execute("UPDATE dbo.HoaDon SET TrangThai=N'Đã thanh toán' WHERE MaHD=@id", new SqlParameter("@id", maHD));
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maHD = _dgv.CurrentRow.Cells["MaHD"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa hóa đơn {maHD}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DbHelper.Execute("DELETE FROM dbo.HoaDon WHERE MaHD=@id", new SqlParameter("@id", maHD));
            LoadData();
        }
    }
}
