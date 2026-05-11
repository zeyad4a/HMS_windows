namespace HMS_WinForms.Helpers
{
    public static class AppStyles
    {
        // Colors
        public static Color SidebarBg = Color.FromArgb(20, 30, 48);
        public static Color SidebarHover = Color.FromArgb(36, 59, 85);
        public static Color SidebarActive = Color.FromArgb(13, 115, 119);
        public static Color Primary = Color.FromArgb(13, 115, 119);
        public static Color PrimaryDark = Color.FromArgb(0, 77, 82);
        public static Color Accent = Color.FromArgb(46, 204, 113);
        public static Color Danger = Color.FromArgb(231, 76, 60);
        public static Color Warning = Color.FromArgb(243, 156, 18);
        public static Color BgColor = Color.FromArgb(240, 243, 247);
        public static Color CardBg = Color.White;
        public static Color TextDark = Color.FromArgb(44, 62, 80);
        public static Color TextLight = Color.White;
        public static Color TextMuted = Color.FromArgb(149, 165, 166);
        public static Color GridHeader = Color.White;
        public static Color GridAlt = Color.FromArgb(248, 248, 248);
        public static Color GridBorder = Color.FromArgb(155, 166, 180);

        // Fonts
        public static Font TitleFont = new("Segoe UI", 18, FontStyle.Bold);
        public static Font SubtitleFont = new("Segoe UI", 14, FontStyle.Bold);
        public static Font RegularFont = new("Segoe UI", 11);
        public static Font SmallFont = new("Segoe UI", 9);
        public static Font BtnFont = new("Segoe UI", 11, FontStyle.Bold);
        public static Font SidebarFont = new("Segoe UI", 12);
        public static Font CardNumberFont = new("Segoe UI", 28, FontStyle.Bold);
        public static Font CardLabelFont = new("Segoe UI", 11);
        private static readonly Font GridHeaderFont = new("Segoe UI", 12, FontStyle.Bold);
        private static readonly Font GridCellFont = new("Segoe UI", 11, FontStyle.Bold);
        private const int GridMinColumnWidth = 45;

        public static Button CreateSidebarButton(string text, EventHandler click)
        {
            var btn = new Button
            {
                Text = text, Dock = DockStyle.Top, Height = 50,
                FlatStyle = FlatStyle.Flat, Font = SidebarFont,
                ForeColor = TextLight, BackColor = SidebarBg,
                Cursor = Cursors.Hand, RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 15, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SidebarHover;
            btn.Click += click;
            return btn;
        }

        public static void SetActiveSidebarButton(Button btn, Panel sidebar)
        {
            foreach (Control c in sidebar.Controls)
                if (c is Button b) b.BackColor = SidebarBg;
            btn.BackColor = SidebarActive;
        }

        public static Panel CreateCard(string label, string value, Color topColor, int x, int y, int width = 200)
        {
            var card = new Panel
            {
                Location = new Point(x, y), Size = new Size(width, 120),
                BackColor = CardBg, RightToLeft = RightToLeft.Yes
            };
            card.Paint += (s, e) =>
            {
                using var brush = new SolidBrush(topColor);
                e.Graphics.FillRectangle(brush, 0, 0, card.Width, 5);
                using var pen = new Pen(Color.FromArgb(230, 230, 230));
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            var lblValue = new Label
            {
                Text = value, Font = CardNumberFont, ForeColor = TextDark,
                Dock = DockStyle.None, AutoSize = false,
                Size = new Size(width - 20, 50), Location = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblName = new Label
            {
                Text = label, Font = CardLabelFont, ForeColor = TextMuted,
                Dock = DockStyle.None, AutoSize = false,
                Size = new Size(width - 20, 30), Location = new Point(10, 75),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.AddRange(new Control[] { lblValue, lblName });
            return card;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.RightToLeft = RightToLeft.Yes;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = GridBorder;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridHeader, ForeColor = Color.Black, Font = GridHeaderFont,
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(6, 6, 6, 6),
                WrapMode = DataGridViewTriState.True
            };
            dgv.ColumnHeadersHeight = 56;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = GridCellFont, ForeColor = Color.Black, BackColor = Color.White,
                SelectionBackColor = Color.FromArgb(232, 242, 252), SelectionForeColor = Color.Black,
                Padding = new Padding(6, 5, 6, 5),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                WrapMode = DataGridViewTriState.False
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridAlt,
                ForeColor = Color.Black,
                SelectionBackColor = Color.FromArgb(232, 242, 252),
                SelectionForeColor = Color.Black
            };
            dgv.RowTemplate.Height = 56;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ScrollBars = ScrollBars.Vertical;
            dgv.AutoGenerateColumns = true;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.Padding = Padding.Empty;
        }

        public static Button CreateActionButton(string text, Color bgColor, EventHandler click)
        {
            var btn = new Button
            {
                Text = text, Height = 38, AutoSize = true, MinimumSize = new Size(100, 38),
                FlatStyle = FlatStyle.Flat, Font = BtnFont,
                ForeColor = TextLight, BackColor = bgColor,
                Cursor = Cursors.Hand, Padding = new Padding(15, 5, 15, 5)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            return btn;
        }

        public static TextBox CreateTextBox(string placeholder = "")
        {
            var tb = new TextBox
            {
                Font = RegularFont, Height = 35, RightToLeft = RightToLeft.Yes,
                BorderStyle = BorderStyle.FixedSingle
            };
            if (!string.IsNullOrEmpty(placeholder))
            {
                tb.Text = placeholder; tb.ForeColor = TextMuted;
                tb.GotFocus += (s, e) => { if (tb.ForeColor == TextMuted) { tb.Text = ""; tb.ForeColor = TextDark; } };
                tb.LostFocus += (s, e) => { if (string.IsNullOrEmpty(tb.Text)) { tb.Text = placeholder; tb.ForeColor = TextMuted; } };
            }
            return tb;
        }
    }
}
