namespace Project_Mint
{
    partial class RapportNbrAnomalies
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RapportNbrAnomalies));
            this.cbbAnnee = new System.Windows.Forms.ComboBox();
            this.LAnnee = new System.Windows.Forms.Label();
            this.GraphNbrAnomalies = new ZedGraph.ZedGraphControl();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.cbbAnnee2 = new System.Windows.Forms.ComboBox();
            this.lAnneeAnomalie = new System.Windows.Forms.Label();
            this.cbbMois = new System.Windows.Forms.ComboBox();
            this.lMoisAnomalies = new System.Windows.Forms.Label();
            this.GraphTypeAnomalies = new ZedGraph.ZedGraphControl();
            this.BImprimer = new System.Windows.Forms.Button();
            this.lListe = new System.Windows.Forms.Label();
            this.listMachines = new System.Windows.Forms.ListBox();
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.bSearch = new System.Windows.Forms.Button();
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbAnnee
            // 
            this.cbbAnnee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAnnee.FormattingEnabled = true;
            resources.ApplyResources(this.cbbAnnee, "cbbAnnee");
            this.cbbAnnee.Name = "cbbAnnee";
            this.cbbAnnee.SelectedIndexChanged += new System.EventHandler(this.cbbAnnee_SelectedIndexChanged);
            // 
            // LAnnee
            // 
            resources.ApplyResources(this.LAnnee, "LAnnee");
            this.LAnnee.Name = "LAnnee";
            // 
            // GraphNbrAnomalies
            // 
            resources.ApplyResources(this.GraphNbrAnomalies, "GraphNbrAnomalies");
            this.GraphNbrAnomalies.Name = "GraphNbrAnomalies";
            this.GraphNbrAnomalies.ScrollGrace = 0D;
            this.GraphNbrAnomalies.ScrollMaxX = 0D;
            this.GraphNbrAnomalies.ScrollMaxY = 0D;
            this.GraphNbrAnomalies.ScrollMaxY2 = 0D;
            this.GraphNbrAnomalies.ScrollMinX = 0D;
            this.GraphNbrAnomalies.ScrollMinY = 0D;
            this.GraphNbrAnomalies.ScrollMinY2 = 0D;
            // 
            // tabControl1
            // 
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.GraphNbrAnomalies);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.cbbAnnee2);
            this.tabPage2.Controls.Add(this.lAnneeAnomalie);
            this.tabPage2.Controls.Add(this.cbbMois);
            this.tabPage2.Controls.Add(this.lMoisAnomalies);
            this.tabPage2.Controls.Add(this.GraphTypeAnomalies);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cbbAnnee2
            // 
            this.cbbAnnee2.FormattingEnabled = true;
            resources.ApplyResources(this.cbbAnnee2, "cbbAnnee2");
            this.cbbAnnee2.Name = "cbbAnnee2";
            // 
            // lAnneeAnomalie
            // 
            resources.ApplyResources(this.lAnneeAnomalie, "lAnneeAnomalie");
            this.lAnneeAnomalie.Name = "lAnneeAnomalie";
            // 
            // cbbMois
            // 
            this.cbbMois.FormattingEnabled = true;
            resources.ApplyResources(this.cbbMois, "cbbMois");
            this.cbbMois.Name = "cbbMois";
            // 
            // lMoisAnomalies
            // 
            resources.ApplyResources(this.lMoisAnomalies, "lMoisAnomalies");
            this.lMoisAnomalies.Name = "lMoisAnomalies";
            // 
            // GraphTypeAnomalies
            // 
            resources.ApplyResources(this.GraphTypeAnomalies, "GraphTypeAnomalies");
            this.GraphTypeAnomalies.Name = "GraphTypeAnomalies";
            this.GraphTypeAnomalies.ScrollGrace = 0D;
            this.GraphTypeAnomalies.ScrollMaxX = 0D;
            this.GraphTypeAnomalies.ScrollMaxY = 0D;
            this.GraphTypeAnomalies.ScrollMaxY2 = 0D;
            this.GraphTypeAnomalies.ScrollMinX = 0D;
            this.GraphTypeAnomalies.ScrollMinY = 0D;
            this.GraphTypeAnomalies.ScrollMinY2 = 0D;
            // 
            // BImprimer
            // 
            resources.ApplyResources(this.BImprimer, "BImprimer");
            this.BImprimer.BackColor = System.Drawing.Color.White;
            this.BImprimer.Name = "BImprimer";
            this.BImprimer.UseVisualStyleBackColor = false;
            // 
            // lListe
            // 
            resources.ApplyResources(this.lListe, "lListe");
            this.lListe.Name = "lListe";
            // 
            // listMachines
            // 
            this.listMachines.DataSource = this.mACHINERYBindingSource;
            this.listMachines.DisplayMember = "MachineName";
            this.listMachines.FormattingEnabled = true;
            resources.ApplyResources(this.listMachines, "listMachines");
            this.listMachines.Name = "listMachines";
            this.listMachines.ValueMember = "MachineID";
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
            // bSearch
            // 
            this.bSearch.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bSearch, "bSearch");
            this.bSearch.Name = "bSearch";
            this.bSearch.UseVisualStyleBackColor = false;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // RapportNbrAnomalies
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.lListe);
            this.Controls.Add(this.listMachines);
            this.Controls.Add(this.BImprimer);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.cbbAnnee);
            this.Controls.Add(this.LAnnee);
            this.Name = "RapportNbrAnomalies";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RapportNbrAnomalies_FormClosing);
            this.Load += new System.EventHandler(this.RapportNbrAnomalies_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbAnnee;
        private System.Windows.Forms.Label LAnnee;
        private ZedGraph.ZedGraphControl GraphNbrAnomalies;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private ZedGraph.ZedGraphControl GraphTypeAnomalies;
        private System.Windows.Forms.Button BImprimer;
        private System.Windows.Forms.Label lListe;
        private System.Windows.Forms.ListBox listMachines;
        private System.Windows.Forms.Button bSearch;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private System.Windows.Forms.ComboBox cbbMois;
        private System.Windows.Forms.Label lMoisAnomalies;
        private System.Windows.Forms.ComboBox cbbAnnee2;
        private System.Windows.Forms.Label lAnneeAnomalie;
        private System.Windows.Forms.Button button1;
    }
}
