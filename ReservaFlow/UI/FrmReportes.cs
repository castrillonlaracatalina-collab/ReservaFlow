using System.Drawing;
using System.Windows.Forms;

namespace ReservaFlow.UI
{
    public partial class FrmReportes : Form
    {
        public FrmReportes() { InitializeComponent(); }

        private void FrmReportes_Load(object sender, EventArgs e) => CargarReporte();

        private void CargarReporte()
        {
            dgvOcupacion.Rows.Clear();
            dgvOcupacion.Rows.Add("Sala Bolívar", "18", "36h", "72%");
            dgvOcupacion.Rows.Add("Sala Santander", "12", "48h", "60%");
            dgvOcupacion.Rows.Add("Sala Nariño", "22", "22h", "55%");
            dgvOcupacion.Rows.Add("Aula de Capacitación", "4", "32h", "40%");
            dgvOcupacion.Rows.Add("Toyota Hilux", "8", "64h", "80%");
            dgvOcupacion.Rows.Add("Renault Logan", "14", "28h", "35%");

            dgvAreas.Rows.Clear();
            dgvAreas.Rows.Add("Ventas", "14", "28h", "4");
            dgvAreas.Rows.Add("Marketing", "10", "20h", "3");
            dgvAreas.Rows.Add("RRHH", "8", "16h", "2");
            dgvAreas.Rows.Add("Logística", "6", "48h", "2");
            dgvAreas.Rows.Add("Operaciones", "5", "10h", "2");
            dgvAreas.Rows.Add("Sistemas", "3", "6h", "1");
        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarReporte();
    }
}