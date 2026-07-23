using System.ComponentModel;

namespace BellerCroassintApp
{
    partial class FrmUsers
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

        // Panel lateral
        private Panel panelMenu;
        private PictureBox picLogo;
        private Label lblEmpresa;
        private Label lblUsuario;
        private Label lblCorreo;
        private Button btnCerrarSesion;

        // Encabezado
        private Label lblTitulo;

        // TabControl
        private TabControl tabConfiguracion;

        private TabPage tabPerfil;
        private TabPage tabSeguridad;
        private TabPage tabDirecciones;
        private TabPage tabHistorial;

        //========================
        // PERFIL
        //========================

        private GroupBox grpPerfil;

        private PictureBox picPerfil;
        private Button btnCambiarFoto;

        private Label lblNombre;
        private Label lblApellido;
        private Label lblCorreoPerfil;
        private Label lblTelefono;

        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtCorreoPerfil;
        private TextBox txtTelefono;

        private CheckBox chkPromociones;

        private Button btnGuardarPerfil;

        //========================
        // SEGURIDAD
        //========================

        private GroupBox grpSeguridad;

        private Label lblActual;
        private Label lblNueva;
        private Label lblConfirmar;
        private Label lblPregunta;
        private Label lblRespuesta;

        private TextBox txtActual;
        private TextBox txtNueva;
        private TextBox txtConfirmar;
        private TextBox txtRespuesta;

        private ComboBox cboPregunta;

        private Button btnMostrar1;
        private Button btnMostrar2;
        private Button btnMostrar3;

        private Button btnCambiarPassword;

        //========================
        // DIRECCIONES
        //========================

        private GroupBox grpDirecciones;

        private DataGridView dgvDirecciones;

        private Button btnAgregarDireccion;
        private Button btnEditarDireccion;
        private Button btnEliminarDireccion;

        //========================
        // HISTORIAL
        //========================

        private GroupBox grpHistorial;

        private DataGridView dgvHistorial;

        private Button btnDetallePedido;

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
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FrmUsers));
            panelMenu = new Panel();
            picLogo = new PictureBox();
            lblEmpresa = new Label();
            lblUsuario = new Label();
            lblCorreo = new Label();
            btnCerrarSesion = new Button();
            lblTitulo = new Label();
            tabConfiguracion = new TabControl();
            tabPerfil = new TabPage();
            grpPerfil = new GroupBox();
            btnGuardarPerfil = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblCorreoPerfil = new Label();
            txtCorreoPerfil = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            picPerfil = new PictureBox();
            btnCambiarFoto = new Button();
            chkPromociones = new CheckBox();
            tabSeguridad = new TabPage();
            tabDirecciones = new TabPage();
            tabHistorial = new TabPage();
            panelMenu.SuspendLayout();
            ((ISupportInitialize)picLogo).BeginInit();
            tabConfiguracion.SuspendLayout();
            tabPerfil.SuspendLayout();
            grpPerfil.SuspendLayout();
            ((ISupportInitialize)picPerfil).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(58, 31, 15);
            panelMenu.Controls.Add(picLogo);
            panelMenu.Controls.Add(lblEmpresa);
            panelMenu.Controls.Add(lblUsuario);
            panelMenu.Controls.Add(lblCorreo);
            panelMenu.Controls.Add(btnCerrarSesion);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(250, 681);
            panelMenu.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(24, 40);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(201, 170);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblEmpresa.ForeColor = Color.White;
            lblEmpresa.Location = new Point(28, 225);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(165, 30);
            lblEmpresa.TabIndex = 1;
            lblEmpresa.Text = "Belle Croissant";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(30, 305);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(125, 20);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Nombre Usuario";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 9F);
            lblCorreo.ForeColor = Color.Gainsboro;
            lblCorreo.Location = new Point(32, 335);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(118, 15);
            lblCorreo.TabIndex = 3;
            lblCorreo.Text = "usuario@correo.com";
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(181, 133, 58);
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(30, 517);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(180, 42);
            btnCerrarSesion.TabIndex = 4;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.Location = new Point(256, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(412, 41);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Configuración de mi Cuenta";
            // 
            // tabConfiguracion
            // 
            tabConfiguracion.Controls.Add(tabPerfil);
            tabConfiguracion.Controls.Add(tabSeguridad);
            tabConfiguracion.Controls.Add(tabDirecciones);
            tabConfiguracion.Controls.Add(tabHistorial);
            tabConfiguracion.Font = new Font("Segoe UI", 10F);
            tabConfiguracion.Location = new Point(256, 69);
            tabConfiguracion.Name = "tabConfiguracion";
            tabConfiguracion.SelectedIndex = 0;
            tabConfiguracion.Size = new Size(766, 570);
            tabConfiguracion.TabIndex = 2;
            // 
            // tabPerfil
            // 
            tabPerfil.BackColor = Color.White;
            tabPerfil.Controls.Add(grpPerfil);
            tabPerfil.Location = new Point(4, 26);
            tabPerfil.Name = "tabPerfil";
            tabPerfil.Size = new Size(758, 540);
            tabPerfil.TabIndex = 0;
            tabPerfil.Text = "Perfil";
            // 
            // grpPerfil
            // 
            grpPerfil.Controls.Add(btnGuardarPerfil);
            grpPerfil.Controls.Add(lblNombre);
            grpPerfil.Controls.Add(txtNombre);
            grpPerfil.Controls.Add(lblApellido);
            grpPerfil.Controls.Add(txtApellido);
            grpPerfil.Controls.Add(lblCorreoPerfil);
            grpPerfil.Controls.Add(txtCorreoPerfil);
            grpPerfil.Controls.Add(lblTelefono);
            grpPerfil.Controls.Add(txtTelefono);
            grpPerfil.Controls.Add(picPerfil);
            grpPerfil.Controls.Add(btnCambiarFoto);
            grpPerfil.Controls.Add(chkPromociones);
            grpPerfil.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPerfil.Location = new Point(3, 3);
            grpPerfil.Name = "grpPerfil";
            grpPerfil.Size = new Size(750, 534);
            grpPerfil.TabIndex = 0;
            grpPerfil.TabStop = false;
            grpPerfil.Text = "Información Personal";
            // 
            // btnGuardarPerfil
            // 
            btnGuardarPerfil.BackColor = Color.FromArgb(181, 133, 58);
            btnGuardarPerfil.FlatAppearance.BorderSize = 0;
            btnGuardarPerfil.FlatStyle = FlatStyle.Flat;
            btnGuardarPerfil.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGuardarPerfil.ForeColor = Color.White;
            btnGuardarPerfil.Location = new Point(252, 433);
            btnGuardarPerfil.Name = "btnGuardarPerfil";
            btnGuardarPerfil.Size = new Size(215, 51);
            btnGuardarPerfil.TabIndex = 1;
            btnGuardarPerfil.Text = "GUARDAR CAMBIOS";
            btnGuardarPerfil.UseVisualStyleBackColor = false;
            btnGuardarPerfil.Click += btnGuardarPerfil_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(40, 55);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(65, 19);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(40, 78);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(185, 25);
            txtNombre.TabIndex = 0;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(242, 55);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(66, 19);
            lblApellido.TabIndex = 0;
            lblApellido.Text = "Apellido";
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Segoe UI", 10F);
            txtApellido.Location = new Point(242, 78);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(185, 25);
            txtApellido.TabIndex = 0;
            // 
            // lblCorreoPerfil
            // 
            lblCorreoPerfil.AutoSize = true;
            lblCorreoPerfil.Location = new Point(40, 145);
            lblCorreoPerfil.Name = "lblCorreoPerfil";
            lblCorreoPerfil.Size = new Size(135, 19);
            lblCorreoPerfil.TabIndex = 0;
            lblCorreoPerfil.Text = "Correo electrónico";
            // 
            // txtCorreoPerfil
            // 
            txtCorreoPerfil.Font = new Font("Segoe UI", 10F);
            txtCorreoPerfil.Location = new Point(40, 167);
            txtCorreoPerfil.Name = "txtCorreoPerfil";
            txtCorreoPerfil.Size = new Size(185, 25);
            txtCorreoPerfil.TabIndex = 0;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(40, 235);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(67, 19);
            lblTelefono.TabIndex = 0;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(40, 257);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(188, 25);
            txtTelefono.TabIndex = 0;
            // 
            // picPerfil
            // 
            picPerfil.BackColor = Color.WhiteSmoke;
            picPerfil.BorderStyle = BorderStyle.FixedSingle;
            picPerfil.Image = Properties.Resources.j9cNFVPqdsiSDVTW82iK3C;
            picPerfil.Location = new Point(478, 34);
            picPerfil.Name = "picPerfil";
            picPerfil.Size = new Size(209, 180);
            picPerfil.SizeMode = PictureBoxSizeMode.StretchImage;
            picPerfil.TabIndex = 0;
            picPerfil.TabStop = false;
            // 
            // btnCambiarFoto
            // 
            btnCambiarFoto.BackColor = Color.FromArgb(181, 133, 58);
            btnCambiarFoto.FlatAppearance.BorderSize = 0;
            btnCambiarFoto.FlatStyle = FlatStyle.Flat;
            btnCambiarFoto.ForeColor = Color.White;
            btnCambiarFoto.Location = new Point(507, 237);
            btnCambiarFoto.Name = "btnCambiarFoto";
            btnCambiarFoto.Size = new Size(150, 38);
            btnCambiarFoto.TabIndex = 0;
            btnCambiarFoto.Text = "Cambiar foto";
            btnCambiarFoto.UseVisualStyleBackColor = false;
            btnCambiarFoto.Click += btnCambiarFoto_Click;
            // 
            // chkPromociones
            // 
            chkPromociones.AutoSize = true;
            chkPromociones.Font = new Font("Segoe UI", 10F);
            chkPromociones.Location = new Point(40, 330);
            chkPromociones.Name = "chkPromociones";
            chkPromociones.Size = new Size(208, 23);
            chkPromociones.TabIndex = 0;
            chkPromociones.Text = "Recibir ofertas y promociones";
            // 
            // tabSeguridad
            // 
            tabSeguridad.BackColor = Color.White;
            tabSeguridad.Location = new Point(4, 26);
            tabSeguridad.Name = "tabSeguridad";
            tabSeguridad.Size = new Size(758, 540);
            tabSeguridad.TabIndex = 1;
            tabSeguridad.Text = "Seguridad";
            // 
            // tabDirecciones
            // 
            tabDirecciones.BackColor = Color.White;
            tabDirecciones.Location = new Point(4, 26);
            tabDirecciones.Name = "tabDirecciones";
            tabDirecciones.Size = new Size(758, 540);
            tabDirecciones.TabIndex = 2;
            tabDirecciones.Text = "Direcciones";
            // 
            // tabHistorial
            // 
            tabHistorial.BackColor = Color.White;
            tabHistorial.Location = new Point(4, 26);
            tabHistorial.Name = "tabHistorial";
            tabHistorial.Size = new Size(758, 540);
            tabHistorial.TabIndex = 3;
            tabHistorial.Text = "Historial";
            // 
            // FrmUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1025, 681);
            Controls.Add(panelMenu);
            Controls.Add(lblTitulo);
            Controls.Add(tabConfiguracion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1022, 720);
            Name = "FrmUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuración del Usuario";
            Load += FrmUsers_Load;
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ((ISupportInitialize)picLogo).EndInit();
            tabConfiguracion.ResumeLayout(false);
            tabPerfil.ResumeLayout(false);
            grpPerfil.ResumeLayout(false);
            grpPerfil.PerformLayout();
            ((ISupportInitialize)picPerfil).EndInit();
            ResumeLayout(false);
            PerformLayout();


        }

        #endregion


    }
}