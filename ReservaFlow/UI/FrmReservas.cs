using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmReservas : Form
    {
        private string _rol;

        public FrmReservas(string rol = "Usuario")
        {
            InitializeComponent();
            _rol = rol;
        }

        private void FrmReservas_Load(object sender, EventArgs e)
        {
            CargarDatosEjemplo();
            btnNueva.Visible = true;
            btnAprobar.Visible = (_rol == "Administrador" || _rol == "Coordinador");
            btnCancelar.Visible = true;
        }

        private void CargarDatosEjemplo()
        {
            dgvReservas.Rows.Clear();
            dgvReservas.Rows.Add("001", "Sala Bolívar", "15/05/2025", "09:00 - 10:00", "Ana Torres", "Reunión Q2", "Confirmada");
            dgvReservas.Rows.Add("002", "Sala Santander", "15/05/2025", "10:00 - 12:00", "Marcos J.", "Lanzamiento campaña", "Confirmada");
            dgvReservas.Rows.Add("003", "Toyota Hilux", "16/05/2025", "08:00 - 17:00", "Ana Torres", "Visita cliente Envigado", "Pendiente");
            dgvReservas.Rows.Add("004", "Sala Nariño", "15/05/2025", "14:00 - 15:00", "Sandra L.", "Entrevista RRHH", "Confirmada");
            dgvReservas.Rows.Add("005", "Aula Capacitación", "20/05/2025", "08:00 - 17:00", "Ana Torres", "Capacitación Excel", "Pendiente");
            dgvReservas.Rows.Add("006", "Sala Bolívar", "14/05/2025", "09:00 - 10:00", "Marcos J.", "Reunión cancelada", "Cancelada");

            ColorizarFilas();
        }

        private void ColorizarFilas()
        {
            foreach (DataGridViewRow row in dgvReservas.Rows)
            {
                if (row.IsNewRow) continue;
                string estado = row.Cells[6].Value?.ToString() ?? "";
                row.Cells[6].Style.ForeColor = estado switch
                {
                    "Confirmada" => Color.FromArgb(0, 128, 0),
                    "Pendiente" => Color.FromArgb(180, 120, 0),
                    "Cancelada" => Color.FromArgb(180, 0, 0),
                    _ => Color.Black
                };
                row.Cells[6].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            var frm = new FrmNuevaReserva();
            frm.ShowDialog();
            CargarDatosEjemplo();
        }

        private void btnAprobar_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null) return;
            string estado = dgvReservas.CurrentRow.Cells[6].Value?.ToString() ?? "";
            if (estado != "Pendiente")
            {
                MessageBox.Show("Solo se pueden aprobar reservas en estado Pendiente.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            dgvReservas.CurrentRow.Cells[6].Value = "Confirmada";
            ColorizarFilas();
            MessageBox.Show("Reserva aprobada exitosamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null) return;
            var res = MessageBox.Show("¿Deseas cancelar esta reserva?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                dgvReservas.CurrentRow.Cells[6].Value = "Cancelada";
                ColorizarFilas();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();
            foreach (DataGridViewRow row in dgvReservas.Rows)
            {
                if (row.IsNewRow) continue;
                bool coincide = false;
                foreach (DataGridViewCell cell in row.Cells)
                    if (cell.Value?.ToString().ToLower().Contains(filtro) == true)
                    { coincide = true; break; }
                row.Visible = coincide;
            }
        }
    }
}