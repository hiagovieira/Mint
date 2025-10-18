namespace Project_Mint
{
    partial class Components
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Components));
            this.cOMPONENTSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.cOMPONENTSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            this.BModifierComponents = new System.Windows.Forms.Button();
            this.BSupprimerComponents = new System.Windows.Forms.Button();
            this.BAjouterComponents = new System.Windows.Forms.Button();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.BCancelModif = new System.Windows.Forms.Button();
            this.BokModifier = new System.Windows.Forms.Button();
            this.TxtDescriptionComponent = new System.Windows.Forms.RichTextBox();
            this.TxtNumComponent = new System.Windows.Forms.TextBox();
            this.TxtIdComponent = new System.Windows.Forms.TextBox();
            this.LComponentID = new System.Windows.Forms.Label();
            this.LComponentDesc = new System.Windows.Forms.Label();
            this.LMachineName = new System.Windows.Forms.Label();
            this.LComponentName = new System.Windows.Forms.Label();
            this.CbbMachineList = new System.Windows.Forms.ComboBox();
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.bokAjouter = new System.Windows.Forms.Button();
            this.bokSupprimer = new System.Windows.Forms.Button();
            this.bCancelAjout = new System.Windows.Forms.Button();
            this.bCancelSupprimer = new System.Windows.Forms.Button();
            this.mACHINERYBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.TxtNumMachine = new System.Windows.Forms.TextBox();
            this.LNumMachine = new System.Windows.Forms.Label();
            this.LFacultatif = new System.Windows.Forms.Label();
            this.LEtoile = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.LNiveauDanger = new System.Windows.Forms.Label();
            this.rbLvl1 = new System.Windows.Forms.RadioButton();
            this.rbLvl2 = new System.Windows.Forms.RadioButton();
            this.rbLvl3 = new System.Windows.Forms.RadioButton();
            this.rbLvl4 = new System.Windows.Forms.RadioButton();
            this.rbLvl5 = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.rbLvl0 = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelTitre = new System.Windows.Forms.Label();
            this.labelNomMachineEquipement = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.cOMPONENTSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cOMPONENTSBindingSource
            // 
            this.cOMPONENTSBindingSource.DataMember = "COMPONENTS";
            this.cOMPONENTSBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cOMPONENTSTableAdapter
            // 
            this.cOMPONENTSTableAdapter.ClearBeforeFill = true;
            // 
            // BModifierComponents
            // 
            resources.ApplyResources(this.BModifierComponents, "BModifierComponents");
            this.BModifierComponents.BackColor = System.Drawing.Color.White;
            this.BModifierComponents.Name = "BModifierComponents";
            this.BModifierComponents.UseVisualStyleBackColor = false;
            this.BModifierComponents.Click += new System.EventHandler(this.BModifierComponents_Click);
            // 
            // BSupprimerComponents
            // 
            resources.ApplyResources(this.BSupprimerComponents, "BSupprimerComponents");
            this.BSupprimerComponents.BackColor = System.Drawing.Color.White;
            this.BSupprimerComponents.Name = "BSupprimerComponents";
            this.BSupprimerComponents.UseVisualStyleBackColor = false;
            this.BSupprimerComponents.Click += new System.EventHandler(this.BSupprimerComponents_Click);
            // 
            // BAjouterComponents
            // 
            resources.ApplyResources(this.BAjouterComponents, "BAjouterComponents");
            this.BAjouterComponents.BackColor = System.Drawing.Color.White;
            this.BAjouterComponents.Name = "BAjouterComponents";
            this.BAjouterComponents.UseVisualStyleBackColor = false;
            this.BAjouterComponents.Click += new System.EventHandler(this.BAjouterComponents_Click);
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
            // BCancelModif
            // 
            this.BCancelModif.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BCancelModif, "BCancelModif");
            this.BCancelModif.Name = "BCancelModif";
            this.BCancelModif.UseVisualStyleBackColor = false;
            this.BCancelModif.Click += new System.EventHandler(this.BCancelModif_Click);
            // 
            // BokModifier
            // 
            this.BokModifier.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BokModifier, "BokModifier");
            this.BokModifier.Name = "BokModifier";
            this.BokModifier.UseVisualStyleBackColor = false;
            this.BokModifier.Click += new System.EventHandler(this.BokModifier_Click);
            // 
            // TxtDescriptionComponent
            // 
            resources.ApplyResources(this.TxtDescriptionComponent, "TxtDescriptionComponent");
            this.TxtDescriptionComponent.Name = "TxtDescriptionComponent";
            // 
            // TxtNumComponent
            // 
            resources.ApplyResources(this.TxtNumComponent, "TxtNumComponent");
            this.TxtNumComponent.Name = "TxtNumComponent";
            // 
            // TxtIdComponent
            // 
            resources.ApplyResources(this.TxtIdComponent, "TxtIdComponent");
            this.TxtIdComponent.Name = "TxtIdComponent";
            // 
            // LComponentID
            // 
            resources.ApplyResources(this.LComponentID, "LComponentID");
            this.LComponentID.Name = "LComponentID";
            // 
            // LComponentDesc
            // 
            resources.ApplyResources(this.LComponentDesc, "LComponentDesc");
            this.LComponentDesc.Name = "LComponentDesc";
            // 
            // LMachineName
            // 
            resources.ApplyResources(this.LMachineName, "LMachineName");
            this.LMachineName.Name = "LMachineName";
            // 
            // LComponentName
            // 
            resources.ApplyResources(this.LComponentName, "LComponentName");
            this.LComponentName.Name = "LComponentName";
            // 
            // CbbMachineList
            // 
            this.CbbMachineList.DataSource = this.mACHINERYBindingSource;
            this.CbbMachineList.DisplayMember = "MachineName";
            this.CbbMachineList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbbMachineList.FormattingEnabled = true;
            resources.ApplyResources(this.CbbMachineList, "CbbMachineList");
            this.CbbMachineList.Name = "CbbMachineList";
            this.CbbMachineList.ValueMember = "MachineID";
            this.CbbMachineList.SelectedIndexChanged += new System.EventHandler(this.CbbMachineList_SelectedIndexChanged);
            // 
            // mACHINERYBindingSource
            // 
            this.mACHINERYBindingSource.DataMember = "MACHINERY";
            this.mACHINERYBindingSource.DataSource = this.mINTDataSet;
            // 
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // bokAjouter
            // 
            this.bokAjouter.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bokAjouter, "bokAjouter");
            this.bokAjouter.Name = "bokAjouter";
            this.bokAjouter.UseVisualStyleBackColor = false;
            this.bokAjouter.Click += new System.EventHandler(this.bokAjouter_Click);
            // 
            // bokSupprimer
            // 
            this.bokSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bokSupprimer, "bokSupprimer");
            this.bokSupprimer.Name = "bokSupprimer";
            this.bokSupprimer.UseVisualStyleBackColor = false;
            this.bokSupprimer.Click += new System.EventHandler(this.bokSupprimer_Click);
            // 
            // bCancelAjout
            // 
            this.bCancelAjout.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancelAjout, "bCancelAjout");
            this.bCancelAjout.Name = "bCancelAjout";
            this.bCancelAjout.UseVisualStyleBackColor = false;
            this.bCancelAjout.Click += new System.EventHandler(this.bCancelAjout_Click);
            // 
            // bCancelSupprimer
            // 
            this.bCancelSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancelSupprimer, "bCancelSupprimer");
            this.bCancelSupprimer.Name = "bCancelSupprimer";
            this.bCancelSupprimer.UseVisualStyleBackColor = false;
            this.bCancelSupprimer.Click += new System.EventHandler(this.bCancelSupprimer_Click);
            // 
            // mACHINERYBindingSource1
            // 
            this.mACHINERYBindingSource1.DataMember = "MACHINERY";
            this.mACHINERYBindingSource1.DataSource = this.mINTDataSet;
            // 
            // TxtNumMachine
            // 
            resources.ApplyResources(this.TxtNumMachine, "TxtNumMachine");
            this.TxtNumMachine.Name = "TxtNumMachine";
            // 
            // LNumMachine
            // 
            resources.ApplyResources(this.LNumMachine, "LNumMachine");
            this.LNumMachine.Name = "LNumMachine";
            // 
            // LFacultatif
            // 
            resources.ApplyResources(this.LFacultatif, "LFacultatif");
            this.LFacultatif.Name = "LFacultatif";
            // 
            // LEtoile
            // 
            resources.ApplyResources(this.LEtoile, "LEtoile");
            this.LEtoile.Name = "LEtoile";
            // 
            // LNiveauDanger
            // 
            resources.ApplyResources(this.LNiveauDanger, "LNiveauDanger");
            this.LNiveauDanger.Name = "LNiveauDanger";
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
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
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // labelTitre
            // 
            resources.ApplyResources(this.labelTitre, "labelTitre");
            this.labelTitre.Name = "labelTitre";
            // 
            // labelNomMachineEquipement
            // 
            resources.ApplyResources(this.labelNomMachineEquipement, "labelNomMachineEquipement");
            this.labelNomMachineEquipement.BackColor = System.Drawing.Color.Transparent;
            this.labelNomMachineEquipement.Name = "labelNomMachineEquipement";
            // 
            // Components
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.labelNomMachineEquipement);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelTitre);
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
            this.Controls.Add(this.LEtoile);
            this.Controls.Add(this.LFacultatif);
            this.Controls.Add(this.TxtNumMachine);
            this.Controls.Add(this.LNumMachine);
            this.Controls.Add(this.bCancelSupprimer);
            this.Controls.Add(this.bCancelAjout);
            this.Controls.Add(this.bokSupprimer);
            this.Controls.Add(this.bokAjouter);
            this.Controls.Add(this.CbbMachineList);
            this.Controls.Add(this.BCancelModif);
            this.Controls.Add(this.BokModifier);
            this.Controls.Add(this.TxtDescriptionComponent);
            this.Controls.Add(this.TxtNumComponent);
            this.Controls.Add(this.TxtIdComponent);
            this.Controls.Add(this.LComponentID);
            this.Controls.Add(this.LComponentDesc);
            this.Controls.Add(this.LMachineName);
            this.Controls.Add(this.LComponentName);
            this.Controls.Add(this.BModifierComponents);
            this.Controls.Add(this.BSupprimerComponents);
            this.Controls.Add(this.BAjouterComponents);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Components";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Components_FormClosing);
            this.Load += new System.EventHandler(this.Components_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cOMPONENTSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource cOMPONENTSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter cOMPONENTSTableAdapter;
        private System.Windows.Forms.Button BModifierComponents;
        private System.Windows.Forms.Button BSupprimerComponents;
        private System.Windows.Forms.Button BAjouterComponents;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.Button BCancelModif;
        private System.Windows.Forms.Button BokModifier;
        private System.Windows.Forms.RichTextBox TxtDescriptionComponent;
        private System.Windows.Forms.TextBox TxtNumComponent;
        private System.Windows.Forms.TextBox TxtIdComponent;
        private System.Windows.Forms.Label LComponentID;
        private System.Windows.Forms.Label LComponentDesc;
        private System.Windows.Forms.Label LMachineName;
        private System.Windows.Forms.Label LComponentName;
        private System.Windows.Forms.ComboBox CbbMachineList;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private System.Windows.Forms.Button bokAjouter;
        private System.Windows.Forms.Button bokSupprimer;
        private System.Windows.Forms.Button bCancelAjout;
        private System.Windows.Forms.Button bCancelSupprimer;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource1;
        private System.Windows.Forms.TextBox TxtNumMachine;
        private System.Windows.Forms.Label LNumMachine;
        private System.Windows.Forms.Label LFacultatif;
        private System.Windows.Forms.Label LEtoile;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.Label LNiveauDanger;
        private System.Windows.Forms.RadioButton rbLvl1;
        private System.Windows.Forms.RadioButton rbLvl2;
        private System.Windows.Forms.RadioButton rbLvl3;
        private System.Windows.Forms.RadioButton rbLvl4;
        private System.Windows.Forms.RadioButton rbLvl5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rbLvl0;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        public System.Windows.Forms.Label labelTitre;
        private System.Windows.Forms.Label labelNomMachineEquipement;
    }
}
