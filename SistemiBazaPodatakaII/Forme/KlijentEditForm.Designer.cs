namespace SistemiBazaPodatakaII.Forme
{
    partial class KlijentEditForm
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
            txtIdKlijenta = new TextBox();
            txtAdresa = new TextBox();
            txtGrad = new TextBox();
            txtKomentar = new TextBox();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            cmbStatusKlijenta = new ComboBox();
            pnlFizicko = new Panel();
            dtpDatumRodjenja = new DateTimePicker();
            txtPrezime = new TextBox();
            label12 = new Label();
            txtIme = new TextBox();
            label11 = new Label();
            txtBrojLk = new TextBox();
            label10 = new Label();
            txtJmbg = new TextBox();
            label9 = new Label();
            label8 = new Label();
            pnlPravno = new Panel();
            label14 = new Label();
            txtNazivFirme = new TextBox();
            label13 = new Label();
            txtPib = new TextBox();
            btnOdustani = new Button();
            btnSacuvaj = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            pnlFizicko.SuspendLayout();
            pnlPravno.SuspendLayout();
            SuspendLayout();
            // 
            // txtIdKlijenta
            // 
            txtIdKlijenta.Location = new Point(79, 79);
            txtIdKlijenta.Name = "txtIdKlijenta";
            txtIdKlijenta.Size = new Size(100, 23);
            txtIdKlijenta.TabIndex = 0;
            // 
            // txtAdresa
            // 
            txtAdresa.Location = new Point(79, 173);
            txtAdresa.Name = "txtAdresa";
            txtAdresa.Size = new Size(100, 23);
            txtAdresa.TabIndex = 1;
            // 
            // txtGrad
            // 
            txtGrad.Location = new Point(79, 221);
            txtGrad.Name = "txtGrad";
            txtGrad.Size = new Size(100, 23);
            txtGrad.TabIndex = 2;
            // 
            // txtKomentar
            // 
            txtKomentar.Location = new Point(79, 269);
            txtKomentar.Multiline = true;
            txtKomentar.Name = "txtKomentar";
            txtKomentar.Size = new Size(100, 23);
            txtKomentar.TabIndex = 3;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(79, 321);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(100, 23);
            txtTelefon.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(79, 367);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 5;
            // 
            // cmbStatusKlijenta
            // 
            cmbStatusKlijenta.FormattingEnabled = true;
            cmbStatusKlijenta.Location = new Point(79, 123);
            cmbStatusKlijenta.Name = "cmbStatusKlijenta";
            cmbStatusKlijenta.Size = new Size(121, 23);
            cmbStatusKlijenta.TabIndex = 6;
            // 
            // pnlFizicko
            // 
            pnlFizicko.Controls.Add(dtpDatumRodjenja);
            pnlFizicko.Controls.Add(txtPrezime);
            pnlFizicko.Controls.Add(label12);
            pnlFizicko.Controls.Add(txtIme);
            pnlFizicko.Controls.Add(label11);
            pnlFizicko.Controls.Add(txtBrojLk);
            pnlFizicko.Controls.Add(label10);
            pnlFizicko.Controls.Add(txtJmbg);
            pnlFizicko.Controls.Add(label9);
            pnlFizicko.Controls.Add(label8);
            pnlFizicko.Location = new Point(294, 79);
            pnlFizicko.Name = "pnlFizicko";
            pnlFizicko.Size = new Size(283, 244);
            pnlFizicko.TabIndex = 7;
            // 
            // dtpDatumRodjenja
            // 
            dtpDatumRodjenja.Location = new Point(80, 89);
            dtpDatumRodjenja.Name = "dtpDatumRodjenja";
            dtpDatumRodjenja.Size = new Size(200, 23);
            dtpDatumRodjenja.TabIndex = 4;
            // 
            // txtPrezime
            // 
            txtPrezime.Location = new Point(80, 171);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(100, 23);
            txtPrezime.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(21, 179);
            label12.Name = "label12";
            label12.Size = new Size(55, 15);
            label12.TabIndex = 22;
            label12.Text = "Prezime: ";
            // 
            // txtIme
            // 
            txtIme.Location = new Point(80, 132);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(100, 23);
            txtIme.TabIndex = 2;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(43, 140);
            label11.Name = "label11";
            label11.Size = new Size(33, 15);
            label11.TabIndex = 21;
            label11.Text = "Ime: ";
            // 
            // txtBrojLk
            // 
            txtBrojLk.Location = new Point(80, 44);
            txtBrojLk.Name = "txtBrojLk";
            txtBrojLk.Size = new Size(100, 23);
            txtBrojLk.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(0, 97);
            label10.Name = "label10";
            label10.Size = new Size(76, 15);
            label10.TabIndex = 20;
            label10.Text = "Datum Rodj: ";
            // 
            // txtJmbg
            // 
            txtJmbg.Location = new Point(80, 8);
            txtJmbg.Name = "txtJmbg";
            txtJmbg.Size = new Size(100, 23);
            txtJmbg.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(23, 52);
            label9.Name = "label9";
            label9.Size = new Size(53, 15);
            label9.TabIndex = 19;
            label9.Text = "Broj  LK: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 16);
            label8.Name = "label8";
            label8.Size = new Size(43, 15);
            label8.TabIndex = 18;
            label8.Text = "JMBG: ";
            // 
            // pnlPravno
            // 
            pnlPravno.Controls.Add(label14);
            pnlPravno.Controls.Add(txtNazivFirme);
            pnlPravno.Controls.Add(label13);
            pnlPravno.Controls.Add(txtPib);
            pnlPravno.Location = new Point(5, 411);
            pnlPravno.Name = "pnlPravno";
            pnlPravno.Size = new Size(236, 96);
            pnlPravno.TabIndex = 8;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(40, 27);
            label14.Name = "label14";
            label14.Size = new Size(30, 15);
            label14.TabIndex = 24;
            label14.Text = "PIB: ";
            // 
            // txtNazivFirme
            // 
            txtNazivFirme.Location = new Point(80, 53);
            txtNazivFirme.Name = "txtNazivFirme";
            txtNazivFirme.Size = new Size(100, 23);
            txtNazivFirme.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(3, 56);
            label13.Name = "label13";
            label13.Size = new Size(73, 15);
            label13.TabIndex = 23;
            label13.Text = "Naziv firme: ";
            label13.Click += label13_Click;
            // 
            // txtPib
            // 
            txtPib.Location = new Point(80, 16);
            txtPib.Name = "txtPib";
            txtPib.Size = new Size(100, 23);
            txtPib.TabIndex = 0;
            // 
            // btnOdustani
            // 
            btnOdustani.Location = new Point(447, 38);
            btnOdustani.Name = "btnOdustani";
            btnOdustani.Size = new Size(75, 23);
            btnOdustani.TabIndex = 10;
            btnOdustani.Text = "Odustani";
            btnOdustani.UseVisualStyleBackColor = true;
            btnOdustani.Click += btnOdustani_Click;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(337, 38);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(75, 23);
            btnSacuvaj.TabIndex = 9;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 87);
            label1.Name = "label1";
            label1.Size = new Size(23, 15);
            label1.TabIndex = 11;
            label1.Text = "Id: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 131);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 12;
            label2.Text = "Status: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 181);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 13;
            label3.Text = "Adresa: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 229);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 14;
            label4.Text = "Grad: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(5, 277);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 15;
            label5.Text = "Komentar: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 329);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 16;
            label6.Text = "Telefon: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(28, 375);
            label7.Name = "label7";
            label7.Size = new Size(42, 15);
            label7.TabIndex = 17;
            label7.Text = "Email: ";
            // 
            // KlijentEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 681);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOdustani);
            Controls.Add(btnSacuvaj);
            Controls.Add(pnlPravno);
            Controls.Add(pnlFizicko);
            Controls.Add(cmbStatusKlijenta);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefon);
            Controls.Add(txtKomentar);
            Controls.Add(txtGrad);
            Controls.Add(txtAdresa);
            Controls.Add(txtIdKlijenta);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "KlijentEditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Podaci o klijentu";
            Load += KlijentEditForm_Load;
            pnlFizicko.ResumeLayout(false);
            pnlFizicko.PerformLayout();
            pnlPravno.ResumeLayout(false);
            pnlPravno.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIdKlijenta;
        private TextBox txtAdresa;
        private TextBox txtGrad;
        private TextBox txtKomentar;
        private TextBox txtTelefon;
        private TextBox txtEmail;
        private ComboBox cmbStatusKlijenta;
        private Panel pnlFizicko;
        private Panel pnlPravno;
        private DateTimePicker dtpDatumRodjenja;
        private TextBox txtPrezime;
        private TextBox txtIme;
        private TextBox txtBrojLk;
        private TextBox txtJmbg;
        private TextBox txtNazivFirme;
        private TextBox txtPib;
        private Button btnOdustani;
        private Button btnSacuvaj;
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
        private Label label14;
    }
}