namespace Project_Mint
{
    partial class ReportCalibration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportCalibration));
            this.LTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.grbSearch = new System.Windows.Forms.GroupBox();
            this.LNumSerie = new System.Windows.Forms.Label();
            this.cbbModule = new System.Windows.Forms.ComboBox();
            this.dataGridViewCalib = new System.Windows.Forms.DataGridView();
            this.ColId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDateCalib = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDureeCalib = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPressNull = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPressRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdRapport = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNumSerie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hISTORYCALIBRATIONBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.hISTORY_CALIBRATIONTableAdapter = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grbSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCalib)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYCALIBRATIONBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // LTitle
            // 
            resources.ApplyResources(this.LTitle, "LTitle");
            this.LTitle.Name = "LTitle";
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
            // grbSearch
            // 
            this.grbSearch.Controls.Add(this.LNumSerie);
            this.grbSearch.Controls.Add(this.cbbModule);
            resources.ApplyResources(this.grbSearch, "grbSearch");
            this.grbSearch.ForeColor = System.Drawing.Color.Black;
            this.grbSearch.Name = "grbSearch";
            this.grbSearch.TabStop = false;
            // 
            // LNumSerie
            // 
            resources.ApplyResources(this.LNumSerie, "LNumSerie");
            this.LNumSerie.Name = "LNumSerie";
            // 
            // cbbModule
            // 
            this.cbbModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbModule.FormattingEnabled = true;
            resources.ApplyResources(this.cbbModule, "cbbModule");
            this.cbbModule.Name = "cbbModule";
            this.cbbModule.SelectedIndexChanged += new System.EventHandler(this.cbbModule_SelectedIndexChanged);
            // 
            // dataGridViewCalib
            // 
            this.dataGridViewCalib.AllowUserToAddRows = false;
            this.dataGridViewCalib.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridViewCalib, "dataGridViewCalib");
            this.dataGridViewCalib.AutoGenerateColumns = false;
            this.dataGridViewCalib.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCalib.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColId,
            this.ColDateCalib,
            this.ColDureeCalib,
            this.ColStatus,
            this.ColVol,
            this.ColPressNull,
            this.ColPressRef,
            this.ColRef,
            this.ColIdRapport,
            this.ColNumSerie});
            this.dataGridViewCalib.DataSource = this.hISTORYCALIBRATIONBindingSource;
            this.dataGridViewCalib.Name = "dataGridViewCalib";
            this.dataGridViewCalib.ReadOnly = true;
            // 
            // ColId
            // 
            this.ColId.DataPropertyName = "IdCalibHistory";
            resources.ApplyResources(this.ColId, "ColId");
            this.ColId.Name = "ColId";
            this.ColId.ReadOnly = true;
            // 
            // ColDateCalib
            // 
            this.ColDateCalib.DataPropertyName = "DateCalib";
            resources.ApplyResources(this.ColDateCalib, "ColDateCalib");
            this.ColDateCalib.Name = "ColDateCalib";
            this.ColDateCalib.ReadOnly = true;
            // 
            // ColDureeCalib
            // 
            this.ColDureeCalib.DataPropertyName = "DureeCalib";
            resources.ApplyResources(this.ColDureeCalib, "ColDureeCalib");
            this.ColDureeCalib.Name = "ColDureeCalib";
            this.ColDureeCalib.ReadOnly = true;
            // 
            // ColStatus
            // 
            this.ColStatus.DataPropertyName = "Status";
            resources.ApplyResources(this.ColStatus, "ColStatus");
            this.ColStatus.Name = "ColStatus";
            this.ColStatus.ReadOnly = true;
            // 
            // ColVol
            // 
            this.ColVol.DataPropertyName = "Volume";
            resources.ApplyResources(this.ColVol, "ColVol");
            this.ColVol.Name = "ColVol";
            this.ColVol.ReadOnly = true;
            // 
            // ColPressNull
            // 
            this.ColPressNull.DataPropertyName = "PressNullADC";
            resources.ApplyResources(this.ColPressNull, "ColPressNull");
            this.ColPressNull.Name = "ColPressNull";
            this.ColPressNull.ReadOnly = true;
            // 
            // ColPressRef
            // 
            this.ColPressRef.DataPropertyName = "PressRefADC";
            resources.ApplyResources(this.ColPressRef, "ColPressRef");
            this.ColPressRef.Name = "ColPressRef";
            this.ColPressRef.ReadOnly = true;
            // 
            // ColRef
            // 
            this.ColRef.DataPropertyName = "PressRef";
            resources.ApplyResources(this.ColRef, "ColRef");
            this.ColRef.Name = "ColRef";
            this.ColRef.ReadOnly = true;
            // 
            // ColIdRapport
            // 
            this.ColIdRapport.DataPropertyName = "IdRaportCalib";
            resources.ApplyResources(this.ColIdRapport, "ColIdRapport");
            this.ColIdRapport.Name = "ColIdRapport";
            this.ColIdRapport.ReadOnly = true;
            // 
            // ColNumSerie
            // 
            this.ColNumSerie.DataPropertyName = "NumSerieModule";
            resources.ApplyResources(this.ColNumSerie, "ColNumSerie");
            this.ColNumSerie.Name = "ColNumSerie";
            this.ColNumSerie.ReadOnly = true;
            // 
            // hISTORYCALIBRATIONBindingSource
            // 
            this.hISTORYCALIBRATIONBindingSource.DataMember = "HISTORY_CALIBRATION";
            this.hISTORYCALIBRATIONBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hISTORY_CALIBRATIONTableAdapter
            // 
            this.hISTORY_CALIBRATIONTableAdapter.ClearBeforeFill = true;
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // ReportCalibration
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.dataGridViewCalib);
            this.Controls.Add(this.grbSearch);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LTitle);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "ReportCalibration";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ReportCalibration_FormClosing);
            this.Load += new System.EventHandler(this.ReportCalibration_Load);
            this.grbSearch.ResumeLayout(false);
            this.grbSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCalib)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYCALIBRATIONBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.GroupBox grbSearch;
        private System.Windows.Forms.Label LNumSerie;
        private System.Windows.Forms.ComboBox cbbModule;
        private System.Windows.Forms.DataGridView dataGridViewCalib;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource hISTORYCALIBRATIONBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter hISTORY_CALIBRATIONTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDateCalib;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDureeCalib;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPressNull;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPressRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdRapport;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNumSerie;
    }
}
