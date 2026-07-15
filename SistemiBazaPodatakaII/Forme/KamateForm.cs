using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public class KamateForm : Form
    {
        private readonly DataGridView dgvKamate;


    private readonly TextBox txtIdKamate;
        private readonly TextBox txtStatus;
        private readonly TextBox txtTipKamate;
        private readonly TextBox txtIdIzvora;

        private readonly NumericUpDown numIznos;

        private readonly DateTimePicker dtpDatumObracuna;
        private readonly DateTimePicker dtpDatumOd;
        private readonly DateTimePicker dtpDatumDo;

        private readonly Button btnDodaj;
        private readonly Button btnIzmeni;
        private readonly Button btnObrisi;
        private readonly Button btnOcisti;

        public KamateForm()
        {
            Text = "Kamate";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1050, 650);
            MinimumSize = new Size(900, 600);

            txtIdKamate = NapraviTextBox();
            txtStatus = NapraviTextBox();
            txtTipKamate = NapraviTextBox();
            txtIdIzvora = NapraviTextBox();

            numIznos = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 1000000000,
                DecimalPlaces = 2,
                ThousandsSeparator = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };

            dtpDatumObracuna = NapraviDatum();
            dtpDatumOd = NapraviDatum();
            dtpDatumDo = NapraviDatum();

            btnDodaj = NapraviDugme("Dodaj");
            btnIzmeni = NapraviDugme("Izmeni");
            btnObrisi = NapraviDugme("Obriši");
            btnOcisti = NapraviDugme("Očisti");

            dgvKamate = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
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
                RowCount = 4,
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
                "ID kamate:",
                txtIdKamate,
                "Status:",
                txtStatus);

            DodajPolje(
                poljaPanel,
                1,
                "Iznos:",
                numIznos,
                "Tip kamate:",
                txtTipKamate);

            DodajPolje(
                poljaPanel,
                2,
                "Datum obračuna:",
                dtpDatumObracuna,
                "ID izvora:",
                txtIdIzvora);

            DodajPolje(
                poljaPanel,
                3,
                "Obračun od:",
                dtpDatumOd,
                "Obračun do:",
                dtpDatumDo);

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
            glavniPanel.Controls.Add(dgvKamate, 0, 1);
            glavniPanel.Controls.Add(dugmadPanel, 0, 2);

            Controls.Add(glavniPanel);
        }

        private void PoveziDogadjaje()
        {
            Load += KamateForm_Load;
            dgvKamate.CellClick += dgvKamate_CellClick;

            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += btnOcisti_Click;
        }

        private void KamateForm_Load(
            object sender,
            EventArgs e)
        {
            UcitajKamate();
        }

        private void UcitajKamate()
        {
            try
            {
                dgvKamate.DataSource = null;
                dgvKamate.DataSource =
                    DTOManager.VratiSveKamate();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private bool Validiraj(
            out int idKamate,
            out int idIzvora)
        {
            idKamate = 0;
            idIzvora = 0;

            if (!int.TryParse(
                    txtIdKamate.Text,
                    out idKamate))
            {
                MessageBox.Show(
                    "ID kamate mora biti broj.");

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
                    txtStatus.Text))
            {
                MessageBox.Show(
                    "Unesite status kamate.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtTipKamate.Text))
            {
                MessageBox.Show(
                    "Unesite tip kamate.");

                return false;
            }

            if (numIznos.Value < 0)
            {
                MessageBox.Show(
                    "Iznos ne može biti negativan.");

                return false;
            }

            if (dtpDatumOd.Value.Date >
                dtpDatumDo.Value.Date)
            {
                MessageBox.Show(
                    "Datum 'od' ne može biti posle datuma 'do'.");

                return false;
            }

            return true;
        }

        private KamataBasic NapraviDTO(
            int idKamate,
            int idIzvora)
        {
            return new KamataBasic
            {
                IdKamate = idKamate,

                StatusKamate =
                    txtStatus.Text.Trim().ToUpper(),

                IznosKamate =
                    numIznos.Value,

                TipKamate =
                    txtTipKamate.Text.Trim().ToUpper(),

                DatumObracunaKamate =
                    dtpDatumObracuna.Value.Date,

                DatumObracunaOd =
                    dtpDatumOd.Value.Date,

                DatumObracunaDo =
                    dtpDatumDo.Value.Date,

                IdIzvora = idIzvora
            };
        }

        private void btnDodaj_Click(
            object sender,
            EventArgs e)
        {
            if (!Validiraj(
                    out int idKamate,
                    out int idIzvora))
            {
                return;
            }

            try
            {
                DTOManager.SacuvajKamatu(
                    NapraviDTO(
                        idKamate,
                        idIzvora));

                MessageBox.Show(
                    "Kamata je uspešno dodata.");

                UcitajKamate();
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
                    out int idKamate,
                    out int idIzvora))
            {
                return;
            }

            try
            {
                DTOManager.IzmeniKamatu(
                    NapraviDTO(
                        idKamate,
                        idIzvora));

                MessageBox.Show(
                    "Kamata je uspešno izmenjena.");

                UcitajKamate();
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
                    txtIdKamate.Text,
                    out int idKamate))
            {
                MessageBox.Show(
                    "Izaberite kamatu iz tabele.");

                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li želite da obrišete kamatu?",
                "Brisanje",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DTOManager.ObrisiKamatu(idKamate);

                MessageBox.Show(
                    "Kamata je obrisana.");

                UcitajKamate();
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

        private void dgvKamate_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (!(dgvKamate.Rows[e.RowIndex]
                    .DataBoundItem is KamataBasic kamata))
            {
                return;
            }

            txtIdKamate.Text =
                kamata.IdKamate.ToString();

            txtStatus.Text =
                kamata.StatusKamate;

            PostaviBroj(
                numIznos,
                kamata.IznosKamate);

            txtTipKamate.Text =
                kamata.TipKamate;

            dtpDatumObracuna.Value =
                BezbedanDatum(
                    kamata.DatumObracunaKamate);

            dtpDatumOd.Value =
                BezbedanDatum(
                    kamata.DatumObracunaOd);

            dtpDatumDo.Value =
                BezbedanDatum(
                    kamata.DatumObracunaDo);

            txtIdIzvora.Text =
                kamata.IdIzvora.ToString();
        }

        private void OcistiPolja()
        {
            txtIdKamate.Clear();
            txtStatus.Clear();
            txtTipKamate.Clear();
            txtIdIzvora.Clear();

            numIznos.Value = 0;

            dtpDatumObracuna.Value = DateTime.Today;
            dtpDatumOd.Value = DateTime.Today;
            dtpDatumDo.Value = DateTime.Today;

            dgvKamate.ClearSelection();
            txtIdKamate.Focus();
        }

        private static TextBox NapraviTextBox()
        {
            return new TextBox
            {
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
