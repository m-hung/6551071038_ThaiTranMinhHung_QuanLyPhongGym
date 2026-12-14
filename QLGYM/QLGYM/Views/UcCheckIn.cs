using System.Data;
using Microsoft.Data.SqlClient;
using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Views
{
    public class UcCheckIn : UserControl
    {
        private TextBox _txtCode = null!;
        private Label _lblName = null!;
        private Label _lblPkg = null!;
        private Label _lblExp = null!;
        private Label _lblStatusBadge = null!;
        private DataGridView _dgv = null!;

        public UcCheckIn()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.CanvasBg;
            Padding = new Padding(24, 20, 24, 24);
            InitializeUi();
            LoadTodayCheckIns();
        }

        private void InitializeUi()
        {
            var header = Theme.CreatePageHeader("Điểm danh / Check-in Hội viên", "Quét mã thẻ hoặc nhập mã hội viên để kiểm tra hiệu lực gói tập và ghi nhận lượt vào");

            var mainSplit = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));

            var leftCard = Theme.CreateCard(DockStyle.Fill, new Padding(20));
            leftCard.Margin = new Padding(0, 0, 14, 0);
            leftCard.AutoScroll = true;

            var lblScan = new Label { Text = "Quét thẻ / Nhập mã hội viên", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, AutoSize = true, Location = new Point(20, 20) };
            _txtCode = new TextBox { Text = "HV001", PlaceholderText = "Nhập mã HV hoặc SĐT...", Font = new Font("Segoe UI", 11F), Location = new Point(20, 54), Size = new Size(220, 34) };
            var btnCheckIn = Theme.CreateButton("Check-in", Theme.Success, Color.White, 104, 32);
            btnCheckIn.Location = new Point(248, 53);
            btnCheckIn.Click += BtnCheckIn_Click;

            var previewBox = new Panel { Location = new Point(20, 108), Size = new Size(332, 260), BackColor = Theme.CanvasBg, Padding = new Padding(16) };
            _lblName = new Label { Text = "Nhập mã HV và bấm Check-in", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Theme.TextPrimary, AutoSize = true, Location = new Point(16, 18) };
            _lblPkg = new Label { Text = "Gói tập: ---", Font = Theme.FontBody, ForeColor = Theme.TextSecondary, AutoSize = true, Location = new Point(16, 54) };
            _lblExp = new Label { Text = "Hạn sử dụng: ---", Font = Theme.FontBody, ForeColor = Theme.TextSecondary, AutoSize = true, Location = new Point(16, 82) };
            _lblStatusBadge = new Label { Text = "SẴN SÀNG", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Theme.Info, AutoSize = true, Location = new Point(16, 124) };

            previewBox.Controls.AddRange([_lblName, _lblPkg, _lblExp, _lblStatusBadge]);
            leftCard.Controls.AddRange([lblScan, _txtCode, btnCheckIn, previewBox]);

            var rightCard = Theme.CreateCard(DockStyle.Fill, new Padding(16));
            var lblHistory = new Label { Text = "Lịch sử Check-in gần đây", Font = Theme.FontSection, ForeColor = Theme.TextPrimary, Dock = DockStyle.Top, Height = 32 };
            _dgv = Theme.CreateStyledGrid();
            _dgv.Columns.Add("ThoiGian", "Thời gian");
            _dgv.Columns.Add("MaHV", "Mã HV");
            _dgv.Columns.Add("HoTen", "Họ và tên");
            _dgv.Columns.Add("GoiTap", "Gói tập");
            _dgv.Columns.Add("TrangThai", "Trạng thái");

            rightCard.Controls.Add(_dgv);
            rightCard.Controls.Add(lblHistory);

            mainSplit.Controls.Add(leftCard, 0, 0);
            mainSplit.Controls.Add(rightCard, 1, 0);
            Controls.AddRange([mainSplit, header]);
        }

        private void LoadTodayCheckIns()
        {
            var dt = DbHelper.Query(
                @"SELECT TOP 50 dd.ThoiGian, dd.MaHV, hv.HoTen, ISNULL(gt.TenGoi, N'---') AS TenGoi, dd.TrangThai
                  FROM dbo.DiemDanh dd
                  JOIN dbo.HoiVien hv ON dd.MaHV = hv.MaHV
                  LEFT JOIN dbo.GoiTap gt ON hv.MaGoi = gt.MaGoi
                  ORDER BY dd.ThoiGian DESC");

            _dgv.Rows.Clear();
            foreach (DataRow r in dt.Rows)
                _dgv.Rows.Add(Convert.ToDateTime(r["ThoiGian"]).ToString("dd/MM/yyyy HH:mm"), r["MaHV"], r["HoTen"], r["TenGoi"], r["TrangThai"]);
        }

        private void BtnCheckIn_Click(object? sender, EventArgs e)
        {
            string code = _txtCode.Text.Trim();
            if (string.IsNullOrEmpty(code)) return;

            var dt = DbHelper.Query(
                @"SELECT hv.MaHV, hv.HoTen, hv.NgayHetHan, hv.TrangThai, ISNULL(gt.TenGoi, N'Chưa có gói') AS TenGoi
                  FROM dbo.HoiVien hv
                  LEFT JOIN dbo.GoiTap gt ON hv.MaGoi = gt.MaGoi
                  WHERE hv.MaHV = @c OR hv.SDT = @c",
                new SqlParameter("@c", code));

            if (dt.Rows.Count == 0)
            {
                _lblName.Text = "Không tìm thấy hội viên!";
                _lblPkg.Text = "Gói tập: ---";
                _lblExp.Text = "Hạn sử dụng: ---";
                _lblStatusBadge.Text = "KHÔNG HỢP LỆ";
                _lblStatusBadge.ForeColor = Theme.Danger;
                return;
            }

            var r = dt.Rows[0];
            string maHV = r["MaHV"].ToString()!;
            _lblName.Text = $"{r["HoTen"]} ({maHV})";
            _lblPkg.Text = $"Gói tập: {r["TenGoi"]}";
            DateTime? exp = r["NgayHetHan"] == DBNull.Value ? null : Convert.ToDateTime(r["NgayHetHan"]);
            _lblExp.Text = $"Hạn sử dụng: {(exp.HasValue ? exp.Value.ToString("dd/MM/yyyy") : "---")}";

            bool valid = exp.HasValue && exp.Value.Date >= DateTime.Today && r["TrangThai"].ToString() != "Đã hết hạn";
            string status = valid ? "Hợp lệ" : "Hết hạn";
            _lblStatusBadge.Text = valid ? "CHECK-IN THÀNH CÔNG (HỢP LỆ)" : "CẢNH BÁO: GÓI TẬP ĐÃ HẾT HẠN";
            _lblStatusBadge.ForeColor = valid ? Theme.Success : Theme.Danger;

            DbHelper.Execute("INSERT INTO dbo.DiemDanh (MaHV, ThoiGian, TrangThai) VALUES (@id, GETDATE(), @st)",
                new SqlParameter("@id", maHV),
                new SqlParameter("@st", status));
            LoadTodayCheckIns();
        }
    }
}
