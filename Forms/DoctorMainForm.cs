using HMS_WinForms.Database;
using HMS_WinForms.Helpers;
using HMS_WinForms.Models;

namespace HMS_WinForms.Forms
{
    public class DoctorMainForm : Form
    {
        private const int SidebarWidth = 220;
        private Panel sidebar = null!, contentPanel = null!;
        private Panel pnlDashboard = null!, pnlAppointments = null!, pnlMedRecord = null!;
        private DataGridView dgvTodayAppts = null!, dgvAllAppts = null!, dgvConfirmedAppts = null!;
        private FlowLayoutPanel dashCardsPanel = null!;
        private Doctor currentDoc;

        public DoctorMainForm(Doctor doc)
        {
            currentDoc = doc;
            Text = $"لوحة تحكم الدكتور - {doc.Name}";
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
            var lblUser = new Label { Text = $"{currentDoc.Name}\n{currentDoc.SpecializationName}", Dock = DockStyle.Top, Height = 70, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, BackColor = AppStyles.PrimaryDark };
            sidebar.Controls.Add(lblUser);

            var btnLogout = AppStyles.CreateSidebarButton("🚪  تسجيل خروج", (s, e) => Close());
            var btnMR = AppStyles.CreateSidebarButton("📝  كتابة سجل طبي", (s, e) => { ShowPanel(pnlMedRecord); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadConfirmedAppts(); });
            var btnAppts = AppStyles.CreateSidebarButton("📅  حجوزاتي", (s, e) => { ShowPanel(pnlAppointments); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadAllAppts(); });
            var btnDash = AppStyles.CreateSidebarButton("📊  لوحة التحكم", (s, e) => { ShowPanel(pnlDashboard); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadDashboard(); });

            sidebar.Controls.AddRange(new Control[] { btnLogout, btnMR, btnAppts, btnDash });
            btnDash.BackColor = AppStyles.SidebarActive;
            Controls.Add(sidebar);
        }

        void BuildContent()
        {
            contentPanel = new Panel { BackColor = AppStyles.BgColor, Padding = new Padding(30, 20, 30, 20) };
            Controls.Add(contentPanel);

            pnlDashboard = BuildDashPanel();
            pnlAppointments = BuildApptsPanel();
            pnlMedRecord = BuildMedRecordPanel();

            contentPanel.Controls.AddRange(new[] { pnlDashboard, pnlAppointments, pnlMedRecord });
        }

        void ShowPanel(Panel p)
        {
            foreach (Control c in contentPanel.Controls) c.Visible = false;
            p.Visible = true;
            p.BringToFront();
        }

        Panel BuildDashPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 230, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "لوحة التحكم", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            dashCardsPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 140, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            var lblToday = new Label { Text = "حجوزات اليوم", Font = AppStyles.SubtitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 10, 0) };
            headerPnl.Controls.AddRange(new Control[] { lblToday, dashCardsPanel, lblTitle });

            dgvTodayAppts = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvTodayAppts);
            pnl.Controls.AddRange(new Control[] { dgvTodayAppts, headerPnl });
            pnl.Resize += (s, e) => LoadDashboard();
            return pnl;
        }

        void LoadDashboard()
        {
            if (!pnlDashboard.Visible) return;
            try
            {
                dashCardsPanel.Controls.Clear();
                int today = DbHelper.GetTodayApptByDoctor(currentDoc.Id).Count;
                int patients = DbHelper.CountPatientsByDoc(currentDoc.Id);
                int pending = DbHelper.CountPendingByDoc(currentDoc.Id);
                int totalWidth = dashCardsPanel.Width - 30;
                int cardWidth = (totalWidth - 30) / 3;
                if (cardWidth < 150) cardWidth = 150;
                dashCardsPanel.Controls.AddRange(new Control[] { AppStyles.CreateCard("حجوزات اليوم", today.ToString(), AppStyles.Primary, 0, 0, cardWidth), AppStyles.CreateCard("إجمالي مرضاي", patients.ToString(), AppStyles.Accent, 0, 0, cardWidth), AppStyles.CreateCard("حجوزات معلقة", pending.ToString(), AppStyles.Warning, 0, 0, cardWidth) });

                var todayAppts = DbHelper.GetTodayApptByDoctor(currentDoc.Id);
                dgvTodayAppts.DataSource = null;
                dgvTodayAppts.DataSource = todayAppts.Select(a => new { a.Id, المريض = a.PatientName, الوقت = a.AppointmentTime.ToString(@"hh\:mm"), الحالة = a.Status }).ToList();
                if (dgvTodayAppts.Columns["Id"] is DataGridViewColumn todayIdColumn) todayIdColumn.Visible = false;
            }
            catch { }
        }

        Panel BuildApptsPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "حجوزاتي", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            var toolBar = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            toolBar.Controls.AddRange(new Control[] { AppStyles.CreateActionButton("✅ قبول", AppStyles.Accent, (s, e) => UpdateStatus("مؤكد")), AppStyles.CreateActionButton("❌ رفض", AppStyles.Danger, (s, e) => UpdateStatus("ملغي")), AppStyles.CreateActionButton("📊 Excel", AppStyles.Primary, (s, e) => ReportExporter.ExportToExcel(dgvAllAppts, "حجوزاتي")), AppStyles.CreateActionButton("📄 PDF", AppStyles.PrimaryDark, (s, e) => ReportExporter.ExportToPdf(dgvAllAppts, "حجوزاتي")) });
            headerPnl.Controls.AddRange(new Control[] { toolBar, lblTitle });

            dgvAllAppts = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvAllAppts);
            pnl.Controls.AddRange(new Control[] { dgvAllAppts, headerPnl });
            return pnl;
        }

        void LoadAllAppts()
        {
            var appts = DbHelper.GetApptByDoctor(currentDoc.Id);
            dgvAllAppts.DataSource = null;
            dgvAllAppts.DataSource = appts.Select(a => new { a.Id, المريض = a.PatientName, التاريخ = a.AppointmentDate.ToString("yyyy-MM-dd"), الوقت = a.AppointmentTime.ToString(@"hh\:mm"), الحالة = a.Status }).ToList();
            if (dgvAllAppts.Columns["Id"] is DataGridViewColumn allIdColumn) allIdColumn.Visible = false;
        }

        void UpdateStatus(string status)
        {
            if (dgvAllAppts.SelectedRows.Count == 0) { MessageBox.Show("اختر حجز أولاً", "تنبيه"); return; }
            if (!TryGetSelectedInt(dgvAllAppts, "Id", out int id)) return;
            DbHelper.UpdateApptStatus(id, status);
            LoadAllAppts();
        }

        Panel BuildMedRecordPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "كتابة سجل طبي", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            var lblInfo = new Label { Text = "اختر حجز مؤكد من القائمة ثم اضغط \"كتابة سجل\"", Font = AppStyles.RegularFont, ForeColor = AppStyles.TextMuted, Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 10, 0) };
            var toolBar = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            toolBar.Controls.Add(AppStyles.CreateActionButton("📝 كتابة سجل طبي", AppStyles.Primary, (s, e) => WriteMedRecord()));
            headerPnl.Controls.AddRange(new Control[] { toolBar, lblInfo, lblTitle });

            dgvConfirmedAppts = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvConfirmedAppts);
            pnl.Controls.AddRange(new Control[] { dgvConfirmedAppts, headerPnl });
            return pnl;
        }

        void LoadConfirmedAppts()
        {
            var appts = DbHelper.GetApptByDoctor(currentDoc.Id).Where(a => a.Status == "مؤكد").ToList();
            dgvConfirmedAppts.DataSource = null;
            dgvConfirmedAppts.DataSource = appts.Select(a => new { a.Id, a.PatientId, المريض = a.PatientName, التاريخ = a.AppointmentDate.ToString("yyyy-MM-dd"), الوقت = a.AppointmentTime.ToString(@"hh\:mm") }).ToList();
            if (dgvConfirmedAppts.Columns["Id"] is DataGridViewColumn confirmedIdColumn) confirmedIdColumn.Visible = false;
            if (dgvConfirmedAppts.Columns["PatientId"] is DataGridViewColumn patientIdColumn) patientIdColumn.Visible = false;
        }

        void WriteMedRecord()
        {
            if (dgvConfirmedAppts.SelectedRows.Count == 0) { MessageBox.Show("اختر حجز أولاً", "تنبيه"); return; }
            if (!TryGetSelectedInt(dgvConfirmedAppts, "Id", out int apptId)) return;
            if (!TryGetSelectedInt(dgvConfirmedAppts, "PatientId", out int patientId)) return;
            string patName = dgvConfirmedAppts.SelectedRows[0].Cells["المريض"].Value?.ToString() ?? "";
            new WriteMedicalRecordDialog(apptId, patientId, currentDoc.Id, patName, currentDoc.Name).ShowDialog();
        }
        static bool TryGetSelectedInt(DataGridView dgv, string columnName, out int value)
        {
            value = 0;
            if (dgv.SelectedRows.Count == 0) return false;
            var row = dgv.SelectedRows[0];
            if (row.DataGridView == null || !row.DataGridView.Columns.Contains(columnName)) return false;
            var rawValue = row.Cells[columnName].Value;
            return rawValue != null && int.TryParse(rawValue.ToString(), out value);
        }
    }
}
