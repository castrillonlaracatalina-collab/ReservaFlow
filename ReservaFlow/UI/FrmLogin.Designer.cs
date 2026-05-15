namespace ReservaFlow.UI
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new Panel();
            this.lblSistema = new Label();
            this.lblSlogan = new Label();
            this.pnlRight = new Panel();
            this.lblTitulo = new Label();
            this.lblSubtitulo = new Label();
            this.lblUsuario = new Label();
            this.txtUsuario = new TextBox();
            this.lblContrasena = new Label();
            this.txtContrasena = new TextBox();
            this.btnIngresar = new Button();
            this.lblError = new Label();
            this.lblVersion = new Label();

            this.SuspendLayout();

            // FORM
            this.Text = "ReservaFlow — Iniciar sesión";
            this.Size = new Size(860, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9f);

            // PANEL IZQUIERDO (azul)
            this.pnlLeft.Size = new Size(360, 500);
            this.pnlLeft.Location = new Point(0, 0);
            this.pnlLeft.BackColor = Color.FromArgb(31, 78, 121);

            this.lblSistema.Text = "ReservaFlow";
            this.lblSistema.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
            this.lblSistema.ForeColor = Color.White;
            this.lblSistema.Size = new Size(320, 50);
            this.lblSistema.Location = new Point(30, 160);
            this.lblSistema.TextAlign = ContentAlignment.MiddleLeft;

            this.lblSlogan.Text = "Sistema de reservas de salas,\nrecursos y vehículos";
            this.lblSlogan.Font = new Font("Segoe UI", 11f);
            this.lblSlogan.ForeColor = Color.FromArgb(189, 215, 238);
            this.lblSlogan.Size = new Size(300, 60);
            this.lblSlogan.Location = new Point(30, 220);

            this.pnlLeft.Controls.Add(this.lblSistema);
            this.pnlLeft.Controls.Add(this.lblSlogan);

            // PANEL DERECHO (blanco)
            this.pnlRight.Size = new Size(500, 500);
            this.pnlRight.Location = new Point(360, 0);
            this.pnlRight.BackColor = Color.White;

            // Título login
            this.lblTitulo.Text = "Iniciar sesión";
            this.lblTitulo.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblTitulo.Size = new Size(380, 40);
            this.lblTitulo.Location = new Point(60, 100);

            this.lblSubtitulo.Text = "Ingresa tus credenciales para continuar";
            this.lblSubtitulo.Font = new Font("Segoe UI", 9f);
            this.lblSubtitulo.ForeColor = Color.FromArgb(100, 100, 100);
            this.lblSubtitulo.Size = new Size(380, 20);
            this.lblSubtitulo.Location = new Point(60, 145);

            // Usuario
            this.lblUsuario.Text = "Usuario";
            this.lblUsuario.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblUsuario.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblUsuario.Size = new Size(380, 18);
            this.lblUsuario.Location = new Point(60, 190);

            this.txtUsuario.Size = new Size(380, 32);
            this.txtUsuario.Location = new Point(60, 210);
            this.txtUsuario.Font = new Font("Segoe UI", 10f);
            this.txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            this.txtUsuario.BackColor = Color.FromArgb(245, 247, 250);

            // Contraseña
            this.lblContrasena.Text = "Contraseña";
            this.lblContrasena.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblContrasena.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblContrasena.Size = new Size(380, 18);
            this.lblContrasena.Location = new Point(60, 258);

            this.txtContrasena.Size = new Size(380, 32);
            this.txtContrasena.Location = new Point(60, 278);
            this.txtContrasena.Font = new Font("Segoe UI", 10f);
            this.txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            this.txtContrasena.BackColor = Color.FromArgb(245, 247, 250);
            this.txtContrasena.PasswordChar = '●';
            this.txtContrasena.KeyPress += new KeyPressEventHandler(this.txtContrasena_KeyPress);

            // Error
            this.lblError.Text = "";
            this.lblError.Font = new Font("Segoe UI", 9f);
            this.lblError.ForeColor = Color.FromArgb(192, 0, 0);
            this.lblError.Size = new Size(380, 18);
            this.lblError.Location = new Point(60, 318);
            this.lblError.Visible = false;

            // Botón
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.Size = new Size(380, 42);
            this.btnIngresar.Location = new Point(60, 342);
            this.btnIngresar.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            this.btnIngresar.BackColor = Color.FromArgb(31, 78, 121);
            this.btnIngresar.ForeColor = Color.White;
            this.btnIngresar.FlatStyle = FlatStyle.Flat;
            this.btnIngresar.FlatAppearance.BorderSize = 0;
            this.btnIngresar.Cursor = Cursors.Hand;
            this.btnIngresar.Click += new EventHandler(this.btnIngresar_Click);

            // Versión
            this.lblVersion.Text = "v1.0 — Sprint 1";
            this.lblVersion.Font = new Font("Segoe UI", 8f);
            this.lblVersion.ForeColor = Color.FromArgb(180, 180, 180);
            this.lblVersion.Size = new Size(380, 16);
            this.lblVersion.Location = new Point(60, 440);

            this.pnlRight.Controls.AddRange(new Control[] {
                this.lblTitulo, this.lblSubtitulo,
                this.lblUsuario, this.txtUsuario,
                this.lblContrasena, this.txtContrasena,
                this.lblError, this.btnIngresar, this.lblVersion
            });

            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.ResumeLayout(false);
        }

        private Panel pnlLeft, pnlRight;
        private Label lblSistema, lblSlogan, lblTitulo, lblSubtitulo;
        private Label lblUsuario, lblContrasena, lblError, lblVersion;
        private TextBox txtUsuario, txtContrasena;
        private Button btnIngresar;
    }
}