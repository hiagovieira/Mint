using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Collections;
using Project_Mint.Data;
using Excel = Microsoft.Office.Interop.Excel;
using Outlook = Microsoft.Office.Interop.Outlook;
namespace Project_Mint
{
    public partial class ReportTournee : Form
    {

        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        private String ListeGraisseur;
        private int CptBouchon;
        private int CptFuite;
        private bool CheckColor;
        public ReportTournee()
        {
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
        }

        private void ReportTournee_Load(object sender, EventArgs e)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.ReportTournee", typeof(ReportTournee).Assembly);
            
            // TODO: This line of code loads data into the 'mINTDataSet.ERROR_MSG' table. You can move, or remove it, as needed.
            this.eRROR_MSGTableAdapter.Fill(this.mINTDataSet.ERROR_MSG);
            CheckColor = true;
            AfficherTexte();
            AddBoldDateToMC();
            
        }

        public void AfficherTexte()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            
            taConfig.Fill(dtConfig);

            bGenRapport.Text = RM.GetString("bGenRapport");

            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.grbSearch.Text = RM.GetString("grbSearch");
            this.LDate.Text = RM.GetString("LDate");
            this.LListe.Text = RM.GetString("LListe");
            this.tabEffectue.Text = RM.GetString("tabPage1");
            this.tabNonEffectue.Text = RM.GetString("tabPage3");
            this.tabAnomalies.Text = RM.GetString("tabAnomalies");
            this.tabTagProg.Text = RM.GetString("tabPage2");

            this.groupBoxRemarques.Text = RM.GetString("groupBoxRemarques");
            this.LRaison.Text = RM.GetString("LRaison");
            this.LAction.Text = RM.GetString("LAction");
            this.gbError.Text = RM.GetString("gbError");
            
            this.LNomGraisseur.Text = RM.GetString("LNomGraisseur");
            this.bExportExcel.Text = RM.GetString("bExportExcel");
            this.bSendEMail.Text = RM.GetString("bSendEMail");
            this.bDetailGraph.Text = RM.GetString("bDetailGraph");
            this.lTemps.Text = RM.GetString("lTemps");

            this.gbLengende.Text = RM.GetString("gbLengende");
            this.LQty.Text = RM.GetString("LQty");
            this.lQtyFaible.Text = RM.GetString("lQtyFaible");
            this.LlisteAnomalie.Text = RM.GetString("LlisteAnomalie");
            this.LNbrPointTotalProg.Text = RM.GetString("LNbrPoints");
            this.LNbrPointAnomalie.Text = RM.GetString("LNbrPoints");
            this.LNbrPointOublie.Text = RM.GetString("LNbrPoints");


            this.tabTagUtil.Text = RM.GetString("tabPage4");
            this.lTotPoint.Text = RM.GetString("lTotPoint");
            this.groupBox1.Text = RM.GetString("groupBoxRemarques");
            this.lRaison2.Text = RM.GetString("LRaison");
            this.lAction2.Text = RM.GetString("LAction");
            this.groupBox3.Text = RM.GetString("groupBox3");
            this.lProg.Text = RM.GetString("lProg");
            this.LNumSerieModule.Text = RM.GetString("LNumSerieModule");
            this.tabRem.Text = RM.GetString("tabPage5");

            dataGridViewTagReconnu.Columns["ColMachineName"].HeaderText = RM.GetString("ColMachineName");
            dataGridViewTagReconnu.Columns["ColCompName"].HeaderText = RM.GetString("ColCompName");
            dataGridViewTagReconnu.Columns["ColNippleName"].HeaderText = RM.GetString("ColNippleName");
            dataGridViewTagReconnu.Columns["ColTagID"].HeaderText = RM.GetString("ColTagID");
            dataGridViewTagReconnu.Columns["ColTime"].HeaderText = RM.GetString("ColTime") + " (sec)";
            dataGridViewTagReconnu.Columns["ColQty"].HeaderText = RM.GetString("ColQty") + " (" +dtConfig[0].GreaseUnity+")";
            dataGridViewTagReconnu.Columns["ColPress"].HeaderText = RM.GetString("ColPress")+ " (bars)";
            dataGridViewTagReconnu.Columns["ColNbrConnect"].HeaderText = RM.GetString("ColNbrConnect");

            

            dataGridViewOublier.Columns["ColMachineNameOublie"].HeaderText = RM.GetString("ColMachineName");
            dataGridViewOublier.Columns["ColCompNameOublie"].HeaderText = RM.GetString("ColCompName");
            dataGridViewOublier.Columns["ColNippleOublie"].HeaderText = RM.GetString("ColNippleName");
            dataGridViewOublier.Columns["ColTagIdOublie"].HeaderText = RM.GetString("ColTagID");
            dataGridViewOublier.Columns["dataGridViewTextBoxColumn2"].HeaderText = RM.GetString("ColTime") + " (hh:mm:ss)";
            dataGridViewOublier.Columns["dataGridViewTextBoxColumn3"].HeaderText = RM.GetString("ColQty") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewOublier.Columns["dataGridViewTextBoxColumn4"].HeaderText = RM.GetString("ColPress") + " (bars)";
            dataGridViewOublier.Columns["dataGridViewTextBoxColumn5"].HeaderText = RM.GetString("ColNbrConnect");
            dataGridViewOublier.Columns["ColQtyNomOublie"].HeaderText = RM.GetString("ColQtyNomEff") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewOublier.Columns["ColTolGraisseOublie"].HeaderText = RM.GetString("ColTolGraisseEff") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewOublier.Columns["ColPressNomOublie"].HeaderText = RM.GetString("ColPressNomEff") + " (bars)";
            dataGridViewOublier.Columns["ColTolPressOublie"].HeaderText = RM.GetString("ColTolPressEff") + " (bars)";

            dataGridViewAnomalies.Columns["ColMachineAnomalie"].HeaderText = RM.GetString("ColMachineName");
            dataGridViewAnomalies.Columns["ColCompAnomalie"].HeaderText = RM.GetString("ColCompName");
            dataGridViewAnomalies.Columns["ColNippleAnomalie"].HeaderText = RM.GetString("ColNippleName");
            dataGridViewAnomalies.Columns["ColIdAnomalie"].HeaderText = RM.GetString("ColRFID");
            dataGridViewAnomalies.Columns["ColDureeAnomalie"].HeaderText = RM.GetString("ColTime") + " (hh:mm:ss)";
            dataGridViewAnomalies.Columns["ColQtyAnomalie"].HeaderText = RM.GetString("ColQty") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColPressAnomalie"].HeaderText = RM.GetString("ColPress") + " (bars)";
            dataGridViewAnomalies.Columns["ColNbrConnectAnomalie"].HeaderText = RM.GetString("ColNbrConnect");
            dataGridViewAnomalies.Columns["ColError"].HeaderText = RM.GetString("ColError");
            dataGridViewAnomalies.Columns["ColAction"].HeaderText = RM.GetString("ColAction");
            dataGridViewAnomalies.Columns["ColRemarque"].HeaderText = RM.GetString("ColRemarque");
            dataGridViewAnomalies.Columns["ColQtyTotAnomalie"].HeaderText = RM.GetString("ColQtyTot") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyNomAnomalie"].HeaderText = RM.GetString("ColQtyNomEff") + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColTolGraisseAnomalie"].HeaderText = RM.GetString("ColTolGraisseEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyFuiteAn"].HeaderText = RM.GetString("ColQtyFuiteEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyBouch"].HeaderText = RM.GetString("ColQtyBouchEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColPressNomAnomalie"].HeaderText = RM.GetString("ColPressNomEff")+ " (bars)";
            dataGridViewAnomalies.Columns["ColTolPressAnomalie"].HeaderText = RM.GetString("ColTolPressEff")+ " (bars)";
            dataGridViewAnomalies.Columns["ColGraisseurAnomalie"].HeaderText = RM.GetString("ColGraisseurEff");

            dataGridViewAddTag.Columns["ColMachineAdd"].HeaderText = RM.GetString("ColMachineName");
            dataGridViewAddTag.Columns["ColCompAdd"].HeaderText = RM.GetString("ColCompName");
            dataGridViewAddTag.Columns["ColNippleAdd"].HeaderText = RM.GetString("ColNippleName");
            dataGridViewAddTag.Columns["ColRFID"].HeaderText = RM.GetString("ColRFID");
            dataGridViewAddTag.Columns["ColDuree"].HeaderText = RM.GetString("ColTime") + " (hh:mm:ss)";
            dataGridViewAddTag.Columns["ColNbrConnectAddTag"].HeaderText = RM.GetString("ColNbrConnect");
            dataGridViewAddTag.Columns["ColErrorCode"].HeaderText = RM.GetString("ColErrorCode");
            dataGridViewAddTag.Columns["ColGraisseurProg"].HeaderText = RM.GetString("ColGraisseurEff");

            dataGridViewGraisseurs.Columns["ColIdGraisseur"].HeaderText = RM.GetString("ColIdGraisseur");
            dataGridViewGraisseurs.Columns["ColNameUser"].HeaderText = RM.GetString("ColNameUser");

            dataGridViewTagReconnu.Columns["ColQtyTot"].HeaderText = RM.GetString("ColQtyTot")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQtyNomEff"].HeaderText = RM.GetString("ColQtyNomEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColTolGraisseEff"].HeaderText = RM.GetString("ColTolGraisseEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQtyFuiteEff"].HeaderText = RM.GetString("ColQtyFuiteEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQtyBouchEff"].HeaderText = RM.GetString("ColQtyBouchEff")+ " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColPressNomEff"].HeaderText = RM.GetString("ColPressNomEff")+ " (bars)";
            dataGridViewTagReconnu.Columns["ColTolPressEff"].HeaderText = RM.GetString("ColTolPressEff")+ " (bars)";
            dataGridViewTagReconnu.Columns["ColGraisseurEff"].HeaderText = RM.GetString("ColGraisseurEff");
            dataGridViewTagReconnu.Columns["ColumnComment"].HeaderText = RM.GetString("ColumnComment");


        }

        private void ReportTournee_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportTournee");
        }


        private void ListRapport_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime start = DateTime.Now;
            //dataGridViewTagReconnu.Parent = null;
            //dataGridViewOublier.Parent = null;
            //dataGridViewAnomalies.Parent = null;
            //dataGridViewAddTag.Parent = null;
            //dataGridViewGraisseurs.Parent = null;

            SuspendLayout();
            try
            {
                MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHistReport = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
                MINTDataSet.HISTORY_REPORTDataTable dtHistReport = new MINTDataSet.HISTORY_REPORTDataTable();
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
                MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter taHistLub = new Project_Mint.MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter();
                MINTDataSet.HISTORY_LUBRICATORDataTable dtHistLub = new MINTDataSet.HISTORY_LUBRICATORDataTable();
                MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter taReportComment = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter();
                MINTDataSet.HISTORY_REPORT_COMMENTDataTable dtReportComment = new MINTDataSet.HISTORY_REPORT_COMMENTDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();

                TxtRemarques.Text = "";
                CptBouchon = 0;
                CptFuite = 0;
                listBoxBouchon.Items.Clear();
                listBoxFuite.Items.Clear();
                dataGridViewAnomalies.Columns[5].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[6].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[7].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[8].ValueType = typeof(System.Decimal);

                dataGridViewAnomalies.Columns[11].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[12].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[13].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[14].ValueType = typeof(System.Decimal);
                dataGridViewAnomalies.Columns[15].ValueType = typeof(System.Decimal);

                string[] row = null;
                //string[] split = ListRapport.SelectedItem.ToString().Split('-');
                int Duree = 0;
                listBoxAnomalie.Items.Clear();
                dataGridViewTagReconnu.Rows.Clear();
                dataGridViewAnomalies.Rows.Clear();
                dataGridViewAddTag.Rows.Clear();
                dataGridViewOublier.Rows.Clear();
                dataGridViewGraisseurs.Rows.Clear();
                txtMsgAnomalie.Text = "";
                TxtMsgOublie.Text = "";
                txtActionCor.Text = "";
                txtError.Text = "";

                TimeSpan t =new TimeSpan();

                ListeGraisseur = String.Empty;

                taHist.SelectByIdReport(dtHist, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                if (dtHist.Count > 0)
                {
                    LUserName.Text = dtHist[0].NomGraisseur.ToString();
                    lNumSerie.Text = dtHist[0].NumSerieModule.ToString();
                }
                taHist.SelectByTypeIdReport(dtHist, 0, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));                
                foreach (DataRow dr in dtHist)
                {
                    if(!ListeGraisseur.Contains(dr["LubricatorName"].ToString()))
                    {
                        if(ListeGraisseur.Equals(""))
                            ListeGraisseur = dr["LubricatorName"].ToString();
                        else
                            ListeGraisseur+="-"+dr["LubricatorName"].ToString();
                    }
                    t = TimeSpan.FromSeconds(Convert.ToDouble(dr["DureeGraissage"].ToString()));

                    row = new string[] { (dataGridViewTagReconnu.Rows.Count + 1).ToString(), "", "", "", dr["IdNipple"].ToString(), (Convert.ToDecimal(dr["QtyInjected"].ToString()) + Convert.ToDecimal(dr["QtyFuite"].ToString()) + Convert.ToDecimal(dr["QtyBouchon"].ToString())).ToString(), (Convert.ToDecimal(dr["QtyInjected"].ToString()) + Convert.ToDecimal(dr["QtyBouchon"].ToString())).ToString(), dr["QtyRef"].ToString(), dr["TolGraisse"].ToString(), dr["QtyFuite"].ToString(), dr["QtyBouchon"].ToString(), dr["PressMeasured"].ToString(), dr["PressRef"].ToString(), dr["TolPression"].ToString(), string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds), dr["NbrConnect"].ToString(), dr["LubricatorName"].ToString(), dr["Comment"].ToString() };
                    Duree += Convert.ToInt32(dr["DureeGraissage"].ToString());
                    dataGridViewTagReconnu.Rows.Add(row);
                    string tmp = string.Empty;
                    // DSO 8/4/2015

                    taNipple.SelectByIDNipple(dtNipple, Convert.ToInt32(dr["IdNipple"].ToString()));
                    float ToleranceBouchon = (float)(Convert.ToDouble(dr["QtyRef"].ToString()) * Convert.ToDouble(dtNipple[0].AnomalieBouchon.ToString())) / 100;
                    float ToleranceFuite = (float)(Convert.ToDouble(dr["QtyRef"].ToString()) * Convert.ToDouble(dtNipple[0].AnomalieFuite.ToString())) / 100;
                        //0; //(float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieFuite) / 100;

                    if (dr["Anomalie"].ToString().Trim().Equals("FUITE") || Convert.ToDouble(dr["QtyFuite"].ToString()) - ToleranceFuite > 0)
                        tmp= "-FUITE";
                    if (dr["Anomalie"].ToString().Trim().Equals("BOUCHON") || Convert.ToDouble(dr["QtyBouchon"].ToString()) - ToleranceBouchon > 0)
                        tmp=tmp+ "-BOUCHON";
                    //if(!tmp.Equals(string.Empty))
                    //    listBoxAnomalie.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString() + tmp);
                    if (tmp.Contains("BOUCHON"))
                    { listBoxBouchon.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptBouchon += 1; }
                    if (tmp.Contains("FUITE"))
                    { listBoxFuite.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptFuite += 1; }
                        
                }

                taHist.SelectByTypeIdReport(dtHist, 1, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                foreach (DataRow dr in dtHist)
                {
                    if (!ListeGraisseur.Contains(dr["LubricatorName"].ToString()))
                    {
                        if (ListeGraisseur.Equals(""))
                            ListeGraisseur = dr["LubricatorName"].ToString();
                        else
                            ListeGraisseur += "-" + dr["LubricatorName"].ToString();
                    }
                    t = TimeSpan.FromSeconds(Convert.ToDouble(dr["DureeGraissage"].ToString()));
                    row = new string[] { "", "", "", dr["Remarque"].ToString(), dr["IdNipple"].ToString(), (Convert.ToDecimal(dr["QtyInjected"].ToString()) + Convert.ToDecimal(dr["QtyFuite"].ToString()) + Convert.ToDecimal(dr["QtyBouchon"].ToString())).ToString(), (Convert.ToDecimal(dr["QtyInjected"].ToString()) + Convert.ToDecimal(dr["QtyBouchon"].ToString())).ToString(), dr["QtyRef"].ToString(), dr["TolGraisse"].ToString(), dr["IdError"].ToString(), dr["CommentError"].ToString(), dr["QtyFuite"].ToString(), dr["QtyBouchon"].ToString(), dr["PressMeasured"].ToString(), dr["PressRef"].ToString(), dr["TolPression"].ToString(), string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds), dr["NbrConnect"].ToString(), dr["LubricatorName"].ToString() };
                    dataGridViewAnomalies.Rows.Add(row);
                }

                //Add tag
                taHist.SelectByTypeIdReport(dtHist, 2, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                foreach (DataRow dr in dtHist)
                {
                    if (!ListeGraisseur.Contains(dr["LubricatorName"].ToString()))
                    {
                        if (ListeGraisseur.Equals(""))
                            ListeGraisseur = dr["LubricatorName"].ToString();
                        else
                            ListeGraisseur += "-" + dr["LubricatorName"].ToString();
                    }
                    row = new string[] { "", "", "", dr["RFID"].ToString(), dr["DureeGraissage"].ToString(), dr["NbrConnect"].ToString(), dr["IdError"].ToString(), dr["LubricatorName"].ToString() };
                    dataGridViewAddTag.Rows.Add(row);
                    if (dr["IdError"].ToString().Equals("9"))
                        dataGridViewAddTag.Rows[dataGridViewAddTag.Rows.Count-1].DefaultCellStyle.BackColor = Color.Red;
                    
                }

                taHist.SelectByTypeIdReport(dtHist, 3, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                foreach (DataRow dr in dtHist)
                {
                    t = TimeSpan.FromSeconds(Convert.ToDouble(dr["DureeGraissage"].ToString()));
                    row = new string[] { "", "", "", dr["IdNipple"].ToString(), dr["QtyInjected"].ToString(), dr["QtyRef"].ToString(), dr["TolGraisse"].ToString(), dr["PressMeasured"].ToString(), dr["PressRef"].ToString(), dr["TolPression"].ToString(), string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds), dr["NbrConnect"].ToString(), dr["IdError"].ToString(), dr["CommentError"].ToString() };
                    dataGridViewOublier.Rows.Add(row);
                }
                RefreshAllGrid();
                taHistReport.FillBy(dtHistReport, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                if (!dtHistReport[0].NomPlanification.Contains("(manuel)"))
                    PaintTolGreasePressure();
                
                
                if (dtHistReport.Count > 0)
                {
                    LNbrTot.Text = dataGridViewTagReconnu.Rows.Count + "/" + dtHistReport[0].NbrTotPoint.ToString();
                    TimeSpan ts = TimeSpan.FromSeconds(Duree);
                    LDuree.Text = string.Format("{0:D2}:{1:D2}:{2:D2}", ts.Hours, ts.Minutes, ts.Seconds);//ts.ToString();//Duree.ToString() + " sec";
                    if (!dtHistReport[0].Comment.Equals(""))
                    {
                        lComment.Visible = true;
                        txtComment.Visible = true;
                        lComment.Text = RM.GetString("lComment");// +" " + dtHistReport[0].Comment.Replace("\r\n", " ").ToString();
                        txtComment.Text = dtHistReport[0].Comment.ToString();
                    }
                    else
                    {
                        lComment.Visible = false;
                        txtComment.Visible = false;
                    }
                }

                //Tab graisseur
                taHistLub.SelectFromIdReport(dtHistLub, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                int trouve=0;
                foreach (DataRow dr in dtHistLub)
	            {
                    if (ListeGraisseur.Equals(""))
                    {
                        ListeGraisseur = dr["NomGraisseur"].ToString();
                    }
                    if (ListeGraisseur.Contains(dr["NomGraisseur"].ToString()))
                    {
                        row = new string[] { "", dr["Rfid"].ToString(), dr["IdHistLubricator"].ToString(), dr["NomGraisseur"].ToString(), dr["Changement"].ToString() };

                        foreach (DataGridViewRow dr2 in dataGridViewGraisseurs.Rows)
                        {
                            if (dr2.Cells[3].Value.ToString().Equals(dr["NomGraisseur"].ToString()))
                                trouve = 1;
                        }
                        if(trouve.Equals(0))
                            dataGridViewGraisseurs.Rows.Add(row);
                    }
	            }
                LUserName.Text = ListeGraisseur;
                
                //Search report comment
                taReportComment.SelectByIdReport(dtReportComment, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                foreach (DataRow dr in dtReportComment)
                {
                    TxtRemarques.Text = dr["Remarque"].ToString();
                }

                if (CptBouchon > 0)
                    listBoxAnomalie.Items.Add("BOUCHON (" + CptBouchon + ")");
                if (CptFuite > 0)
                    listBoxAnomalie.Items.Add("FUITE (" + CptFuite + ")");
            }
            catch (Exception ex) { ex.ToString(); }
            //ResumeLayout();
            TimeSpan timeItTook = DateTime.Now - start;
            //MessageBox.Show(timeItTook.TotalSeconds.ToString());
        }

        private decimal MinimumGreaseQuantity(decimal nominalQuantity, decimal tolerance)
        {
            if (tolerance <= 0 || tolerance >= nominalQuantity)
                return nominalQuantity;
            return nominalQuantity - tolerance;
        }

        private decimal MaximumGreaseQuantity(decimal nominalQuantity, decimal tolerance)
        {
            if (tolerance <= 0 || tolerance >= nominalQuantity)
                return nominalQuantity;
            return nominalQuantity + tolerance;
        }
        private void PaintTolGreasePressure()//Verifie que la quantite ne depasse pas la tolérance
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();

            for (int i = dataGridViewTagReconnu.Rows.Count - 1; i >= 0; i--)
            {
                DataGridViewRow rowGrid = dataGridViewTagReconnu.Rows[i];
                decimal qty = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColQty"].ColumnIndex].Value.ToString());
                decimal qtyTol = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColTolGraisseEff"].ColumnIndex].Value.ToString());
                decimal pres = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColPress"].ColumnIndex].Value.ToString());
                decimal presTol = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColTolPressEff"].ColumnIndex].Value.ToString());
                taTrans.SelectByIDALLPoints(dtTrans, Convert.ToInt32(rowGrid.Cells[rowGrid.Cells["ColTagID"].ColumnIndex].Value.ToString()));
                if (dtTrans.Count == 0)
                    continue;

                decimal nominalQty = (decimal)dtTrans[0].GreaseQuantity;
                decimal minQty = MinimumGreaseQuantity(nominalQty, qtyTol);
                decimal maxQty = MaximumGreaseQuantity(nominalQty, qtyTol);
                if (qty < minQty || qty > maxQty)// || (pres < ((decimal)dtTrans[0].RefPressure - presTol)))
                {
                    string remark = qty < minQty ? "PEU GRAISSE " : "TROP GRAISSE ";
                    string[] anomalyRow = new string[] {
                        rowGrid.Cells[rowGrid.Cells["ColMachineName"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColCompName"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColNippleName"].ColumnIndex].Value.ToString(),
                        remark,
                        rowGrid.Cells[rowGrid.Cells["ColTagID"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColQtyTot"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColQty"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColQtyNomEff"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColTolGraisseEff"].ColumnIndex].Value.ToString(),
                        "-1",
                        "None",
                        rowGrid.Cells[rowGrid.Cells["ColQtyFuiteEff"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColQtyBouchEff"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColPress"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColPressNomEff"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColTolPressEff"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColTime"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColNbrConnect"].ColumnIndex].Value.ToString(),
                        rowGrid.Cells[rowGrid.Cells["ColGraisseurEff"].ColumnIndex].Value.ToString()
                    };
                    dataGridViewAnomalies.Rows.Add(anomalyRow);
                    dataGridViewTagReconnu.Rows.RemoveAt(i);
                }
            }
        }
        private void RefreshGridTransponderEffectue()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
            {
                taNipple.SelectByIDNipple(dtNipple,Convert.ToInt32(dataGridViewTagReconnu["ColTagID", i].Value.ToString()));
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewTagReconnu["ColCompName", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewTagReconnu["ColMachineName", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewTagReconnu["ColNippleName", i].Value = dtNipple[0].TransponderName.ToString();
                }
            }
        }

        private void RefreshGridTransponderOublie()
        {

            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewOublier.Rows.Count; i++)
            {
                taNipple.SelectByIDNipple(dtNipple, Convert.ToInt32(dataGridViewOublier["ColTagIdOublie", i].Value.ToString()));
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewOublier["ColCompNameOublie", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewOublier["ColMachineNameOublie", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewOublier["ColNippleOublie", i].Value = dtNipple[0].TransponderName.ToString();
                }
            }
        }

        private void RefreshGridTransponderAnomalie()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewAnomalies.Rows.Count; i++)
            {
                taNipple.SelectByIDNipple(dtNipple,Convert.ToInt32(dataGridViewAnomalies["ColIdAnomalie", i].Value.ToString()));
                //taNipple.SelectByRFIDTypeAll(dtNipple,dataGridViewAnomalies["ColIdAnomalie", i].Value.ToString());
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewAnomalies["ColCompAnomalie", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewAnomalies["ColMachineAnomalie", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewAnomalies["ColNippleAnomalie", i].Value = dtNipple[0].TransponderName.ToString();
                }
                else
                {
                    dataGridViewAnomalies["ColCompAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColMachineAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColNippleAnomalie", i].Value = "INCONNU";
                }
            }
        }

        private void RefreshGridTransponderAjoutTag()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewAddTag.Rows.Count; i++)
            {
                taNipple.SelectByRFIDTypeAll(dtNipple, dataGridViewAddTag["ColRFID", i].Value.ToString());
                if(dtNipple.Count.Equals(0))
                    taNipple.SelectByIDNipple(dtNipple,Convert.ToInt32(dataGridViewAddTag["ColRFID", i].Value.ToString()));
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewAddTag["ColCompAdd", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewAddTag["ColMachineAdd", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewAddTag["ColNippleAdd", i].Value = dtNipple[0].TransponderName.ToString();
                }
                else
                {
                    dataGridViewAddTag["ColCompAdd", i].Value = "INCONNU";
                    dataGridViewAddTag["ColNippleAdd", i].Value = "INCONNU";
                    dataGridViewAddTag["ColMachineAdd", i].Value = "INCONNU";
                }
            }
        }

        private void RefreshAllGrid()
        {
            RefreshGridTransponderEffectue();
            RefreshGridTransponderOublie();
            RefreshGridTransponderAnomalie();
            RefreshGridTransponderAjoutTag();
            txtTotalAnomalie.Text = dataGridViewAnomalies.Rows.Count.ToString();
            txtTotalOublie.Text = dataGridViewOublier.Rows.Count.ToString();
            txtTotalTag.Text = dataGridViewAddTag.Rows.Count.ToString();
        }

        private void dataGridViewAnomalies_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                taMsg.SelectByID(dtMsg,Convert.ToInt32(dataGridViewAnomalies["ColError", dataGridViewAnomalies.SelectedRows[0].Index].Value));
                groupBoxRemarques.Visible = true;
                PaintCheckError();
                txtMsgAnomalie.Text = dtMsg[0].ErrorMsg.ToString();
                txtActionCor.Text = dataGridViewAnomalies["ColAction", dataGridViewAnomalies.SelectedRows[0].Index].Value.ToString();
            }
            catch (Exception ex) { ex.ToString(); txtMsgAnomalie.Text = ""; txtActionCor.Text = ""; }
        }

        private void PaintCheckError()
        {
            foreach (DataGridViewRow row in dataGridViewAnomalies.Rows)
            {
                if (row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString().Equals(""))
                    row.DefaultCellStyle.BackColor = Color.Yellow;
                else
                    row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        private void dataGridViewAddTag_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                string code = dataGridViewAddTag["ColErrorCode", dataGridViewAddTag.SelectedRows[0].Index].Value.ToString();
                if (!code.Equals("0"))
                {
                    if (code.Equals("1"))
                        txtError.Text = RM.GetString("WriteError");
                    else
                        txtError.Text = RM.GetString("WriteTagError");
                }
                else
                    txtError.Text = RM.GetString("OK");
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void listBoxAnomalie_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                //string[] split = listBoxAnomalie.SelectedItem.ToString().Split('-');
                //for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                //{
                //    dataGridViewTagReconnu.Rows[i].Selected = false;
                //}
                //dataGridViewTagReconnu.Rows[Convert.ToInt32(split[0].ToString()) - 1].Selected = true;
                if (listBoxAnomalie.SelectedItem.ToString().Contains("BOUCHON"))
                {
                    for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[i].Selected = false;
                    }
                    for (int i = 0; i < listBoxBouchon.Items.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[Convert.ToInt32(listBoxBouchon.Items[i].ToString()) - 1].Selected = true;
                    }
                }
                else if (listBoxAnomalie.SelectedItem.ToString().Contains("FUITE"))
                {
                    for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[i].Selected = false;
                    }
                    for (int i = 0; i < listBoxFuite.Items.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[Convert.ToInt32(listBoxFuite.Items[i].ToString()) - 1].Selected = true;
                    }
                }
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorSelection"), RM.GetString("Information")); }
        }

        private void bExportExcel_Click(object sender, EventArgs e)
        {
            if (ListRapport.Items.Count > 0)
            {
                CreateExcelReport();
            }
            else
                MessageBox.Show(RM.GetString("ErrorSelectionDate"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string CreateExcelReport()
        {
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;
            int ligne = 0;
            int ligneFix = 0;

            // 28/02/2017 DSO : System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            // 28/02/2017 DSO : System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            taConfig.Fill(dtConfig);
            #region header
            string[] tmp = ListRapport.SelectedItem.ToString().Split('-');
            xlWorkSheet.Cells[1, 1] = RM.GetString("XLS_RAPPORTNUM").ToUpper() + tmp[1].ToString();
            xlWorkSheet.Cells[2, 1] = RM.GetString("XLS_DATETOURNEE").ToUpper() + mcTournee.SelectionRange.Start.Day + "/" + mcTournee.SelectionRange.Start.Month + "/" + mcTournee.SelectionRange.Start.Year;
            xlWorkSheet.Cells[3, 1] = RM.GetString("XLS_TOTALPOINTSREALISE").ToUpper() + LNbrTot.Text;
            xlWorkSheet.Cells[4, 1] = RM.GetString("XLS_TOTALANOMALIES").ToUpper() + dataGridViewAnomalies.Rows.Count.ToString();
            xlWorkSheet.Cells[5, 1] = RM.GetString("XLS_TOTALAJOUTTAG").ToUpper() + dataGridViewAddTag.Rows.Count.ToString();
            xlWorkSheet.Cells[6, 1] = RM.GetString("XLS_NOMGRAISSEUR").ToUpper() + LUserName.Text;
            xlWorkSheet.Cells[7, 1] = RM.GetString("XLS_TEMPSDEGRAISSAGE").ToUpper() + LDuree.Text;
            xlWorkSheet.Cells[8, 1] = RM.GetString("XLS_NUMMODULE").ToUpper() + lNumSerie.Text;
            xlWorkSheet.Cells[9, 1] = txtComment.Text;
            chartRange = xlWorkSheet.get_Range("A1", "A9");
            chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Gainsboro);
            xlWorkSheet.Cells[1, 3] = RM.GetString("XLS_LEGENDE").ToUpper();
            xlWorkSheet.Cells[1, 4] = RM.GetString("XLS_PEUGRAISSE").ToUpper();
            xlWorkSheet.Cells[2, 4] = RM.GetString("XLS_TROPGRAISSE").ToUpper();

            chartRange = xlWorkSheet.get_Range("D1", "D1");
            chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Yellow);
            chartRange = xlWorkSheet.get_Range("D2", "D2");
            chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.DarkOrange);
            #endregion
            ligne = 11;


            #region remarque

            xlWorkSheet.Cells[ligne, 1] = RM.GetString("XLS_REMARQUES").ToUpper();
            chartRange = xlWorkSheet.get_Range("a" + ligne, "a" + ligne);
            chartRange.Font.Bold = true;
            //chartRange.EntireColumn.AutoFit();
            ligne += 1;

            for (int i = 0; i < TxtRemarques.Lines.Length;i++ )
            {
                chartRange = xlWorkSheet.get_Range("b" + ligne, "j" + ligne);
                chartRange.Merge(true);
                chartRange.EntireRow.AutoFit();
                xlWorkSheet.Cells[ligne, 2] = TxtRemarques.Lines[i].ToString();
                ligne += 1;
            }
            //chartRange = xlWorkSheet.get_Range("b" + ligne, "j" + ligne);
            //chartRange.Merge(true);
            //chartRange.EntireRow.AutoFit();
            //xlWorkSheet.Cells[ligne, 2] = TxtRemarques.Text;
            #endregion

            ligne +=2;
            #region Nipple effectue
            xlWorkSheet.Cells[ligne, 1] = RM.GetString("XLS_EFF_EFFECTUE").ToUpper();
            chartRange = xlWorkSheet.get_Range("a" + ligne, "a" + ligne);
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();

            ligne += 1;
            xlWorkSheet.Cells[ligne, 2] = RM.GetString("XLS_EFF_NUM").ToUpper();
            xlWorkSheet.Cells[ligne, 3] = RM.GetString("XLS_EFF_LIGNE_SECTION").ToUpper();
            xlWorkSheet.Cells[ligne, 4] = RM.GetString("XLS_EFF_MACHINE_EQUIPEMENT").ToUpper();
            xlWorkSheet.Cells[ligne, 5] = RM.GetString("XLS_EFF_COMPOSANT_GRAISSEUR").ToUpper();
            xlWorkSheet.Cells[ligne, 6] = RM.GetString("XLS_EFF_QTY_TOTALE_INJECTEE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 7] = RM.GetString("XLS_EFF_QTY_REELLE_INJECTEE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 8] = RM.GetString("XLS_EFF_QTY_NOMINALE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 9] = RM.GetString("XLS_EFF_TOLERANCE_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 10] = RM.GetString("XLS_EFF_FUITE_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 11] = RM.GetString("XLS_EFF_BOUCHON_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 12] = RM.GetString("XLS_EFF_PRESSION_MAX_MESUREE").ToUpper();
            xlWorkSheet.Cells[ligne, 13] = RM.GetString("XLS_EFF_PRESSION_NOMINALE").ToUpper();
            xlWorkSheet.Cells[ligne, 14] = RM.GetString("XLS_EFF_TOLERANCE_PRESSION").ToUpper();
            xlWorkSheet.Cells[ligne, 15] = RM.GetString("XLS_EFF_DUREE_GRAISSAGE").ToUpper();
            xlWorkSheet.Cells[ligne, 16] = RM.GetString("XLS_EFF_NOM_GRAISSEUR").ToUpper();
            xlWorkSheet.Cells[ligne, 17] = RM.GetString("XLS_EFF_COMMENTAIRE").ToUpper();

            chartRange = xlWorkSheet.get_Range("a" + ligne, "r" + ligne);
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();

            ligne += 1;
            int cpt = 0;
            ligneFix = ligne;
            for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
            {
                cpt = 0;
                for (int j = 0; j < dataGridViewTagReconnu.Rows[i].Cells.Count; j++)
                {
                    if (dataGridViewTagReconnu[j, i].ColumnIndex != 4 && dataGridViewTagReconnu[j, i].ColumnIndex != 15)
                    { xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dataGridViewTagReconnu[j, i].Value.ToString(); cpt++; }

                }
                if (dataGridViewTagReconnu.Rows[i].DefaultCellStyle.BackColor.Name.ToString().Equals("Yellow"))
                {
                    chartRange = xlWorkSheet.get_Range("b" + (i + ligneFix), "p" + (i + ligneFix));
                    chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Yellow);
                }
                else if (dataGridViewTagReconnu.Rows[i].DefaultCellStyle.BackColor.Name.ToString().Equals("DarkOrange"))
                {
                    chartRange = xlWorkSheet.get_Range("b" + (i + ligneFix), "p" + (i + ligneFix));
                    chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.DarkOrange);
                }
                ligne += 1;
            }
            #endregion

            ligne += 2;

            #region nipple oublie
            xlWorkSheet.Cells[ligne, 1] = RM.GetString("XLS_N_EFF_NF").ToUpper();
            ligne += 2;
            xlWorkSheet.Cells[ligne, 2] = RM.GetString("XLS_EFF_LIGNE_SECTION").ToUpper();
            xlWorkSheet.Cells[ligne, 3] = RM.GetString("XLS_EFF_MACHINE_EQUIPEMENT").ToUpper();
            xlWorkSheet.Cells[ligne, 4] = RM.GetString("XLS_EFF_COMPOSANT_GRAISSEUR").ToUpper();
            xlWorkSheet.Cells[ligne, 5] = RM.GetString("XLS_EFF_QTY_NOMINALE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 6] = RM.GetString("XLS_EFF_TOLERANCE_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 7] = RM.GetString("XLS_EFF_PRESSION_MAX_MESUREE").ToUpper();
            xlWorkSheet.Cells[ligne, 8] = RM.GetString("XLS_EFF_PRESSION_NOMINALE").ToUpper();
            xlWorkSheet.Cells[ligne, 9] = RM.GetString("XLS_EFF_TOLERANCE_PRESSION").ToUpper();
            xlWorkSheet.Cells[ligne, 10] = RM.GetString("XLS_N_EFF_RAISON").ToUpper();
            xlWorkSheet.Cells[ligne, 11] = RM.GetString("XLS_N_EFF_ACTION_CORRECTIVE").ToUpper();

            chartRange = xlWorkSheet.get_Range("a" + (ligne - 2), "k" + ligne);
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();

            ligne += 1;
            ligneFix = ligne;
            
            for (int i = 0; i < dataGridViewOublier.Rows.Count; i++)
            {
                cpt = 0;
                for (int j = 0; j < dataGridViewOublier.Rows[i].Cells.Count; j++)
                {
                    if (dataGridViewOublier[j, i].ColumnIndex != 3 && dataGridViewOublier[j, i].ColumnIndex != 4 && dataGridViewOublier[j, i].ColumnIndex != 11 && dataGridViewOublier[j, i].ColumnIndex != 10)
                    {
                        if (dataGridViewOublier[j, i].ColumnIndex.Equals(12))
                        {
                            taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewOublier[j, i].Value.ToString()));
                            if (dtMsg.Count > 0)
                                xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dtMsg[0].ErrorMsg.ToString();
                            else
                                xlWorkSheet.Cells[i + ligneFix, cpt + 2] = "";
                        }
                        else
                            xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dataGridViewOublier[j, i].Value.ToString(); 
                        cpt++;
                    }
                }
                ligne += 1;
            }
            #endregion

            ligne += 2;

            #region anomalie
            xlWorkSheet.Cells[ligne, 1] = RM.GetString("XLS_ANOMALIES").ToUpper();
            ligne += 2;
            xlWorkSheet.Cells[ligne, 2] = RM.GetString("XLS_EFF_LIGNE_SECTION").ToUpper();
            xlWorkSheet.Cells[ligne, 3] = RM.GetString("XLS_EFF_MACHINE_EQUIPEMENT").ToUpper();
            xlWorkSheet.Cells[ligne, 4] = RM.GetString("XLS_EFF_COMPOSANT_GRAISSEUR").ToUpper();
            xlWorkSheet.Cells[ligne, 5] = RM.GetString("XLS_ANOMALIES_ANOMALIE").ToUpper();
            xlWorkSheet.Cells[ligne, 6] = RM.GetString("XLS_EFF_QTY_TOTALE_INJECTEE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 7] = RM.GetString("XLS_EFF_QTY_REELLE_INJECTEE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 8] = RM.GetString("XLS_EFF_QTY_NOMINALE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 9] = RM.GetString("XLS_EFF_TOLERANCE_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 10] = RM.GetString("XLS_N_EFF_RAISON").ToUpper();
            xlWorkSheet.Cells[ligne, 11] = RM.GetString("XLS_N_EFF_ACTION_CORRECTIVE").ToUpper();
            xlWorkSheet.Cells[ligne, 12] = RM.GetString("XLS_EFF_FUITE_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 13] = RM.GetString("XLS_EFF_BOUCHON_GRAISSE").ToUpper() + " (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[ligne, 14] = RM.GetString("XLS_EFF_PRESSION_MAX_MESUREE").ToUpper();
            xlWorkSheet.Cells[ligne, 15] = RM.GetString("XLS_EFF_PRESSION_NOMINALE").ToUpper();
            xlWorkSheet.Cells[ligne, 16] = RM.GetString("XLS_EFF_TOLERANCE_PRESSION").ToUpper();

            xlWorkSheet.Cells[ligne, 17] = RM.GetString("XLS_DUREE_GRAISSAGE").ToUpper();
            xlWorkSheet.Cells[ligne, 18] = RM.GetString("XLS_NOM_GRAISSEUR").ToUpper();

            chartRange = xlWorkSheet.get_Range("a" + (ligne - 2), "r" + ligne);
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();

            ligne += 1;
            ligneFix = ligne;
            for (int i = 0; i < dataGridViewAnomalies.Rows.Count; i++)
            {
                cpt = 0;
                for (int j = 0; j < dataGridViewAnomalies.Rows[i].Cells.Count; j++)
                {
                    if (dataGridViewAnomalies[j, i].ColumnIndex != 4 && dataGridViewAnomalies[j, i].ColumnIndex != 17)
                    {
                        if (dataGridViewAnomalies[j, i].ColumnIndex.Equals(3))
                        {
                            xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dataGridViewAnomalies[j, i].Value.ToString().ToLower();
                        }                        
                        else if (dataGridViewAnomalies[j, i].ColumnIndex.Equals(9))
                        {
                            taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewAnomalies[j, i].Value.ToString()));
                            if (dtMsg.Count > 0)
                                xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dtMsg[0].ErrorMsg.ToString();
                            else
                                xlWorkSheet.Cells[i + ligneFix, cpt + 2] = "";
                        }
                        else
                            xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dataGridViewAnomalies[j, i].Value.ToString(); 
                        cpt++;
                    }
                }
                ligne += 1;
            }
            #endregion

            ligne += 2;

            #region addTag
            xlWorkSheet.Cells[ligne, 1] = RM.GetString("XLS_TAG_PROGRAMME").ToUpper(); 
            ligne += 2;
            xlWorkSheet.Cells[ligne, 2] = RM.GetString("XLS_EFF_LIGNE_SECTION").ToUpper();
            xlWorkSheet.Cells[ligne, 3] = RM.GetString("XLS_EFF_MACHINE_EQUIPEMENT").ToUpper();
            xlWorkSheet.Cells[ligne, 4] = RM.GetString("XLS_EFF_COMPOSANT_GRAISSEUR").ToUpper();
            xlWorkSheet.Cells[ligne, 5] = RM.GetString("XLS_RFID").ToUpper();
            xlWorkSheet.Cells[ligne, 6] = RM.GetString("XLS_NOM_GRAISSEUR").ToUpper();

            chartRange = xlWorkSheet.get_Range("a" + (ligne - 2), "f" + ligne);
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();

            ligne += 1;
            ligneFix = ligne;
            for (int i = 0; i < dataGridViewAddTag.Rows.Count; i++)
            {
                cpt = 0;
                for (int j = 0; j < dataGridViewAddTag.Rows[i].Cells.Count; j++)
                {
                    if (dataGridViewAddTag[j, i].ColumnIndex != 4 && dataGridViewAddTag[j, i].ColumnIndex != 5 && dataGridViewAddTag[j, i].ColumnIndex != 6)
                    {
                        xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dataGridViewAddTag[j, i].Value.ToString(); cpt++;
                    }
                }
                if (dataGridViewAddTag.Rows[i].DefaultCellStyle.BackColor.Name.ToString().Equals("Red"))
                {
                    chartRange = xlWorkSheet.get_Range("b" + (i + ligneFix), "f" + (i + ligneFix));
                    chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
                }
                ligne += 1;
            }
            #endregion

            ligne += 2;

            #region Utilisateur
            xlWorkSheet.Cells[ligne, 1] = RM.GetString("XLS_UTILISATEURS_GRAISSEURS").ToUpper();
            ligne += 2;
            xlWorkSheet.Cells[ligne, 2] = RM.GetString("XLS_IDENTIFIANT").ToUpper();
            xlWorkSheet.Cells[ligne, 3] = RM.GetString("XLS_NOM").ToUpper();

            chartRange = xlWorkSheet.get_Range("a" + (ligne - 2), "c" + ligne);
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();
            ligne += 1;
            ligneFix = ligne;
            for (int i = 0; i < dataGridViewGraisseurs.Rows.Count; i++)
            {
                cpt = 0;
                for (int j = 0; j < dataGridViewGraisseurs.Rows[i].Cells.Count; j++)
                {
                    if (dataGridViewGraisseurs[j, i].ColumnIndex != 0 && dataGridViewGraisseurs[j, i].ColumnIndex != 1 && dataGridViewGraisseurs[j, i].ColumnIndex != 4)
                    {
                        xlWorkSheet.Cells[i + ligneFix, cpt + 2] = dataGridViewGraisseurs[j, i].Value.ToString(); cpt++;
                    }
                }
                ligne += 1;
            }
            #endregion

            
            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;
            string res = "";
            if (result == DialogResult.OK)
            {
                xlWorkBook.CheckCompatibility = false;
                chartRange = xlWorkSheet.get_Range("a1", "n" + ligne);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlExcel12, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();
                res = savFile.ToString();
                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
                MessageBox.Show(RM.GetString("SaveComplete"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return res;
        }


        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Exception Occured while releasing object ", "Erro ao liberar o objeto: ") + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    System.Diagnostics.Process.Start("mailto:something@somewhere.com?subject=hello&attachment=c:\\chicken.xls");
        //}

        private void AddBoldDateToMC()
        {
            MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            MINTDataSet.HISTORY_REPORTDataTable dtHist = new MINTDataSet.HISTORY_REPORTDataTable();

            taHist.Fill(dtHist);
            foreach (DataRow dr in dtHist)
            {
                mcTournee.AddBoldedDate(Convert.ToDateTime(dr["DateReport"].ToString()));
            }
            mcTournee.SetDate(DateTime.Now.AddMonths(1));
            mcTournee.SetDate(DateTime.Now);
        }

        private void mcTournee_DateSelected(object sender, DateRangeEventArgs e)
        {


            MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            MINTDataSet.HISTORY_REPORTDataTable dtHist = new MINTDataSet.HISTORY_REPORTDataTable();

            dataGridViewTagReconnu.Rows.Clear();
            dataGridViewAnomalies.Rows.Clear();
            dataGridViewAddTag.Rows.Clear();
            dataGridViewOublier.Rows.Clear();
            txtMsgAnomalie.Text = "";
            TxtMsgOublie.Text = "";
            txtActionCor.Text = "";
            txtError.Text = "";
            ListRapport.Items.Clear();
            listBoxTmp.Items.Clear();
            DateTime d =Convert.ToDateTime(e.Start.ToShortDateString());
            taHist.SelectByDate(dtHist, d.Date.Year, d.Date.Month, d.Date.Day);
            foreach (DataRow dr in dtHist)
            {
                //ListRapport.Items.Add("Rapport - " + dr["IdReportHistory"].ToString());
                listBoxTmp.Items.Add(dr["IdReportHistory"].ToString());
                ListRapport.Items.Add(dr["NomPlanification"].ToString() + " - " + dr["DateReport"].ToString());
            }
            if (ListRapport.Items.Count > 0)
                ListRapport.SelectedIndex = 0;


        }
        
        private void bSendEMail_Click(object sender, EventArgs e)
        {
            if (ListRapport.Items.Count > 0)
            {
            
                string path=CreateExcelReport();
                if (!path.Equals(""))
                {

                    MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                    MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
                    taConfig.Fill(dtConfig);
                string greaseUnity = dtConfig.Count > 0 ? dtConfig[0].GreaseUnity.ToString().Trim() : "g";

                    string email = "comunicacao@vija.com.br";
                    string subject = "Report-";

                    if (dtConfig.Count == 1)
                    {
                        if (dtConfig[0].LanguageUsed == "Português")
                        {
                            email = "comunicacao@vija.com.br";
                            subject = "Relatorio-";
                        }
                        else
                            if (dtConfig[0].LanguageUsed == "Français")
                            {
                                email = "comunicacao@vija.com.br";
                                subject = "Rapport-";
                            }
                            else
                                if (dtConfig[0].LanguageUsed == "English")
                                {
                                    email = "comunicacao@vija.com.br";
                                    subject = "Report-";
                                }


                    }

                    // Create the Outlook application.
                    Outlook.Application oApp = new Outlook.Application();
                    // Create a new mail item.
                    Outlook.MailItem oMsg = (Outlook.MailItem)oApp.CreateItem(Outlook.OlItemType.olMailItem);
                    // Set HTMLBody. 
                    //add the body of the email
                    oMsg.HTMLBody = "";
                    //Add an attachment.
                    String sDisplayName = subject + DateTime.Now.ToString();
                    int iAttachType = (int)Outlook.OlAttachmentType.olByValue;
                    //now attached the file
                    Outlook.Attachment oAttach = oMsg.Attachments.Add(path, iAttachType, 1, sDisplayName);
                    //Subject line
                    oMsg.Subject = subject + DateTime.Now.ToString();
                    // Add a recipient.
                    Outlook.Recipients oRecips = (Outlook.Recipients)oMsg.Recipients;
                    // Change the recipient in the next line if necessary.
                    Outlook.Recipient oRecip = (Outlook.Recipient)oRecips.Add(email);
                    oRecip.Resolve();

                    // If you want to, display the message.
                    oMsg.Display(true);  //modal
                }
            }
            else
                MessageBox.Show(RM.GetString("ErrorSelectionDate"), Project_Mint.Data.UiTranslation.Text("Information", "Informação"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        
        }

        private void bDetailGraph_Click(object sender, EventArgs e)
        {
            double[] tab = new double[2];
            double[] tabAnom = new double[9];
            try
            {
                tab[0] = dataGridViewTagReconnu.Rows.Count;
                tab[1] = dataGridViewOublier.Rows.Count;

                for (int i = 0; i < 8; i++)
                {
                    tabAnom[i] = 0;
                }
                for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                {
                    if (Convert.ToDecimal(dataGridViewTagReconnu["ColQtyFuiteEff", i].Value.ToString()) > 0)
                        tabAnom[0] += 1;
                    if (Convert.ToDecimal(dataGridViewTagReconnu["ColQtyBouchEff", i].Value.ToString()) > 0)
                        tabAnom[1] += 1;
                }
                for (int i = 0; i < dataGridViewAnomalies.Rows.Count; i++)
                {
                    if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("GRAISSAGE HORS TOURNEE"))
                        tabAnom[2] += 1;
                    if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("GRAISSE INCOMP."))
                        tabAnom[3] += 1;
                    if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("ABSENCE DE TAG"))
                        tabAnom[4] += 1;
                    if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("PEU GRAISS"))
                        tabAnom[5] += 1;
                    if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("TROP GRAISS"))
                        tabAnom[6] += 1;
                    if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("GRAISSAGE DANS LE VIDE"))
                        tabAnom[7] += 1;
                    //if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Equals("Graissage dans le vide/Pas RFID installé"))
                    //    tabAnom[8] += 1;
                }
            
                DetailGraph fen = new DetailGraph(tab, tabAnom, ListRapport.SelectedItem.ToString());
                fen.Text = RM.GetString("bDetailGraph");
                fen.Show();
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorSelection"), Project_Mint.Data.UiTranslation.Text("Information", "Informação"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dataGridViewOublier_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewOublier["ColErrCode", dataGridViewOublier.SelectedRows[0].Index].Value));
                groupBox1.Visible = true;
                TxtMsgOublie.Text = dtMsg[0].ErrorMsg.ToString();
                //cbbCodeErr.SelectedValue = dataGridViewOublier["ColErrCode", dataGridViewOublier.SelectedRows[0].Index].Value;
                TxtAction2.Text = dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value.ToString();
            }
            catch (Exception ex) { ex.ToString(); TxtMsgOublie.Text = ""; TxtAction2.Text = ""; }
        }

        private string FormatReportDecimal(object value)
        {
            try
            {
                return Convert.ToDecimal(value).ToString("0.###", CultureInfo.CurrentCulture);
            }
            catch
            {
                return value == null ? string.Empty : value.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ListRapport.SelectedItems.Count > 0)
            {
                MINTDataSetTableAdapters.RapportTabEffTableAdapter taEff = new Project_Mint.MINTDataSetTableAdapters.RapportTabEffTableAdapter();
                MINTDataSet.RapportTabEffDataTable dtEff = new MINTDataSet.RapportTabEffDataTable();
                MINTDataSetTableAdapters.RapportTabNonEffTableAdapter taNonEff = new Project_Mint.MINTDataSetTableAdapters.RapportTabNonEffTableAdapter();
                MINTDataSet.RapportTabNonEffDataTable dtNonEff = new MINTDataSet.RapportTabNonEffDataTable();
                MINTDataSetTableAdapters.RapportTabAnomalieTableAdapter taAnomalie = new Project_Mint.MINTDataSetTableAdapters.RapportTabAnomalieTableAdapter();
                MINTDataSet.RapportTabAnomalieDataTable dtAnomalie = new MINTDataSet.RapportTabAnomalieDataTable();
                MINTDataSetTableAdapters.RapportTabGraisseurTableAdapter taGraiss = new Project_Mint.MINTDataSetTableAdapters.RapportTabGraisseurTableAdapter();
                MINTDataSet.RapportTabGraisseurDataTable dtGraisseur = new MINTDataSet.RapportTabGraisseurDataTable();
                MINTDataSetTableAdapters.RapportTabTagProgTableAdapter taTagProg = new Project_Mint.MINTDataSetTableAdapters.RapportTabTagProgTableAdapter();
                MINTDataSet.RapportTabTagProgDataTable dtTagProg = new MINTDataSet.RapportTabTagProgDataTable();
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
                Dictionary<int, decimal> ListQtyTot = new Dictionary<int, decimal>();
                MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
                MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter taReportComment = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter();
                MINTDataSet.HISTORY_REPORT_COMMENTDataTable dtReportComment = new MINTDataSet.HISTORY_REPORT_COMMENTDataTable();
                MINTDataSetTableAdapters.RapportGraphAnomalieTableAdapter taGraphReport = new Project_Mint.MINTDataSetTableAdapters.RapportGraphAnomalieTableAdapter();
                MINTDataSet.RapportGraphAnomalieDataTable dtGraphReport = new MINTDataSet.RapportGraphAnomalieDataTable();
                MINTDataSetTableAdapters.RapportGraphEffTableAdapter taGraphEff = new Project_Mint.MINTDataSetTableAdapters.RapportGraphEffTableAdapter();
                MINTDataSet.RapportGraphEffDataTable dtGraphEff = new MINTDataSet.RapportGraphEffDataTable();

                taConfig.Fill(dtConfig);
                string greaseUnity = dtConfig.Count > 0 ? dtConfig[0].GreaseUnity.ToString().Trim() : "g";

                string txtOublie = "";
                string txtaction = "";
                string txtError = "";
                decimal QtyTot = 0;
                int LubId=0,idTrans=-1;
                int cptFuite = 0, cptBouch = 0, cptGrassHorsTournee = 0, cptGraissIncomp = 0, cptAbsenceTag = 0, cptPeuGraisse = 0, cptTropGraisse = 0, cptTagInconnu = 0,cptGraissVide=0;
                int cptEff = 0, cptNonEff = 0;

                taEff.DeleteQuery();
                taNonEff.DeleteQuery();
                taAnomalie.DeleteQuery();
                taTagProg.DeleteQuery();
                taGraiss.DeleteQuery();
                taGraphReport.DeleteQuery(); //DSO 3/2/2015
                taGraphEff.DeleteQuery();  //DSO 3/2/2015

                for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                {
                    try
                    {
                        taEff.InsertQuery(dataGridViewTagReconnu["ColMachineName", i].Value.ToString(), dataGridViewTagReconnu["ColCompName", i].Value.ToString(), dataGridViewTagReconnu["ColNippleName", i].Value.ToString(), FormatReportDecimal(dataGridViewTagReconnu["ColQtyTot", i].Value), FormatReportDecimal(dataGridViewTagReconnu["ColQty", i].Value), FormatReportDecimal(dataGridViewTagReconnu["ColQtyNomEff", i].Value), FormatReportDecimal(dataGridViewTagReconnu["ColPress", i].Value), dataGridViewTagReconnu["ColTime", i].Value.ToString(), dataGridViewTagReconnu["ColumnComment", i].Value.ToString());
                        ListQtyTot.Add(Convert.ToInt32(dataGridViewTagReconnu["ColTagID", i].Value.ToString()), Convert.ToDecimal(dataGridViewTagReconnu["ColQtyTot", i].Value.ToString()));
                        idTrans = Convert.ToInt32(dataGridViewTagReconnu["ColTagID", i].Value.ToString());
                        cptEff += 1;
                    }
                    catch (Exception ex) { ex.ToString(); }
                }
                for (int i = 0; i < dataGridViewOublier.Rows.Count; i++)
                {
                    try
                    {

                        taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewOublier["ColErrCode", i].Value));
                        groupBox1.Visible = true;
                        txtOublie = dtMsg[0].ErrorMsg.ToString();
                        txtaction = dataGridViewOublier["ColErrMsg",i].Value.ToString();
                        
                    }
                    catch (Exception ex) { ex.ToString(); txtOublie = ""; txtaction = ""; }
                    taNonEff.InsertQuery(dataGridViewOublier["ColMachineNameOublie", i].Value.ToString(), dataGridViewOublier["ColCompNameOublie", i].Value.ToString(), dataGridViewOublier["ColNippleOublie", i].Value.ToString(), txtOublie, txtaction,FormatReportDecimal(dataGridViewOublier["ColQtyNomOublie", i].Value),FormatReportDecimal(dataGridViewOublier["ColPressNomOublie", i].Value));
                    cptNonEff += 1;
                }

                taGraphEff.InsertQuery(cptEff, cptNonEff);
                for (int i = 0; i < dataGridViewAnomalies.Rows.Count; i++)
                {
                    try
                    {
                        if (!Convert.ToInt32(dataGridViewAnomalies["ColIdAnomalie", i].Value).Equals(0))
                        {
                            taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(dataGridViewAnomalies["ColIdAnomalie", i].Value.ToString()));
                            if (!ListQtyTot.ContainsKey(Convert.ToInt32(dtTrans[0].TransponderID)))
                            {
                                ListQtyTot.Add(Convert.ToInt32(dtTrans[0].TransponderID), Convert.ToDecimal(dataGridViewAnomalies["ColQtyTotAnomalie", i].Value.ToString()));
                            }

                            idTrans = Convert.ToInt32(dtTrans[0].TransponderID);
                        }
                        taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewAnomalies["ColError", i].Value));
                        groupBoxRemarques.Visible = true;
                        PaintCheckError();
                        txtOublie = dtMsg[0].ErrorMsg.ToString();
                        txtaction = dataGridViewAnomalies["ColAction", i].Value.ToString();
                    }
                    catch (Exception ex) { ex.ToString(); txtOublie = ""; txtaction = ""; }
                    taAnomalie.InsertQuery(dataGridViewAnomalies["ColMachineAnomalie", i].Value.ToString(), dataGridViewAnomalies["ColCompAnomalie", i].Value.ToString(), dataGridViewAnomalies["ColNippleAnomalie", i].Value.ToString(), dataGridViewAnomalies["ColRemarque", i].Value.ToString().ToLower(), txtOublie, txtaction,FormatReportDecimal(dataGridViewAnomalies["ColQtyAnomalie", i].Value), FormatReportDecimal(dataGridViewAnomalies["ColQtyNomAnomalie", i].Value));
                    try
                    {
                        //Mise à jour des cpt pour la qty des anomalies
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("GRAISSAGE HORS TOURNEE"))
                            cptGrassHorsTournee += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("GRAISSE INCOMP."))
                            cptGraissIncomp += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("ABSENCE DE TAG"))
                            cptAbsenceTag += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("PEU GRAISS"))
                            cptPeuGraisse += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("TROP GRAISS"))
                            cptTropGraisse += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("GRAISSAGE DANS LE VIDE"))
                            cptGraissVide += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("FUITE"))
                            cptFuite += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("BOUCHON"))
                            cptBouch += 1;
                        if (dataGridViewAnomalies["ColRemarque", i].Value.ToString().Contains("TAG RFID INCONNU"))
                            cptTagInconnu += 1;
                    }
                    catch (Exception ex) { ex.ToString(); }
                }

                taGraphReport.InsertQuery(cptFuite, cptBouch, cptGrassHorsTournee, cptGraissIncomp, cptAbsenceTag, cptPeuGraisse, cptTropGraisse, cptGraissVide, cptTagInconnu);

                for (int i = 0; i < dataGridViewAddTag.Rows.Count; i++)
                {
                    try
                    {
                        string code = dataGridViewAddTag["ColErrorCode", i].Value.ToString();
                        if (!code.Equals("0"))
                        {
                            if (code.Equals("1"))
                                txtError = Project_Mint.Data.UiTranslation.Text("Erreur écriture", "Erro de gravação");
                            else
                                txtError = Project_Mint.Data.UiTranslation.Text("Erreur écriture", "Erro de gravação");
                        }
                        else
                            txtError = "OK";
                    }
                    catch (Exception ex) { ex.ToString(); }
                    taTagProg.InsertQuery(dataGridViewAddTag["ColMachineAdd", i].Value.ToString(), dataGridViewAddTag["ColCompAdd", i].Value.ToString(), dataGridViewAddTag["ColNippleAdd", i].Value.ToString(), dataGridViewAddTag["ColRFID", i].Value.ToString(), dataGridViewAddTag["ColErrorCode", i].Value.ToString(), txtError, dataGridViewAddTag["ColGraisseurProg", i].Value.ToString());
                }

                for (int i = 0; i < dataGridViewGraisseurs.Rows.Count; i++)
                {
                    taGraiss.InsertQuery(dataGridViewGraisseurs["ColIdGraisseur", i].Value.ToString(), dataGridViewGraisseurs["ColNameUser", i].Value.ToString());
                }

                try
                {
                    foreach (KeyValuePair<int, decimal> pair in ListQtyTot)
                    {
                        QtyTot += pair.Value;
                    }
                    // Convert only when the configured unit is not already grams.
                    if (greaseUnity.Equals("g", StringComparison.OrdinalIgnoreCase) || greaseUnity.Equals("gr", StringComparison.OrdinalIgnoreCase))
                    {
                        QtyTot = Math.Round(QtyTot, 3);
                    }
                    else
                    {
                        taTrans.SelectByIDNipple(dtTrans, idTrans);
                        taLub.SelectByID(dtLub, Convert.ToInt32(dtTrans[0].LubricantsID.ToString()));
                        decimal tmp = Convert.ToDecimal(QtyTot) * Convert.ToDecimal(dtLub[0].LubricantDensity);
                        QtyTot = Math.Round(tmp / 1000, 3);
                        greaseUnity = "Kg";
                    }
                }
                catch (Exception ex) { ex.ToString(); QtyTot = 0; }
                string comment = string.Empty;
                try
                {
                    taReportComment.SelectByIdReport(dtReportComment, Convert.ToInt32(listBoxTmp.Items[ListRapport.SelectedIndex].ToString()));
                     comment = dtReportComment[0].Remarque.ToString();
                }
                catch (Exception ex) { ex.ToString(); comment = ""; }
                ReportingTournee rep = new ReportingTournee(ListRapport.SelectedItem.ToString(), LNbrTot.Text.ToString(), LUserName.Text.ToString(), LDuree.Text.ToString(), lNumSerie.Text.ToString(), txtComment.Text, greaseUnity, FormatReportDecimal(QtyTot), comment);
                rep.Show();
            }
            else
                MessageBox.Show(RM.GetString("ErrorSelection"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }




    }
}

