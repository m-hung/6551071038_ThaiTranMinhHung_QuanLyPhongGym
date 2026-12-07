using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcCheckIn : UserControl
    {
        public UcCheckIn()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Điểm danh / Check-in Hội viên", "Quét mã thẻ hoặc nhập mã hội viên để kiểm tra hiệu lực gói tập và ghi nhận lượt vào");

            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));

            // Left: Check-in Box + Member Card Preview
            var leftCard = Theme.CreateCard(DockStyle.Fill, new Padding(20));
            leftCard.Margin = new Padding(0, 0, 14, 0);
            leftCard.AutoScroll = true;

            var lblScan = new Label
            {
                Text = "Quét thẻ / Nhập mã hội viên",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var txtCode = new TextBox
            {
                Text = "HV001",
                PlaceholderText = "Nhập mã HV hoặc SĐT...",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(20, 54),
                Size = new Size(220, 34)
            };

            var btnCheckIn = Theme.CreateButton("Check-in", Theme.Success, Color.White, 104, 32);
            btnCheckIn.Location = new Point(248, 53);

            var previewBox = new Panel
            {
                Location = new Point(20, 108),
                Size = new Size(332, 340),
                BackColor = Theme.CanvasBg,
                Padding = new Padding(16)
            };
            previewBox.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.CardBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, previewBox.Width - 1, previewBox.Height - 1);
            };

            var avatarBox = new Panel
            {
                Size = new Size(80, 80),
                Location = new Point(126, 20),
                BackColor = Theme.SidebarBg
            };
            var lblAvatar = new Label
            {
                Text = "HV",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            avatarBox.Controls.Add(lblAvatar);

            var lblName = new Label
            {
                Text = "Trần Văn An (HV001)",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Size = new Size(300, 26),
                Location = new Point(16, 114),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblStatusBadge = new Label
            {
                Text = "THẺ HỢP LỆ - ĐƯỢC PHÉP VÀO",
                Font = Theme.FontBodyBold,
                ForeColor = Color.White,
                BackColor = Theme.Success,
                Size = new Size(240, 28),
                Location = new Point(46, 148),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblInfo = new Label
            {
                Text = "Gói tập: Gói 12 Tháng VIP\nNgày bắt đầu: 01/03/2026\nNgày hết hạn: 01/03/2027\nCòn lại: 84 ngày\nPT phụ trách: Nguyễn Hoàng Nam",
                Font = Theme.FontBody,
                ForeColor = Theme.TextPrimary,
                Location = new Point(24, 196),
                Size = new Size(284, 120)
            };

            previewBox.Controls.AddRange([avatarBox, lblName, lblStatusBadge, lblInfo]);
            leftCard.Controls.AddRange([lblScan, txtCode, btnCheckIn, previewBox]);

            // Right: Today's Check-in Log
            var rightCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblLog = new Label
            {
                Text = "Danh sách hội viên đã Check-in hôm nay (07/12/2026)",
                Font = Theme.FontSection,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 34
            };

            var dgv = Theme.CreateStyledGrid();
            dgv.Columns.Add("GioVao", "Giờ vào");
            dgv.Columns.Add("MaHV", "Mã HV");
            dgv.Columns.Add("HoTen", "Họ tên");
            dgv.Columns.Add("GoiTap", "Gói tập");
            dgv.Columns.Add("TuDo", "Tủ đồ");
            dgv.Columns.Add("TrangThai", "Trạng thái");

            dgv.Rows.Add("09:32:10", "HV001", "Trần Văn An", "Gói 12 Tháng VIP", "Tủ #12", "Hợp lệ");
            dgv.Rows.Add("09:18:45", "HV008", "Nguyễn Hoàng Phúc", "Gói 6 Tháng", "Tủ #05", "Hợp lệ");
            dgv.Rows.Add("09:05:22", "HV014", "Lý Mỹ Linh", "Gói Yoga & Zumba", "Tủ #21", "Hợp lệ");
            dgv.Rows.Add("08:47:09", "HV004", "Phạm Minh Đức", "Gói 3 Tháng", "Tủ #08", "Sắp hết hạn");
            dgv.Rows.Add("08:30:51", "HV021", "Bùi Tiến Dũng", "Gói PT 1-1", "Tủ #03", "Hợp lệ");
            dgv.Rows.Add("07:55:14", "HV002", "Nguyễn Thị Bích", "Gói 6 Tháng", "Tủ #19", "Hợp lệ");

            rightCard.Controls.Add(dgv);
            rightCard.Controls.Add(lblLog);

            mainSplit.Controls.Add(leftCard, 0, 0);
            mainSplit.Controls.Add(rightCard, 1, 0);

            Controls.Add(mainSplit);
            Controls.Add(header);
        }
    }
}
