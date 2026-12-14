namespace QLGYM.UI
{
    public sealed class CrudField
    {
        public string Key { get; init; } = "";
        public string Label { get; init; } = "";
        public string Value { get; set; } = "";
        public bool ReadOnly { get; init; }
        public string[]? Options { get; init; }
        public bool IsDate { get; init; }
        public bool IsNumber { get; init; }
        public bool IsPassword { get; init; }
    }

    public sealed class CrudDialog : Form
    {
        private readonly Dictionary<string, Control> _inputs = new();

        public CrudDialog(string title, IEnumerable<CrudField> fields)
        {
            Text = title;
            Icon = NavIcons.CreateAppIcon();
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var list = fields.ToList();
            int height = 140 + list.Count * 66;
            Size = new Size(460, Math.Min(680, height));

            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Theme.SidebarBg };
            header.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 14)
            });

            var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24, 16, 24, 16) };
            int y = 14;
            foreach (var f in list)
            {
                body.Controls.Add(new Label
                {
                    Text = f.Label,
                    Font = Theme.FontBodyBold,
                    ForeColor = Theme.TextPrimary,
                    AutoSize = true,
                    Location = new Point(24, y)
                });

                Control input;
                if (f.Options != null)
                {
                    var cb = Theme.CreateComboBox(f.Options, 390);
                    if (!string.IsNullOrEmpty(f.Value) && cb.Items.Contains(f.Value))
                        cb.SelectedItem = f.Value;
                    input = cb;
                }
                else if (f.IsDate)
                {
                    var dtp = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 390, Font = Theme.FontBody };
                    if (DateTime.TryParse(f.Value, out var dt)) dtp.Value = dt;
                    input = dtp;
                }
                else
                {
                    var tb = new TextBox
                    {
                        Text = f.Value,
                        ReadOnly = f.ReadOnly,
                        BackColor = f.ReadOnly ? Theme.CanvasBg : Color.White,
                        UseSystemPasswordChar = f.IsPassword,
                        Font = Theme.FontBody,
                        Width = 390
                    };
                    input = tb;
                }

                input.Location = new Point(24, y + 22);
                body.Controls.Add(input);
                _inputs[f.Key] = input;
                y += 62;
            }

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Theme.CanvasBg };
            var btnCancel = Theme.CreateButton("Hủy", Theme.SecondaryBtn, Theme.TextPrimary, 90, 34);
            btnCancel.Location = new Point(236, 13);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var btnSave = Theme.CreateButton("Lưu", Theme.Primary, Color.White, 100, 34);
            btnSave.Location = new Point(336, 13);
            btnSave.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            AcceptButton = btnSave;

            footer.Controls.AddRange([btnCancel, btnSave]);
            Controls.AddRange([body, footer, header]);
        }

        public string GetValue(string key)
        {
            if (!_inputs.TryGetValue(key, out var ctrl)) return "";
            return ctrl switch
            {
                DateTimePicker dtp => dtp.Value.ToString("yyyy-MM-dd"),
                ComboBox cb => cb.Text,
                _ => ctrl.Text.Trim()
            };
        }
    }
}
