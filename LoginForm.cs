using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class LoginForm : BaseForm
    {
        protected override string ScreenTitle { get { return "تسجيل الدخول"; } }

        private TextBox txtUser;
        private TextBox txtPass;

        public LoginForm()
        {
            Text = ScreenTitle;
            Width = 420;
            Height = 320;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "نظام تحويل العملات",
                Left = 60, Top = 25, Width = 300, Height = 40,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblUser = new Label { Text = "اسم المستخدم:", Left = 40, Top = 95, Width = 110 };
            txtUser = new TextBox { Left = 160, Top = 92, Width = 200 };

            Label lblPass = new Label { Text = "كلمة المرور:", Left = 40, Top = 145, Width = 110 };
            txtPass = new TextBox { Left = 160, Top = 142, Width = 200, UseSystemPasswordChar = true };

            Button btnLogin = new Button { Text = "تسجيل الدخول", Left = 160, Top = 200, Width = 200, Height = 42 };
            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;

            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "Admin" && txtPass.Text == "123")
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.");
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}
