using QLGYM.Forms;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcMembers : UserControl
    {
        public UcMembers()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Quản lý Hội viên", "Danh sách hội viên đăng ký, theo dõi gói tập và tình trạng thẻ");

            var txtSearch = Theme.CreateTextBox("Tìm theo mã, tên, SĐT...", 210);
            var cbStatus = Theme.CreateComboBox(["Tất cả trạng thái", "Đang tập", "Sắp hết hạn", "Đã hết hạn"], 150);
            var cbPkg = Theme.CreateComboBox(["Tất cả gói tập", "Gói 1 Tháng", "Gói 3 Tháng", "Gói 6 Tháng", "Gói 12 Tháng VIP", "Gói PT 1-1"], 160);

            var btnAdd = Theme.CreateButton("+ Thêm hội viên", Theme.Primary, Color.White, 132);
            var btnEdit = Theme.CreateButton("Sửa", Theme.Info, Color.White, 75);
            var btnRenew = Theme.CreateButton("Gia hạn", Theme.Success, Color.White, 85);
            var btnDelete = Theme.CreateButton("Xóa", Theme.Danger, Color.White, 75);

            btnAdd.Click += (s, e) =>
            {
                using var frm = new FrmMemberDetail("Thêm hội viên mới");
                frm.ShowDialog(FindForm());
            };
            btnEdit.Click += (s, e) =>
            {
                using var frm = new FrmMemberDetail("Cập nhật thông tin hội viên");
                frm.ShowDialog(FindForm());
            };

            var toolbarCard = Theme.CreateResponsiveToolbar(
                [txtSearch, cbStatus, cbPkg],
                [btnAdd, btnEdit, btnRenew, btnDelete]);

            // Grid Card
            var gridCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("MaHV", "Mã HV");
            dgv.Columns.Add("HoTen", "Họ và tên");
            dgv.Columns.Add("GioiTinh", "Giới tính");
            dgv.Columns.Add("SDT", "Số điện thoại");
            dgv.Columns.Add("GoiTap", "Gói tập hiện tại");
            dgv.Columns.Add("NgayBD", "Ngày bắt đầu");
            dgv.Columns.Add("NgayHH", "Ngày hết hạn");
            dgv.Columns.Add("TrangThai", "Trạng thái");

            dgv.Rows.Add("HV001", "Trần Văn An", "Nam", "0901234567", "Gói 12 Tháng VIP", "01/03/2026", "01/03/2027", "Đang tập");
            dgv.Rows.Add("HV002", "Nguyễn Thị Bích", "Nữ", "0912345678", "Gói 6 Tháng", "15/07/2026", "15/01/2027", "Đang tập");
            dgv.Rows.Add("HV003", "Lê Hoàng Minh", "Nam", "0987654321", "Gói PT 1-1", "10/10/2026", "10/01/2027", "Đang tập");
            dgv.Rows.Add("HV004", "Phạm Minh Đức", "Nam", "0934567890", "Gói 3 Tháng", "09/09/2026", "09/12/2026", "Sắp hết hạn");
            dgv.Rows.Add("HV005", "Hoàng Thùy Linh", "Nữ", "0978123456", "Gói Yoga & Zumba", "01/11/2026", "01/02/2027", "Đang tập");
            dgv.Rows.Add("HV006", "Đỗ Quốc Việt", "Nam", "0945678123", "Gói 1 Tháng", "01/11/2026", "01/12/2026", "Đã hết hạn");
            dgv.Rows.Add("HV007", "Vũ Ngọc Ánh", "Nữ", "0965432189", "Gói 6 Tháng", "20/08/2026", "20/02/2027", "Đang tập");
            dgv.Rows.Add("HV008", "Nguyễn Hoàng Phúc", "Nam", "0923456781", "Gói 6 Tháng", "05/09/2026", "05/03/2027", "Đang tập");

            gridCard.Controls.Add(dgv);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(toolbarCard);
            Controls.Add(header);
        }
    }
}
