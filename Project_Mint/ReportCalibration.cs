using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace Project_Mint
{
    public partial class ReportCalibration : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public ReportCalibration()
        {
            RM = new System.Resources.ResourceManager("Project_Mint.ReportCalibration", typeof(ReportCalibration).Assembly);
            
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            AfficherTexte();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.grbSearch.Text = RM.GetString("grbSearch");
            this.LNumSerie.Text = RM.GetString("LNumSerie");

            dataGridViewCalib.Columns["ColId"].HeaderText = RM.GetString("ColId");
            dataGridViewCalib.Columns["ColDateCalib"].HeaderText = RM.GetString("ColDateCalib");
            dataGridViewCalib.Columns["ColDureeCalib"].HeaderText = RM.GetString("ColDureeCalib");
            dataGridViewCalib.Columns["ColStatus"].HeaderText = RM.GetString("ColStatus");
            dataGridViewCalib.Columns["ColVol"].HeaderText = RM.GetString("ColVol");
            dataGridViewCalib.Columns["ColPressNull"].HeaderText = RM.GetString("ColPressNull");
            dataGridViewCalib.Columns["ColPressRef"].HeaderText = RM.GetString("ColPressRef");
            dataGridViewCalib.Columns["ColRef"].HeaderText = RM.GetString("ColRef");
            dataGridViewCalib.Columns["ColIdRapport"].HeaderText = RM.GetString("ColIdRapport");
            dataGridViewCalib.Columns["ColNumSerie"].HeaderText = RM.GetString("ColNumSerie");

        }

        private void ReportCalibration_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.HISTORY_CALIBRATION' table. You can move, or remove it, as needed.
            this.hISTORY_CALIBRATIONTableAdapter.Fill(this.mINTDataSet.HISTORY_CALIBRATION);
            CreateModuleList();
        }

        private void CreateModuleList()
        {
            MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
            MINTDataSet.HISTORY_CALIBRATIONDataTable dtHist = new MINTDataSet.HISTORY_CALIBRATIONDataTable();

            taHist.SelectDistinctNumSerie(dtHist);
            cbbModule.Items.Clear();
            cbbModule.Items.Add(RM.GetString("SelectModule"));
            foreach (DataRow dr in dtHist)
            {
                cbbModule.Items.Add(dr["NumSerieModule"].ToString());
            }
            cbbModule.SelectedIndex = 0;
        }

        private void RefreshListRapport()
        {
            MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
            MINTDataSet.HISTORY_CALIBRATIONDataTable dtHist = new MINTDataSet.HISTORY_CALIBRATIONDataTable();
            int numSerie=0;

            try
            {
                if (!cbbModule.Text.Equals(RM.GetString("SelectModule")) && !cbbModule.Text.Equals(""))
                    numSerie = Convert.ToInt32(cbbModule.Text);

                BindingSource source1 = new BindingSource();
                
                taHist.Fill(dtHist);
                source1.DataSource = dtHist;
                dataGridViewCalib.DataSource = source1;
                source1.Filter = "NumSerieModule=" + numSerie;
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void cbbModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshListRapport();
        }

        private void ReportCalibration_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportCalib");
        }
    }
}

