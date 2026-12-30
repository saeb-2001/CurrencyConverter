using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class LoginForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;

        public LoginForm()
        {
            Text = "Login";
            Width = 350;
            Height = 250;
            StartPosition = FormStartPosition.CenterScreen;

            Label lblUser = new Label { Text = "Username:", Left = 30, Top = 30, Width = 80 };
            txtUser = new TextBox { Left = 120, Top = 30, Width = 170 };

            Label lblPass = new Label { Text = "Password:", Left = 30, Top = 75, Width = 80 };
            txtPass = new TextBox { Left = 120, Top = 75, Width = 170, UseSystemPasswordChar = true };

            Button btnLogin = new Button { Text = "Login", Left = 120, Top = 125, Width = 170, Height = 35 };
            btnLogin.Click += BtnLogin_Click;

            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "Admin" && txtPass.Text == "123")
            {
                MainForm main = new MainForm();
                main.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }
    }
}