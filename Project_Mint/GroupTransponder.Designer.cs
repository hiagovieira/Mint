namespace Project_Mint
{
    partial class GroupTransponder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GroupTransponder));
            this.BModifierGroupe = new System.Windows.Forms.Button();
            this.BSupprimerGroupe = new System.Windows.Forms.Button();
            this.BAjouterGroupe = new System.Windows.Forms.Button();
            this.gROUPTRANSPONDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.gROUP_TRANSPONDERSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            this.TxtIdRoute = new System.Windows.Forms.TextBox();
            this.LGroupID = new System.Windows.Forms.Label();
            this.TxtNomGroup = new System.Windows.Forms.TextBox();
            this.LNomGroupe = new System.Windows.Forms.Label();
            this.TxtNumLubrifiant = new System.Windows.Forms.TextBox();
            this.LNumLub = new System.Windows.Forms.Label();
            this.LListMachine = new System.Windows.Forms.Label();
            this.LNomLub = new System.Windows.Forms.Label();
            this.bCancelSupprimer = new System.Windows.Forms.Button();
            this.bCancelAjout = new System.Windows.Forms.Button();
            this.bokSupprimer = new System.Windows.Forms.Button();
            this.bokAjouter = new System.Windows.Forms.Button();
            this.BCancelModif = new System.Windows.Forms.Button();
            this.BokModifier = new System.Windows.Forms.Button();
            this.lUBRICANTSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.nIPPLESBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lUBRICANTSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.nIPPLESTableAdapter = new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
            this.cbbNomLubrifiant = new System.Windows.Forms.ComboBox();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.cbbEtatMachine = new System.Windows.Forms.ComboBox();
            this.LEtatMachine = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelTitre = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.bChangeGroup = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.checkedListBoxMachine = new System.Windows.Forms.CheckedListBox();
            this.bDesactiveConfig = new System.Windows.Forms.Button();
            this.bActiverConfig = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gROUPTRANSPONDERSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lUBRICANTSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nIPPLESBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // BModifierGroupe
            // 
            resources.ApplyResources(this.BModifierGroupe, "BModifierGroupe");
            this.BModifierGroupe.BackColor = System.Drawing.Color.White;
            this.BModifierGroupe.Name = "BModifierGroupe";
            this.BModifierGroupe.UseVisualStyleBackColor = false;
            this.BModifierGroupe.Click += new System.EventHandler(this.BModifierGroupe_Click);
            // 
            // BSupprimerGroupe
            // 
            resources.ApplyResources(this.BSupprimerGroupe, "BSupprimerGroupe");
            this.BSupprimerGroupe.BackColor = System.Drawing.Color.White;
            this.BSupprimerGroupe.Name = "BSupprimerGroupe";
            this.BSupprimerGroupe.UseVisualStyleBackColor = false;
            this.BSupprimerGroupe.Click += new System.EventHandler(this.BSupprimerGroupe_Click);
            // 
            // BAjouterGroupe
            // 
            resources.ApplyResources(this.BAjouterGroupe, "BAjouterGroupe");
            this.BAjouterGroupe.BackColor = System.Drawing.Color.White;
            this.BAjouterGroupe.Name = "BAjouterGroupe";
            this.BAjouterGroupe.UseVisualStyleBackColor = false;
            this.BAjouterGroupe.Click += new System.EventHandler(this.BAjouterGroupe_Click);
            // 
            // gROUPTRANSPONDERSBindingSource
            // 
            this.gROUPTRANSPONDERSBindingSource.DataMember = "GROUP_TRANSPONDERS";
            this.gROUPTRANSPONDERSBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gROUP_TRANSPONDERSTableAdapter
            // 
            this.gROUP_TRANSPONDERSTableAdapter.ClearBeforeFill = true;
            // 
            // TxtIdRoute
            // 
            resources.ApplyResources(this.TxtIdRoute, "TxtIdRoute");
            this.TxtIdRoute.Name = "TxtIdRoute";
            // 
            // LGroupID
            // 
            resources.ApplyResources(this.LGroupID, "LGroupID");
            this.LGroupID.Name = "LGroupID";
            // 
            // TxtNomGroup
            // 
            resources.ApplyResources(this.TxtNomGroup, "TxtNomGroup");
            this.TxtNomGroup.Name = "TxtNomGroup";
            // 
            // LNomGroupe
            // 
            resources.ApplyResources(this.LNomGroupe, "LNomGroupe");
            this.LNomGroupe.Name = "LNomGroupe";
            // 
            // TxtNumLubrifiant
            // 
            resources.ApplyResources(this.TxtNumLubrifiant, "TxtNumLubrifiant");
            this.TxtNumLubrifiant.Name = "TxtNumLubrifiant";
            // 
            // LNumLub
            // 
            resources.ApplyResources(this.LNumLub, "LNumLub");
            this.LNumLub.Name = "LNumLub";
            // 
            // LListMachine
            // 
            resources.ApplyResources(this.LListMachine, "LListMachine");
            this.LListMachine.Name = "LListMachine";
            // 
            // LNomLub
            // 
            resources.ApplyResources(this.LNomLub, "LNomLub");
            this.LNomLub.Name = "LNomLub";
            // 
            // bCancelSupprimer
            // 
            this.bCancelSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancelSupprimer, "bCancelSupprimer");
            this.bCancelSupprimer.Name = "bCancelSupprimer";
            this.bCancelSupprimer.UseVisualStyleBackColor = false;
            this.bCancelSupprimer.Click += new System.EventHandler(this.bCancelSupprimer_Click);
            // 
            // bCancelAjout
            // 
            this.bCancelAjout.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancelAjout, "bCancelAjout");
            this.bCancelAjout.Name = "bCancelAjout";
            this.bCancelAjout.UseVisualStyleBackColor = false;
            this.bCancelAjout.Click += new System.EventHandler(this.bCancelAjout_Click);
            // 
            // bokSupprimer
            // 
            this.bokSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bokSupprimer, "bokSupprimer");
            this.bokSupprimer.Name = "bokSupprimer";
            this.bokSupprimer.UseVisualStyleBackColor = false;
            this.bokSupprimer.Click += new System.EventHandler(this.bokSupprimer_Click);
            // 
            // bokAjouter
            // 
            this.bokAjouter.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bokAjouter, "bokAjouter");
            this.bokAjouter.Name = "bokAjouter";
            this.bokAjouter.UseVisualStyleBackColor = false;
            this.bokAjouter.Click += new System.EventHandler(this.bokAjouter_Click);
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
            // lUBRICANTSBindingSource
            // 
            this.lUBRICANTSBindingSource.DataMember = "LUBRICANTS";
            this.lUBRICANTSBindingSource.DataSource = this.mINTDataSet;
            // 
            // mACHINERYBindingSource
            // 
            this.mACHINERYBindingSource.DataMember = "MACHINERY";
            this.mACHINERYBindingSource.DataSource = this.mINTDataSet;
            // 
            // nIPPLESBindingSource
            // 
            this.nIPPLESBindingSource.DataMember = "NIPPLES";
            this.nIPPLESBindingSource.DataSource = this.mINTDataSet;
            // 
            // lUBRICANTSTableAdapter
            // 
            this.lUBRICANTSTableAdapter.ClearBeforeFill = true;
            // 
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // nIPPLESTableAdapter
            // 
            this.nIPPLESTableAdapter.ClearBeforeFill = true;
            // 
            // cbbNomLubrifiant
            // 
            this.cbbNomLubrifiant.DataSource = this.lUBRICANTSBindingSource;
            this.cbbNomLubrifiant.DisplayMember = "LubricantName";
            this.cbbNomLubrifiant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbNomLubrifiant.FormattingEnabled = true;
            resources.ApplyResources(this.cbbNomLubrifiant, "cbbNomLubrifiant");
            this.cbbNomLubrifiant.Name = "cbbNomLubrifiant";
            this.cbbNomLubrifiant.ValueMember = "LubricantID";
            this.cbbNomLubrifiant.SelectedIndexChanged += new System.EventHandler(this.cbbNomLubrifiant_SelectedIndexChanged);
            // 
            // cbbEtatMachine
            // 
            this.cbbEtatMachine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbEtatMachine.FormattingEnabled = true;
            this.cbbEtatMachine.Items.AddRange(new object[] {
            resources.GetString("cbbEtatMachine.Items"),
            resources.GetString("cbbEtatMachine.Items1")});
            resources.ApplyResources(this.cbbEtatMachine, "cbbEtatMachine");
            this.cbbEtatMachine.Name = "cbbEtatMachine";
            // 
            // LEtatMachine
            // 
            resources.ApplyResources(this.LEtatMachine, "LEtatMachine");
            this.LEtatMachine.Name = "LEtatMachine";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Project_Mint.Properties.Resources.Sys_Workgroup_128;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // labelTitre
            // 
            resources.ApplyResources(this.labelTitre, "labelTitre");
            this.labelTitre.Name = "labelTitre";
            // 
            // lineShape1
            // 
            this.lineShape1.Name = "lineShape1";
            resources.ApplyResources(this.lineShape1, "lineShape1");
            // 
            // shapeContainer1
            // 
            resources.ApplyResources(this.shapeContainer1, "shapeContainer1");
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.TabStop = false;
            // 
            // bChangeGroup
            // 
            this.bChangeGroup.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bChangeGroup, "bChangeGroup");
            this.bChangeGroup.Name = "bChangeGroup";
            this.bChangeGroup.UseVisualStyleBackColor = false;
            this.bChangeGroup.Click += new System.EventHandler(this.bChangeGroup_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // checkedListBoxMachine
            // 
            this.checkedListBoxMachine.FormattingEnabled = true;
            resources.ApplyResources(this.checkedListBoxMachine, "checkedListBoxMachine");
            this.checkedListBoxMachine.Name = "checkedListBoxMachine";
            // 
            // bDesactiveConfig
            // 
            this.bDesactiveConfig.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bDesactiveConfig, "bDesactiveConfig");
            this.bDesactiveConfig.Name = "bDesactiveConfig";
            this.bDesactiveConfig.UseVisualStyleBackColor = false;
            this.bDesactiveConfig.Click += new System.EventHandler(this.bDesactiveConfig_Click);
            // 
            // bActiverConfig
            // 
            this.bActiverConfig.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bActiverConfig, "bActiverConfig");
            this.bActiverConfig.Name = "bActiverConfig";
            this.bActiverConfig.UseVisualStyleBackColor = false;
            this.bActiverConfig.Click += new System.EventHandler(this.bActiverConfig_Click);
            // 
            // GroupTransponder
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bDesactiveConfig);
            this.Controls.Add(this.bActiverConfig);
            this.Controls.Add(this.checkedListBoxMachine);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.bChangeGroup);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelTitre);
            this.Controls.Add(this.cbbEtatMachine);
            this.Controls.Add(this.LEtatMachine);
            this.Controls.Add(this.cbbNomLubrifiant);
            this.Controls.Add(this.bCancelSupprimer);
            this.Controls.Add(this.bCancelAjout);
            this.Controls.Add(this.bokSupprimer);
            this.Controls.Add(this.bokAjouter);
            this.Controls.Add(this.BCancelModif);
            this.Controls.Add(this.BokModifier);
            this.Controls.Add(this.LNomLub);
            this.Controls.Add(this.LListMachine);
            this.Controls.Add(this.TxtNumLubrifiant);
            this.Controls.Add(this.LNumLub);
            this.Controls.Add(this.TxtNomGroup);
            this.Controls.Add(this.LNomGroupe);
            this.Controls.Add(this.TxtIdRoute);
            this.Controls.Add(this.LGroupID);
            this.Controls.Add(this.BModifierGroupe);
            this.Controls.Add(this.BSupprimerGroupe);
            this.Controls.Add(this.BAjouterGroupe);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "GroupTransponder";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GroupTransponder_FormClosing);
            this.Load += new System.EventHandler(this.GroupTransponder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gROUPTRANSPONDERSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lUBRICANTSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nIPPLESBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BModifierGroupe;
        private System.Windows.Forms.Button BSupprimerGroupe;
        private System.Windows.Forms.Button BAjouterGroupe;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource gROUPTRANSPONDERSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter gROUP_TRANSPONDERSTableAdapter;
        private System.Windows.Forms.TextBox TxtIdRoute;
        private System.Windows.Forms.Label LGroupID;
        private System.Windows.Forms.TextBox TxtNomGroup;
        private System.Windows.Forms.Label LNomGroupe;
        private System.Windows.Forms.TextBox TxtNumLubrifiant;
        private System.Windows.Forms.Label LNumLub;
        private System.Windows.Forms.Label LListMachine;
        private System.Windows.Forms.Label LNomLub;
        private System.Windows.Forms.Button bCancelSupprimer;
        private System.Windows.Forms.Button bCancelAjout;
        private System.Windows.Forms.Button bokSupprimer;
        private System.Windows.Forms.Button bokAjouter;
        private System.Windows.Forms.Button BCancelModif;
        private System.Windows.Forms.Button BokModifier;
        private System.Windows.Forms.BindingSource lUBRICANTSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter lUBRICANTSTableAdapter;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private System.Windows.Forms.BindingSource nIPPLESBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter nIPPLESTableAdapter;
        private System.Windows.Forms.ComboBox cbbNomLubrifiant;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.ComboBox cbbEtatMachine;
        private System.Windows.Forms.Label LEtatMachine;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.Button bChangeGroup;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox checkedListBoxMachine;
        private System.Windows.Forms.Button bDesactiveConfig;
        private System.Windows.Forms.Button bActiverConfig;
        public System.Windows.Forms.Label labelTitre;
    }
}