using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using System.Globalization;
using ApplicTestModule.Data;
using Project_Mint.Data;
using System.IO.Ports;
using Microsoft.VisualBasic;
using Excel = Microsoft.Office.Interop.Excel;
namespace Project_Mint
{
    internal delegate void SetProgressBarDelegateHandler(ProgressBar pgb, int value);
    internal delegate void IncreaseProgressBarDelegateHandler(ProgressBar pgb, int value, Label lb, string _LabelProgress);

    public partial class TransfertData : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        string StartAdrZ3;
        string StartAdrZ4;
        string StartAdrZ5;
        string StartAdrZ6;

        Dictionary<int, int> listNumOrdreMach;
        Dictionary<int, int> listNumOrdreComp;
        Dictionary<int, int> listNumOrderNipple;
        Dictionary<int, int> listNumOrdreMachTournee;
        Dictionary<int, int> listNumOrdreCompTournee;
        Dictionary<int, int> listNumOrderNippleTournee;
        Dictionary<int, string> listNippleZone4;
        List<int> ListIdTournee;

        List<DataTourneeMach> listMach;

        public SerialPort scanPort;
        private WinUsbDevice myWinUsbDevice = new WinUsbDevice();
        private Boolean myDeviceDetected = false;
        private const String WINUSB_DEMO_GUID_STRING = "{D7904AE3-1693-435c-932D-0EAF8C5FE251}";
        private DeviceManagement myDeviceManagement = new DeviceManagement();
        private String myDevicePathName;
        internal TransfertData frmMy;
        private IntPtr deviceNotificationHandle;

        List<string> ListSelectedId;

        List<byte[]> ListBuffer;
        List<byte[]> ListBufferResult;

        private delegate void ReadFromDeviceDelegate
            (Byte pipeID,
            UInt32 bufferLength,
            ref Byte[] buffer,
            ref UInt32 lengthTransferred,
            ref Boolean success);

        public int cptError;
        private delegate void MarshalToForm(String action, String textToAdd);

        private delegate void MarshalToFormNew(String action, byte[] textToAdd);

        //private readonly SynchronizationContext syncContext;

        DateTime datePlanif;

        public DateTime DatePlanif
        {
            get { return datePlanif; }
            set { datePlanif = value; }
        }

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        public bool ChangeGraisseur;
        public bool ChangeArbo;
        public bool ChangeString;

        public int NumSerieMod;
        bool Success = false;
        Thread thr;
        public bool CheckColor = false;
        //Thread thrBar;
        //Thread thrWait;

        bool flagRcvData;
        int cptRcvData;

        public TransfertData(DateTime d,FenPrincipal _fen)
        {



            ChangeGraisseur = false;
            ChangeArbo = false;
            ChangeString = false;
            Fen = _fen;
            RM = new System.Resources.ResourceManager("Project_Mint.TransfertData", typeof(TransfertData).Assembly); 
            InitializeComponent();            
            DatePlanif = d;
            //frmMy = this;
            //Startup();
            ListBuffer = new List<byte[]>();
            ListBufferResult = new List<byte[]>();
            //this.syncContext = SynchronizationContext.Current;
            StartAdrZ3 = string.Empty;
            StartAdrZ4 = string.Empty;
            StartAdrZ5 = string.Empty;
            StartAdrZ6 = string.Empty;
            listNippleZone4 = new Dictionary<int, string>();
            ListSelectedId = new List<string>();
            ListIdTournee = new List<int>();
        }

        private void TransfertData_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.LUBRICATOR' table. You can move, or remove it, as needed.
            this.lUBRICATORTableAdapter.Fill(this.mINTDataSet.LUBRICATOR);
            // TODO: This line of code loads data into the 'mINTDataSet.MODULE' table. You can move, or remove it, as needed.
            this.mODULETableAdapter.Fill(this.mINTDataSet.MODULE);
            // TODO: This line of code loads data into the 'mINTDataSet.TRANSPONDERS' table. You can move, or remove it, as needed.
            this.tRANSPONDERSTableAdapter.Fill(this.mINTDataSet.TRANSPONDERS);
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            
            try
            {
                taConfig.Fill(dtConfig);
                lUnity.Text = dtConfig[0].GreaseUnity.ToString();
            }
            catch (Exception ex) { ex.ToString(); lUnity.Text = ""; }
            AddBoldDateToMC();
            if (datePlanif.Equals(DateTime.MinValue))
                mcDatePlanif.SetDate(DateTime.Now);
            else
                mcDatePlanif.SetDate(Convert.ToDateTime(DatePlanif.ToString()));
            //BTransfert.Enabled = false;

            //CheckPlanifUsedToDay();
            AfficherTexte();
            dataGridViewTransponder.Visible = false;
            bDesactiveConfig.Visible = false;
            bActiverConfig.Visible = false;
            LListe.Visible = false;
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LDate.Text = RM.GetString("LDate");
            this.LListePlanif.Text = RM.GetString("LListePlanif");
            this.BTransfert.Text = RM.GetString("BTransfert");
            this.LListe.Text = RM.GetString("LListe");
            this.grbInfo.Text = RM.GetString("grbInfo");
            this.LTotalGraisse.Text = RM.GetString("LTotalGraisse");
            this.LTotNipple.Text = RM.GetString("LTotNipple");
            this.LTempsApp.Text = RM.GetString("LTempsApp");
            this.LTitle.Text = RM.GetString("LTitle");
            this.grbWait.Text = RM.GetString("grbWait");
            this.gbLegende.Text = RM.GetString("gbLegende");

            dataGridViewTransponder.Columns["ColMachineName"].HeaderText = RM.GetString("ColMachineName");
            dataGridViewTransponder.Columns["ColCompName"].HeaderText = RM.GetString("ColCompName");
            dataGridViewTransponder.Columns["transponderNameDataGridViewTextBoxColumn"].HeaderText = RM.GetString("transponderNameDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["transponderIDDataGridViewTextBoxColumn"].HeaderText = RM.GetString("transponderIDDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["ColGroupName"].HeaderText = RM.GetString("ColGroupName");
            dataGridViewTransponder.Columns["rFIDDataGridViewTextBoxColumn"].HeaderText = RM.GetString("rFIDDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["ColCategorie"].HeaderText = RM.GetString("ColCategorie");
            dataGridViewTransponder.Columns["drawingNumberDataGridViewTextBoxColumn"].HeaderText = RM.GetString("drawingNumberDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["nippleRefDataGridViewTextBoxColumn"].HeaderText = RM.GetString("nippleRefDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["ColLubName"].HeaderText = RM.GetString("ColLubName");
            dataGridViewTransponder.Columns["pointTypeDataGridViewTextBoxColumn"].HeaderText = RM.GetString("pointTypeDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["greaseQuantityDataGridViewTextBoxColumn"].HeaderText = RM.GetString("greaseQuantityDataGridViewTextBoxColumn") + " ("+lUnity.Text+")";
            dataGridViewTransponder.Columns["greaseUnitDataGridViewTextBoxColumn"].HeaderText = RM.GetString("greaseUnitDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["intervalDataGridViewTextBoxColumn"].HeaderText = RM.GetString("intervalDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["intervalUnitDataGridViewTextBoxColumn"].HeaderText = RM.GetString("intervalUnitDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["intervalToleranceDataGridViewTextBoxColumn"].HeaderText = RM.GetString("intervalToleranceDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["firstFillingDataGridViewTextBoxColumn"].HeaderText = RM.GetString("firstFillingDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["commentDataGridViewTextBoxColumn"].HeaderText = RM.GetString("commentDataGridViewTextBoxColumn");

            dataGridViewTransponder.Columns["statusDataGridViewTextBoxColumn"].HeaderText = RM.GetString("statusDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["refPressureDataGridViewTextBoxColumn"].HeaderText = RM.GetString("refPressureDataGridViewTextBoxColumn") + " (bars)" ;
            dataGridViewTransponder.Columns["realPressureDataGridViewTextBoxColumn"].HeaderText = RM.GetString("realPressureDataGridViewTextBoxColumn") + " (bars)";
            dataGridViewTransponder.Columns["creationDateDataGridViewTextBoxColumn"].HeaderText = RM.GetString("creationDateDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["lubricantsIDDataGridViewTextBoxColumn"].HeaderText = RM.GetString("lubricantsIDDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["roadsIDDataGridViewTextBoxColumn"].HeaderText = RM.GetString("roadsIDDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["componentIDDataGridViewTextBoxColumn"].HeaderText = RM.GetString("componentIDDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["machineStatusDataGridViewTextBoxColumn"].HeaderText = RM.GetString("machineStatusDataGridViewTextBoxColumn");
            dataGridViewTransponder.Columns["lastLubricationDateDataGridViewTextBoxColumn"].HeaderText = RM.GetString("lastLubricationDateDataGridViewTextBoxColumn");

            this.LPoint.Text = RM.GetString("LPoint");
            this.LpointRetard.Text = RM.GetString("LpointRetard");
            this.lGraisseur.Text = RM.GetString("lGraisseur");

            this.bEnregistrerRapport.Text = RM.GetString("bEnregistrerRapport");
            this.bEnregistrerRapportActionCorr.Text = RM.GetString("bEnregistrerRapportActionCorr");
        }

        private void ListPlanif_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridViewTransponder.Visible = true;
            bDesactiveConfig.Visible = true;
            bActiverConfig.Visible = true;
            LListe.Visible = true;
            FenPrincipal.FlagChangeEvent = true;
            try
            {
                string[] split = ListPlanif.SelectedItem.ToString().Split('-');
                DateTime dateTmp;
                //Check color planif +1
                CheckColor = false;
                CheckColorPlanifPlus1();

                RefreshData(Convert.ToInt32(split[0].ToString()));
                CalculateCategorie();
                SortGrid();
                SetFalseToSelection();
                dateTmp = mcDatePlanif.SelectionRange.Start;
                if (dateTmp.Day.Equals(DateTime.Now.Day) && dateTmp.Month.Equals(DateTime.Now.Month) && dateTmp.Year.Equals(DateTime.Now.Year))
                    dateTmp = dateTmp.AddDays(1);
                if (dateTmp > DateTime.Now)
                    SelectRows();
                CalculateNippleSum();
                RefreshGridTransponder();

                dateTmp = mcDatePlanif.SelectionRange.Start;
                if (dateTmp.Day.Equals(DateTime.Now.Day) && dateTmp.Month.Equals(DateTime.Now.Month) && dateTmp.Year.Equals(DateTime.Now.Year))
                    dateTmp = dateTmp.AddDays(1);
                if (dateTmp > DateTime.Now)
                    CheckColorInGrid();
                //if(Convert.ToDateTime(mcDatePlanif.SelectionRange.Start.ToShortDateString())>DateTime.Now)
                //    CheckColorInGrid();
            }
            catch (DivideByZeroException exc)
            {
                exc.ToString();
                dataGridViewTransponder.Visible = false;
                bDesactiveConfig.Visible = false;
                bActiverConfig.Visible = false;
                LListe.Visible = false;
                lComment.Visible = false;
                txtComment.Visible = false;
                ListPlanif.Items.Clear();
                MessageBox.Show(RM.GetString("DivZero"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                ex.ToString();
                dataGridViewTransponder.DataSource = null;
                dataGridViewTransponder.Visible = false;
                bDesactiveConfig.Visible = false;
                bActiverConfig.Visible = false;
                LListe.Visible = false;
            }
        }

        private void CheckColorPlanifPlus1()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
            MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable dtIndex = new MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanningPrec = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanningPrec = new MINTDataSet.SCHEDULESDataTable();
            DateTime tj = Convert.ToDateTime(mcDatePlanif.SelectionRange.Start.ToShortDateString());//Date du jour de graissage
            DateTime tg = DateTime.Now;//Date du dernier graissage
            DateTime td = DateTime.Now;//Date prévision graissage
            int tol = 0;//Tolérance graissage
            int intervalJour = 0;
            DateTime dateTo = mcDatePlanif.SelectionRange.Start.AddDays(-1);
            string[] split = ListPlanif.SelectedItem.ToString().Split('-');
            taPlanif.SelectFromID(dtPlanning, Convert.ToInt32(split[0].ToString()));
            taPlanif.SelectBetweenDateWithIdPeriod(dtPlanning, DateTime.Now.ToShortDateString(), dateTo.ToShortDateString(), dtPlanning[0].IdPeriodicity);
            foreach (DataRow dr in dtPlanning)
            {
                tj = Convert.ToDateTime(dr["PlannedDate"].ToString());
                RefreshData(Convert.ToInt32(dr["PlanningID"].ToString()));
                for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                {                    
                    try
                    {
                        taIndex.SelectByIdTransIdPeriod(dtIndex, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        if (dtIndex[0].LastAgendaDate.Equals(DateTime.MinValue))
                            tg = Convert.ToDateTime(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        else
                            tg = dtIndex[0].LastAgendaDate;
                    }
                    catch (Exception ex)
                    {
                        ex.ToString();
                        tg = Convert.ToDateTime(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    }
                    TimeSpan Diff = tj - tg;
                    int totDays = (int)Diff.TotalDays;
                    intervalJour = Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            intervalJour = intervalJour * 7;
                            break;
                        case "Mois":
                            intervalJour = intervalJour * 30;
                            break;
                        case "Année(s)":
                            intervalJour = intervalJour * 365;
                            break;
                        default:
                            break;
                    }
                    tol = Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    int tmp = totDays / intervalJour;
                    if (totDays.Equals(tmp * intervalJour))
                    {
                        CheckColor = true;
                    }
                    else
                    {
                        tmp = totDays / (intervalJour - tol);
                        if (totDays.Equals(tmp * (intervalJour - tol)))
                        {
                            CheckColor = true;
                        }
                        else
                        {
                            tmp = totDays / (intervalJour + tol);
                            if (totDays.Equals(tmp * (intervalJour + tol)))
                            {
                                CheckColor = true;
                            }                            
                        }
                    }
                }
            }
        }

        private void SelectRows()
        {
            int cpt = 0;

            ListSelectedId.Clear();
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                //cpt < Convert.ToInt32(TxtNbrMax.Text) &&
                if ( !dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value.ToString().Equals("4"))
                {
                    ListSelectedId.Add(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    dataGridViewTransponder.Rows[i].Cells[0].Value = true;
                }
                cpt += 1;
            }
        }

        private void CheckPlanifUsedToDay()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            DateTime tj = DateTime.Now;//Date du jour de graissage
            DateTime tg = DateTime.Now;//Date du dernier graissage
            DateTime td = DateTime.Now;//Date prévision graissage
            int tol = 0;//Tolérance graissage
            int intervalJour = 0;

            taPlanif.SelectAfterNow(dtPlanning);
            foreach (DataRow dr in dtPlanning)
            {
                tj = Convert.ToDateTime(dr["PlannedDate"].ToString());
                string[] split = dr["GroupTransponderID"].ToString().Split(';');
                foreach (string str in split)
                {
                    if (!str.Equals(""))
                    {
                        taTrans.SelectFromGroupe(dtTrans, Convert.ToInt32(str));
                        int nbr = 0;
                        foreach (DataRow dr2 in dtTrans)
                        {
                            tg = Convert.ToDateTime(dr2["LastLubricationDate"].ToString());
                            intervalJour = Convert.ToInt32(dr2["Interval"].ToString());
                            switch (dr2["IntervalUnit"].ToString())
                            {
                                case "Semaine(s)":
                                    intervalJour = intervalJour * 7;
                                    break;
                                case "Mois":
                                    intervalJour = intervalJour * 30;
                                    break;
                                case "Année(s)":
                                    intervalJour = intervalJour * 365;
                                    break;
                                default:
                                    break;
                            }
                            td = tg.AddDays(intervalJour);
                            tol = Convert.ToInt32(dr2["IntervalTolerance"].ToString());

                            if (tj < td.AddDays(-tol))//Categorie 4
                            {
                                nbr += 1;
                                //taTrans.UpdateCategoryFromID(4, Convert.ToInt32(dr2["TransponderID"].ToString()));
                            }
                            //else
                            //    taTrans.UpdateCategoryFromID(0, Convert.ToInt32(dr2["TransponderID"].ToString()));
                        }
                        if(dtTrans.Count.Equals(nbr))
                            taPlanif.UpdatePerformedDate(DateTime.MaxValue.ToString(), Convert.ToInt32(dr["PlanningID"].ToString()));
                    }
                }
            }
        }

        private bool CheckFirstPlanif()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningFirst = new MINTDataSet.SCHEDULESDataTable();
            string[] split = ListPlanif.SelectedItem.ToString().Split('-');
            bool check = false;

            taPlanif.SelectFromID(dtPlanning,Convert.ToInt32( split[0].ToString()));
            if (dtPlanning[0].PerformedDate.Equals(DateTime.MinValue))
            {
                taPlanif.SelectFirstPlanning(dtPlanningFirst, dtPlanning[0].TypePlanning);
                if (dtPlanningFirst.Count.Equals(0))
                {
                    check = true;
                }
                else
                {
                    if (dtPlanning[0].PlanningID.Equals(dtPlanningFirst[0].PlanningID))
                        check = true;
                }
            }
            else
                CheckColor = true;
            return check;
        }

        private string[] SearchExecPointFromPreviousPlan(int idPlanning)
        {
            string[] tabIdNipple = null;
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningAll = new MINTDataSet.SCHEDULESDataTable();
            
            taPlanif.SelectFromID(dtPlanning, idPlanning);
            taPlanif.SelectByTypePlanning(dtPlanningAll, dtPlanning[0].TypePlanning);
            foreach (DataRow dr in dtPlanningAll)
            {

            }

            return tabIdNipple;
        }

        private void CalculateCategorie()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningFirst = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanningPrec = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanningPrec = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
            MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable dtIndex = new MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable();
            DateTime tj = Convert.ToDateTime(mcDatePlanif.SelectionRange.Start.ToShortDateString());//Date du jour de graissage
            DateTime tg = DateTime.Now;//Date du dernier graissage
            DateTime td = DateTime.Now;//Date prévision graissage

            int tol = 0;//Tolérance graissage
            int intervalJour = 0;

            string[] split = ListPlanif.SelectedItem.ToString().Split('-');            
            taPlanif.SelectFromID(dtPlanning, Convert.ToInt32(split[0].ToString()));

            if (CheckFirstPlanif())
            {
                for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                {
                    tg = Convert.ToDateTime(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    intervalJour = Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            //intervalJour = intervalJour * 7;
                            td = tg.AddDays(intervalJour * 7);
                            break;
                        case "Mois":
                            //intervalJour = intervalJour * 30;
                            td = tg.AddMonths(intervalJour);
                            break;
                        case "Année(s)":
                            //intervalJour = intervalJour * 365;
                            td = tg.AddYears(intervalJour);
                            break;
                        case "Jour(s)":
                            td = tg.AddDays(intervalJour);
                            break;
                        default:
                            break;
                    }
                    //td = tg.AddDays(intervalJour);
                    tol = Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    if (tj < td.AddDays(-tol))//Categorie 4
                    {
                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 4;
                        taTrans.UpdateCategoryFromID(4, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(tg.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else if (tj < td && tj >= td.AddDays(-tol))//Categorie 3
                    {
                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 3;
                        taTrans.UpdateCategoryFromID(3, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else if (tj.Equals(td))//Categorie 2
                    {
                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 2;
                        taTrans.UpdateCategoryFromID(2, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else if (tj > td && tj < td.AddDays(tol))//Categorie 1
                    {
                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 1;
                        taTrans.UpdateCategoryFromID(1, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else if (tj >= td.AddDays(tol))//Categorie 0
                    {
                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 0;
                        taTrans.UpdateCategoryFromID(0, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else
                        MessageBox.Show(RM.GetString("ErrorCategorie"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                {
                    //tg = Convert.ToDateTime(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    try
                    {
                        taIndex.SelectByIdTransIdPeriod(dtIndex, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        if (dtIndex[0].LastAgendaDate.Equals(DateTime.MinValue))
                            tg = Convert.ToDateTime(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        else
                            tg = dtIndex[0].LastAgendaDate;
                    }
                    catch (Exception ex)
                    {
                        ex.ToString(); 
                        tg = Convert.ToDateTime(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    }
                    TimeSpan Diff = tj - tg;
                    int totDays = (int)Diff.TotalDays;
                    intervalJour = Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            intervalJour = intervalJour * 7;
                            break;
                        case "Mois":
                            intervalJour = intervalJour * 30;
                            break;
                        case "Année(s)":
                            intervalJour = intervalJour * 365;
                            break;
                        default:
                            break;
                    }
                    tol = Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    int tmp = totDays / intervalJour;
                    if (totDays.Equals(tmp * intervalJour))
                    {
                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 0;
                        taTrans.UpdateCategoryFromID(0, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else
                    {
                        tmp = totDays / (intervalJour - tol);
                        if (totDays.Equals(tmp * (intervalJour - tol)))
                        {
                            dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 0;
                            taTrans.UpdateCategoryFromID(0, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                            taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        }
                        else
                        {
                            tmp = totDays / (intervalJour + tol);
                            if (totDays.Equals(tmp * (intervalJour + tol)))
                            {
                                dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 0;
                                taTrans.UpdateCategoryFromID(0, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                            }
                            else
                            {
                                //dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 4;
                                //taTrans.UpdateCategoryFromID(4, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                try
                                {
                                    taPlanningPrec.SelectFromID(dtPlanningPrec, dtPlanning[0].PlanningID);
                                    taPlanningPrec.SelectLastPlannif(dtPlanningPrec, dtPlanningPrec[0].PlannedDate.ToShortDateString(), dtPlanningPrec[0].IdPeriodicity);

                                    if ((dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour) && dtIndex[0].LastAgendaDate.AddDays(intervalJour) < dtPlanning[0].PlannedDate)
                                        || (dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour + tol) && dtIndex[0].LastAgendaDate.AddDays(intervalJour + tol) < dtPlanning[0].PlannedDate)
                                        || (dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour - tol) && dtIndex[0].LastAgendaDate.AddDays(intervalJour - tol) < dtPlanning[0].PlannedDate))
                                    {
                                        //flagLastAgenda = true;
                                        taIndex.UpdateQuery(dtPlanning[0].PlannedDate.ToShortDateString(), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 0;
                                        taTrans.UpdateCategoryFromID(0, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));

                                    }
                                    else
                                    {
                                        dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value = 4;
                                        taTrans.UpdateCategoryFromID(4, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                    }
                                }
                                catch (Exception ex) { ex.ToString();  }
                            }
                        }
                    }
                }
            }
        }

        private void CalculateNippleSum()
        {
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            int tot = 0;
            int cpt = 0;
            int sec = 0;

            taConfig.Fill(dtConfig);

            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                try
                {
                    if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                    {
                        taHist.SelectLastGreaseTimeFromIdNipple(dtHist, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        if (dtHist.Count > 0)
                            sec += dtHist[0].DureeGraissage;
                        tot += Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value);
                        cpt += 1;
                    }
                }
                catch (Exception ex) { ex.ToString(); }
            }

            //Convertion en Kg
            decimal QtyTot = 0;
            if (dtConfig[0].GreaseUnity.Equals("gr"))
            {
                QtyTot = Math.Round(Convert.ToDecimal( tot) / 1000, 3);
            }
            else
            {
                taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(dataGridViewTransponder.Rows[0].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", 0].ColumnIndex].Value.ToString()));
                taLub.SelectByID(dtLub, Convert.ToInt32(dtTrans[0].LubricantsID.ToString()));
                decimal tmp = Convert.ToDecimal(tot) * Convert.ToDecimal(dtLub[0].LubricantDensity);
                QtyTot = Math.Round(tmp / 1000, 3);
            }
            txtTotQty.Text = QtyTot.ToString();
            txtTotNipple.Text = cpt.ToString();
            TimeSpan ts = TimeSpan.FromSeconds(sec);
            txtDureeGraiss.Text = ts.ToString();
        }

        private bool CheckColorInGrid()
        {
            bool color = false;
            if (CheckFirstPlanif().Equals(true) || CheckColor.Equals(false))
            {
                for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                {
                    if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                    {
                        color = true;
                        if (dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["ColCategorie", i].ColumnIndex].Value.ToString().Equals("0"))
                            dataGridViewTransponder.Rows[i].DefaultCellStyle.BackColor = Color.Yellow;
                        else
                            dataGridViewTransponder.Rows[i].DefaultCellStyle.BackColor = Color.LawnGreen;
                    }
                }
            }
            return color;
        }

        private bool CheckFirstExecPlanif()
        {
            bool ret = true ;
            DateTime tj = Convert.ToDateTime(mcDatePlanif.SelectionRange.Start.ToShortDateString());
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedule = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanif = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtSchedule = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder=new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder=new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSet.TRANSPONDERSDataTable dtTransponderTmp = new MINTDataSet.TRANSPONDERSDataTable();
            string[] split = ListPlanif.SelectedItem.ToString().Split('-');
            BindingSource source1 = new BindingSource();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningFirst = new MINTDataSet.SCHEDULESDataTable();
            DateTime dateJour = DateTime.Now.Date;
            taPlanif.SelectFromID(dtPlanif, Convert.ToInt32(split[0].ToString()));            
           // tj = tj.AddDays(-1);
            dateJour = dateJour.AddDays(-1);
            taPlanif.SelectFromToPlanningID(dtPlanif, dtPlanif[0].IdPeriodicity, dateJour.ToShortDateString(), tj.ToShortDateString());
            string ListGroupId=""; //,tmp="";
            bool flag = false;
            foreach (DataRow dr in dtPlanif)
            {
                if (flag.Equals(false))
                {
                    ListGroupId = "";
                    //Calcul tmp categorie
                    //Recherche des ID groupes
                    taSchedule.SelectFromID(dtSchedule, Convert.ToInt32(dr["PlanningID"].ToString()));
                    foreach (DataRow drSched in dtSchedule)
                    {
                        ListGroupId = drSched["GroupTransponderID"].ToString();
                    }
                    //Construction de la chaîne pour requête
                    string[] splitId = ListGroupId.Split(';');
                    dtTransponder.Clear();
                    dtTransponderTmp.Clear();
                    foreach (string morceau in splitId)
                    {
                        dtTransponderTmp.Clear();
                        if (!morceau.Equals(""))//le dernier morceau n'est pas pris en compte
                        {
                            taTransponder.SelectFromGroupe(dtTransponderTmp, Convert.ToInt32(morceau));

                            foreach (DataRow drTrans in dtTransponderTmp)
                            {
                                dtTransponder.ImportRow(drTrans);
                            }
                        }

                    }
                    tj = Convert.ToDateTime(dr["PlannedDate"].ToString());
                    DateTime tg = DateTime.Now;//Date du dernier graissage
                    DateTime td = DateTime.Now;//Date prévision graissage
                    int tol = 0;//Tolérance graissage
                    int intervalJour = 0;
                    foreach (DataRow drTrans in dtTransponder)
                    {
                        tg = Convert.ToDateTime(drTrans["LastLubricationDate"].ToString());
                        //if (CheckFirstPlanif().Equals(true))
                        //    tg = Convert.ToDateTime(drTrans["LastLubricationDate"].ToString());
                        //else
                        //{
                        //    split = ListPlanif.SelectedItem.ToString().Split('-');
                        //    taPlanif.SelectFromID(dtPlanning, Convert.ToInt32(split[0].ToString()));
                        //    taPlanif.SelectFirstPlanning(dtPlanningFirst, dtPlanning[0].TypePlanning);
                        //    //taPlanif.SelectDatePrecFromTypeAndDate(dtPlanningFirst, dtPlanning[0].TypePlanning, dtPlanning[0].PlannedDate.ToString());
                        //    tg = Convert.ToDateTime(dtPlanningFirst[0].PlannedDate);
                        //}
                        intervalJour = Convert.ToInt32(drTrans["Interval"].ToString());
                        switch (drTrans["IntervalUnit"].ToString())
                        {
                            case "Semaine(s)":
                                //intervalJour = intervalJour * 7;
                                td = tg.AddDays(intervalJour * 7);
                                break;
                            case "Mois":
                                //intervalJour = intervalJour * 30;
                                td = tg.AddMonths(intervalJour);
                                break;
                            case "Année(s)":
                                //intervalJour = intervalJour * 365;
                                td = tg.AddYears(intervalJour);
                                break;
                            case "Jour(s)":
                                td = tg.AddDays(intervalJour);
                                break;
                            default:
                                break;
                        }
                        //td = tg.AddDays(intervalJour);
                        tol = Convert.ToInt32(drTrans["IntervalTolerance"].ToString());
                        if (tj < td.AddDays(-tol))//Categorie 4
                            ret = true;
                        else
                        {
                            ret = false; flag = true;
                            break;
                        }
                    }
                }
            }

            return ret;
        }

        //private void CheckDefaultValueInGridView()
        //{
        //    //Verifie s'il y a encore des valeurs par defaut et colorie la ligne en rouge pour signaler un manque d'information

        //    for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
        //    {
        //        if (dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString().Equals("0.0") || dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString().Equals("0"))
        //        {
        //            dataGridViewTransponder.Rows[i].DefaultCellStyle.BackColor = Color.Red;
        //        }
        //        if (dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["refPressureDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString().Equals("0.0") || dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["refPressureDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString().Equals("0"))
        //        {
        //            dataGridViewTransponder.Rows[i].DefaultCellStyle.BackColor = Color.Red;
        //        }
        //    }
        //}

        private void SetFalseToSelection()
        {
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                dataGridViewTransponder.Rows[i].Cells[0].Value = false;
            }
        }

        private void SortGrid()
        {
            BindingSource source1 = new BindingSource();
            dataGridViewTransponder.Sort(dataGridViewTransponder.Columns[dataGridViewTransponder["ColCategorie",0].ColumnIndex], ListSortDirection.Ascending);
        }

        private void RefreshData(int _IdPlanning)
        {
            BindingSource source1 = new BindingSource();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedule = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtSchedule = new MINTDataSet.SCHEDULESDataTable();
            string ListGroupId = string.Empty, tmp = string.Empty, intervalUnit = string.Empty;
            //int interval = 0, tolerance = 0;

            //Recherche des ID groupes
            taSchedule.SelectFromID(dtSchedule, _IdPlanning);
            foreach (DataRow dr in dtSchedule)
            {
                ListGroupId = dr["GroupTransponderID"].ToString();
            }

            if (dtSchedule[0].Comment.Equals(""))
            {
                lComment.Visible = false;
                txtComment.Visible = false;
            }
            else
            {
                lComment.Visible = true;
                txtComment.Visible = true;
                lComment.Text = RM.GetString("lComment");// + " " + dtSchedule[0].Comment.Replace("\r\n", " ").ToString();
                txtComment.Text = dtSchedule[0].Comment.ToString();
            }
            //Affectation de la source pour le filtre
            taTransponder.SelectAllActive(dtTransponder);
            source1.DataSource = dtTransponder;
            dataGridViewTransponder.DataSource = source1;
            //Construction de la chaîne pour requête
            string[] splitId = ListGroupId.Split(';');
            foreach (string morceau in splitId)
            {
                if (!morceau.Equals(""))//le dernier morceau n'est pas pris en compte
                {
                    if (tmp.Equals(string.Empty))
                        tmp = "RoadsID =" + morceau;
                    else
                        tmp = tmp + " OR RoadsID=" + morceau;
                }
            }
            source1.Filter = tmp;
           // source1.Sort = "Categorie";
            
        }

        private void TransfertData_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Transfert");
            Shutdown();
        }

        private void Shutdown()
        {
            try
            {
                myWinUsbDevice.CloseDeviceHandle();

                myDeviceManagement.StopReceivingDeviceNotifications
                    (deviceNotificationHandle);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
            }
        }

        private void dataGridViewTransponder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex.Equals(0))
            {
                try
                {
                    if (dataGridViewTransponder.Rows[e.RowIndex].Cells[0].Value.Equals(true))
                        dataGridViewTransponder.Rows[e.RowIndex].Cells[0].Value = false;
                    else
                        dataGridViewTransponder.Rows[e.RowIndex].Cells[0].Value = true;
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    dataGridViewTransponder.Rows[e.RowIndex].Cells[0].Value = true;
                }
            }
            CalculateNippleSum();
        }

        //private void BRefresh_Click(object sender, EventArgs e)
        //{
        //    SetFalseToSelection();
        //    SelectRows();
        //    CalculateNippleSum();
        //}

        private delegate bool Find();

        public int SearchRedRows()
        {
            int cpt = 0;
            try
            {

                for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                {
                    if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true)) // Is Checked ?
                    {
                        if (dataGridViewTransponder.Rows[i].DefaultCellStyle.BackColor.Equals(Color.Red))
                            cpt = cpt + 1;
                    }
                }
            }
            catch (Exception ex) { ex.ToString();  }
            return cpt;
        }

        private bool CheckModuleGrease(int numSerie)
        {
            MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();
            bool check = true;

            taModule.SelectByNumSerie(dtModule,numSerie.ToString());
            if (dtModule.Count > 0)
            {
                for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                {
                    if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                    {
                        if (!dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["lubricantsIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString().Equals(dtModule[0].IdLubrifiant.ToString()))
                        { check = false; break; }
                    }
                }
            }
            else
                check = false;

            return check;
        }

        private void SetProgressBar(ProgressBar pgb, int value)
        {
            pgb.Maximum = value;
            pgb.Value = 0;
        }
        private void IncreaseProgressBar(ProgressBar pgb, int value, Label lb, string _LabelProgress)
        {
            pgb.Increment(value);
            lb.Text = _LabelProgress;
        }

        private bool CheckSerialNumberModule(int num)
        {
            bool check = false;
            MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();

            taModule.SelectByNumSerie(dtModule, NumSerieMod.ToString());
            if (dtModule[0].NumSerie.ToString().Equals(num.ToString()))
                check = true;

            return check;
        }

        private void LoadFileDebug(string path)
        {
            try
            {
                monStreamWriter = new StreamWriter(path + "Debug.txt", true);
            }
            catch (Exception ex) { ex.ToString();  MessageBox.Show("Erreur création fichier de debug. Vérifier l'accès au dossier:" + path); }
        }
        public StreamWriter monStreamWriter;
        public bool FlagDebug;
        private void BTransfert_Click(object sender, EventArgs e)
        {
            if (LListe.Visible.Equals(true))
            {
                this.SetProgressBarDelegate = new SetProgressBarDelegateHandler(SetProgressBar);
                this.IncreaseProgressBarDelegate = new IncreaseProgressBarDelegateHandler(IncreaseProgressBar);
                MINTDataSetTableAdapters.DEBUGTableAdapter taDebug = new Project_Mint.MINTDataSetTableAdapters.DEBUGTableAdapter();
                MINTDataSet.DEBUGDataTable dtDebug = new MINTDataSet.DEBUGDataTable();

                taDebug.Fill(dtDebug);
                FlagDebug = false;
                if (dtDebug.Count > 0)
                {
                    if (dtDebug[0].DebugMode.Equals(true))
                        FlagDebug = true;
                }
                if (FlagDebug.Equals(true))
                    LoadFileDebug(dtDebug[0].Path.ToString());
                bool flag = false;
                if (FlagDebug.Equals(true))
                    monStreamWriter.WriteLine("Start transfert..." + DateTime.Now);
                var res = MessageBox.Show(RM.GetString("WarningMod") + "\n" + RM.GetString("WarningLongTrans"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res.Equals(DialogResult.Yes))
                {
                    Startup();
                    frmMy = this;
                    //if (CheckModuleGrease().Equals(true))
                    //{
                    if (CheckIsDataChecked().Equals(true))
                    {
                        if (FlagDebug.Equals(true))
                            monStreamWriter.WriteLine("After CheckIsDataChecked()" + DateTime.Now);
                        var res3 = DialogResult.Yes;
                        if (CheckPlanifInModule().Equals(true))
                        {
                            res3 = MessageBox.Show(RM.GetString("WarningDataInMod"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (res3.Equals(DialogResult.Yes))
                                flag = true;
                        }
                        if (res3.Equals(DialogResult.Yes))
                        {
                            if (flag.Equals(true))
                                DelHistorySendData();
                            var res2 = DialogResult.Yes;
                            if (CheckPlanifIsFinished().Equals(true))
                            {
                                res2 = MessageBox.Show(RM.GetString("WarningPlanifExec"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            }
                            if (res2.Equals(DialogResult.Yes))
                            {
                                AfficheMsgSecurite();
                                if (FlagDebug.Equals(true))
                                    monStreamWriter.WriteLine("After AfficheMsgSecurite()" + DateTime.Now);
                                ExecThreadTransfert();
                                if (FlagDebug.Equals(true))
                                    monStreamWriter.WriteLine("After ExecThreadTransfert()" + DateTime.Now);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(RM.GetString("ErrorNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        try
                        {
                            monStreamWriter.Close();
                        }
                        catch (Exception ex) { ex.ToString(); }
                    }
                }
                if (FlagDebug.Equals(true))
                    monStreamWriter.Close();
            }else
                MessageBox.Show(RM.GetString("ErrNoReport"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        
        }

        private SetProgressBarDelegateHandler SetProgressBarDelegate;
        private IncreaseProgressBarDelegateHandler IncreaseProgressBarDelegate;

        public void ExecThreadTransfert()
        {
            Thread thrTrans = new Thread(new ThreadStart(TransfertInvoke));
            thrTrans.IsBackground = true;
            thrTrans.Start();
        }

        private void DelHistorySendData()
        {
            try
            {
                MINTDataSetTableAdapters.MODULETableAdapter taMod = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
                MINTDataSet.MODULEDataTable dtMod = new MINTDataSet.MODULEDataTable();
                MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();

                taMod.SelectByNumSerie(dtMod, NumSerieMod.ToString());
                taHist.DeleteFromNumSerie(Convert.ToInt64(dtMod[0].NumSerie));
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private bool CheckPlanifInModule()
        {
            bool check = false;
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();
            string[] split = ListPlanif.SelectedItem.ToString().Split('-');

            taHist.SelectByIdPlanning(dtHist,Convert.ToInt32( split[0].ToString()));
            if (dtHist.Count > 0)
                check = true;

            return check;
        }

        private bool CheckPlanifIsFinished()
        {
            bool check = false;
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            string[] split = ListPlanif.SelectedItem.ToString().Split('-');

            taPlanning.SelectFromID(dtPlanning, Convert.ToInt32(split[0].ToString()));
            if (dtPlanning.Count > 0)
            {
                if (!dtPlanning[0].PerformedDate.Equals(DateTime.MinValue))
                    check = true;
            }

            return check;
        }

        private bool CheckIsDataChecked()
        {
            bool check = false;
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                { check = true; break; }
            }

            return check;
        }

        private void SaveHistory_Send_Data()
        {
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSetTableAdapters.MODULETableAdapter taMod = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSet.MODULEDataTable dtMod = new MINTDataSet.MODULEDataTable();
            string[] split = null;
            string name = "";
            split = ListPlanif.SelectedItem.ToString().Split('-');
            int cpt = 0;
            foreach (string str in split)
            {
                if(!cpt.Equals(0))
                    name = name + " "+ str;
                cpt += 1;
            }
            taMod.SelectByNumSerie(dtMod, NumSerieMod.ToString());
            taHist.DeleteFromNumSerie(Convert.ToInt64(dtMod[0].NumSerie));
            string[] split2 = ListPlanif.SelectedItem.ToString().Split('-');
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                {
                    taHist.Insert(Convert.ToInt64(dtMod[0].NumSerie), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), Convert.ToInt32(split[0].ToString()), cbbListeGraisseur.Text.ToString(), name);
                }
            }            

            grbWait.Visible = false;
            this.Cursor = Cursors.Default;
        }

        private void AfficheMsgSecurite()
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            List<int> listidComp=new List<int>();

            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                {
                    if(!listidComp.Contains(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())))
                        listidComp.Add(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                }
            }

            List<int> listMsgSec = new List<int>();
            for (int i = 0; i < listidComp.Count; i++)
			{
                taComp.FillBy(dtComp,Convert.ToInt32(listidComp[i].ToString()));
                if (!listMsgSec.Contains(Convert.ToInt32(dtComp[0].DangerLevel.ToString())))
                    listMsgSec.Add(Convert.ToInt32(dtComp[0].DangerLevel.ToString()));
			}

            taConfig.Fill(dtConfig);
            string msg = string.Empty;
            for (int i = 0; i < listMsgSec.Count; i++)
            {
                if(listMsgSec[i].ToString().Equals("1"))
                {
                    if (msg.Equals(string.Empty))
                        msg = dtConfig[0].MsgLvl1.ToString();
                    else
                        msg = msg + "\r\n" + dtConfig[0].MsgLvl1.ToString();
                }
                if (listMsgSec[i].ToString().Equals("2"))
                {
                    if (msg.Equals(string.Empty))
                        msg = dtConfig[0].MsgLvl2.ToString();
                    else
                        msg = msg + "\r\n" + dtConfig[0].MsgLvl2.ToString();
                }
                if (listMsgSec[i].ToString().Equals("3"))
                {
                    if (msg.Equals(string.Empty))
                        msg = dtConfig[0].MsgLvl3.ToString();
                    else
                        msg = msg + "\r\n" + dtConfig[0].MsgLvl3.ToString();
                }
                if (listMsgSec[i].ToString().Equals("4"))
                {
                    if (msg.Equals(string.Empty))
                        msg = dtConfig[0].MsgLvl4.ToString();
                    else
                        msg = msg + "\r\n" + dtConfig[0].MsgLvl4.ToString();
                }
                if (listMsgSec[i].ToString().Equals("5"))
                {
                    if (msg.Equals(string.Empty))
                        msg = dtConfig[0].MsgLvl5.ToString();
                    else
                        msg = msg + "\r\n" + dtConfig[0].MsgLvl5.ToString();
                }
            }
            if(!msg.Equals(string.Empty))
                MessageBox.Show(msg, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        //private void ResetModule()
        //{
        //    bool check = false;
        //    check = Paquet6(0x01);
        //}

        private void CloseThread()
        {
            thr.Abort();
        } 

        private delegate bool Exec();
        private delegate void SaveHist();
        private delegate void CloseWin();

        private void TransfertInvoke()
        {
            try
            {
                if ((bool)this.Invoke(new Exec(Transfert)).Equals(true))
                {
                    if (FlagDebug.Equals(true))
                        monStreamWriter.WriteLine("Transfert ok" + DateTime.Now);
                    Thread.Sleep(200);
                    this.Invoke(new SaveHist(SaveHistory_Send_Data));
                    if (FlagDebug.Equals(true))
                        monStreamWriter.WriteLine("After SaveHistory_Send_Data" + DateTime.Now);
                    Shutdown();
                    Thread.Sleep(200);
                    this.Invoke(new CloseWin(CloseWindow));
                    if (FlagDebug.Equals(true))
                        monStreamWriter.Close();
                }
                else
                {
                    MessageBox.Show(RM.GetString("ErrorTransfert"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Thread.Sleep(2000);
                    this.Invoke(new CloseWin(CloseWindow));
                    if (FlagDebug.Equals(true))
                        monStreamWriter.Close();
                }
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void CloseWindow()
        {
            try
            {
                this.Close();
                //Fen.ShowTransfertFen();
                //Fen.FenTransfert = new TransfertData(dtPlanif.Value.Date, Fen);
                //Fen.FenTransfert.MdiParent = Fen;
                //Fen.FenTransfert.WindowState = FormWindowState.Maximized;
                //Fen.FenTransfert.Show();
                //FenPrincipal.listFen.Add("Transfert");
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private int ConvertByteTab4ToInt(byte[] tab)
        {
            int nbr = (int)tab[0] * (int)Math.Pow(256, 3);
            nbr = nbr + (int)tab[1] * (int)Math.Sqrt(256);
            nbr = nbr + ((int)tab[2] * (int)256);
            nbr = nbr + (int)tab[3];

            return nbr;
        }

        #region paquet 1
        private byte[] Write_Paquet1()
        {
            byte[] tab = new byte[1];

            tab[0] = 1;//type


            return tab;
        }

        private void SendPaquet1()
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet1(); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet1();
                    //ReadDataViaBulkTransfer();
                }
                //else
                //    MessageBox.Show("Device not detected");
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void ReadPaquet1()
        {
            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetRcvPaquet1),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetRcvPaquet1(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            Boolean success = false;

            try
            {
                receivedDataBuffer = null;
                ReadFromDeviceDelegate deleg =
                    ((ReadFromDeviceDelegate)(ar.AsyncState));

                deleg.EndInvoke
                    (ref receivedDataBuffer,
                    ref bytesRead,
                    ref success, ar);

                if ((ar.IsCompleted && success))
                {
                    //MyMarshalToForm("Comment", "Data received via bulk transfer.");

                    ListBuffer.Add(receivedDataBuffer);
                }
                else
                {
                    //MyMarshalToForm("Comment", "The attempt to read bulk data has failed.");
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                //MessageBox.Show(ex.ToString());
                throw;
            }
        }

        #endregion

        public bool Transfert()
        {
            bool check = true;
            byte[] tmp = null;
            byte[] tabTmp = new byte[3];
            byte[] data4 = new byte[4];
            MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSetTableAdapters.DEBUGTableAdapter taDebug = new Project_Mint.MINTDataSetTableAdapters.DEBUGTableAdapter();
            MINTDataSet.DEBUGDataTable dtDebug = new MINTDataSet.DEBUGDataTable();

            taDebug.Fill(dtDebug);
            if(dtDebug.Count>0)
                if(dtDebug[0].DebugMode.Equals(true))
                    LoadFileDebug(dtDebug[0].Path.ToString());
            try
            {
                SendPaquet1();
                if (FlagDebug.Equals(true))
                {
                    
                    monStreamWriter.WriteLine("After SendPaquet1()" + DateTime.Now);
                }
                Thread.Sleep(200);
                if (ListBuffer.Count > 0)
                {
                    tmp = ListBuffer[0];
                    //data4[0] = tmp[4];
                    //data4[1] = tmp[5];
                    //data4[2] = tmp[6];
                    //data4[3] = tmp[7];
                    //NumSerieMod = ConvertByteTab4ToInt(data4);

                    string hexValue = tmp[4].ToString("X") + tmp[5].ToString("X") + tmp[6].ToString("X") + tmp[7].ToString("X");
                    //hexValue = data4[0].ToString() + data4[1].ToString() + data4[2].ToString() + data4[3].ToString();
                    NumSerieMod = int.Parse(hexValue, System.Globalization.NumberStyles.HexNumber);
                       
                    if (FlagDebug.Equals(true))
                        monStreamWriter.WriteLine("NumSerieMod:" + NumSerieMod+" " + DateTime.Now);
                    //Check if mod exist
                    if (CheckModExist(NumSerieMod).Equals(true))
                    {
                        if (FlagDebug.Equals(true))
                            monStreamWriter.WriteLine("CheckModExist= true" + DateTime.Now);
                        //Check last transfert
                        CheckLastTransfert(NumSerieMod);
                        if (CheckModuleGrease(NumSerieMod).Equals(true))
                        {
                            if (FlagDebug.Equals(true))
                                monStreamWriter.WriteLine("CheckModuleGrease= true" + DateTime.Now);
                            if (tmp[0].Equals(1))
                            {
                                check = CreateSendArborescence(tmp);
                                if (FlagDebug.Equals(true))
                                    monStreamWriter.WriteLine("CreateSendArborescence=" +check+ " "+ DateTime.Now);
                            }
                            else
                                check = false;
                        }
                        else
                        {
                            MessageBox.Show(RM.GetString("ModNotComp"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                            check = false; if (FlagDebug.Equals(true)) monStreamWriter.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show(RM.GetString("ModNotExist"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        check = false; if (FlagDebug.Equals(true)) monStreamWriter.Close();
                    }
                }
                else
                    check = false;
                if (check.Equals(true))
                {
                    MessageBox.Show(RM.GetString("TransfertSuccess"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    taModule.UpdateDateTransfert(DateTime.Now, NumSerieMod.ToString());
                }
                else
                {
                    MessageBox.Show(RM.GetString("TransfertError"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (FlagDebug.Equals(true)) monStreamWriter.Close();
                }
                    
                    grbWait.Visible = false;
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex) { ex.ToString(); if (FlagDebug.Equals(true)) monStreamWriter.Close(); check = false; MessageBox.Show(RM.GetString("CriticalError"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); this.Cursor = Cursors.Default; grbWait.Visible = false; }
            //monStreamWriter.Close();

            return check;
        }

        private bool CheckModExist(int _numSerieMod)
        {
            MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();
            taModule.SelectByNumSerie(dtModule, _numSerieMod.ToString());
            if (dtModule.Count > 0)
                return true;
            else
                return false;
        }

        private void CheckLastTransfert(int _numSerieMod)
        {
            MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();
            MINTDataSetTableAdapters.DATE_MODIFTableAdapter taModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
            MINTDataSet.DATE_MODIFDataTable dtModif = new MINTDataSet.DATE_MODIFDataTable();
            
            taModule.SelectByNumSerie(dtModule,_numSerieMod.ToString());
            taModif.Fill(dtModif);
            if (dtModif.Count > 0)
            {
                if (dtModule[0].DateLastTransfert < dtModif[0].DateModifArborescence)
                    ChangeArbo = true;
                if (dtModule[0].DateLastTransfert < dtModif[0].DateModifGraisseurs)
                    ChangeGraisseur = true;
                if (dtModule[0].DateLastTransfert < dtModif[0].DateModifString)
                    ChangeString = true;
            }
            else
            {
                //insert tmp datas
                taModif.Insert(DateTime.Now, DateTime.Now, DateTime.Now, 1);
                if (dtModule[0].DateLastTransfert < dtModif[0].DateModifArborescence)
                    ChangeArbo = true;
                if (dtModule[0].DateLastTransfert < dtModif[0].DateModifGraisseurs)
                    ChangeGraisseur = true;
                if (dtModule[0].DateLastTransfert < dtModif[0].DateModifString)
                    ChangeString = true;
            }
        }

        private bool CreateSendArborescence(byte[] tmp)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            taConfig.Fill(dtConfig);
            bool check = false;
            byte[] Tabzone2 = null;
            byte[] Tabzone3 = null;
            byte[] Tabzone4 = null;
            byte[] Tabzone5 = null;
            byte[] Tabzone6 = null;
            byte[] Tabzone1 = null;
            byte[] Tabzone7 = null;
            byte[] Tabzone8 = null;
            byte[] TabzoneValid = null;

            grbWait.Visible = true;
            this.Cursor = Cursors.WaitCursor;
            this.Refresh();
            this.Invoke(SetProgressBarDelegate, this.progressBar1, 90);
            this.Invoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "1");
            IAsyncResult iar2;
            //this.EndInvoke(iar2);
            //IAsyncResult iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "1");
            //this.EndInvoke(iar2);

            ListBuffer.Clear();
            Tabzone1 = CreateZone1();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone1" + DateTime.Now);
            Tabzone2 = CreateZone2();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone2" + DateTime.Now);
            if (dtConfig[0].TransfertAllData.Equals(true))//(tmp[1].Equals(0x01) || tmp[1].Equals(0x02) || tmp[1].Equals(0x03))
            {
                Tabzone3 = CreateZone3();
                if (FlagDebug.Equals(true))
                    monStreamWriter.WriteLine("After CreateZone3" + DateTime.Now);
            }
            Tabzone4 = CreateZone4();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone4" + DateTime.Now);
            Tabzone5 = CreateZone5();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone5" + DateTime.Now);
            Tabzone6 = CreateZone6();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone6" + DateTime.Now);
            Tabzone7 = CreateZone7();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone7" + DateTime.Now);
            Tabzone8 = CreateZone8();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZone8" + DateTime.Now);
            TabzoneValid = CreateZoneValid();
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("After CreateZoneValid" + DateTime.Now);
            this.Invoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "2");
            /*iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "2");
            this.EndInvoke(iar2);*/

            check = zone(Tabzone1, 0);
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("zone1=" + check);
            check = true;
            if (dtConfig[0].TransfertAllData.Equals(true))//(tmp[1].Equals(0x01) || tmp[1].Equals(0x02) || tmp[1].Equals(0x03))
            {
                ChangeString = true;
                ChangeGraisseur = true;
                ChangeArbo = true;
                if (check.Equals(true))
                    check = zone(Tabzone3, 0);
                if (FlagDebug.Equals(true))
                    monStreamWriter.WriteLine("zone3=" + check);
                //Thread.Sleep(200);
                iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "3");
                this.EndInvoke(iar2);
            }

            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 20, LabelProgress, "4");
            this.EndInvoke(iar2);

            if (ChangeString.Equals(true))
            {
                if (check.Equals(true))
                    check = zone(Tabzone2, 0);
                if (FlagDebug.Equals(true))
                    monStreamWriter.WriteLine("zone2=" + check);
            }
                //Thread.Sleep(200);
            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "5");
             this.EndInvoke(iar2);
                       

            if (check.Equals(true))
                check = zone(Tabzone8, 0);
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("zone8=" + check);
            //if (ChangeArbo.Equals(true))
            //{
            if (check.Equals(true))
                check = zone(Tabzone4, 0);
            //}
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("zone4=" + check);
                //Thread.Sleep(200);
            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "6");
            this.EndInvoke(iar2);
            if (check.Equals(true))
                check = zone(Tabzone5,0);
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("zone5=" + check);
            //Thread.Sleep(200);
            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "7");
            this.EndInvoke(iar2);
            if (check.Equals(true))
                check = zone(Tabzone6,0);
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("zone6=" + check);
            //Thread.Sleep(200);
            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "8");
            this.EndInvoke(iar2);
            if (check.Equals(true))
                check = zone(Tabzone7,0);
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("zone7=" + check);
            //Thread.Sleep(200);
            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "9");
            this.EndInvoke(iar2);
            
            if (check.Equals(true))
                check = zone(TabzoneValid,6);
            if (FlagDebug.Equals(true))
                monStreamWriter.WriteLine("TabzoneValid=" + check);
            //Thread.Sleep(200);
            iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10, LabelProgress, "10");
            this.EndInvoke(iar2);
            return check;
        }

        #region paquet 6
        private byte[] Write_Paquet6(byte b)
        {
            byte[] tab = new byte[2];

            tab[0] = 6;
            tab[1] = b;

            return tab;
        }

        private void SendPaquet6(byte b)
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet6(b); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet6();
                    //ReadDataViaBulkTransfer();
                }
                //else
                //    MessageBox.Show("Device not detected");
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void ReadPaquet6()
        {
            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetRcvPaquet6),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetRcvPaquet6(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            Boolean success = false;

            try
            {
                receivedDataBuffer = null;
                ReadFromDeviceDelegate deleg =
                    ((ReadFromDeviceDelegate)(ar.AsyncState));

                deleg.EndInvoke
                    (ref receivedDataBuffer,
                    ref bytesRead,
                    ref success, ar);

                if ((ar.IsCompleted && success))
                {
                    //MyMarshalToForm("Comment", "Data received via bulk transfer.");

                    ListBuffer.Add(receivedDataBuffer);
                }
                else
                {
                    //MyMarshalToForm("Comment", "The attempt to read bulk data has failed.");
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                //MessageBox.Show(ex.ToString());
                throw;
            }
        }

        private bool Paquet6(byte b)
        {
            bool check = false;
            byte[] tmp = null;
            ListBuffer = new List<byte[]>();
            SendPaquet6(b);
            flagRcvData = false;
            cptRcvData = 0;
            while (flagRcvData.Equals(false))
            {
                if (ListBuffer.Count > 0)
                {
                    tmp = ListBuffer[0];
                    if (tmp[0].Equals(6))
                        check = true;
                }
            }
            return check;
        }
        #endregion

        #region CreateZone

        public byte[] CreateZoneValid()
        {
            List<byte> listByte = new List<byte>();

            listByte.Add(0x06);
            listByte.Add(0xAA);

            return listByte.ToArray();
        }

        public byte[] CreateZone1()
        {
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSetTableAdapters.MODULETableAdapter taMod = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
            MINTDataSet.MODULEDataTable dtMod = new MINTDataSet.MODULEDataTable();

            List<byte> listByte = new List<byte>();
            taConfig.Fill(dtConfig);

            listByte.Add(0x03);
            listByte.Add(0x01);

            //listByte.Add(0x00);//Consitance programme, ne pas écrire dedans

            listByte.Add(Convert.ToByte(dataGridViewTransponder["lubricantsIDDataGridViewTextBoxColumn", 0].Value.ToString()));//Type de graisse

            taMod.SelectByNumSerie(dtMod, NumSerieMod.ToString());
            
            //Increment de graisse
            byte[] tmp = ConvertStrToByteNbr2(dtMod[0].IncremGrease.ToString());
            for (int i = 0; i < tmp.Length; i++)
            {
                listByte.Add(tmp[i]);
            }
            //P0Ref
            tmp = ConvertStrToByteNbr2(dtMod[0].P0ref.ToString());
            for (int i = 0; i < tmp.Length; i++)
            {
                listByte.Add(tmp[i]);
            }
            //PMAXRef
            tmp = ConvertStrToByteNbr2(dtMod[0].PMAXref.ToString());
            for (int i = 0; i < tmp.Length; i++)
            {
                listByte.Add(tmp[i]);
            }
            //PMAX
            tmp = ConvertIntToByteTab3(dtMod[0].PMAX.ToString());
            for (int i = 0; i < tmp.Length; i++)
            {
                listByte.Add(tmp[i]);
            }

            tmp=ConvertStrToByte1(dtConfig[0].TimeOutModule.ToString());

            listByte.Add(tmp[0]);//Temps mise en veille en secondes

            //Nom de graisse
            //dataGridViewTransponder["lubricantsIDDataGridViewTextBoxColumn", 0].Value.ToString()
            taLub.SelectAllFromID(dtLub, Convert.ToInt32(dataGridViewTransponder["lubricantsIDDataGridViewTextBoxColumn", 0].Value.ToString()));
            if (dtLub.Count > 0)
            {
                listByte.Add(Convert.ToByte(dtLub[0].LubricantName.ToString().Length));
                tmp = StringToByteTab(dtLub[0].LubricantName.ToString());
                for (int i = 0; i < tmp.Length; i++)
                {
                    listByte.Add(tmp[i]);
                }
            }
            else
            {
                listByte.Add(0); tmp = new byte[1];
            }

            //Ajout du reste pour le paquet
            for (int z = 14+tmp.Length; z < 64; z++)
            {
                listByte.Add(0xFF);
            }

            ////Nom de la tournée
            //string[] str=ListPlanif.SelectedItem.ToString().Split('-');
            //string tournee = str[1].ToString();

            //listByte.Add(Convert.ToByte(tournee.Length));
            //tmp = StringToByteTab(tournee);
            //int x = 0;
            //for (x = 0; x < tmp.Length; x++)
            //{
            //    listByte.Add(tmp[x]);
            //}


            //for (int j = x; j < 31; j++)
            //{
            //    listByte.Add(0xFF);
            //}

            ////Nom du site
            //listByte.Add(Convert.ToByte(dtConfig[0].Company.ToString().Length));
            //tmp = StringToByteTab(dtConfig[0].Company.ToString());
            //for (x = 0; x < tmp.Length; x++)
            //{
            //    listByte.Add(tmp[x]);
            //}



            //for (int j = x; j < 31; j++)
            //{
            //    listByte.Add(0xFF);
            //}
            return listByte.ToArray();
        }

        public byte[] StringToByteTab(string str)
        {
            Encoding iso = Encoding.GetEncoding("ISO-8859-15");
            Encoding utf8 = Encoding.UTF8;
            byte[] ub = utf8.GetBytes(str);
            byte[] tmp = Encoding.Convert(utf8, iso, ub);
            return tmp;
        }
        public byte[] CreateZone2()
        {
            List<byte> listByte = new List<byte>();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new MINTDataSetTableAdapters.CONFIGTableAdapter();

            listByte.Add(0x03);
            listByte.Add(0x02);

            for (int i = 2; i < 64; i++)
            {
                listByte.Add(0xFF);
            }
            taConfig.Fill(dtConfig);
            if(dtConfig[0].GreaseUnity.ToString().Equals("gr"))
                listByte = AddString(listByte, "gr", 64);
            else
                listByte = AddString(listByte, RM.GetString("cm3"), 64);
            listByte = AddString(listByte, RM.GetString("bars"), 64);
            listByte = AddString(listByte, RM.GetString("Ok"), 64);
            listByte = AddString(listByte, RM.GetString("Cancel"), 64);
            listByte = AddString(listByte, RM.GetString("Quit"), 64);
            listByte = AddString(listByte, RM.GetString("Back"), 64);
            listByte = AddString(listByte, RM.GetString("Previous"), 64);
            listByte = AddString(listByte, RM.GetString("NEXT"), 64);
            listByte = AddString(listByte, RM.GetString("WriteMsg"), 64);
            listByte = AddString(listByte, RM.GetString("INFOS_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("DAYS_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("Failure"), 64);
            listByte = AddString(listByte, RM.GetString("Machinery"), 64);
            listByte = AddString(listByte, RM.GetString("Component"), 64);
            listByte = AddString(listByte, RM.GetString("Nipples"), 64);
            listByte = AddString(listByte, RM.GetString("QtyInjected"), 64);
            listByte = AddString(listByte, RM.GetString("PressMes"), 64);
            listByte = AddString(listByte, RM.GetString("LEAKAGE_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("BLOCKED_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("Init"), 64);
            listByte = AddString(listByte, RM.GetString("LoadData"), 64);
            listByte = AddString(listByte, RM.GetString("TAGS_IN_DB_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("ENTRY_LOG_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("ENTRY_ROAD_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("CALIBRATION_DATA_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("REFERENCE_PLAN_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("LAST_GREASING_DATE_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("GREASED_BY_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("NEXT_GREASING_DATA_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("FREQUENCY_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("MODE_ROAD_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("MODE_SITE_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("ModeProg"), 64);
            listByte = AddString(listByte, RM.GetString("ModeCalib"), 64);
            listByte = AddString(listByte, RM.GetString("VOLUME_SENSOR_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("PRESSURE_SENSOR_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("IMPULSES_NUMBER_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("MEASURED_QUANTITY_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("REFERENCE_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("REFERENCE_PRESSURE_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("SECURITY_ALERT_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("USER_MENU_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("ErrorTypeGrease"), 64);
            listByte = AddString(listByte, RM.GetString("ErrorID"), 64);
            listByte = AddString(listByte, RM.GetString("IDNotInRoute"), 64);
            listByte = AddString(listByte, RM.GetString("IDNotFound"), 64);
            listByte = AddString(listByte, RM.GetString("ErrorWrite"), 64);
            listByte = AddString(listByte, RM.GetString("WRITE_NOT_ALLOWED_MSG"), 64);
            listByte = AddString(listByte, RM.GetString("MEMORY_FULL_MSG"), 64);

            //Message sécurité
            
            foreach (DataRow dr in dtConfig)
            {
                string[] mesg = { "MsgDefault", "MsgLvl1", "MsgLvl2", "MsgLvl3", "MsgLvl4", "MsgLvl5" };

                foreach (string message in mesg)
                {
                    if (dr[message].ToString().Length < 64)
                        listByte = AddString(listByte, dr[message].ToString(), 64);
                    else if (dr[message].ToString().Length < 128 && dr[message].ToString().Length >= 64)
                        listByte = AddString(listByte, dr[message].ToString(), 128);
                    else if (dr[message].ToString().Length < 192 && dr[message].ToString().Length >= 128)
                        listByte = AddString(listByte, dr[message].ToString(), 192);
                    else
                        listByte = AddString(listByte, dr[message].ToString(), 256);
                }



                /*
                if(dr["MsgDefault"].ToString().Length<64)
                    listByte = AddString(listByte, dr["MsgDefault"].ToString(), 64);
                else if (dr["MsgDefault"].ToString().Length < 128 && dr["MsgDefault"].ToString().Length >=64)
                    listByte = AddString(listByte, dr["MsgDefault"].ToString(), 128);
                else if (dr["MsgDefault"].ToString().Length < 192 && dr["MsgDefault"].ToString().Length >= 128)
                    listByte = AddString(listByte, dr["MsgDefault"].ToString(), 192);
                else
                    listByte = AddString(listByte, dr["MsgDefault"].ToString(), 256);

                if (dr["MsgLvl1"].ToString().Length < 65)
                    listByte = AddString(listByte, dr["MsgLvl1"].ToString(), 64);
                else if (dr["MsgLvl1"].ToString().Length < 129 && dr["MsgLvl1"].ToString().Length > 64)
                    listByte = AddString(listByte, dr["MsgLvl1"].ToString(), 128);
                else if (dr["MsgLvl1"].ToString().Length < 193 && dr["MsgLvl1"].ToString().Length > 128)
                    listByte = AddString(listByte, dr["MsgLvl1"].ToString(), 192);
                else
                    listByte = AddString(listByte, dr["MsgLvl1"].ToString(), 256);

                if (dr["MsgLvl2"].ToString().Length < 65)
                    listByte = AddString(listByte, dr["MsgLvl2"].ToString(), 64);
                else if (dr["MsgLvl2"].ToString().Length < 129 && dr["MsgLvl2"].ToString().Length > 64)
                    listByte = AddString(listByte, dr["MsgLvl2"].ToString(), 128);
                else if (dr["MsgLvl2"].ToString().Length < 193 && dr["MsgLvl2"].ToString().Length > 128)
                    listByte = AddString(listByte, dr["MsgLvl2"].ToString(), 192);
                else
                    listByte = AddString(listByte, dr["MsgLvl2"].ToString(), 256);

                if (dr["MsgLvl3"].ToString().Length < 65)
                    listByte = AddString(listByte, dr["MsgLvl3"].ToString(), 64);
                else if (dr["MsgLvl3"].ToString().Length < 129 && dr["MsgLvl3"].ToString().Length > 64)
                    listByte = AddString(listByte, dr["MsgLvl3"].ToString(), 128);
                else if (dr["MsgLvl3"].ToString().Length < 193 && dr["MsgLvl3"].ToString().Length > 128)
                    listByte = AddString(listByte, dr["MsgLvl3"].ToString(), 192);
                else
                    listByte = AddString(listByte, dr["MsgLvl3"].ToString(), 256);


                if (dr["MsgLvl4"].ToString().Length < 65)
                    listByte = AddString(listByte, dr["MsgLvl4"].ToString(), 64);
                else if (dr["MsgLvl4"].ToString().Length < 129 && dr["MsgLvl4"].ToString().Length > 64)
                    listByte = AddString(listByte, dr["MsgLvl4"].ToString(), 128);
                else if (dr["MsgLvl4"].ToString().Length < 193 && dr["MsgLvl4"].ToString().Length > 128)
                    listByte = AddString(listByte, dr["MsgLvl4"].ToString(), 192);
                else
                    listByte = AddString(listByte, dr["MsgLvl4"].ToString(), 256);

                if (dr["MsgLvl5"].ToString().Length < 65)
                    listByte = AddString(listByte, dr["MsgLvl5"].ToString(), 64);
                else if (dr["MsgLvl5"].ToString().Length < 129 && dr["MsgLvl5"].ToString().Length > 64)
                    listByte = AddString(listByte, dr["MsgLvl5"].ToString(), 128);
                else if (dr["MsgLvl5"].ToString().Length < 193 && dr["MsgLvl5"].ToString().Length > 128)
                    listByte = AddString(listByte, dr["MsgLvl5"].ToString(), 192);
                else
                    listByte = AddString(listByte, dr["MsgLvl5"].ToString(), 256);

                */
            }

            return listByte.ToArray();
        }

        public byte[] CreateZone3()
        {
            List<byte> listByte = new List<byte>();
            try
            {
                listByte.Add(0x03);
                listByte.Add(0x03);
                int nbr = Project_Mint.Properties.Resources.zone2.Length / 64;
                if (!(64 * nbr).Equals(Project_Mint.Properties.Resources.zone2.Length))
                    nbr += 1;
                byte[] buffer = ConvertStrToByteNbr2(nbr.ToString());
                for (int i = 0; i < 2; i++)
                {
                    listByte.Add(buffer[i]);
                }
                for (int i = 4; i < 64; i++)
                {
                    listByte.Add(0xFF);
                }

                for (int i = 0; i < Project_Mint.Properties.Resources.zone2.Length; i++)
                {
                    listByte.Add(Convert.ToByte(Project_Mint.Properties.Resources.zone2[i].ToString()));
                }
                //int tmp = listByte.Count / 64;
                //tmp = tmp * 64;
                //if (!listByte.Count.Equals(tmp))
                //{
                //    for (int i = 0; i < 64 - (listByte.Count - tmp); i++)
                //    {
                //        listByte.Add(0xFF);
                //    }
                //}

            }
            catch (Exception ex) { MessageBox.Show(ex.ToString());}
            return listByte.ToArray();
        }

        public byte[] CreateZone4()
        {
            List<byte> listByte = new List<byte>();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSet.COMPONENTSDataTable dtCompTmp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransTmp = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransTmp = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();

            taConfig.Fill(dtConfig);
            listByte.Add(0x03);
            listByte.Add(0x04);

            

            //listByte.Add(Convert.ToByte(DateTime.Now.Year.ToString().Substring(2)));
            //listByte.Add(Convert.ToByte(DateTime.Now.Month.ToString()));
            //listByte.Add(Convert.ToByte(DateTime.Now.Day.ToString()));
            //listByte.Add(Convert.ToByte(DateTime.Now.Hour.ToString()));
            //listByte.Add(Convert.ToByte(DateTime.Now.Minute.ToString()));
            //listByte.Add(Convert.ToByte(DateTime.Now.Second.ToString()));

            taMach.Fill(dtMach);
            listByte.Add((byte)dtMach.Count);

            //Nom du site
            listByte.Add(Convert.ToByte(dtConfig[0].Company.ToString().Length));
            byte[] tmp = StringToByteTab(dtConfig[0].Company.ToString());
            for (int x = 0; x < tmp.Length; x++)
            {
                listByte.Add(tmp[x]);
            }
            //int z = 3 + dtConfig[0].Company.ToString().Length - 1;
            for (int i = listByte.Count; i < 64; i++)//Rempli le reste du paquet par 0xFF
            {
                listByte.Add(0xFF);
            }
            listNumOrdreMach = new Dictionary<int, int>();
            listNumOrderNipple = new Dictionary<int, int>();
            listNumOrdreComp = new Dictionary<int, int>();
            int cptMach = 0, cptComp = 0, cptNipple = 0;
            foreach (DataRow drMach in dtMach)
            {
                cptComp = 0;
                //Add machine
                listNumOrdreMach.Add(Convert.ToInt32(drMach["MachineID"].ToString()), cptMach);
                cptMach += 1;
                taComp.FindByIDMachine(dtComp, Convert.ToInt32(drMach["MachineID"].ToString()));
                listByte.Add((byte)dtComp.Count);
                if(dtConfig[0].NivMsgSecurite.Equals(0))
                    listByte.Add(Convert.ToByte(drMach["DangerLevel"].ToString()));
                else
                    listByte.Add(0x00);
                listByte.Add(Convert.ToByte(drMach["ProgrammedRFID"].ToString()));

                listByte.Add(Convert.ToByte(drMach["MachineName"].ToString().Length));
                byte[] buffer = StringToByteTab(drMach["MachineName"].ToString());
                for (int i = 0; i < buffer.Length; i++)
                {
                    listByte.Add(buffer[i]);
                }
                for (int i = 4 + buffer.Length; i < 64; i++)//Rempli le reste du paquet par 0xFF
                {
                    listByte.Add(0xFF);
                }
                foreach (DataRow drComp in dtComp)
                {
                    cptNipple = 0;
                    //Add component
                    listNumOrdreComp.Add(Convert.ToInt32(drComp["ComponentID"].ToString()), cptComp);
                    cptComp += 1;
                    taTrans.SelectByCompID(dtTrans, Convert.ToInt32(drComp["ComponentID"].ToString()));
                    listByte.Add((byte)dtTrans.Count);
                    if (dtConfig[0].NivMsgSecurite.Equals(1))
                        listByte.Add(Convert.ToByte(drComp["DangerLevel"].ToString()));
                    else
                        listByte.Add(0x00);
                    listByte.Add(Convert.ToByte(drComp["ProgrammedRFID"].ToString()));

                    listByte.Add(Convert.ToByte(drComp["ComponentName"].ToString().Length));

                    Encoding iso = Encoding.GetEncoding("ISO-8859-15");
                    Encoding utf8 = Encoding.UTF8;
                    byte[] ub = utf8.GetBytes(drComp["ComponentName"].ToString());
                    buffer = Encoding.Convert(utf8, iso, ub);

                    //buffer = System.Text.Encoding.ASCII.GetBytes(drComp["ComponentName"].ToString());
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        listByte.Add(buffer[i]);
                    }
                    for (int i = 4 + buffer.Length; i < 64; i++)//Rempli le reste du paquet par 0xFF
                    {
                        listByte.Add(0xFF);
                    }
                    foreach (DataRow drTrans in dtTrans)
                    {
                        try
                        {
                            //Add Nipple
                            listNumOrderNipple.Add(Convert.ToInt32(drTrans["TransponderID"].ToString()), cptNipple);
                            cptNipple += 1;
                            buffer = ConvertIntToByteTab3(drTrans["TransponderID"].ToString());
                            for (int i = 0; i < 3; i++)
                            {
                                listByte.Add(buffer[i]);
                            }
                            buffer = ConvertIntToByteTab4(drTrans["RFID"].ToString());
                            for (int i = 0; i < 4; i++)
                            {
                                listByte.Add(buffer[i]);
                            }
                            listByte.Add(Convert.ToByte(drTrans["LubricantsID"].ToString()));

                            decimal refpress = Convert.ToDecimal(drTrans["RefPressure"].ToString()) * 1000;
                            int tolpress = Convert.ToInt32(drTrans["PressureTolerance"].ToString()) * 1000;
                            int maxpress = (int)refpress + tolpress;
                            int minpress = (int)refpress - tolpress;

                            buffer = ConvertIntToByteTab3(minpress.ToString());
                            for (int i = 0; i < 3; i++)
                            {
                                listByte.Add(buffer[i]);
                            }

                            buffer = ConvertIntToByteTab3(maxpress.ToString());
                            for (int i = 0; i < 3; i++)
                            {
                                listByte.Add(buffer[i]);
                            }
                            listByte.Add(Convert.ToByte(drTrans["ProgrammedRFID"].ToString()));

                            listByte.Add(Convert.ToByte(drTrans["TransponderName"].ToString().Length));
                            buffer = StringToByteTab(drTrans["TransponderName"].ToString());
                            for (int i = 0; i < buffer.Length; i++)
                            {
                                listByte.Add(buffer[i]);
                            }
                            for (int i = 16 + buffer.Length; i < 64; i++)//Rempli le reste du paquet par 0xFF
                            {
                                listByte.Add(0xFF);
                            }
                        }
                        catch (Exception ex) { ex.ToString();  }

                        //Ajout du nouveau paquet pour les infos d'historique
                        //taHist.SelectMaxLubDateFromIDNipple(dtHist, Convert.ToInt32(drTrans["TransponderID"].ToString()));
                        //taTransTmp.SelectByIDNipple(dtTransTmp, Convert.ToInt32(drTrans["TransponderID"].ToString()));
                        //DateTime d2 = Convert.ToDateTime(drTrans["LastLubricationDate"].ToString());
                        //taHist.SelectHistFromIDDate(dtHist, Convert.ToInt32(drTrans["TransponderID"].ToString()),d2.Date.Year,d2.Date.Month,d2.Date.Day);
                        taHist.SelectFromIdNippleOrderByLubDate(dtHist, Convert.ToInt32(drTrans["TransponderID"].ToString()));
                        if (dtHist.Count > 0)
                        {
                            try
                            {
                                DateTime d = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                                
                                listByte.Add(Convert.ToByte(d.Year.ToString().Substring(2)));

                                listByte.Add((byte)d.Date.Month);
                                listByte.Add((byte)d.Date.Day);

                                int nbrJour = Convert.ToInt32(drTrans["Interval"].ToString());    
                                if(drTrans["IntervalUnit"].ToString().Equals("Semaine(s)"))
                                    nbrJour=nbrJour*7;
                                if(drTrans["IntervalUnit"].ToString().Equals("Mois"))
                                    nbrJour=nbrJour*30;
                                if (drTrans["IntervalUnit"].ToString().Equals("Année(s)"))
                                    nbrJour=nbrJour*365;
                                tmp = ConvertStrToByteNbr2(nbrJour.ToString());
                                for (int i = 0; i < tmp.Length; i++)
                                {
                                    listByte.Add(tmp[i]);
                                }
                                int round = Convert.ToInt32(Convert.ToDouble(dtHist[0].QtyInjected)*1000);
                                tmp = ConvertIntToByteTab4(round.ToString());
                                for (int i = 0; i < tmp.Length; i++)
                                {
                                    listByte.Add(tmp[i]);
                                }
                                round = Convert.ToInt32(Convert.ToDouble(dtHist[0].PressMeasured)*1000);
                                tmp = ConvertIntToByteTab3(round.ToString());
                                for (int i = 0; i < tmp.Length; i++)
                                {
                                    listByte.Add(tmp[i]);
                                }
                                string drawing = drTrans["DrawingNumber"].ToString();
                                listByte.Add((byte)drawing.Length);
                                for (int i = 0; i < drawing.Length; i++)
                                {
                                    listByte.Add((byte)drawing[i]);
                                }
                                if (drawing.Length < 15)
                                {
                                    for (int i = drawing.Length; i < 15; i++)
                                    {
                                        listByte.Add(0xFF);
                                    }
                                }
                                string nomGr;
                                try
                                {
                                    listByte.Add((byte)dtHist[0].NomGraisseur.ToString().Length);
                                    nomGr = dtHist[0].NomGraisseur.ToString();
                                }
                                catch (Exception exe)
                                {
                                    exe.ToString();
                                    nomGr = "INCONNU";
                                    listByte.Add((byte)nomGr.Length);
                                }
                                for (int i = 0; i < nomGr.Length; i++)
                                {
                                    listByte.Add((byte)nomGr[i]);
                                }

                                for (int i = 29 + nomGr.Length; i < 64; i++)
                                {
                                    listByte.Add(0xFF);
                                }
                            }
                            catch (Exception ex) { ex.ToString(); }
                        }
                        else//Pas encore d'historique pour le nipple
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                listByte.Add(0x00);
                            }
                            int nbrJour = Convert.ToInt32(drTrans["Interval"].ToString());
                            if (drTrans["IntervalUnit"].ToString().Equals("Semaine(s)"))
                                nbrJour = nbrJour * 7;
                            if (drTrans["IntervalUnit"].ToString().Equals("Mois"))
                                nbrJour = nbrJour * 30;
                            if (drTrans["IntervalUnit"].ToString().Equals("Année(s)"))
                                nbrJour = nbrJour * 365;
                            tmp = ConvertStrToByteNbr2(nbrJour.ToString());
                            for (int i = 0; i < tmp.Length; i++)
                            {
                                listByte.Add(tmp[i]);
                            }
                            for (int i = 0; i < 7; i++)
                            {
                                listByte.Add(0x00);
                            }
                            string drawing = drTrans["DrawingNumber"].ToString();
                            listByte.Add((byte)drawing.Length);
                            for (int i = 0; i < drawing.Length; i++)
                            {
                                listByte.Add((byte)drawing[i]);
                            }

                            if (drawing.Length < 15)
                            {
                                for (int i = drawing.Length; i < 15; i++)
                                {
                                    listByte.Add(0xFF);
                                }
                            }

                            listByte.Add(1);
                            string t = " ";
                            listByte.Add((byte)t[0]);
                            //for (int i = 0; i < NomGraisseur.Length; i++)
                            //{
                            //    listByte.Add((byte)NomGraisseur[i]);
                            //}

                            for (int i = 29+1 ; i < 64; i++)
                            {
                                listByte.Add(0xFF);
                            }
                        }
                    }
                }
            }

            return listByte.ToArray();
        }

        public byte[] CreateZone5()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
            MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();
            List<byte> listByte = new List<byte>();
            

            listByte.Add(0x03);
            listByte.Add(0x05);

            byte[] buffer = ConvertStrToByteNbr2(CountCheckedRows().ToString());
            for (int i = 0; i < 2; i++)
            {
                listByte.Add(buffer[i]);
            }

            listByte.Add((byte)CountMachInGrid());

            //Nom de la tournée
            string[] str = ListPlanif.SelectedItem.ToString().Split('-');
            string tournee = string.Empty;
            bool flagTournee = false;
            foreach (String str2 in str)
            {
                if (flagTournee.Equals(true))
                    tournee += str2+" ";
                else
                    flagTournee = true;
            }            

            listByte.Add(Convert.ToByte(tournee.Length));
            byte[] tmp = StringToByteTab(tournee);
            int x = 0;
            for (x = 0; x < tmp.Length; x++)
            {
                listByte.Add(tmp[x]);
            }
            for (int i = x; i < 31; i++)
            {
                listByte.Add(0xFF);
            }

            taGraisseur.SelectByID(dtGraisseur,Int32.Parse(cbbListeGraisseur.SelectedValue.ToString()));
            buffer = ConvertIntToByteTab4(dtGraisseur[0].RFID.ToString());
            for (int i = 0; i < 4; i++)
            {
                listByte.Add(buffer[i]);
            }

            for (int i =listByte.Count; i < 64; i++)//Rempli le reste du paquet par 0xFF
            {
                listByte.Add(0xFF);
            }

            #region Creation de la liste machine
            listMach = new List<DataTourneeMach>();
            List<DataTourneeNipple> listTmpNipple=new List<DataTourneeNipple>();
            List<DataTourneeComp> listTmpComp=new List<DataTourneeComp>();
            ListIdTournee = new List<int>();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taCompTmp=new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtCompTmp=new MINTDataSet.COMPONENTSDataTable();
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                {
                    ListIdTournee.Add(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));

                    taComp.FillBy1(dtComp, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));                    
                    int numOrdreMach = SearchNumOrdreMach(Convert.ToInt32(dtComp[0].MachineryID.ToString()));
                    int numOrdreComp = SearchNumOrdreComp(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                    int numOrdreNipple = SearchNumOrdreNipple(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));

                    if (SearchMachInList(numOrdreMach).Equals(false))
                    {
                        //Machine existe pas encore                       
                        listTmpNipple = new List<DataTourneeNipple>();
                        listTmpComp = new List<DataTourneeComp>();
                        DataTourneeNipple dttNipple = new DataTourneeNipple(numOrdreNipple, Convert.ToInt32(Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()) * 1000), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        listTmpNipple.Add(dttNipple);
                        DataTourneeComp dttComp = new DataTourneeComp(numOrdreComp, 1, listTmpNipple, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        listTmpComp.Add(dttComp);
                        taCompTmp.FillBy(dtCompTmp, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        DataTourneeMach dttMach = new DataTourneeMach(numOrdreMach, 1, listTmpComp, dtCompTmp[0].MachineryID);
                        listMach.Add(dttMach);
                    }
                    else
                    {
                        //Machine existe deja
                        if (SearchCompInMachList(numOrdreMach, numOrdreComp).Equals(false))
                        {
                            //Composant existe pas encore mais la machine existe
                            foreach (DataTourneeMach m in listMach)
                            {
                                if (m.NumOrdreMach.ToString().Equals(numOrdreMach.ToString()))
                                {
                                    listTmpNipple = new List<DataTourneeNipple>();
                                    listTmpComp = new List<DataTourneeComp>();
                                    DataTourneeNipple dttNipple = new DataTourneeNipple(numOrdreNipple, Convert.ToInt32(Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()) * 1000), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                    listTmpNipple.Add(dttNipple);
                                    DataTourneeComp dttComp = new DataTourneeComp(numOrdreComp, 1, listTmpNipple, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                    m.NbrComp += 1;
                                    m.ListDataTourneeComp.Add(dttComp);
                                }
                            }
                        }
                        else
                        {
                            //Composant existe
                            foreach (DataTourneeMach m in listMach)
                            {
                                if (m.NumOrdreMach.ToString().Equals(numOrdreMach.ToString()))
                                {
                                    foreach (DataTourneeComp c in m.ListDataTourneeComp)
                                    {
                                        if (c.NumOrdreComp.ToString().Equals(numOrdreComp.ToString()))
                                        {
                                            c.NbrNipple += 1;
                                            taCompTmp.FillBy(dtCompTmp, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));

                                            DataTourneeNipple dttNipple = new DataTourneeNipple(numOrdreNipple, Convert.ToInt32(Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()) * 1000), Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                            c.ListDataTourneeNipple.Add(dttNipple);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            #endregion

            listNumOrdreMachTournee = new Dictionary<int, int>();
            listNumOrderNippleTournee = new Dictionary<int, int>();
            listNumOrdreCompTournee = new Dictionary<int, int>();
            int cptMach = 0, cptComp = 0, cptNipple = 0;
            foreach (DataTourneeMach m in listMach)
            {
                listNumOrdreMachTournee.Add(m.IdMach, cptMach); cptMach++;
                listByte.Add((byte)m.NumOrdreMach);
                listByte.Add((byte)m.NbrComp);
                for (int i = 0; i < 62; i++)
                {
                    listByte.Add(0xFF);
                }
                foreach (DataTourneeComp c in m.ListDataTourneeComp)
                {
                    listNumOrdreCompTournee.Add(c.IdComp, cptComp); cptComp++;
                    listByte.Add((byte)c.NumOrdreComp);
                    listByte.Add((byte)c.NbrNipple);
                    for (int i = 0; i < 62; i++)
                    {
                        listByte.Add(0xFF);
                    }
                    foreach (DataTourneeNipple n in c.ListDataTourneeNipple)
                    {
                        listNumOrderNippleTournee.Add(n.IdNipple, cptNipple); cptNipple++;
                        listByte.Add((byte)n.NumOrdreNipple);
                        tmp=ConvertIntToByteTab3(n.QtyNom.ToString());
                        for (int i = 0; i < tmp.Length; i++)
                        {
                            listByte.Add(tmp[i]);
                        }
                        for (int i = 0; i < 60; i++)
                        {
                            listByte.Add(0xFF);
                        }
                    }
                    cptNipple = 0;
                }
                cptComp = 0;
            }

            return listByte.ToArray();
        }

        public byte[] CreateZone6()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp=new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp=new MINTDataSet.COMPONENTSDataTable();
            List<byte> listByte = new List<byte>();
            List<DataBaseInfo> listInfo = new List<DataBaseInfo>();
            DataBaseInfo info=null;

            taTrans.SelectActiveOrderByRFID(dtTrans);
            foreach (DataRow dr in dtTrans)
            {
                int tournee = 0;
                taComp.FillBy1(dtComp,Convert.ToInt32(dr["ComponentID"].ToString()));
                
                if(SearchTransInTournee(Convert.ToInt32(dr["TransponderID"].ToString())).Equals(true))
                    tournee=1;
                if (dr["PointType"].ToString().Equals("1"))//Tag individual
                {
                    if(tournee.Equals(1))
                        info = new DataBaseInfo(Convert.ToInt32(dr["RFID"].ToString()), 0, tournee, SearchNumOrdreMachTournee(dtComp[0].MachineryID), SearchNumOrdreCompTournee(dtComp[0].ComponentID), SearchNumOrdreNippleTournee(Convert.ToInt32(dr["TransponderID"].ToString())));
                    else
                        info = new DataBaseInfo(Convert.ToInt32(dr["RFID"].ToString()), 0, tournee, SearchNumOrdreMach(dtComp[0].MachineryID), SearchNumOrdreComp(dtComp[0].ComponentID), SearchNumOrdreNipple(Convert.ToInt32(dr["TransponderID"].ToString())));
                }
                else                                      //Tag bloc
                {
                    if(tournee.Equals(1))
                        info = new DataBaseInfo(Convert.ToInt32(dr["RFID"].ToString()), GetPositionBloc(Convert.ToInt32(dr["TransponderID"].ToString())), tournee, SearchNumOrdreMachTournee(dtComp[0].MachineryID), SearchNumOrdreCompTournee(dtComp[0].ComponentID), SearchNumOrdreNippleTournee(Convert.ToInt32(dr["TransponderID"].ToString())));
                    else
                        info = new DataBaseInfo(Convert.ToInt32(dr["RFID"].ToString()), GetPositionBloc(Convert.ToInt32(dr["TransponderID"].ToString())), tournee, SearchNumOrdreMach(dtComp[0].MachineryID), SearchNumOrdreComp(dtComp[0].ComponentID), SearchNumOrdreNipple(Convert.ToInt32(dr["TransponderID"].ToString())));
                }
                    listInfo.Add(info);
            }

            listByte.Add(0x03);
            listByte.Add(0x06);

            byte[] tmp = ConvertIntToByteTab3(dtTrans.Count.ToString());
            for (int i = 0; i < tmp.Length; i++)
            {
                listByte.Add(tmp[i]);
            }
            for (int i = 0; i < 59; i++)
            {
                listByte.Add(0xFF);
            }

            foreach (DataBaseInfo db in listInfo)
            {
                tmp = ConvertIntToByteTab4(db.Rfid.ToString());
                for (int i = 0; i < tmp.Length; i++)
                {
                    listByte.Add(tmp[i]);
                }
                listByte.Add((byte)db.PosBloc);
                listByte.Add((byte)db.FlagTournee);
                listByte.Add((byte)db.NumOrdreMach);
                listByte.Add((byte)db.NumOrdreComp);
                listByte.Add((byte)db.NumOrdreNipple);
                for (int i = 0; i < 55; i++)
                {
                    listByte.Add(0xFF);
                }
            }

            return listByte.ToArray();
        }

        public byte[] CreateZone8()
        {
            MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
            MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();
            List<byte> listByte = new List<byte>();

            listByte.Add(0x03);
            listByte.Add(0x08);
            taGraisseur.Fill(dtGraisseur);
            //byte[] tmp = ConvertIntToByteTab2(dtGraisseur.Count.ToString());
            //for (int i = 0; i < tmp.Length; i++)
            //{
            //    listByte.Add(tmp[i]);
            //}
            listByte.Add((byte)dtGraisseur.Count);
            for (int i = 0; i < 61; i++)
            {
                listByte.Add(0xFF);
            }
            byte[] tmp = null;
            foreach (DataRow dr in dtGraisseur)
            {
                tmp = ConvertIntToByteTab4(dr["RFID"].ToString());
                for (int i = 0; i < 4; i++)
                {
                    listByte.Add(tmp[i]);
                }

                listByte.Add((byte)dr["LubricatorName"].ToString().Length);
                string nomGr = dr["LubricatorName"].ToString();
                for (int i = 0; i < nomGr.Length; i++)
                {
                    listByte.Add((byte)nomGr[i]);
                }
                for (int i = nomGr.Length; i < 27; i++)
                {
                    listByte.Add(0xFF);
                }
            }

            return listByte.ToArray();
        }

        public byte[] CreateZone7()
        {
            List<byte> listByte = new List<byte>();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            List<string> listidAll = new List<string>();

            taTrans.SelectAllActive(dtTrans);
            foreach (DataRow dr in dtTrans)
            {
                listidAll.Add(dr["TransponderID"].ToString());
            }

            listByte.Add(0x03);
            listByte.Add(0x07);

            byte[] tmp = ConvertIntToByteTab3(dtTrans.Count.ToString());
            for (int i = 0; i < tmp.Length; i++)
            {
                listByte.Add(tmp[i]);
            }

            for (int i = 0; i < 59; i++)
            {
                listByte.Add(0xFF);
            }
     
            int cpt = 1;
            foreach (string str in listidAll)
            {
                if (!cpt.Equals(22))
                {
                    tmp = ConvertIntToByteTab3(str);
                    for (int i = 0; i < tmp.Length; i++)
                    {
                        listByte.Add(tmp[i]);
                    }
                    cpt += 1;
                }
                else
                {
                    cpt = 2;
                    listByte.Add(0xFF);
                    tmp = ConvertIntToByteTab3(str);
                    for (int i = 0; i < tmp.Length; i++)
                    {
                        listByte.Add(tmp[i]);
                    }
                }
            }

            return listByte.ToArray();
        }

        #endregion

        #region SendZone
        private bool zone(byte[] tab,int paquet)
        {
            bool check = false;
            //byte[] tmp = null;
            ListBuffer = new List<byte[]>();
            
            check=SendZone(tab,paquet);

            return check;
        }

        private bool SendZone(byte[] tmp, int paquet)
        {
            try
            {
                bool check = true;
                int cpt = 0;
                byte[] res = new byte[64];
                for (int j = 0; j < res.Length; j++)
                {
                    res[j] = 0xFF;
                }
                int nbr = tmp.Length / 64;
                nbr = nbr * 64;
                for (int i = 0; i < tmp.Length; i++)
                {
                    //ListBuffer.Clear();
                    res[cpt] = tmp[i];
                    if (cpt.Equals(63))
                    {
                        //envoie des données
                        Thread.Sleep(10);
                        SendDataNew(res);
                        Thread.Sleep(10);
                        cpt = 0;
                        for (int j = 0; j < res.Length; j++)
                        {
                            res[j] = 0xFF;
                        }
                        if (ReadSynchronous(paquet).Equals(false))
                            check=false;
                    }
                    else
                    {
                        cpt += 1;
                    }

                }
                if (!cpt.Equals(0))
                {
                    for (int i = cpt; i < 63; i++)
                    {
                        res[i] = 0xFF;
                    }
                    Thread.Sleep(10);
                    SendDataNew(res);
                    Thread.Sleep(10);
                    if (ReadSynchronous(paquet).Equals(false))
                        check = false;
                }
                return check;
                //ReadDataViaBulkTransferNew();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); return false; }
        }

        private bool ReadSynchronous(int paquet)
        {
            UInt32 bytesRead = 0;
            Byte[] buffer = new Byte[64];
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            myWinUsbDevice.ReadViaInterruptTransfer(System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe), bytesToRead, ref buffer,ref bytesRead,ref success);

            try{
                if (paquet.Equals(6))
                {
                    ListBuffer.Add(buffer);
                    if (buffer[0].Equals(6))
                        success = true;
                }
                else
                {
                    ListBuffer.Add(buffer);
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        if (!buffer[i].Equals(0))
                            success = false;
                    }
                }
                return success;
            }
            catch (Exception ex) { ex.ToString(); return false; }
        }


        private void SendDataNew(byte[] writeTab)
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                //String dataToSend = "";
                Byte[] databuffer;
                //String formText = "";
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = writeTab;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                // If the device hasn't been detected, was removed, or timed out on a previous attempt
                // to access it, look for the device.

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }
        
        private void ReadDataViaBulkTransferNew()
        {

            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            //  Define a delegate for the ReadViaBulkTransfer method of WinUsbDevice.

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {

                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetReceivedBulkDataNew),
                    MyReadFromDeviceDelegate);
               
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetReceivedBulkDataNew(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            //String receivedtext = "";
            Boolean success = false;

            try
            {
                receivedDataBuffer = null;

                // Define a delegate using the IAsyncResult object.

                ReadFromDeviceDelegate deleg =
                    ((ReadFromDeviceDelegate)(ar.AsyncState));

                // Get the IAsyncResult object and the values of other paramaters that the
                // BeginInvoke method passed ByRef.
                
                deleg.EndInvoke
                    (ref receivedDataBuffer,
                    ref bytesRead,
                    ref success, ar);

                // Display the received data in the form's list box.
                
                if ((ar.IsCompleted && success))
                {
                    ListBuffer.Add(receivedDataBuffer);
                    //LInfo.Text = "Read data complete.";
                }
                else
                {
                    //LInfo.Text="The attempt to read bulk data has failed.";
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void ReadResult()
        {

            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            //  Define a delegate for the ReadViaBulkTransfer method of WinUsbDevice.

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {

                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetResult),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetResult(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            //String receivedtext = "";
            Boolean success = false;

            try
            {
                receivedDataBuffer = null;

                // Define a delegate using the IAsyncResult object.

                ReadFromDeviceDelegate deleg =
                    ((ReadFromDeviceDelegate)(ar.AsyncState));

                // Get the IAsyncResult object and the values of other paramaters that the
                // BeginInvoke method passed ByRef.

                deleg.EndInvoke
                    (ref receivedDataBuffer,
                    ref bytesRead,
                    ref success, ar);

                // Display the received data in the form's list box.

                if ((ar.IsCompleted && success))
                {
                    ListBufferResult.Add(receivedDataBuffer);
                    //LInfo.Text = "Read data complete.";
                }
                else
                {
                    //LInfo.Text="The attempt to read bulk data has failed.";
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        #endregion

        private int GetPositionBloc(int id)
        {
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            int pos = 0;
            int ind = 2;

            taBloc.SelectByIdNipple(dtBloc, id.ToString());
            if (dtBloc[0].IdParentNipple.ToString().Equals("-1"))
                pos = 1;
            else
            {
                taBloc.SelectChildFromParentID(dtBloc, dtBloc[0].IdParentNipple.ToString());
                foreach (DataRow dr in dtBloc)
                {
                    if (dr["IdNipple"].ToString().Equals(id.ToString()))
                    {
                        pos = ind; break;
                    }
                    ind += 1;
                }
            }

            return pos;
        }

        private bool SearchTransInTournee(int id)
        {
            bool trouve = false;

            foreach (int i in ListIdTournee)
            {
                if (i.Equals(id))
                {
                    trouve = true;
                    break;
                }
            }
            return trouve;
        }

        private bool SearchCompInMachList(int numOrdreMach, int numOrdreComp)
        {
            bool trouve = false;

            foreach (DataTourneeMach m in listMach)
            {
                if (m.NumOrdreMach.ToString().Equals(numOrdreMach.ToString()))
                {
                    foreach (DataTourneeComp c in m.ListDataTourneeComp)
                    {
                        if (c.NumOrdreComp.ToString().Equals(numOrdreComp.ToString()))
                        {
                            trouve = true;
                            break;
                        }
                    }
                }
            }
            return trouve;
        }

        private bool SearchMachInList(int numOrdre)
        {
            bool trouve = false;

            foreach (DataTourneeMach m in listMach)
            {
                if (m.NumOrdreMach.ToString().Equals(numOrdre.ToString()))
                {trouve = true; break;}
            }

            return trouve;
        }

        private int SearchNumOrdreMach(int id)
        {
            int value = -1;
            foreach (KeyValuePair<int, int> kvp in listNumOrdreMach)
            {
                if (kvp.Key.ToString().Equals(id.ToString()))
                { value = kvp.Value; break; }
            }

            return value;
        }

        private int SearchNumOrdreMachTournee(int id)
        {
            int value = -1;
            foreach (KeyValuePair<int, int> kvp in listNumOrdreMachTournee)
            {
                if (kvp.Key.ToString().Equals(id.ToString()))
                { value = kvp.Value; break; }
            }

            return value;
        }

        private int SearchNumOrdreComp(int id)
        {
            int value = -1;
            foreach (KeyValuePair<int, int> kvp in listNumOrdreComp)
            {
                if (kvp.Key.ToString().Equals(id.ToString()))
                { value = kvp.Value; break; }
            }

            return value;
        }

        private int SearchNumOrdreCompTournee(int id)
        {
            int value = -1;
            foreach (KeyValuePair<int, int> kvp in listNumOrdreCompTournee)
            {
                if (kvp.Key.ToString().Equals(id.ToString()))
                { value = kvp.Value; break; }
            }

            return value;
        }

        private int SearchNumOrdreNipple(int id)
        {
            int value = -1;
            foreach (KeyValuePair<int, int> kvp in listNumOrderNipple) 
            {
                if (kvp.Key.ToString().Equals(id.ToString()))
                { value = kvp.Value; break; }
            }

            return value;
        }

        private int SearchNumOrdreNippleTournee(int id)
        {
            int value = -1;
            foreach (KeyValuePair<int, int> kvp in listNumOrderNippleTournee)
            {
                if (kvp.Key.ToString().Equals(id.ToString()))
                { value = kvp.Value; break; }
            }

            return value;
        }

        private int CountMachInGrid()
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            List<int> listIdMach = new List<int>();

            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                {
                    taComp.FillBy1(dtComp, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                    if (!listIdMach.Contains(dtComp[0].MachineryID))
                        listIdMach.Add(dtComp[0].MachineryID);
                }
            }
            return listIdMach.Count;
        }

        private int CountCheckedRows()
        {
            int nbr = 0;
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                { nbr += 1; }
            }
            return nbr;
        }

        private void CompleteTab(byte[] tab)
        {
            for (int i = 0; i < tab.Length; i++)
            {
                tab[i] = 0xFF;
            }
        }

        

        private Boolean FindMyDevice()
        {
            Boolean deviceFound;
            String devicePathName = "";
            //Boolean lastDevice;
            Boolean success;

            try
            {
                if (!(myDeviceDetected))
                {

                    //  Convert the device interface GUID String to a GUID object: 

                    System.Guid winUsbDemoGuid =
                        new System.Guid(WINUSB_DEMO_GUID_STRING);

                    // Fill an array with the device path names of all attached devices with matching GUIDs.

                    deviceFound = myDeviceManagement.FindDeviceFromGuid
                        (winUsbDemoGuid,
                        ref devicePathName);

                    if (deviceFound == true)
                    {
                        success = myWinUsbDevice.GetDeviceHandle(devicePathName);

                        if (success)
                        {

                            myDeviceDetected = true;

                            myDevicePathName = devicePathName;
                        }
                        else
                        {
                            // There was a problem in retrieving the information.

                            myDeviceDetected = false;
                            myWinUsbDevice.CloseDeviceHandle();
                        }
                    }

                    if (myDeviceDetected)
                    {

                        // The device was detected.
                        // Register to receive notifications if the device is removed or attached.

                        success = myDeviceManagement.RegisterForDeviceNotifications
                            (myDevicePathName,
                            frmMy.Handle,
                            winUsbDemoGuid,
                            ref deviceNotificationHandle);

                        if (success)
                        {
                            myWinUsbDevice.InitializeDevice();

                            //Commented out due to unreliable response from WinUsb_QueryDeviceInformation.                            
                            //DisplayDeviceSpeed(); 
                        }
                    }
                }

                return myDeviceDetected;

            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void Startup()
        {
            try
            {
                myWinUsbDevice = new WinUsbDevice();
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }
        
        #region convertion
        public byte[] ConvertStrToByteAdr(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            //int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }

        private int CalculNewAdr(byte[] tab)
        {
            int i = 4096;
            bool flag = false;
            while (flag.Equals(false))
            {
                if (tab.Length < i)
                    flag = true;
                else
                    i = i + 4096;
            }
            return i;
        }
        public string AddHexAdr(string adr, int nbr)
        {
            //Ajoute 1 pour le nombre de machine
            int tmp = HexToDec(adr);
            tmp = tmp + nbr;
            return DecToHex(tmp);
        }

        // Hexadecimal to Decimal
        public static int HexToDec(string hexValue)
        {
            return Int32.Parse(hexValue, System.Globalization.NumberStyles.HexNumber);
        }

        // Decimal to Hexadecimal
        public static string DecToHex(int decValue)
        {
            return string.Format("{0:x}", decValue);
        }

        private int GetNbrPaquet(byte[] tab)
        {
            int nbr = tab.Length / 64;
            if ((nbr * 64) < tab.Length)
                nbr += 1;

            return nbr;
        }
        public List<byte> AddString(List<byte> _listByte, string KeyString, int nbrOctets)
        {
            _listByte.Add(Convert.ToByte(KeyString.Length));
            Encoding iso = Encoding.GetEncoding("ISO-8859-15");
            Encoding utf8 = Encoding.UTF8;
            byte[] ub = utf8.GetBytes(KeyString);
            byte[] tmp = Encoding.Convert(utf8, iso, ub);
            //byte[] tmp = System.Text.Encoding.ASCII.GetBytes(KeyString);
            int i = 0;
            for (i = 0; i < tmp.Length; i++)
            {
                _listByte.Add(tmp[i]);
            }
            for (int j = i; j < nbrOctets - 1; j++)
            {
                _listByte.Add(0xFF);
            }
            return _listByte;
        }

        private byte[] ConvertToISOString(string str)
        {
            Encoding iso = Encoding.GetEncoding("ISO-8859-15");
            Encoding utf8 = Encoding.UTF8;
            byte[] ub = utf8.GetBytes(str);
            byte[] tmp = Encoding.Convert(utf8, iso, ub);

            return tmp;
        }

        public byte[] ConvertIntToByteTab4(string _str)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_str);
            byte[] b = new byte[4];
            b[0] = (byte)(inVal >> 24);
            b[1] = (byte)(inVal >> 16);
            b[2] = (byte)(inVal >> 8);
            b[3] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertIntToByteTab3(string _str)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_str);
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertIntToByteTab2(string _str)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_str);
            byte[] b = new byte[2];
            b[0] = (byte)(inVal >> 8);
            b[1] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertStrToByte1(string _adr)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[1];
            b[0] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertStrToByteNbr2(string _adr)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[2];
            b[0] = (byte)(inVal >> 8);
            b[1] = (byte)(inVal);

            return b;
        }
        public byte[] ConvertStrToByte4(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            //int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[4];
            b[0] = (byte)(inVal >> 24);
            b[1] = (byte)(inVal >> 16);
            b[2] = (byte)(inVal >> 8);
            b[3] = (byte)(inVal);

            return b;
        }
        #endregion

        private void TransfertData_Shown(object sender, EventArgs e)
        {
            try
            {
                ListPlanif.SelectedIndex = 0; MessageBox.Show("ok");
            }
            catch (Exception ex) { ex.ToString();  }
        }

        //private void cbbModule_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
        //        MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();

        //        BTransfert.Enabled = false;
        //        if (!cbbModule.Text.Equals(RM.GetString("SelectMod")))
        //        {
        //            taModule.SelectFromID(dtModule, Convert.ToInt32(cbbModule.SelectedValue.ToString()));
        //            if (dtModule.Count > 0)
        //            {
        //                if (!dtModule[0].NumSerie.Equals(""))
        //                    BTransfert.Enabled = true;
        //                else
        //                    MessageBox.Show(RM.GetString("ModNotSerialNum"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //            else
        //                MessageBox.Show(RM.GetString("ModNotDispo"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //    catch (Exception ex) { }
        //}

        private void RefreshGridTransponder()
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLubrifiant = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLubrifiant = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            taLubrifiant.Fill(dtLubrifiant);
            taGroup.Fill(dtGroup);
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                //Recherche composants
                string tmp = dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].Value.ToString();
                foreach (DataRow dr in dtComponent)
                {
                    if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                    {
                        Nom = dr["ComponentName"].ToString();
                    }
                }
                dataGridViewTransponder["ColCompName", i].Value = Nom.ToString();

                //Rechercher lubrifiant
                tmp = dataGridViewTransponder["lubricantsIDDataGridViewTextBoxColumn", i].Value.ToString();
                foreach (DataRow dr in dtLubrifiant)
                {
                    if (dr["LubricantID"].ToString().Equals(tmp.ToString()))
                        Nom = dr["LubricantName"].ToString();
                }
                dataGridViewTransponder["ColLubName", i].Value = Nom.ToString();

                //Rechercher groupe
                tmp = dataGridViewTransponder["roadsIDDataGridViewTextBoxColumn", i].Value.ToString();
                foreach (DataRow dr in dtGroup)
                {
                    if (dr["NumGroupTransponder"].ToString().Equals(tmp.ToString()))
                        Nom = dr["Nom"].ToString();
                }
                dataGridViewTransponder["ColGroupName", i].Value = Nom.ToString();

                //Recherche Nom machine
                tmp = dataGridViewTransponder["componentIDDataGridViewTextBoxColumn", i].Value.ToString();
                taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                foreach (DataRow dr in dtComponent2)
                {
                    tmp2 = dr["MachineryID"].ToString();
                }
                taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                foreach (DataRow dr in dtMachine)
                {
                    dataGridViewTransponder["ColMachineName", i].Value = dr["MachineName"].ToString();
                }
                
            }
        }
        /*
        private void ExecWaitBar()
        {
            this.BeginInvoke(new ExecB(ExecBar));
        }

        private delegate void ExecB();

        private void ExecBar()
        {
            bool flag = false;
            grbWait.Visible = true;
            this.Cursor = Cursors.WaitCursor;
            this.Refresh();
            while (flag.Equals(false))
            {
                progressBar1.PerformStep();
                progressBar1.Refresh();
                Thread.Sleep(100);
                if (progressBar1.Value.Equals(progressBar1.Maximum))
                { progressBar1.Value = 0; flag = true; }
            }
        }

         * */
        private void bActiverConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                dataGridViewTransponder["ColSelection", i].Value = true;
            }
            CalculateNippleSum();
        }

        private void bDesactiveConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                dataGridViewTransponder["ColSelection", i].Value = false;
            }
            CalculateNippleSum();
        }

        private void mcDatePlanif_DateSelected(object sender, DateRangeEventArgs e)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();

            dataGridViewTransponder.Visible = false;
            bDesactiveConfig.Visible = false;
            bActiverConfig.Visible = false;
            LListe.Visible = false;
            lComment.Visible = false;
            txtComment.Visible = false;
            ListPlanif.Items.Clear();
            DateTime d = Convert.ToDateTime(e.Start.ToShortDateString());
            taPlanning.SelectByDate(dtPlanning,d.ToShortDateString());
            foreach (DataRow dr in dtPlanning)
            {
                ListPlanif.Items.Add(dr["PlanningID"].ToString() + "-" + dr["SchedulesName"].ToString());
            }
            if (ListPlanif.Items.Count.Equals(0))
            {
                dataGridViewTransponder.DataSource = null;
                txtTotQty.Text = "0";
                txtTotNipple.Text = "0";
            }
        }

        private void AddBoldDateToMC()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();


            taPlanning.Fill(dtPlanning);
            foreach (DataRow dr in dtPlanning)
            {
                mcDatePlanif.AddBoldedDate(Convert.ToDateTime(dr["PlannedDate"].ToString()));
            }
            mcDatePlanif.SetDate(DateTime.Now.AddMonths(1));
            mcDatePlanif.SetDate(DateTime.Now);
        }

        private void TransfertData_Enter(object sender, EventArgs e)
        {
            if (ListPlanif.Items.Count > 0)
            {
                //try
                //{
                //    string[] split = ListPlanif.SelectedItem.ToString().Split('-');

                //    RefreshData(Convert.ToInt32(split[0].ToString()));
                //    CalculateCategorie();
                //    SortGrid();
                //    SetFalseToSelection();
                //    SelectRows();
                //    CalculateNippleSum();
                //    RefreshGridTransponder();
                //    CheckColorInGrid();
                //}
                //catch (Exception ex) { }
            }
        }

        private void bEnregistrerRapport_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter taManuHist = new Project_Mint.MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter();
            MINTDataSetTableAdapters.ReportViewTableAdapter taReport = new Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter();
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taErr=new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtErr=new MINTDataSet.ERROR_MSGDataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
            

            taConfig.Fill(dtConfig);
            if (LListe.Visible.Equals(true))
            {
                if (CheckIsDataChecked().Equals(true))
                {
                    string listEff = "";
                    string listNonEff = "";
                    string action = "", raison = "", NomLub = "", EtatLigne = "";
                    taReport.DeleteAll();
                    int cpt = 0;
                    for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                    {
                        if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                        {
                            try
                            {
                                taHist.SelectByIdNippleOrderByDate(dtHist, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[4].Value.ToString()));
                                NomLub = dataGridViewTransponder.Rows[i].Cells[10].Value.ToString();
                                EtatLigne = dataGridViewTransponder.Rows[i].Cells[26].Value.ToString();
                                cpt += 1;
                                taErr.SelectByID(dtErr, dtHist[0].IdError);
                                raison = dtErr[0].ErrorMsg.ToString();
                                action = dtHist[0].CommentError.ToString();

                            }
                            catch (Exception ex) { ex.ToString();  raison = ""; action = ""; }
                            taReport.Insert(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[4].Value.ToString()), dataGridViewTransponder.Rows[i].Cells[1].Value.ToString(), dataGridViewTransponder.Rows[i].Cells[2].Value.ToString(), dataGridViewTransponder.Rows[i].Cells[3].Value.ToString(),
                                raison, action, Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[12].Value.ToString()), Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[20].Value.ToString()), dataGridViewTransponder.Rows[i].Cells[10].Value.ToString(),
                                dataGridViewTransponder.Rows[i].Cells[26].Value.ToString(), dataGridViewTransponder.Rows[i].Cells[18].Value.ToString());
                            listEff += dataGridViewTransponder.Rows[i].Cells[4].Value.ToString() + ";";
                        }
                        else
                            listNonEff += dataGridViewTransponder.Rows[i].Cells[4].Value.ToString() + ";";

                    }
                    string[] split = ListPlanif.SelectedItem.ToString().Split('-');
                    if (CheckManuReport(split[1].ToString() + "_" + DateTime.Now.ToShortDateString()).Equals(true))
                    {
                        DialogResult result = MessageBox.Show(RM.GetString("MsgReportExist"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result.Equals(DialogResult.Yes))
                        {
                            taManuHist.DeleteFromReportRef(split[1].ToString() + "_" + DateTime.Now.ToShortDateString());
                            taManuHist.Insert(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), "", "", DateTime.Now, listEff);
                            taConfig.Fill(dtConfig);
                            ReportingView rep = new ReportingView(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), split[1].ToString(), cbbListeGraisseur.Text.ToString(), dtConfig[0].MsgDefault.ToString(), cpt, NomLub, txtTotQty.Text + " " + lUnity.Text, EtatLigne,dtConfig[0].GreaseUnity.ToString());
                            rep.Show();
                        }
                    }
                    else
                    {
                        taManuHist.Insert(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), "", "", DateTime.Now, listEff);
                        taConfig.Fill(dtConfig);
                        ReportingView rep = new ReportingView(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), split[1].ToString(), cbbListeGraisseur.Text.ToString(), dtConfig[0].MsgDefault.ToString(), cpt, NomLub, txtTotQty.Text + " " + lUnity.Text, EtatLigne, dtConfig[0].GreaseUnity.ToString());
                        rep.Show();
                    }
                }
                else
                {
                    MessageBox.Show(RM.GetString("ErrorNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }else
                MessageBox.Show(RM.GetString("ErrNoReport"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool CheckManuReport(string refReport)
        {
            MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter taManuHist = new Project_Mint.MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter();
            MINTDataSet.REPORT_MANU_HISTORYDataTable dtManuHist=new MINTDataSet.REPORT_MANU_HISTORYDataTable();

            taManuHist.SelectByRef(dtManuHist, refReport);

            if (dtManuHist.Count > 0)
                return true;
            else
                return false;
        }
        
        
        private void CreateExcelReport()
        {
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;
            int ligne = 0;
            //int ligneFix = 0;
            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taErr=new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtErr=new MINTDataSet.ERROR_MSGDataTable();
            taConfig.Fill(dtConfig);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

            #region header

            xlWorkSheet.Cells[1, 1] = "RAPPORT : " + ListPlanif.SelectedItem.ToString();
            xlWorkSheet.Cells[2, 1] = "NOM GRAISSEUR : " + cbbListeGraisseur.Text.ToString();
            xlWorkSheet.Cells[3, 1] = "DATE DE TRANSFERT : " + DateTime.Now.ToShortDateString();
            xlWorkSheet.Cells[4, 1] = "DATE DE GRAISSAGE: ";
            xlWorkSheet.Cells[5, 1] = "MESSAGE DE SECURITE : " + dtConfig[0].MsgDefault.ToString();
            #endregion

            #region Liste rapport
            xlWorkSheet.Cells[11, 1] = "REALISE (OUI/NON)";
            xlWorkSheet.Cells[11, 2] = "LIGNE/SECTION";
            xlWorkSheet.Cells[11, 3] = "MACHINE/EQUIPEMENT";
            xlWorkSheet.Cells[11, 4] = "COMPOSANT/GRAISSEUR";
            xlWorkSheet.Cells[11, 5] = "RAISON";
            xlWorkSheet.Cells[11, 6] = "ACTION CORRECTIVE";
            xlWorkSheet.Cells[11, 7] = "QTY DE GRAISSE (" + dtConfig[0].GreaseUnity.ToString()+")";
            xlWorkSheet.Cells[11, 8] = "PRESSION (bar)";
            xlWorkSheet.Cells[11, 9] = "NOM LUBRIFIANT";
            xlWorkSheet.Cells[11, 10] = "ETAT LIGNE/SECTION";
            xlWorkSheet.Cells[11, 11] = "COMMENTAIRE";
            xlWorkSheet.Cells[11, 12] = "ID GRAISSEUR (NE PAS TOUCHER)";

            chartRange = xlWorkSheet.get_Range("a11", "l11");
            chartRange.Font.Bold = true;
            chartRange.EntireColumn.AutoFit();

            ligne = 12;
            for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
            {
                if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                {
                    xlWorkSheet.Cells[ligne, 2] = dataGridViewTransponder.Rows[i].Cells[1].Value.ToString();
                    xlWorkSheet.Cells[ligne, 3] = dataGridViewTransponder.Rows[i].Cells[2].Value.ToString();
                    xlWorkSheet.Cells[ligne, 4] = dataGridViewTransponder.Rows[i].Cells[3].Value.ToString();
                    try
                    {
                        taHist.SelectByIdNippleOrderByDate(dtHist, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[4].Value.ToString()));
                        taErr.SelectByID(dtErr, dtHist[0].IdError);
                        xlWorkSheet.Cells[ligne, 5] = dtErr[0].ErrorMsg.ToString();
                        xlWorkSheet.Cells[ligne, 6] = dtHist[0].CommentError.ToString();
                    }
                    catch (Exception ex)
                    {
                        ex.ToString();
                        xlWorkSheet.Cells[ligne, 5] = "";
                        xlWorkSheet.Cells[ligne, 6] = "";
                    }
                    xlWorkSheet.Cells[ligne, 7] = dataGridViewTransponder.Rows[i].Cells[12].Value.ToString();
                    xlWorkSheet.Cells[ligne, 8] = dataGridViewTransponder.Rows[i].Cells[20].Value.ToString();
                    xlWorkSheet.Cells[ligne, 9] = dataGridViewTransponder.Rows[i].Cells[10].Value.ToString();
                    xlWorkSheet.Cells[ligne, 10] = dataGridViewTransponder.Rows[i].Cells[26].Value.ToString();
                    xlWorkSheet.Cells[ligne, 11] = dataGridViewTransponder.Rows[i].Cells[18].Value.ToString();
                    xlWorkSheet.Cells[ligne, 12] = dataGridViewTransponder.Rows[i].Cells[4].Value.ToString();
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
                MessageBox.Show("Save complete...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter taManuHist = new Project_Mint.MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter();
            MINTDataSetTableAdapters.ReportViewTableAdapter taReport = new Project_Mint.MINTDataSetTableAdapters.ReportViewTableAdapter();
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taErr = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtErr = new MINTDataSet.ERROR_MSGDataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();


            if (LListe.Visible.Equals(true))
            {
                if (CheckIsDataChecked().Equals(true))
                {
                    string listEff = "";
                    string listNonEff = "";
                    string action = "", raison = "", NomLub = "", EtatLigne = "";
                    taReport.DeleteAll();
                    int cpt = 0;
                    for (int i = 0; i < dataGridViewTransponder.Rows.Count; i++)
                    {
                        if (dataGridViewTransponder.Rows[i].Cells[0].Value.Equals(true))
                        {
                            try
                            {
                                taHist.SelectByIdNippleOrderByDate(dtHist, Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[4].Value.ToString()));
                                NomLub = dataGridViewTransponder.Rows[i].Cells[10].Value.ToString();
                                EtatLigne = dataGridViewTransponder.Rows[i].Cells[26].Value.ToString();
                                cpt += 1;
                                taErr.SelectByID(dtErr, dtHist[0].IdError);
                                raison = dtErr[0].ErrorMsg.ToString();
                                action = dtHist[0].CommentError.ToString();

                            }
                            catch (Exception ex) { ex.ToString(); raison = ""; action = ""; }
                            taReport.Insert(Convert.ToInt32(dataGridViewTransponder.Rows[i].Cells[4].Value.ToString()), dataGridViewTransponder.Rows[i].Cells[1].Value.ToString(), dataGridViewTransponder.Rows[i].Cells[2].Value.ToString(), dataGridViewTransponder.Rows[i].Cells[3].Value.ToString(),
                                raison, action, Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[12].Value.ToString()), Convert.ToDouble(dataGridViewTransponder.Rows[i].Cells[20].Value.ToString()), dataGridViewTransponder.Rows[i].Cells[10].Value.ToString(),
                                dataGridViewTransponder.Rows[i].Cells[26].Value.ToString(), dataGridViewTransponder.Rows[i].Cells[18].Value.ToString());
                            listEff += dataGridViewTransponder.Rows[i].Cells[4].Value.ToString() + ";";
                        }
                        else
                            listNonEff += dataGridViewTransponder.Rows[i].Cells[4].Value.ToString() + ";";

                    }
                    string[] split = ListPlanif.SelectedItem.ToString().Split('-');
                    //if (CheckManuReport(split[1].ToString() + "_" + DateTime.Now.ToShortDateString()).Equals(true))
                    //{
                    //    DialogResult result = MessageBox.Show(RM.GetString("MsgReportExist"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    //    if (result.Equals(DialogResult.Yes))
                    //    {
                    //        taManuHist.DeleteFromReportRef(split[1].ToString() + "_" + DateTime.Now.ToShortDateString());
                    //        taManuHist.Insert(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), "", "", DateTime.Now, listEff);
                    //        taConfig.Fill(dtConfig);
                    //        ReportingViewAction rep = new ReportingViewAction(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), split[1].ToString(), cbbListeGraisseur.Text.ToString(), dtConfig[0].MsgDefault.ToString(), cpt, NomLub, txtTotQty.Text + " " + lUnity.Text, EtatLigne);
                    //        rep.Show();
                    //    }
                    //}
                    //else
                    //{
                    if (CheckManuReport(split[1].ToString() + "_" + DateTime.Now.ToShortDateString()).Equals(true))
                    {
                        taManuHist.DeleteFromReportRef(split[1].ToString() + "_" + DateTime.Now.ToShortDateString());
                    }
                    taManuHist.Insert(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), "", "", DateTime.Now, listEff);
                    taConfig.Fill(dtConfig);
                    ReportingViewAction rep = new ReportingViewAction(split[1].ToString() + "_" + DateTime.Now.ToShortDateString(), split[1].ToString(), cbbListeGraisseur.Text.ToString(), dtConfig[0].MsgDefault.ToString(), cpt, NomLub, txtTotQty.Text + " " + lUnity.Text, EtatLigne,dtConfig[0].GreaseUnity.ToString());
                    rep.Show();
                    // }
                }
                else
                {
                    MessageBox.Show(RM.GetString("ErrorNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }else
                MessageBox.Show(RM.GetString("ErrNoReport"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    }
}
