using System;
using System.Drawing;
using System.Windows.Forms;

namespace UrgooCinema
{
    public partial class SignupForm : Form
    {
        public SignupForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string email = txtEmail.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || 
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Бүх шаардлагатай талбаруудыг бөглөнө үү!", "Анхааруулга", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Нууц үг таарахгүй байна!", "Алдаа", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Нууц үг хамгийн багадаа 6 урттай байх ёстой!", "Анхааруулга", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRegister.Enabled = false;
            btnRegister.Text = "ХҮЛЭЭХ...";

            try
            {
                bool success = DatabaseHelper.RegisterUser(username, password, email, fullName, phone);
                if (success)
                {
                    MessageBox.Show("Амжилттай бүртгэгдлээ! Одоо нэвтрэх боломжтой.", "Urgoo Cinemas", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Энэ хэрэглэгчийн нэр аль хэдийн бүртгэгдсэн байна!", "Алдаа", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnRegister.Enabled = true;
                btnRegister.Text = "БҮРТГҮҮЛЭХ";
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtConfirmPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnRegister_Click(sender, e);
        }
    }
}