namespace BellerCroassintApp
{
    partial class FrmRegister
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        /// 

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblEmpresa;

        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;

        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;

        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;

        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;

        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;

        private System.Windows.Forms.Label lblConfirmar;
        private System.Windows.Forms.TextBox txtConfirmar;

        private System.Windows.Forms.Button btnMostrar1;
        private System.Windows.Forms.Button btnMostrar2;

        private System.Windows.Forms.Label lblPregunta;
        private System.Windows.Forms.ComboBox cboPregunta;

        private System.Windows.Forms.Label lblRespuesta;
        private System.Windows.Forms.TextBox txtRespuesta;

        private System.Windows.Forms.CheckBox chkPromociones;

        private System.Windows.Forms.Button btnRegistrar;

        private System.Windows.Forms.LinkLabel linkLogin;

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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegister));
            panelLeft = new Panel();
            lblEmpresa = new Label();
            picLogo = new PictureBox();
            lblTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmar = new Label();
            txtConfirmar = new TextBox();
            btnMostrar1 = new Button();
            btnMostrar2 = new Button();
            lblPregunta = new Label();
            cboPregunta = new ComboBox();
            lblRespuesta = new Label();
            txtRespuesta = new TextBox();
            chkPromociones = new CheckBox();
            btnRegistrar = new Button();
            linkLogin = new LinkLabel();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(58, 31, 15);
            panelLeft.Controls.Add(lblEmpresa);
            panelLeft.Controls.Add(picLogo);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(3, 2, 3, 2);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(219, 615);
            panelLeft.TabIndex = 0;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblEmpresa.ForeColor = Color.White;
            lblEmpresa.Location = new Point(27, 191);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(165, 30);
            lblEmpresa.TabIndex = 0;
            lblEmpresa.Text = "Belle Croissant";
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(21, 75);
            picLogo.Margin = new Padding(3, 2, 3, 2);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(176, 112);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(58, 31, 15);
            lblTitulo.Location = new Point(356, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(200, 41);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Crear Cuenta";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(254, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(254, 94);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(183, 23);
            txtNombre.TabIndex = 3;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(480, 75);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(51, 15);
            lblApellido.TabIndex = 4;
            lblApellido.Text = "Apellido";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(480, 94);
            txtApellido.Margin = new Padding(3, 2, 3, 2);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(183, 23);
            txtApellido.TabIndex = 5;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(254, 131);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(105, 15);
            lblCorreo.TabIndex = 6;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(254, 150);
            txtCorreo.Margin = new Padding(3, 2, 3, 2);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(409, 23);
            txtCorreo.TabIndex = 7;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(254, 188);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(53, 15);
            lblTelefono.TabIndex = 8;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(254, 206);
            txtTelefono.Margin = new Padding(3, 2, 3, 2);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(409, 23);
            txtTelefono.TabIndex = 9;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(254, 244);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(67, 15);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(254, 262);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(372, 23);
            txtPassword.TabIndex = 11;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.UseWaitCursor = true;
            // 
            // lblConfirmar
            // 
            lblConfirmar.AutoSize = true;
            lblConfirmar.Location = new Point(254, 296);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(122, 15);
            lblConfirmar.TabIndex = 13;
            lblConfirmar.Text = "Confirmar contraseña";
            // 
            // txtConfirmar
            // 
            txtConfirmar.Location = new Point(254, 315);
            txtConfirmar.Margin = new Padding(3, 2, 3, 2);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PasswordChar = '●';
            txtConfirmar.Size = new Size(372, 23);
            txtConfirmar.TabIndex = 14;
            txtConfirmar.UseSystemPasswordChar = true;
            txtConfirmar.UseWaitCursor = true;
            // 
            // btnMostrar1
            // 
            btnMostrar1.Location = new Point(632, 263);
            btnMostrar1.Margin = new Padding(3, 2, 3, 2);
            btnMostrar1.Name = "btnMostrar1";
            btnMostrar1.Size = new Size(31, 22);
            btnMostrar1.TabIndex = 12;
            btnMostrar1.Text = "👁";
            btnMostrar1.Click += btnMostrar1_Click;
            // 
            // btnMostrar2
            // 
            btnMostrar2.Location = new Point(632, 316);
            btnMostrar2.Margin = new Padding(3, 2, 3, 2);
            btnMostrar2.Name = "btnMostrar2";
            btnMostrar2.Size = new Size(31, 22);
            btnMostrar2.TabIndex = 15;
            btnMostrar2.Text = "👁";
            btnMostrar2.Click += btnMostrar2_Click;
            // 
            // lblPregunta
            // 
            lblPregunta.AutoSize = true;
            lblPregunta.Location = new Point(254, 352);
            lblPregunta.Name = "lblPregunta";
            lblPregunta.Size = new Size(126, 15);
            lblPregunta.TabIndex = 16;
            lblPregunta.Text = "Pregunta de seguridad";
            // 
            // cboPregunta
            // 
            cboPregunta.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPregunta.Location = new Point(254, 371);
            cboPregunta.Margin = new Padding(3, 2, 3, 2);
            cboPregunta.Name = "cboPregunta";
            cboPregunta.Size = new Size(409, 23);
            cboPregunta.TabIndex = 17;
            // 
            // lblRespuesta
            // 
            lblRespuesta.AutoSize = true;
            lblRespuesta.Location = new Point(254, 405);
            lblRespuesta.Name = "lblRespuesta";
            lblRespuesta.Size = new Size(60, 15);
            lblRespuesta.TabIndex = 18;
            lblRespuesta.Text = "Respuesta";
            // 
            // txtRespuesta
            // 
            txtRespuesta.Location = new Point(254, 424);
            txtRespuesta.Margin = new Padding(3, 2, 3, 2);
            txtRespuesta.Name = "txtRespuesta";
            txtRespuesta.Size = new Size(409, 23);
            txtRespuesta.TabIndex = 19;
            // 
            // chkPromociones
            // 
            chkPromociones.AutoSize = true;
            chkPromociones.Location = new Point(254, 457);
            chkPromociones.Margin = new Padding(3, 2, 3, 2);
            chkPromociones.Name = "chkPromociones";
            chkPromociones.Size = new Size(218, 19);
            chkPromociones.TabIndex = 20;
            chkPromociones.Text = "Suscribirme a ofertas y promociones";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(181, 133, 58);
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(356, 504);
            btnRegistrar.Margin = new Padding(3, 2, 3, 2);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(220, 38);
            btnRegistrar.TabIndex = 21;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.Location = new Point(368, 556);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(196, 15);
            linkLogin.TabIndex = 22;
            linkLogin.TabStop = true;
            linkLogin.Text = "¿Ya tienes una cuenta? Iniciar sesión";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // FrmRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(697, 615);
            Controls.Add(panelLeft);
            Controls.Add(lblTitulo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblApellido);
            Controls.Add(txtApellido);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnMostrar1);
            Controls.Add(lblConfirmar);
            Controls.Add(txtConfirmar);
            Controls.Add(btnMostrar2);
            Controls.Add(lblPregunta);
            Controls.Add(cboPregunta);
            Controls.Add(lblRespuesta);
            Controls.Add(txtRespuesta);
            Controls.Add(chkPromociones);
            Controls.Add(btnRegistrar);
            Controls.Add(linkLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FrmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Belle Croissant - Registro";
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion



    }
}