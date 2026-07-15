namespace SistemiBazaPodatakaII.Forme
{
    partial class MainForm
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
            btnKlijenti = new Button();
            btnRacuni = new Button();
            btnFinansije = new Button();
            btnOstalo = new Button();
            naslovcic = new Label();
            SuspendLayout();
            // 
            // btnKlijenti
            // 
            btnKlijenti.Location = new Point(136, 66);
            btnKlijenti.Name = "btnKlijenti";
            btnKlijenti.Size = new Size(75, 23);
            btnKlijenti.TabIndex = 0;
            btnKlijenti.Text = "Klijenti";
            btnKlijenti.UseVisualStyleBackColor = true;
            btnKlijenti.Click += btnKlijenti_Click;
            // 
            // btnRacuni
            // 
            btnRacuni.Location = new Point(136, 127);
            btnRacuni.Name = "btnRacuni";
            btnRacuni.Size = new Size(75, 23);
            btnRacuni.TabIndex = 1;
            btnRacuni.Text = "Racuni";
            btnRacuni.UseVisualStyleBackColor = true;
            btnRacuni.Click += btnRacuni_Click;
            // 
            // btnFinansije
            // 
            btnFinansije.Location = new Point(136, 196);
            btnFinansije.Name = "btnFinansije";
            btnFinansije.Size = new Size(75, 23);
            btnFinansije.TabIndex = 2;
            btnFinansije.Text = "Finanasije";
            btnFinansije.UseVisualStyleBackColor = true;
            btnFinansije.Click += btnFinansije_Click;
            // 
            // btnOstalo
            // 
            btnOstalo.Location = new Point(136, 250);
            btnOstalo.Name = "btnOstalo";
            btnOstalo.Size = new Size(75, 40);
            btnOstalo.TabIndex = 3;
            btnOstalo.Text = "Ostali podaci";
            btnOstalo.UseVisualStyleBackColor = true;
            btnOstalo.Click += btnOstalo_Click;
            // 
            // naslovcic
            // 
            naslovcic.AutoSize = true;
            naslovcic.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            naslovcic.Location = new Point(70, 9);
            naslovcic.Name = "naslovcic";
            naslovcic.Size = new Size(207, 20);
            naslovcic.TabIndex = 4;
            naslovcic.Text = "Banka – informacioni sistem";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(354, 372);
            Controls.Add(naslovcic);
            Controls.Add(btnOstalo);
            Controls.Add(btnFinansije);
            Controls.Add(btnRacuni);
            Controls.Add(btnKlijenti);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bankarski sistem";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnKlijenti;
        private Button btnRacuni;
        private Button btnFinansije;
        private Button btnOstalo;
        private Label naslovcic;
    }
}