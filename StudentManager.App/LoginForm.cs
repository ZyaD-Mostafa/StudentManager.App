using System;
using System.Windows.Forms;

namespace StudentManager.App
{
    public partial class LoginForm : Form
    {
        private int _failedAttempts = 0;
        private const int MaxAttempts = 3;

        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
          
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "admin" && password == "1234")
            {
                _failedAttempts = 0;
                this.Hide();

                using (MainForm mainForm = new MainForm(username))
                {
                    mainForm.ShowDialog();
                }

                this.Close();
            }
            else
            {
                _failedAttempts++;
                int remaining = MaxAttempts - _failedAttempts;

                if (_failedAttempts >= MaxAttempts)
                {
                    btnLogin.Enabled = false;
                    MessageBox.Show("Too many failed attempts. Login button is now disabled.",
                        "Login Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Invalid username or password. {remaining} attempt(s) remaining.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
