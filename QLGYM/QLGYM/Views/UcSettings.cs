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
            var header = Theme.CreatePageHeader("Cài đặt Hệ thống", "Cấu hình thông tin phòng gym, quy tắc cảnh báo hết hạn và sao lưu dữ liệu");

            var card = Theme.CreateCard(DockStyle.Fill, new Padding(28));
            card.AutoScroll = true;

            var lblGymInfo = new Label
            {
                Text = "Thông tin Phòng Gym",
                Font = Theme.FontSection,
                ForeColor = Theme.Primary,
                AutoSize = true,
                Location = new Point(28, 24)
            };

            AddSettingField(card, "Tên phòng Gym", new TextBox { Text = "IRONFIT GYM & FITNESS CENTER" }, 28, 62, 360);
            AddSettingField(card, "Số điện thoại Hotline", new TextBox { Text = "0909 888 999" }, 420, 62, 280);

            AddSettingField(card, "Địa chỉ", new TextBox { Text = "123 Đường Nguyễn Văn Cừ, Quận 5, TP.HCM" }, 28, 132, 360);
            AddSettingField(card, "Email liên hệ", new TextBox { Text = "contact@ironfitgym.vn" }, 420, 132, 280);

            AddSettingField(card, "Giờ mở cửa", new TextBox { Text = "05:30 - 22:00 (Thứ 2 - Chủ Nhật)" }, 28, 202, 360);
            AddSettingField(card, "Cảnh báo sắp hết hạn trước (ngày)", new NumericUpDown { Minimum = 1, Maximum = 30, Value = 7 }, 420, 202, 280);

            var lblOptions = new Label
            {
                Text = "Tùy chọn vận hành",
                Font = Theme.FontSection,
                ForeColor = Theme.Primary,
                AutoSize = true,
                Location = new Point(28, 284)
            };

            var chkSound = new CheckBox
            {
                Text = "Phát âm thanh thông báo khi hội viên Check-in",
                Checked = true,
                Font = Theme.FontBody,
                AutoSize = true,
                Location = new Point(28, 320)
            };
            var chkAutoLock = new CheckBox
            {
                Text = "Tự động đánh dấu hết hạn khi quá ngày sử dụng gói tập",
                Checked = true,
                Font = Theme.FontBody,
                AutoSize = true,
                Location = new Point(28, 350)
            };

            var btnSave = Theme.CreateButton("Lưu cấu hình", Theme.Primary, Color.White, 140, 38);
            btnSave.Location = new Point(28, 404);

            var btnBackup = Theme.CreateButton("Sao lưu dữ liệu", Theme.Info, Color.White, 150, 38);
            btnBackup.Location = new Point(182, 404);

            card.Controls.AddRange([lblGymInfo, lblOptions, chkSound, chkAutoLock, btnSave, btnBackup]);

            Controls.Add(card);
            Controls.Add(header);
        }

        private static void AddSettingField(Panel parent, string label, Control input, int x, int y, int width)
        {
            var lbl = new Label
            {
                Text = label,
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
