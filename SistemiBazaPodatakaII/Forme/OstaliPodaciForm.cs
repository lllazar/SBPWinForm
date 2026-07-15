using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemiBazaPodatakaII.Forme
{
    public class OstaliPodaciForm : Form
    {
        private readonly ComboBox cmbVrstaPodataka;
        private readonly DataGridView dgvPodaci;
        private readonly Button btnOsvezi;

    public OstaliPodaciForm()
        {
            Text = "Ostali podaci";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 620);
            MinimumSize = new Size(800, 500);

            Label lblIzbor = new Label
            {
                Text = "Izaberi podatke:",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(5)
            };

            cmbVrstaPodataka = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 260,
                Margin = new Padding(5)
            };

            cmbVrstaPodataka.Items.AddRange(
                new object[]
                {
                "Izvori kamate",
                "Paketi usluga",
                "Sigurnosne kontrole",
                "Paketi tekućih računa",
                "Devizna ograničenja",
                "Dozvoljene devizne valute"
                });

            cmbVrstaPodataka.SelectedIndex = 0;

            btnOsvezi = new Button
            {
                Text = "Osveži",
                AutoSize = true,
                Padding = new Padding(15, 4, 15, 4),
                Margin = new Padding(10, 5, 5, 5)
            };

            dgvPodaci = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window
            };

            NapraviIzgled(
                lblIzbor,
                cmbVrstaPodataka,
                btnOsvezi);

            cmbVrstaPodataka.SelectedIndexChanged +=
                cmbVrstaPodataka_SelectedIndexChanged;

            btnOsvezi.Click += btnOsvezi_Click;

            Load += OstaliPodaciForm_Load;
        }

        private void NapraviIzgled(
            Label lblIzbor,
            ComboBox cmbIzbor,
            Button dugme)
        {
            FlowLayoutPanel gornjiPanel =
                new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    FlowDirection =
                        FlowDirection.LeftToRight,
                    WrapContents = false,
                    Padding = new Padding(5)
                };

            gornjiPanel.Controls.Add(lblIzbor);
            gornjiPanel.Controls.Add(cmbIzbor);
            gornjiPanel.Controls.Add(dugme);

            TableLayoutPanel glavniPanel =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    Padding = new Padding(10)
                };

            glavniPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            glavniPanel.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100));

            glavniPanel.Controls.Add(
                gornjiPanel,
                0,
                0);

            glavniPanel.Controls.Add(
                dgvPodaci,
                0,
                1);

            Controls.Add(glavniPanel);
        }

        private void OstaliPodaciForm_Load(
            object sender,
            EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbVrstaPodataka_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            UcitajPodatke();
        }

        private void btnOsvezi_Click(
            object sender,
            EventArgs e)
        {
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            try
            {
                dgvPodaci.DataSource = null;

                switch (cmbVrstaPodataka.SelectedIndex)
                {
                    case 0:
                        dgvPodaci.DataSource =
                            DTOManager
                                .VratiSveIzvoreKamate();
                        break;

                    case 1:
                        dgvPodaci.DataSource =
                            DTOManager
                                .VratiSvePaketeUsluga();
                        break;

                    case 2:
                        dgvPodaci.DataSource =
                            DTOManager
                                .VratiSveSigurnosneKontrole();
                        break;

                    case 3:
                        dgvPodaci.DataSource =
                            DTOManager
                                .VratiSveVezeTekuciRacunPaket();
                        break;

                    case 4:
                        dgvPodaci.DataSource =
                            DTOManager
                                .VratiSvaDeviznaOgranicenja();
                        break;

                    case 5:
                        dgvPodaci.DataSource =
                            DTOManager
                                .VratiSveDevizneValute();
                        break;
                }

                dgvPodaci.ClearSelection();
            }
            catch (Exception ex)
            {
                PrikaziGresku(ex);
            }
        }

        private static void PrikaziGresku(
            Exception ex)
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
