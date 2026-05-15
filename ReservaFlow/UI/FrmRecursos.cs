using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmRecursos : Form
    {
        public FrmRecursos() { InitializeComponent(); }

        private void FrmRecursos_Load(object sender, EventArgs e)
        {
            dgv.Rows.Add("1", "Sala Bolívar", "Sala de Reuniones", "Sede Principal", "10", "Activo");
            dgv.Rows.Add("2", "Sala Santander", "Sala de Reuniones", "Sede Principal", "20", "Activo");
            dgv.Rows.Add("3", "Sala Nariño", "Sala de Reuniones", "Sede Principal", "6", "Activo");
            dgv.Rows.Add("4", "Aula de Capacitación", "Sala Capacitación", "Sede Principal", "30", "Activo");
            dgv.Rows.Add("5", "Toyota Hilux - ABC123", "Vehículo", "Sede Principal", "-", "Activo");
            dgv.Rows.Add("6", "Renault Logan - XYZ789", "Vehículo", "Sede Principal", "-", "Activo");
            dgv.Rows.Add("7", "Sala Córdoba", "Sala de Reuniones", "Sede Norte", "12", "Activo");
            dgv.Rows.Add("8", "Proyector Epson 1", "Equipo Audiovisual", "Sede Principal", "-", "Activo");
        }

        private void btnNuevo_Click(object sender, EventArgs e) =>
            MessageBox.Show("Aquí se abrirá el formulario de nuevo recurso.", "Próximamente");

        private void btnEditar_Click(object sender, EventArgs e) =>
            MessageBox.Show("Aquí se editará el recurso seleccionado.", "Próximamente");

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (MessageBox.Show("¿Eliminar este recurso?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                dgv.Rows.Remove(dgv.CurrentRow);
        }
    }
}