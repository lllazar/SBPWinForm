using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class TransakcijeForm : Form
    {
        public TransakcijeForm()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }


    private void TransakcijeForm_Load(object sender, EventArgs e)
        {
            UcitajTransakcije();
        }

        private void UcitajTransakcije()
        {
            try
            {
                dgvTransakcije.DataSource =
                    DTOManager.VratiSveTransakcije();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private bool ValidirajPodatke(out int id)
        {
            id = 0;

            if (!int.TryParse(txtIdTransakcije.Text, out id))
            {
                MessageBox.Show(
                    "ID transakcije mora biti broj.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtTipTransakcije.Text))
            {
                MessageBox.Show(
                    "Unesite tip transakcije.");

                return false;
            }

            if (numIznos.Value <= 0)
            {
                MessageBox.Show(
                    "Iznos mora biti veći od nule.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtBrojRacuna.Text))
            {
                MessageBox.Show(
                    "Unesite broj računa.");

                return false;
            }

            return true;
        }

        private TransakcijaBasic NapraviDTO(int id)
        {
            return new TransakcijaBasic
            {
                IdTransakcije = id,

                TipTransakcije =
                    txtTipTransakcije.Text.Trim(),

                OpisTransakcije =
                    txtOpis.Text.Trim(),

                IznosTransakcije =
                    numIznos.Value,

                StatusTransakcije =
                    txtStatus.Text.Trim(),

                ValutaTransakcije =
                    txtValuta.Text.Trim().ToUpper(),

                NazivPrimaoca =
                    txtNazivPrimaoca.Text.Trim(),

                RacunPrimaoca =
                    txtRacunPrimaoca.Text.Trim(),

                Referenca = "",

                KomentarTransakcije = "",

                DatumVremeIzvrsenjaTrans =
                    dtpDatum.Value,

                BrojRacuna =
                    txtBrojRacuna.Text.Trim()
            };
        }

        private void btnDodaj_Click(
            object sender,
            EventArgs e)
        {
            if (!ValidirajPodatke(out int id))
            {
                return;
            }

            try
            {
                DTOManager.SacuvajTransakciju(
                    NapraviDTO(id));

                MessageBox.Show(
                    "Transakcija je uspešno dodata.");

                UcitajTransakcije();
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
            if (!ValidirajPodatke(out int id))
            {
                return;
            }

            try
            {
                DTOManager.IzmeniTransakciju(
                    NapraviDTO(id));

                MessageBox.Show(
                    "Transakcija je izmenjena.");

                UcitajTransakcije();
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
                    txtIdTransakcije.Text,
                    out int id))
            {
                MessageBox.Show(
                    "Izaberite transakciju iz tabele.");

                return;
            }

            DialogResult odgovor =
                MessageBox.Show(
                    "Da li želite da obrišete transakciju?",
                    "Brisanje",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DTOManager.ObrisiTransakciju(id);

                UcitajTransakcije();
                OcistiPolja();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private void dgvTransakcije_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            TransakcijaBasic transakcija =
                dgvTransakcije.Rows[e.RowIndex]
                    .DataBoundItem as TransakcijaBasic;

            if (transakcija == null)
            {
                return;
            }

            txtIdTransakcije.Text =
                transakcija.IdTransakcije.ToString();

            txtTipTransakcije.Text =
                transakcija.TipTransakcije;

            txtOpis.Text =
                transakcija.OpisTransakcije;

            numIznos.Value =
                transakcija.IznosTransakcije;

            txtStatus.Text =
                transakcija.StatusTransakcije;

            txtValuta.Text =
                transakcija.ValutaTransakcije;

            txtNazivPrimaoca.Text =
                transakcija.NazivPrimaoca;

            txtRacunPrimaoca.Text =
                transakcija.RacunPrimaoca;

            txtBrojRacuna.Text =
                transakcija.BrojRacuna;

            dtpDatum.Value =
                transakcija.DatumVremeIzvrsenjaTrans;
        }

        private void btnOcisti_Click(
            object sender,
            EventArgs e)
        {
            OcistiPolja();
        }

        private void OcistiPolja()
        {
            txtIdTransakcije.Clear();
            txtTipTransakcije.Clear();
            txtOpis.Clear();
            numIznos.Value = 0;
            txtStatus.Clear();
            txtValuta.Clear();
            txtNazivPrimaoca.Clear();
            txtRacunPrimaoca.Clear();
            txtBrojRacuna.Clear();
            dtpDatum.Value = DateTime.Now;

            txtIdTransakcije.Focus();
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
