using System;
using System.Windows.Forms;
using SIGLO360.Tools;

namespace SIGLO360.Presentacion
{
    ///
    /// Ventana de inicio de sesion. Es lo primero que se ve al abrir el programa.
    /// Si el usuario y la contraseña son correctos devuelve DialogResult.OK y Program.cs
    /// abre la ventana principal. Despues de varios intentos fallidos el programa se cierra.
    ///
    public partial class FrmLogin : Form
    {
        private int intentosFallidos = 0;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Shown(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (txtUsuario.Text.Trim() == "")
            {
                lblMensaje.Text = "Escriba el usuario.";
                txtUsuario.Focus();
                return;
            }
            if (txtClave.Text == "")
            {
                lblMensaje.Text = "Escriba la contraseña.";
                txtClave.Focus();
                return;
            }

            if (Sesion.Iniciar(txtUsuario.Text, txtClave.Text))
            {
                DialogResult = DialogResult.OK;     // Program.cs abre la ventana principal
                Close();
                return;
            }

            intentosFallidos++;
            int restantes = Configuracion.IntentosLogin - intentosFallidos;

            if (restantes <= 0)
            {
                MessageBox.Show("Superó el número de intentos permitidos. El programa se cerrará.",
                                "Iniciar sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            lblMensaje.Text = "Usuario o contraseña incorrectos. " +
                              (restantes == 1 ? "Le queda 1 intento." : "Le quedan " + restantes + " intentos.");
            txtClave.Clear();
            txtClave.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }
    }
}
