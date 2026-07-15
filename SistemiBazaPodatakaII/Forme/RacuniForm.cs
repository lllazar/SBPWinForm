using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class RacuniForm : Form
    {
        public RacuniForm()
        {
            InitializeComponent();
        }

        private void RacuniForm_Load(object sender, EventArgs e)
        {
            UcitajRacune();
        }

        private void UcitajRacune()
        {
            try
            {
                dgvRacuni.DataSource = null;
                dgvRacuni.DataSource = DTOManager.VratiSveRacune();

                UrediKolone();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Greška pri učitavanju računa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UrediKolone()
        {
            if (dgvRacuni.Columns["BrojRacuna"] != null)
                dgvRacuni.Columns["BrojRacuna"].HeaderText = "Broj računa";

            if (dgvRacuni.Columns["TipRacuna"] != null)
                dgvRacuni.Columns["TipRacuna"].HeaderText = "Tip računa";

            if (dgvRacuni.Columns["DatumOtvaranja"] != null)
                dgvRacuni.Columns["DatumOtvaranja"].HeaderText = "Datum otvaranja";

            if (dgvRacuni.Columns["StatusRacuna"] != null)
                dgvRacuni.Columns["StatusRacuna"].HeaderText = "Status";

            if (dgvRacuni.Columns["TrenutnoStanje"] != null)
                dgvRacuni.Columns["TrenutnoStanje"].HeaderText = "Trenutno stanje";

            if (dgvRacuni.Columns["IdKlijenta"] != null)
                dgvRacuni.Columns["IdKlijenta"].HeaderText = "ID klijenta";

            if (dgvRacuni.Columns["IdIzvora"] != null)
                dgvRacuni.Columns["IdIzvora"].HeaderText = "ID izvora";
        }

        private RacunPregled VratiIzabraniRacun()
        {
            if (dgvRacuni.CurrentRow == null)
            {
                MessageBox.Show("Izaberite račun iz tabele.");
                return null;
            }

            return dgvRacuni.CurrentRow.DataBoundItem as RacunPregled;
        }

        private void btnOsvezi_Click(object sender, EventArgs e)
        {
            UcitajRacune();
        }

        private void btnDodajTekuci_Click(object sender, EventArgs e)
        {
            using (RacunEditForm forma = new RacunEditForm("TEKUCI"))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                    UcitajRacune();
            }
        }

        private void btnDodajZiro_Click(object sender, EventArgs e)
        {
            using (RacunEditForm forma = new RacunEditForm("ZIRO"))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                    UcitajRacune();
            }
        }

        private void btnDodajDevizni_Click(object sender, EventArgs e)
        {
            using (RacunEditForm forma = new RacunEditForm("DEVIZNI"))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                    UcitajRacune();
            }
        }

        private void btnDodajStedni_Click(object sender, EventArgs e)
        {
            using (RacunEditForm forma = new RacunEditForm("STEDNI"))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                    UcitajRacune();
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            RacunPregled racun = VratiIzabraniRacun();

            if (racun == null)
                return;

            using (RacunEditForm forma =
                   new RacunEditForm(
                       racun.TipRacuna,
                       racun.BrojRacuna))
            {
                if (forma.ShowDialog() == DialogResult.OK)
                    UcitajRacune();
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            RacunPregled racun = VratiIzabraniRacun();

            if (racun == null)
                return;

            DialogResult rezultat = MessageBox.Show(
                $"Da li želite da obrišete račun:\n{racun.BrojRacuna}?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rezultat != DialogResult.Yes)
                return;

            try
            {
                DTOManager.ObrisiRacun(racun.BrojRacuna);

                MessageBox.Show("Račun je uspešno obrisan.");
                UcitajRacune();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Račun nije obrisan",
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
