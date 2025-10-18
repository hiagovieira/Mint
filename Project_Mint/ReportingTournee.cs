using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.IO;
using System.Reflection;

namespace Project_Mint
{
    public partial class ReportingTournee : Form
    {
        private System.Resources.ResourceManager RM = null;

        public string _NomRapport;
        public string _NbrPoint;
        public string _NomGraisseur;
        public string _TempsGraiss;
        public string _NumSerie;
        public string _Commentaire;
        public string _Unity;
        public string _QtyTot;
        public string _Comment;
        public string _rdlcFile = "";

        public ReportingTournee(string NomRapport,string NbrPoint,string NomGraisseur,string TempsGraiss,string NumSerie,string Commentaire,string Unity,string QtyTot,string Comment)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.ReportingTournee", typeof(ReportingTournee).Assembly);

            _rdlcFile = RM.GetString("rdlcFile");

            _NomRapport = RM.GetString("NomRapport") + NomRapport;
            _NbrPoint = RM.GetString("NombrePointsRéalise") + NbrPoint;
            _NomGraisseur = RM.GetString("NomGraisseur") + NomGraisseur;
            _TempsGraiss = RM.GetString("TempsGraissage") + TempsGraiss;
            _NumSerie = RM.GetString("NumeroSerie") + NumSerie;
            _Commentaire = RM.GetString("Commentaire") + Commentaire;
            _Unity = " ("+Unity+")";
            _QtyTot = RM.GetString("QuantiteTotalInj") + QtyTot + RM.GetString("Kg");
            _Comment = Comment;
            
            InitializeComponent2();

            this.Text = RM.GetString("TitreFenetre");
        }

        public void InitializeComponent2()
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
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Project_Mint.Reporting." + _rdlcFile; // "Project_Mint.Reporting.ReportTourneeImport.rdlc";
            //this.reportViewer1.LocalReport.ReportEmbeddedResource = null;
            //Stream resourceStream = Resou Assembly.GetCallingAssembly().GetManifestResourceStream("Project_Mint.Reporting." + _rdlcFile);
            //this.reportViewer1.LocalReport.LoadReportDefinition(resourceStream);
            //this.reportViewer1.LocalReport.ReportPath = "Reporting\\" + _rdlcFile;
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
            // ReportingTournee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 518);
            this.Controls.Add(this.reportViewer1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ReportingTournee";
            this.ShowIcon = false;
            this.Text = "ReportingTournee";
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

        private void ReportingTournee_Load(object sender, EventArgs e)
        {
          
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.RapportGraphEff'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.rapportGraphEffTableAdapter.Fill(this.MINTDataSet.RapportGraphEff);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.RapportTabGraisseur'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.rapportTabGraisseurTableAdapter.Fill(this.MINTDataSet.RapportTabGraisseur);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.RapportTabTagProg'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.rapportTabTagProgTableAdapter.Fill(this.MINTDataSet.RapportTabTagProg);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.RapportTabAnomalie'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.rapportTabAnomalieTableAdapter.Fill(this.MINTDataSet.RapportTabAnomalie);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.RapportTabNonEff'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.rapportTabNonEffTableAdapter.Fill(this.MINTDataSet.RapportTabNonEff);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.RapportTabEff'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.rapportTabEffTableAdapter.Fill(this.MINTDataSet.RapportTabEff);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.TRANSPONDERS'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.tRANSPONDERSTableAdapter.Fill(this.MINTDataSet.TRANSPONDERS);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.HISTORY_REPORT'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.hISTORY_REPORTTableAdapter.Fill(this.MINTDataSet.HISTORY_REPORT);

            this.rapportGraphAnomalieTableAdapter1.Fill(this.MINTDataSet.RapportGraphAnomalie);
            // TODO : cette ligne de code charge les données dans la table 'MINTDataSet.ReportView'. Vous pouvez la déplacer ou la supprimer selon vos besoins.
            this.ReportViewTableAdapter.Fill(this.MINTDataSet.ReportView);

           
            try
            {
                ReportParameter p1 = new ReportParameter("Param_NomRapport", _NomRapport);
                ReportParameter p2 = new ReportParameter("Param_NbrPoint", _NbrPoint);
                ReportParameter p3 = new ReportParameter("Param_NomGraisseur", _NomGraisseur);
                ReportParameter p4 = new ReportParameter("Param_TempsGraiss", _TempsGraiss);
                ReportParameter p5 = new ReportParameter("Param_NumSerie", _NumSerie);
                ReportParameter p6 = new ReportParameter("Param_Commentaire", _Commentaire);
                ReportParameter p7 = new ReportParameter("Param_Unity", _Unity);
                ReportParameter p8 = new ReportParameter("Param_TotQty", _QtyTot);
                ReportParameter p9 = new ReportParameter("Param_Comment", _Comment);
                this.reportViewer1.LocalReport.SetParameters(new ReportParameter[] { p1, p2, p3, p4, p5, p6,p7,p8,p9 });
                this.reportViewer1.RefreshReport();
                

            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            this.reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            //this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
