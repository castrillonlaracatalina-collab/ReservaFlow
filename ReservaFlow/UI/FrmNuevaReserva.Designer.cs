namespace ReservaFlow.UI
{
    partial class FrmNuevaReserva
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
            this.lblRecurso = new Label();
            this.cmbRecurso = new ComboBox();
            this.lblFecha = new Label();
            this.dtpFecha = new DateTimePicker();
            this.lblInicio = new Label();
            this.dtpInicio = new DateTimePicker();
            this.lblFin = new Label();
            this.dtpFin = new DateTimePicker();
            this.lblTituloRes = new Label();
            this.txtTitulo = new TextBox();
            this.lblDescripcion = new Label();
            this.txtDescripcion = new TextBox();
            this.btnSugerir = new Button();
            this.lblSugerencia = new Label();
            this.btnGuardar = new Button();
            this.btnCancelar = new Button();
            this.SuspendLayout();

            this.Text = "Nueva Reserva";
            this.Size = new Size(520, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9f);
            this.Load += new EventHandler(this.FrmNuevaReserva_Load);

            // Título
            this.lblTitulo.Text = "Nueva reserva";
            this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            this.lblTitulo.Location = new Point(24, 20);
            this.lblTitulo.Size = new Size(460, 34);

            // Recurso
            this.lblRecurso.Text = "Recurso";
            this.lblRecurso.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblRecurso.Location = new Point(24, 70);
            this.lblRecurso.Size = new Size(200, 18);

            this.cmbRecurso.Location = new Point(24, 90);
            this.cmbRecurso.Size = new Size(300, 26);
            this.cmbRecurso.Font = new Font("Segoe UI", 10f);
            this.cmbRecurso.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnSugerir.Text = "★ Sugerir";
            this.btnSugerir.Location = new Point(334, 88);
            this.btnSugerir.Size = new Size(140, 30);
            this.btnSugerir.BackColor = Color.FromArgb(46, 117, 182);
            this.btnSugerir.ForeColor = Color.White;
            this.btnSugerir.FlatStyle = FlatStyle.Flat;
            this.btnSugerir.FlatAppearance.BorderSize = 0;
            this.btnSugerir.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.btnSugerir.Cursor = Cursors.Hand;
            this.btnSugerir.Click += new EventHandler(this.btnSugerir_Click);

            this.lblSugerencia.Text = "";
            this.lblSugerencia.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            this.lblSugerencia.Location = new Point(24, 124);
            this.lblSugerencia.Size = new Size(450, 20);
            this.lblSugerencia.Visible = false;

            // Fecha
            this.lblFecha.Text = "Fecha";
            this.lblFecha.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblFecha.Location = new Point(24, 152);
            this.lblFecha.Size = new Size(140, 18);

            this.dtpFecha.Location = new Point(24, 172);
            this.dtpFecha.Size = new Size(180, 26);
            this.dtpFecha.Format = DateTimePickerFormat.Short;

            // Hora inicio
            this.lblInicio.Text = "Hora inicio";
            this.lblInicio.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblInicio.Location = new Point(220, 152);
            this.lblInicio.Size = new Size(120, 18);

            this.dtpInicio.Location = new Point(220, 172);
            this.dtpInicio.Size = new Size(130, 26);
            this.dtpInicio.Format = DateTimePickerFormat.Time;
            this.dtpInicio.ShowUpDown = true;

            // Hora fin
            this.lblFin.Text = "Hora fin";
            this.lblFin.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblFin.Location = new Point(364, 152);
            this.lblFin.Size = new Size(120, 18);

            this.dtpFin.Location = new Point(364, 172);
            this.dtpFin.Size = new Size(110, 26);
            this.dtpFin.Format = DateTimePickerFormat.Time;
            this.dtpFin.ShowUpDown = true;

            // Título reserva
            this.lblTituloRes.Text = "Título de la reunión";
            this.lblTituloRes.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblTituloRes.Location = new Point(24, 218);
            this.lblTituloRes.Size = new Size(450, 18);

            this.txtTitulo.Location = new Point(24, 238);
            this.txtTitulo.Size = new Size(450, 28);
            this.txtTitulo.Font = new Font("Segoe UI", 10f);
            this.txtTitulo.BorderStyle = BorderStyle.FixedSingle;
            this.txtTitulo.BackColor = Color.FromArgb(245, 247, 250);

            // Descripción
            this.lblDescripcion.Text = "Descripción (opcional)";
            this.lblDescripcion.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblDescripcion.Location = new Point(24, 278);
            this.lblDescripcion.Size = new Size(450, 18);

            this.txtDescripcion.Location = new Point(24, 298);
            this.txtDescripcion.Size = new Size(450, 70);
            this.txtDescripcion.Font = new Font("Segoe UI", 10f);
            this.txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            this.txtDescripcion.BackColor = Color.FromArgb(245, 247, 250);
            this.txtDescripcion.Multiline = true;

            // Botones
            this.btnGuardar.Text = "Guardar reserva";
            this.btnGuardar.Location = new Point(24, 390);
            this.btnGuardar.Size = new Size(200, 40);
            this.btnGuardar.BackColor = Color.FromArgb(31, 78, 121);
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.btnGuardar.Cursor = Cursors.Hand;
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new Point(234, 390);
            this.btnCancelar.Size = new Size(120, 40);
            this.btnCancelar.BackColor = Color.FromArgb(200, 200, 200);
            this.btnCancelar.ForeColor = Color.FromArgb(60, 60, 60);
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.Font = new Font("Segoe UI", 10f);
            this.btnCancelar.Cursor = Cursors.Hand;
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[] {
                this.lblTitulo,
                this.lblRecurso, this.cmbRecurso, this.btnSugerir, this.lblSugerencia,
                this.lblFecha, this.dtpFecha,
                this.lblInicio, this.dtpInicio,
                this.lblFin, this.dtpFin,
                this.lblTituloRes, this.txtTitulo,
                this.lblDescripcion, this.txtDescripcion,
                this.btnGuardar, this.btnCancelar
            });
            this.ResumeLayout(false);
        }

        private Label lblTitulo, lblRecurso, lblFecha, lblInicio, lblFin;
        private Label lblTituloRes, lblDescripcion, lblSugerencia;
        private ComboBox cmbRecurso;
        private DateTimePicker dtpFecha, dtpInicio, dtpFin;
        private TextBox txtTitulo, txtDescripcion;
        private Button btnSugerir, btnGuardar, btnCancelar;
    }
}