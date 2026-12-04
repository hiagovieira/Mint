namespace Project_Mint
{
    partial class Analyse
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Analyse));
            this.LListe = new System.Windows.Forms.Label();
            this.dtDebut = new System.Windows.Forms.DateTimePicker();
            this.dtFin = new System.Windows.Forms.DateTimePicker();
            this.LDateDu = new System.Windows.Forms.Label();
            this.LDateAu = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageQuantite = new System.Windows.Forms.TabPage();
            this.GraphQuantite = new ZedGraph.ZedGraphControl();
            this.tabPagePression = new System.Windows.Forms.TabPage();
            this.GraphPression = new ZedGraph.ZedGraphControl();
            this.tabAnomalie = new System.Windows.Forms.TabPage();
            this.GraphAnomalies = new ZedGraph.ZedGraphControl();
            this.dataGridViewDetails = new System.Windows.Forms.DataGridView();
            this.ColMachName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColComp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNipple = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQtyInj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQtyRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTolGraisse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPressMes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPressRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTolPression = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQtyFuite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQtyBouch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColLubDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDurreGraiss = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPlannedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFrequence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAnomalie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdError = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRemarque = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColLubName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRFID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdErrorDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColStatutMach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdComp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdLub = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdReport = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNbrConnect = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNomGraisseur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdHist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdMach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdNippleDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hISTORYBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.listBoxMachinery = new System.Windows.Forms.CheckedListBox();
            this.ListBoxTmp = new System.Windows.Forms.ListBox();
            this.dataGridViewHist = new System.Windows.Forms.DataGridView();
            this.bVisuPDM = new System.Windows.Forms.Button();
            this.bMinusDetail = new System.Windows.Forms.Button();
            this.bDesactiveConfig = new System.Windows.Forms.Button();
            this.bActiverConfig = new System.Windows.Forms.Button();
            this.bMoreDetails = new System.Windows.Forms.Button();
            this.bSearch = new System.Windows.Forms.Button();
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hISTORYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hISTORYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.tabControl1.SuspendLayout();
            this.tabPageQuantite.SuspendLayout();
            this.tabPagePression.SuspendLayout();
            this.tabAnomalie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // LListe
            // 
            resources.ApplyResources(this.LListe, "LListe");
            this.LListe.Name = "LListe";
            // 
            // dtDebut
            // 
            resources.ApplyResources(this.dtDebut, "dtDebut");
            this.dtDebut.Name = "dtDebut";
            // 
            // dtFin
            // 
            resources.ApplyResources(this.dtFin, "dtFin");
            this.dtFin.Name = "dtFin";
            // 
            // LDateDu
            // 
            resources.ApplyResources(this.LDateDu, "LDateDu");
            this.LDateDu.Name = "LDateDu";
            // 
            // LDateAu
            // 
            resources.ApplyResources(this.LDateAu, "LDateAu");
            this.LDateAu.Name = "LDateAu";
            // 
            // tabControl1
            // 
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Controls.Add(this.tabPageQuantite);
            this.tabControl1.Controls.Add(this.tabPagePression);
            this.tabControl1.Controls.Add(this.tabAnomalie);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPageQuantite
            // 
            this.tabPageQuantite.Controls.Add(this.GraphQuantite);
            resources.ApplyResources(this.tabPageQuantite, "tabPageQuantite");
            this.tabPageQuantite.Name = "tabPageQuantite";
            this.tabPageQuantite.UseVisualStyleBackColor = true;
            // 
            // GraphQuantite
            // 
            resources.ApplyResources(this.GraphQuantite, "GraphQuantite");
            this.GraphQuantite.IsAutoScrollRange = true;
            this.GraphQuantite.IsEnableHZoom = false;
            this.GraphQuantite.IsEnableVEdit = true;
            this.GraphQuantite.IsEnableVPan = false;
            this.GraphQuantite.IsEnableVZoom = false;
            this.GraphQuantite.IsEnableWheelZoom = false;
            this.GraphQuantite.IsShowPointValues = true;
            this.GraphQuantite.Name = "GraphQuantite";
            this.GraphQuantite.ScrollGrace = 0D;
            this.GraphQuantite.ScrollMaxX = 0D;
            this.GraphQuantite.ScrollMaxY = 0D;
            this.GraphQuantite.ScrollMaxY2 = 0D;
            this.GraphQuantite.ScrollMinX = 0D;
            this.GraphQuantite.ScrollMinY = 0D;
            this.GraphQuantite.ScrollMinY2 = 0D;
            this.GraphQuantite.ZoomEvent += new ZedGraph.ZedGraphControl.ZoomEventHandler(this.GraphQuantite_ZoomEvent);
            // 
            // tabPagePression
            // 
            this.tabPagePression.Controls.Add(this.GraphPression);
            resources.ApplyResources(this.tabPagePression, "tabPagePression");
            this.tabPagePression.Name = "tabPagePression";
            this.tabPagePression.UseVisualStyleBackColor = true;
            // 
            // GraphPression
            // 
            resources.ApplyResources(this.GraphPression, "GraphPression");
            this.GraphPression.IsAutoScrollRange = true;
            this.GraphPression.IsEnableHZoom = false;
            this.GraphPression.IsEnableVEdit = true;
            this.GraphPression.IsEnableVPan = false;
            this.GraphPression.IsEnableVZoom = false;
            this.GraphPression.IsEnableWheelZoom = false;
            this.GraphPression.IsShowCursorValues = true;
            this.GraphPression.IsShowPointValues = true;
            this.GraphPression.Name = "GraphPression";
            this.GraphPression.ScrollGrace = 0D;
            this.GraphPression.ScrollMaxX = 0D;
            this.GraphPression.ScrollMaxY = 0D;
            this.GraphPression.ScrollMaxY2 = 0D;
            this.GraphPression.ScrollMinX = 0D;
            this.GraphPression.ScrollMinY = 0D;
            this.GraphPression.ScrollMinY2 = 0D;
            this.GraphPression.ZoomEvent += new ZedGraph.ZedGraphControl.ZoomEventHandler(this.GraphPression_ZoomEvent);
            // 
            // tabAnomalie
            // 
            this.tabAnomalie.Controls.Add(this.GraphAnomalies);
            resources.ApplyResources(this.tabAnomalie, "tabAnomalie");
            this.tabAnomalie.Name = "tabAnomalie";
            this.tabAnomalie.UseVisualStyleBackColor = true;
            // 
            // GraphAnomalies
            // 
            resources.ApplyResources(this.GraphAnomalies, "GraphAnomalies");
            this.GraphAnomalies.Name = "GraphAnomalies";
            this.GraphAnomalies.ScrollGrace = 0D;
            this.GraphAnomalies.ScrollMaxX = 0D;
            this.GraphAnomalies.ScrollMaxY = 0D;
            this.GraphAnomalies.ScrollMaxY2 = 0D;
            this.GraphAnomalies.ScrollMinX = 0D;
            this.GraphAnomalies.ScrollMinY = 0D;
            this.GraphAnomalies.ScrollMinY2 = 0D;
            // 
            // dataGridViewDetails
            // 
            this.dataGridViewDetails.AllowUserToAddRows = false;
            this.dataGridViewDetails.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridViewDetails, "dataGridViewDetails");
            this.dataGridViewDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColMachName,
            this.ColComp,
            this.ColNipple,
            this.ColQtyInj,
            this.ColQtyRef,
            this.ColTolGraisse,
            this.ColPressMes,
            this.ColPressRef,
            this.ColTolPression,
            this.ColQtyFuite,
            this.ColQtyBouch,
            this.ColLubDate,
            this.ColDurreGraiss,
            this.ColPlannedDate,
            this.ColFrequence,
            this.ColAnomalie,
            this.ColIdError,
            this.ColRemarque,
            this.ColLubName,
            this.ColRFID,
            this.ColType,
            this.ColIdErrorDetail,
            this.ColStatutMach,
            this.ColIdComp,
            this.ColIdLub,
            this.ColIdReport,
            this.ColNbrConnect,
            this.ColNomGraisseur,
            this.ColIdHist,
            this.ColIdMach,
            this.ColIdNippleDetail});
            this.dataGridViewDetails.Name = "dataGridViewDetails";
            this.dataGridViewDetails.ReadOnly = true;
            this.dataGridViewDetails.RowTemplate.Height = 24;
            this.dataGridViewDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewDetails_CellContentClick);
            // 
            // ColMachName
            // 
            resources.ApplyResources(this.ColMachName, "ColMachName");
            this.ColMachName.Name = "ColMachName";
            this.ColMachName.ReadOnly = true;
            // 
            // ColComp
            // 
            resources.ApplyResources(this.ColComp, "ColComp");
            this.ColComp.Name = "ColComp";
            this.ColComp.ReadOnly = true;
            // 
            // ColNipple
            // 
            resources.ApplyResources(this.ColNipple, "ColNipple");
            this.ColNipple.Name = "ColNipple";
            this.ColNipple.ReadOnly = true;
            // 
            // ColQtyInj
            // 
            resources.ApplyResources(this.ColQtyInj, "ColQtyInj");
            this.ColQtyInj.Name = "ColQtyInj";
            this.ColQtyInj.ReadOnly = true;
            // 
            // ColQtyRef
            // 
            resources.ApplyResources(this.ColQtyRef, "ColQtyRef");
            this.ColQtyRef.Name = "ColQtyRef";
            this.ColQtyRef.ReadOnly = true;
            // 
            // ColTolGraisse
            // 
            resources.ApplyResources(this.ColTolGraisse, "ColTolGraisse");
            this.ColTolGraisse.Name = "ColTolGraisse";
            this.ColTolGraisse.ReadOnly = true;
            // 
            // ColPressMes
            // 
            resources.ApplyResources(this.ColPressMes, "ColPressMes");
            this.ColPressMes.Name = "ColPressMes";
            this.ColPressMes.ReadOnly = true;
            // 
            // ColPressRef
            // 
            resources.ApplyResources(this.ColPressRef, "ColPressRef");
            this.ColPressRef.Name = "ColPressRef";
            this.ColPressRef.ReadOnly = true;
            // 
            // ColTolPression
            // 
            resources.ApplyResources(this.ColTolPression, "ColTolPression");
            this.ColTolPression.Name = "ColTolPression";
            this.ColTolPression.ReadOnly = true;
            // 
            // ColQtyFuite
            // 
            resources.ApplyResources(this.ColQtyFuite, "ColQtyFuite");
            this.ColQtyFuite.Name = "ColQtyFuite";
            this.ColQtyFuite.ReadOnly = true;
            // 
            // ColQtyBouch
            // 
            resources.ApplyResources(this.ColQtyBouch, "ColQtyBouch");
            this.ColQtyBouch.Name = "ColQtyBouch";
            this.ColQtyBouch.ReadOnly = true;
            // 
            // ColLubDate
            // 
            resources.ApplyResources(this.ColLubDate, "ColLubDate");
            this.ColLubDate.Name = "ColLubDate";
            this.ColLubDate.ReadOnly = true;
            // 
            // ColDurreGraiss
            // 
            resources.ApplyResources(this.ColDurreGraiss, "ColDurreGraiss");
            this.ColDurreGraiss.Name = "ColDurreGraiss";
            this.ColDurreGraiss.ReadOnly = true;
            // 
            // ColPlannedDate
            // 
            resources.ApplyResources(this.ColPlannedDate, "ColPlannedDate");
            this.ColPlannedDate.Name = "ColPlannedDate";
            this.ColPlannedDate.ReadOnly = true;
            // 
            // ColFrequence
            // 
            resources.ApplyResources(this.ColFrequence, "ColFrequence");
            this.ColFrequence.Name = "ColFrequence";
            this.ColFrequence.ReadOnly = true;
            // 
            // ColAnomalie
            // 
            resources.ApplyResources(this.ColAnomalie, "ColAnomalie");
            this.ColAnomalie.Name = "ColAnomalie";
            this.ColAnomalie.ReadOnly = true;
            // 
            // ColIdError
            // 
            resources.ApplyResources(this.ColIdError, "ColIdError");
            this.ColIdError.Name = "ColIdError";
            this.ColIdError.ReadOnly = true;
            // 
            // ColRemarque
            // 
            resources.ApplyResources(this.ColRemarque, "ColRemarque");
            this.ColRemarque.Name = "ColRemarque";
            this.ColRemarque.ReadOnly = true;
            // 
            // ColLubName
            // 
            resources.ApplyResources(this.ColLubName, "ColLubName");
            this.ColLubName.Name = "ColLubName";
            this.ColLubName.ReadOnly = true;
            // 
            // ColRFID
            // 
            resources.ApplyResources(this.ColRFID, "ColRFID");
            this.ColRFID.Name = "ColRFID";
            this.ColRFID.ReadOnly = true;
            // 
            // ColType
            // 
            resources.ApplyResources(this.ColType, "ColType");
            this.ColType.Name = "ColType";
            this.ColType.ReadOnly = true;
            // 
            // ColIdErrorDetail
            // 
            resources.ApplyResources(this.ColIdErrorDetail, "ColIdErrorDetail");
            this.ColIdErrorDetail.Name = "ColIdErrorDetail";
            this.ColIdErrorDetail.ReadOnly = true;
            // 
            // ColStatutMach
            // 
            resources.ApplyResources(this.ColStatutMach, "ColStatutMach");
            this.ColStatutMach.Name = "ColStatutMach";
            this.ColStatutMach.ReadOnly = true;
            // 
            // ColIdComp
            // 
            resources.ApplyResources(this.ColIdComp, "ColIdComp");
            this.ColIdComp.Name = "ColIdComp";
            this.ColIdComp.ReadOnly = true;
            // 
            // ColIdLub
            // 
            resources.ApplyResources(this.ColIdLub, "ColIdLub");
            this.ColIdLub.Name = "ColIdLub";
            this.ColIdLub.ReadOnly = true;
            // 
            // ColIdReport
            // 
            resources.ApplyResources(this.ColIdReport, "ColIdReport");
            this.ColIdReport.Name = "ColIdReport";
            this.ColIdReport.ReadOnly = true;
            // 
            // ColNbrConnect
            // 
            resources.ApplyResources(this.ColNbrConnect, "ColNbrConnect");
            this.ColNbrConnect.Name = "ColNbrConnect";
            this.ColNbrConnect.ReadOnly = true;
            // 
            // ColNomGraisseur
            // 
            resources.ApplyResources(this.ColNomGraisseur, "ColNomGraisseur");
            this.ColNomGraisseur.Name = "ColNomGraisseur";
            this.ColNomGraisseur.ReadOnly = true;
            // 
            // ColIdHist
            // 
            resources.ApplyResources(this.ColIdHist, "ColIdHist");
            this.ColIdHist.Name = "ColIdHist";
            this.ColIdHist.ReadOnly = true;
            // 
            // ColIdMach
            // 
            resources.ApplyResources(this.ColIdMach, "ColIdMach");
            this.ColIdMach.Name = "ColIdMach";
            this.ColIdMach.ReadOnly = true;
            // 
            // ColIdNippleDetail
            // 
            resources.ApplyResources(this.ColIdNippleDetail, "ColIdNippleDetail");
            this.ColIdNippleDetail.Name = "ColIdNippleDetail";
            this.ColIdNippleDetail.ReadOnly = true;
            // 
            // hISTORYBindingSource1
            // 
            this.hISTORYBindingSource1.DataMember = "HISTORY";
            this.hISTORYBindingSource1.DataSource = this.mINTDataSetBindingSource;
            // 
            // mINTDataSetBindingSource
            // 
            this.mINTDataSetBindingSource.DataSource = this.mINTDataSet;
            this.mINTDataSetBindingSource.Position = 0;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // listBoxMachinery
            // 
            this.listBoxMachinery.FormattingEnabled = true;
            resources.ApplyResources(this.listBoxMachinery, "listBoxMachinery");
            this.listBoxMachinery.Name = "listBoxMachinery";
            // 
            // ListBoxTmp
            // 
            this.ListBoxTmp.FormattingEnabled = true;
            resources.ApplyResources(this.ListBoxTmp, "ListBoxTmp");
            this.ListBoxTmp.Name = "ListBoxTmp";
            // 
            // dataGridViewHist
            // 
            this.dataGridViewHist.AllowUserToAddRows = false;
            this.dataGridViewHist.AllowUserToDeleteRows = false;
            this.dataGridViewHist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(this.dataGridViewHist, "dataGridViewHist");
            this.dataGridViewHist.Name = "dataGridViewHist";
            this.dataGridViewHist.ReadOnly = true;
            this.dataGridViewHist.RowTemplate.Height = 24;
            this.dataGridViewHist.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridViewHist_RowHeaderMouseClick);
            // 
            // bVisuPDM
            // 
            this.bVisuPDM.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bVisuPDM, "bVisuPDM");
            this.bVisuPDM.Name = "bVisuPDM";
            this.bVisuPDM.UseVisualStyleBackColor = false;
            this.bVisuPDM.Click += new System.EventHandler(this.bVisuPDM_Click);
            // 
            // bMinusDetail
            // 
            this.bMinusDetail.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bMinusDetail, "bMinusDetail");
            this.bMinusDetail.Name = "bMinusDetail";
            this.bMinusDetail.UseVisualStyleBackColor = false;
            this.bMinusDetail.Click += new System.EventHandler(this.bMinusDetail_Click);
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
            // bMoreDetails
            // 
            this.bMoreDetails.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bMoreDetails, "bMoreDetails");
            this.bMoreDetails.Name = "bMoreDetails";
            this.bMoreDetails.UseVisualStyleBackColor = false;
            this.bMoreDetails.Click += new System.EventHandler(this.bMoreDetails_Click);
            // 
            // bSearch
            // 
            this.bSearch.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bSearch, "bSearch");
            this.bSearch.Name = "bSearch";
            this.bSearch.UseVisualStyleBackColor = false;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // mACHINERYBindingSource
            // 
            this.mACHINERYBindingSource.DataMember = "MACHINERY";
            this.mACHINERYBindingSource.DataSource = this.mINTDataSet;
            // 
            // hISTORYBindingSource
            // 
            this.hISTORYBindingSource.DataMember = "HISTORY";
            this.hISTORYBindingSource.DataSource = this.mINTDataSet;
            // 
            // hISTORYTableAdapter
            // 
            this.hISTORYTableAdapter.ClearBeforeFill = true;
            // 
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // Analyse
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bVisuPDM);
            this.Controls.Add(this.bMinusDetail);
            this.Controls.Add(this.dataGridViewHist);
            this.Controls.Add(this.bDesactiveConfig);
            this.Controls.Add(this.bActiverConfig);
            this.Controls.Add(this.ListBoxTmp);
            this.Controls.Add(this.listBoxMachinery);
            this.Controls.Add(this.dataGridViewDetails);
            this.Controls.Add(this.bMoreDetails);
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.LDateAu);
            this.Controls.Add(this.LDateDu);
            this.Controls.Add(this.dtFin);
            this.Controls.Add(this.dtDebut);
            this.Controls.Add(this.LListe);
            this.Name = "Analyse";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Analyse_FormClosing);
            this.Load += new System.EventHandler(this.Analyse_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageQuantite.ResumeLayout(false);
            this.tabPagePression.ResumeLayout(false);
            this.tabAnomalie.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LListe;
        private System.Windows.Forms.BindingSource hISTORYBindingSource;
        private MINTDataSet mINTDataSet;
        private Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter hISTORYTableAdapter;
        private System.Windows.Forms.DateTimePicker dtDebut;
        private System.Windows.Forms.DateTimePicker dtFin;
        private System.Windows.Forms.Label LDateDu;
        private System.Windows.Forms.Label LDateAu;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageQuantite;
        private System.Windows.Forms.TabPage tabPagePression;
        private System.Windows.Forms.Button bSearch;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private ZedGraph.ZedGraphControl GraphQuantite;
        private System.Windows.Forms.Button bMoreDetails;
        private System.Windows.Forms.DataGridView dataGridViewDetails;
        private System.Windows.Forms.BindingSource hISTORYBindingSource1;
        private System.Windows.Forms.BindingSource mINTDataSetBindingSource;
        private System.Windows.Forms.TabPage tabAnomalie;
        private ZedGraph.ZedGraphControl GraphAnomalies;
        private System.Windows.Forms.CheckedListBox listBoxMachinery;
        private System.Windows.Forms.ListBox ListBoxTmp;
        private System.Windows.Forms.Button bDesactiveConfig;
        private System.Windows.Forms.Button bActiverConfig;
        private System.Windows.Forms.DataGridView dataGridViewHist;
        private System.Windows.Forms.Button bMinusDetail;
        private System.Windows.Forms.Button bVisuPDM;
        private ZedGraph.ZedGraphControl GraphPression;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMachName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNipple;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQtyInj;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQtyRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTolGraisse;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPressMes;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPressRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTolPression;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQtyFuite;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQtyBouch;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColLubDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDurreGraiss;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPlannedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFrequence;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAnomalie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdError;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRemarque;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColLubName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRFID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdErrorDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColStatutMach;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdComp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdLub;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNbrConnect;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNomGraisseur;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdHist;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdMach;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdNippleDetail;
    }
}
