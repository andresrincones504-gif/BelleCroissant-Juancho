using Microsoft.VisualBasic.ApplicationServices;
using MisConsultas;
using MisConsultas.Data_Acess_Object;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BellerCroassintApp
{
    public partial class FrmUsers : Form
    {

        private string rutaImagen;
        public FrmUsers()
        {
            InitializeComponent();
        }

        private void btnCambiarFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Imagenes|*.jpg;*.jpeg;*.png;";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                rutaImagen = abrir.FileName;
                picPerfil.ImageLocation = rutaImagen;
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Hide();
        }

        private void FrmUsers_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            UsersDAO usersDAO = new UsersDAO();
            Users users = new Users();

            users.Firstname = txtNombre.Text;
            users.Lastname = txtApellido.Text;
            users.Email = txtCorreoPerfil.Text;
            users.cellphone = txtTelefono.Text;
            if (chkPromociones.Checked)
            {
                users.Suscrito = 1;
            }
            else
            {
                users.Suscrito = 0;
            }
        }
    }

}
