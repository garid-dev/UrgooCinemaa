namespace UrgooCinema
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.lblCallCenter = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.panelNav = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.picLogoBlue = new System.Windows.Forms.PictureBox();
            this.panelNavLine = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblLeftTitle = new System.Windows.Forms.Label();
            this.picCard = new System.Windows.Forms.PictureBox();
            this.lblLeftDesc = new System.Windows.Forms.Label();
            this.lblLeftSubTitle = new System.Windows.Forms.Label();
            this.panelLoginForm = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkRemember = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnSignup = new System.Windows.Forms.Button();
            this.lnkForgotPassword = new System.Windows.Forms.LinkLabel();
            this.lnkActivateCard = new System.Windows.Forms.LinkLabel();
            this.lnkNewCard = new System.Windows.Forms.LinkLabel();
            this.btnOpenSignup = new System.Windows.Forms.Button();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblRightTitle = new System.Windows.Forms.Label();
            this.lblRightDesc = new System.Windows.Forms.Label();
            this.lblSocialTitle = new System.Windows.Forms.Label();
            this.btnFacebook = new System.Windows.Forms.Button();
            this.btnTwitter = new System.Windows.Forms.Button();
            this.lblRightHint = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.panelTopBar.SuspendLayout();
            this.panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoBlue)).BeginInit();
            this.panelContent.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard)).BeginInit();
            this.panelLoginForm.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelMain
            // (Fill панелийг хамгийн түрүүнд нэмнэ - тэгэхгүй бол дээд цэсний доор орж нуугдана)
            //
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelNavLine);
            this.panelMain.Controls.Add(this.panelNav);
            this.panelMain.Controls.Add(this.panelTopBar);
            this.panelMain.Controls.Add(this.panelFooter);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(980, 680);
            this.panelMain.TabIndex = 0;
            //
            // panelTopBar
            //
            this.panelTopBar.BackColor = System.Drawing.Color.Black;
            this.panelTopBar.Controls.Add(this.lblCallCenter);
            this.panelTopBar.Controls.Add(this.btnExit);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(0, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Size = new System.Drawing.Size(980, 36);
            this.panelTopBar.TabIndex = 0;
            //
            // lblCallCenter
            //
            this.lblCallCenter.AutoSize = true;
            this.lblCallCenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCallCenter.ForeColor = System.Drawing.Color.Silver;
            this.lblCallCenter.Location = new System.Drawing.Point(30, 10);
            this.lblCallCenter.Name = "lblCallCenter";
            this.lblCallCenter.TabIndex = 0;
            this.lblCallCenter.Text = "☎  CALL CENTER: 77117711";
            //
            // btnExit
            //
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(934, 0);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(46, 36);
            this.btnExit.TabIndex = 1;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "✕";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // panelNav
            //
            this.panelNav.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.panelNav.Controls.Add(this.picLogo);
            this.panelNav.Controls.Add(this.picLogoBlue);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNav.Location = new System.Drawing.Point(0, 36);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(980, 72);
            this.panelNav.TabIndex = 1;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::UrgooCinema.Properties.Resources.logo;
            this.picLogo.Location = new System.Drawing.Point(30, 13);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(180, 46);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.Click += new System.EventHandler(this.picLogo_Click);
            //
            // picLogoBlue
            //
            this.picLogoBlue.BackColor = System.Drawing.Color.Transparent;
            this.picLogoBlue.Image = global::UrgooCinema.Properties.Resources.logo;
            this.picLogoBlue.Location = new System.Drawing.Point(30, 13);
            this.picLogoBlue.Name = "picLogoBlue";
            this.picLogoBlue.Size = new System.Drawing.Size(180, 46);
            this.picLogoBlue.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoBlue.TabIndex = 1;
            this.picLogoBlue.TabStop = false;
            this.picLogoBlue.Visible = false;
            //
            // panelNavLine (улаан зураас)
            //
            this.panelNavLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.panelNavLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNavLine.Location = new System.Drawing.Point(0, 108);
            this.panelNavLine.Name = "panelNavLine";
            this.panelNavLine.Size = new System.Drawing.Size(980, 3);
            this.panelNavLine.TabIndex = 4;
            //
            // panelContent
            //
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelContent.Controls.Add(this.panelLeft);
            this.panelContent.Controls.Add(this.panelRight);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 111);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(40, 28, 40, 28);
            this.panelContent.Size = new System.Drawing.Size(980, 525);
            this.panelContent.TabIndex = 2;
            //
            // panelLeft
            //
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.panelLeft.Controls.Add(this.lblLeftTitle);
            this.panelLeft.Controls.Add(this.picCard);
            this.panelLeft.Controls.Add(this.lblLeftDesc);
            this.panelLeft.Controls.Add(this.lblLeftSubTitle);
            this.panelLeft.Controls.Add(this.panelLoginForm);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(40, 28);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(430, 469);
            this.panelLeft.TabIndex = 0;
            //
            // lblLeftTitle
            //
            this.lblLeftTitle.AutoSize = true;
            this.lblLeftTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLeftTitle.ForeColor = System.Drawing.Color.White;
            this.lblLeftTitle.Location = new System.Drawing.Point(30, 24);
            this.lblLeftTitle.Name = "lblLeftTitle";
            this.lblLeftTitle.TabIndex = 0;
            this.lblLeftTitle.Text = "Хэрвээ та Бонус карттай бол";
            //
            // picCard (лого дээр байгаа тул нууна)
            //
            this.picCard.BackColor = System.Drawing.Color.Transparent;
            this.picCard.Image = global::UrgooCinema.Properties.Resources.logo;
            this.picCard.Location = new System.Drawing.Point(320, 24);
            this.picCard.Name = "picCard";
            this.picCard.Size = new System.Drawing.Size(80, 30);
            this.picCard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCard.TabIndex = 1;
            this.picCard.TabStop = false;
            this.picCard.Visible = false;
            //
            // lblLeftDesc
            //
            this.lblLeftDesc.AutoSize = true;
            this.lblLeftDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLeftDesc.ForeColor = System.Drawing.Color.DarkGray;
            this.lblLeftDesc.Location = new System.Drawing.Point(31, 64);
            this.lblLeftDesc.MaximumSize = new System.Drawing.Size(370, 0);
            this.lblLeftDesc.Name = "lblLeftDesc";
            this.lblLeftDesc.TabIndex = 2;
            this.lblLeftDesc.Text = "Хэрвээ та бонус карт эзэмшдэг бол хөнгөлөлттэй үнэ болон бонусаа хадгалах боломжтой болно.";
            //
            // lblLeftSubTitle
            //
            this.lblLeftSubTitle.AutoSize = true;
            this.lblLeftSubTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLeftSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.lblLeftSubTitle.Location = new System.Drawing.Point(30, 118);
            this.lblLeftSubTitle.Name = "lblLeftSubTitle";
            this.lblLeftSubTitle.TabIndex = 3;
            this.lblLeftSubTitle.Text = "БОНУС КАРТААР НЭВТРЭХ";
            //
            // panelLoginForm
            //
            this.panelLoginForm.BackColor = System.Drawing.Color.Transparent;
            this.panelLoginForm.Controls.Add(this.lblUsername);
            this.panelLoginForm.Controls.Add(this.txtUsername);
            this.panelLoginForm.Controls.Add(this.lblPassword);
            this.panelLoginForm.Controls.Add(this.txtPassword);
            this.panelLoginForm.Controls.Add(this.chkRemember);
            this.panelLoginForm.Controls.Add(this.lnkForgotPassword);
            this.panelLoginForm.Controls.Add(this.btnLogin);
            this.panelLoginForm.Controls.Add(this.btnSignup);
            this.panelLoginForm.Controls.Add(this.lnkActivateCard);
            this.panelLoginForm.Controls.Add(this.lnkNewCard);
            this.panelLoginForm.Controls.Add(this.btnOpenSignup);
            this.panelLoginForm.Location = new System.Drawing.Point(30, 150);
            this.panelLoginForm.Name = "panelLoginForm";
            this.panelLoginForm.Size = new System.Drawing.Size(370, 300);
            this.panelLoginForm.TabIndex = 4;
            //
            // lblUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUsername.ForeColor = System.Drawing.Color.Silver;
            this.lblUsername.Location = new System.Drawing.Point(0, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Хэрэглэгчийн нэвтрэх ID";
            //
            // txtUsername
            //
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(0, 22);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(370, 29);
            this.txtUsername.TabIndex = 1;
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPassword.ForeColor = System.Drawing.Color.Silver;
            this.lblPassword.Location = new System.Drawing.Point(0, 62);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Нууц үг";
            //
            // txtPassword
            //
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(0, 84);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(370, 29);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            //
            // chkRemember
            //
            this.chkRemember.AutoSize = true;
            this.chkRemember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkRemember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkRemember.ForeColor = System.Drawing.Color.Silver;
            this.chkRemember.Location = new System.Drawing.Point(0, 124);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.TabIndex = 4;
            this.chkRemember.Text = "Санах уу?";
            this.chkRemember.UseVisualStyleBackColor = true;
            //
            // lnkForgotPassword (баруун талд)
            //
            this.lnkForgotPassword.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.lnkForgotPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkForgotPassword.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkForgotPassword.LinkColor = System.Drawing.Color.Silver;
            this.lnkForgotPassword.Location = new System.Drawing.Point(150, 124);
            this.lnkForgotPassword.Name = "lnkForgotPassword";
            this.lnkForgotPassword.Size = new System.Drawing.Size(220, 20);
            this.lnkForgotPassword.TabIndex = 9;
            this.lnkForgotPassword.TabStop = true;
            this.lnkForgotPassword.Text = "Нууц үгээ мартсан уу?";
            this.lnkForgotPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lnkForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForgotPassword_LinkClicked);
            //
            // btnLogin
            //
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(0, 158);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(370, 44);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "НЭВТРЭХ";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // btnSignup (улаан хүрээтэй)
            //
            this.btnSignup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnSignup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignup.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.btnSignup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.btnSignup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignup.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSignup.ForeColor = System.Drawing.Color.White;
            this.btnSignup.Location = new System.Drawing.Point(0, 212);
            this.btnSignup.Name = "btnSignup";
            this.btnSignup.Size = new System.Drawing.Size(370, 44);
            this.btnSignup.TabIndex = 6;
            this.btnSignup.Text = "БҮРТГҮҮЛЭХ";
            this.btnSignup.UseVisualStyleBackColor = false;
            this.btnSignup.Click += new System.EventHandler(this.btnSignup_Click);
            //
            // lnkActivateCard
            //
            this.lnkActivateCard.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.lnkActivateCard.AutoSize = true;
            this.lnkActivateCard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkActivateCard.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkActivateCard.LinkColor = System.Drawing.Color.Gray;
            this.lnkActivateCard.Location = new System.Drawing.Point(0, 270);
            this.lnkActivateCard.Name = "lnkActivateCard";
            this.lnkActivateCard.TabIndex = 7;
            this.lnkActivateCard.TabStop = true;
            this.lnkActivateCard.Text = "Бонус карт идэвхжүүлэх";
            this.lnkActivateCard.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkActivateCard_LinkClicked);
            //
            // lnkNewCard
            //
            this.lnkNewCard.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.lnkNewCard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkNewCard.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkNewCard.LinkColor = System.Drawing.Color.Gray;
            this.lnkNewCard.Location = new System.Drawing.Point(170, 270);
            this.lnkNewCard.Name = "lnkNewCard";
            this.lnkNewCard.Size = new System.Drawing.Size(200, 20);
            this.lnkNewCard.TabIndex = 8;
            this.lnkNewCard.TabStop = true;
            this.lnkNewCard.Text = "Шинээр бонус карт үүсгэх";
            this.lnkNewCard.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lnkNewCard.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkNewCard_LinkClicked);
            //
            // btnOpenSignup (хуучин Test товч - нуусан)
            //
            this.btnOpenSignup.Location = new System.Drawing.Point(0, 0);
            this.btnOpenSignup.Name = "btnOpenSignup";
            this.btnOpenSignup.Size = new System.Drawing.Size(10, 10);
            this.btnOpenSignup.TabIndex = 20;
            this.btnOpenSignup.TabStop = false;
            this.btnOpenSignup.Visible = false;
            this.btnOpenSignup.Click += new System.EventHandler(this.btnOpenSignup_Click);
            //
            // panelRight
            //
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.panelRight.Controls.Add(this.lblRightTitle);
            this.panelRight.Controls.Add(this.lblRightDesc);
            this.panelRight.Controls.Add(this.lblSocialTitle);
            this.panelRight.Controls.Add(this.btnFacebook);
            this.panelRight.Controls.Add(this.btnTwitter);
            this.panelRight.Controls.Add(this.lblRightHint);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(510, 28);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(430, 469);
            this.panelRight.TabIndex = 1;
            //
            // lblRightTitle
            //
            this.lblRightTitle.AutoSize = true;
            this.lblRightTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRightTitle.ForeColor = System.Drawing.Color.White;
            this.lblRightTitle.Location = new System.Drawing.Point(30, 24);
            this.lblRightTitle.MaximumSize = new System.Drawing.Size(370, 0);
            this.lblRightTitle.Name = "lblRightTitle";
            this.lblRightTitle.TabIndex = 0;
            this.lblRightTitle.Text = "Танд бонус карт байхгүй бол";
            //
            // lblRightDesc
            //
            this.lblRightDesc.AutoSize = true;
            this.lblRightDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRightDesc.ForeColor = System.Drawing.Color.DarkGray;
            this.lblRightDesc.Location = new System.Drawing.Point(31, 64);
            this.lblRightDesc.MaximumSize = new System.Drawing.Size(370, 0);
            this.lblRightDesc.Name = "lblRightDesc";
            this.lblRightDesc.TabIndex = 1;
            this.lblRightDesc.Text = "Та доорх үйлчилгээгээр нэвтэрсний дараа бонус карт үүсгэх болон холбох боломжтой.";
            //
            // lblSocialTitle
            //
            this.lblSocialTitle.AutoSize = true;
            this.lblSocialTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSocialTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(8)))), ((int)(((byte)(19)))));
            this.lblSocialTitle.Location = new System.Drawing.Point(30, 118);
            this.lblSocialTitle.Name = "lblSocialTitle";
            this.lblSocialTitle.TabIndex = 2;
            this.lblSocialTitle.Text = "СОШИАЛ ХАЯГААР НЭВТРЭХ";
            //
            // btnFacebook
            //
            this.btnFacebook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(119)))), ((int)(((byte)(242)))));
            this.btnFacebook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFacebook.FlatAppearance.BorderSize = 0;
            this.btnFacebook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacebook.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnFacebook.ForeColor = System.Drawing.Color.White;
            this.btnFacebook.Location = new System.Drawing.Point(30, 158);
            this.btnFacebook.Name = "btnFacebook";
            this.btnFacebook.Size = new System.Drawing.Size(370, 44);
            this.btnFacebook.TabIndex = 3;
            this.btnFacebook.Text = "f     Facebook-ээр нэвтрэх";
            this.btnFacebook.UseVisualStyleBackColor = false;
            this.btnFacebook.Click += new System.EventHandler(this.btnFacebook_Click);
            //
            // btnTwitter
            //
            this.btnTwitter.BackColor = System.Drawing.Color.Black;
            this.btnTwitter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTwitter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnTwitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTwitter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTwitter.ForeColor = System.Drawing.Color.White;
            this.btnTwitter.Location = new System.Drawing.Point(30, 212);
            this.btnTwitter.Name = "btnTwitter";
            this.btnTwitter.Size = new System.Drawing.Size(370, 44);
            this.btnTwitter.TabIndex = 4;
            this.btnTwitter.Text = "X     Twitter-ээр нэвтрэх";
            this.btnTwitter.UseVisualStyleBackColor = false;
            this.btnTwitter.Click += new System.EventHandler(this.btnTwitter_Click);
            //
            // lblRightHint
            //
            this.lblRightHint.AutoSize = true;
            this.lblRightHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRightHint.ForeColor = System.Drawing.Color.Gray;
            this.lblRightHint.Location = new System.Drawing.Point(31, 270);
            this.lblRightHint.MaximumSize = new System.Drawing.Size(370, 0);
            this.lblRightHint.Name = "lblRightHint";
            this.lblRightHint.TabIndex = 5;
            this.lblRightHint.Text = "Бүртгэлгүй бол зүүн талын БҮРТГҮҮЛЭХ товчийг дарж шинээр бүртгүүлнэ үү.";
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.Black;
            this.panelFooter.Controls.Add(this.lblCopyright);
            this.panelFooter.Controls.Add(this.lblDbStatus);
            this.panelFooter.Controls.Add(this.btnTestConnection);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 636);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(980, 44);
            this.panelFooter.TabIndex = 3;
            //
            // lblCopyright
            //
            this.lblCopyright.AutoSize = true;
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCopyright.ForeColor = System.Drawing.Color.Gray;
            this.lblCopyright.Location = new System.Drawing.Point(30, 14);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.TabIndex = 0;
            this.lblCopyright.Text = "© Urgoo Cinemas 2026. Бүх эрх хуулиар хамгаалагдсан";
            //
            // lblDbStatus
            //
            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDbStatus.ForeColor = System.Drawing.Color.Yellow;
            this.lblDbStatus.Location = new System.Drawing.Point(420, 14);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.TabIndex = 1;
            this.lblDbStatus.Text = "Бааз холбогдож байна...";
            //
            // btnTestConnection
            //
            this.btnTestConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnTestConnection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestConnection.FlatAppearance.BorderSize = 0;
            this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestConnection.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnTestConnection.ForeColor = System.Drawing.Color.Silver;
            this.btnTestConnection.Location = new System.Drawing.Point(815, 8);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(135, 28);
            this.btnTestConnection.TabIndex = 2;
            this.btnTestConnection.TabStop = false;
            this.btnTestConnection.Text = "⟳  Дахин шалгах";
            this.btnTestConnection.UseVisualStyleBackColor = false;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            //
            // LoginForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.ClientSize = new System.Drawing.Size(980, 680);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Urgoo Cinemas - Нэвтрэх";
            this.panelMain.ResumeLayout(false);
            this.panelTopBar.ResumeLayout(false);
            this.panelTopBar.PerformLayout();
            this.panelNav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoBlue)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard)).EndInit();
            this.panelLoginForm.ResumeLayout(false);
            this.panelLoginForm.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Label lblCallCenter;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.PictureBox picLogoBlue;
        private System.Windows.Forms.Panel panelNavLine;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblLeftTitle;
        private System.Windows.Forms.PictureBox picCard;
        private System.Windows.Forms.Label lblLeftDesc;
        private System.Windows.Forms.Label lblLeftSubTitle;
        private System.Windows.Forms.Panel panelLoginForm;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnSignup;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private System.Windows.Forms.LinkLabel lnkActivateCard;
        private System.Windows.Forms.LinkLabel lnkNewCard;
        private System.Windows.Forms.Button btnOpenSignup;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblRightTitle;
        private System.Windows.Forms.Label lblRightDesc;
        private System.Windows.Forms.Label lblSocialTitle;
        private System.Windows.Forms.Button btnFacebook;
        private System.Windows.Forms.Button btnTwitter;
        private System.Windows.Forms.Label lblRightHint;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblCopyright;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Button btnTestConnection;
    }
}
