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
        public FrmForgot()
        {
            InitializeComponent();
            ControladordeTextbox();
        }

        private void FrmForgot_Load(object sender, EventArgs e)
        {

        }

        public void ControladordeTextbox()
        {
            if (txtCorreo.Text == string.Empty)
            {

            }
            else
            {
                btnListo.Visible = true;
            }
            if(txtRespuesta.Text == string.Empty)
            {

            }
            else
            {
                btnListo.Visible = false;
                btnList.Visible = true;
            }
            if (txtContraseña.Text == string.Empty || txtConfirmar.Text == string.Empty)
            {

            }
            else
            {
                btnList.Visible = false;
                btnListo.Visible = false;
                btnRecuperar.Visible = true;
            }
        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {
            ControladordeTextbox();
        }

        private void txtRespuesta_TextChanged(object sender, EventArgs e)
        {
            ControladordeTextbox();
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            ControladordeTextbox();
        }

        private void txtConfirmar_TextChanged(object sender, EventArgs e)
        {
            ControladordeTextbox();
        }

        private void btnRecuperar_Click(object sender, EventArgs e)
        {
            
        }

        private void btnListo_Click(object sender, EventArgs e)
        {
            List<Security> list = securityDAO.MostrarDatos();

            foreach (Security item in list)
            {
                if (item.Usuario == txtCorreo.Text)
                {
                    label5.Visible = true;
                    label3.Visible = true;
                    txtRespuesta.Visible = true;
                    btnListo.Visible = false;
                    label5.Text = item.Pregunta;
                }
                else
                {
                    MessageBox.Show("Correo Incorrecto");
                }
            }
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            List<Security> list = securityDAO.MostrarDatos();
            foreach (Security item in list)
            {
                if (item.Respuesta == txtRespuesta.Text)
                {
                    label4.Visible = true;
                    label6.Visible = true;
                    txtContraseña.Visible = true;
                    txtConfirmar.Visible = true;
                    btnList.Visible = false;
                    btnListo.Visible = false;
                }
                else
                {
                    MessageBox.Show("Respuesta Incorrecta");
                }
            }
        }
    }
}
