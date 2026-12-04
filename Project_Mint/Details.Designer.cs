namespace Project_Mint
{
    partial class Details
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
            this.LTitre = new System.Windows.Forms.Label();
            this.txtListe = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // LTitre
            // 
            this.LTitre.AutoSize = true;
            this.LTitre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LTitre.Location = new System.Drawing.Point(12, 9);
            this.LTitre.Name = "LTitre";
            this.LTitre.Size = new System.Drawing.Size(45, 20);
            this.LTitre.TabIndex = 0;
            this.LTitre.Text = Project_Mint.Data.UiTranslation.Text("Titre", "Título");
            // 
            // txtListe
            // 
            this.txtListe.Location = new System.Drawing.Point(12, 58);
            this.txtListe.Multiline = true;
            this.txtListe.Name = "txtListe";
            this.txtListe.Size = new System.Drawing.Size(332, 100);
            this.txtListe.TabIndex = 1;
            // 
            // Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(356, 171);
            this.Controls.Add(this.txtListe);
            this.Controls.Add(this.LTitre);
            this.Name = "Details";
            this.ShowIcon = false;
            this.Text = Project_Mint.Data.UiTranslation.Text("Details", "Detalhes");
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LTitre;
        private System.Windows.Forms.TextBox txtListe;
    }
}
