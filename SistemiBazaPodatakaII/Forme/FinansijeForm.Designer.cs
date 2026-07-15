namespace SistemiBazaPodatakaII.Forme
{
    partial class FinansijeForm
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
            btnKamate = new Button();
            btnDepoziti = new Button();
            btnTransakcije = new Button();
            btnKrediti = new Button();
            SuspendLayout();
            // 
            // btnKamate
            // 
            btnKamate.Location = new Point(171, 36);
            btnKamate.Name = "btnKamate";
            btnKamate.Size = new Size(75, 23);
            btnKamate.TabIndex = 0;
            btnKamate.Text = "Kamate";
            btnKamate.UseVisualStyleBackColor = true;
            btnKamate.Click += btnKamate_Click;
            // 
            // btnDepoziti
            // 
            btnDepoziti.Location = new Point(171, 283);
            btnDepoziti.Name = "btnDepoziti";
            btnDepoziti.Size = new Size(75, 23);
            btnDepoziti.TabIndex = 1;
            btnDepoziti.Text = "Depoziti";
            btnDepoziti.UseVisualStyleBackColor = true;
            btnDepoziti.Click += btnDepoziti_Click;
            // 
            // btnTransakcije
            // 
            btnTransakcije.Location = new Point(171, 209);
            btnTransakcije.Name = "btnTransakcije";
            btnTransakcije.Size = new Size(75, 23);
            btnTransakcije.TabIndex = 2;
            btnTransakcije.Text = "Transkacije";
            btnTransakcije.UseVisualStyleBackColor = true;
            btnTransakcije.Click += btnTransakcije_Click;
            // 
            // btnKrediti
            // 
            btnKrediti.Location = new Point(171, 121);
            btnKrediti.Name = "btnKrediti";
            btnKrediti.Size = new Size(75, 23);
            btnKrediti.TabIndex = 3;
            btnKrediti.Text = "Krediti";
            btnKrediti.UseVisualStyleBackColor = true;
            btnKrediti.Click += btnKrediti_Click;
            // 
            // FinansijeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(407, 413);
            Controls.Add(btnKrediti);
            Controls.Add(btnTransakcije);
            Controls.Add(btnDepoziti);
            Controls.Add(btnKamate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FinansijeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Odsek za finansije";
            ResumeLayout(false);
        }

        #endregion

        private Button btnKamate;
        private Button btnDepoziti;
        private Button btnTransakcije;
        private Button btnKrediti;
    }
}