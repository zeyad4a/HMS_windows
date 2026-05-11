using HMS_WinForms.Database;
using HMS_WinForms.Helpers;

namespace HMS_WinForms.Forms
{
    public class WriteMedicalRecordDialog : Form
    {
        private TextBox txtDiagnosis, txtTreatment, txtNotes;
        private int apptId, patientId, doctorId;

        public WriteMedicalRecordDialog(int apptId, int patientId, int doctorId, string patientName, string doctorName)
        {
            this.apptId = apptId; this.patientId = patientId; this.doctorId = doctorId;
            Text = "كتابة سجل طبي";
            Size = new Size(550, 550);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.White;

            var lblTitle = new Label { Text = "كتابة سجل طبي", Font = AppStyles.SubtitleFont, ForeColor = AppStyles.Primary, Location = new Point(20, 15), AutoSize = true };
            var lblPatient = new Label { Text = $"المريض: {patientName}", Font = AppStyles.RegularFont, ForeColor = AppStyles.TextDark, Location = new Point(20, 50), AutoSize = true };
            var lblDoctor = new Label { Text = $"الدكتور: {doctorName}", Font = AppStyles.RegularFont, ForeColor = AppStyles.TextMuted, Location = new Point(20, 75), AutoSize = true };

            var l1 = new Label { Text = "التشخيص", Font = AppStyles.RegularFont, Location = new Point(20, 110), AutoSize = true };
            txtDiagnosis = new TextBox { Location = new Point(20, 135), Size = new Size(490, 80), Font = AppStyles.RegularFont, Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.Yes };

            var l2 = new Label { Text = "العلاج", Font = AppStyles.RegularFont, Location = new Point(20, 225), AutoSize = true };
            txtTreatment = new TextBox { Location = new Point(20, 250), Size = new Size(490, 80), Font = AppStyles.RegularFont, Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.Yes };

            var l3 = new Label { Text = "ملاحظات", Font = AppStyles.RegularFont, Location = new Point(20, 340), AutoSize = true };
            txtNotes = new TextBox { Location = new Point(20, 365), Size = new Size(490, 70), Font = AppStyles.RegularFont, Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.Yes };

            var btnSave = new Button
            {
                Text = "حفظ السجل", Location = new Point(20, 450), Size = new Size(490, 42),
                Font = AppStyles.BtnFont, BackColor = AppStyles.Primary, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
                {
                    MessageBox.Show("يرجى إدخال التشخيص على الأقل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (DbHelper.AddMedicalRecord(apptId, patientId, doctorId, txtDiagnosis.Text.Trim(), txtTreatment.Text.Trim(), txtNotes.Text.Trim()))
                {
                    MessageBox.Show("تم حفظ السجل الطبي بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else MessageBox.Show("فشل الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Controls.AddRange(new Control[] { lblTitle, lblPatient, lblDoctor, l1, txtDiagnosis, l2, txtTreatment, l3, txtNotes, btnSave });
        }
    }
}
