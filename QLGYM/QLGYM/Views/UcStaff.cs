using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcStaff : UserControl
    {
        public UcStaff()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Nhân viên & Tài khoản", "Phân quyền tài khoản đăng nhập, quản lý ca làm việc của nhân viên");

            var txtSearch = Theme.CreateTextBox("Tìm mã NV, họ tên, username...", 215);
            var cbRole = Theme.CreateComboBox(["Tất cả vai trò", "Admin", "Lễ tân", "Kế toán", "Bảo vệ"], 155);

            var btnAdd = Theme.CreateButton("+ Thêm nhân viên", Theme.Primary, Color.White, 138);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 75);
            var btnReset = Theme.CreateButton("Đổi mật khẩu", Theme.Warning, Color.White, 112);
            var btnLock = Theme.CreateButton("Khóa TK", Theme.Danger, Color.White, 82);

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [txtSearch, cbRole],
                [btnAdd, btnEdit, btnReset, btnLock]);

            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaNV", "Mã NV");
            dgv.Columns.Add("HoTen", "Họ và tên");
            dgv.Columns.Add("Username", "Tên đăng nhập");
            dgv.Columns.Add("VaiTro", "Vai trò");
            dgv.Columns.Add("SDT", "Số điện thoại");
            dgv.Columns.Add("CaLam", "Ca làm việc");
            dgv.Columns.Add("TrangThai", "Trạng thái");

            dgv.Rows.Add("NV01", "Thái Trần Minh Hùng", "admin", "Admin", "0909000111", "Toàn thời gian", "Đang hoạt động");
            dgv.Rows.Add("NV02", "Nguyễn Ngọc Mai", "letan_mai", "Lễ tân", "0912000222", "Ca sáng (06:00 - 14:00)", "Đang hoạt động");
            dgv.Rows.Add("NV03", "Trần Quốc Khánh", "letan_khanh", "Lễ tân", "0934000333", "Ca chiều (14:00 - 22:00)", "Đang hoạt động");
            dgv.Rows.Add("NV04", "Lê Thu Hà", "ketoan_ha", "Kế toán", "0988000444", "Hành chính", "Đang hoạt động");
            dgv.Rows.Add("NV05", "Phạm Văn Hùng", "baove_hung", "Bảo vệ", "0977000555", "Ca tối", "Tạm khóa");

            gridCard.Controls.Add(dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
            Controls.AddRange([gridCard, spacer, toolbarCard, header]);
        }
    }
}
