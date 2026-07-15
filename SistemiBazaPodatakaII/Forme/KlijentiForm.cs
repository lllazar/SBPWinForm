using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class KlijentiForm : Form
    {
        public KlijentiForm()
        {
            InitializeComponent();
        }

        private void KlijentiForm_Load(object sender, EventArgs e)
        {
            UcitajKlijente();
        }

        private void UcitajKlijente()
        {
            try
            {
                dgvKlijenti.DataSource = null;
                dgvKlijenti.DataSource = DTOManager.VratiSveKlijente();

                UrediKolone();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Greška pri učitavanju klijenata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UrediKolone()
        {
            if (dgvKlijenti.Columns["IdKlijenta"] != null)
                dgvKlijenti.Columns["IdKlijenta"].HeaderText = "ID";

            if (dgvKlijenti.Columns["StatusKlijenta"] != null)
                dgvKlijenti.Columns["StatusKlijenta"].HeaderText = "Status";

            if (dgvKlijenti.Columns["TipKlijenta"] != null)
                dgvKlijenti.Columns["TipKlijenta"].HeaderText = "Tip klijenta";

            if (dgvKlijenti.Columns["Naziv"] != null)
                dgvKlijenti.Columns["Naziv"].HeaderText = "Ime / naziv firme";

            if (dgvKlijenti.Columns["Adresa"] != null)
                dgvKlijenti.Columns["Adresa"].HeaderText = "Adresa";

            if (dgvKlijenti.Columns["Grad"] != null)
                dgvKlijenti.Columns["Grad"].HeaderText = "Grad";

            if (dgvKlijenti.Columns["Telefon"] != null)
                dgvKlijenti.Columns["Telefon"].HeaderText = "Telefon";

            if (dgvKlijenti.Columns["Email"] != null)
                dgvKlijenti.Columns["Email"].HeaderText = "Email";
        }

        private KlijentPregled VratiIzabranogKlijenta()
        {
            if (dgvKlijenti.CurrentRow == null)
            {
                MessageBox.Show(
                    "Izaberite klijenta iz tabele.",
                    "Obaveštenje",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return null;
            }

            return dgvKlijenti.CurrentRow.DataBoundItem as KlijentPregled;
        }

        private void btnOsvezi_Click(object sender, EventArgs e)
        {
            UcitajKlijente();
        }

        private void btnDodajFizicko_Click(object sender, EventArgs e)
        {
            using (KlijentEditForm forma =
                   new KlijentEditForm("FIZICKO_LICE"))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                {
                    UcitajKlijente();
                }
            }
        }

        private void btnDodajPravno_Click(object sender, EventArgs e)
        {
            using (KlijentEditForm forma =
                   new KlijentEditForm("PRAVNO_LICE"))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                {
                    UcitajKlijente();
                }
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            KlijentPregled klijent = VratiIzabranogKlijenta();

            if (klijent == null)
                return;

            using (KlijentEditForm forma =
                   new KlijentEditForm(
                       klijent.TipKlijenta,
                       klijent.IdKlijenta))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                {
                    UcitajKlijente();
                }
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            KlijentPregled klijent = VratiIzabranogKlijenta();

            if (klijent == null)
                return;

            DialogResult rezultat = MessageBox.Show(
                $"Da li želite da obrišete klijenta:\n{klijent.Naziv}?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rezultat != DialogResult.Yes)
                return;

            try
            {
                DTOManager.ObrisiKlijenta(klijent.IdKlijenta);

                MessageBox.Show(
                    "Klijent je uspešno obrisan.",
                    "Uspešno",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                UcitajKlijente();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Klijent nije obrisan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnZatvori_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
