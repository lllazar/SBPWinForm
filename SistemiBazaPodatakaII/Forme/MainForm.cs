using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnKlijenti_Click(object sender, EventArgs e)
        {
            using (KlijentiForm forma = new KlijentiForm())
            {
                forma.ShowDialog();
            }
        }

        private void btnRacuni_Click(object sender, EventArgs e)
        {
            using (RacuniForm forma = new RacuniForm())
            {
                forma.ShowDialog();
            }
        }

        private void btnFinansije_Click(object sender, EventArgs e)
        {
            using (FinansijeForm forma = new FinansijeForm())
            {
                forma.ShowDialog();
            }
        }

        private void btnOstalo_Click(object sender, EventArgs e)
        {
            using (OstaliPodaciForm forma =
        new OstaliPodaciForm())
            {
                forma.ShowDialog();
            }
        }
    }
}