namespace SistemiBazaPodatakaII.Forme
{
    partial class RacuniForm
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
            dgvRacuni = new DataGridView();
            btnOsvezi = new Button();
            btnDodajTekuci = new Button();
            btnDodajZiro = new Button();
            btnDodajDevizni = new Button();
            btnObrisi = new Button();
            btnZatvori = new Button();
            btnDodajStedni = new Button();
            btnIzmeni = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRacuni).BeginInit();
            SuspendLayout();
            // 
            // dgvRacuni
            // 
            dgvRacuni.AllowUserToAddRows = false;
            dgvRacuni.AllowUserToDeleteRows = false;
            dgvRacuni.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRacuni.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRacuni.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRacuni.Location = new Point(12, 73);
            dgvRacuni.MultiSelect = false;
            dgvRacuni.Name = "dgvRacuni";
            dgvRacuni.ReadOnly = true;
            dgvRacuni.RowHeadersVisible = false;
            dgvRacuni.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRacuni.Size = new Size(696, 384);
            dgvRacuni.TabIndex = 0;
            // 
            // btnOsvezi
            // 
            btnOsvezi.Location = new Point(12, 44);
            btnOsvezi.Name = "btnOsvezi";
            btnOsvezi.Size = new Size(75, 23);
            btnOsvezi.TabIndex = 1;
            btnOsvezi.Text = "Osvezi";
            btnOsvezi.UseVisualStyleBackColor = true;
            btnOsvezi.Click += btnOsvezi_Click;
            // 
            // btnDodajTekuci
            // 
            btnDodajTekuci.Location = new Point(93, 44);
            btnDodajTekuci.Name = "btnDodajTekuci";
            btnDodajTekuci.Size = new Size(81, 23);
            btnDodajTekuci.TabIndex = 2;
            btnDodajTekuci.Text = "Dodaj tekuci";
            btnDodajTekuci.UseVisualStyleBackColor = true;
            btnDodajTekuci.Click += btnDodajTekuci_Click;
            // 
            // btnDodajZiro
            // 
            btnDodajZiro.Location = new Point(180, 44);
            btnDodajZiro.Name = "btnDodajZiro";
            btnDodajZiro.Size = new Size(74, 23);
            btnDodajZiro.TabIndex = 3;
            btnDodajZiro.Text = "Dodaj ziro";
            btnDodajZiro.UseVisualStyleBackColor = true;
            btnDodajZiro.Click += btnDodajZiro_Click;
            // 
            // btnDodajDevizni
            // 
            btnDodajDevizni.Location = new Point(260, 44);
            btnDodajDevizni.Name = "btnDodajDevizni";
            btnDodajDevizni.Size = new Size(101, 23);
            btnDodajDevizni.TabIndex = 4;
            btnDodajDevizni.Text = "Dodaj devizni";
            btnDodajDevizni.UseVisualStyleBackColor = true;
            btnDodajDevizni.Click += btnDodajDevizni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(552, 44);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(75, 23);
            btnObrisi.TabIndex = 5;
            btnObrisi.Text = "Brisni";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnZatvori
            // 
            btnZatvori.Location = new Point(633, 44);
            btnZatvori.Name = "btnZatvori";
            btnZatvori.Size = new Size(75, 23);
            btnZatvori.TabIndex = 6;
            btnZatvori.Text = "Zatvori";
            btnZatvori.UseVisualStyleBackColor = true;
            btnZatvori.Click += btnZatvori_Click;
            // 
            // btnDodajStedni
            // 
            btnDodajStedni.Location = new Point(367, 44);
            btnDodajStedni.Name = "btnDodajStedni";
            btnDodajStedni.Size = new Size(98, 23);
            btnDodajStedni.TabIndex = 7;
            btnDodajStedni.Text = "Dodaj stedni";
            btnDodajStedni.UseVisualStyleBackColor = true;
            btnDodajStedni.Click += btnDodajStedni_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(471, 44);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(75, 23);
            btnIzmeni.TabIndex = 8;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // RacuniForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 461);
            Controls.Add(btnIzmeni);
            Controls.Add(btnDodajStedni);
            Controls.Add(btnZatvori);
            Controls.Add(btnObrisi);
            Controls.Add(btnDodajDevizni);
            Controls.Add(btnDodajZiro);
            Controls.Add(btnDodajTekuci);
            Controls.Add(btnOsvezi);
            Controls.Add(dgvRacuni);
            MaximumSize = new Size(950, 500);
            Name = "RacuniForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Racuni";
            ((System.ComponentModel.ISupportInitialize)dgvRacuni).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRacuni;
        private Button btnOsvezi;
        private Button btnDodajTekuci;
        private Button btnDodajZiro;
        private Button btnDodajDevizni;
        private Button btnObrisi;
        private Button btnZatvori;
        private Button btnDodajStedni;
        private Button btnIzmeni;
    }
}