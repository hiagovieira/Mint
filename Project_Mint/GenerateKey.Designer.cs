namespace Project_Mint
{
    partial class GenerateKey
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerateKey));
            this.txtNewLicence = new System.Windows.Forms.TextBox();
            this.labelNouvelCle = new System.Windows.Forms.Label();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.bSaveLicence = new System.Windows.Forms.Button();
            this.btSendMail = new System.Windows.Forms.Button();
            this.btAffReference = new System.Windows.Forms.Button();
            this.txtRef = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtNewLicence
            // 
            this.txtNewLicence.Location = new System.Drawing.Point(259, 168);
            this.txtNewLicence.Multiline = true;
            this.txtNewLicence.Name = "txtNewLicence";
            this.txtNewLicence.Size = new System.Drawing.Size(297, 51);
            this.txtNewLicence.TabIndex = 4;
            // 
            // labelNouvelCle
            // 
            this.labelNouvelCle.AutoSize = true;
            this.labelNouvelCle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNouvelCle.Location = new System.Drawing.Point(17, 171);
            this.labelNouvelCle.Name = "labelNouvelCle";
            this.labelNouvelCle.Size = new System.Drawing.Size(236, 13);
            this.labelNouvelCle.TabIndex = 3;
            this.labelNouvelCle.Text = Project_Mint.Data.UiTranslation.Text("Encodage de la nouvelle clé de licence:", "Insira a nova chave de licença:");
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.Size = new System.Drawing.Size(604, 298);
            this.shapeContainer1.TabIndex = 6;
            this.shapeContainer1.TabStop = false;
            // 
            // lineShape1
            // 
            this.lineShape1.Name = "lineShape1";
            this.lineShape1.X1 = 35;
            this.lineShape1.X2 = 561;
            this.lineShape1.Y1 = 130;
            this.lineShape1.Y2 = 130;
            // 
            // bSaveLicence
            // 
            this.bSaveLicence.BackColor = System.Drawing.Color.White;
            this.bSaveLicence.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bSaveLicence.Image = ((System.Drawing.Image)(resources.GetObject("bSaveLicence.Image")));
            this.bSaveLicence.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bSaveLicence.Location = new System.Drawing.Point(153, 240);
            this.bSaveLicence.Name = "bSaveLicence";
            this.bSaveLicence.Size = new System.Drawing.Size(265, 46);
            this.bSaveLicence.TabIndex = 5;
            this.bSaveLicence.Text = Project_Mint.Data.UiTranslation.Text("Enregistrement de la clé de licence", "Salvar chave de licença");
            this.bSaveLicence.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.bSaveLicence.UseVisualStyleBackColor = false;
            this.bSaveLicence.Click += new System.EventHandler(this.bSaveLicence_Click);
            // 
            // btSendMail
            // 
            this.btSendMail.BackColor = System.Drawing.Color.White;
            this.btSendMail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSendMail.Image = ((System.Drawing.Image)(resources.GetObject("btSendMail.Image")));
            this.btSendMail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btSendMail.Location = new System.Drawing.Point(20, 8);
            this.btSendMail.Name = "btSendMail";
            this.btSendMail.Size = new System.Drawing.Size(265, 51);
            this.btSendMail.TabIndex = 2;
            this.btSendMail.Text = Project_Mint.Data.UiTranslation.Text("Envoyer une demande par E-Mail", "Enviar solicitação por e-mail");
            this.btSendMail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btSendMail.UseVisualStyleBackColor = false;
            this.btSendMail.Click += new System.EventHandler(this.bSendMail_Click);
            // 
            // btAffReference
            // 
            this.btAffReference.BackColor = System.Drawing.Color.White;
            this.btAffReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAffReference.Image = ((System.Drawing.Image)(resources.GetObject("btAffReference.Image")));
            this.btAffReference.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAffReference.Location = new System.Drawing.Point(291, 8);
            this.btAffReference.Name = "btAffReference";
            this.btAffReference.Size = new System.Drawing.Size(265, 51);
            this.btAffReference.TabIndex = 7;
            this.btAffReference.Text = Project_Mint.Data.UiTranslation.Text("Afficher la référence", "Mostrar referência");
            this.btAffReference.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAffReference.UseVisualStyleBackColor = false;
            this.btAffReference.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtRef
            // 
            this.txtRef.Location = new System.Drawing.Point(328, 66);
            this.txtRef.Multiline = true;
            this.txtRef.Name = "txtRef";
            this.txtRef.Size = new System.Drawing.Size(228, 51);
            this.txtRef.TabIndex = 8;
            this.txtRef.Visible = false;
            // 
            // GenerateKey
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(604, 298);
            this.Controls.Add(this.txtRef);
            this.Controls.Add(this.btAffReference);
            this.Controls.Add(this.bSaveLicence);
            this.Controls.Add(this.txtNewLicence);
            this.Controls.Add(this.labelNouvelCle);
            this.Controls.Add(this.btSendMail);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "GenerateKey";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = Project_Mint.Data.UiTranslation.Text("Demande de clé de licence", "Solicitação de chave de licença");
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GenerateKey_FormClosing);
            this.Load += new System.EventHandler(this.GenerateKey_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btSendMail;
        private System.Windows.Forms.TextBox txtNewLicence;
        private System.Windows.Forms.Label labelNouvelCle;
        private System.Windows.Forms.Button bSaveLicence;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private System.Windows.Forms.Button btAffReference;
        private System.Windows.Forms.TextBox txtRef;
    }
}
