using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcTrainers : UserControl
    {
        public UcTrainers()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Huấn luyện viên (PT)", "Quản lý danh sách PT, chuyên môn, lịch dạy và số học viên phụ trách");

            var txtSearch = Theme.CreateTextBox("Tìm tên PT, SĐT...", 210);
            var cbSpec = Theme.CreateComboBox(["Tất cả chuyên môn", "Gym / Thể hình", "Yoga / Pilates", "Boxing / Kickfit", "Cardio / Giảm cân"], 175);

            var btnAdd = Theme.CreateButton("+ Thêm PT", Theme.Primary, Color.White, 115);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 75);
            var btnSchedule = Theme.CreateButton("Lịch dạy", Theme.Success, Color.White, 90);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [txtSearch, cbSpec],
                [btnAdd, btnEdit, btnSchedule, btnDelete]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaPT", "Mã PT");
            dgv.Columns.Add("HoTen", "Họ và tên");
            dgv.Columns.Add("SDT", "Số điện thoại");
            dgv.Columns.Add("ChuyenMon", "Chuyên môn");
            dgv.Columns.Add("KinhNghiem", "Kinh nghiệm");
            dgv.Columns.Add("HocVien", "Số học viên");
            dgv.Columns.Add("TrangThai", "Trạng thái");

            dgv.Rows.Add("PT01", "Nguyễn Hoàng Nam", "0903112233", "Gym / Thể hình", "5 năm", "12 học viên", "Đang làm việc");
            dgv.Rows.Add("PT02", "Trần Minh Tuấn", "0918445566", "Boxing / Kickfit", "4 năm", "9 học viên", "Đang làm việc");
            dgv.Rows.Add("PT03", "Lê Thảo Vy", "0937778899", "Yoga / Pilates", "6 năm", "15 học viên", "Đang làm việc");
            dgv.Rows.Add("PT04", "Phạm Gia Huy", "0972334455", "Cardio / Giảm cân", "3 năm", "8 học viên", "Đang làm việc");
            dgv.Rows.Add("PT05", "Đoàn Khánh Linh", "0988667788", "Zumba / Fitness", "2 năm", "6 học viên", "Nghỉ phép");

            gridCard.Controls.Add(dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }
    }
}
