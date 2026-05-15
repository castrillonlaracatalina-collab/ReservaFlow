namespace ReservaFlow.UI
{
    partial class FrmReportes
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
            this.lblOcupacion = new Label();
            this.dgvOcupacion = new DataGridView();
            this.lblAreas = new Label();
            this.dgvAreas = new DataGridView();
            this.btnActualizar = new Button();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 9f);
            this.Load += new EventHandler(this.FrmReportes_Load);

            this.lblTitulo.Text = "Reportes";
            this.lblTitulo.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblTitulo.Location = new Point(20, 20);
            this.lblTitulo.Size = new Size(300, 36);

            this.btnActualizar.Text = "↺ Actualizar";
            this.btnActualizar.Location = new Point(20, 64);
            this.btnActualizar.Size = new Size(130, 32);
            this.btnActualizar.BackColor = Color.FromArgb(46, 117, 182);
            this.btnActualizar.ForeColor = Color.White;
            this.btnActualizar.FlatStyle = FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnActualizar.Cursor = Cursors.Hand;
            this.btnActualizar.Click += new EventHandler(this.btnActualizar_Click);

            this.lblOcupacion.Text = "Ocupación por recurso (mayo 2025)";
            this.lblOcupacion.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            this.lblOcupacion.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblOcupacion.Location = new Point(20, 108);
            this.lblOcupacion.Size = new Size(400, 24);

            this.dgvOcupacion.Location = new Point(20, 136);
            this.dgvOcupacion.Size = new Size(840, 180);
            ConfigGrid(this.dgvOcupacion);
            this.dgvOcupacion.Columns.Add("Recurso", "Recurso");
            this.dgvOcupacion.Columns.Add("Reservas", "N° Reservas");
            this.dgvOcupacion.Columns.Add("Horas", "Horas usadas");
            this.dgvOcupacion.Columns.Add("Ocupacion", "% Ocupación");
            this.dgvOcupacion.Columns["Recurso"].Width = 220;
            this.dgvOcupacion.Columns["Reservas"].Width = 110;
            this.dgvOcupacion.Columns["Horas"].Width = 110;
            this.dgvOcupacion.Columns["Ocupacion"].Width = 110;

            this.lblAreas.Text = "Reservas por área";
            this.lblAreas.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            this.lblAreas.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblAreas.Location = new Point(20, 332);
            this.lblAreas.Size = new Size(300, 24);

            this.dgvAreas.Location = new Point(20, 360);
            this.dgvAreas.Size = new Size(840, 180);
            ConfigGrid(this.dgvAreas);
            this.dgvAreas.Columns.Add("Area", "Área");
            this.dgvAreas.Columns.Add("Reservas", "N° Reservas");
            this.dgvAreas.Columns.Add("Horas", "Horas totales");
            this.dgvAreas.Columns.Add("Usuarios", "Usuarios activos");
            this.dgvAreas.Columns["Area"].Width = 180;
            this.dgvAreas.Columns["Reservas"].Width = 120;
            this.dgvAreas.Columns["Horas"].Width = 120;
            this.dgvAreas.Columns["Usuarios"].Width = 130;

            this.Controls.AddRange(new Control[] {
                this.lblTitulo, this.btnActualizar,
                this.lblOcupacion, this.dgvOcupacion,
                this.lblAreas, this.dgvAreas
            });
            this.ResumeLayout(false);
        }

        private void ConfigGrid(DataGridView g)
        {
            g.BackgroundColor = Color.White;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.Font = new Font("Segoe UI", 9f);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.EnableHeadersVisualStyles = false;
            g.RowTemplate.Height = 30;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);
        }

        private Label lblTitulo, lblOcupacion, lblAreas;
        private Button btnActualizar;
        private DataGridView dgvOcupacion, dgvAreas;
    }
}