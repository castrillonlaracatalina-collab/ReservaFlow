using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                lblError.Text = "Por favor ingresa usuario y contraseña.";
                lblError.Visible = true;
                return;
            }

            // Validación temporal (Sprint 1 - sin BD aún)
            if (usuario == "admin" && contrasena == "admin123")
            {
                var principal = new FrmPrincipal("Administrador", usuario);
                principal.Show();
                this.Hide();
            }
            else if (usuario == "coord" && contrasena == "coord123")
            {
                var principal = new FrmPrincipal("Coordinador", usuario);
                principal.Show();
                this.Hide();
            }
            else if (usuario == "user" && contrasena == "user123")
            {
                var principal = new FrmPrincipal("Usuario", usuario);
                principal.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "Usuario o contraseña incorrectos.";
                lblError.Visible = true;
                txtContrasena.Clear();
                txtContrasena.Focus();
            }
        }

        private void txtContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnIngresar_Click(sender, e);
        }
    }
}