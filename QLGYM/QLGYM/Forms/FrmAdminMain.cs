using QLGYM.UI;
using QLGYM.Views;

namespace QLGYM.Forms
{
    public class FrmAdminMain : Form
    {
        private Panel _sidebar = null!;
        private Panel _brandPanel = null!;
        private Label _lblBrand = null!;
        private Label _lblRole = null!;
        private Panel _contentPanel = null!;
        private Button? _activeButton;
        private Button _btnLogout = null!;
        private bool _isSidebarCollapsed;
        private readonly ToolTip _navToolTip = new();
        private readonly List<(Button Btn, string Key, string Label)> _navButtons = new();
        private readonly Dictionary<string, Func<UserControl>> _viewFactories;
        private readonly Dictionary<string, UserControl> _viewCache = new();

        public bool IsLoggedOut { get; private set; }

        public FrmAdminMain()
        {
            Text = "IRONFIT GYM - Hệ thống Quản lý Phòng Gym (Admin)";
            Icon = NavIcons.CreateAppIcon();
            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(900, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.CanvasBg;

            var wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1366, 768);
            int targetW = Math.Min(1360, (int)(wa.Width * 0.90));
            int targetH = Math.Min(820, (int)(wa.Height * 0.90));
            Size = new Size(Math.Max(MinimumSize.Width, targetW), Math.Max(MinimumSize.Height, targetH));
            if (wa.Width <= 1400 || wa.Height <= 820)
            {
                WindowState = FormWindowState.Maximized;
            }

            _viewFactories = new Dictionary<string, Func<UserControl>>
            {
                ["dashboard"] = () => new UcDashboard(),
                ["members"] = () => new UcMembers(),
                ["packages"] = () => new UcPackages(),
                ["trainers"] = () => new UcTrainers(),
                ["staff"] = () => new UcStaff(),
                ["equipment"] = () => new UcEquipment(),
                ["invoices"] = () => new UcInvoices(),
                ["checkin"] = () => new UcCheckIn(),
                ["reports"] = () => new UcReports(),
                ["settings"] = () => new UcSettings()
            };

            InitializeUi();
        }

        private void InitializeUi()
        {
            // Sidebar
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 270,
                BackColor = Theme.SidebarBg
            };

            _brandPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                Padding = new Padding(16, 16, 16, 12)
            };

            _lblBrand = new Label
            {
                Text = "IRONFIT GYM",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                AutoSize = true,
                Location = new Point(20, 14)
            };
            _lblRole = new Label
            {
                Text = "QUẢN TRỊ VIÊN (ADMIN)",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Theme.SidebarMuted,
                AutoSize = true,
                Location = new Point(21, 44)
            };
            _brandPanel.Controls.AddRange([_lblBrand, _lblRole]);

            // Logout button at bottom of sidebar
            var logoutPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                Padding = new Padding(8, 8, 8, 12)
            };
            _btnLogout = CreateNavButton("Đăng xuất", "logout", Color.FromArgb(248, 113, 113));
            _btnLogout.Dock = DockStyle.Fill;
            _btnLogout.Click += (s, e) =>
            {
                IsLoggedOut = true;
                Close();
            };
            _navToolTip.SetToolTip(_btnLogout, "Đăng xuất");
            logoutPanel.Controls.Add(_btnLogout);

            // Nav menu container
            var navPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 8)
            };

            var navItems = new (string Key, string Label)[]
            {
                ("dashboard", "Tổng quan"),
                ("members", "Quản lý Hội viên"),
                ("packages", "Quản lý Gói tập"),
                ("trainers", "Huấn luyện viên (PT)"),
                ("staff", "Nhân viên & Tài khoản"),
                ("equipment", "Thiết bị & CSVC"),
                ("invoices", "Hóa đơn & Thanh toán"),
                ("checkin", "Điểm danh / Check-in"),
                ("reports", "Báo cáo & Thống kê"),
                ("settings", "Tài khoản")
            };

            Button? firstBtn = null;
            foreach (var item in navItems)
            {
                var btn = CreateNavButton(item.Label, item.Key, Theme.SidebarText);
                btn.Click += NavButton_Click;
                _navToolTip.SetToolTip(btn, item.Label);
                _navButtons.Add((btn, item.Key, item.Label));
                navPanel.Controls.Add(btn);
                firstBtn ??= btn;
            }

            _sidebar.Controls.Add(navPanel);
            _sidebar.Controls.Add(logoutPanel);
            _sidebar.Controls.Add(_brandPanel);

            // Top Header Bar
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = Color.White,
                Padding = new Padding(12, 0, 20, 0)
            };
            topBar.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.CardBorder, 1);
                e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };

            var btnToggleSidebar = new Button
            {
                Image = NavIcons.CreateIcon("menu", Theme.TextPrimary, 20),
                Size = new Size(40, 38),
                Location = new Point(12, 8),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnToggleSidebar.FlatAppearance.BorderSize = 0;
            btnToggleSidebar.FlatAppearance.MouseOverBackColor = Theme.CanvasBg;
            _navToolTip.SetToolTip(btnToggleSidebar, "Thu gọn / Mở rộng menu");
            btnToggleSidebar.Click += (s, e) => ToggleSidebar();

            var lblDate = new Label
            {
                Text = "Hôm nay: " + DateTime.Now.ToString("dd/MM/yyyy"),
                Font = Theme.FontBody,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(60, 17)
            };

            var lblAdmin = new Label
            {
                Text = "Admin: Thái Trần Minh Hùng",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0)
            };

            topBar.Controls.Add(btnToggleSidebar);
            topBar.Controls.Add(lblDate);
            topBar.Controls.Add(lblAdmin);

            // Main Content Area
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.CanvasBg
            };

            Controls.Add(_contentPanel);
            Controls.Add(topBar);
            Controls.Add(_sidebar);

            Resize += (s, e) =>
            {
                if (Width < 1050 && !_isSidebarCollapsed)
                    SetSidebarCollapsed(true);
                else if (Width >= 1150 && _isSidebarCollapsed)
                    SetSidebarCollapsed(false);
            };

            if (firstBtn != null)
            {
                ActivateNavButton(firstBtn);
                LoadView("dashboard");
            }
        }

        private void ToggleSidebar() => SetSidebarCollapsed(!_isSidebarCollapsed);

        private void SetSidebarCollapsed(bool collapsed)
        {
            _isSidebarCollapsed = collapsed;
            _sidebar.Width = collapsed ? 68 : 270;
            _lblBrand.Text = collapsed ? "IF" : "IRONFIT GYM";
            _lblBrand.Location = collapsed ? new Point(22, 18) : new Point(20, 14);
            _lblRole.Visible = !collapsed;

            foreach (var (btn, _, label) in _navButtons)
            {
                btn.Width = _sidebar.Width;
                btn.Text = collapsed ? "" : "   " + label;
                btn.ImageAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                btn.Padding = collapsed ? new Padding(0) : new Padding(20, 0, 14, 0);
            }

            _btnLogout.Text = collapsed ? "" : "   Đăng xuất";
            _btnLogout.ImageAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
            _btnLogout.Padding = collapsed ? new Padding(0) : new Padding(20, 0, 14, 0);
        }

        private Button CreateNavButton(string text, string key, Color foreColor)
        {
            var btn = new Button
            {
                Text = "   " + text,
                Tag = key,
                Image = NavIcons.CreateIcon(key, foreColor, 20),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Size = new Size(270, 48),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.SidebarBg,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 14, 0),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 2),
                UseMnemonic = false,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            return btn;
        }

        private void NavButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string key) return;
            ActivateNavButton(btn);
            LoadView(key);
        }

        private void ActivateNavButton(Button btn)
        {
            if (_activeButton != null)
            {
                var oldKey = _activeButton.Tag as string ?? "";
                _activeButton.BackColor = Theme.SidebarBg;
                _activeButton.ForeColor = Theme.SidebarText;
                _activeButton.Image = NavIcons.CreateIcon(oldKey, Theme.SidebarText, 20);
                _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            _activeButton = btn;
            var newKey = _activeButton.Tag as string ?? "";
            _activeButton.BackColor = Theme.SidebarActive;
            _activeButton.ForeColor = Color.White;
            _activeButton.Image = NavIcons.CreateIcon(newKey, Color.White, 20);
            _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void LoadView(string key)
        {
            if (!_viewCache.TryGetValue(key, out var view))
            {
                if (!_viewFactories.TryGetValue(key, out var factory)) return;
                view = factory();
                _viewCache[key] = view;
            }

            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(view);
        }
    }
}
