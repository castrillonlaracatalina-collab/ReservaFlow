namespace ReservaFlow.UI
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new Panel();
            this.lblMenu = new Label();
            this.btnReservas = new Button();
            this.btnRecursos = new Button();
            this.btnUsuarios = new Button();
            this.btnSedes = new Button();
            this.btnReportes = new Button();
            this.btnCerrarSesion = new Button();
            this.pnlTopbar = new Panel();
            this.lblTitulo = new Label();
            this.lblUsuarioActivo = new Label();
            this.pnlContenido = new Panel();

            this.SuspendLayout();

            // FORM
            this.Text = "ReservaFlow";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 9f);
            this.Load += new EventHandler(this.FrmPrincipal_Load);
            this.FormClosed += new FormClosedEventHandler(this.FrmPrincipal_FormClosed);

            // TOPBAR
            this.pnlTopbar.Dock = DockStyle.Top;
            this.pnlTopbar.Height = 52;
            this.pnlTopbar.BackColor = Color.FromArgb(31, 78, 121);

            this.lblTitulo.Text = "ReservaFlow";
            this.lblTitulo.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Size = new Size(200, 52);
            this.lblTitulo.Location = new Point(16, 0);
            this.lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

            this.lblUsuarioActivo.Font = new Font("Segoe UI", 9f);
            this.lblUsuarioActivo.ForeColor = Color.FromArgb(189, 215, 238);
            this.lblUsuarioActivo.Size = new Size(500, 52);
            this.lblUsuarioActivo.Location = new Point(220, 0);
            this.lblUsuarioActivo.TextAlign = ContentAlignment.MiddleLeft;

            this.pnlTopbar.Controls.Add(this.lblTitulo);
            this.pnlTopbar.Controls.Add(this.lblUsuarioActivo);

            // SIDEBAR
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Width = 200;
            this.pnlSidebar.BackColor = Color.FromArgb(31, 78, 121);
            this.pnlSidebar.Padding = new Padding(0, 8, 0, 0);

            this.lblMenu.Text = "MENÚ";
            this.lblMenu.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            this.lblMenu.ForeColor = Color.FromArgb(120, 160, 200);
            this.lblMenu.Size = new Size(200, 28);
            this.lblMenu.Location = new Point(0, 12);
            this.lblMenu.TextAlign = ContentAlignment.MiddleLeft;
            this.lblMenu.Padding = new Padding(18, 0, 0, 0);

            Button[] botonesMenu = CrearBotonesMenu();
            botonesMenu[0].Location = new Point(0, 44);
            botonesMenu[1].Location = new Point(0, 92);
            botonesMenu[2].Location = new Point(0, 140);
            botonesMenu[3].Location = new Point(0, 188);
            botonesMenu[4].Location = new Point(0, 236);

            this.btnCerrarSesion.Text = "  Cerrar sesión";
            this.btnCerrarSesion.Size = new Size(200, 44);
            this.btnCerrarSesion.Location = new Point(0, 560);
            this.btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.btnCerrarSesion.BackColor = Color.FromArgb(192, 0, 0);
            this.btnCerrarSesion.ForeColor = Color.White;
            this.btnCerrarSesion.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.Cursor = Cursors.Hand;
            this.btnCerrarSesion.Click += new EventHandler(this.btnCerrarSesion_Click);

            this.pnlSidebar.Controls.Add(this.lblMenu);
            this.pnlSidebar.Controls.AddRange(botonesMenu);
            this.pnlSidebar.Controls.Add(this.btnCerrarSesion);

            // CONTENIDO
            this.pnlContenido.Dock = DockStyle.Fill;
            this.pnlContenido.BackColor = Color.FromArgb(240, 242, 245);
            this.pnlContenido.Padding = new Padding(20);

            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopbar);

            this.ResumeLayout(false);
        }

        private Button[] CrearBotonesMenu()
        {
            string[] textos = { "  Reservas", "  Recursos", "  Usuarios", "  Sedes", "  Reportes" };
            Button[] botones = { btnReservas, btnRecursos, btnUsuarios, btnSedes, btnReportes };
            EventHandler[] eventos = {
                btnReservas_Click, btnRecursos_Click,
                btnUsuarios_Click, btnSedes_Click, btnReportes_Click
            };

            for (int i = 0; i < botones.Length; i++)
            {
                botones[i] = new Button();
                botones[i].Text = textos[i];
                botones[i].Size = new Size(200, 44);
                botones[i].FlatStyle = FlatStyle.Flat;
                botones[i].FlatAppearance.BorderSize = 0;
                botones[i].BackColor = Color.FromArgb(31, 78, 121);
                botones[i].ForeColor = Color.White;
                botones[i].Font = new Font("Segoe UI", 10f);
                botones[i].TextAlign = ContentAlignment.MiddleLeft;
                botones[i].Cursor = Cursors.Hand;
                botones[i].Click += eventos[i];
            }

            this.btnReservas = botones[0];
            this.btnRecursos = botones[1];
            this.btnUsuarios = botones[2];
            this.btnSedes = botones[3];
            this.btnReportes = botones[4];

            return botones;
        }

        private Panel pnlSidebar, pnlTopbar, pnlContenido;
        private Label lblMenu, lblTitulo, lblUsuarioActivo;
        private Button btnReservas, btnRecursos, btnUsuarios, btnSedes, btnReportes, btnCerrarSesion;
    }
}