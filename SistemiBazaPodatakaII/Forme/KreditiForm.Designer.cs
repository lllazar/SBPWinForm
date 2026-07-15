namespace SistemiBazaPodatakaII.Forme
{
    partial class KreditiForm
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
            dgvKrediti = new DataGridView();
            txtIdKredita = new TextBox();
            txtStatus = new TextBox();
            txtValuta = new TextBox();
            txtNamena = new TextBox();
            txtBrojRacuna = new TextBox();
            txtIdKlijenta = new TextBox();
            txtIdIzvora = new TextBox();
            numKamatnaStopa = new NumericUpDown();
            numIznos = new NumericUpDown();
            numRokOtplate = new NumericUpDown();
            numMesecnaRata = new NumericUpDown();
            dtpDatumOdobrenja = new DateTimePicker();
            dtpDatumDospeca = new DateTimePicker();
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
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            btnOcisti = new Button();
            btnObrisi = new Button();
            btnIzmeni = new Button();
            btnDodaj = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKrediti).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKamatnaStopa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIznos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRokOtplate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMesecnaRata).BeginInit();
            SuspendLayout();
            // 
            // dgvKrediti
            // 
            dgvKrediti.AllowUserToAddRows = false;
            dgvKrediti.AllowUserToDeleteRows = false;
            dgvKrediti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKrediti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKrediti.Location = new Point(333, 59);
            dgvKrediti.MultiSelect = false;
            dgvKrediti.Name = "dgvKrediti";
            dgvKrediti.ReadOnly = true;
            dgvKrediti.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKrediti.Size = new Size(939, 553);
            dgvKrediti.TabIndex = 0;
            dgvKrediti.CellClick += dgvKrediti_CellClick;
            // 
            // txtIdKredita
            // 
            txtIdKredita.Location = new Point(117, 29);
            txtIdKredita.Name = "txtIdKredita";
            txtIdKredita.Size = new Size(100, 23);
            txtIdKredita.TabIndex = 1;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(117, 115);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(100, 23);
            txtStatus.TabIndex = 2;
            // 
            // txtValuta
            // 
            txtValuta.Location = new Point(117, 240);
            txtValuta.Name = "txtValuta";
            txtValuta.Size = new Size(100, 23);
            txtValuta.TabIndex = 3;
            // 
            // txtNamena
            // 
            txtNamena.Location = new Point(117, 415);
            txtNamena.Name = "txtNamena";
            txtNamena.Size = new Size(100, 23);
            txtNamena.TabIndex = 4;
            // 
            // txtBrojRacuna
            // 
            txtBrojRacuna.Location = new Point(117, 458);
            txtBrojRacuna.Name = "txtBrojRacuna";
            txtBrojRacuna.Size = new Size(100, 23);
            txtBrojRacuna.TabIndex = 5;
            // 
            // txtIdKlijenta
            // 
            txtIdKlijenta.Location = new Point(117, 501);
            txtIdKlijenta.Name = "txtIdKlijenta";
            txtIdKlijenta.Size = new Size(100, 23);
            txtIdKlijenta.TabIndex = 6;
            // 
            // txtIdIzvora
            // 
            txtIdIzvora.Location = new Point(117, 543);
            txtIdIzvora.Name = "txtIdIzvora";
            txtIdIzvora.Size = new Size(100, 23);
            txtIdIzvora.TabIndex = 7;
            // 
            // numKamatnaStopa
            // 
            numKamatnaStopa.DecimalPlaces = 2;
            numKamatnaStopa.Location = new Point(116, 72);
            numKamatnaStopa.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numKamatnaStopa.Name = "numKamatnaStopa";
            numKamatnaStopa.Size = new Size(120, 23);
            numKamatnaStopa.TabIndex = 8;
            // 
            // numIznos
            // 
            numIznos.DecimalPlaces = 2;
            numIznos.Location = new Point(117, 158);
            numIznos.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numIznos.Name = "numIznos";
            numIznos.Size = new Size(120, 23);
            numIznos.TabIndex = 9;
            // 
            // numRokOtplate
            // 
            numRokOtplate.Location = new Point(117, 279);
            numRokOtplate.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numRokOtplate.Name = "numRokOtplate";
            numRokOtplate.Size = new Size(120, 23);
            numRokOtplate.TabIndex = 10;
            // 
            // numMesecnaRata
            // 
            numMesecnaRata.DecimalPlaces = 2;
            numMesecnaRata.Location = new Point(117, 318);
            numMesecnaRata.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numMesecnaRata.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMesecnaRata.Name = "numMesecnaRata";
            numMesecnaRata.Size = new Size(120, 23);
            numMesecnaRata.TabIndex = 11;
            numMesecnaRata.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpDatumOdobrenja
            // 
            dtpDatumOdobrenja.Location = new Point(117, 201);
            dtpDatumOdobrenja.Name = "dtpDatumOdobrenja";
            dtpDatumOdobrenja.Size = new Size(200, 23);
            dtpDatumOdobrenja.TabIndex = 12;
            // 
            // dtpDatumDospeca
            // 
            dtpDatumDospeca.Location = new Point(116, 362);
            dtpDatumDospeca.Name = "dtpDatumDospeca";
            dtpDatumDospeca.Size = new Size(200, 23);
            dtpDatumDospeca.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 32);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 14;
            label1.Text = "ID kredita";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 80);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 15;
            label2.Text = "Kamatna stopa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 123);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 16;
            label3.Text = "Status";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 166);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 17;
            label4.Text = "Iznos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 209);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 18;
            label5.Text = "Odobreno";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(57, 248);
            label6.Name = "label6";
            label6.Size = new Size(39, 15);
            label6.TabIndex = 19;
            label6.Text = "Valuta";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(2, 287);
            label7.Name = "label7";
            label7.Size = new Size(94, 15);
            label7.TabIndex = 20;
            label7.Text = "Rok u mesecima";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(19, 326);
            label8.Name = "label8";
            label8.Size = new Size(77, 15);
            label8.TabIndex = 21;
            label8.Text = "Mesečna rata";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(42, 370);
            label9.Name = "label9";
            label9.Size = new Size(52, 15);
            label9.TabIndex = 22;
            label9.Text = "Dospece";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(5, 423);
            label10.Name = "label10";
            label10.Size = new Size(91, 15);
            label10.TabIndex = 23;
            label10.Text = "Namena kredita";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(44, 466);
            label11.Name = "label11";
            label11.Size = new Size(67, 15);
            label11.TabIndex = 24;
            label11.Text = "Broj računa";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(18, 546);
            label12.Name = "label12";
            label12.Size = new Size(94, 15);
            label12.TabIndex = 25;
            label12.Text = "ID izvora kamate";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(46, 509);
            label13.Name = "label13";
            label13.Size = new Size(58, 15);
            label13.TabIndex = 26;
            label13.Text = "Id klijenta";
            // 
            // btnOcisti
            // 
            btnOcisti.Location = new Point(618, 20);
            btnOcisti.Name = "btnOcisti";
            btnOcisti.Size = new Size(75, 23);
            btnOcisti.TabIndex = 27;
            btnOcisti.Text = "Ocisti";
            btnOcisti.UseVisualStyleBackColor = true;
            btnOcisti.Click += btnOcisti_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(517, 20);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(75, 23);
            btnObrisi.TabIndex = 28;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(424, 20);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(75, 23);
            btnIzmeni.TabIndex = 29;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(333, 20);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(75, 23);
            btnDodaj.TabIndex = 30;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // KreditiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 624);
            Controls.Add(btnDodaj);
            Controls.Add(btnIzmeni);
            Controls.Add(btnObrisi);
            Controls.Add(btnOcisti);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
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
            Controls.Add(dtpDatumDospeca);
            Controls.Add(dtpDatumOdobrenja);
            Controls.Add(numMesecnaRata);
            Controls.Add(numRokOtplate);
            Controls.Add(numIznos);
            Controls.Add(numKamatnaStopa);
            Controls.Add(txtIdIzvora);
            Controls.Add(txtIdKlijenta);
            Controls.Add(txtBrojRacuna);
            Controls.Add(txtNamena);
            Controls.Add(txtValuta);
            Controls.Add(txtStatus);
            Controls.Add(txtIdKredita);
            Controls.Add(dgvKrediti);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "KreditiForm";
            Text = "Krediti";
            Load += KreditiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKrediti).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKamatnaStopa).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIznos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRokOtplate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMesecnaRata).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvKrediti;
        private TextBox txtIdKredita;
        private TextBox txtStatus;
        private TextBox txtValuta;
        private TextBox txtNamena;
        private TextBox txtBrojRacuna;
        private TextBox txtIdKlijenta;
        private TextBox txtIdIzvora;
        private NumericUpDown numKamatnaStopa;
        private NumericUpDown numIznos;
        private NumericUpDown numRokOtplate;
        private NumericUpDown numMesecnaRata;
        private DateTimePicker dtpDatumOdobrenja;
        private DateTimePicker dtpDatumDospeca;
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
        private Label label11;
        private Label label12;
        private Label label13;
        private Button btnOcisti;
        private Button btnObrisi;
        private Button btnIzmeni;
        private Button btnDodaj;
    }
}