namespace SistemiBazaPodatakaII.Forme
{
    partial class RacunEditForm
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
            txtBrojRacuna = new TextBox();
            txtKomentar = new TextBox();
            txtIdKlijenta = new TextBox();
            txtIdIzvora = new TextBox();
            dtpDatumOtvaranja = new DateTimePicker();
            cmbValuta = new ComboBox();
            cmbStatusRacuna = new ComboBox();
            numDozvoljeniMinus = new NumericUpDown();
            numKamatnaStopa = new NumericUpDown();
            numTrenutnoStanje = new NumericUpDown();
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
            pnlTekuci = new Panel();
            label11 = new Label();
            numMesecniLimit = new NumericUpDown();
            chkKartice = new CheckBox();
            pnlZiro = new Panel();
            label13 = new Label();
            label12 = new Label();
            txtNamenaZiro = new TextBox();
            chkIntegracijaSaRs = new CheckBox();
            chkOmogucenoEb = new CheckBox();
            numLimitMasovnihPlacanja = new NumericUpDown();
            pnlStedni = new Panel();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            txtUsloviPodizanja = new TextBox();
            txtFrekvKam = new TextBox();
            txtBonusi = new TextBox();
            numMinimalniIznos = new NumericUpDown();
            pnlDevizni = new Panel();
            label15 = new Label();
            label14 = new Label();
            txtNamenaDevizni = new TextBox();
            numKursnaRazlika = new NumericUpDown();
            btnSacuvaj = new Button();
            btnOdustani = new Button();
            ((System.ComponentModel.ISupportInitialize)numDozvoljeniMinus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKamatnaStopa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTrenutnoStanje).BeginInit();
            pnlTekuci.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMesecniLimit).BeginInit();
            pnlZiro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLimitMasovnihPlacanja).BeginInit();
            pnlStedni.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMinimalniIznos).BeginInit();
            pnlDevizni.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numKursnaRazlika).BeginInit();
            SuspendLayout();
            // 
            // txtBrojRacuna
            // 
            txtBrojRacuna.Location = new Point(154, 37);
            txtBrojRacuna.Name = "txtBrojRacuna";
            txtBrojRacuna.Size = new Size(100, 23);
            txtBrojRacuna.TabIndex = 0;
            txtBrojRacuna.TextChanged += textBox1_TextChanged;
            // 
            // txtKomentar
            // 
            txtKomentar.Location = new Point(155, 319);
            txtKomentar.Multiline = true;
            txtKomentar.Name = "txtKomentar";
            txtKomentar.Size = new Size(100, 23);
            txtKomentar.TabIndex = 1;
            txtKomentar.TextChanged += textBox2_TextChanged;
            // 
            // txtIdKlijenta
            // 
            txtIdKlijenta.Location = new Point(155, 361);
            txtIdKlijenta.Name = "txtIdKlijenta";
            txtIdKlijenta.Size = new Size(100, 23);
            txtIdKlijenta.TabIndex = 2;
            // 
            // txtIdIzvora
            // 
            txtIdIzvora.Location = new Point(155, 403);
            txtIdIzvora.Name = "txtIdIzvora";
            txtIdIzvora.Size = new Size(100, 23);
            txtIdIzvora.TabIndex = 3;
            txtIdIzvora.TextChanged += txtIdIzvora_TextChanged;
            // 
            // dtpDatumOtvaranja
            // 
            dtpDatumOtvaranja.Location = new Point(154, 77);
            dtpDatumOtvaranja.Name = "dtpDatumOtvaranja";
            dtpDatumOtvaranja.Size = new Size(200, 23);
            dtpDatumOtvaranja.TabIndex = 4;
            // 
            // cmbValuta
            // 
            cmbValuta.FormattingEnabled = true;
            cmbValuta.Location = new Point(154, 115);
            cmbValuta.Name = "cmbValuta";
            cmbValuta.Size = new Size(121, 23);
            cmbValuta.TabIndex = 5;
            // 
            // cmbStatusRacuna
            // 
            cmbStatusRacuna.FormattingEnabled = true;
            cmbStatusRacuna.Location = new Point(154, 153);
            cmbStatusRacuna.Name = "cmbStatusRacuna";
            cmbStatusRacuna.Size = new Size(121, 23);
            cmbStatusRacuna.TabIndex = 6;
            // 
            // numDozvoljeniMinus
            // 
            numDozvoljeniMinus.Location = new Point(155, 195);
            numDozvoljeniMinus.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            numDozvoljeniMinus.Minimum = new decimal(new int[] { 1410065408, 2, 0, int.MinValue });
            numDozvoljeniMinus.Name = "numDozvoljeniMinus";
            numDozvoljeniMinus.Size = new Size(120, 23);
            numDozvoljeniMinus.TabIndex = 7;
            // 
            // numKamatnaStopa
            // 
            numKamatnaStopa.Location = new Point(154, 236);
            numKamatnaStopa.Name = "numKamatnaStopa";
            numKamatnaStopa.Size = new Size(120, 23);
            numKamatnaStopa.TabIndex = 8;
            // 
            // numTrenutnoStanje
            // 
            numTrenutnoStanje.Location = new Point(154, 276);
            numTrenutnoStanje.Name = "numTrenutnoStanje";
            numTrenutnoStanje.Size = new Size(120, 23);
            numTrenutnoStanje.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 45);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 10;
            label1.Text = "Broj racuna: ";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 85);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 11;
            label2.Text = "Datum otvaranja: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(95, 123);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 12;
            label3.Text = "Valuta: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 161);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 13;
            label4.Text = "Status: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 203);
            label5.Name = "label5";
            label5.Size = new Size(104, 15);
            label5.TabIndex = 14;
            label5.Text = "Dozvoljeni minus: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(48, 244);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 15;
            label6.Text = "Kamatna stopa: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(46, 284);
            label7.Name = "label7";
            label7.Size = new Size(94, 15);
            label7.TabIndex = 16;
            label7.Text = "Trenutno stanje: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(82, 327);
            label8.Name = "label8";
            label8.Size = new Size(58, 15);
            label8.TabIndex = 17;
            label8.Text = "Kometar: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(76, 369);
            label9.Name = "label9";
            label9.Size = new Size(64, 15);
            label9.TabIndex = 18;
            label9.Text = "Id klijenta: ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(83, 411);
            label10.Name = "label10";
            label10.Size = new Size(57, 15);
            label10.TabIndex = 19;
            label10.Text = "Id izvora: ";
            // 
            // pnlTekuci
            // 
            pnlTekuci.Controls.Add(label11);
            pnlTekuci.Controls.Add(numMesecniLimit);
            pnlTekuci.Controls.Add(chkKartice);
            pnlTekuci.Location = new Point(404, 12);
            pnlTekuci.Name = "pnlTekuci";
            pnlTekuci.Size = new Size(251, 100);
            pnlTekuci.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(20, 59);
            label11.Name = "label11";
            label11.Size = new Size(81, 15);
            label11.TabIndex = 2;
            label11.Text = "Mesecni limit:";
            // 
            // numMesecniLimit
            // 
            numMesecniLimit.Location = new Point(115, 51);
            numMesecniLimit.Name = "numMesecniLimit";
            numMesecniLimit.Size = new Size(120, 23);
            numMesecniLimit.TabIndex = 1;
            // 
            // chkKartice
            // 
            chkKartice.AutoSize = true;
            chkKartice.Location = new Point(40, 13);
            chkKartice.Name = "chkKartice";
            chkKartice.Size = new Size(195, 19);
            chkKartice.TabIndex = 0;
            chkKartice.Text = "Omoguceno placanje karticama";
            chkKartice.UseVisualStyleBackColor = true;
            // 
            // pnlZiro
            // 
            pnlZiro.Controls.Add(label13);
            pnlZiro.Controls.Add(label12);
            pnlZiro.Controls.Add(txtNamenaZiro);
            pnlZiro.Controls.Add(chkIntegracijaSaRs);
            pnlZiro.Controls.Add(chkOmogucenoEb);
            pnlZiro.Controls.Add(numLimitMasovnihPlacanja);
            pnlZiro.Location = new Point(370, 138);
            pnlZiro.Name = "pnlZiro";
            pnlZiro.Size = new Size(285, 100);
            pnlZiro.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(25, 76);
            label13.Name = "label13";
            label13.Size = new Size(110, 15);
            label13.TabIndex = 5;
            label13.Text = "Limit pri transkaciji:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(74, 8);
            label12.Name = "label12";
            label12.Size = new Size(58, 15);
            label12.TabIndex = 4;
            label12.Text = "Namena: ";
            // 
            // txtNamenaZiro
            // 
            txtNamenaZiro.Location = new Point(149, 0);
            txtNamenaZiro.Name = "txtNamenaZiro";
            txtNamenaZiro.Size = new Size(100, 23);
            txtNamenaZiro.TabIndex = 3;
            // 
            // chkIntegracijaSaRs
            // 
            chkIntegracijaSaRs.AutoSize = true;
            chkIntegracijaSaRs.Location = new Point(149, 57);
            chkIntegracijaSaRs.Name = "chkIntegracijaSaRs";
            chkIntegracijaSaRs.Size = new Size(39, 19);
            chkIntegracijaSaRs.TabIndex = 2;
            chkIntegracijaSaRs.Text = "RS";
            chkIntegracijaSaRs.UseVisualStyleBackColor = true;
            // 
            // chkOmogucenoEb
            // 
            chkOmogucenoEb.AutoSize = true;
            chkOmogucenoEb.Location = new Point(149, 29);
            chkOmogucenoEb.Name = "chkOmogucenoEb";
            chkOmogucenoEb.Size = new Size(39, 19);
            chkOmogucenoEb.TabIndex = 1;
            chkOmogucenoEb.Text = "EB";
            chkOmogucenoEb.UseVisualStyleBackColor = true;
            // 
            // numLimitMasovnihPlacanja
            // 
            numLimitMasovnihPlacanja.Location = new Point(149, 74);
            numLimitMasovnihPlacanja.Name = "numLimitMasovnihPlacanja";
            numLimitMasovnihPlacanja.Size = new Size(120, 23);
            numLimitMasovnihPlacanja.TabIndex = 0;
            // 
            // pnlStedni
            // 
            pnlStedni.Controls.Add(label19);
            pnlStedni.Controls.Add(label18);
            pnlStedni.Controls.Add(label17);
            pnlStedni.Controls.Add(label16);
            pnlStedni.Controls.Add(txtUsloviPodizanja);
            pnlStedni.Controls.Add(txtFrekvKam);
            pnlStedni.Controls.Add(txtBonusi);
            pnlStedni.Controls.Add(numMinimalniIznos);
            pnlStedni.Location = new Point(12, 441);
            pnlStedni.Name = "pnlStedni";
            pnlStedni.Size = new Size(303, 150);
            pnlStedni.TabIndex = 22;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(34, 112);
            label19.Name = "label19";
            label19.Size = new Size(94, 15);
            label19.TabIndex = 28;
            label19.Text = "Minimalni iznos:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(82, 78);
            label18.Name = "label18";
            label18.Size = new Size(46, 15);
            label18.TabIndex = 27;
            label18.Text = "Bonusi:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(45, 42);
            label17.Name = "label17";
            label17.Size = new Size(83, 15);
            label17.TabIndex = 26;
            label17.Text = "Frekv. kamate:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(32, 11);
            label16.Name = "label16";
            label16.Size = new Size(96, 15);
            label16.TabIndex = 25;
            label16.Text = "Uslovi podizanja:";
            label16.Click += label16_Click;
            // 
            // txtUsloviPodizanja
            // 
            txtUsloviPodizanja.Location = new Point(143, 3);
            txtUsloviPodizanja.Name = "txtUsloviPodizanja";
            txtUsloviPodizanja.Size = new Size(100, 23);
            txtUsloviPodizanja.TabIndex = 24;
            // 
            // txtFrekvKam
            // 
            txtFrekvKam.Location = new Point(142, 39);
            txtFrekvKam.Name = "txtFrekvKam";
            txtFrekvKam.Size = new Size(100, 23);
            txtFrekvKam.TabIndex = 2;
            txtFrekvKam.TextChanged += numKursRazlika_TextChanged;
            // 
            // txtBonusi
            // 
            txtBonusi.Location = new Point(142, 75);
            txtBonusi.Name = "txtBonusi";
            txtBonusi.Size = new Size(100, 23);
            txtBonusi.TabIndex = 1;
            // 
            // numMinimalniIznos
            // 
            numMinimalniIznos.Location = new Point(142, 110);
            numMinimalniIznos.Name = "numMinimalniIznos";
            numMinimalniIznos.Size = new Size(120, 23);
            numMinimalniIznos.TabIndex = 0;
            // 
            // pnlDevizni
            // 
            pnlDevizni.Controls.Add(label15);
            pnlDevizni.Controls.Add(label14);
            pnlDevizni.Controls.Add(txtNamenaDevizni);
            pnlDevizni.Controls.Add(numKursnaRazlika);
            pnlDevizni.Location = new Point(404, 276);
            pnlDevizni.Name = "pnlDevizni";
            pnlDevizni.Size = new Size(251, 100);
            pnlDevizni.TabIndex = 23;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(19, 51);
            label15.Name = "label15";
            label15.Size = new Size(82, 15);
            label15.TabIndex = 3;
            label15.Text = "Kursna razlika:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(40, 16);
            label14.Name = "label14";
            label14.Size = new Size(55, 15);
            label14.TabIndex = 2;
            label14.Text = "Namena:";
            // 
            // txtNamenaDevizni
            // 
            txtNamenaDevizni.Location = new Point(115, 8);
            txtNamenaDevizni.Name = "txtNamenaDevizni";
            txtNamenaDevizni.Size = new Size(100, 23);
            txtNamenaDevizni.TabIndex = 1;
            txtNamenaDevizni.TextChanged += textBox4_TextChanged;
            // 
            // numKursnaRazlika
            // 
            numKursnaRazlika.Location = new Point(115, 43);
            numKursnaRazlika.Name = "numKursnaRazlika";
            numKursnaRazlika.Size = new Size(120, 23);
            numKursnaRazlika.TabIndex = 0;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(430, 411);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(75, 23);
            btnSacuvaj.TabIndex = 24;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnOdustani
            // 
            btnOdustani.Location = new Point(544, 411);
            btnOdustani.Name = "btnOdustani";
            btnOdustani.Size = new Size(75, 23);
            btnOdustani.TabIndex = 25;
            btnOdustani.Text = "Odustani";
            btnOdustani.UseVisualStyleBackColor = true;
            btnOdustani.Click += btnSacuvaj_Click;
            // 
            // RacunEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 761);
            Controls.Add(btnOdustani);
            Controls.Add(btnSacuvaj);
            Controls.Add(pnlDevizni);
            Controls.Add(pnlStedni);
            Controls.Add(pnlZiro);
            Controls.Add(pnlTekuci);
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
            Controls.Add(numTrenutnoStanje);
            Controls.Add(numKamatnaStopa);
            Controls.Add(numDozvoljeniMinus);
            Controls.Add(cmbStatusRacuna);
            Controls.Add(cmbValuta);
            Controls.Add(dtpDatumOtvaranja);
            Controls.Add(txtIdIzvora);
            Controls.Add(txtIdKlijenta);
            Controls.Add(txtKomentar);
            Controls.Add(txtBrojRacuna);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RacunEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Podaci o racunu";
            Load += RacunEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)numDozvoljeniMinus).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKamatnaStopa).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTrenutnoStanje).EndInit();
            pnlTekuci.ResumeLayout(false);
            pnlTekuci.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMesecniLimit).EndInit();
            pnlZiro.ResumeLayout(false);
            pnlZiro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLimitMasovnihPlacanja).EndInit();
            pnlStedni.ResumeLayout(false);
            pnlStedni.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMinimalniIznos).EndInit();
            pnlDevizni.ResumeLayout(false);
            pnlDevizni.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numKursnaRazlika).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBrojRacuna;
        private TextBox txtKomentar;
        private TextBox txtIdKlijenta;
        private TextBox txtIdIzvora;
        private DateTimePicker dtpDatumOtvaranja;
        private ComboBox cmbValuta;
        private ComboBox cmbStatusRacuna;
        private NumericUpDown numDozvoljeniMinus;
        private NumericUpDown numKamatnaStopa;
        private NumericUpDown numTrenutnoStanje;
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
        private Panel pnlTekuci;
        private NumericUpDown numMesecniLimit;
        private CheckBox chkKartice;
        private Panel pnlZiro;
        private TextBox txtNamenaZiro;
        private CheckBox chkIntegracijaSaRs;
        private CheckBox chkOmogucenoEb;
        private NumericUpDown numLimitMasovnihPlacanja;
        private Panel pnlStedni;
        private TextBox txtUsloviPodizanja;
        private TextBox txtFrekvKam;
        private TextBox txtBonusi;
        private NumericUpDown numMinimalniIznos;
        private Panel pnlDevizni;
        private TextBox txtNamenaDevizni;
        private NumericUpDown numKursnaRazlika;
        private Label label11;
        private Label label13;
        private Label label12;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private Button btnSacuvaj;
        private Button btnOdustani;
    }
}