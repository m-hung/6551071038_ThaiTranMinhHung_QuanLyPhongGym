using Microsoft.Data.SqlClient;
using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcSettings : UserControl
    {
        public UcSettings()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Tài khoản", "Đổi mật khẩu Admin và thêm tài khoản mới vào hệ thống");

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            // Left Card: Đổi mật khẩu Admin
            var passCard = Theme.CreateCard(DockStyle.Fill, new Padding(24));
            passCard.Margin = new Padding(0, 0, 12, 0);
            passCard.AutoScroll = true;

            var lblPassTitle = new Label
            {
                Text = $"Đổi mật khẩu ({SessionContext.Username})",
                Font = Theme.FontSection,
                ForeColor = Theme.Primary,
                AutoSize = true,
                Location = new Point(24, 22)
            };

            var txtOldPass = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Nhập mật khẩu hiện tại..." };
            var txtNewPass = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Nhập mật khẩu mới..." };
            var txtConfirmPass = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Nhập lại mật khẩu mới..." };

            AddField(passCard, "Mật khẩu hiện tại *", txtOldPass, 24, 64, 340);
            AddField(passCard, "Mật khẩu mới *", txtNewPass, 24, 134, 340);
            AddField(passCard, "Xác nhận mật khẩu mới *", txtConfirmPass, 24, 204, 340);

            var btnChangePass = Theme.CreateButton("Cập nhật mật khẩu", Theme.Primary, Color.White, 170, 38);
            btnChangePass.Location = new Point(24, 284);
            btnChangePass.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtOldPass.Text) || string.IsNullOrEmpty(txtNewPass.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtNewPass.Text != txtConfirmPass.Text)
                {
                    MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string oldHash = DbHelper.HashPassword(txtOldPass.Text);
                var count = Convert.ToInt32(DbHelper.Scalar(
                    "SELECT COUNT(*) FROM dbo.TaiKhoan WHERE Username=@u AND PasswordHash=@p",
                    new SqlParameter("@u", SessionContext.Username),
                    new SqlParameter("@p", oldHash)) ?? 0);

                if (count == 0)
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DbHelper.Execute(
                    "UPDATE dbo.TaiKhoan SET PasswordHash=@np WHERE Username=@u",
                    new SqlParameter("@np", DbHelper.HashPassword(txtNewPass.Text)),
                    new SqlParameter("@u", SessionContext.Username));

                txtOldPass.Clear();
                txtNewPass.Clear();
                txtConfirmPass.Clear();
                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            passCard.Controls.AddRange([lblPassTitle, btnChangePass]);

            // Right Card: Thêm tài khoản mới
            var addCard = Theme.CreateCard(DockStyle.Fill, new Padding(24));
            addCard.AutoScroll = true;

            var lblAddTitle = new Label
            {
                Text = "Thêm tài khoản mới",
                Font = Theme.FontSection,
                ForeColor = Theme.Info,
                AutoSize = true,
                Location = new Point(24, 22)
            };

            var txtHoTen = new TextBox { PlaceholderText = "Nhập họ và tên..." };
            var txtUsername = new TextBox { PlaceholderText = "Nhập tên đăng nhập..." };
            var txtPassword = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Nhập mật khẩu..." };
            var cbVaiTro = Theme.CreateComboBox(["Admin", "Lễ tân", "Kế toán", "Bảo vệ"], 340);
            var txtSDT = new TextBox { PlaceholderText = "09xx xxx xxx" };

            AddField(addCard, "Họ và tên *", txtHoTen, 24, 64, 340);
            AddField(addCard, "Tên đăng nhập *", txtUsername, 24, 134, 340);
            AddField(addCard, "Mật khẩu *", txtPassword, 24, 204, 340);
            AddField(addCard, "Vai trò", cbVaiTro, 24, 274, 340);
            AddField(addCard, "Số điện thoại", txtSDT, 24, 344, 340);

            var btnAddAccount = Theme.CreateButton("+ Thêm tài khoản", Theme.Success, Color.White, 170, 38);
            btnAddAccount.Location = new Point(24, 424);
            btnAddAccount.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập Họ tên, Tên đăng nhập và Mật khẩu!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string maNV = DbHelper.NextCode("dbo.TaiKhoan", "MaNV", "NV", 2);
                    DbHelper.Execute(
                        @"INSERT INTO dbo.TaiKhoan (MaNV, HoTen, Username, PasswordHash, VaiTro, SDT, CaLam, TrangThai)
                          VALUES (@id, @ten, @u, @p, @role, @sdt, N'Toàn thời gian', N'Đang hoạt động')",
                        new SqlParameter("@id", maNV),
                        new SqlParameter("@ten", txtHoTen.Text.Trim()),
                        new SqlParameter("@u", txtUsername.Text.Trim()),
                        new SqlParameter("@p", DbHelper.HashPassword(txtPassword.Text)),
                        new SqlParameter("@role", cbVaiTro.Text),
                        new SqlParameter("@sdt", txtSDT.Text.Trim()));

                    txtHoTen.Clear();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtSDT.Clear();
                    MessageBox.Show($"Đã thêm tài khoản thành công (Mã NV: {maNV})!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Không thể thêm tài khoản (có thể tên đăng nhập đã tồn tại): " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            addCard.Controls.AddRange([lblAddTitle, btnAddAccount]);

            split.Controls.Add(passCard, 0, 0);
            split.Controls.Add(addCard, 1, 0);
            Controls.AddRange([split, header]);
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
            input.Location = new Point(x, y + 22);
            input.Width = width;
            parent.Controls.Add(lbl);
            parent.Controls.Add(input);
        }
    }
}
