using QLGYM.UI;

namespace QLGYM.Forms
{
    public class FrmLogin : Form
    {
        public FrmLogin()
        {
            Text = "Đăng nhập - Hệ thống Quản lý Phòng Gym";
            Icon = NavIcons.CreateAppIcon();
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(820, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            InitializeUi();
        }

        private void InitializeUi()
        {
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 340,
                BackColor = Theme.SidebarBg,
                Padding = new Padding(32)
            };

            var lblBrand = new Label
            {
                Text = "IRONFIT GYM",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                AutoSize = true,
                Location = new Point(32, 110)
            };

            var lblDesc = new Label
            {
                Text = "Hệ thống quản lý phòng tập\nchuyên nghiệp dành cho Quản trị viên.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.SidebarText,
                AutoSize = true,
                Location = new Point(32, 160)
            };

            var lblVer = new Label
            {
                Text = "Phiên bản giao diện UI 1.0",
                Font = Theme.FontSmall,
                ForeColor = Theme.SidebarMuted,
                AutoSize = true,
                Location = new Point(32, 390)
            };

            leftPanel.Controls.AddRange([lblBrand, lblDesc, lblVer]);

            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(48)
            };

            var lblTitle = new Label
            {
                Text = "Đăng nhập Admin",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(48, 56)
            };

            var lblSub = new Label
            {
                Text = "Vui lòng nhập thông tin tài khoản quản trị",
                Font = Theme.FontSubtitle,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(48, 94)
            };

            var lblUser = new Label
            {
                Text = "Tên đăng nhập",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(48, 145)
            };

            var txtUser = new TextBox
            {
                Text = "admin",
                PlaceholderText = "Nhập tên đăng nhập...",
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(48, 170),
                Size = new Size(360, 32)
            };

            var lblPass = new Label
            {
                Text = "Mật khẩu",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(48, 220)
            };

            var txtPass = new TextBox
            {
                Text = "123456",
                PlaceholderText = "Nhập mật khẩu...",
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(48, 245),
                Size = new Size(360, 32)
            };

            var chkRemember = new CheckBox
            {
                Text = "Ghi nhớ đăng nhập",
                Checked = true,
                Font = Theme.FontBody,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(48, 290)
            };

            var btnLogin = Theme.CreateButton("ĐĂNG NHẬP", Theme.Primary, Color.White, 360, 42);
            btnLogin.Location = new Point(48, 335);
            btnLogin.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            rightPanel.Controls.AddRange([lblTitle, lblSub, lblUser, txtUser, lblPass, txtPass, chkRemember, btnLogin]);

            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
        }
    }
}
