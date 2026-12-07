using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcEquipment : UserControl
    {
        public UcEquipment()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Thiết bị & Cơ sở vật chất", "Theo dõi tình trạng máy móc, lịch bảo trì định kỳ và khu vực lắp đặt");

            var txtSearch = Theme.CreateTextBox("Tìm mã TB, tên thiết bị...", 200);
            var cbArea = Theme.CreateComboBox(["Tất cả khu vực", "Khu Cardio", "Khu Tạ tự do", "Khu Máy khối", "Phòng Yoga"], 145);
            var cbState = Theme.CreateComboBox(["Tất cả tình trạng", "Hoạt động tốt", "Cần bảo trì", "Đang hư hỏng"], 145);

            var btnAdd = Theme.CreateButton("+ Thêm thiết bị", Theme.Primary, Color.White, 128);
            var btnMaint = Theme.CreateButton("Báo bảo trì", Theme.Warning, Color.White, 105);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [txtSearch, cbArea, cbState],
                [btnAdd, btnMaint, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaTB", "Mã TB");
            dgv.Columns.Add("TenTB", "Tên thiết bị");
            dgv.Columns.Add("Loai", "Loại thiết bị");
            dgv.Columns.Add("KhuVuc", "Khu vực");
            dgv.Columns.Add("NgayNhap", "Ngày nhập");
            dgv.Columns.Add("HanBaoTri", "Bảo trì kế tiếp");
            dgv.Columns.Add("TinhTrang", "Tình trạng");

            dgv.Rows.Add("TB01", "Máy chạy bộ Technogym Run", "Cardio", "Khu Cardio", "10/01/2025", "10/01/2027", "Hoạt động tốt");
            dgv.Rows.Add("TB02", "Máy chạy bộ Impulse PT300", "Cardio", "Khu Cardio", "15/03/2025", "15/12/2026", "Cần bảo trì");
            dgv.Rows.Add("TB03", "Giàn tạ đa năng Cable Crossover", "Máy khối", "Khu Máy khối", "20/05/2025", "20/12/2026", "Cần bảo trì");
            dgv.Rows.Add("TB04", "Bộ tạ đơn Dumbbell 2kg - 40kg", "Tạ tự do", "Khu Tạ tự do", "01/02/2025", "01/06/2027", "Hoạt động tốt");
            dgv.Rows.Add("TB05", "Xe đạp tập Spinning Bike X5", "Cardio", "Khu Cardio", "12/06/2025", "12/12/2026", "Đang hư hỏng");
            dgv.Rows.Add("TB06", "Khung gánh tạ Squat Rack", "Tạ tự do", "Khu Tạ tự do", "05/04/2025", "05/04/2027", "Hoạt động tốt");

            gridCard.Controls.Add(dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }
    }
}
