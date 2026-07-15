using System;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class KlijentEditForm : Form
    {
        private readonly string tipKlijenta;
        private readonly int? idKlijentaZaIzmenu;

        public KlijentEditForm(
            string tipKlijenta,
            int? idKlijentaZaIzmenu = null)
        {
            InitializeComponent();

            this.tipKlijenta = tipKlijenta;
            this.idKlijentaZaIzmenu = idKlijentaZaIzmenu;
        }

        private bool RezimIzmene
        {
            get { return idKlijentaZaIzmenu.HasValue; }
        }

        private void KlijentEditForm_Load(object sender, EventArgs e)
        {
            PopuniStatuse();
            PodesiPrikaz();

            if (RezimIzmene)
            {
                UcitajPodatkeZaIzmenu();
            }
            else
            {
                cmbStatusKlijenta.SelectedItem = "AKTIVAN";
                dtpDatumRodjenja.Value = DateTime.Today.AddYears(-18);
            }
        }

        private void PopuniStatuse()
        {
            cmbStatusKlijenta.Items.Clear();
            cmbStatusKlijenta.Items.Add("AKTIVAN");
            cmbStatusKlijenta.Items.Add("NEAKTIVAN");
            cmbStatusKlijenta.Items.Add("BLOKIRAN");

            cmbStatusKlijenta.DropDownStyle =
                ComboBoxStyle.DropDownList;
        }

        private void PodesiPrikaz()
        {
            bool fizicko = tipKlijenta == "FIZICKO_LICE";

            pnlFizicko.Visible = fizicko;
            pnlPravno.Visible = !fizicko;

            txtIdKlijenta.Enabled = !RezimIzmene;

            Text = RezimIzmene
                ? "Izmena klijenta"
                : "Dodavanje klijenta";
        }

        private void UcitajPodatkeZaIzmenu()
        {
            try
            {
                if (tipKlijenta == "FIZICKO_LICE")
                {
                    FizickoLiceBasic dto =
                        DTOManager.VratiFizickoLice(
                            idKlijentaZaIzmenu.Value);

                    if (dto == null)
                        throw new Exception(
                            "Fizičko lice nije pronađeno.");

                    txtIdKlijenta.Text =
                        dto.IdKlijenta.ToString();

                    cmbStatusKlijenta.SelectedItem =
                        dto.StatusKlijenta;

                    txtAdresa.Text = dto.Adresa;
                    txtGrad.Text = dto.Grad;
                    txtKomentar.Text = dto.KomentarZaKlijenta;
                    txtTelefon.Text = dto.Telefon;
                    txtEmail.Text = dto.Email;

                    txtJmbg.Text = dto.Jmbg;
                    txtBrojLk.Text = dto.BrojLk;
                    dtpDatumRodjenja.Value = dto.DatumRodjenja;
                    txtIme.Text = dto.Ime;
                    txtPrezime.Text = dto.Prezime;
                }
                else
                {
                    PravnoLiceBasic dto =
                        DTOManager.VratiPravnoLice(
                            idKlijentaZaIzmenu.Value);

                    if (dto == null)
                        throw new Exception(
                            "Pravno lice nije pronađeno.");

                    txtIdKlijenta.Text =
                        dto.IdKlijenta.ToString();

                    cmbStatusKlijenta.SelectedItem =
                        dto.StatusKlijenta;

                    txtAdresa.Text = dto.Adresa;
                    txtGrad.Text = dto.Grad;
                    txtKomentar.Text = dto.KomentarZaKlijenta;
                    txtTelefon.Text = dto.Telefon;
                    txtEmail.Text = dto.Email;

                    txtPib.Text = dto.Pib;
                    txtNazivFirme.Text = dto.NazivFirme;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private bool ValidirajZajednickaPolja()
        {
            int id;

            if (!int.TryParse(txtIdKlijenta.Text, out id))
            {
                MessageBox.Show("ID klijenta mora biti broj.");
                txtIdKlijenta.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbStatusKlijenta.Text))
            {
                MessageBox.Show("Izaberite status klijenta.");
                cmbStatusKlijenta.Focus();
                return false;
            }

            return true;
        }

        private bool ValidirajPosebnaPolja()
        {
            if (tipKlijenta == "FIZICKO_LICE")
            {
                if (string.IsNullOrWhiteSpace(txtIme.Text))
                {
                    MessageBox.Show("Unesite ime.");
                    txtIme.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtPrezime.Text))
                {
                    MessageBox.Show("Unesite prezime.");
                    txtPrezime.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtJmbg.Text))
                {
                    MessageBox.Show("Unesite JMBG.");
                    txtJmbg.Focus();
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtNazivFirme.Text))
                {
                    MessageBox.Show("Unesite naziv firme.");
                    txtNazivFirme.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtPib.Text))
                {
                    MessageBox.Show("Unesite PIB.");
                    txtPib.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (!ValidirajZajednickaPolja())
                return;

            if (!ValidirajPosebnaPolja())
                return;

            try
            {
                if (tipKlijenta == "FIZICKO_LICE")
                {
                    FizickoLiceBasic dto =
                        new FizickoLiceBasic
                        {
                            IdKlijenta =
                                int.Parse(txtIdKlijenta.Text),

                            StatusKlijenta =
                                cmbStatusKlijenta.Text,

                            Adresa = txtAdresa.Text,
                            Grad = txtGrad.Text,

                            KomentarZaKlijenta =
                                txtKomentar.Text,

                            Telefon = txtTelefon.Text,
                            Email = txtEmail.Text,

                            Jmbg = txtJmbg.Text,
                            BrojLk = txtBrojLk.Text,

                            DatumRodjenja =
                                dtpDatumRodjenja.Value.Date,

                            Ime = txtIme.Text,
                            Prezime = txtPrezime.Text
                        };

                    if (RezimIzmene)
                        DTOManager.IzmeniFizickoLice(dto);
                    else
                        DTOManager.DodajFizickoLice(dto);
                }
                else
                {
                    PravnoLiceBasic dto =
                        new PravnoLiceBasic
                        {
                            IdKlijenta =
                                int.Parse(txtIdKlijenta.Text),

                            StatusKlijenta =
                                cmbStatusKlijenta.Text,

                            Adresa = txtAdresa.Text,
                            Grad = txtGrad.Text,

                            KomentarZaKlijenta =
                                txtKomentar.Text,

                            Telefon = txtTelefon.Text,
                            Email = txtEmail.Text,

                            Pib = txtPib.Text,
                            NazivFirme = txtNazivFirme.Text
                        };

                    if (RezimIzmene)
                        DTOManager.IzmeniPravnoLice(dto);
                    else
                        DTOManager.DodajPravnoLice(dto);
                }

                MessageBox.Show(
                    RezimIzmene
                        ? "Klijent je uspešno izmenjen."
                        : "Klijent je uspešno dodat.",
                    "Uspešno",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Podaci nisu sačuvani",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnOdustani_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
