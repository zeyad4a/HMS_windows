using HMS_WinForms.Database;
using HMS_WinForms.Helpers;

namespace HMS_WinForms.Forms
{
    public class RegisterForm : Form
    {
        private TextBox txtName, txtEmail, txtPassword, txtPhone, txtAge;
        private ComboBox cmbGender;

        public RegisterForm()
        {
            Text = "تسجيل حساب مريض جديد";
            Size = new Size(500, 550);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.White;

            var lblTitle = new Label { Text = "تسجيل حساب جديد", Font = AppStyles.TitleFont, ForeColor = AppStyles.Primary, Location = new Point(30, 20), AutoSize = true };

            int y = 70, gap = 55;
            var lblName = new Label { Text = "الاسم الكامل", Font = AppStyles.RegularFont, Location = new Point(30, y), AutoSize = true };
            txtName = new TextBox { Location = new Point(30, y + 25), Size = new Size(420, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.Yes };

            y += gap + 15;
            var lblEmail = new Label { Text = "البريد الإلكتروني", Font = AppStyles.RegularFont, Location = new Point(30, y), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(30, y + 25), Size = new Size(420, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.No };

            y += gap + 15;
            var lblPass = new Label { Text = "كلمة المرور", Font = AppStyles.RegularFont, Location = new Point(30, y), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(30, y + 25), Size = new Size(420, 30), Font = AppStyles.RegularFont, UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle };

            y += gap + 15;
            var lblPhone = new Label { Text = "رقم الهاتف", Font = AppStyles.RegularFont, Location = new Point(30, y), AutoSize = true };
            txtPhone = new TextBox { Location = new Point(30, y + 25), Size = new Size(200, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.No };

            var lblGender = new Label { Text = "الجنس", Font = AppStyles.RegularFont, Location = new Point(250, y), AutoSize = true };
            cmbGender = new ComboBox { Location = new Point(250, y + 25), Size = new Size(200, 30), Font = AppStyles.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new[] { "ذكر", "أنثى" });
            cmbGender.SelectedIndex = 0;

            y += gap + 15;
            var lblAge = new Label { Text = "العمر", Font = AppStyles.RegularFont, Location = new Point(30, y), AutoSize = true };
            txtAge = new TextBox { Location = new Point(30, y + 25), Size = new Size(100, 30), Font = AppStyles.RegularFont, BorderStyle = BorderStyle.FixedSingle };

            y += gap + 20;
            var btnRegister = new Button
            {
                Text = "تسجيل", Location = new Point(30, y), Size = new Size(420, 45),
                Font = AppStyles.BtnFont, BackColor = AppStyles.Primary, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            Controls.AddRange(new Control[] { lblTitle, lblName, txtName, lblEmail, txtEmail, lblPass, txtPassword, lblPhone, txtPhone, lblGender, cmbGender, lblAge, txtAge, btnRegister });
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم والبريد وكلمة المرور على الأقل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int age = 0;
            if (!string.IsNullOrWhiteSpace(txtAge.Text) && (!int.TryParse(txtAge.Text, out age) || age < 0))
            {
                MessageBox.Show("يرجى إدخال عمر صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DbHelper.RegisterPatient(txtName.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text, txtPhone.Text.Trim(), cmbGender.Text, age))
            {
                MessageBox.Show("تم التسجيل بنجاح! يمكنك الآن تسجيل الدخول", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
                MessageBox.Show("فشل التسجيل - قد يكون البريد مستخدم مسبقًا", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
