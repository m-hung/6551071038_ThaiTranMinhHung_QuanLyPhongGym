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
                _txtMaHV.Text = JsonDataStore.NextCode(JsonDataStore.Data.HoiViens.Select(x => x.MaHV), "HV", 3);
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
            _packages.Clear();
            _cbGoiTap.Items.Clear();
            foreach (var g in JsonDataStore.Data.GoiTaps.OrderBy(x => x.MaGoi))
            {
                _packages.Add((g.MaGoi, g.TenGoi, g.ThoiHanNgay));
                _cbGoiTap.Items.Add(g.TenGoi);
            }
            if (_cbGoiTap.Items.Count > 0) _cbGoiTap.SelectedIndex = 0;
        }

        private void LoadMember(string maHV)
        {
            var r = JsonDataStore.Data.HoiViens.FirstOrDefault(x => x.MaHV == maHV);
            if (r == null) return;
            _txtMaHV.Text = r.MaHV;
            _txtHoTen.Text = r.HoTen;
            _txtSDT.Text = r.SDT;
            _cbGioiTinh.SelectedItem = r.GioiTinh;
            _txtEmail.Text = r.Email ?? "";
            _txtDiaChi.Text = r.DiaChi ?? "";
            if (r.NgaySinh.HasValue) _dtNgaySinh.Value = r.NgaySinh.Value;
            if (r.NgayBatDau.HasValue) _dtNgayBatDau.Value = r.NgayBatDau.Value;
            _cbTrangThai.SelectedItem = r.TrangThai;

            int idx = _packages.FindIndex(p => p.MaGoi == r.MaGoi);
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
                JsonDataStore.Data.HoiViens.Add(new HoiVien
                {
                    MaHV = _txtMaHV.Text.Trim(),
                    HoTen = _txtHoTen.Text.Trim(),
                    GioiTinh = _cbGioiTinh.Text,
                    NgaySinh = _dtNgaySinh.Value.Date,
                    SDT = _txtSDT.Text.Trim(),
                    Email = _txtEmail.Text.Trim(),
                    DiaChi = _txtDiaChi.Text.Trim(),
                    MaGoi = maGoi ?? "",
                    NgayBatDau = ngayBD,
                    NgayHetHan = ngayHH,
                    TrangThai = _cbTrangThai.Text
                });
            }
            else
            {
                var hv = JsonDataStore.Data.HoiViens.FirstOrDefault(x => x.MaHV == _editMaHV);
                if (hv != null)
                {
                    hv.HoTen = _txtHoTen.Text.Trim();
                    hv.GioiTinh = _cbGioiTinh.Text;
                    hv.NgaySinh = _dtNgaySinh.Value.Date;
                    hv.SDT = _txtSDT.Text.Trim();
                    hv.Email = _txtEmail.Text.Trim();
                    hv.DiaChi = _txtDiaChi.Text.Trim();
                    hv.MaGoi = maGoi ?? "";
                    hv.NgayBatDau = ngayBD;
                    hv.NgayHetHan = ngayHH;
                    hv.TrangThai = _cbTrangThai.Text;
                }
            }
            JsonDataStore.Save();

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
