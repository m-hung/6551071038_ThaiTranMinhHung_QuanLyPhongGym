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
            var db = JsonDataStore.Data;
            string kw = _txtSearch.Text.Trim();
            string method = _cbMethod.SelectedIndex > 0 ? _cbMethod.Text : "";
            var from = _dtFrom.Value.Date;
            var to = _dtTo.Value.Date;

            var list = db.HoaDons
                .Where(hd =>
                {
                    string tenHV = db.HoiViens.FirstOrDefault(h => h.MaHV == hd.MaHV)?.HoTen ?? "";
                    bool matchKw = string.IsNullOrEmpty(kw)
                        || hd.MaHD.Contains(kw, StringComparison.OrdinalIgnoreCase)
                        || tenHV.Contains(kw, StringComparison.OrdinalIgnoreCase);
                    bool matchM = string.IsNullOrEmpty(method) || hd.PhuongThuc == method;
                    bool matchDate = hd.NgayLap.Date >= from && hd.NgayLap.Date <= to;
                    return matchKw && matchM && matchDate;
                })
                .OrderByDescending(hd => hd.NgayLap)
                .ThenByDescending(hd => hd.MaHD);

            _dgv.Rows.Clear();
            foreach (var r in list)
            {
                string tenHV = db.HoiViens.FirstOrDefault(h => h.MaHV == r.MaHV)?.HoTen ?? "";
                _dgv.Rows.Add(
                    r.MaHD, tenHV, r.NoiDung, $"{r.TongTien:N0} đ",
                    r.PhuongThuc, r.NgayLap.ToString("dd/MM/yyyy"),
                    r.NguoiLap, r.TrangThai);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var memberIds = JsonDataStore.Data.HoiViens.OrderBy(h => h.MaHV).Select(h => h.MaHV).ToArray();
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

            JsonDataStore.Data.HoaDons.Add(new HoaDon
            {
                MaHD = dlg.GetValue("MaHD"),
                MaHV = dlg.GetValue("MaHV"),
                NoiDung = dlg.GetValue("NoiDung"),
                TongTien = tien,
                PhuongThuc = dlg.GetValue("PhuongThuc"),
                NgayLap = DateTime.Today,
                NguoiLap = SessionContext.HoTen,
                TrangThai = dlg.GetValue("TrangThai")
            });
            JsonDataStore.Save();
            LoadData();
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maHD = _dgv.CurrentRow.Cells["MaHD"].Value?.ToString() ?? "";
            var hd = JsonDataStore.Data.HoaDons.FirstOrDefault(x => x.MaHD == maHD);
            if (hd != null)
            {
                hd.TrangThai = "Đã thanh toán";
                JsonDataStore.Save();
            }
            LoadData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            string maHD = _dgv.CurrentRow.Cells["MaHD"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa hóa đơn {maHD}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            JsonDataStore.Data.HoaDons.RemoveAll(x => x.MaHD == maHD);
            JsonDataStore.Save();
            LoadData();
        }
    }
}
