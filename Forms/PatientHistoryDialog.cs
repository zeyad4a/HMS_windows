using HMS_WinForms.Database;
using HMS_WinForms.Helpers;

namespace HMS_WinForms.Forms
{
    public class PatientHistoryDialog : Form
    {
        public PatientHistoryDialog(int patientId, string patientName)
        {
            Text = $"سجل المريض: {patientName}";
            Size = new Size(1000, 700);
            MinimumSize = new Size(750, 550);
            StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = AppStyles.BgColor;

            // === Title bar ===
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.White };
            var lblTitle = new Label
            {
                Text = $"📋 سجل المريض الكامل: {patientName}",
                Font = AppStyles.TitleFont, ForeColor = AppStyles.Primary,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0), RightToLeft = RightToLeft.Yes
            };
            pnlTitle.Controls.Add(lblTitle);

            // === Main content with tabs ===
            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill, Font = AppStyles.RegularFont,
                RightToLeft = RightToLeft.Yes, RightToLeftLayout = true,
                Padding = new Point(20, 8)
            };

            // --- Tab 1: Appointments ---
            var tabAppts = new TabPage { Text = "📅  الحجوزات", BackColor = AppStyles.BgColor, RightToLeft = RightToLeft.Yes };

            var apptToolBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 45, FlowDirection = FlowDirection.RightToLeft,
                RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent, Padding = new Padding(5)
            };

            var dgvAppts = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvAppts);

            apptToolBar.Controls.Add(AppStyles.CreateActionButton("📊 تصدير Excel", AppStyles.Accent, (s, e) => ReportExporter.ExportToExcel(dgvAppts, $"حجوزات_{patientName}")));
            apptToolBar.Controls.Add(AppStyles.CreateActionButton("📄 تصدير PDF", AppStyles.PrimaryDark, (s, e) => ReportExporter.ExportToPdf(dgvAppts, $"حجوزات_{patientName}")));

            tabAppts.Controls.Add(dgvAppts);
            tabAppts.Controls.Add(apptToolBar);

            // --- Tab 2: Medical Records ---
            var tabRecords = new TabPage { Text = "📝  السجلات الطبية", BackColor = AppStyles.BgColor, RightToLeft = RightToLeft.Yes };

            var recToolBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 45, FlowDirection = FlowDirection.RightToLeft,
                RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent, Padding = new Padding(5)
            };

            var dgvRecords = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvRecords);
            dgvRecords.CellDoubleClick += (s, e) => {
                if (e.RowIndex < 0 || e.RowIndex >= dgvRecords.Rows.Count) return;
                var row = dgvRecords.Rows[e.RowIndex];
                new MedicalReportDialog(
                    patientName, 
                    row.Cells["الدكتور"].Value?.ToString() ?? "", 
                    row.Cells["التشخيص"].Value?.ToString() ?? "", 
                    row.Cells["العلاج"].Value?.ToString() ?? "", 
                    row.Cells["ملاحظات"].Value?.ToString() ?? "", 
                    row.Cells["التاريخ"].Value?.ToString() ?? ""
                ).ShowDialog();
            };

            recToolBar.Controls.Add(AppStyles.CreateActionButton("📊 تصدير Excel", AppStyles.Accent, (s, e) => ReportExporter.ExportToExcel(dgvRecords, $"سجلات_{patientName}")));
            recToolBar.Controls.Add(AppStyles.CreateActionButton("📄 تصدير PDF", AppStyles.PrimaryDark, (s, e) => ReportExporter.ExportToPdf(dgvRecords, $"سجلات_{patientName}")));

            tabRecords.Controls.Add(dgvRecords);
            tabRecords.Controls.Add(recToolBar);

            tabControl.TabPages.Add(tabAppts);
            tabControl.TabPages.Add(tabRecords);

            Controls.Add(tabControl);
            Controls.Add(pnlTitle);

            // === Load data ===
            try
            {
                var appts = DbHelper.GetApptByPatient(patientId) ?? new List<Models.Appointment>();
                dgvAppts.DataSource = appts.Select(a => new
                {
                    الدكتور = a.DoctorName,
                    التخصص = a.SpecializationName,
                    التاريخ = a.AppointmentDate.ToString("yyyy-MM-dd"),
                    الوقت = a.AppointmentTime.ToString(@"hh\:mm"),
                    الحالة = a.Status
                }).ToList();

                var records = DbHelper.GetMRByPatient(patientId) ?? new List<Models.MedicalRecord>();
                dgvRecords.DataSource = records.Select(r => new
                {
                    r.Id,
                    الدكتور = r.DoctorName,
                    التشخيص = r.Diagnosis,
                    العلاج = r.Treatment,
                    ملاحظات = r.Notes,
                    التاريخ = r.CreatedAt.ToString("yyyy-MM-dd")
                }).ToList();
                if (dgvRecords.Columns["Id"] is DataGridViewColumn recordsIdColumn) recordsIdColumn.Visible = false;

                // Update title with counts
                lblTitle.Text = $"📋  {patientName}  |  الحجوزات: {appts.Count}  |  السجلات الطبية: {records.Count}";
                tabAppts.Text = $"📅  الحجوزات ({appts.Count})";
                tabRecords.Text = $"📝  السجلات الطبية ({records.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
