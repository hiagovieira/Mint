using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
namespace Project_Mint
{
    public partial class DataReadExcel : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        public string _refReport;

        public DataReadExcel(FenPrincipal _fen,string RefReport)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.DataReadExcel", typeof(DataReadExcel).Assembly); 
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            Fen = _fen;
            AfficherTexte();
            _refReport = RefReport;
            try
            {
                importInfoReport(RefReport);
                //ImportInfosExcel(PathExcelFile);
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("MsgErrorRead"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
            LoadCbbErrMsg();
        }

        private void importInfoReport(string refReport)
        {
            MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter taManuReport = new Project_Mint.MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter();
            MINTDataSet.REPORT_MANU_HISTORYDataTable dtReportManu = new MINTDataSet.REPORT_MANU_HISTORYDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();

            taManuReport.SelectByRef(dtReportManu, refReport);
            if (dtReportManu.Count > 0)
            {
                string[] split = null;
                string[] row = null;
                split = dtReportManu[0].ListIdEff.ToString().Split(';');
                foreach (string str in split)
                {
                    if (!str.Equals(""))
                    {
                        try
                        {
                            taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(str));
                            taComp.FillBy1(dtComp, dtTrans[0].ComponentID);
                            taMach.FillBy2(dtMach, dtComp[0].MachineryID);
                            row = new string[] { dtTrans[0].TransponderID.ToString(), dtTrans[0].TransponderName, dtComp[0].ComponentName, dtMach[0].MachineName };
                            dataGridViewTagReconnu.Rows.Add(row);
                        }
                        catch (Exception ex) { ex.ToString(); }
                    }
                }

                split = dtReportManu[0].ListIdNonEff.ToString().Split(';');
                foreach (string str in split)
                {
                    if (!str.Equals(""))
                    {
                        try
                        {
                            taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(str));
                            taComp.FillBy1(dtComp, dtTrans[0].ComponentID);
                            taMach.FillBy2(dtMach, dtComp[0].MachineryID);
                            row = new string[] { dtTrans[0].TransponderID.ToString(), dtTrans[0].TransponderName, dtComp[0].ComponentName, dtMach[0].MachineName };
                            dataGridViewOublier.Rows.Add(row);
                        }
                        catch (Exception ex) { ex.ToString(); }
                    }
                }
                txtTotalEff.Text = dataGridViewTagReconnu.Rows.Count.ToString();
                txtTotOublie.Text = dataGridViewOublier.Rows.Count.ToString();
                LTotEffOublie.Text = "/" + (dataGridViewTagReconnu.Rows.Count + dataGridViewOublier.Rows.Count).ToString();
            }
            else
            {
                MessageBox.Show( RM.GetString("MsgErrorRefReport"));
            }
        }

        private void LoadCbbErrMsg()
        {
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

            taMsg.Fill(dtMsg);
            cbbErrCodeOublie.Items.Clear();
            cbbErrCodeOublie.Items.Add(Project_Mint.Data.UiTranslation.Text("Veuillez sélectionner une raison", "Selecione uma razão"));
            foreach (DataRow dr in dtMsg)
            {
                cbbErrCodeOublie.Items.Add(dr["ErrorMsg"].ToString());
            }
            cbbErrCodeOublie.SelectedIndex = 0;
            findWidthForDropDown(cbbErrCodeOublie);
        }

        private void findWidthForDropDown(ComboBox comboBox)
        {
            bool isDatabound = comboBox.DataSource != null && comboBox.DisplayMember != null && comboBox.DisplayMember != "";
            int widestWidth = comboBox.DropDownWidth;
            string valueToMeasure;
            int currentWidth;

            using (Graphics g = comboBox.CreateGraphics())
            {
                for (int i = 0; i < comboBox.Items.Count; i++)
                {
                    if (isDatabound)
                        valueToMeasure = (string)((DataRowView)comboBox.Items[i])[comboBox.DisplayMember];
                    else
                        valueToMeasure = (string)comboBox.Items[i];

                    currentWidth = (int)g.MeasureString(valueToMeasure, comboBox.Font).Width;
                    if (currentWidth > widestWidth) { widestWidth = currentWidth; }
                }
            }

            comboBox.DropDownWidth = widestWidth + 50;
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.bValid.Text = RM.GetString("bValid");
        }

        public void ImportInfosExcel(string path)
        {
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taErr = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtErr = new MINTDataSet.ERROR_MSGDataTable();
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Sheets sheets = null;
            Excel.Worksheet newSheet = null;
            Array myvalues;
            string[] row = null; string[] row2 = null;
            try
            {
                FileInfo file = new FileInfo(path);
                if (file.Exists)
                {
                    // 28/02/2017 DSO : System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
                    excelApp = new Excel.Application();
                    workbook = excelApp.Workbooks.Open(path, 0, false, 5, "", "",
                                                        false, XlPlatform.xlWindows, "",
                                                        true, false, 0, true, false, false);

                    newSheet = (Excel.Worksheet)workbook.ActiveSheet;
                    int cpt=1, cpt2 = 1;
                    for (int i = 11; i < newSheet.Rows.Count; i++)
                    {
                        Excel.Range range = newSheet.get_Range("A" + i.ToString(), "L" + i.ToString());
                        myvalues = (System.Array)range.Cells.Value2;
                        string[] strArray = ConvertToStringArray(myvalues);

                        if(strArray[0].ToString().Equals("OUI"))
                        {
                            row = new string[] { cpt.ToString(), strArray[1].ToString(), strArray[2].ToString(), strArray[3].ToString(), strArray[11].ToString() };
                            dataGridViewTagReconnu.Rows.Add(row);
                            cpt += 1;
                        }
                        else if (strArray[0].ToString().Equals("NON"))
                        {
                            taErr.SelectByMsg(dtErr, strArray[4].ToString());
                            row2 = new string[] { cpt2.ToString(), strArray[1].ToString(), strArray[2].ToString(), strArray[3].ToString(), dtErr[0].IdError.ToString(), strArray[5].ToString() };
                            dataGridViewOublier.Rows.Add(row2);
                            cpt2 += 1;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        string[] ConvertToStringArray(System.Array values)
        {

            // create a new string array
            string[] theArray = new string[values.Length];

            // loop through the 2-D System.Array and populate the 1-D String Array
            for (int i = 1; i <= values.Length; i++)
            {
                if (values.GetValue(1, i) == null)
                    theArray[i - 1] = "";
                else
                    theArray[i - 1] = (string)values.GetValue(1, i).ToString();
            }

            return theArray;
        }

        private void dataGridViewOublier_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                if (dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value.Equals(""))
                {
                    cbbErrCodeOublie.SelectedIndex = 0; txtAction2.Text = "";
                }
                else
                {
                    taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value));
                    cbbErrCodeOublie.Text = dtMsg[0].ErrorMsg.ToString();
                    txtAction2.Text = dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value.ToString();
                }
            }
            catch (Exception ex) { ex.ToString(); cbbErrCodeOublie.SelectedIndex = 0; txtAction2.Text = ""; }
        }

        private void bValid_Click(object sender, EventArgs e)
        {
            SaveHistoryInDB();
            MessageBox.Show( RM.GetString("SaveComplete"));
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                taMsg.SelectByMsg(dtMsg, cbbErrCodeOublie.Text);
                dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value = dtMsg[0].IdError;
                dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value = txtAction2.Text;
                MessageBox.Show(RM.GetString("SaveComplete"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ex.ToString();
                //    dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value = "";
                //dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value = "";
            }
        }

        private bool SaveHistoryInDB()
        {
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHistSendData = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHistSendData = new MINTDataSet.HISTORY_SEND_DATADataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHistReport = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter taHistLub = new Project_Mint.MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter();
            MINTDataSet.HISTORY_LUBRICATORDataTable dtHistLub = new MINTDataSet.HISTORY_LUBRICATORDataTable();

            bool found = false;
            int idReport = 0;
            try
            {
                idReport = (int)taHist.SelectMAXIdReport() + 1;
            }
            catch (Exception ex) { ex.ToString(); idReport = 0; }
            try
            {           
                try
                {
                    //Save RFID Reconnu ;type=0
                    foreach (DataGridViewRow row in dataGridViewTagReconnu.Rows)
                    {
                        found = true;
                        taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(row.Cells[row.Cells["ColTagID"].ColumnIndex].Value.ToString()));
                        taComp.FillBy(dtComp, dtTrans[0].ComponentID);
                        taHist.Insert(dtTrans[0].RFID, DateTime.Now, 0, 0, 0, 0, 0, dtTrans[0].TransponderID, 0, -1, "None", DateTime.Now, dtTrans[0].MachineStatus.ToString(), Convert.ToInt32(dtTrans[0].ComponentID), Convert.ToInt32(dtTrans[0].LubricantsID), idReport, 0, Convert.ToInt32(dtTrans[0].GreaseTolerance), Convert.ToInt32(dtTrans[0].PressureTolerance), "", "", GetFrequence(dtTrans[0].Interval, dtTrans[0].IntervalUnit.ToString()), "", 0,0, "", Convert.ToInt32(dtComp[0].MachineryID), "INCONNU", "");
                        //if (Convert.ToDouble(row.Cells[row.Cells["ColQty"].ColumnIndex].Value.ToString()) > 0)
                        //{
                        //    DateTime d = new DateTime();
                        //    try
                        //    {
                        //        d = DateTime.Now; //d = Convert.ToDateTime(LSynchrodate.Text).AddSeconds(Convert.ToInt32(row.Cells[row.Cells["ColTime"].ColumnIndex].Value.ToString()));
                        //    }
                        //    catch (Exception ex) { d = DateTime.Now; }
                        //    taTrans.UpdateLastDateFromID(DateTime.Now.Date.ToString(), dtTrans[0].TransponderID);
                        //}
                    }
                }
                catch (Exception ex) { MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Reconnu: ", "Reconhecidos: ") + ex.ToString()); }

                try
                {
                    //Save tag oublié ;type=3
                    foreach (DataGridViewRow row in dataGridViewOublier.Rows)
                    {
                        found = true;
                        taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(row.Cells[row.Cells["ColTagIdOublie"].ColumnIndex].Value.ToString()));
                        taComp.FillBy(dtComp, dtTrans[0].ComponentID);
                        int errNum = -1; string err = "";
                        try{
                            err=row.Cells[row.Cells["ColErrMsg"].ColumnIndex].Value.ToString();
                            
                            if( row.Cells[row.Cells["ColErrOublie"].ColumnIndex].Value.ToString().Equals(""))
                            { errNum=-1;}
                            else
                            {errNum= Convert.ToInt32(row.Cells[row.Cells["ColErrOublie"].ColumnIndex].Value.ToString());}
                        }
                        catch(Exception ex){ ex.ToString(); errNum=-1;err="";}
                        taHist.Insert(dtTrans[0].RFID, DateTime.Now, 3, 0, 0, Convert.ToDouble(dtTrans[0].GreaseQuantity), Convert.ToDouble(dtTrans[0].RefPressure), Convert.ToInt32(row.Cells[row.Cells["ColTagIdOublie"].ColumnIndex].Value.ToString()), 0, errNum, err, DateTime.Now, dtTrans[0].MachineStatus.ToString(), dtTrans[0].ComponentID, dtTrans[0].LubricantsID, idReport, 0, dtTrans[0].GreaseTolerance, Convert.ToDouble(dtTrans[0].PressureTolerance), "", "", GetFrequence(dtTrans[0].Interval, dtTrans[0].IntervalUnit.ToString()), "", 0, 0, "", dtComp[0].MachineryID, "INCONNU", "");
                    }
                }
                catch (Exception ex) { ex.ToString(); MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Oublie: ", "Não realizados: ") + ex.ToString()); }
                //Effacer l historique dans send data
                if (found.Equals(true))
                {
                    taHistReport.Insert(DateTime.Now, idReport, dataGridViewOublier.Rows.Count + dataGridViewTagReconnu.Rows.Count, _refReport+"(manuel)", "");
                    
                }
                else
                    MessageBox.Show(RM.GetString("NoDataReport"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return true;
            }
            catch (Exception ex) { ex.ToString();  return false; }

        }

        private int GetFrequence(int interval, string intervalUnit)
        {
            float nbrTot = 0;
            int tmp = 0;

            switch (intervalUnit)
            {
                case "Semaine(s)":
                    nbrTot = 7 / interval;
                    break;
                case "Jour(s)":
                    nbrTot = interval;
                    break;
                case "Mois":
                    nbrTot = 30 / interval;
                    break;
                case "Année(s)":
                    nbrTot = 365 / interval;
                    break;
                default: break;
            }

            tmp = Convert.ToInt32(nbrTot);
            if ((nbrTot - tmp) >= 0.5)
                tmp += 1;

            return tmp;
        }
    }
}
