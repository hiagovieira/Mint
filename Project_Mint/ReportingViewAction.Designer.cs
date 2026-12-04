using Microsoft.Reporting.WinForms;

namespace Project_Mint
{
    partial class ReportingViewAction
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
            this.ReportViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MINTDataSet = new Project_Mint.MINTDataSet();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ReportViewTableAdapter = new Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.ReportViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MINTDataSet)).BeginInit();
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
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "MINTDataSet_ReportView";
            reportDataSource1.Value = this.ReportViewBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = Project_Mint.Data.UiTranslation.Text("Project_Mint.Reporting.ReportTourneeAction.rdlc", "Project_Mint.Reporting.ReportTourneeAction_pt.rdlc");
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1019, 599);
            this.reportViewer1.TabIndex = 1;
            // 
            // ReportViewTableAdapter
            // 
            this.ReportViewTableAdapter.ClearBeforeFill = true;
            // 
            // ReportingViewAction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1019, 599);
            this.Controls.Add(this.reportViewer1);
            this.Name = "ReportingViewAction";
            this.ShowIcon = false;
            this.Text = Project_Mint.Data.UiTranslation.Text("ReportingViewAction", "Relatório de ações corretivas");
            this.Load += new System.EventHandler(this.ReportingViewAction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ReportViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MINTDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource ReportViewBindingSource;
        private MINTDataSet MINTDataSet;
        private Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter ReportViewTableAdapter;
    }
}
