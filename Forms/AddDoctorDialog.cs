using HMS_WinForms.Database;
using HMS_WinForms.Helpers;
using HMS_WinForms.Models;

namespace HMS_WinForms.Forms
{
    public class AddDoctorDialog : Form
    {
        private TextBox txtName, txtEmail, txtPassword, txtFees;
        private ComboBox cmbSpec;
        private Doctor? editDoc;

        public AddDoctorDialog(Doctor? doc = null)
        {
            editDoc = doc;
            Text = doc == null ? "إضافة دكتور جديد" : "تعديل بيانات الدكتور";
            Size = new Size(450, 450);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.White;

            var lblTitle = new Label { Text = Text, Font = AppStyles.SubtitleFont, ForeColor = AppStyles.Primary, Location = new Point(20, 15), AutoSize = true };
            int y = 55, gap = 60;

            var l1 = new Label { Text = "اسم الدكتور", Font = AppStyles.RegularFont, Location = new Point(20, y), AutoSize = true };
            txtName = new TextBox { Location = new Point(20, y + 22), Size = new Size(390, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.Yes };

            y += gap;
            var l2 = new Label { Text = "البريد الإلكتروني", Font = AppStyles.RegularFont, Location = new Point(20, y), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(20, y + 22), Size = new Size(390, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.No };

            y += gap;
            var l3 = new Label { Text = "كلمة المرور", Font = AppStyles.RegularFont, Location = new Point(20, y), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(20, y + 22), Size = new Size(390, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            y += gap;
            var l4 = new Label { Text = "التخصص", Font = AppStyles.RegularFont, Location = new Point(20, y), AutoSize = true };
            cmbSpec = new ComboBox { Location = new Point(20, y + 22), Size = new Size(200, 30), Font = AppStyles.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList };
            var l5 = new Label { Text = "الرسوم", Font = AppStyles.RegularFont, Location = new Point(240, y), AutoSize = true };
            txtFees = new TextBox { Location = new Point(240, y + 22), Size = new Size(170, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            y += gap + 10;
            var btnSave = new Button
            {
                Text = "حفظ", Location = new Point(20, y), Size = new Size(390, 42),
                Font = AppStyles.BtnFont, BackColor = AppStyles.Primary, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[] { lblTitle, l1, txtName, l2, txtEmail, l3, txtPassword, l4, cmbSpec, l5, txtFees, btnSave });

            LoadSpecs();
            if (doc != null) FillData(doc);
        }

        void LoadSpecs()
        {
            var specs = DbHelper.GetAllSpecializations();
            cmbSpec.DataSource = specs;
            cmbSpec.DisplayMember = "Name";
            cmbSpec.ValueMember = "Id";
        }

        void FillData(Doctor d)
        {
            txtName.Text = d.Name;
            txtEmail.Text = d.Email;
            txtPassword.Text = d.Password;
            txtFees.Text = d.Fees.ToString();
            if (d.SpecializationId.HasValue)
                cmbSpec.SelectedValue = d.SpecializationId.Value;
        }

        void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("يرجى إدخال جميع البيانات المطلوبة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSpec.SelectedValue is not int specId || specId <= 0)
            {
                MessageBox.Show("يرجى اختيار تخصص", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFees.Text, out decimal fees) || fees < 0)
            {
                MessageBox.Show("يرجى إدخال رسوم صحيحة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool ok;
            if (editDoc != null)
                ok = DbHelper.UpdateDoctor(editDoc.Id, txtName.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text, specId, fees);
            else
                ok = DbHelper.AddDoctor(txtName.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text, specId, fees);

            if (ok) { MessageBox.Show("تم الحفظ بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information); Close(); }
            else MessageBox.Show("فشل الحفظ - تحقق من البيانات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
