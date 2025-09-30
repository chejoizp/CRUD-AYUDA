using System;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class Form2 : Form
    {
        CN_Usuarios objetoCN = new CN_Usuarios(); // Necesitas crear esta clase

        public Form2()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }


        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña");
                return;
            }

            try
            {
                // Usar tu capa de negocio en lugar de ODBC directo
                string tipoUsuario = objetoCN.VerificarLogin(usuario, password);

                if (!string.IsNullOrEmpty(tipoUsuario))
                {
                    // Abrir formulario principal
                    Form1 principal = new Form1(tipoUsuario, usuario);
                    principal.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void chkcontraseña_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcontraseña.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0'; // Carácter nulo
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }
    }
}