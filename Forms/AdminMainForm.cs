using HMS_WinForms.Database;
using HMS_WinForms.Helpers;

namespace HMS_WinForms.Forms
{
    public class AdminMainForm : Form
    {
        private const int SidebarWidth = 220;
        private Panel sidebar = null!, contentPanel = null!;
        private Panel pnlDashboard = null!, pnlDoctors = null!, pnlSpecs = null!, pnlAppointments = null!, pnlPatients = null!;
        private DataGridView dgvDoctors = null!, dgvSpecs = null!, dgvAppointments = null!, dgvPatients = null!;
        private string adminName;
        private FlowLayoutPanel dashCardsPanel = null!;

        public AdminMainForm(string name)
        {
            adminName = name;
            Text = "لوحة تحكم الأدمن - نظام إدارة المستشفى";
            Size = new Size(1200, 700);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = AppStyles.BgColor;

            BuildContent();
            BuildSidebar();
            LayoutShell();
            Resize += (s, e) => LayoutShell();

            ShowPanel(pnlDashboard);
            LoadDashboard();
        }

        void LayoutShell()
        {
            if (sidebar == null || contentPanel == null) return;

            sidebar.Dock = DockStyle.None;
            contentPanel.Dock = DockStyle.None;

            sidebar.SetBounds(0, 0, SidebarWidth, ClientSize.Height);
            contentPanel.SetBounds(SidebarWidth, 0, Math.Max(0, ClientSize.Width - SidebarWidth), ClientSize.Height);
            sidebar.BringToFront();
        }

        void BuildSidebar()
        {
            sidebar = new Panel { Width = SidebarWidth, BackColor = AppStyles.SidebarBg };
            var lblUser = new Label { Text = $"مرحبًا، {adminName}", Dock = DockStyle.Top, Height = 60, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, BackColor = AppStyles.PrimaryDark };
            sidebar.Controls.Add(lblUser);

            var btnLogout = AppStyles.CreateSidebarButton("🚪  تسجيل خروج", (s, e) => Close());
            var btnPatients = AppStyles.CreateSidebarButton("👥  المرضى", (s, e) => { ShowPanel(pnlPatients); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadPatients(); });
            var btnAppts = AppStyles.CreateSidebarButton("📅  الحجوزات", (s, e) => { ShowPanel(pnlAppointments); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadAppointments(); });
            var btnSpecs = AppStyles.CreateSidebarButton("🏥  التخصصات", (s, e) => { ShowPanel(pnlSpecs); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadSpecs(); });
            var btnDoctors = AppStyles.CreateSidebarButton("👨‍⚕️  الأطباء", (s, e) => { ShowPanel(pnlDoctors); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadDoctors(); });
            var btnDash = AppStyles.CreateSidebarButton("📊  لوحة التحكم", (s, e) => { ShowPanel(pnlDashboard); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadDashboard(); });

            sidebar.Controls.AddRange(new Control[] { btnLogout, btnPatients, btnAppts, btnSpecs, btnDoctors, btnDash });
            btnDash.BackColor = AppStyles.SidebarActive;
            Controls.Add(sidebar);
        }

        void BuildContent()
        {
            contentPanel = new Panel { BackColor = AppStyles.BgColor, Padding = new Padding(30, 20, 30, 20) };
            Controls.Add(contentPanel);

            pnlDashboard = BuildDashboardPanel();
            pnlDoctors = BuildCrudPanel("إدارة الأطباء", out dgvDoctors, new[] {
                ("➕ إضافة دكتور", AppStyles.Primary, new EventHandler((s,e) => { new AddDoctorDialog().ShowDialog(); LoadDoctors(); })),
                ("✏️ تعديل", AppStyles.Warning, new EventHandler((s,e) => EditDoctor())),
                ("🗑️ حذف", AppStyles.Danger, new EventHandler((s,e) => DeleteDoctor())),
                ("📊 Excel", AppStyles.Accent, new EventHandler((s,e) => ReportExporter.ExportToExcel(dgvDoctors, "الأطباء"))),
                ("📄 PDF", AppStyles.PrimaryDark, new EventHandler((s,e) => ReportExporter.ExportToPdf(dgvDoctors, "الأطباء")))
            });
            pnlSpecs = BuildCrudPanel("إدارة التخصصات", out dgvSpecs, new[] {
                ("➕ إضافة تخصص", AppStyles.Primary, new EventHandler((s,e) => AddSpec())),
                ("✏️ تعديل", AppStyles.Warning, new EventHandler((s,e) => EditSpec())),
                ("🗑️ حذف", AppStyles.Danger, new EventHandler((s,e) => DeleteSpec()))
            });
            pnlAppointments = BuildCrudPanel("جميع الحجوزات", out dgvAppointments, new[] {
                ("📊 Excel", AppStyles.Accent, new EventHandler((s,e) => ReportExporter.ExportToExcel(dgvAppointments, "الحجوزات"))),
                ("📄 PDF", AppStyles.PrimaryDark, new EventHandler((s,e) => ReportExporter.ExportToPdf(dgvAppointments, "الحجوزات")))
            });
            pnlPatients = BuildPatientsPanel();

            contentPanel.Controls.AddRange(new[] { pnlDashboard, pnlDoctors, pnlSpecs, pnlAppointments, pnlPatients });
        }

        void ShowPanel(Panel p)
        {
            foreach (Control c in contentPanel.Controls) c.Visible = false;
            p.Visible = true;
            p.BringToFront();
        }

        Panel BuildCrudPanel(string title, out DataGridView dgv, (string text, Color color, EventHandler click)[] buttons)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = title, Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            var toolBar = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            foreach (var b in buttons) toolBar.Controls.Add(AppStyles.CreateActionButton(b.text, b.color, b.click));
            headerPnl.Controls.AddRange(new Control[] { toolBar, lblTitle });

            dgv = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgv);
            pnl.Controls.AddRange(new Control[] { dgv, headerPnl });
            return pnl;
        }

        Panel BuildDashboardPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "لوحة التحكم", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            dashCardsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            headerPnl.Controls.AddRange(new Control[] { dashCardsPanel, lblTitle });
            pnl.Controls.Add(headerPnl);
            pnl.Resize += (s, e) => LoadDashboard();
            return pnl;
        }

        void LoadDashboard()
        {
            if (!pnlDashboard.Visible) return;
            try
            {
                dashCardsPanel.Controls.Clear();
                int dc = DbHelper.CountDoctors(), pc = DbHelper.CountPatients(), ac = DbHelper.CountAppointments(), tc = DbHelper.CountTodayAppt();
                int totalWidth = dashCardsPanel.Width - 30;
                int cardWidth = (totalWidth - 45) / 4;
                if (cardWidth < 150) cardWidth = 150;
                dashCardsPanel.Controls.Add(AppStyles.CreateCard("عدد الأطباء", dc.ToString(), AppStyles.Primary, 0, 0, cardWidth));
                dashCardsPanel.Controls.Add(AppStyles.CreateCard("عدد المرضى", pc.ToString(), AppStyles.Accent, 0, 0, cardWidth));
                dashCardsPanel.Controls.Add(AppStyles.CreateCard("إجمالي الحجوزات", ac.ToString(), AppStyles.Warning, 0, 0, cardWidth));
                dashCardsPanel.Controls.Add(AppStyles.CreateCard("حجوزات اليوم", tc.ToString(), AppStyles.Danger, 0, 0, cardWidth));
            }
            catch { }
        }

        void LoadDoctors()
        {
            var docs = DbHelper.GetAllDoctors();
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = docs.Select(d => new { d.Id, الاسم = d.Name, البريد = d.Email, التخصص = d.SpecializationName, الرسوم = d.Fees }).ToList();
            if (dgvDoctors.Columns["Id"] is DataGridViewColumn doctorsIdColumn) doctorsIdColumn.Visible = false;
        }

        void EditDoctor()
        {
            if (dgvDoctors.SelectedRows.Count == 0) return;
            if (!TryGetSelectedInt(dgvDoctors, "Id", out int id)) return;
            var doc = DbHelper.GetAllDoctors().FirstOrDefault(d => d.Id == id);
            if (doc != null) { new AddDoctorDialog(doc).ShowDialog(); LoadDoctors(); }
        }

        void DeleteDoctor()
        {
            if (dgvDoctors.SelectedRows.Count == 0) return;
            if (MessageBox.Show("هل أنت متأكد من حذف هذا الدكتور؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!TryGetSelectedInt(dgvDoctors, "Id", out int id)) return;
                if (DbHelper.DeleteDoctor(id)) LoadDoctors();
                else MessageBox.Show("فشل الحذف - قد يكون مرتبط بحجوزات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadSpecs()
        {
            var specs = DbHelper.GetAllSpecializations();
            dgvSpecs.DataSource = null;
            dgvSpecs.DataSource = specs.Select(s => new { s.Id, التخصص = s.Name }).ToList();
            if (dgvSpecs.Columns["Id"] is DataGridViewColumn specsIdColumn) specsIdColumn.Visible = false;
        }

        void AddSpec()
        {
            string? name = Microsoft.VisualBasic.Interaction.InputBox("أدخل اسم التخصص:", "إضافة تخصص");
            if (!string.IsNullOrWhiteSpace(name)) { DbHelper.AddSpecialization(name); LoadSpecs(); }
        }

        void EditSpec()
        {
            if (dgvSpecs.SelectedRows.Count == 0) return;
            if (!TryGetSelectedInt(dgvSpecs, "Id", out int id)) return;
            string old = dgvSpecs.SelectedRows[0].Cells["التخصص"].Value?.ToString() ?? "";
            string? name = Microsoft.VisualBasic.Interaction.InputBox("تعديل اسم التخصص:", "تعديل", old);
            if (!string.IsNullOrWhiteSpace(name)) { DbHelper.UpdateSpecialization(id, name); LoadSpecs(); }
        }

        void DeleteSpec()
        {
            if (dgvSpecs.SelectedRows.Count == 0) return;
            if (MessageBox.Show("هل أنت متأكد من حذف هذا التخصص؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (!TryGetSelectedInt(dgvSpecs, "Id", out int id)) return;
                if (DbHelper.DeleteSpecialization(id)) LoadSpecs();
                else MessageBox.Show("فشل الحذف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadAppointments()
        {
            var appts = DbHelper.GetAllAppointments();
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = appts.Select(a => new { a.Id, المريض = a.PatientName, الدكتور = a.DoctorName, التخصص = a.SpecializationName, التاريخ = a.AppointmentDate.ToString("yyyy-MM-dd"), الوقت = a.AppointmentTime.ToString(@"hh\:mm"), الحالة = a.Status }).ToList();
            if (dgvAppointments.Columns["Id"] is DataGridViewColumn appointmentsIdColumn) appointmentsIdColumn.Visible = false;
        }

        Panel BuildPatientsPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "جميع المرضى", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            var lblHint = new Label { Text = "💡 دبل كليك على المريض لعرض سجله الكامل", Font = AppStyles.SmallFont, ForeColor = AppStyles.TextMuted, Dock = DockStyle.Top, Height = 25, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 10, 0) };
            var toolBar = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            toolBar.Controls.AddRange(new Control[] { AppStyles.CreateActionButton("📊 Excel", AppStyles.Accent, (s, e) => ReportExporter.ExportToExcel(dgvPatients, "المرضى")), AppStyles.CreateActionButton("📄 PDF", AppStyles.PrimaryDark, (s, e) => ReportExporter.ExportToPdf(dgvPatients, "المرضى")) });
            headerPnl.Controls.AddRange(new Control[] { toolBar, lblHint, lblTitle });

            dgvPatients = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvPatients);
            dgvPatients.CellDoubleClick += DgvPatients_CellDoubleClick;
            pnl.Controls.AddRange(new Control[] { dgvPatients, headerPnl });
            return pnl;
        }

        void LoadPatients()
        {
            var pats = DbHelper.GetAllPatients();
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = pats.Select(p => new { p.Id, الاسم = p.FullName, البريد = p.Email, الهاتف = p.Phone, الجنس = p.Gender, العمر = p.Age }).ToList();
            if (dgvPatients.Columns["Id"] is DataGridViewColumn patientsIdColumn) patientsIdColumn.Visible = false;
        }

        void DgvPatients_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPatients.Rows.Count) return;
            if (!TryGetRowInt(dgvPatients.Rows[e.RowIndex], "Id", out int patientId)) return;
            string patientName = dgvPatients.Rows[e.RowIndex].Cells["الاسم"].Value?.ToString() ?? "";
            new PatientHistoryDialog(patientId, patientName).ShowDialog();
        }
        static bool TryGetSelectedInt(DataGridView dgv, string columnName, out int value)
        {
            value = 0;
            if (dgv.SelectedRows.Count == 0) return false;
            return TryGetRowInt(dgv.SelectedRows[0], columnName, out value);
        }

        static bool TryGetRowInt(DataGridViewRow row, string columnName, out int value)
        {
            value = 0;
            if (row.DataGridView == null || !row.DataGridView.Columns.Contains(columnName)) return false;
            var rawValue = row.Cells[columnName].Value;
            return rawValue != null && int.TryParse(rawValue.ToString(), out value);
        }
    }
}
