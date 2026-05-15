using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmSedes : Form
    {
        public FrmSedes() { InitializeComponent(); }

        private void FrmSedes_Load(object sender, EventArgs e)
        {
            dgv.Rows.Add("1", "Sede Principal", "Medellín", "Calle 50 # 45-20, El Poblado", "Activa");
            dgv.Rows.Add("2", "Sede Norte", "Medellín", "Carrera 43A # 1-50, Industriales", "Activa");
            dgv.Rows.Add("3", "Sede Bogotá", "Bogotá", "Av. El Dorado # 68D-35", "Activa");
        }

        private void btnNuevo_Click(object sender, EventArgs e) =>
            MessageBox.Show("Aquí se registrará una nueva sede.", "Próximamente");
    }
}