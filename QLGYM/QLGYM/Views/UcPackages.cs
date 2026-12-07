using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcPackages : UserControl
    {
        public UcPackages()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Gói tập", "Thiết lập danh mục gói tập, thời hạn, giá niêm yết và quyền lợi đi kèm");

            var txtSearch = Theme.CreateTextBox("Tìm tên gói tập...", 220);
            var cbStatus = Theme.CreateComboBox(["Tất cả trạng thái", "Đang mở bán", "Ngừng kinh doanh"], 165);

            var btnAdd = Theme.CreateButton("+ Thêm gói tập", Theme.Primary, Color.White, 130);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 80);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 80);

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [txtSearch, cbStatus],
                [btnAdd, btnEdit, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaGoi", "Mã gói");
            dgv.Columns.Add("TenGoi", "Tên gói tập");
            dgv.Columns.Add("ThoiHan", "Thời hạn");
            dgv.Columns.Add("Gia", "Giá niêm yết");
            dgv.Columns.Add("QuyenLoi", "Quyền lợi / Mô tả");
            dgv.Columns.Add("TrangThai", "Trạng thái");

            dgv.Rows.Add("GT01", "Gói 1 Tháng Cơ bản", "30 ngày", "500.000 đ", "Tập tự do tất cả khung giờ, tủ đồ cá nhân", "Đang mở bán");
            dgv.Rows.Add("GT02", "Gói 3 Tháng Tiết kiệm", "90 ngày", "1.350.000 đ", "Tập tự do + 1 buổi đo InBody miễn phí", "Đang mở bán");
            dgv.Rows.Add("GT03", "Gói 6 Tháng Nâng cao", "180 ngày", "2.500.000 đ", "Tập tự do + Xông hơi + 2 buổi PT hướng dẫn", "Đang mở bán");
            dgv.Rows.Add("GT04", "Gói 12 Tháng VIP", "365 ngày", "4.500.000 đ", "Full dịch vụ + Khăn tắm + Bảo lưu tối đa 30 ngày", "Đang mở bán");
            dgv.Rows.Add("GT05", "Gói PT 1-1 (12 Buổi)", "60 ngày", "6.000.000 đ", "Huấn luyện viên kèm riêng, giáo án & dinh dưỡng", "Đang mở bán");
            dgv.Rows.Add("GT06", "Gói Yoga & Zumba", "30 ngày", "650.000 đ", "Tham gia không giới hạn các lớp Yoga & Zumba", "Đang mở bán");
            dgv.Rows.Add("GT07", "Gói Sinh viên (Cũ)", "30 ngày", "350.000 đ", "Tập khung giờ 08:00 - 15:00", "Ngừng kinh doanh");

            gridCard.Controls.Add(dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }
    }
}
