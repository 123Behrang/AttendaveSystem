// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using Attendance.Business;
using Attendance.Data;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Attendance.UI
{
    public partial class LoginForm : Form
    {
        public string UserRole { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            this.Font = new Font("B Nazanin", 11F, FontStyle.Bold, GraphicsUnit.Point, 178);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var authService = new AuthenticationService();
            string password = txtPassword.Text;
            this.UserRole = authService.ValidatePassword(password);

            if (this.UserRole != "Invalid")
            {
                Logger.Info($"Login successful. User role: {this.UserRole}");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                Logger.Warning($"Failed login attempt with password: '{password}'");
                MessageBox.Show("رمز عبور اشتباه است!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}