using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public class DepozitiForm : Form
    {
        private readonly DataGridView dgvDepoziti;


    private readonly TextBox txtIdDepozita;
        private readonly TextBox txtValuta;
        private readonly TextBox txtStatus;
        private readonly TextBox txtIdKlijenta;
        private readonly TextBox txtBrojRacuna;
        private readonly TextBox txtIdIzvora;

        private readonly NumericUpDown numKamatnaStopa;
        private readonly NumericUpDown numOcekivanaKamata;
        private readonly NumericUpDown numIznos;
        private readonly NumericUpDown numPeriodOrocenja;

        private readonly DateTimePicker dtpDatumPocetka;
        private readonly DateTimePicker dtpDatumIsteka;

        private readonly Button btnDodaj;
        private readonly Button btnIzmeni;
        private readonly Button btnObrisi;
        private readonly Button btnOcisti;

        public DepozitiForm()
        {
            Text = "Depoziti";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1200, 720);
            MinimumSize = new Size(1000, 650);

            txtIdDepozita = NapraviTextBox();
            txtValuta = NapraviTextBox();
            txtStatus = NapraviTextBox();
            txtIdKlijenta = NapraviTextBox();
            txtBrojRacuna = NapraviTextBox();
            txtIdIzvora = NapraviTextBox();

            numKamatnaStopa = NapraviDecimalnoPolje(100);
            numOcekivanaKamata = NapraviDecimalnoPolje(1000000000);
            numIznos = NapraviDecimalnoPolje(1000000000);

            numPeriodOrocenja = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 600,
                Dock = DockStyle.Fill
            };

            dtpDatumPocetka = NapraviDatum();
            dtpDatumIsteka = NapraviDatum();

            btnDodaj = NapraviDugme("Dodaj");
            btnIzmeni = NapraviDugme("Izmeni");
            btnObrisi = NapraviDugme("Obriši");
            btnOcisti = NapraviDugme("Očisti");

            dgvDepoziti = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                BackgroundColor = SystemColors.Window
            };

            KreirajIzgled();
            PoveziDogadjaje();
        }

        private void KreirajIzgled()
        {
            TableLayoutPanel glavniPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            glavniPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            glavniPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            glavniPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            TableLayoutPanel poljaPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 4,
                RowCount = 6,
                Padding = new Padding(0, 0, 0, 10)
            };

            poljaPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.AutoSize));

            poljaPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            poljaPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.AutoSize));

            poljaPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            DodajPolje(
                poljaPanel,
                0,
                "ID depozita:",
                txtIdDepozita,
                "Kamatna stopa:",
                numKamatnaStopa);

            DodajPolje(
                poljaPanel,
                1,
                "Datum početka:",
                dtpDatumPocetka,
                "Očekivana kamata:",
                numOcekivanaKamata);

            DodajPolje(
                poljaPanel,
                2,
                "Valuta:",
                txtValuta,
                "Iznos:",
                numIznos);

            DodajPolje(
                poljaPanel,
                3,
                "Status:",
                txtStatus,
                "Period oročenja:",
                numPeriodOrocenja);

            DodajPolje(
                poljaPanel,
                4,
                "Datum isteka:",
                dtpDatumIsteka,
                "ID klijenta:",
                txtIdKlijenta);

            DodajPolje(
                poljaPanel,
                5,
                "Broj računa:",
                txtBrojRacuna,
                "ID izvora:",
                txtIdIzvora);

            FlowLayoutPanel dugmadPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 10, 0, 0)
            };

            dugmadPanel.Controls.Add(btnDodaj);
            dugmadPanel.Controls.Add(btnIzmeni);
            dugmadPanel.Controls.Add(btnObrisi);
            dugmadPanel.Controls.Add(btnOcisti);

            glavniPanel.Controls.Add(poljaPanel, 0, 0);
            glavniPanel.Controls.Add(dgvDepoziti, 0, 1);
            glavniPanel.Controls.Add(dugmadPanel, 0, 2);

            Controls.Add(glavniPanel);
        }

        private void PoveziDogadjaje()
        {
            Load += DepozitiForm_Load;
            dgvDepoziti.CellClick += dgvDepoziti_CellClick;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += btnOcisti_Click;
        }

        private void DepozitiForm_Load(
            object sender,
            EventArgs e)
        {
            UcitajDepozite();
        }

        private void UcitajDepozite()
        {
            try
            {
                dgvDepoziti.DataSource = null;
                dgvDepoziti.DataSource =
                    DTOManager.VratiSveDepozite();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private bool Validiraj(
            out int idDepozita,
            out int idKlijenta,
            out int idIzvora)
        {
            idDepozita = 0;
            idKlijenta = 0;
            idIzvora = 0;

            if (!int.TryParse(
                    txtIdDepozita.Text,
                    out idDepozita))
            {
                MessageBox.Show(
                    "ID depozita mora biti broj.");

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
                    "ID izvora mora biti broj.");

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
                    txtValuta.Text))
            {
                MessageBox.Show(
                    "Unesite valutu.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtStatus.Text))
            {
                MessageBox.Show(
                    "Unesite status.");

                return false;
            }

            if (numIznos.Value <= 0)
            {
                MessageBox.Show(
                    "Iznos mora biti veći od nule.");

                return false;
            }

            return true;
        }

        private DepozitBasic NapraviDTO(
            int idDepozita,
            int idKlijenta,
            int idIzvora)
        {
            return new DepozitBasic
            {
                IdDepozita = idDepozita,

                KamatnaStopaDepozita =
                    numKamatnaStopa.Value,

                DatumPocetkaDepozita =
                    dtpDatumPocetka.Value.Date,

                OcekivanaKamataZaDepozit =
                    numOcekivanaKamata.Value,

                ValutaDepozita =
                    txtValuta.Text.Trim().ToUpper(),

                IznosDepozita =
                    numIznos.Value,

                StatusDepozita =
                    txtStatus.Text.Trim().ToUpper(),

                PeriodOrocenja =
                    (int)numPeriodOrocenja.Value,

                KomentarZaDepozit = "",

                DatumIsteka =
                    dtpDatumIsteka.Value.Date,

                IdKlijenta = idKlijenta,

                BrojRacuna =
                    txtBrojRacuna.Text.Trim(),

                IdIzvora = idIzvora
            };
        }

        private void btnDodaj_Click(
            object sender,
            EventArgs e)
        {
            if (!Validiraj(
                    out int idDepozita,
                    out int idKlijenta,
                    out int idIzvora))
            {
                return;
            }

            try
            {
                DTOManager.SacuvajDepozit(
                    NapraviDTO(
                        idDepozita,
                        idKlijenta,
                        idIzvora));

                MessageBox.Show(
                    "Depozit je uspešno dodat.");

                UcitajDepozite();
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
            if (!Validiraj(
                    out int idDepozita,
                    out int idKlijenta,
                    out int idIzvora))
            {
                return;
            }

            try
            {
                DTOManager.IzmeniDepozit(
                    NapraviDTO(
                        idDepozita,
                        idKlijenta,
                        idIzvora));

                MessageBox.Show(
                    "Depozit je uspešno izmenjen.");

                UcitajDepozite();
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
                    txtIdDepozita.Text,
                    out int idDepozita))
            {
                MessageBox.Show(
                    "Izaberite depozit iz tabele.");

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li želite da obrišete depozit?",
                "Brisanje",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DTOManager.ObrisiDepozit(idDepozita);

                MessageBox.Show(
                    "Depozit je obrisan.");

                UcitajDepozite();
                OcistiPolja();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private void btnOcisti_Click(
            object sender,
            EventArgs e)
        {
            OcistiPolja();
        }

        private void dgvDepoziti_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (!(dgvDepoziti.Rows[e.RowIndex]
                    .DataBoundItem is DepozitBasic depozit))
            {
                return;
            }

            txtIdDepozita.Text =
                depozit.IdDepozita.ToString();

            PostaviBroj(
                numKamatnaStopa,
                depozit.KamatnaStopaDepozita);

            dtpDatumPocetka.Value =
                BezbedanDatum(
                    depozit.DatumPocetkaDepozita);

            PostaviBroj(
                numOcekivanaKamata,
                depozit.OcekivanaKamataZaDepozit);

            txtValuta.Text =
                depozit.ValutaDepozita;

            PostaviBroj(
                numIznos,
                depozit.IznosDepozita);

            txtStatus.Text =
                depozit.StatusDepozita;

            PostaviBroj(
                numPeriodOrocenja,
                depozit.PeriodOrocenja);

            dtpDatumIsteka.Value =
                BezbedanDatum(
                    depozit.DatumIsteka);

            txtIdKlijenta.Text =
                depozit.IdKlijenta.ToString();

            txtBrojRacuna.Text =
                depozit.BrojRacuna;

            txtIdIzvora.Text =
                depozit.IdIzvora.ToString();
        }

        private void OcistiPolja()
        {
            txtIdDepozita.Clear();
            txtValuta.Clear();
            txtStatus.Clear();
            txtIdKlijenta.Clear();
            txtBrojRacuna.Clear();
            txtIdIzvora.Clear();

            numKamatnaStopa.Value = 0;
            numOcekivanaKamata.Value = 0;
            numIznos.Value = 0;
            numPeriodOrocenja.Value = 0;

            dtpDatumPocetka.Value = DateTime.Today;
            dtpDatumIsteka.Value = DateTime.Today;

            dgvDepoziti.ClearSelection();
            txtIdDepozita.Focus();
        }

        private static TextBox NapraviTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };
        }

        private static NumericUpDown NapraviDecimalnoPolje(
            decimal maksimum)
        {
            return new NumericUpDown
            {
                Minimum = 0,
                Maximum = maksimum,
                DecimalPlaces = 2,
                ThousandsSeparator = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };
        }

        private static DateTimePicker NapraviDatum()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };
        }

        private static Button NapraviDugme(string tekst)
        {
            return new Button
            {
                Text = tekst,
                AutoSize = true,
                Padding = new Padding(15, 5, 15, 5),
                Margin = new Padding(5)
            };
        }

        private static void DodajPolje(
            TableLayoutPanel panel,
            int red,
            string tekst1,
            Control kontrola1,
            string tekst2,
            Control kontrola2)
        {
            panel.Controls.Add(
                NapraviLabelu(tekst1),
                0,
                red);

            panel.Controls.Add(
                kontrola1,
                1,
                red);

            panel.Controls.Add(
                NapraviLabelu(tekst2),
                2,
                red);

            panel.Controls.Add(
                kontrola2,
                3,
                red);
        }

        private static Label NapraviLabelu(string tekst)
        {
            return new Label
            {
                Text = tekst,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(5)
            };
        }

        private static void PostaviBroj(
            NumericUpDown kontrola,
            decimal vrednost)
        {
            if (vrednost < kontrola.Minimum)
            {
                kontrola.Value = kontrola.Minimum;
            }
            else if (vrednost > kontrola.Maximum)
            {
                kontrola.Value = kontrola.Maximum;
            }
            else
            {
                kontrola.Value = vrednost;
            }
        }

        private static DateTime BezbedanDatum(
            DateTime datum)
        {
            if (datum < DateTimePicker.MinimumDateTime)
            {
                return DateTimePicker.MinimumDateTime;
            }

            if (datum > DateTimePicker.MaximumDateTime)
            {
                return DateTimePicker.MaximumDateTime;
            }

            return datum;
        }

        private static void PrikaziGresku(Exception ex)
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
