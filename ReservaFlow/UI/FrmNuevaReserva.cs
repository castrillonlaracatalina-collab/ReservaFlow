using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmNuevaReserva : Form
    {
        public FrmNuevaReserva()
        {
            InitializeComponent();
        }

        private void FrmNuevaReserva_Load(object sender, EventArgs e)
        {
            cmbRecurso.Items.AddRange(new string[] {
                "Sala Bolívar (Cap. 10)",
                "Sala Santander (Cap. 20)",
                "Sala Nariño (Cap. 6)",
                "Aula de Capacitación (Cap. 30)",
                "Toyota Hilux",
                "Renault Logan",
                "Proyector Epson 1"
            });
            cmbRecurso.SelectedIndex = 0;

            dtpFecha.MinDate = DateTime.Today;
            dtpInicio.Value = DateTime.Today.Date.AddHours(8);
            dtpFin.Value = DateTime.Today.Date.AddHours(9);
        }

        private void btnSugerir_Click(object sender, EventArgs e)
        {
            // Sugerencia automática (Sprint 1 - lógica simulada)
            lblSugerencia.Text = "✔ Sugerencia: Sala Nariño — menor uso este mes (2 reservas). ¡Disponible!";
            lblSugerencia.ForeColor = Color.FromArgb(0, 100, 0);
            lblSugerencia.Visible = true;
            cmbRecurso.SelectedIndex = 2;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título de la reserva es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return;
            }

            if (dtpFin.Value <= dtpInicio.Value)
            {
                MessageBox.Show("La hora de fin debe ser posterior a la hora de inicio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((dtpFin.Value - dtpInicio.Value).TotalHours > 8)
            {
                MessageBox.Show("Una reserva no puede exceder 8 horas.", "Regla de negocio",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Reserva creada exitosamente.\n\n" +
                $"Recurso: {cmbRecurso.SelectedItem}\n" +
                $"Fecha: {dtpFecha.Value:dd/MM/yyyy}\n" +
                $"Horario: {dtpInicio.Value:HH:mm} - {dtpFin.Value:HH:mm}\n" +
                $"Título: {txtTitulo.Text}",
                "Reserva creada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}