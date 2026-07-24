namespace BellerCroassintApp
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        /// 

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;

        private System.Windows.Forms.PictureBox pbLogo;

        private System.Windows.Forms.Label lblEmpresa;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblPassword;

        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;

        private System.Windows.Forms.CheckBox chkMostrar;

        private System.Windows.Forms.Button btnLogin;

        private System.Windows.Forms.LinkLabel linkForgot;
        private System.Windows.Forms.LinkLabel linkRegister;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            panelLeft = new Panel();
            pbLogo = new PictureBox();
            lblEmpresa = new Label();
            panelRight = new Panel();
            lblTitulo = new Label();
            lblCorreo = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkMostrar = new CheckBox();
            btnLogin = new Button();
            linkForgot = new LinkLabel();
            linkRegister = new LinkLabel();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(50, 29, 13);
            panelLeft.Controls.Add(pbLogo);
            panelLeft.Controls.Add(lblEmpresa);
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(250, 505);
            panelLeft.TabIndex = 0;
            // 
            // pbLogo
            // 
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(24, 95);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(203, 140);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // lblEmpresa
            // 
            lblEmpresa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEmpresa.ForeColor = Color.White;
            lblEmpresa.Location = new Point(15, 240);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(220, 23);
            lblEmpresa.TabIndex = 1;
            lblEmpresa.Text = "Belle Croissant";
            lblEmpresa.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(lblTitulo);
            panelRight.Controls.Add(lblCorreo);
            panelRight.Controls.Add(txtEmail);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(chkMostrar);
            panelRight.Controls.Add(btnLogin);
            panelRight.Controls.Add(linkForgot);
            panelRight.Controls.Add(linkRegister);
            panelRight.Location = new Point(250, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(595, 505);
            panelRight.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(215, 40);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(167, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Iniciar Sesión";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.Location = new Point(90, 120);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(121, 19);
            lblCorreo.TabIndex = 1;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(90, 145);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(420, 27);
            txtEmail.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(90, 205);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(79, 19);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(90, 230);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(420, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.Location = new Point(90, 280);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(128, 19);
            chkMostrar.TabIndex = 5;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(171, 125, 60);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(127, 339);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(341, 45);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "INICIAR SESIÓN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // linkForgot
            // 
            linkForgot.AutoSize = true;
            linkForgot.LinkColor = Color.Black;
            linkForgot.Location = new Point(230, 409);
            linkForgot.Name = "linkForgot";
            linkForgot.Size = new Size(128, 15);
            linkForgot.TabIndex = 7;
            linkForgot.TabStop = true;
            linkForgot.Text = "¿Olvidó su contraseña?";
            linkForgot.LinkClicked += linkForgot_LinkClicked;
            // 
            // linkRegister
            // 
            linkRegister.AutoSize = true;
            linkRegister.Location = new Point(258, 440);
            linkRegister.Name = "linkRegister";
            linkRegister.Size = new Size(74, 15);
            linkRegister.TabIndex = 8;
            linkRegister.TabStop = true;
            linkRegister.Text = "Crear cuenta";
            linkRegister.LinkClicked += linkRegister_LinkClicked;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(845, 505);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Belle Croissant - Login";
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}

