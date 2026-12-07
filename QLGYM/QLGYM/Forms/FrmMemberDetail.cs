using QLGYM.UI;

namespace QLGYM.Forms
{
    public class FrmMemberDetail : Form
    {
        public FrmMemberDetail(string title = "Thông tin Hội viên")
        {
            Text = title;
            Icon = NavIcons.CreateAppIcon();
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(560, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            InitializeUi(title);
        }

        private void InitializeUi(string title)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Theme.SidebarBg,
                Padding = new Padding(20, 14, 20, 14)
            };
            var lblHeader = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            header.Controls.Add(lblHeader);

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24)
            };

            AddField(body, "Mã hội viên", new TextBox { Text = "HV009", ReadOnly = true, BackColor = Theme.CanvasBg }, 24, 16, 230);
            AddField(body, "Họ và tên", new TextBox { PlaceholderText = "Nhập họ tên hội viên..." }, 280, 16, 236);

            AddField(body, "Số điện thoại", new TextBox { PlaceholderText = "09xx xxx xxx" }, 24, 84, 230);
            AddField(body, "Giới tính", Theme.CreateComboBox(["Nam", "Nữ", "Khác"], 236), 280, 84, 236);

            AddField(body, "Email", new TextBox { PlaceholderText = "example@gmail.com" }, 24, 152, 230);
            AddField(body, "Ngày sinh", new DateTimePicker { Format = DateTimePickerFormat.Short }, 280, 152, 236);

            AddField(body, "Gói tập đăng ký", Theme.CreateComboBox(["Gói 1 Tháng", "Gói 3 Tháng", "Gói 6 Tháng", "Gói 12 Tháng VIP", "Gói PT 1-1"], 230), 24, 220, 230);
            AddField(body, "Huấn luyện viên (PT)", Theme.CreateComboBox(["Không thuê PT", "Nguyễn Hoàng Nam", "Trần Minh Tuấn", "Lê Thảo Vy"], 236), 280, 220, 236);

            AddField(body, "Ngày bắt đầu", new DateTimePicker { Format = DateTimePickerFormat.Short }, 24, 288, 230);
            AddField(body, "Trạng thái", Theme.CreateComboBox(["Đang hoạt động", "Sắp hết hạn", "Tạm bảo lưu"], 236), 280, 288, 236);

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Theme.CanvasBg,
                Padding = new Padding(24, 14, 24, 14)
            };

            var btnSave = Theme.CreateButton("Lưu thông tin", Theme.Primary, Color.White, 130, 36);
            btnSave.Location = new Point(386, 14);
            btnSave.Click += (s, e) => Close();

            var btnCancel = Theme.CreateButton("Hủy bỏ", Theme.SecondaryBtn, Theme.TextPrimary, 100, 36);
            btnCancel.Location = new Point(276, 14);
            btnCancel.Click += (s, e) => Close();

            footer.Controls.AddRange([btnCancel, btnSave]);
            Controls.AddRange([body, footer, header]);
        }

        private static void AddField(Panel parent, string labelText, Control input, int x, int y, int width)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(x, y)
            };
            input.Font = Theme.FontBody;
            input.Location = new Point(x, y + 24);
            input.Width = width;
            parent.Controls.Add(lbl);
            parent.Controls.Add(input);
        }
    }
}
