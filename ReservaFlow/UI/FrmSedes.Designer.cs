namespace ReservaFlow.UI
{
    partial class FrmSedes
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
            this.btnNuevo = new Button();
            this.dgv = new DataGridView();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 9f);
            this.Load += new EventHandler(this.FrmSedes_Load);

            this.lblTitulo.Text = "Sedes";
            this.lblTitulo.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblTitulo.Location = new Point(20, 20);
            this.lblTitulo.Size = new Size(300, 36);

            this.btnNuevo.Text = "+ Nueva sede";
            this.btnNuevo.Location = new Point(20, 70);
            this.btnNuevo.Size = new Size(140, 34);
            this.btnNuevo.BackColor = Color.FromArgb(31, 78, 121);
            this.btnNuevo.ForeColor = Color.White;
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnNuevo.Cursor = Cursors.Hand;
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);

            this.dgv.Location = new Point(20, 118);
            this.dgv.Size = new Size(740, 300);
            this.dgv.BackgroundColor = Color.White;
            this.dgv.RowHeadersVisible = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Font = new Font("Segoe UI", 9f);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.RowTemplate.Height = 32;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);

            this.dgv.Columns.Add("ID", "ID");
            this.dgv.Columns.Add("Nombre", "Nombre");
            this.dgv.Columns.Add("Ciudad", "Ciudad");
            this.dgv.Columns.Add("Direccion", "Dirección");
            this.dgv.Columns.Add("Estado", "Estado");
            this.dgv.Columns["ID"].Width = 40;
            this.dgv.Columns["Nombre"].Width = 160;
            this.dgv.Columns["Ciudad"].Width = 100;
            this.dgv.Columns["Direccion"].Width = 300;
            this.dgv.Columns["Estado"].Width = 80;

            this.Controls.AddRange(new Control[] { this.lblTitulo, this.btnNuevo, this.dgv });
            this.ResumeLayout(false);
        }

        private Label lblTitulo;
        private Button btnNuevo;
        private DataGridView dgv;
    }
}