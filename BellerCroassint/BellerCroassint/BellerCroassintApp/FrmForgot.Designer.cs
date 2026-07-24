namespace BellerCroassintApp
{
    partial class FrmForgot
    {
        /// <summary>
        /// Variable del diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblEmpresa = new Label();
            pbLogo = new PictureBox();
            panelLeft = new Panel();
            linkBack = new LinkLabel();
            btnChangePassword = new Button();
            chkMostrar = new CheckBox();
            txtConfirm = new TextBox();
            lblConfirm = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            btnVerifyAnswer = new Button();
            txtAnswer = new TextBox();
            lblRespuesta = new Label();
            lblPregunta = new Label();
            btnVerify = new Button();
            txtEmail = new TextBox();
            lblCorreo = new Label();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            panelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // lblEmpresa
            // 
            lblEmpresa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEmpresa.ForeColor = Color.White;
            lblEmpresa.Location = new Point(17, 168);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(161, 25);
            lblEmpresa.TabIndex = 1;
            lblEmpresa.Text = "Belle Croissant";
            lblEmpresa.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbLogo
            // 
            pbLogo.Location = new Point(12, 25);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(170, 140);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(50, 29, 13);
            panelLeft.Controls.Add(pbLogo);
            panelLeft.Controls.Add(lblEmpresa);
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(195, 590);
            panelLeft.TabIndex = 0;
            // 
            // linkBack
            // 
            linkBack.AutoSize = true;
            linkBack.LinkColor = Color.Black;
            linkBack.Location = new Point(334, 526);
            linkBack.Name = "linkBack";
            linkBack.Size = new Size(148, 15);
            linkBack.TabIndex = 6;
            linkBack.TabStop = true;
            linkBack.Text = "← Volver al inicio de sesión";
            linkBack.LinkClicked += linkBack_LinkClicked;
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.FromArgb(171, 125, 60);
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(299, 479);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(219, 35);
            btnChangePassword.TabIndex = 5;
            btnChangePassword.Text = "CAMBIAR CONTRASEÑA";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Visible = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.Location = new Point(255, 449);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(133, 19);
            chkMostrar.TabIndex = 4;
            chkMostrar.Text = "Mostrar contraseñas";
            chkMostrar.UseVisualStyleBackColor = true;
            chkMostrar.Visible = false;
            // 
            // txtConfirm
            // 
            txtConfirm.Font = new Font("Segoe UI", 11F);
            txtConfirm.Location = new Point(256, 415);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(301, 27);
            txtConfirm.TabIndex = 3;
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.Visible = false;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 10F);
            lblConfirm.Location = new Point(253, 395);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(141, 19);
            lblConfirm.TabIndex = 2;
            lblConfirm.Text = "Confirmar contraseña";
            lblConfirm.Visible = false;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(256, 367);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(302, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Visible = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(252, 345);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(119, 19);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Nueva contraseña";
            lblPassword.Visible = false;
            // 
            // btnVerifyAnswer
            // 
            btnVerifyAnswer.BackColor = Color.FromArgb(171, 125, 60);
            btnVerifyAnswer.FlatAppearance.BorderSize = 0;
            btnVerifyAnswer.FlatStyle = FlatStyle.Flat;
            btnVerifyAnswer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerifyAnswer.ForeColor = Color.White;
            btnVerifyAnswer.Location = new Point(312, 297);
            btnVerifyAnswer.Name = "btnVerifyAnswer";
            btnVerifyAnswer.Size = new Size(192, 32);
            btnVerifyAnswer.TabIndex = 8;
            btnVerifyAnswer.Text = "COMPROBAR RESPUESTA";
            btnVerifyAnswer.UseVisualStyleBackColor = false;
            btnVerifyAnswer.Visible = false;
            btnVerifyAnswer.Click += btnVerifyAnswer_Click;
            // 
            // txtAnswer
            // 
            txtAnswer.Font = new Font("Segoe UI", 11F);
            txtAnswer.Location = new Point(255, 264);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(302, 27);
            txtAnswer.TabIndex = 7;
            txtAnswer.Visible = false;
            // 
            // lblRespuesta
            // 
            lblRespuesta.AutoSize = true;
            lblRespuesta.Font = new Font("Segoe UI", 10F);
            lblRespuesta.Location = new Point(255, 238);
            lblRespuesta.Name = "lblRespuesta";
            lblRespuesta.Size = new Size(71, 19);
            lblRespuesta.TabIndex = 6;
            lblRespuesta.Text = "Respuesta";
            lblRespuesta.Visible = false;
            // 
            // lblPregunta
            // 
            lblPregunta.AutoSize = true;
            lblPregunta.Font = new Font("Segoe UI", 10F);
            lblPregunta.Location = new Point(255, 201);
            lblPregunta.Name = "lblPregunta";
            lblPregunta.Size = new Size(148, 19);
            lblPregunta.TabIndex = 4;
            lblPregunta.Text = "Pregunta de seguridad";
            lblPregunta.Visible = false;
            // 
            // btnVerify
            // 
            btnVerify.BackColor = Color.FromArgb(171, 125, 60);
            btnVerify.FlatAppearance.BorderSize = 0;
            btnVerify.FlatStyle = FlatStyle.Flat;
            btnVerify.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerify.ForeColor = Color.White;
            btnVerify.Location = new Point(319, 136);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new Size(172, 29);
            btnVerify.TabIndex = 3;
            btnVerify.Text = "VERIFICAR CORREO";
            btnVerify.UseVisualStyleBackColor = false;
            btnVerify.Click += btnVerify_Click;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(255, 103);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(302, 27);
            txtEmail.TabIndex = 2;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.Location = new Point(251, 81);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(121, 19);
            lblCorreo.TabIndex = 1;
            lblCorreo.Text = "Correo electrónico";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(299, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(263, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Recuperar contraseña";
            // 
            // FrmForgot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(621, 560);
            Controls.Add(linkBack);
            Controls.Add(btnVerifyAnswer);
            Controls.Add(txtPassword);
            Controls.Add(txtAnswer);
            Controls.Add(lblRespuesta);
            Controls.Add(lblPregunta);
            Controls.Add(btnVerify);
            Controls.Add(btnChangePassword);
            Controls.Add(chkMostrar);
            Controls.Add(txtEmail);
            Controls.Add(lblCorreo);
            Controls.Add(lblTitulo);
            Controls.Add(panelLeft);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(lblPassword);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmForgot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Belle Croissant - Recuperar contraseña";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            panelLeft.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmpresa;
        private PictureBox pbLogo;
        private Panel panelLeft;
        private LinkLabel linkBack;
        private Button btnChangePassword;
        private CheckBox chkMostrar;
        private TextBox txtConfirm;
        private Label lblConfirm;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnVerifyAnswer;
        private TextBox txtAnswer;
        private Label lblRespuesta;
        private Label lblPregunta;
        private Button btnVerify;
        private TextBox txtEmail;
        private Label lblCorreo;
        private Label lblTitulo;
    }
}