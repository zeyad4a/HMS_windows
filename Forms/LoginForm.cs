using HMS_WinForms.Database;
using HMS_WinForms.Helpers;

namespace HMS_WinForms.Forms
{
    public class LoginForm : Form
    {
        private ComboBox cmbRole;
        private TextBox txtEmail, txtPassword;
        private Button btnLogin;
        private LinkLabel lnkRegister;

        public LoginForm()
        {
            Text = "نظام إدارة المستشفى - تسجيل الدخول";
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = AppStyles.BgColor;

            // Left panel (branding)
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left, Width = 380, BackColor = AppStyles.Primary
            };
            leftPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using var titleFont = new Font("Segoe UI", 26, FontStyle.Bold);
                using var subFont = new Font("Segoe UI", 13);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("🏥", new Font("Segoe UI", 60), Brushes.White, new RectangleF(0, 80, leftPanel.Width, 100), sf);
                g.DrawString("نظام إدارة المستشفى", titleFont, Brushes.White, new RectangleF(0, 190, leftPanel.Width, 50), sf);
                g.DrawString("HMS - Hospital Management System", subFont, new SolidBrush(Color.FromArgb(200, 255, 255, 255)), new RectangleF(0, 250, leftPanel.Width, 40), sf);
                g.DrawString("إدارة سهلة وسريعة للمواعيد والسجلات الطبية", subFont, new SolidBrush(Color.FromArgb(180, 255, 255, 255)), new RectangleF(0, 310, leftPanel.Width, 40), sf);
            };
            Controls.Add(leftPanel);

            // Right panel (form)
            var rightPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(50, 40, 50, 40) };
            Controls.Add(rightPanel);

            var lblTitle = new Label { Text = "تسجيل الدخول", Font = AppStyles.TitleFont, ForeColor = AppStyles.TextDark, AutoSize = true, Location = new Point(50, 30) };
            rightPanel.Controls.Add(lblTitle);

            // Role
            var lblRole = new Label { Text = "نوع المستخدم", Font = AppStyles.RegularFont, ForeColor = AppStyles.TextDark, Location = new Point(50, 90), AutoSize = true };
            cmbRole = new ComboBox { Location = new Point(50, 115), Size = new Size(380, 35), Font = AppStyles.RegularFont, DropDownStyle = ComboBoxStyle.DropDownList, RightToLeft = RightToLeft.Yes };
            cmbRole.Items.AddRange(new[] { "أدمن", "دكتور", "مريض" });
            cmbRole.SelectedIndex = 0;
            rightPanel.Controls.AddRange(new Control[] { lblRole, cmbRole });

            // Email
            var lblEmail = new Label { Text = "البريد الإلكتروني / اسم المستخدم", Font = AppStyles.RegularFont, ForeColor = AppStyles.TextDark, Location = new Point(50, 165), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(50, 190), Size = new Size(380, 35), Font = AppStyles.RegularFont, RightToLeft = RightToLeft.Yes, BorderStyle = BorderStyle.FixedSingle };
            rightPanel.Controls.AddRange(new Control[] { lblEmail, txtEmail });

            // Password
            var lblPass = new Label { Text = "كلمة المرور", Font = AppStyles.RegularFont, ForeColor = AppStyles.TextDark, Location = new Point(50, 240), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(50, 265), Size = new Size(380, 35), Font = AppStyles.RegularFont, UseSystemPasswordChar = true, RightToLeft = RightToLeft.Yes, BorderStyle = BorderStyle.FixedSingle };
            rightPanel.Controls.AddRange(new Control[] { lblPass, txtPassword });

            // Login button
            btnLogin = new Button
            {
                Text = "دخول", Location = new Point(50, 330), Size = new Size(380, 45),
                Font = AppStyles.BtnFont, BackColor = AppStyles.Primary, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            rightPanel.Controls.Add(btnLogin);

            // Register link
            lnkRegister = new LinkLabel
            {
                Text = "ليس لديك حساب؟ سجل كمريض جديد", Location = new Point(50, 390),
                AutoSize = true, Font = AppStyles.RegularFont, LinkColor = AppStyles.Primary
            };
            lnkRegister.Click += (s, e) =>
            {
                var reg = new RegisterForm();
                reg.ShowDialog();
            };
            rightPanel.Controls.Add(lnkRegister);

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var pass = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("يرجى إدخال جميع البيانات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                switch (cmbRole.SelectedIndex)
                {
                    case 0: // Admin
                        var (aOk, aName) = DbHelper.AdminLogin(email, pass);
                        if (aOk) { Hide(); new AdminMainForm(aName).ShowDialog(); Show(); txtPassword.Clear(); }
                        else MessageBox.Show("بيانات الدخول غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 1: // Doctor
                        var (dOk, doc) = DbHelper.DoctorLogin(email, pass);
                        if (dOk && doc != null) { Hide(); new DoctorMainForm(doc).ShowDialog(); Show(); txtPassword.Clear(); }
                        else MessageBox.Show("بيانات الدخول غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 2: // Patient
                        var (pOk, pat) = DbHelper.PatientLogin(email, pass);
                        if (pOk && pat != null) { Hide(); new PatientMainForm(pat).ShowDialog(); Show(); txtPassword.Clear(); }
                        else MessageBox.Show("بيانات الدخول غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الاتصال بقاعدة البيانات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
