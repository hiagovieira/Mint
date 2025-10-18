namespace Project_Mint
{
    partial class ReportManuAssociation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportManuAssociation));
            this.listBoxEff = new System.Windows.Forms.ListBox();
            this.listBoxNonEff = new System.Windows.Forms.ListBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ColIdGraisseur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColLigneSection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMachComp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCompGraisseur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bLeft = new System.Windows.Forms.Button();
            this.bRight = new System.Windows.Forms.Button();
            this.lRecherche = new System.Windows.Forms.Label();
            this.txtRefreport = new System.Windows.Forms.TextBox();
            this.bSearch = new System.Windows.Forms.Button();
            this.lListEff = new System.Windows.Forms.Label();
            this.lListNonEff = new System.Windows.Forms.Label();
            this.bSave = new System.Windows.Forms.Button();
            this.reportViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.reportViewTableAdapter = new Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter();
            this.bRight2 = new System.Windows.Forms.Button();
            this.bLeft2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // listBoxEff
            // 
            resources.ApplyResources(this.listBoxEff, "listBoxEff");
            this.listBoxEff.FormattingEnabled = true;
            this.listBoxEff.Name = "listBoxEff";
            // 
            // listBoxNonEff
            // 
            resources.ApplyResources(this.listBoxNonEff, "listBoxNonEff");
            this.listBoxNonEff.FormattingEnabled = true;
            this.listBoxNonEff.Name = "listBoxNonEff";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColIdGraisseur,
            this.ColLigneSection,
            this.ColMachComp,
            this.ColCompGraisseur});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 24;
            // 
            // ColIdGraisseur
            // 
            resources.ApplyResources(this.ColIdGraisseur, "ColIdGraisseur");
            this.ColIdGraisseur.Name = "ColIdGraisseur";
            this.ColIdGraisseur.ReadOnly = true;
            // 
            // ColLigneSection
            // 
            resources.ApplyResources(this.ColLigneSection, "ColLigneSection");
            this.ColLigneSection.Name = "ColLigneSection";
            this.ColLigneSection.ReadOnly = true;
            // 
            // ColMachComp
            // 
            resources.ApplyResources(this.ColMachComp, "ColMachComp");
            this.ColMachComp.Name = "ColMachComp";
            this.ColMachComp.ReadOnly = true;
            // 
            // ColCompGraisseur
            // 
            resources.ApplyResources(this.ColCompGraisseur, "ColCompGraisseur");
            this.ColCompGraisseur.Name = "ColCompGraisseur";
            this.ColCompGraisseur.ReadOnly = true;
            // 
            // bLeft
            // 
            resources.ApplyResources(this.bLeft, "bLeft");
            this.bLeft.Name = "bLeft";
            this.bLeft.UseVisualStyleBackColor = true;
            this.bLeft.Click += new System.EventHandler(this.bLeft_Click);
            // 
            // bRight
            // 
            resources.ApplyResources(this.bRight, "bRight");
            this.bRight.Name = "bRight";
            this.bRight.UseVisualStyleBackColor = true;
            this.bRight.Click += new System.EventHandler(this.bRight_Click);
            // 
            // lRecherche
            // 
            resources.ApplyResources(this.lRecherche, "lRecherche");
            this.lRecherche.Name = "lRecherche";
            // 
            // txtRefreport
            // 
            resources.ApplyResources(this.txtRefreport, "txtRefreport");
            this.txtRefreport.Name = "txtRefreport";
            // 
            // bSearch
            // 
            resources.ApplyResources(this.bSearch, "bSearch");
            this.bSearch.Name = "bSearch";
            this.bSearch.UseVisualStyleBackColor = true;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // lListEff
            // 
            resources.ApplyResources(this.lListEff, "lListEff");
            this.lListEff.Name = "lListEff";
            // 
            // lListNonEff
            // 
            resources.ApplyResources(this.lListNonEff, "lListNonEff");
            this.lListNonEff.Name = "lListNonEff";
            // 
            // bSave
            // 
            resources.ApplyResources(this.bSave, "bSave");
            this.bSave.Name = "bSave";
            this.bSave.UseVisualStyleBackColor = true;
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // reportViewBindingSource
            // 
            this.reportViewBindingSource.DataMember = "ReportView";
            this.reportViewBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewTableAdapter
            // 
            this.reportViewTableAdapter.ClearBeforeFill = true;
            // 
            // bRight2
            // 
            resources.ApplyResources(this.bRight2, "bRight2");
            this.bRight2.Name = "bRight2";
            this.bRight2.UseVisualStyleBackColor = true;
            this.bRight2.Click += new System.EventHandler(this.bRight2_Click);
            // 
            // bLeft2
            // 
            resources.ApplyResources(this.bLeft2, "bLeft2");
            this.bLeft2.Name = "bLeft2";
            this.bLeft2.UseVisualStyleBackColor = true;
            this.bLeft2.Click += new System.EventHandler(this.bLeft2_Click);
            // 
            // ReportManuAssociation
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bLeft2);
            this.Controls.Add(this.bRight2);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.lListNonEff);
            this.Controls.Add(this.lListEff);
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.lRecherche);
            this.Controls.Add(this.txtRefreport);
            this.Controls.Add(this.bRight);
            this.Controls.Add(this.bLeft);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.listBoxNonEff);
            this.Controls.Add(this.listBoxEff);
            this.Name = "ReportManuAssociation";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ReportManuAssociation_FormClosing);
            this.Load += new System.EventHandler(this.ReportManuAssociation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxEff;
        private System.Windows.Forms.ListBox listBoxNonEff;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button bLeft;
        private System.Windows.Forms.Button bRight;
        private System.Windows.Forms.Label lRecherche;
        private System.Windows.Forms.TextBox txtRefreport;
        private System.Windows.Forms.Button bSearch;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource reportViewBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter reportViewTableAdapter;
        private System.Windows.Forms.Label lListEff;
        private System.Windows.Forms.Label lListNonEff;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdGraisseur;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColLigneSection;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMachComp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCompGraisseur;
        private System.Windows.Forms.Button bRight2;
        private System.Windows.Forms.Button bLeft2;
    }
}