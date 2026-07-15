namespace SistemiBazaPodatakaII.Forme
{
    partial class TransakcijeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvTransakcije = new DataGridView();
            txtIdTransakcije = new TextBox();
            txtTipTransakcije = new TextBox();
            txtOpis = new TextBox();
            txtStatus = new TextBox();
            txtValuta = new TextBox();
            txtNazivPrimaoca = new TextBox();
            txtRacunPrimaoca = new TextBox();
            txtBrojRacuna = new TextBox();
            numIznos = new NumericUpDown();
            dtpDatum = new DateTimePicker();
            btnDodaj = new Button();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            btnOcisti = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTransakcije).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIznos).BeginInit();
            SuspendLayout();
            // 
            // dgvTransakcije
            // 
            dgvTransakcije.AllowUserToAddRows = false;
            dgvTransakcije.AllowUserToDeleteRows = false;
            dgvTransakcije.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransakcije.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransakcije.Location = new Point(446, 87);
            dgvTransakcije.MultiSelect = false;
            dgvTransakcije.Name = "dgvTransakcije";
            dgvTransakcije.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransakcije.Size = new Size(785, 457);
            dgvTransakcije.TabIndex = 0;
            dgvTransakcije.CellClick += dgvTransakcije_CellClick;
            // 
            // txtIdTransakcije
            // 
            txtIdTransakcije.Location = new Point(118, 55);
            txtIdTransakcije.Name = "txtIdTransakcije";
            txtIdTransakcije.Size = new Size(100, 23);
            txtIdTransakcije.TabIndex = 1;
            // 
            // txtTipTransakcije
            // 
            txtTipTransakcije.Location = new Point(118, 106);
            txtTipTransakcije.Name = "txtTipTransakcije";
            txtTipTransakcije.Size = new Size(100, 23);
            txtTipTransakcije.TabIndex = 2;
            // 
            // txtOpis
            // 
            txtOpis.Location = new Point(118, 148);
            txtOpis.Name = "txtOpis";
            txtOpis.Size = new Size(100, 23);
            txtOpis.TabIndex = 3;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(118, 235);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(100, 23);
            txtStatus.TabIndex = 4;
            // 
            // txtValuta
            // 
            txtValuta.Location = new Point(118, 275);
            txtValuta.Name = "txtValuta";
            txtValuta.Size = new Size(100, 23);
            txtValuta.TabIndex = 5;
            // 
            // txtNazivPrimaoca
            // 
            txtNazivPrimaoca.Location = new Point(118, 316);
            txtNazivPrimaoca.Name = "txtNazivPrimaoca";
            txtNazivPrimaoca.Size = new Size(100, 23);
            txtNazivPrimaoca.TabIndex = 6;
            // 
            // txtRacunPrimaoca
            // 
            txtRacunPrimaoca.Location = new Point(118, 357);
            txtRacunPrimaoca.Name = "txtRacunPrimaoca";
            txtRacunPrimaoca.Size = new Size(100, 23);
            txtRacunPrimaoca.TabIndex = 7;
            // 
            // txtBrojRacuna
            // 
            txtBrojRacuna.Location = new Point(118, 400);
            txtBrojRacuna.Name = "txtBrojRacuna";
            txtBrojRacuna.Size = new Size(100, 23);
            txtBrojRacuna.TabIndex = 8;
            // 
            // numIznos
            // 
            numIznos.DecimalPlaces = 2;
            numIznos.Location = new Point(118, 192);
            numIznos.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numIznos.Name = "numIznos";
            numIznos.Size = new Size(120, 23);
            numIznos.TabIndex = 9;
            // 
            // dtpDatum
            // 
            dtpDatum.Location = new Point(238, 52);
            dtpDatum.Name = "dtpDatum";
            dtpDatum.Size = new Size(200, 23);
            dtpDatum.TabIndex = 10;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(282, 104);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(75, 23);
            btnDodaj.TabIndex = 11;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(282, 146);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(75, 23);
            btnIzmeni.TabIndex = 12;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(282, 190);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(75, 23);
            btnObrisi.TabIndex = 13;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnOcisti
            // 
            btnOcisti.Location = new Point(282, 232);
            btnOcisti.Name = "btnOcisti";
            btnOcisti.Size = new Size(75, 23);
            btnOcisti.TabIndex = 14;
            btnOcisti.Text = "Ocisti";
            btnOcisti.UseVisualStyleBackColor = true;
            btnOcisti.Click += btnOcisti_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 63);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 15;
            label1.Text = "Id:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(82, 112);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 16;
            label2.Text = "Tip:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 156);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 17;
            label3.Text = "Opis:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(67, 200);
            label4.Name = "label4";
            label4.Size = new Size(37, 15);
            label4.TabIndex = 18;
            label4.Text = "Iznos:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(62, 243);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 19;
            label5.Text = "Status:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(62, 283);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 20;
            label6.Text = "Valuta:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 324);
            label7.Name = "label7";
            label7.Size = new Size(92, 15);
            label7.TabIndex = 21;
            label7.Text = "Naziv primaoca:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 365);
            label8.Name = "label8";
            label8.Size = new Size(96, 15);
            label8.TabIndex = 22;
            label8.Text = "Racun primaoca:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(34, 408);
            label9.Name = "label9";
            label9.Size = new Size(70, 15);
            label9.TabIndex = 23;
            label9.Text = "Broj racuna:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(311, 23);
            label10.Name = "label10";
            label10.Size = new Size(43, 15);
            label10.TabIndex = 24;
            label10.Text = "Datum";
            // 
            // TransakcijeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 584);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOcisti);
            Controls.Add(btnObrisi);
            Controls.Add(btnIzmeni);
            Controls.Add(btnDodaj);
            Controls.Add(dtpDatum);
            Controls.Add(numIznos);
            Controls.Add(txtBrojRacuna);
            Controls.Add(txtRacunPrimaoca);
            Controls.Add(txtNazivPrimaoca);
            Controls.Add(txtValuta);
            Controls.Add(txtStatus);
            Controls.Add(txtOpis);
            Controls.Add(txtTipTransakcije);
            Controls.Add(txtIdTransakcije);
            Controls.Add(dgvTransakcije);
            Name = "TransakcijeForm";
            Text = "TransakcijeForm";
            Load += TransakcijeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTransakcije).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIznos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTransakcije;
        private TextBox txtIdTransakcije;
        private TextBox txtTipTransakcije;
        private TextBox txtOpis;
        private TextBox txtStatus;
        private TextBox txtValuta;
        private TextBox txtNazivPrimaoca;
        private TextBox txtRacunPrimaoca;
        private TextBox txtBrojRacuna;
        private NumericUpDown numIznos;
        private DateTimePicker dtpDatum;
        private Button btnDodaj;
        private Button btnIzmeni;
        private Button btnObrisi;
        private Button btnOcisti;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}