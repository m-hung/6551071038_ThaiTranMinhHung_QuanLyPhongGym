using Microsoft.Data.SqlClient;
using QLGYM.Data;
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
            Size = new Size(880, 520);
            MinimumSize = new Size(800, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            InitializeUi();
        }

        private void InitializeUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            // Left Brand Panel
            var leftPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.SidebarBg,
                Padding = new Padding(32, 36, 28, 28)
            };

            var lblVer = new Label
            {
                Text = "Phiên bản giao diện UI 1.0",
                Font = Theme.FontSmall,
                ForeColor = Theme.SidebarMuted,
                Dock = DockStyle.Bottom,
                Height = 24
            };

            var lblDesc = new Label
            {
                Text = "Hệ thống quản lý phòng tập chuyên nghiệp dành cho Quản trị viên.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.SidebarText,
                Dock = DockStyle.Top,
                Height = 72
            };

            var lblBrand = new Label
            {
                Text = "IRONFIT GYM",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(0, 0, 0, 8)
            };

            var topSpacer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76
            };

            leftPanel.Controls.Add(lblDesc);
            leftPanel.Controls.Add(lblBrand);
            leftPanel.Controls.Add(topSpacer);
            leftPanel.Controls.Add(lblVer);

            // Right Login Form Panel
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(44, 40, 44, 32)
            };

            var stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            var lblTitle = new Label
            {
                Text = "Đăng nhập Admin",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            var lblSub = new Label
            {
                Text = "Vui lòng nhập thông tin tài khoản quản trị",
                Font = Theme.FontSubtitle,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 26)
            };

            var lblUser = new Label
            {
                Text = "Tên đăng nhập",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            var txtUser = new TextBox
            {
                Text = "admin",
                PlaceholderText = "Nhập tên đăng nhập...",
                Font = new Font("Segoe UI", 10.5F),
                Width = 380,
                Margin = new Padding(0, 0, 0, 16)
            };

            var lblPass = new Label
            {
                Text = "Mật khẩu",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            var txtPass = new TextBox
            {
                Text = "123456",
                PlaceholderText = "Nhập mật khẩu...",
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 10.5F),
                Width = 380,
                Margin = new Padding(0, 0, 0, 12)
            };

            var optionsRow = new Panel
            {
                Width = 380,
                Height = 28,
                Margin = new Padding(0, 0, 0, 22)
            };

            var chkRemember = new CheckBox
            {
                Text = "Ghi nhớ đăng nhập",
                Checked = true,
                Font = Theme.FontBody,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Dock = DockStyle.Left
            };

            var chkShowPass = new CheckBox
            {
                Text = "Hiện mật khẩu",
                Checked = false,
                Font = Theme.FontBody,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Dock = DockStyle.Right
            };
            chkShowPass.CheckedChanged += (s, e) =>
            {
                txtPass.UseSystemPasswordChar = !chkShowPass.Checked;
            };

            optionsRow.Controls.Add(chkRemember);
            optionsRow.Controls.Add(chkShowPass);

            var btnLogin = Theme.CreateButton("ĐĂNG NHẬP", Theme.Primary, Color.White, 380, 44);
            btnLogin.Margin = new Padding(0);
            btnLogin.Click += (s, e) =>
            {
                string user = txtUser.Text.Trim();
                string pass = txtPass.Text;
                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string hash = DbHelper.HashPassword(pass);
                    var dt = DbHelper.Query(
                        "SELECT MaNV, HoTen, Username, VaiTro, TrangThai FROM dbo.TaiKhoan WHERE Username = @u AND PasswordHash = @p",
                        new SqlParameter("@u", user),
                        new SqlParameter("@p", hash));

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var row = dt.Rows[0];
                    if (row["TrangThai"].ToString() != "Đang hoạt động")
                    {
                        MessageBox.Show("Tài khoản này đang bị tạm khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SessionContext.MaNV = row["MaNV"].ToString() ?? "";
                    SessionContext.HoTen = row["HoTen"].ToString() ?? "";
                    SessionContext.Username = row["Username"].ToString() ?? "";
                    SessionContext.VaiTro = row["VaiTro"].ToString() ?? "";

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể kết nối CSDL: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            AcceptButton = btnLogin;

            stack.Controls.AddRange([lblTitle, lblSub, lblUser, txtUser, lblPass, txtPass, optionsRow, btnLogin]);
            rightPanel.Controls.Add(stack);

            layout.Controls.Add(leftPanel, 0, 0);
            layout.Controls.Add(rightPanel, 1, 0);
            Controls.Add(layout);
        }
    }
}
