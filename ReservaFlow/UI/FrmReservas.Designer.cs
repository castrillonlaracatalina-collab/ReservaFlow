namespace ReservaFlow.UI
{
    partial class FrmReservas
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label();
            this.txtBuscar = new TextBox();
            this.lblBuscar = new Label();
            this.btnNueva = new Button();
            this.btnAprobar = new Button();
            this.btnCancelar = new Button();
            this.dgvReservas = new DataGridView();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 9f);
            this.Load += new EventHandler(this.FrmReservas_Load);

            this.lblTitulo.Text = "Reservas";
            this.lblTitulo.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblTitulo.Location = new Point(20, 20);
            this.lblTitulo.Size = new Size(300, 36);

            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.Location = new Point(20, 70);
            this.lblBuscar.Size = new Size(60, 24);
            this.lblBuscar.TextAlign = ContentAlignment.MiddleLeft;

            this.txtBuscar.Location = new Point(82, 68);
            this.txtBuscar.Size = new Size(260, 26);
            this.txtBuscar.Font = new Font("Segoe UI", 10f);
            this.txtBuscar.TextChanged += new EventHandler(this.txtBuscar_TextChanged);

            this.btnNueva.Text = "+ Nueva reserva";
            this.btnNueva.Location = new Point(20, 110);
            this.btnNueva.Size = new Size(150, 34);
            this.btnNueva.BackColor = Color.FromArgb(31, 78, 121);
            this.btnNueva.ForeColor = Color.White;
            this.btnNueva.FlatStyle = FlatStyle.Flat;
            this.btnNueva.FlatAppearance.BorderSize = 0;
            this.btnNueva.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnNueva.Cursor = Cursors.Hand;
            this.btnNueva.Click += new EventHandler(this.btnNueva_Click);

            this.btnAprobar.Text = "✔ Aprobar";
            this.btnAprobar.Location = new Point(180, 110);
            this.btnAprobar.Size = new Size(110, 34);
            this.btnAprobar.BackColor = Color.FromArgb(0, 128, 0);
            this.btnAprobar.ForeColor = Color.White;
            this.btnAprobar.FlatStyle = FlatStyle.Flat;
            this.btnAprobar.FlatAppearance.BorderSize = 0;
            this.btnAprobar.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnAprobar.Cursor = Cursors.Hand;
            this.btnAprobar.Click += new EventHandler(this.btnAprobar_Click);

            this.btnCancelar.Text = "✖ Cancelar";
            this.btnCancelar.Location = new Point(300, 110);
            this.btnCancelar.Size = new Size(110, 34);
            this.btnCancelar.BackColor = Color.FromArgb(180, 0, 0);
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnCancelar.Cursor = Cursors.Hand;
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            this.dgvReservas.Location = new Point(20, 158);
            this.dgvReservas.Size = new Size(840, 420);
            this.dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            this.dgvReservas.BackgroundColor = Color.White;
            this.dgvReservas.BorderStyle = BorderStyle.FixedSingle;
            this.dgvReservas.RowHeadersVisible = false;
            this.dgvReservas.AllowUserToAddRows = false;
            this.dgvReservas.ReadOnly = true;
            this.dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservas.Font = new Font("Segoe UI", 9f);
            this.dgvReservas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
            this.dgvReservas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvReservas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.dgvReservas.EnableHeadersVisualStyles = false;
            this.dgvReservas.RowTemplate.Height = 32;
            this.dgvReservas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);

            this.dgvReservas.Columns.Add("ID", "ID");
            this.dgvReservas.Columns.Add("Recurso", "Recurso");
            this.dgvReservas.Columns.Add("Fecha", "Fecha");
            this.dgvReservas.Columns.Add("Horario", "Horario");
            this.dgvReservas.Columns.Add("Usuario", "Usuario");
            this.dgvReservas.Columns.Add("Titulo", "Título");
            this.dgvReservas.Columns.Add("Estado", "Estado");

            this.dgvReservas.Columns["ID"].Width = 50;
            this.dgvReservas.Columns["Recurso"].Width = 150;
            this.dgvReservas.Columns["Fecha"].Width = 100;
            this.dgvReservas.Columns["Horario"].Width = 120;
            this.dgvReservas.Columns["Usuario"].Width = 120;
            this.dgvReservas.Columns["Titulo"].Width = 200;
            this.dgvReservas.Columns["Estado"].Width = 100;

            this.Controls.AddRange(new Control[] {
                this.lblTitulo, this.lblBuscar, this.txtBuscar,
                this.btnNueva, this.btnAprobar, this.btnCancelar,
                this.dgvReservas
            });
            this.ResumeLayout(false);
        }

        private Label lblTitulo, lblBuscar;
        private TextBox txtBuscar;
        private Button btnNueva, btnAprobar, btnCancelar;
        private DataGridView dgvReservas;
    }
}