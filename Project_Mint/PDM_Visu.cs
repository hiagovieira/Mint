using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Globalization;

namespace Project_Mint
{
    public partial class PDM_Visu : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public PDM_Visu()
        {
            RM = new System.Resources.ResourceManager("Project_Mint.PDM_Visu", typeof(PDM_Visu).Assembly);
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            InitPDM();
            AfficheTexte();
        }

        public void InitPDM()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.NIPPLESTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
            MINTDataSet.NIPPLESDataTable dtNipple = new MINTDataSet.NIPPLESDataTable();
            
            taNipple.Fill(dtNipple);
            string[] row =null;
            taMach.Fill(dtMach);
            foreach (DataRow drMach in dtMach)
            {
                taComp.FindByIDMachine(dtComp,Convert.ToInt32(drMach["MachineID"].ToString()));
                foreach (DataRow drComp in dtComp)
	            {
                    taTrans.SelectByCompID(dtTrans, Convert.ToInt32(drComp["ComponentID"].ToString()));
                    foreach (DataRow drTrans in dtTrans)
                    {
                        taLub.SelectByID(dtLub,Convert.ToInt32(drTrans["LubricantsID"].ToString()));
                        string typeNipple = "";
                        try
                        {
                            if (dtNipple[0].NumNipple.ToString().Equals(drTrans["NippleRef"].ToString()))
                                typeNipple = "droit";
                            if (dtNipple[1].NumNipple.ToString().Equals(drTrans["NippleRef"].ToString()))
                                typeNipple = "plat";
                            if (dtNipple[2].NumNipple.ToString().Equals(drTrans["NippleRef"].ToString()))
                                typeNipple = "coudé";
                        }
                        catch (Exception ex) { ex.ToString(); }
                        row = new string[] { drMach["MachineName"].ToString(), drComp["ComponentName"].ToString(), drTrans["TransponderName"].ToString(), drTrans["Interval"].ToString() + " - " + drTrans["IntervalUnit"].ToString(), drTrans["LastLubricationDate"].ToString(), drTrans["GreaseQuantity"].ToString(), drTrans["GreaseTolerance"].ToString(), drTrans["RefPressure"].ToString(), drTrans["PressureTolerance"].ToString(), dtLub[0].LubricantName.ToString(), drTrans["MachineStatus"].ToString(), typeNipple };
                        dataGridViewPDM.Rows.Add(row);
                    }
	            }
            }
        }

        public void AfficheTexte()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            taConfig.Fill(dtConfig);
            this.Text = RM.GetString("Ltitle");
            dataGridViewPDM.Columns["ColMach"].HeaderText = RM.GetString("ColMach");
            dataGridViewPDM.Columns["ColComp"].HeaderText = RM.GetString("ColComp");
            dataGridViewPDM.Columns["ColNipple"].HeaderText = RM.GetString("ColNipple");
            dataGridViewPDM.Columns["ColFreq"].HeaderText = RM.GetString("ColFreq");
            dataGridViewPDM.Columns["ColLastDateGrease"].HeaderText = RM.GetString("ColLastDateGrease");
            dataGridViewPDM.Columns["ColQtyGrease"].HeaderText = RM.GetString("ColQtyGrease") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewPDM.Columns["ColTolGrease"].HeaderText = RM.GetString("ColTolGrease") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewPDM.Columns["ColPression"].HeaderText = RM.GetString("ColPression")+ " (bars)";
            dataGridViewPDM.Columns["ColTolPress"].HeaderText = RM.GetString("ColTolPress") + " (bars)";
            dataGridViewPDM.Columns["ColLubName"].HeaderText = RM.GetString("ColLubName");
            dataGridViewPDM.Columns["ColEtatMach"].HeaderText = RM.GetString("ColEtatMach");
            dataGridViewPDM.Columns["ColTypeNipple"].HeaderText = RM.GetString("ColTypeNipple");
        }
    }
}

