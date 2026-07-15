using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class FinansijeForm : Form
    {
        public FinansijeForm()
        {
            InitializeComponent();
        }

        private void btnTransakcije_Click(
            object sender,
            EventArgs e)
        {
            using (TransakcijeForm forma = new TransakcijeForm()) { forma.ShowDialog(); }
        }

        private void btnKrediti_Click(
            object sender,
            EventArgs e)
        {
            using (KreditiForm forma =
        new KreditiForm())
            {
                forma.ShowDialog();
            }
        }

        private void btnDepoziti_Click(
            object sender,
            EventArgs e)
        {
            using (DepozitiForm forma =
       new DepozitiForm())
            {
                forma.ShowDialog();
            }
        }

        private void btnKamate_Click(
            object sender,
            EventArgs e)
        {
            using (KamateForm forma =
        new KamateForm())
            {
                forma.ShowDialog();
            }
        }
    }
}
