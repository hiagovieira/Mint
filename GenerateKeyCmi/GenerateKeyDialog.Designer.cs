namespace GenerateKeyCmi
{
    partial class GenerateKeyDialog
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.ReferenceLabel = new System.Windows.Forms.Label();
            this.LicenceLabel = new System.Windows.Forms.Label();
            this.ReferenceTextBox = new System.Windows.Forms.TextBox();
            this.LicenceTextBox = new System.Windows.Forms.TextBox();
            this.GenerateLicenceButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ExpiryDatePicker = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // ReferenceLabel
            // 
            this.ReferenceLabel.AutoSize = true;
            this.ReferenceLabel.Location = new System.Drawing.Point(27, 34);
            this.ReferenceLabel.Name = "ReferenceLabel";
            this.ReferenceLabel.Size = new System.Drawing.Size(78, 17);
            this.ReferenceLabel.TabIndex = 0;
            this.ReferenceLabel.Text = "Référence:";
            // 
            // LicenceLabel
            // 
            this.LicenceLabel.AutoSize = true;
            this.LicenceLabel.Location = new System.Drawing.Point(27, 112);
            this.LicenceLabel.Name = "LicenceLabel";
            this.LicenceLabel.Size = new System.Drawing.Size(61, 17);
            this.LicenceLabel.TabIndex = 5;
            this.LicenceLabel.Text = "Licence:";
            // 
            // ReferenceTextBox
            // 
            this.ReferenceTextBox.Location = new System.Drawing.Point(150, 29);
            this.ReferenceTextBox.Name = "ReferenceTextBox";
            this.ReferenceTextBox.Size = new System.Drawing.Size(237, 22);
            this.ReferenceTextBox.TabIndex = 1;
            // 
            // LicenceTextBox
            // 
            this.LicenceTextBox.Location = new System.Drawing.Point(150, 107);
            this.LicenceTextBox.Name = "LicenceTextBox";
            this.LicenceTextBox.ReadOnly = true;
            this.LicenceTextBox.Size = new System.Drawing.Size(359, 22);
            this.LicenceTextBox.TabIndex = 6;
            // 
            // GenerateLicenceButton
            // 
            this.GenerateLicenceButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenerateLicenceButton.Location = new System.Drawing.Point(406, 29);
            this.GenerateLicenceButton.Name = "GenerateLicenceButton";
            this.GenerateLicenceButton.Size = new System.Drawing.Size(103, 61);
            this.GenerateLicenceButton.TabIndex = 4;
            this.GenerateLicenceButton.Text = "Generate Licence";
            this.GenerateLicenceButton.UseVisualStyleBackColor = true;
            this.GenerateLicenceButton.Click += new System.EventHandler(this.GenerateLicenceButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Date d\'expiration:";
            // 
            // ExpiryDatePicker
            // 
            this.ExpiryDatePicker.Location = new System.Drawing.Point(150, 68);
            this.ExpiryDatePicker.Name = "ExpiryDatePicker";
            this.ExpiryDatePicker.Size = new System.Drawing.Size(237, 22);
            this.ExpiryDatePicker.TabIndex = 3;
            // 
            // GenerateKeyDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 164);
            this.Controls.Add(this.ExpiryDatePicker);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GenerateLicenceButton);
            this.Controls.Add(this.LicenceTextBox);
            this.Controls.Add(this.ReferenceTextBox);
            this.Controls.Add(this.LicenceLabel);
            this.Controls.Add(this.ReferenceLabel);
            this.Name = "GenerateKeyDialog";
            this.Text = "Licorne Key Generator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label ReferenceLabel;
        private System.Windows.Forms.Label LicenceLabel;
        private System.Windows.Forms.TextBox ReferenceTextBox;
        private System.Windows.Forms.TextBox LicenceTextBox;
        private System.Windows.Forms.Button GenerateLicenceButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker ExpiryDatePicker;
    }
}

