namespace ReservaFlow.UI
{
    partial class FrmRecursos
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
            this.btnEditar = new Button();
            this.btnEliminar = new Button();
            this.dgv = new DataGridView();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 9f);
            this.Load += new EventHandler(this.FrmRecursos_Load);

            this.lblTitulo.Text = "Recursos";
            this.lblTitulo.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblTitulo.Location = new Point(20, 20);
            this.lblTitulo.Size = new Size(300, 36);

            ConfigBtn(this.btnNuevo, "+ Nuevo", new Point(20, 70), Color.FromArgb(31, 78, 121));
            ConfigBtn(this.btnEditar, "✎ Editar", new Point(180, 70), Color.FromArgb(46, 117, 182));
            ConfigBtn(this.btnEliminar, "✖ Eliminar", new Point(300, 70), Color.FromArgb(180, 0, 0));

            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);
            this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);

            this.dgv.Location = new Point(20, 118);
            this.dgv.Size = new Size(840, 440);
            this.dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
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
            this.dgv.Columns.Add("Tipo", "Tipo");
            this.dgv.Columns.Add("Sede", "Sede");
            this.dgv.Columns.Add("Cap", "Capacidad");
            this.dgv.Columns.Add("Estado", "Estado");
            this.dgv.Columns["ID"].Width = 40;
            this.dgv.Columns["Nombre"].Width = 220;
            this.dgv.Columns["Tipo"].Width = 160;
            this.dgv.Columns["Sede"].Width = 150;
            this.dgv.Columns["Cap"].Width = 80;
            this.dgv.Columns["Estado"].Width = 80;

            this.Controls.AddRange(new Control[] { this.lblTitulo, this.btnNuevo, this.btnEditar, this.btnEliminar, this.dgv });
            this.ResumeLayout(false);
        }

        private void ConfigBtn(Button b, string texto, Point loc, Color color)
        {
            b.Text = texto; b.Location = loc; b.Size = new Size(110, 34);
            b.BackColor = color; b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold); b.Cursor = Cursors.Hand;
        }

        private Label lblTitulo;
        private Button btnNuevo, btnEditar, btnEliminar;
        private DataGridView dgv;
    }
}