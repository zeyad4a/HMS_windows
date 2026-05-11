using HMS_WinForms.Database;
using HMS_WinForms.Helpers;
using HMS_WinForms.Models;

namespace HMS_WinForms.Forms
{
    public class PatientMainForm : Form
    {
        private const int SidebarWidth = 220;
        private Panel sidebar = null!, contentPanel = null!;
        private Panel pnlDashboard = null!, pnlBook = null!, pnlMyAppts = null!, pnlRecords = null!, pnlProfile = null!;
        private DataGridView dgvUpcoming = null!, dgvMyAppts = null!, dgvRecords = null!;
        private FlowLayoutPanel dashCardsPanel = null!;
        private Patient currentPat;

        private ComboBox cmbSpec = null!, cmbDoctor = null!;
        private DateTimePicker dtpDate = null!, dtpTime = null!;
        private Label lblFees = null!;
        private TextBox txtName = null!, txtPhone = null!, txtAge = null!, txtPassword = null!;
        private ComboBox cmbGender = null!;

        public PatientMainForm(Patient pat)
        {
            currentPat = pat;
            Text = $"حسابي - {pat.FullName}";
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
            var lblUser = new Label { Text = $"مرحبًا\n{currentPat.FullName}", Dock = DockStyle.Top, Height = 70, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, BackColor = AppStyles.PrimaryDark };
            sidebar.Controls.Add(lblUser);

            var btnLogout = AppStyles.CreateSidebarButton("🚪  تسجيل خروج", (s, e) => Close());
            var btnProfile = AppStyles.CreateSidebarButton("👤  تعديل بياناتي", (s, e) => { ShowPanel(pnlProfile); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadProfile(); });
            var btnRecords = AppStyles.CreateSidebarButton("📋  سجلاتي الطبية", (s, e) => { ShowPanel(pnlRecords); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadRecords(); });
            var btnMyAppts = AppStyles.CreateSidebarButton("📅  حجوزاتي", (s, e) => { ShowPanel(pnlMyAppts); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadMyAppts(); });
            var btnBook = AppStyles.CreateSidebarButton("➕  حجز موعد جديد", (s, e) => { ShowPanel(pnlBook); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadBookingData(); });
            var btnDash = AppStyles.CreateSidebarButton("📊  لوحة التحكم", (s, e) => { ShowPanel(pnlDashboard); AppStyles.SetActiveSidebarButton((Button)s!, sidebar); LoadDashboard(); });

            sidebar.Controls.AddRange(new Control[] { btnLogout, btnProfile, btnRecords, btnMyAppts, btnBook, btnDash });
            btnDash.BackColor = AppStyles.SidebarActive;
            Controls.Add(sidebar);
        }

        void BuildContent()
        {
            contentPanel = new Panel { BackColor = AppStyles.BgColor, Padding = new Padding(30, 20, 30, 20) };
            Controls.Add(contentPanel);

            pnlDashboard = BuildDashPanel();
            pnlBook = BuildBookPanel();
            pnlMyAppts = BuildMyApptsPanel();
            pnlRecords = BuildRecordsPanel();
            pnlProfile = BuildProfilePanel();

            contentPanel.Controls.AddRange(new[] { pnlDashboard, pnlBook, pnlMyAppts, pnlRecords, pnlProfile });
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
            var lblTitle = new Label { Text = $"مرحبًا {currentPat.FullName}", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            dashCardsPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 140, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            var lblSub = new Label { Text = "حجوزاتي القادمة", Font = AppStyles.SubtitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 10, 0) };
            headerPnl.Controls.AddRange(new Control[] { lblSub, dashCardsPanel, lblTitle });

            dgvUpcoming = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvUpcoming);
            pnl.Controls.AddRange(new Control[] { dgvUpcoming, headerPnl });
            pnl.Resize += (s, e) => LoadDashboard();
            return pnl;
        }

        void LoadDashboard()
        {
            if (!pnlDashboard.Visible) return;
            try
            {
                dashCardsPanel.Controls.Clear();
                int upcoming = DbHelper.CountUpcomingByPat(currentPat.Id);
                int records = DbHelper.CountMRByPat(currentPat.Id);
                int totalWidth = dashCardsPanel.Width - 30;
                int cardWidth = (totalWidth - 15) / 2;
                if (cardWidth > 350) cardWidth = 350;
                if (cardWidth < 150) cardWidth = 150;
                dashCardsPanel.Controls.AddRange(new Control[] { AppStyles.CreateCard("حجوزاتي القادمة", upcoming.ToString(), AppStyles.Primary, 0, 0, cardWidth), AppStyles.CreateCard("سجلاتي الطبية", records.ToString(), AppStyles.Accent, 0, 0, cardWidth) });

                var appts = DbHelper.GetApptByPatient(currentPat.Id).Where(a => a.AppointmentDate >= DateTime.Today && a.Status != "ملغي").ToList();
                dgvUpcoming.DataSource = null;
                dgvUpcoming.DataSource = appts.Select(a => new { الدكتور = a.DoctorName, التخصص = a.SpecializationName, التاريخ = a.AppointmentDate.ToString("yyyy-MM-dd"), الوقت = a.AppointmentTime.ToString(@"hh\:mm"), الحالة = a.Status }).ToList();
            }
            catch { }
        }

        Panel BuildBookPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false, AutoScroll = true };
            var lblTitle = new Label { Text = "حجز موعد جديد", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };

            // FlowLayoutPanel for responsive centered form
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(20), AutoScroll = true };

            var l1 = new Label { Text = "اختر التخصص", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 10, 0, 5) };
            cmbSpec = new ComboBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSpec.SelectedIndexChanged += (s, e) => LoadDoctorsBySpec();

            var l2 = new Label { Text = "اختر الدكتور", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            cmbDoctor = new ComboBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDoctor.SelectedIndexChanged += (s, e) => UpdateFees();
            lblFees = new Label { Text = "الرسوم: --", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = AppStyles.Primary, AutoSize = true, Margin = new Padding(0, 5, 0, 0) };

            var l3 = new Label { Text = "تاريخ الموعد", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            dtpDate = new DateTimePicker { Size = new Size(400, 35), Font = AppStyles.RegularFont, Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };

            var l4 = new Label { Text = "وقت الموعد", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            dtpTime = new DateTimePicker { Size = new Size(400, 35), Font = AppStyles.RegularFont, Format = DateTimePickerFormat.Time, ShowUpDown = true };

            var btnBook = new Button
            {
                Text = "تأكيد الحجز", Size = new Size(400, 50), Margin = new Padding(0, 30, 0, 0),
                Font = AppStyles.BtnFont, BackColor = AppStyles.Primary, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            flow.Controls.AddRange(new Control[] { l1, cmbSpec, l2, cmbDoctor, lblFees, l3, dtpDate, l4, dtpTime, btnBook });

            pnl.Controls.AddRange(new Control[] { flow, lblTitle });
            return pnl;
        }

        void LoadBookingData()
        {
            var specs = DbHelper.GetAllSpecializations();
            cmbSpec.DataSource = specs;
            cmbSpec.DisplayMember = "Name";
            cmbSpec.ValueMember = "Id";
        }

        void LoadDoctorsBySpec()
        {
            if (cmbSpec.SelectedValue is int specId)
            {
                var docs = DbHelper.GetDoctorsBySpec(specId);
                cmbDoctor.DataSource = docs;
                cmbDoctor.DisplayMember = "Name";
                cmbDoctor.ValueMember = "Id";
                UpdateFees();
            }
            else
            {
                cmbDoctor.DataSource = null;
                UpdateFees();
            }
        }

        void UpdateFees()
        {
            if (cmbDoctor.SelectedItem is Doctor doc)
                lblFees.Text = $"الرسوم: {doc.Fees} جنيه";
            else
                lblFees.Text = "الرسوم: --";
        }

        void BtnBook_Click(object? sender, EventArgs e)
        {
            if (cmbDoctor.SelectedItem is not Doctor doc) { MessageBox.Show("اختر دكتور أولاً", "تنبيه"); return; }
            var date = dtpDate.Value.Date;
            var time = dtpTime.Value.TimeOfDay;
            if (DbHelper.BookAppointment(currentPat.Id, doc.Id, date, time))
                MessageBox.Show("تم حجز الموعد بنجاح! في انتظار تأكيد الدكتور", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else MessageBox.Show("فشل الحجز", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        Panel BuildMyApptsPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "حجوزاتي", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            var toolBar = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            toolBar.Controls.AddRange(new Control[] { AppStyles.CreateActionButton("❌ إلغاء الحجز", AppStyles.Danger, (s, e) => CancelAppt()), AppStyles.CreateActionButton("📊 Excel", AppStyles.Accent, (s, e) => ReportExporter.ExportToExcel(dgvMyAppts, "حجوزاتي")), AppStyles.CreateActionButton("📄 PDF", AppStyles.PrimaryDark, (s, e) => ReportExporter.ExportToPdf(dgvMyAppts, "حجوزاتي")) });
            headerPnl.Controls.AddRange(new Control[] { toolBar, lblTitle });

            dgvMyAppts = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvMyAppts);
            pnl.Controls.AddRange(new Control[] { dgvMyAppts, headerPnl });
            return pnl;
        }

        void LoadMyAppts()
        {
            var appts = DbHelper.GetApptByPatient(currentPat.Id);
            dgvMyAppts.DataSource = null;
            dgvMyAppts.DataSource = appts.Select(a => new { a.Id, الدكتور = a.DoctorName, التخصص = a.SpecializationName, التاريخ = a.AppointmentDate.ToString("yyyy-MM-dd"), الوقت = a.AppointmentTime.ToString(@"hh\:mm"), الحالة = a.Status }).ToList();
            if (dgvMyAppts.Columns["Id"] is DataGridViewColumn apptsIdColumn) apptsIdColumn.Visible = false;
        }

        void CancelAppt()
        {
            if (dgvMyAppts.SelectedRows.Count == 0) return;
            if (MessageBox.Show("هل تريد إلغاء هذا الحجز؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!TryGetSelectedInt(dgvMyAppts, "Id", out int id)) return;
                DbHelper.UpdateApptStatus(id, "ملغي");
                LoadMyAppts();
            }
        }

        Panel BuildRecordsPanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false };
            var headerPnl = new Panel { Dock = DockStyle.Top, Height = 125, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "سجلاتي الطبية", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };
            var lblHint = new Label { Text = "💡 دبل كليك على السجل لعرض التقرير الكامل وتصديره PDF", Font = AppStyles.SmallFont, ForeColor = AppStyles.TextMuted, Dock = DockStyle.Top, Height = 25, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 10, 0) };
            var toolBar = new FlowLayoutPanel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.Yes, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(5) };
            toolBar.Controls.AddRange(new Control[] { AppStyles.CreateActionButton("📊 Excel", AppStyles.Accent, (s, e) => ReportExporter.ExportToExcel(dgvRecords, "سجلاتي الطبية")), AppStyles.CreateActionButton("📄 PDF", AppStyles.PrimaryDark, (s, e) => ReportExporter.ExportToPdf(dgvRecords, "سجلاتي الطبية")) });
            headerPnl.Controls.AddRange(new Control[] { toolBar, lblHint, lblTitle });

            dgvRecords = new DataGridView { Dock = DockStyle.Fill };
            AppStyles.StyleDataGridView(dgvRecords);
            dgvRecords.CellDoubleClick += DgvRecords_CellDoubleClick;
            pnl.Controls.AddRange(new Control[] { dgvRecords, headerPnl });
            return pnl;
        }

        void LoadRecords()
        {
            var recs = DbHelper.GetMRByPatient(currentPat.Id);
            dgvRecords.DataSource = null;
            dgvRecords.DataSource = recs.Select(r => new { r.Id, الدكتور = r.DoctorName, التشخيص = r.Diagnosis, العلاج = r.Treatment, ملاحظات = r.Notes, التاريخ = r.CreatedAt.ToString("yyyy-MM-dd") }).ToList();
            if (dgvRecords.Columns["Id"] is DataGridViewColumn recordsIdColumn) recordsIdColumn.Visible = false;
        }

        void DgvRecords_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvRecords.Rows.Count) return;
            var row = dgvRecords.Rows[e.RowIndex];
            string doctor = row.Cells["الدكتور"].Value?.ToString() ?? "";
            string diagnosis = row.Cells["التشخيص"].Value?.ToString() ?? "";
            string treatment = row.Cells["العلاج"].Value?.ToString() ?? "";
            string notes = row.Cells["ملاحظات"].Value?.ToString() ?? "";
            string date = row.Cells["التاريخ"].Value?.ToString() ?? "";
            new MedicalReportDialog(currentPat.FullName, doctor, diagnosis, treatment, notes, date).ShowDialog();
        }

        Panel BuildProfilePanel()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Visible = false, AutoScroll = true };
            var lblTitle = new Label { Text = "تعديل بياناتي", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, Dock = DockStyle.Top, Height = 45, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 5, 10, 0) };

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(20), AutoScroll = true };

            var l1 = new Label { Text = "الاسم الكامل", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 10, 0, 5) };
            txtName = new TextBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            var l2 = new Label { Text = "رقم الهاتف", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            txtPhone = new TextBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            var l3 = new Label { Text = "الجنس", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            cmbGender = new ComboBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new[] { "ذكر", "أنثى" });

            var l4 = new Label { Text = "العمر", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            txtAge = new TextBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            var l5 = new Label { Text = "كلمة المرور", Font = AppStyles.RegularFont, AutoSize = true, Margin = new Padding(0, 15, 0, 5) };
            txtPassword = new TextBox { Size = new Size(400, 35), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            var btnSave = new Button
            {
                Text = "حفظ التعديلات", Size = new Size(400, 50), Margin = new Padding(0, 30, 0, 0),
                Font = AppStyles.BtnFont, BackColor = AppStyles.Primary, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("يرجى إدخال الاسم وكلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtAge.Text, out int age) || age < 0)
                {
                    MessageBox.Show("يرجى إدخال عمر صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (DbHelper.UpdatePatient(currentPat.Id, txtName.Text.Trim(), txtPhone.Text.Trim(), cmbGender.Text, age, txtPassword.Text))
                {
                    currentPat.FullName = txtName.Text.Trim();
                    currentPat.Phone = txtPhone.Text.Trim();
                    currentPat.Gender = cmbGender.Text;
                    currentPat.Age = age;
                    currentPat.Password = txtPassword.Text;
                    MessageBox.Show("تم تحديث البيانات بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else MessageBox.Show("فشل التحديث", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            flow.Controls.AddRange(new Control[] { l1, txtName, l2, txtPhone, l3, cmbGender, l4, txtAge, l5, txtPassword, btnSave });
            pnl.Controls.AddRange(new Control[] { flow, lblTitle });
            return pnl;
        }

        void LoadProfile()
        {
            txtName.Text = currentPat.FullName;
            txtPhone.Text = currentPat.Phone;
            txtAge.Text = currentPat.Age.ToString();
            txtPassword.Text = currentPat.Password;
            cmbGender.SelectedItem = currentPat.Gender;
            if (cmbGender.SelectedIndex < 0) cmbGender.SelectedIndex = 0;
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
