using Microsoft.VisualBasic.ApplicationServices;
using MisConsultas;
using MisConsultas.Data_Acess_Object;
using System.ComponentModel;

namespace BellerCroassintApp
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegister register = new FrmRegister();
            register.Show();
            this.Hide();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrar.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else { txtPassword.UseSystemPasswordChar = true; }

        }

        private void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmForgot frm = new FrmForgot();
            frm.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtEmail.Text.Trim();
            string contraseña = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(usuario))
            {
                MessageBox.Show("Por favor, ingrese su correo electronico.");
                return;
            }
            UsersDAO user = new UsersDAO();
            Users usuarioLogueado = user.ValidarLogin(usuario, contraseña);
            Users usuarioUserName = user.ValidarNombreUsuario(usuario, contraseña);
            if (usuarioLogueado != null)
            {
                MessageBox.Show("Bienvenido");

                FrmUsers users = new FrmUsers();
                users.Show();
                this.Hide();

            }
            else
            {

                if (usuarioUserName == null)
                {
                    MessageBox.Show("Verifique sus credenciales, Nombre de usuario o contraseña incorecto");
                }
                
            }
        }
    }
}
