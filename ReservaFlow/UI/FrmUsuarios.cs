using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios() { InitializeComponent(); }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            dgv.Rows.Add("1", "Carlos Mendoza", "admin@reservaflow.co", "Administrador", "Sistemas", "Activo");
            dgv.Rows.Add("2", "Laura Gómez", "coord1@reservaflow.co", "Coordinador", "Operaciones", "Activo");
            dgv.Rows.Add("3", "Diego Ramírez", "coord2@reservaflow.co", "Coordinador", "Logística", "Activo");
            dgv.Rows.Add("4", "Ana Torres", "usuario1@reservaflow.co", "Usuario", "Ventas", "Activo");
            dgv.Rows.Add("5", "Marcos Jiménez", "usuario2@reservaflow.co", "Usuario", "Marketing", "Activo");
            dgv.Rows.Add("6", "Sandra López", "usuario3@reservaflow.co", "Usuario", "RRHH", "Activo");
        }

        private void btnNuevo_Click(object sender, EventArgs e) =>
            MessageBox.Show("Aquí se abrirá el formulario de nuevo usuario.", "Próximamente");

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (MessageBox.Show("¿Desactivar este usuario?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                dgv.CurrentRow.Cells["Estado"].Value = "Inactivo";
        }
    }
}