using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcInvoices : UserControl
    {
        public UcInvoices()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Hóa đơn & Thanh toán", "Quản lý phiếu thu, hóa đơn đăng ký gói tập, thuê PT và gia hạn");

            var txtSearch = Theme.CreateTextBox("Tìm mã HĐ, tên hội viên...", 190);
            var dtFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 105, Font = Theme.FontBody, Value = new DateTime(2026, 12, 1) };
            var lblTo = new Label { Text = "đến", AutoSize = true, Font = Theme.FontBody, ForeColor = Theme.TextSecondary, Padding = new Padding(0, 6, 0, 0) };
            var dtTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 105, Font = Theme.FontBody };
            var cbMethod = Theme.CreateComboBox(["Tất cả PTTT", "Tiền mặt", "Chuyển khoản", "Thẻ"], 125);

            var btnAdd = Theme.CreateButton("+ Tạo hóa đơn", Theme.Primary, Color.White, 125);
            var btnPrint = Theme.CreateButton("In hóa đơn", Theme.Info, Color.White, 100);
            var btnDetail = Theme.CreateButton("Chi tiết", Theme.SecondaryBtn, Theme.TextPrimary, 85);

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [txtSearch, dtFrom, lblTo, dtTo, cbMethod],
                [btnAdd, btnPrint, btnDetail]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaHD", "Mã HĐ");
            dgv.Columns.Add("HoiVien", "Hội viên");
            dgv.Columns.Add("NoiDung", "Nội dung thanh toán");
            dgv.Columns.Add("TongTien", "Tổng tiền");
            dgv.Columns.Add("PhuongThuc", "Phương thức");
            dgv.Columns.Add("NgayLap", "Ngày lập");
            dgv.Columns.Add("NguoiLap", "Người lập");
            dgv.Columns.Add("TrangThai", "Trạng thái");

            dgv.Rows.Add("HD20261201", "Trần Văn An", "Đăng ký Gói 12 Tháng VIP", "4.500.000 đ", "Chuyển khoản", "01/12/2026", "Nguyễn Ngọc Mai", "Đã thanh toán");
            dgv.Rows.Add("HD20261202", "Lê Hoàng Minh", "Đăng ký Gói PT 1-1 (12 Buổi)", "6.000.000 đ", "Thẻ", "02/12/2026", "Nguyễn Ngọc Mai", "Đã thanh toán");
            dgv.Rows.Add("HD20261203", "Hoàng Thùy Linh", "Gia hạn Gói Yoga & Zumba", "650.000 đ", "Tiền mặt", "04/12/2026", "Trần Quốc Khánh", "Đã thanh toán");
            dgv.Rows.Add("HD20261204", "Phạm Minh Đức", "Gia hạn Gói 3 Tháng", "1.350.000 đ", "Chuyển khoản", "06/12/2026", "Trần Quốc Khánh", "Chờ xác nhận");
            dgv.Rows.Add("HD20261205", "Nguyễn Hoàng Phúc", "Đăng ký Gói 6 Tháng", "2.500.000 đ", "Tiền mặt", "07/12/2026", "Nguyễn Ngọc Mai", "Đã thanh toán");

            gridCard.Controls.Add(dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }
    }
}
