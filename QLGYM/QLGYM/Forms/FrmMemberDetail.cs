using System.Data;
using Microsoft.Data.SqlClient;
using QLGYM.Data;
using QLGYM.UI;

namespace QLGYM.Forms
{
    public class FrmMemberDetail : Form
    {
        private readonly string? _editMaHV;
        private TextBox _txtMaHV = null!;
        private TextBox _txtHoTen = null!;
        private TextBox _txtSDT = null!;
        private ComboBox _cbGioiTinh = null!;
        private TextBox _txtEmail = null!;
        private DateTimePicker _dtNgaySinh = null!;
        private ComboBox _cbGoiTap = null!;
        private TextBox _txtDiaChi = null!;
        private DateTimePicker _dtNgayBatDau = null!;
        private ComboBox _cbTrangThai = null!;
        private readonly List<(string MaGoi, string TenGoi, int ThoiHanNgay)> _packages = new();

        public FrmMemberDetail(string title = "Thông tin Hội viên", string? editMaHV = null)
        {
            _editMaHV = editMaHV;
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
            LoadPackages();
            if (!string.IsNullOrEmpty(_editMaHV))
                LoadMember(_editMaHV);
            else
                _txtMaHV.Text = DbHelper.NextCode("dbo.HoiVien", "MaHV", "HV", 3);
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

            _txtMaHV = new TextBox { ReadOnly = true, BackColor = Theme.CanvasBg };
            _txtHoTen = new TextBox { PlaceholderText = "Nhập họ tên hội viên..." };
            _txtSDT = new TextBox { PlaceholderText = "09xx xxx xxx" };
            _cbGioiTinh = Theme.CreateComboBox(["Nam", "Nữ", "Khác"], 236);
            _txtEmail = new TextBox { PlaceholderText = "example@gmail.com" };
            _dtNgaySinh = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = new DateTime(1998, 1, 1) };
            _cbGoiTap = Theme.CreateComboBox([], 230);
            _txtDiaChi = new TextBox { PlaceholderText = "Quận / Thành phố..." };
            _dtNgayBatDau = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            _cbTrangThai = Theme.CreateComboBox(["Đang tập", "Sắp hết hạn", "Đã hết hạn", "Tạm bảo lưu"], 236);

            AddField(body, "Mã hội viên", _txtMaHV, 24, 16, 230);
            AddField(body, "Họ và tên *", _txtHoTen, 280, 16, 236);

            AddField(body, "Số điện thoại *", _txtSDT, 24, 84, 230);
            AddField(body, "Giới tính", _cbGioiTinh, 280, 84, 236);

            AddField(body, "Email", _txtEmail, 24, 152, 230);
            AddField(body, "Ngày sinh", _dtNgaySinh, 280, 152, 236);

            AddField(body, "Gói tập đăng ký", _cbGoiTap, 24, 220, 230);
            AddField(body, "Địa chỉ", _txtDiaChi, 280, 220, 236);

            AddField(body, "Ngày bắt đầu", _dtNgayBatDau, 24, 288, 230);
            AddField(body, "Trạng thái", _cbTrangThai, 280, 288, 236);

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Theme.CanvasBg,
                Padding = new Padding(24, 14, 24, 14)
            };

            var btnSave = Theme.CreateButton("Lưu thông tin", Theme.Primary, Color.White, 130, 36);
            btnSave.Location = new Point(386, 14);
            btnSave.Click += BtnSave_Click;

            var btnCancel = Theme.CreateButton("Hủy bỏ", Theme.SecondaryBtn, Theme.TextPrimary, 100, 36);
            btnCancel.Location = new Point(276, 14);
            btnCancel.Click += (s, e) => Close();

            footer.Controls.AddRange([btnCancel, btnSave]);
            Controls.AddRange([body, footer, header]);
        }

        private void LoadPackages()
        {
            var dt = DbHelper.Query("SELECT MaGoi, TenGoi, ThoiHanNgay FROM dbo.GoiTap ORDER BY MaGoi");
            _packages.Clear();
            _cbGoiTap.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                string ma = row["MaGoi"].ToString() ?? "";
                string ten = row["TenGoi"].ToString() ?? "";
                int days = Convert.ToInt32(row["ThoiHanNgay"]);
                _packages.Add((ma, ten, days));
                _cbGoiTap.Items.Add(ten);
            }
            if (_cbGoiTap.Items.Count > 0) _cbGoiTap.SelectedIndex = 0;
        }

        private void LoadMember(string maHV)
        {
            var dt = DbHelper.Query("SELECT * FROM dbo.HoiVien WHERE MaHV = @id", new SqlParameter("@id", maHV));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            _txtMaHV.Text = r["MaHV"].ToString();
            _txtHoTen.Text = r["HoTen"].ToString();
            _txtSDT.Text = r["SDT"].ToString();
            _cbGioiTinh.SelectedItem = r["GioiTinh"].ToString();
            _txtEmail.Text = r["Email"]?.ToString() ?? "";
            _txtDiaChi.Text = r["DiaChi"]?.ToString() ?? "";
            if (r["NgaySinh"] != DBNull.Value) _dtNgaySinh.Value = Convert.ToDateTime(r["NgaySinh"]);
            if (r["NgayBatDau"] != DBNull.Value) _dtNgayBatDau.Value = Convert.ToDateTime(r["NgayBatDau"]);
            _cbTrangThai.SelectedItem = r["TrangThai"].ToString();

            string? maGoi = r["MaGoi"]?.ToString();
            int idx = _packages.FindIndex(p => p.MaGoi == maGoi);
            if (idx >= 0) _cbGoiTap.SelectedIndex = idx;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtHoTen.Text) || string.IsNullOrWhiteSpace(_txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên và Số điện thoại!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? maGoi = null;
            int days = 30;
            if (_cbGoiTap.SelectedIndex >= 0 && _cbGoiTap.SelectedIndex < _packages.Count)
            {
                maGoi = _packages[_cbGoiTap.SelectedIndex].MaGoi;
                days = _packages[_cbGoiTap.SelectedIndex].ThoiHanNgay;
            }

            DateTime ngayBD = _dtNgayBatDau.Value.Date;
            DateTime ngayHH = ngayBD.AddDays(days);

            if (string.IsNullOrEmpty(_editMaHV))
            {
                DbHelper.Execute(
                    @"INSERT INTO dbo.HoiVien (MaHV, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi, MaGoi, NgayBatDau, NgayHetHan, TrangThai)
                      VALUES (@MaHV, @HoTen, @GioiTinh, @NgaySinh, @SDT, @Email, @DiaChi, @MaGoi, @NgayBD, @NgayHH, @TrangThai)",
                    new SqlParameter("@MaHV", _txtMaHV.Text.Trim()),
                    new SqlParameter("@HoTen", _txtHoTen.Text.Trim()),
                    new SqlParameter("@GioiTinh", _cbGioiTinh.Text),
                    new SqlParameter("@NgaySinh", _dtNgaySinh.Value.Date),
                    new SqlParameter("@SDT", _txtSDT.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(_txtEmail.Text) ? DBNull.Value : _txtEmail.Text.Trim()),
                    new SqlParameter("@DiaChi", string.IsNullOrWhiteSpace(_txtDiaChi.Text) ? DBNull.Value : _txtDiaChi.Text.Trim()),
                    new SqlParameter("@MaGoi", (object?)maGoi ?? DBNull.Value),
                    new SqlParameter("@NgayBD", ngayBD),
                    new SqlParameter("@NgayHH", ngayHH),
                    new SqlParameter("@TrangThai", _cbTrangThai.Text));
            }
            else
            {
                DbHelper.Execute(
                    @"UPDATE dbo.HoiVien
                      SET HoTen=@HoTen, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh, SDT=@SDT, Email=@Email,
                          DiaChi=@DiaChi, MaGoi=@MaGoi, NgayBatDau=@NgayBD, NgayHetHan=@NgayHH, TrangThai=@TrangThai
                      WHERE MaHV=@MaHV",
                    new SqlParameter("@MaHV", _editMaHV),
                    new SqlParameter("@HoTen", _txtHoTen.Text.Trim()),
                    new SqlParameter("@GioiTinh", _cbGioiTinh.Text),
                    new SqlParameter("@NgaySinh", _dtNgaySinh.Value.Date),
                    new SqlParameter("@SDT", _txtSDT.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(_txtEmail.Text) ? DBNull.Value : _txtEmail.Text.Trim()),
                    new SqlParameter("@DiaChi", string.IsNullOrWhiteSpace(_txtDiaChi.Text) ? DBNull.Value : _txtDiaChi.Text.Trim()),
                    new SqlParameter("@MaGoi", (object?)maGoi ?? DBNull.Value),
                    new SqlParameter("@NgayBD", ngayBD),
                    new SqlParameter("@NgayHH", ngayHH),
                    new SqlParameter("@TrangThai", _cbTrangThai.Text));
            }

            DialogResult = DialogResult.OK;
            Close();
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
