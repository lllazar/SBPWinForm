using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public partial class RacunEditForm : Form
    {
        private readonly string tipRacuna;
        private readonly string brojRacunaZaIzmenu;

        public RacunEditForm(
            string tipRacuna,
            string brojRacunaZaIzmenu = null)
        {
            InitializeComponent();

            this.tipRacuna = tipRacuna;
            this.brojRacunaZaIzmenu = brojRacunaZaIzmenu;
        }

        private bool RezimIzmene
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    brojRacunaZaIzmenu);
            }
        }

        private void RacunEditForm_Load(object sender, EventArgs e)
        {
            PopuniComboBoxeve();
            PodesiPrikaz();

            if (RezimIzmene)
            {
                UcitajPodatkeZaIzmenu();
            }
            else
            {
                dtpDatumOtvaranja.Value = DateTime.Today;
                cmbStatusRacuna.SelectedItem = "AKTIVAN";
                cmbValuta.SelectedItem = "RSD";
            }
        }

        private void PopuniComboBoxeve()
        {
            cmbStatusRacuna.Items.Clear();
            cmbStatusRacuna.Items.Add("AKTIVAN");
            cmbStatusRacuna.Items.Add("NEAKTIVAN");
            cmbStatusRacuna.Items.Add("BLOKIRAN");
            cmbStatusRacuna.Items.Add("ZATVOREN");

            cmbStatusRacuna.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbValuta.Items.Clear();
            cmbValuta.Items.Add("RSD");
            cmbValuta.Items.Add("EUR");
            cmbValuta.Items.Add("USD");
            cmbValuta.Items.Add("CHF");
            cmbValuta.Items.Add("GBP");

            cmbValuta.DropDownStyle =
                ComboBoxStyle.DropDownList;
        }

        private void PodesiPrikaz()
        {
            pnlTekuci.Visible = tipRacuna == "TEKUCI";
            pnlZiro.Visible = tipRacuna == "ZIRO";
            pnlDevizni.Visible = tipRacuna == "DEVIZNI";
            pnlStedni.Visible = tipRacuna == "STEDNI";

            txtBrojRacuna.Enabled = !RezimIzmene;

            Text = RezimIzmene
                ? "Izmena računa"
                : "Dodavanje računa";
        }

        private void PopuniZajednickaPolja(
            string brojRacuna,
            decimal dozvoljeniMinus,
            DateTime datumOtvaranja,
            string valuta,
            string status,
            decimal kamatnaStopa,
            decimal trenutnoStanje,
            string komentar,
            int idKlijenta,
            int idIzvora)
        {
            txtBrojRacuna.Text = brojRacuna;
            numDozvoljeniMinus.Value = dozvoljeniMinus;
            dtpDatumOtvaranja.Value = datumOtvaranja;
            cmbValuta.SelectedItem = valuta;
            cmbStatusRacuna.SelectedItem = status;
            numKamatnaStopa.Value = kamatnaStopa;
            numTrenutnoStanje.Value = trenutnoStanje;
            txtKomentar.Text = komentar;
            txtIdKlijenta.Text = idKlijenta.ToString();
            txtIdIzvora.Text = idIzvora.ToString();
        }

        private void UcitajPodatkeZaIzmenu()
        {
            try
            {
                if (tipRacuna == "TEKUCI")
                {
                    TekuciRacunBasic dto =
                        DTOManager.VratiTekuciRacun(
                            brojRacunaZaIzmenu);

                    if (dto == null)
                        throw new Exception(
                            "Tekući račun nije pronađen.");

                    PopuniZajednickaPolja(
                        dto.BrojRacuna,
                        dto.DozvoljeniMinus,
                        dto.DatumOtvaranja,
                        dto.Valuta,
                        dto.StatusRacuna,
                        dto.KamatnaStopa,
                        dto.TrenutnoStanje,
                        dto.KomentarZaRacun,
                        dto.IdKlijenta,
                        dto.IdIzvora
                    );

                    chkKartice.Checked =
                        dto.OmogucenoPlacanjeKarticama;

                    numMesecniLimit.Value =
                        dto.MesecniLimitTransakcije;
                }
                else if (tipRacuna == "ZIRO")
                {
                    ZiroRacunBasic dto =
                        DTOManager.VratiZiroRacun(
                            brojRacunaZaIzmenu);

                    if (dto == null)
                        throw new Exception(
                            "Žiro račun nije pronađen.");

                    PopuniZajednickaPolja(
                        dto.BrojRacuna,
                        dto.DozvoljeniMinus,
                        dto.DatumOtvaranja,
                        dto.Valuta,
                        dto.StatusRacuna,
                        dto.KamatnaStopa,
                        dto.TrenutnoStanje,
                        dto.KomentarZaRacun,
                        dto.IdKlijenta,
                        dto.IdIzvora
                    );

                    txtNamenaZiro.Text = dto.Namena;
                    chkOmogucenoEb.Checked = dto.OmogucenoEb;
                    chkIntegracijaSaRs.Checked =
                        dto.IntegracijaSaRs;

                    numLimitMasovnihPlacanja.Value =
                        dto.LimitiPriMasovnimPlacanjima ?? 0;
                }
                else if (tipRacuna == "DEVIZNI")
                {
                    DevizniRacunBasic dto =
                        DTOManager.VratiDevizniRacun(
                            brojRacunaZaIzmenu);

                    if (dto == null)
                        throw new Exception(
                            "Devizni račun nije pronađen.");

                    PopuniZajednickaPolja(
                        dto.BrojRacuna,
                        dto.DozvoljeniMinus,
                        dto.DatumOtvaranja,
                        dto.Valuta,
                        dto.StatusRacuna,
                        dto.KamatnaStopa,
                        dto.TrenutnoStanje,
                        dto.KomentarZaRacun,
                        dto.IdKlijenta,
                        dto.IdIzvora
                    );

                    txtNamenaDevizni.Text = dto.Namena;
                    numKursnaRazlika.Value =
                        dto.KursnaRazlika;
                }
                else
                {
                    StedniRacunBasic dto =
                        DTOManager.VratiStedniRacun(
                            brojRacunaZaIzmenu);

                    if (dto == null)
                        throw new Exception(
                            "Štedni račun nije pronađen.");

                    PopuniZajednickaPolja(
                        dto.BrojRacuna,
                        dto.DozvoljeniMinus,
                        dto.DatumOtvaranja,
                        dto.Valuta,
                        dto.StatusRacuna,
                        dto.KamatnaStopa,
                        dto.TrenutnoStanje,
                        dto.KomentarZaRacun,
                        dto.IdKlijenta,
                        dto.IdIzvora
                    );

                    txtUsloviPodizanja.Text =
                        dto.UsloviPodizanjaSredstava;

                    txtFrekvKam.Text =
                        dto.FrekvKapKamate;

                    txtBonusi.Text = dto.Bonusi;

                    numMinimalniIznos.Value =
                        dto.MinimalniIznosOtvaranja;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        private bool ValidirajPodatke(
            out int idKlijenta,
            out int idIzvora)
        {
            idKlijenta = 0;
            idIzvora = 0;

            if (string.IsNullOrWhiteSpace(txtBrojRacuna.Text))
            {
                MessageBox.Show("Unesite broj računa.");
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

            if (string.IsNullOrWhiteSpace(cmbValuta.Text))
            {
                MessageBox.Show("Izaberite valutu.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    cmbStatusRacuna.Text))
            {
                MessageBox.Show("Izaberite status.");
                return false;
            }

            return true;
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            int idKlijenta;
            int idIzvora;

            if (!ValidirajPodatke(
                    out idKlijenta,
                    out idIzvora))
            {
                return;
            }

            try
            {
                if (tipRacuna == "TEKUCI")
                {
                    TekuciRacunBasic dto =
                        new TekuciRacunBasic
                        {
                            BrojRacuna =
                                txtBrojRacuna.Text,

                            DozvoljeniMinus =
                                numDozvoljeniMinus.Value,

                            DatumOtvaranja =
                                dtpDatumOtvaranja.Value.Date,

                            Valuta = cmbValuta.Text,

                            StatusRacuna =
                                cmbStatusRacuna.Text,

                            KamatnaStopa =
                                numKamatnaStopa.Value,

                            TrenutnoStanje =
                                numTrenutnoStanje.Value,

                            KomentarZaRacun =
                                txtKomentar.Text,

                            IdKlijenta = idKlijenta,
                            IdIzvora = idIzvora,

                            OmogucenoPlacanjeKarticama =
                                chkKartice.Checked,

                            MesecniLimitTransakcije =
                                numMesecniLimit.Value
                        };

                    if (RezimIzmene)
                        DTOManager.IzmeniTekuciRacun(dto);
                    else
                        DTOManager.DodajTekuciRacun(dto);
                }
                else if (tipRacuna == "ZIRO")
                {
                    ZiroRacunBasic dto =
                        new ZiroRacunBasic
                        {
                            BrojRacuna =
                                txtBrojRacuna.Text,

                            DozvoljeniMinus =
                                numDozvoljeniMinus.Value,

                            DatumOtvaranja =
                                dtpDatumOtvaranja.Value.Date,

                            Valuta = cmbValuta.Text,

                            StatusRacuna =
                                cmbStatusRacuna.Text,

                            KamatnaStopa =
                                numKamatnaStopa.Value,

                            TrenutnoStanje =
                                numTrenutnoStanje.Value,

                            KomentarZaRacun =
                                txtKomentar.Text,

                            IdKlijenta = idKlijenta,
                            IdIzvora = idIzvora,

                            Namena = txtNamenaZiro.Text,

                            OmogucenoEb =
                                chkOmogucenoEb.Checked,

                            IntegracijaSaRs =
                                chkIntegracijaSaRs.Checked,

                            LimitiPriMasovnimPlacanjima =
                                numLimitMasovnihPlacanja.Value
                        };

                    if (RezimIzmene)
                        DTOManager.IzmeniZiroRacun(dto);
                    else
                        DTOManager.DodajZiroRacun(dto);
                }
                else if (tipRacuna == "DEVIZNI")
                {
                    DevizniRacunBasic dto =
                        new DevizniRacunBasic
                        {
                            BrojRacuna =
                                txtBrojRacuna.Text,

                            DozvoljeniMinus =
                                numDozvoljeniMinus.Value,

                            DatumOtvaranja =
                                dtpDatumOtvaranja.Value.Date,

                            Valuta = cmbValuta.Text,

                            StatusRacuna =
                                cmbStatusRacuna.Text,

                            KamatnaStopa =
                                numKamatnaStopa.Value,

                            TrenutnoStanje =
                                numTrenutnoStanje.Value,

                            KomentarZaRacun =
                                txtKomentar.Text,

                            IdKlijenta = idKlijenta,
                            IdIzvora = idIzvora,

                            Namena =
                                txtNamenaDevizni.Text,

                            KursnaRazlika =
                                numKursnaRazlika.Value
                        };

                    if (RezimIzmene)
                        DTOManager.IzmeniDevizniRacun(dto);
                    else
                        DTOManager.DodajDevizniRacun(dto);
                }
                else
                {
                    StedniRacunBasic dto =
                        new StedniRacunBasic
                        {
                            BrojRacuna =
                                txtBrojRacuna.Text,

                            DozvoljeniMinus =
                                numDozvoljeniMinus.Value,

                            DatumOtvaranja =
                                dtpDatumOtvaranja.Value.Date,

                            Valuta = cmbValuta.Text,

                            StatusRacuna =
                                cmbStatusRacuna.Text,

                            KamatnaStopa =
                                numKamatnaStopa.Value,

                            TrenutnoStanje =
                                numTrenutnoStanje.Value,

                            KomentarZaRacun =
                                txtKomentar.Text,

                            IdKlijenta = idKlijenta,
                            IdIzvora = idIzvora,

                            UsloviPodizanjaSredstava =
                                txtUsloviPodizanja.Text,

                            FrekvKapKamate =
                                txtFrekvKam.Text,

                            Bonusi = txtBonusi.Text,

                            MinimalniIznosOtvaranja =
                                numMinimalniIznos.Value
                        };

                    if (RezimIzmene)
                        DTOManager.IzmeniStedniRacun(dto);
                    else
                        DTOManager.DodajStedniRacun(dto);
                }

                MessageBox.Show(
                    RezimIzmene
                        ? "Račun je uspešno izmenjen."
                        : "Račun je uspešno dodat."
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Exception stvarnaGreska = ex;

                while (stvarnaGreska.InnerException != null)
                {
                    stvarnaGreska = stvarnaGreska.InnerException;
                }

                MessageBox.Show(
                    stvarnaGreska.Message,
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIdIzvora_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void numKursRazlika_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    }
}
