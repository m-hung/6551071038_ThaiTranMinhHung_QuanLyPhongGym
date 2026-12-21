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
            var header = Theme.CreatePageHeader("Tài khoản", "Đổi mật khẩu tài khoản hiện tại");

            // Card: Đổi mật khẩu Admin
            var passCard = Theme.CreateCard(DockStyle.Fill, new Padding(24));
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
            Controls.AddRange([passCard, header]);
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
