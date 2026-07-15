namespace SistemiBazaPodatakaII.Forme
{
    partial class KlijentiForm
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
            dgvKlijenti = new DataGridView();
            btnOsvezi = new Button();
            btnDodajFizicko = new Button();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            btnZatvori = new Button();
            btnDodajPravno = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKlijenti).BeginInit();
            SuspendLayout();
            // 
            // dgvKlijenti
            // 
            dgvKlijenti.AllowUserToAddRows = false;
            dgvKlijenti.AllowUserToDeleteRows = false;
            dgvKlijenti.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKlijenti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKlijenti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKlijenti.Location = new Point(20, 70);
            dgvKlijenti.MultiSelect = false;
            dgvKlijenti.Name = "dgvKlijenti";
            dgvKlijenti.ReadOnly = true;
            dgvKlijenti.RowHeadersVisible = false;
            dgvKlijenti.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKlijenti.Size = new Size(1090, 500);
            dgvKlijenti.TabIndex = 0;
            // 
            // btnOsvezi
            // 
            btnOsvezi.Location = new Point(20, 32);
            btnOsvezi.Name = "btnOsvezi";
            btnOsvezi.Size = new Size(75, 23);
            btnOsvezi.TabIndex = 1;
            btnOsvezi.Text = "Osvezi";
            btnOsvezi.UseVisualStyleBackColor = true;
            btnOsvezi.Click += btnOsvezi_Click;
            // 
            // btnDodajFizicko
            // 
            btnDodajFizicko.Location = new Point(101, 32);
            btnDodajFizicko.Name = "btnDodajFizicko";
            btnDodajFizicko.Size = new Size(108, 23);
            btnDodajFizicko.TabIndex = 2;
            btnDodajFizicko.Text = "Dodaj fizicko lice";
            btnDodajFizicko.UseVisualStyleBackColor = true;
            btnDodajFizicko.Click += btnDodajFizicko_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.Location = new Point(329, 32);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(75, 23);
            btnIzmeni.TabIndex = 3;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = true;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(410, 32);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(75, 23);
            btnObrisi.TabIndex = 4;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseVisualStyleBackColor = true;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnZatvori
            // 
            btnZatvori.Location = new Point(491, 32);
            btnZatvori.Name = "btnZatvori";
            btnZatvori.Size = new Size(75, 23);
            btnZatvori.TabIndex = 5;
            btnZatvori.Text = "Zatvori";
            btnZatvori.UseVisualStyleBackColor = true;
            btnZatvori.Click += btnZatvori_Click;
            // 
            // btnDodajPravno
            // 
            btnDodajPravno.Location = new Point(215, 32);
            btnDodajPravno.Name = "btnDodajPravno";
            btnDodajPravno.Size = new Size(108, 23);
            btnDodajPravno.TabIndex = 6;
            btnDodajPravno.Text = "Dodaj pravno lice";
            btnDodajPravno.UseVisualStyleBackColor = true;
            btnDodajPravno.Click += btnDodajPravno_Click;
            // 
            // KlijentiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1134, 611);
            Controls.Add(btnDodajPravno);
            Controls.Add(btnZatvori);
            Controls.Add(btnObrisi);
            Controls.Add(btnIzmeni);
            Controls.Add(btnDodajFizicko);
            Controls.Add(btnOsvezi);
            Controls.Add(dgvKlijenti);
            MinimumSize = new Size(900, 500);
            Name = "KlijentiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Klijenti";
            Load += KlijentiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKlijenti).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKlijenti;
        private Button btnOsvezi;
        private Button btnDodajFizicko;
        private Button btnIzmeni;
        private Button btnObrisi;
        private Button btnZatvori;
        private Button btnDodajPravno;
    }
}