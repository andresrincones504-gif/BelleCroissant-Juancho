using MisConsultas;
using MisConsultas.Data_Acess_Object;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SecurityDAO = MisConsultas.Data_Acess_Object.SecurityDAO;

namespace BellerCroassintApp
{
    public partial class FrmRegister : Form
    {
        SecurityQuestionsDAO questionsDAO = new SecurityQuestionsDAO();
        public FrmRegister()
        {
            InitializeComponent();

            cboPregunta.DataSource = questionsDAO.ObtenerPreguntas();

            cboPregunta.DisplayMember = "Question";

            cboPregunta.ValueMember = "IdQuestion";

        }


        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese su nombre.");
                return;
            }

            if (txtApellido.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese su apellido.");
                return;
            }

            if (txtCorreo.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese su correo.");
                return;
            }

            if (txtPassword.Text == "")
            {
                MessageBox.Show("Ingrese una contraseña.");
                return;
            }

            if (txtPassword.Text != txtConfirmar.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            UsersDAO usersDAO = new UsersDAO();

            if (usersDAO.ExisteCorreo(txtCorreo.Text))
            {
                MessageBox.Show("Ese correo ya está registrado.");

                return;
            }

            Users usuario = new Users();

            usuario.Firstname = txtNombre.Text.Trim();

            usuario.Lastname = txtApellido.Text.Trim();

            usuario.Email = txtCorreo.Text.Trim();

            usuario.cellphone = txtTelefono.Text.Trim();

            usuario.PasswordHash = txtPassword.Text;

            usuario.UserImage = "Imágenes/default-user.jpg";

            usuario.Suscrito = chkPromociones.Checked ? 1 : 0;

            usuario.IdMethod = 1; //esto pone por defecto que todos seran entrega

            int idGenerado = usersDAO.AgregarUsuario(usuario);

            SecurityDAO securityDAO = new SecurityDAO();

            securityDAO.AgregarSeguridad(
                idGenerado,
                Convert.ToInt32(cboPregunta.SelectedValue),
                txtRespuesta.Text
            );

            MessageBox.Show("Usuario registrado correctamente.");

            FrmUsers frm = new FrmUsers();

            frm.Show();

            this.Hide();


        }

        private void btnMostrar1_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.UseWaitCursor = false;
        }

        private void btnMostrar2_Click(object sender, EventArgs e)
        {
            txtConfirmar.UseSystemPasswordChar = false;
            txtConfirmar.UseWaitCursor = false;
            
        }
    }
}
