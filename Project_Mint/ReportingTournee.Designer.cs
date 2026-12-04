namespace Project_Mint
{
    partial class ReportingTournee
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource4 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource5 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource6 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource7 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource8 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource9 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.ReportViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MINTDataSet = new Project_Mint.MINTDataSet();
            this.hISTORYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportTabEffBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportTabNonEffBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportTabAnomalieBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportTabTagProgBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportTabGraisseurBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportGraphAnomaliebindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rapportGraphEffBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tRANSPONDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ReportViewTableAdapter = new Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter();
            this.hISTORYREPORTBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hISTORY_REPORTTableAdapter = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            this.hISTORYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            this.tRANSPONDERSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            this.rapportTabEffTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportTabEffTableAdapter();
            this.rapportTabNonEffTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportTabNonEffTableAdapter();
            this.rapportTabAnomalieTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportTabAnomalieTableAdapter();
            this.rapportTabTagProgTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportTabTagProgTableAdapter();
            this.rapportTabGraisseurTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportTabGraisseurTableAdapter();
            this.rapportGraphAnomalieTableAdapter1 = new Project_Mint.MINTDataSetTableAdapters.RapportGraphAnomalieTableAdapter();
            this.rapportGraphEffTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportGraphEffTableAdapter();
            this.RapportGraphAnomalieTableAdapter = new Project_Mint.MINTDataSetTableAdapters.RapportGraphAnomalieTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.ReportViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabEffBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabNonEffBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabAnomalieBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabTagProgBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabGraisseurBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportGraphAnomaliebindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportGraphEffBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYREPORTBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ReportViewBindingSource
            // 
            this.ReportViewBindingSource.DataMember = "ReportView";
            this.ReportViewBindingSource.DataSource = this.MINTDataSet;
            // 
            // MINTDataSet
            // 
            this.MINTDataSet.DataSetName = "MINTDataSet";
            this.MINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hISTORYBindingSource
            // 
            this.hISTORYBindingSource.DataMember = "HISTORY";
            this.hISTORYBindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportTabEffBindingSource
            // 
            this.rapportTabEffBindingSource.DataMember = "RapportTabEff";
            this.rapportTabEffBindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportTabNonEffBindingSource
            // 
            this.rapportTabNonEffBindingSource.DataMember = "RapportTabNonEff";
            this.rapportTabNonEffBindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportTabAnomalieBindingSource
            // 
            this.rapportTabAnomalieBindingSource.DataMember = "RapportTabAnomalie";
            this.rapportTabAnomalieBindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportTabTagProgBindingSource
            // 
            this.rapportTabTagProgBindingSource.DataMember = "RapportTabTagProg";
            this.rapportTabTagProgBindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportTabGraisseurBindingSource
            // 
            this.rapportTabGraisseurBindingSource.DataMember = "RapportTabGraisseur";
            this.rapportTabGraisseurBindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportGraphAnomaliebindingSource
            // 
            this.rapportGraphAnomaliebindingSource.DataMember = "RapportGraphAnomalie";
            this.rapportGraphAnomaliebindingSource.DataSource = this.MINTDataSet;
            // 
            // rapportGraphEffBindingSource
            // 
            this.rapportGraphEffBindingSource.DataMember = "RapportGraphEff";
            this.rapportGraphEffBindingSource.DataSource = this.MINTDataSet;
            // 
            // tRANSPONDERSBindingSource
            // 
            this.tRANSPONDERSBindingSource.DataMember = "TRANSPONDERS";
            this.tRANSPONDERSBindingSource.DataSource = this.MINTDataSet;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "MINTDataSet_ReportView";
            reportDataSource1.Value = this.ReportViewBindingSource;
            reportDataSource2.Name = "MINTDataSet_HISTORY";
            reportDataSource2.Value = this.hISTORYBindingSource;
            reportDataSource3.Name = "MINTDataSet_RapportTabEff";
            reportDataSource3.Value = this.rapportTabEffBindingSource;
            reportDataSource4.Name = "MINTDataSet_RapportTabNonEff";
            reportDataSource4.Value = this.rapportTabNonEffBindingSource;
            reportDataSource5.Name = "MINTDataSet_RapportTabAnomalie";
            reportDataSource5.Value = this.rapportTabAnomalieBindingSource;
            reportDataSource6.Name = "MINTDataSet_RapportTabTagProg";
            reportDataSource6.Value = this.rapportTabTagProgBindingSource;
            reportDataSource7.Name = "MINTDataSet_RapportTabGraisseur";
            reportDataSource7.Value = this.rapportTabGraisseurBindingSource;
            reportDataSource8.Name = "MINTDataSet_RapportGraphAnomalie";
            reportDataSource8.Value = this.rapportGraphAnomaliebindingSource;
            reportDataSource9.Name = "MINTDataSet_RapportGraphEff";
            reportDataSource9.Value = this.rapportGraphEffBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource4);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource5);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource6);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource7);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource8);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource9);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Project_Mint.Reporting.ReportTourneeImport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(796, 518);
            this.reportViewer1.TabIndex = 1;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // ReportViewTableAdapter
            // 
            this.ReportViewTableAdapter.ClearBeforeFill = true;
            // 
            // hISTORYREPORTBindingSource
            // 
            this.hISTORYREPORTBindingSource.DataMember = "HISTORY_REPORT";
            this.hISTORYREPORTBindingSource.DataSource = this.MINTDataSet;
            // 
            // hISTORY_REPORTTableAdapter
            // 
            this.hISTORY_REPORTTableAdapter.ClearBeforeFill = true;
            // 
            // hISTORYTableAdapter
            // 
            this.hISTORYTableAdapter.ClearBeforeFill = true;
            // 
            // tRANSPONDERSTableAdapter
            // 
            this.tRANSPONDERSTableAdapter.ClearBeforeFill = true;
            // 
            // rapportTabEffTableAdapter
            // 
            this.rapportTabEffTableAdapter.ClearBeforeFill = true;
            // 
            // rapportTabNonEffTableAdapter
            // 
            this.rapportTabNonEffTableAdapter.ClearBeforeFill = true;
            // 
            // rapportTabAnomalieTableAdapter
            // 
            this.rapportTabAnomalieTableAdapter.ClearBeforeFill = true;
            // 
            // rapportTabTagProgTableAdapter
            // 
            this.rapportTabTagProgTableAdapter.ClearBeforeFill = true;
            // 
            // rapportTabGraisseurTableAdapter
            // 
            this.rapportTabGraisseurTableAdapter.ClearBeforeFill = true;
            // 
            // rapportGraphAnomalieTableAdapter1
            // 
            this.rapportGraphAnomalieTableAdapter1.ClearBeforeFill = true;
            // 
            // rapportGraphEffTableAdapter
            // 
            this.rapportGraphEffTableAdapter.ClearBeforeFill = true;
            // 
            // RapportGraphAnomalieTableAdapter
            // 
            this.RapportGraphAnomalieTableAdapter.ClearBeforeFill = true;
            // 
            // ReportingTournee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 518);
            this.Controls.Add(this.reportViewer1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ReportingTournee";
            this.ShowIcon = false;
            this.Text = Project_Mint.Data.UiTranslation.Text("ReportingTournee", "Relatório de rota");
            this.Load += new System.EventHandler(this.ReportingTournee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ReportViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabEffBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabNonEffBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabAnomalieBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabTagProgBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportTabGraisseurBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportGraphAnomaliebindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rapportGraphEffBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYREPORTBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource ReportViewBindingSource;
        private MINTDataSet MINTDataSet;
        private Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter ReportViewTableAdapter;
        private System.Windows.Forms.BindingSource hISTORYREPORTBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter hISTORY_REPORTTableAdapter;
        private System.Windows.Forms.BindingSource hISTORYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter hISTORYTableAdapter;
        private System.Windows.Forms.BindingSource tRANSPONDERSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter tRANSPONDERSTableAdapter;
        private System.Windows.Forms.BindingSource rapportTabEffBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.RapportTabEffTableAdapter rapportTabEffTableAdapter;
        private System.Windows.Forms.BindingSource rapportTabNonEffBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.RapportTabNonEffTableAdapter rapportTabNonEffTableAdapter;
        private System.Windows.Forms.BindingSource rapportTabAnomalieBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.RapportTabAnomalieTableAdapter rapportTabAnomalieTableAdapter;
        private System.Windows.Forms.BindingSource rapportTabTagProgBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.RapportTabTagProgTableAdapter rapportTabTagProgTableAdapter;
        private System.Windows.Forms.BindingSource rapportTabGraisseurBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.RapportTabGraisseurTableAdapter rapportTabGraisseurTableAdapter;
        private Project_Mint.MINTDataSetTableAdapters.RapportGraphAnomalieTableAdapter rapportGraphAnomalieTableAdapter1;
        private System.Windows.Forms.BindingSource rapportGraphAnomaliebindingSource;
        private System.Windows.Forms.BindingSource rapportGraphEffBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.RapportGraphEffTableAdapter rapportGraphEffTableAdapter;
        private MINTDataSetTableAdapters.RapportGraphAnomalieTableAdapter RapportGraphAnomalieTableAdapter;
    }
}
