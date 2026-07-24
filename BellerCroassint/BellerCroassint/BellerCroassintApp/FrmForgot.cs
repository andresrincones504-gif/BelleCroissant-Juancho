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
    public partial class FrmForgot : Form
    {
        SecurityDAO securityDAO = new SecurityDAO();

        SecurityQuestionsDAO dao = new SecurityQuestionsDAO();
        public FrmForgot()
        {
            InitializeComponent();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            List<Security> list = securityDAO.MostrarDatos();

            bool encontrado = false;

            foreach (Security item in list)
            {
                if (item.IdUser == txtEmail.Text)
                {
                    encontrado = true;

                    lblPregunta.Visible = true;
                    lblRespuesta.Visible = true;
                    txtAnswer.Visible = true;
                    btnVerifyAnswer.Visible = true;
                    btnVerify.Visible = false;
                    lblPregunta.Text = item.IdQuestion;

                    break;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("Correo no encontrado");
            }
        }

        private void btnVerifyAnswer_Click(object sender, EventArgs e)
        {

            if (!dao.ValidarRespuesta(
                    txtEmail.Text,
                    txtAnswer.Text))
            {
                MessageBox.Show("Respuesta incorrecta.");

                return;
            }

            lblPassword.Visible = true;
            txtPassword.Visible = true;

            lblConfirm.Visible = true;
            txtConfirm.Visible = true;

            chkMostrar.Visible = true;

            btnChangePassword.Visible = true;

            btnVerifyAnswer.Enabled = false;
            txtAnswer.Enabled = false;
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {

            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.");

                return;
            }

            UsersDAO dao = new UsersDAO();

            if (dao.CambiarPassword(
                    txtEmail.Text,
                    txtPassword.Text))
            {
                MessageBox.Show(
                    "Contraseña actualizada correctamente.");

                FrmLogin login = new FrmLogin();
                login.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "No se pudo actualizar la contraseña.");
            }

        }

        public void ControladordeTextbox()
        {
            if (txtEmail.Text == string.Empty)
            {

            }
            else
            {
                btnVerify.Visible = true;
            }
            if (txtAnswer.Text == string.Empty)
            {

            }
            else
            {
                btnVerify.Visible = false;
                btnVerifyAnswer.Visible = true;
            }
            if (txtPassword.Text == string.Empty || txtConfirm.Text == string.Empty)
            {

            }
            else
            {
                btnVerifyAnswer.Visible = false;
                btnVerify.Visible = false;
                btnChangePassword.Visible = true;
            }
        }

        private void linkBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }

       
    }
}
