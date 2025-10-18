namespace Project_Mint
{
    partial class Machinery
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Machinery));
            this.TxtNomMachine = new System.Windows.Forms.TextBox();
            this.BokAjout = new System.Windows.Forms.Button();
            this.BAjouterMachine = new System.Windows.Forms.Button();
            this.BSupprimerMachine = new System.Windows.Forms.Button();
            this.BModifierMachine = new System.Windows.Forms.Button();
            this.TxtIdMachine = new System.Windows.Forms.TextBox();
            this.BCancelAjout = new System.Windows.Forms.Button();
            this.TxtNumMachine = new System.Windows.Forms.TextBox();
            this.TxtDescriptionMachine = new System.Windows.Forms.RichTextBox();
            this.BokSupprimer = new System.Windows.Forms.Button();
            this.BokModifier = new System.Windows.Forms.Button();
            this.BCancelSuppr = new System.Windows.Forms.Button();
            this.BCancelModif = new System.Windows.Forms.Button();
            this.LMachineID = new System.Windows.Forms.Label();
            this.LMachineName = new System.Windows.Forms.Label();
            this.LMachineDesc = new System.Windows.Forms.Label();
            this.LMachineNumber = new System.Windows.Forms.Label();
            this.LFacultatif = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.labelTitre = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.label7 = new System.Windows.Forms.Label();
            this.rbLvl0 = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rbLvl5 = new System.Windows.Forms.RadioButton();
            this.rbLvl4 = new System.Windows.Forms.RadioButton();
            this.rbLvl3 = new System.Windows.Forms.RadioButton();
            this.rbLvl2 = new System.Windows.Forms.RadioButton();
            this.rbLvl1 = new System.Windows.Forms.RadioButton();
            this.LNiveauDanger = new System.Windows.Forms.Label();
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.labelDescLigneSection = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // TxtNomMachine
            // 
            resources.ApplyResources(this.TxtNomMachine, "TxtNomMachine");
            this.TxtNomMachine.Name = "TxtNomMachine";
            // 
            // BokAjout
            // 
            this.BokAjout.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BokAjout, "BokAjout");
            this.BokAjout.Name = "BokAjout";
            this.BokAjout.UseVisualStyleBackColor = false;
            this.BokAjout.Click += new System.EventHandler(this.BokAjout_Click);
            // 
            // BAjouterMachine
            // 
            resources.ApplyResources(this.BAjouterMachine, "BAjouterMachine");
            this.BAjouterMachine.BackColor = System.Drawing.Color.White;
            this.BAjouterMachine.Name = "BAjouterMachine";
            this.BAjouterMachine.UseVisualStyleBackColor = false;
            this.BAjouterMachine.Click += new System.EventHandler(this.BAjouterMachine_Click);
            // 
            // BSupprimerMachine
            // 
            resources.ApplyResources(this.BSupprimerMachine, "BSupprimerMachine");
            this.BSupprimerMachine.BackColor = System.Drawing.Color.White;
            this.BSupprimerMachine.Name = "BSupprimerMachine";
            this.BSupprimerMachine.UseVisualStyleBackColor = false;
            this.BSupprimerMachine.Click += new System.EventHandler(this.BSupprimerMachine_Click);
            // 
            // BModifierMachine
            // 
            resources.ApplyResources(this.BModifierMachine, "BModifierMachine");
            this.BModifierMachine.BackColor = System.Drawing.Color.White;
            this.BModifierMachine.Name = "BModifierMachine";
            this.BModifierMachine.UseVisualStyleBackColor = false;
            this.BModifierMachine.Click += new System.EventHandler(this.BModifierMachine_Click);
            // 
            // TxtIdMachine
            // 
            resources.ApplyResources(this.TxtIdMachine, "TxtIdMachine");
            this.TxtIdMachine.Name = "TxtIdMachine";
            // 
            // BCancelAjout
            // 
            this.BCancelAjout.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BCancelAjout, "BCancelAjout");
            this.BCancelAjout.Name = "BCancelAjout";
            this.BCancelAjout.UseVisualStyleBackColor = false;
            this.BCancelAjout.Click += new System.EventHandler(this.BCancelAjout_Click);
            // 
            // TxtNumMachine
            // 
            resources.ApplyResources(this.TxtNumMachine, "TxtNumMachine");
            this.TxtNumMachine.Name = "TxtNumMachine";
            // 
            // TxtDescriptionMachine
            // 
            resources.ApplyResources(this.TxtDescriptionMachine, "TxtDescriptionMachine");
            this.TxtDescriptionMachine.Name = "TxtDescriptionMachine";
            // 
            // BokSupprimer
            // 
            this.BokSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BokSupprimer, "BokSupprimer");
            this.BokSupprimer.Name = "BokSupprimer";
            this.BokSupprimer.UseVisualStyleBackColor = false;
            this.BokSupprimer.Click += new System.EventHandler(this.BokSupprimer_Click);
            // 
            // BokModifier
            // 
            this.BokModifier.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BokModifier, "BokModifier");
            this.BokModifier.Name = "BokModifier";
            this.BokModifier.UseVisualStyleBackColor = false;
            this.BokModifier.Click += new System.EventHandler(this.BokModifier_Click);
            // 
            // BCancelSuppr
            // 
            this.BCancelSuppr.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BCancelSuppr, "BCancelSuppr");
            this.BCancelSuppr.Name = "BCancelSuppr";
            this.BCancelSuppr.UseVisualStyleBackColor = false;
            this.BCancelSuppr.Click += new System.EventHandler(this.BCancelSuppr_Click);
            // 
            // BCancelModif
            // 
            this.BCancelModif.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BCancelModif, "BCancelModif");
            this.BCancelModif.Name = "BCancelModif";
            this.BCancelModif.UseVisualStyleBackColor = false;
            this.BCancelModif.Click += new System.EventHandler(this.BCancelModif_Click);
            // 
            // LMachineID
            // 
            resources.ApplyResources(this.LMachineID, "LMachineID");
            this.LMachineID.Name = "LMachineID";
            // 
            // LMachineName
            // 
            resources.ApplyResources(this.LMachineName, "LMachineName");
            this.LMachineName.Name = "LMachineName";
            // 
            // LMachineDesc
            // 
            resources.ApplyResources(this.LMachineDesc, "LMachineDesc");
            this.LMachineDesc.Name = "LMachineDesc";
            // 
            // LMachineNumber
            // 
            resources.ApplyResources(this.LMachineNumber, "LMachineNumber");
            this.LMachineNumber.Name = "LMachineNumber";
            // 
            // LFacultatif
            // 
            resources.ApplyResources(this.LFacultatif, "LFacultatif");
            this.LFacultatif.Name = "LFacultatif";
            // 
            // labelTitre
            // 
            resources.ApplyResources(this.labelTitre, "labelTitre");
            this.labelTitre.Name = "labelTitre";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Project_Mint.Properties.Resources.keyring_dll_16_13;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // shapeContainer1
            // 
            resources.ApplyResources(this.shapeContainer1, "shapeContainer1");
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.TabStop = false;
            // 
            // lineShape1
            // 
            this.lineShape1.Name = "lineShape1";
            resources.ApplyResources(this.lineShape1, "lineShape1");
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // rbLvl0
            // 
            resources.ApplyResources(this.rbLvl0, "rbLvl0");
            this.rbLvl0.BackColor = System.Drawing.Color.Transparent;
            this.rbLvl0.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLvl0.Name = "rbLvl0";
            this.rbLvl0.TabStop = true;
            this.rbLvl0.UseVisualStyleBackColor = false;
            this.rbLvl0.CheckedChanged += new System.EventHandler(this.rbLvl0_CheckedChanged);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // rbLvl5
            // 
            resources.ApplyResources(this.rbLvl5, "rbLvl5");
            this.rbLvl5.BackColor = System.Drawing.Color.Transparent;
            this.rbLvl5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLvl5.Name = "rbLvl5";
            this.rbLvl5.TabStop = true;
            this.rbLvl5.UseVisualStyleBackColor = false;
            this.rbLvl5.CheckedChanged += new System.EventHandler(this.rbLvl5_CheckedChanged);
            // 
            // rbLvl4
            // 
            resources.ApplyResources(this.rbLvl4, "rbLvl4");
            this.rbLvl4.BackColor = System.Drawing.Color.Transparent;
            this.rbLvl4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLvl4.Name = "rbLvl4";
            this.rbLvl4.TabStop = true;
            this.rbLvl4.UseVisualStyleBackColor = false;
            this.rbLvl4.CheckedChanged += new System.EventHandler(this.rbLvl4_CheckedChanged);
            // 
            // rbLvl3
            // 
            resources.ApplyResources(this.rbLvl3, "rbLvl3");
            this.rbLvl3.BackColor = System.Drawing.Color.Transparent;
            this.rbLvl3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLvl3.Name = "rbLvl3";
            this.rbLvl3.TabStop = true;
            this.rbLvl3.UseVisualStyleBackColor = false;
            this.rbLvl3.CheckedChanged += new System.EventHandler(this.rbLvl3_CheckedChanged);
            // 
            // rbLvl2
            // 
            resources.ApplyResources(this.rbLvl2, "rbLvl2");
            this.rbLvl2.BackColor = System.Drawing.Color.Transparent;
            this.rbLvl2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLvl2.Name = "rbLvl2";
            this.rbLvl2.TabStop = true;
            this.rbLvl2.UseVisualStyleBackColor = false;
            this.rbLvl2.CheckedChanged += new System.EventHandler(this.rbLvl2_CheckedChanged);
            // 
            // rbLvl1
            // 
            resources.ApplyResources(this.rbLvl1, "rbLvl1");
            this.rbLvl1.BackColor = System.Drawing.Color.Transparent;
            this.rbLvl1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rbLvl1.Name = "rbLvl1";
            this.rbLvl1.TabStop = true;
            this.rbLvl1.UseVisualStyleBackColor = false;
            this.rbLvl1.CheckedChanged += new System.EventHandler(this.rbLvl1_CheckedChanged);
            // 
            // LNiveauDanger
            // 
            resources.ApplyResources(this.LNiveauDanger, "LNiveauDanger");
            this.LNiveauDanger.Name = "LNiveauDanger";
            // 
            // mACHINERYBindingSource
            // 
            this.mACHINERYBindingSource.DataMember = "MACHINERY";
            this.mACHINERYBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // labelDescLigneSection
            // 
            resources.ApplyResources(this.labelDescLigneSection, "labelDescLigneSection");
            this.labelDescLigneSection.BackColor = System.Drawing.Color.Transparent;
            this.labelDescLigneSection.Name = "labelDescLigneSection";
            // 
            // Machinery
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.labelDescLigneSection);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.rbLvl0);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbLvl5);
            this.Controls.Add(this.rbLvl4);
            this.Controls.Add(this.rbLvl3);
            this.Controls.Add(this.rbLvl2);
            this.Controls.Add(this.rbLvl1);
            this.Controls.Add(this.LNiveauDanger);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelTitre);
            this.Controls.Add(this.LFacultatif);
            this.Controls.Add(this.LMachineNumber);
            this.Controls.Add(this.LMachineDesc);
            this.Controls.Add(this.LMachineName);
            this.Controls.Add(this.LMachineID);
            this.Controls.Add(this.BCancelModif);
            this.Controls.Add(this.BCancelSuppr);
            this.Controls.Add(this.BokModifier);
            this.Controls.Add(this.BokSupprimer);
            this.Controls.Add(this.TxtDescriptionMachine);
            this.Controls.Add(this.TxtNumMachine);
            this.Controls.Add(this.BCancelAjout);
            this.Controls.Add(this.TxtIdMachine);
            this.Controls.Add(this.BModifierMachine);
            this.Controls.Add(this.BSupprimerMachine);
            this.Controls.Add(this.BAjouterMachine);
            this.Controls.Add(this.BokAjout);
            this.Controls.Add(this.TxtNomMachine);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Machinery";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Machinery_FormClosing);
            this.Load += new System.EventHandler(this.Machinery_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private System.Windows.Forms.TextBox TxtNomMachine;
        private System.Windows.Forms.Button BokAjout;
        private System.Windows.Forms.Button BAjouterMachine;
        private System.Windows.Forms.Button BSupprimerMachine;
        private System.Windows.Forms.Button BModifierMachine;
        private System.Windows.Forms.TextBox TxtIdMachine;
        private System.Windows.Forms.Button BCancelAjout;
        private System.Windows.Forms.TextBox TxtNumMachine;
        private System.Windows.Forms.RichTextBox TxtDescriptionMachine;
        private System.Windows.Forms.Button BokSupprimer;
        private System.Windows.Forms.Button BokModifier;
        private System.Windows.Forms.Button BCancelSuppr;
        private System.Windows.Forms.Button BCancelModif;
        private System.Windows.Forms.Label LMachineID;
        private System.Windows.Forms.Label LMachineName;
        private System.Windows.Forms.Label LMachineDesc;
        private System.Windows.Forms.Label LMachineNumber;
        private System.Windows.Forms.Label LFacultatif;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rbLvl0;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbLvl5;
        private System.Windows.Forms.RadioButton rbLvl4;
        private System.Windows.Forms.RadioButton rbLvl3;
        private System.Windows.Forms.RadioButton rbLvl2;
        private System.Windows.Forms.RadioButton rbLvl1;
        private System.Windows.Forms.Label LNiveauDanger;
        public System.Windows.Forms.Label labelTitre;
        private System.Windows.Forms.Label labelDescLigneSection;
    }
}