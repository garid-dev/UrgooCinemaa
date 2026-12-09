using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace UrgooCinema
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private async void InitializeDatabase()
        {
            try
            {
                lblDbStatus.Text = "Бааз холбогдоо...";
                lblDbStatus.ForeColor = Color.Yellow;
                if (DatabaseHelper.InitializeDatabase())
                {
                    lblDbStatus.Text = "● SQL Server: " + DatabaseHelper.ServerName + "  |  UrgooCinemaDB";
                    lblDbStatus.ForeColor = Color.LimeGreen;
                }
                else
                {
                    lblDbStatus.Text = "● Бааз холбогдсонгүй";
                    lblDbStatus.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = "❌ Бааз холболт амжилтгүй: " + ex.Message;
                lblDbStatus.ForeColor = Color.Red;
                
                // Аль сервертэй холбогдож чадсанг харуулах
                string triedServers = string.Join(", ", DatabaseHelper.GetTriedServers());
                MessageBox.Show($"Бааз холболтын алдаа:\n{ex.Message}\n\nОролдсон серверууд: {triedServers}\n\nVisual Studio > View > SQL Server Object Explorer дээрхаа сервер нэрийг DatabaseHelper.cs-нд нэмнэ үү.", 
                    "Бааз холболтын алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            InitializeDatabase();
        }

        private void btnOpenSignup_Click(object sender, EventArgs e)
        {
            var signupForm = new SignupForm();
            signupForm.ShowDialog();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            var signupForm = new SignupForm();
            signupForm.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Хэрэглэгчийн ID болон нууц үг оруулна уу!", "Анхааруулга", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "ХҮЛЭЭХ...";

            try
            {
                var user = DatabaseHelper.Login(username, password);
                if (user != null)
                {
                    CurrentUser.SetUser(user);
                    MessageBox.Show($"Амжилттай нэвтэрлээ! Сайн уу, {user.FullName ?? user.Username}", "Urgoo Cinemas", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.Hide();
                    var nuurForm = new NuurForm();
                    nuurForm.FormClosed += (s, args) => Application.Exit();
                    nuurForm.Show();
                }
                else
                {
                    MessageBox.Show("Хэрэглэгчийн ID эсвэл нууц үг буруу байна!", "Алдаа", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "НЭВТРЭХ";
            }
        }

        private void lnkSignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var signupForm = new SignupForm();
            signupForm.ShowDialog();
        }

        private void lnkActivateCard_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Бонус карт идэвхжүүлэх функц дараа нэмэгдэнэ.", "Мэдээлэл", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Нууц үг мартсан функц дараа нэмэгдэнэ.", "Мэдээлэл", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkNewCard_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var signupForm = new SignupForm();
            signupForm.ShowDialog();
        }

        private void btnFacebook_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Facebook-ээр нэвтрэх дараа нэмэгдэнэ.", "Мэдээлэл", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTwitter_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Twitter-ээр нэвтрэх дараа нэмэгдэнэ.", "Мэдээлэл", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
        }
    }
}