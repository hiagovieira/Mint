namespace Project_Mint
{
    partial class RapportConsommations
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RapportConsommations));
            this.GraphCons = new ZedGraph.ZedGraphControl();
            this.LMois = new System.Windows.Forms.Label();
            this.cbbAnnee = new System.Windows.Forms.ComboBox();
            this.BImprimer = new System.Windows.Forms.Button();
            this.LListe = new System.Windows.Forms.Label();
            this.listMachines = new System.Windows.Forms.ListBox();
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.bSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // GraphCons
            // 
            resources.ApplyResources(this.GraphCons, "GraphCons");
            this.GraphCons.Name = "GraphCons";
            this.GraphCons.ScrollGrace = 0D;
            this.GraphCons.ScrollMaxX = 0D;
            this.GraphCons.ScrollMaxY = 0D;
            this.GraphCons.ScrollMaxY2 = 0D;
            this.GraphCons.ScrollMinX = 0D;
            this.GraphCons.ScrollMinY = 0D;
            this.GraphCons.ScrollMinY2 = 0D;
            // 
            // LMois
            // 
            resources.ApplyResources(this.LMois, "LMois");
            this.LMois.Name = "LMois";
            // 
            // cbbAnnee
            // 
            this.cbbAnnee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAnnee.FormattingEnabled = true;
            resources.ApplyResources(this.cbbAnnee, "cbbAnnee");
            this.cbbAnnee.Name = "cbbAnnee";
            this.cbbAnnee.SelectedIndexChanged += new System.EventHandler(this.cbbAnnee_SelectedIndexChanged);
            // 
            // BImprimer
            // 
            resources.ApplyResources(this.BImprimer, "BImprimer");
            this.BImprimer.BackColor = System.Drawing.Color.White;
            this.BImprimer.Name = "BImprimer";
            this.BImprimer.UseVisualStyleBackColor = false;
            // 
            // LListe
            // 
            resources.ApplyResources(this.LListe, "LListe");
            this.LListe.Name = "LListe";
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
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // bSearch
            // 
            this.bSearch.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bSearch, "bSearch");
            this.bSearch.Name = "bSearch";
            this.bSearch.UseVisualStyleBackColor = false;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // RapportConsommations
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.LListe);
            this.Controls.Add(this.listMachines);
            this.Controls.Add(this.BImprimer);
            this.Controls.Add(this.cbbAnnee);
            this.Controls.Add(this.LMois);
            this.Controls.Add(this.GraphCons);
            this.Name = "RapportConsommations";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RapportConsommations_FormClosing);
            this.Load += new System.EventHandler(this.RapportConsommations_Load);
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ZedGraph.ZedGraphControl GraphCons;
        private System.Windows.Forms.Label LMois;
        private System.Windows.Forms.ComboBox cbbAnnee;
        private System.Windows.Forms.Button BImprimer;
        private System.Windows.Forms.Label LListe;
        private System.Windows.Forms.ListBox listMachines;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private System.Windows.Forms.Button bSearch;
    }
}
