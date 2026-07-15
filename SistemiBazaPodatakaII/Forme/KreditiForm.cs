using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class KreditiForm : Form
    {
        public KreditiForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void KreditiForm_Load(
        object sender,
        EventArgs e)
        {
            UcitajKredite();
        }

        private void UcitajKredite()
        {
            try
            {
                dgvKrediti.DataSource =
                    DTOManager.VratiSveKredite();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private bool ValidirajPodatke(
            out int idKredita,
            out int idKlijenta,
            out int idIzvora)
        {
            idKredita = 0;
            idKlijenta = 0;
            idIzvora = 0;

            if (!int.TryParse(
                    txtIdKredita.Text,
                    out idKredita))
            {
                MessageBox.Show(
                    "ID kredita mora biti broj.");

                return false;
            }

            if (!int.TryParse(
                    txtIdKlijenta.Text,
                    out idKlijenta))
            {
                MessageBox.Show(
                    "ID klijenta mora biti broj.");

                return false;
            }

            if (!int.TryParse(
                    txtIdIzvora.Text,
                    out idIzvora))
            {
                MessageBox.Show(
                    "ID izvora kamate mora biti broj.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtBrojRacuna.Text))
            {
                MessageBox.Show(
                    "Unesite broj računa.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtStatus.Text))
            {
                MessageBox.Show(
                    "Unesite status kredita.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtValuta.Text))
            {
                MessageBox.Show(
                    "Unesite valutu kredita.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtNamena.Text))
            {
                MessageBox.Show(
                    "Unesite namenu kredita.");

                return false;
            }

            if (numIznos.Value <= 0)
            {
                MessageBox.Show(
                    "Iznos kredita mora biti veći od nule.");

                return false;
            }

            if (numRokOtplate.Value <= 0)
            {
                MessageBox.Show(
                    "Rok otplate mora biti veći od nule.");

                return false;
            }

            return true;
        }

        private KreditBasic NapraviDTO(
            int idKredita,
            int idKlijenta,
            int idIzvora)
        {
            return new KreditBasic
            {
                IdKredita = idKredita,

                KamatnaStopaKredita =
                    numKamatnaStopa.Value,

                StatusKredita =
                    txtStatus.Text.Trim().ToUpper(),

                IznosKredita =
                    numIznos.Value,

                DatumOdobrenja =
                    dtpDatumOdobrenja.Value.Date,

                ValutaKredita =
                    txtValuta.Text.Trim().ToUpper(),

                KomentarZaKredit = "",

                RokOtplateUMesecima =
                    (int)numRokOtplate.Value,

                MesecnaRata =
                    numMesecnaRata.Value,

                DatumDospeca =
                    dtpDatumDospeca.Value.Date,

                NamenaKredita =
                    txtNamena.Text.Trim().ToUpper(),

                BrojRacuna =
                    txtBrojRacuna.Text.Trim(),

                IdKlijenta =
                    idKlijenta,

                IdIzvora =
                    idIzvora
            };
        }

        private void btnDodaj_Click(
            object sender,
            EventArgs e)
        {
            if (!ValidirajPodatke(
                    out int idKredita,
                    out int idKlijenta,
                    out int idIzvora))
            {
                return;
            }

            try
            {
                KreditBasic kredit =
                    NapraviDTO(
                        idKredita,
                        idKlijenta,
                        idIzvora);

                DTOManager.SacuvajKredit(kredit);

                MessageBox.Show(
                    "Kredit je uspešno dodat.");

                UcitajKredite();
                OcistiPolja();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private void btnIzmeni_Click(
            object sender,
            EventArgs e)
        {
            if (!ValidirajPodatke(
                    out int idKredita,
                    out int idKlijenta,
                    out int idIzvora))
            {
                return;
            }

            try
            {
                KreditBasic kredit =
                    NapraviDTO(
                        idKredita,
                        idKlijenta,
                        idIzvora);

                DTOManager.IzmeniKredit(kredit);

                MessageBox.Show(
                    "Kredit je uspešno izmenjen.");

                UcitajKredite();
                OcistiPolja();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private void btnObrisi_Click(
            object sender,
            EventArgs e)
        {
            if (!int.TryParse(
                    txtIdKredita.Text,
                    out int idKredita))
            {
                MessageBox.Show(
                    "Izaberite kredit iz tabele.");

                return;
            }

            DialogResult odgovor =
                MessageBox.Show(
                    "Da li želite da obrišete kredit?",
                    "Brisanje",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DTOManager.ObrisiKredit(idKredita);

                MessageBox.Show(
                    "Kredit je obrisan.");

                UcitajKredite();
                OcistiPolja();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private void dgvKrediti_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            KreditBasic kredit =
                dgvKrediti.Rows[e.RowIndex]
                    .DataBoundItem as KreditBasic;

            if (kredit == null)
            {
                return;
            }

            txtIdKredita.Text =
                kredit.IdKredita.ToString();

            numKamatnaStopa.Value =
                kredit.KamatnaStopaKredita;

            txtStatus.Text =
                kredit.StatusKredita;

            numIznos.Value =
                kredit.IznosKredita;

            dtpDatumOdobrenja.Value =
                kredit.DatumOdobrenja;

            txtValuta.Text =
                kredit.ValutaKredita;

            numRokOtplate.Value =
                kredit.RokOtplateUMesecima;

            numMesecnaRata.Value =
                kredit.MesecnaRata;

            dtpDatumDospeca.Value =
                kredit.DatumDospeca;

            txtNamena.Text =
                kredit.NamenaKredita;

            txtBrojRacuna.Text =
                kredit.BrojRacuna;

            txtIdKlijenta.Text =
                kredit.IdKlijenta.ToString();

            txtIdIzvora.Text =
                kredit.IdIzvora.ToString();
        }

        private void btnOcisti_Click(
            object sender,
            EventArgs e)
        {
            OcistiPolja();
        }

        private void OcistiPolja()
        {
            txtIdKredita.Clear();
            numKamatnaStopa.Value = 0;
            txtStatus.Clear();
            numIznos.Value = 0;

            dtpDatumOdobrenja.Value =
                DateTime.Today;

            txtValuta.Clear();
            numRokOtplate.Value = 1;
            numMesecnaRata.Value = 0;

            dtpDatumDospeca.Value =
                DateTime.Today;

            txtNamena.Clear();
            txtBrojRacuna.Clear();
            txtIdKlijenta.Clear();
            txtIdIzvora.Clear();

            txtIdKredita.Focus();
        }

        private void PrikaziGresku(Exception ex)
        {
            Exception greska = ex;

            while (greska.InnerException != null)
            {
                greska = greska.InnerException;
            }

            MessageBox.Show(
                greska.Message,
                "Greška",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }


}
