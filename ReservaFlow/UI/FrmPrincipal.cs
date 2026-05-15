using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmPrincipal : Form
    {
        private string _rol;
        private string _usuario;

        public FrmPrincipal(string rol, string usuario)
        {
            InitializeComponent();
            _rol = rol;
            _usuario = usuario;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblUsuarioActivo.Text = $"👤  {_usuario}  |  {_rol}";
            ConfigurarMenuPorRol();
            MostrarBienvenida();
        }

        private void ConfigurarMenuPorRol()
        {
            // Todos ven reservas
            btnReservas.Visible = true;

            // Solo admin y coordinador ven recursos y reportes
            btnRecursos.Visible = (_rol == "Administrador" || _rol == "Coordinador");
            btnReportes.Visible = (_rol == "Administrador" || _rol == "Coordinador");

            // Solo admin ve usuarios y sedes
            btnUsuarios.Visible = (_rol == "Administrador");
            btnSedes.Visible = (_rol == "Administrador");
        }

        private void MostrarBienvenida()
        {
            pnlContenido.Controls.Clear();
            var lbl = new Label
            {
                Text = $"Bienvenido, {_usuario}\nRol: {_rol}\n\nSelecciona una opción del menú para comenzar.",
                Font = new Font("Segoe UI", 13f),
                ForeColor = Color.FromArgb(80, 80, 80),
                AutoSize = false,
                Size = new Size(600, 200),
                Location = new Point(60, 80),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlContenido.Controls.Add(lbl);
        }

        private void MarcarBotonActivo(Button boton)
        {
            Button[] todos = { btnReservas, btnRecursos, btnUsuarios, btnSedes, btnReportes };
            foreach (var b in todos)
            {
                b.BackColor = Color.FromArgb(31, 78, 121);
                b.ForeColor = Color.White;
            }
            boton.BackColor = Color.FromArgb(46, 117, 182);
            boton.ForeColor = Color.White;
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnReservas);
            AbrirVista(new FrmReservas(_rol));
        }

        private void btnRecursos_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnRecursos);
            AbrirVista(new FrmRecursos());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnUsuarios);
            AbrirVista(new FrmUsuarios());
        }

        private void btnSedes_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnSedes);
            AbrirVista(new FrmSedes());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            MarcarBotonActivo(btnReportes);
            AbrirVista(new FrmReportes());
        }

        private void AbrirVista(Form frm)
        {
            pnlContenido.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(frm);
            frm.Show();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("¿Deseas cerrar sesión?", "Cerrar sesión",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                new FrmLogin().Show();
                this.Close();
            }
        }

        private void FrmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}