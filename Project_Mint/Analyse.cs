using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZedGraph;
using System.Collections;
using System.Globalization;

namespace Project_Mint
{
    public partial class Analyse : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public Analyse()
        {
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            RM = new System.Resources.ResourceManager("Project_Mint.Analyse", typeof(Analyse).Assembly);
            AfficherTexte();
            tabControl1.Enabled = false;
            LoadMachinery();
        }

        public void LoadMachinery()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            
            ListBoxTmp.Items.Clear();
            listBoxMachinery.Items.Clear();
            taMach.Fill(dtMach);
            foreach (DataRow dr in dtMach)
            {
                listBoxMachinery.Items.Add(dr["MachineName"].ToString());
                ListBoxTmp.Items.Add(dr["MachineID"].ToString());
            }
        }

        public void AfficherTexte()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            taConfig.Fill(dtConfig);
            this.Text = RM.GetString("LTitle");
            this.LListe.Text = RM.GetString("LListe");
            this.LDateDu.Text = RM.GetString("LDateDu");
            this.LDateAu.Text = RM.GetString("LDateAu");
            this.bSearch.Text = RM.GetString("bSearch");
            this.bMoreDetails.Text = RM.GetString("bMoreDetails");
            this.tabPageQuantite.Text = RM.GetString("tabPageQuantite");
            this.tabPagePression.Text = RM.GetString("tabPagePression");
            this.tabAnomalie.Text = RM.GetString("tabAnomalie");
            this.bMinusDetail.Text = RM.GetString("bMinusDetail");

            this.bVisuPDM.Text = RM.GetString("bVisuPDM");

            dataGridViewDetails.Columns["ColComp"].HeaderText = RM.GetString("ColComponentName");
            dataGridViewDetails.Columns["ColNipple"].HeaderText = RM.GetString("ColNippleName");
            dataGridViewDetails.Columns["ColMachName"].HeaderText = RM.GetString("ColMachName");
            dataGridViewDetails.Columns["ColQtyInj"].HeaderText = RM.GetString("ColQtyInj");
            dataGridViewDetails.Columns["ColPressRef"].HeaderText = RM.GetString("RefPression");
            dataGridViewDetails.Columns["ColQtyFuite"].HeaderText = RM.GetString("ColFuite");
            dataGridViewDetails.Columns["ColQtyBouch"].HeaderText = RM.GetString("ColBouchon");
            dataGridViewDetails.Columns["ColQtyRef"].HeaderText = RM.GetString("ColQtyRef");
            dataGridViewDetails.Columns["ColTolGraisse"].HeaderText = RM.GetString("ColTolGraisse");
            dataGridViewDetails.Columns["ColPressMes"].HeaderText = RM.GetString("ColPressMes");
            dataGridViewDetails.Columns["ColTolPression"].HeaderText = RM.GetString("ColTolPression");
            dataGridViewDetails.Columns["ColLubDate"].HeaderText = RM.GetString("ColLubDate");
            dataGridViewDetails.Columns["ColDurreGraiss"].HeaderText = RM.GetString("ColDurreGraiss");
            dataGridViewDetails.Columns["ColPlannedDate"].HeaderText = RM.GetString("ColPlannedDate");
            dataGridViewDetails.Columns["ColFrequence"].HeaderText = RM.GetString("ColFrequence");
            dataGridViewDetails.Columns["ColAnomalie"].HeaderText = RM.GetString("ColAnomalie");
            dataGridViewDetails.Columns["ColIdError"].HeaderText = RM.GetString("ColIdError");
            dataGridViewDetails.Columns["ColRemarque"].HeaderText = RM.GetString("ColRemarque");
            dataGridViewDetails.Columns["ColLubName"].HeaderText = RM.GetString("ColLubName");

            dataGridViewDetails.Columns["ColQtyInj"].HeaderText = dataGridViewDetails.Columns["ColQtyInj"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewDetails.Columns["ColQtyRef"].HeaderText = dataGridViewDetails.Columns["ColQtyRef"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewDetails.Columns["ColTolGraisse"].HeaderText = dataGridViewDetails.Columns["ColTolGraisse"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewDetails.Columns["ColPressMes"].HeaderText = dataGridViewDetails.Columns["ColPressMes"].HeaderText + " (bars)";
            dataGridViewDetails.Columns["ColPressRef"].HeaderText = dataGridViewDetails.Columns["ColPressRef"].HeaderText + " (bars)";
            dataGridViewDetails.Columns["ColTolPression"].HeaderText = dataGridViewDetails.Columns["ColTolPression"].HeaderText + " (bars)";

            dataGridViewDetails.Columns["ColQtyFuite"].HeaderText = dataGridViewDetails.Columns["ColQtyFuite"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewDetails.Columns["ColTolPression"].HeaderText = dataGridViewDetails.Columns["ColQtyBouch"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewDetails.Columns["ColDurreGraiss"].HeaderText = dataGridViewDetails.Columns["ColDurreGraiss"].HeaderText + " (hh:mm:ss)";

        }

        public PointPairList list;
        private void Analyse_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            list = new PointPairList();
        }

        public BindingList<string[]> Tabstr ;
        DataTable table = new DataTable();

        private void CreateDataTable()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            taConfig.Fill(dtConfig);
            DataColumn myDataColumn;
            table = new DataTable();
            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.String");
            myDataColumn.ColumnName = "ColIdNipple";            
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.String");
            myDataColumn.ColumnName = RM.GetString("ColMachineName");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.String");
            myDataColumn.ColumnName = RM.GetString("ColComponentName");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.String");
            myDataColumn.ColumnName = RM.GetString("ColNippleName");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColFuite") + " (" + dtConfig[0].GreaseUnity + ")";
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColBouchon") + " (" + dtConfig[0].GreaseUnity + ")";
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColHorsTournee");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColGraisseIncomp");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColAbscTag");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColPeuGraisse");
            table.Columns.Add(myDataColumn);

            myDataColumn = new DataColumn();
            myDataColumn.DataType = Type.GetType("System.Int32");
            myDataColumn.ColumnName = RM.GetString("ColTropGraisse");
            table.Columns.Add(myDataColumn);

            //myDataColumn = new DataColumn();
            //myDataColumn.DataType = Type.GetType("System.Int32");
            //myDataColumn.ColumnName = RM.GetString("ColIncompListeTournee");
            //table.Columns.Add(myDataColumn);

            //myDataColumn = new DataColumn();
            //myDataColumn.DataType = Type.GetType("System.Int32");
            //myDataColumn.ColumnName = RM.GetString("ColVideRFID");           
            //table.Columns.Add(myDataColumn);            
        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            try
            {
                CreateDataTable();
                tabControl1.Enabled = true;
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
                MINTDataSet.HISTORYDataTable dtHistTmp = new MINTDataSet.HISTORYDataTable();

                dtHist.Rows.Clear();
                for (int x = 0; x <= listBoxMachinery.Items.Count - 1; x++)
                {
                    if (listBoxMachinery.GetItemChecked(x).Equals(true))
                    {
                        taHist.SelectByDateIdMach(dtHistTmp, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(ListBoxTmp.Items[x].ToString()));
                        foreach (DataRow dr in dtHistTmp)
                        {
                            dtHist.ImportRow(dr);
                        }
                    }
                }

                dataGridViewHist.DataSource = null;
                bool found = false;
                Tabstr = new BindingList<string[]>();
                if (dtHist.Count.Equals(0))
                    MessageBox.Show(RM.GetString("MsgNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                foreach (DataRow dr in dtHist)
                {
                    try
                    {
                        taMach.FillBy2(dtMach, Convert.ToInt32(dr["IdMach"].ToString()));
                        taComp.FillBy(dtComp, Convert.ToInt32(dr["IdComp"].ToString()));
                        taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(dr["IdNipple"].ToString()));
                        TimeSpan t = TimeSpan.FromSeconds(Convert.ToDouble(dr["DureeGraissage"].ToString()));

                        string[] rowHistory = new string[] { dr["IdNipple"].ToString(), dtMach[0].MachineName, dtComp[0].ComponentName, dtTrans[0].TransponderName, Convert.ToDecimal(dr["QtyFuite"].ToString()) > 0 ? "1" : "0", Convert.ToDecimal(dr["QtyBouchon"].ToString()) > 0 ? "1" : "0", dr["Remarque"].ToString().Contains("GRAISSAGE HORS TOURNEE") ? "1" : "0", dr["Remarque"].ToString().Contains("GRAISSE INCOMP.") ? "1" : "0", dr["Remarque"].ToString().Contains("ABSENCE DE TAG") ? "1" : "0", dr["Remarque"].ToString().Contains("PEU GRAISSÉ") ? "1" : "0", dr["Remarque"].ToString().Contains("TROP GRAISSÉ") ? "1" : "0" };

                        string[] rowDetails = new string[] { dtMach[0].MachineName, dtComp[0].ComponentName, dtTrans[0].TransponderName, dr["QtyInjected"].ToString(), dr["QtyRef"].ToString(), dr["TolGraisse"].ToString(), dr["PressMeasured"].ToString(), dr["PressRef"].ToString(), dr["TolPression"].ToString(), dr["QtyFuite"].ToString(), dr["QtyBouchon"].ToString(), dr["LubrifiantDate"].ToString(), string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds), dr["PlannedDate"].ToString(), dr["Frequence"].ToString(), dr["Anomalie"].ToString(), dr["CommentError"].ToString(), dr["Remarque"].ToString(), dr["LubricatorName"].ToString(), dr["RFID"].ToString(), dr["Type"].ToString(), dr["IdError"].ToString(), dr["StatutMach"].ToString(), dr["IdComp"].ToString(), dr["IdLub"].ToString(), dr["IdReport"].ToString(), dr["NbrConnect"].ToString(), dr["NomGraisseur"].ToString(), dr["IdHistory"].ToString(), dr["IdMach"].ToString(), dr["IdNipple"].ToString() };

                        Tabstr.Add(rowDetails);
                        for (int i = 0; i < table.Rows.Count; i++)
                        {
                            if (table.Rows[i][0].ToString().Equals(dr["IdNipple"].ToString()))
                            {
                                found = true;
                                table.Rows[i][4] = Convert.ToInt32(table.Rows[i][4].ToString()) + Convert.ToInt32(rowHistory[4].ToString());
                                table.Rows[i][5] = Convert.ToInt32(table.Rows[i][5].ToString()) + Convert.ToInt32(rowHistory[5].ToString());
                                table.Rows[i][6] = Convert.ToInt32(table.Rows[i][6].ToString()) + Convert.ToInt32(rowHistory[6].ToString());
                                table.Rows[i][7] = Convert.ToInt32(table.Rows[i][7].ToString()) + Convert.ToInt32(rowHistory[7].ToString());
                                table.Rows[i][8] = Convert.ToInt32(table.Rows[i][8].ToString()) + Convert.ToInt32(rowHistory[8].ToString());
                                table.Rows[i][9] = Convert.ToInt32(table.Rows[i][9].ToString()) + Convert.ToInt32(rowHistory[9].ToString());
                                table.Rows[i][10] = Convert.ToInt32(table.Rows[i][10].ToString()) + Convert.ToInt32(rowHistory[10].ToString());
                                //table.Rows[i][11] = Convert.ToInt32(table.Rows[i][11].ToString()) + Convert.ToInt32(rowHistory[11].ToString());
                                //table.Rows[i][12] = Convert.ToInt32(table.Rows[i][12].ToString()) + Convert.ToInt32(rowHistory[12].ToString());
                            }
                        }
                        if (found.Equals(false))
                            table.Rows.Add(rowHistory);//dataGridViewHistory.Rows.Add(rowHistory);
                        found = false;
                        dataGridViewDetails.Rows.Add(rowDetails);
                    }
                    catch (Exception ex) { ex.ToString(); }
                }
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                taConfig.Fill(dtConfig);
                table.DefaultView.Sort = RM.GetString("ColFuite") + " (" + dtConfig[0].GreaseUnity + ")" + " DESC," + RM.GetString("ColBouchon") + " (" + dtConfig[0].GreaseUnity + ")" + " DESC," +
                    RM.GetString("ColHorsTournee") + " DESC, " + RM.GetString("ColGraisseIncomp") + " DESC," +
                    RM.GetString("ColAbscTag") + " DESC," + RM.GetString("ColPeuGraisse") + " DESC," +
                    RM.GetString("ColTropGraisse") + " DESC";// +RM.GetString("ColIncompListeTournee") + " DESC," + RM.GetString("ColVideRFID") + " DESC";
                                        
                int indTmp = -1;
                //Recherche des row sans anomalie
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    if (Convert.ToInt32(table.Rows[i][4].ToString()).Equals(0) && Convert.ToInt32(table.Rows[i][5].ToString()).Equals(0) && Convert.ToInt32(table.Rows[i][6].ToString()).Equals(0) && Convert.ToInt32(table.Rows[i][7].ToString()).Equals(0) &&
                        Convert.ToInt32(table.Rows[i][8].ToString()).Equals(0) && Convert.ToInt32(table.Rows[i][9].ToString()).Equals(0) && Convert.ToInt32(table.Rows[i][10].ToString()).Equals(0))
                    { indTmp =Convert.ToInt32(table.Rows[i][0].ToString()); i = table.Rows.Count + 1; }
                }
               // string[] rowTmp2 = new string[] { "", "", "", "", "", "", "", "", "", "", "", "", "" };

                //if (!indTmp.Equals(-1))
                //{
                //    DataRow row,row2;
                //    row = table.NewRow();
                //    row2 = table.NewRow();
                //    table.Rows.InsertAt(row, indTmp - 1);
                //    table.Rows.InsertAt(row2, 0);
                //}
                dataGridViewHist.DataSource = table;
                dataGridViewHist.Columns[0].Visible = false;
                if (dataGridViewHist.Rows.Count > 0)
                {
                    dataGridViewHist.Rows[0].DefaultCellStyle.BackColor = Color.Red;
                    for (int i = 0; i < dataGridViewHist.Rows.Count; i++)
                    {
                        if(dataGridViewHist[0,i].Value.ToString().Equals(indTmp.ToString()))
                            dataGridViewHist.Rows[i].DefaultCellStyle.BackColor = Color.Green;
                    }
                    
                }
                this.dataGridViewDetails.Sort(this.dataGridViewDetails.Columns["ColIdNippleDetail"],ListSortDirection.Ascending);
                

            }
            catch (Exception ex) { ex.ToString(); }
        }

        public void LoadGraphQuantite()
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                taConfig.Fill(dtConfig);
                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(dataGridViewHist[0, dataGridViewHist.SelectedRows[0].Index].Value.ToString()));
                GraphPane myPane = GraphQuantite.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();

                // Set the GraphPane title
                // Set the titles and axis labels
                myPane.Title.Text = "";
                myPane.XAxis.Title.Text = RM.GetString("Date");
                myPane.YAxis.Title.Text = RM.GetString("QtyGraisse")+"(" + dtConfig[0].GreaseUnity.ToString() +")";
                myPane.XAxis.Type = AxisType.Date;
                myPane.XAxis.Scale.MinorUnit = DateUnit.Day;
                myPane.XAxis.Scale.MajorUnit = DateUnit.Day;
                myPane.XAxis.Scale.Format = "dd-MM-yyyy";


                myPane.Title.FontSpec.IsItalic = true;
                myPane.Title.FontSpec.Size = 24f;
                myPane.Title.FontSpec.Family = "Times New Roman";
                int cpt = 0;
                decimal valMax = 0;
                PointPairList listTolGrMax=new PointPairList();
                PointPairList listTolGrMin=new PointPairList();
                PointPairList listTolGrNom = new PointPairList();
                if (dtHist.Count > 0)
                {
                    list.Clear();
                    //DateTime nd = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                    DateTime nd = Convert.ToDateTime(dtDebut.Value.Date);
                    myPane.XAxis.Scale.Min = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    double lastref=0,lasttol=0;
                    if (dtHist.Count > 0)
                    {
                        listTolGrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].QtyRef.ToString()) + Convert.ToDouble(dtHist[0].TolGraisse.ToString()));
                        listTolGrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].QtyRef.ToString()) - Convert.ToDouble(dtHist[0].TolGraisse.ToString()));
                        listTolGrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].QtyRef.ToString()));
                    }
                    foreach (DataRow dr in dtHist)
                    {
                        if (valMax < Convert.ToDecimal(dr["QtyRef"].ToString()) + Convert.ToDecimal(dr["TolGraisse"].ToString()))
                            valMax = Convert.ToDecimal(dr["QtyRef"].ToString()) + Convert.ToDecimal(dr["TolGraisse"].ToString()) + 5;
                        if (valMax < Convert.ToDecimal(dr["QtyInjected"].ToString()))
                            valMax = Convert.ToDecimal(dr["QtyInjected"].ToString()) + 10;
                        nd = Convert.ToDateTime(dr["LubrifiantDate"].ToString());
                        list.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyInjected"].ToString()));
                        listTolGrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()) + Convert.ToDouble(dr["TolGraisse"].ToString()));
                        listTolGrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()) - Convert.ToDouble(dr["TolGraisse"].ToString()));
                        listTolGrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()));
                        cpt += 1;
                        lastref= Convert.ToDouble(dr["QtyRef"].ToString());
                        lasttol = Convert.ToDouble(dr["TolGraisse"].ToString());
                    }
                    if (lastref > 0)
                    {
                        nd = Convert.ToDateTime(dtFin.Value.Date);
                        listTolGrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref + lasttol);
                        listTolGrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref - lasttol);
                        listTolGrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref);
                        myPane.XAxis.Scale.Max = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    }
                }
                else
                    MessageBox.Show(RM.GetString("MsgNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                myPane.YAxis.Scale.Max = (double)valMax + 5;
                //myPane.YAxis.Cross = 0.0;


                LineItem myLine = myPane.AddCurve(RM.GetString("QtyGraisseInj"), list, Color.Blue, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMax"), listTolGrMax, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMin"), listTolGrMin, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("QtyGraisseNom"), listTolGrNom, Color.Green, SymbolType.Circle);
                //myLine.Line.IsSmooth = true;
                //myLine.Line.SmoothTension = 0.1F;
                // Calculate the Axis Scale Ranges
                GraphQuantite.AxisChange();
                GraphQuantite.Refresh();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        public void LoadGraphPress()
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();


                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(dataGridViewHist[0, dataGridViewHist.SelectedRows[0].Index].Value.ToString()));
                GraphPane myPane = GraphPression.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();

                // Set the GraphPane title
                // Set the titles and axis labels
                myPane.Title.Text = "";
                myPane.XAxis.Title.Text = RM.GetString("Date");
                myPane.YAxis.Title.Text = RM.GetString("Pression");
                myPane.XAxis.Type = AxisType.Date;
                myPane.XAxis.Scale.MinorUnit = DateUnit.Day;
                myPane.XAxis.Scale.MajorUnit = DateUnit.Day;
                myPane.XAxis.Scale.Format = "dd-MM-yyyy";


                myPane.Title.FontSpec.IsItalic = true;
                myPane.Title.FontSpec.Size = 24f;
                myPane.Title.FontSpec.Family = "Times New Roman";
                int cpt = 0;
                decimal valMax = 0;
                PointPairList listTolPrMax = new PointPairList();
                PointPairList listTolPrMin = new PointPairList();
                PointPairList listTolPrNom = new PointPairList();
                if (dtHist.Count > 0)
                {
                    list.Clear();
                    //DateTime nd = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                    DateTime nd = Convert.ToDateTime(dtDebut.Value.Date);
                    myPane.XAxis.Scale.Min = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                   double lastref = 0, lasttol = 0;
                    if (dtHist.Count > 0)
                    {
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].PressRef.ToString()) + Convert.ToDouble(dtHist[0].TolPression.ToString()));
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].PressRef.ToString()) - Convert.ToDouble(dtHist[0].TolPression.ToString()));
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].PressRef.ToString()));                        
                    }
                    foreach (DataRow dr in dtHist)
                    {
                        if (valMax < Convert.ToDecimal(dr["PressRef"].ToString()) + Convert.ToDecimal(dr["TolPression"].ToString()))
                            valMax = Convert.ToDecimal(dr["PressRef"].ToString()) + Convert.ToDecimal(dr["TolPression"].ToString())+5;
                        if (valMax < Convert.ToDecimal(dr["PressMeasured"].ToString()))
                            valMax = Convert.ToDecimal(dr["PressMeasured"].ToString()) + 10;
                        nd = Convert.ToDateTime(dr["LubrifiantDate"].ToString());
                        list.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressMeasured"].ToString()));
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()) + Convert.ToDouble(dr["TolPression"].ToString()));
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()) - Convert.ToDouble(dr["TolPression"].ToString()));
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()));
                        cpt += 1;
                        lastref = Convert.ToDouble(dr["PressRef"].ToString());
                        lasttol = Convert.ToDouble(dr["TolPression"].ToString());
                    }
                    if (lastref > 0)
                    {
                        nd = Convert.ToDateTime(dtFin.Value.Date);
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref + lasttol);
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref - lasttol);
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref);
                        myPane.XAxis.Scale.Max = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    }
                }
                else
                    MessageBox.Show(RM.GetString("MsgNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                myPane.YAxis.Scale.Max = (double)valMax + 5;
                //myPane.YAxis.Cross = 0.0;


                LineItem myLine = myPane.AddCurve(RM.GetString("Pression"), list, Color.Blue, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMax"), listTolPrMax, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMin"), listTolPrMin, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("RefPression"), listTolPrNom, Color.Green, SymbolType.Circle);
                //myLine.Line.IsSmooth = true;
                //myLine.Line.SmoothTension = 0.1F;
                // Calculate the Axis Scale Ranges
                GraphPression.AxisChange();
                GraphPression.Refresh();
            }
            catch (Exception ex) 
            {
                ex.ToString();
            }
        }


        public void LoadGraphAnomalies()
        {
            try
            {
                GraphPane myPane = GraphAnomalies.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();
                // Set the GraphPane title
                myPane.Title.Text = RM.GetString("DetailsAnomalies") ;

                // Fill the pane background with a color gradient
                myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));
                // No fill for the chart background
                myPane.Chart.Fill.Type = FillType.None;

                // Set the legend to an arbitrary location
                myPane.Legend.Position = LegendPos.Float;
                myPane.Legend.Location = new Location(0.95f, 0.15f, CoordType.PaneFraction,
                               AlignH.Right, AlignV.Top);
                myPane.Legend.FontSpec.Size = 10f;
                myPane.Legend.IsHStack = false;

                if (Convert.ToInt32(dataGridViewHist[4, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[4, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Violet, Color.White, 45f, 0, "Fuite : " + dataGridViewHist[4, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[5, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[5, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Tan, Color.White, 45f, 0, "Bouchon : " + dataGridViewHist[5, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[6, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[6, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Blue, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graissage hors tournée : ", "Lubrificação fora de rota: ") + dataGridViewHist[6, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[7, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[7, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Beige, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graisse incompatible/Graissage hors tournée : ", "Graxa incompatível/Lubrificação fora de rota: ") + dataGridViewHist[7, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[8, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[8, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Brown, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graissage d'un tag séléctionné dans la liste hors tournée : ", "Lubrificação de uma tag da lista fora de rota: ") + dataGridViewHist[8, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[9, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[9, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Cyan, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graisse incompatible/Graissage d'un tag séléctionné dans la liste hors tournée : ", "Graxa incompatível/Lubrificação de uma tag da lista fora de rota: ") + dataGridViewHist[9, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[10, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[10, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.DarkGreen, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graissage d'un tag séléctionné dans la liste dans la tournée : ", "Lubrificação de uma tag da lista na rota: ") + dataGridViewHist[10, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[11, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[11, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Gold, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graisse incompatible/Graissage d'un tag séléctionné dans la liste dans la tournée : ", "Graxa incompatível/Lubrificação de uma tag da lista na rota: ") + dataGridViewHist[11, dataGridViewHist.SelectedRows[0].Index].Value.ToString());
                if (Convert.ToInt32(dataGridViewHist[12, dataGridViewHist.SelectedRows[0].Index].Value.ToString()) > 0)
                    myPane.AddPieSlice(Convert.ToInt32(dataGridViewHist[12, dataGridViewHist.SelectedRows[0].Index].Value.ToString()), Color.Yellow, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graissage dans le vide/Pas RFID installé : ", "Lubrificação no vazio/Ausência de RFID: ") + dataGridViewHist[12, dataGridViewHist.SelectedRows[0].Index].Value.ToString());

                // Calculate the Axis Scale Ranges
                GraphAnomalies.AxisChange();
                GraphAnomalies.Refresh();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void bMoreDetails_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridViewDetails.Rows.Count; i++)
                {
                    dataGridViewDetails.Rows[i].Selected = false;
                }
                
                for (int i = 0; i < dataGridViewDetails.Rows.Count; i++)
                {
                    if (dataGridViewHist[0, dataGridViewHist.SelectedRows[0].Index].Value.ToString().Equals(dataGridViewDetails["ColIdNippleDetail", i].Value.ToString()))
                    {
                        dataGridViewDetails.Rows[i].Selected = true;
                        dataGridViewDetails.FirstDisplayedScrollingRowIndex = i;
                        dataGridViewDetails.Refresh();
                    }
                }
                dataGridViewDetails.Visible = true;
            }
            catch (Exception ex) {
                ex.ToString(); 
                MessageBox.Show(RM.GetString("ErrorSelect"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGraphQuantite();
            LoadGraphPress();
            LoadGraphAnomalies();
        }

        private void bActiverConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listBoxMachinery.Items.Count; i++)
            {
                listBoxMachinery.SetItemChecked(i, true);
            }
        }

        private void bDesactiveConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listBoxMachinery.Items.Count; i++)
            {
                listBoxMachinery.SetItemChecked(i, false);
            }
        }

        private void bMinusDetail_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridViewDetails.Rows.Count; i++)
            {
                dataGridViewDetails.Rows[i].Selected = false;
            }
            dataGridViewDetails.Visible = false;
        }

        private void dataGridViewHist_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dataGridViewDetails.Visible = false;
            LoadGraphQuantite();
            LoadGraphPress();
            LoadGraphAnomalies();
        }

        private void bVisuPDM_Click(object sender, EventArgs e)
        {
            PDM_Visu fenPDM = new PDM_Visu();
            fenPDM.Show();
        }

        private void Analyse_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportAnalyse");
        }

        private void GraphQuantite_ZoomEvent(ZedGraphControl sender, ZoomState oldState, ZoomState newState)
        {
            LoadGraphQuantite_Bis();
        }

        public void LoadGraphQuantite_Bis()
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                taConfig.Fill(dtConfig);
                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(dataGridViewHist[0, dataGridViewHist.SelectedRows[0].Index].Value.ToString()));
                GraphPane myPane = GraphQuantite.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();

                // Set the GraphPane title
                // Set the titles and axis labels
                //myPane.Title.Text = "";
                //myPane.XAxis.Title.Text = "Date";
                //myPane.YAxis.Title.Text = "Quantité de graisse (" + dtConfig[0].GreaseUnity.ToString() + ")";
                //myPane.XAxis.Type = AxisType.Date;
                //myPane.XAxis.Scale.MinorUnit = DateUnit.Day;
                //myPane.XAxis.Scale.MajorUnit = DateUnit.Day;
                //myPane.XAxis.Scale.Format = "dd-MM-yyyy";


                //myPane.Title.FontSpec.IsItalic = true;
                //myPane.Title.FontSpec.Size = 24f;
                //myPane.Title.FontSpec.Family = "Times New Roman";
                int cpt = 0;
                decimal valMax = 0;
                PointPairList listTolGrMax = new PointPairList();
                PointPairList listTolGrMin = new PointPairList();
                PointPairList listTolGrNom = new PointPairList();
                if (dtHist.Count > 0)
                {
                    list.Clear();
                    DateTime nd = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                    //myPane.XAxis.Scale.Min = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day - 1);
                    double lastref = 0, lasttol = 0;
                    foreach (DataRow dr in dtHist)
                    {
                        if (valMax < Convert.ToDecimal(dr["QtyRef"].ToString()) + Convert.ToDecimal(dr["TolGraisse"].ToString()))
                            valMax = Convert.ToDecimal(dr["QtyRef"].ToString()) + Convert.ToDecimal(dr["TolGraisse"].ToString()) + 5;
                        nd = Convert.ToDateTime(dr["LubrifiantDate"].ToString());
                        list.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyInjected"].ToString()));
                        listTolGrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()) + Convert.ToDouble(dr["TolGraisse"].ToString()));
                        listTolGrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()) - Convert.ToDouble(dr["TolGraisse"].ToString()));
                        listTolGrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()));
                        cpt += 1;
                        lastref = Convert.ToDouble(dr["QtyRef"].ToString());
                        lasttol = Convert.ToDouble(dr["TolGraisse"].ToString());
                    }
                    if (lastref > 0)
                    {
                        listTolGrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month + 1, nd.Date.Day), lastref + lasttol);
                        listTolGrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month + 1, nd.Date.Day), lastref - lasttol);
                        listTolGrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month + 1, nd.Date.Day), lastref);
                    }
                }
                else
                    MessageBox.Show(RM.GetString("MsgNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                //myPane.YAxis.Scale.Max = (double)valMax + 5;
                //myPane.YAxis.Cross = 0.0;


                LineItem myLine = myPane.AddCurve(RM.GetString("QtyGraisseInj"), list, Color.Blue, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMax"), listTolGrMax, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMin"), listTolGrMin, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("QtyGraisseNom"), listTolGrNom, Color.Green, SymbolType.Circle);
                //myLine.Line.IsSmooth = true;
                //myLine.Line.SmoothTension = 0.1F;
                // Calculate the Axis Scale Ranges
                GraphQuantite.AxisChange();
                GraphQuantite.Refresh();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        public void LoadGraphPress_Bis()
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();


                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(dataGridViewHist[0, dataGridViewHist.SelectedRows[0].Index].Value.ToString()));
                GraphPane myPane = GraphPression.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();

                // Set the GraphPane title
                // Set the titles and axis labels
                //myPane.Title.Text = "";
                //myPane.XAxis.Title.Text = "Date";
                //myPane.YAxis.Title.Text = "Pression (bar)";
                //myPane.XAxis.Type = AxisType.Date;
                //myPane.XAxis.Scale.MinorUnit = DateUnit.Day;
                //myPane.XAxis.Scale.MajorUnit = DateUnit.Day;
                //myPane.XAxis.Scale.Format = "dd-MM-yyyy";


                //myPane.Title.FontSpec.IsItalic = true;
                //myPane.Title.FontSpec.Size = 24f;
                //myPane.Title.FontSpec.Family = "Times New Roman";
                int cpt = 0;
                decimal valMax = 0;
                PointPairList listTolPrMax = new PointPairList();
                PointPairList listTolPrMin = new PointPairList();
                PointPairList listTolPrNom = new PointPairList();
                if (dtHist.Count > 0)
                {
                    list.Clear();
                    DateTime nd = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                    //myPane.XAxis.Scale.Min = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    double lastref = 0, lasttol = 0;
                    foreach (DataRow dr in dtHist)
                    {
                        if (valMax < Convert.ToDecimal(dr["PressRef"].ToString()) + Convert.ToDecimal(dr["TolPression"].ToString()))
                            valMax = Convert.ToDecimal(dr["PressRef"].ToString()) + Convert.ToDecimal(dr["TolPression"].ToString()) + 5;
                        nd = Convert.ToDateTime(dr["LubrifiantDate"].ToString());
                        list.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressMeasured"].ToString()));
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()) + Convert.ToDouble(dr["TolPression"].ToString()));
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()) - Convert.ToDouble(dr["TolPression"].ToString()));
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()));
                        cpt += 1;
                        lastref = Convert.ToDouble(dr["PressRef"].ToString());
                        lasttol = Convert.ToDouble(dr["TolPression"].ToString());
                    }
                    if (lastref > 0)
                    {
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month + 1, nd.Date.Day), lastref + lasttol);
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month + 1, nd.Date.Day), lastref - lasttol);
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month + 1, nd.Date.Day), lastref);
                    }
                }
                else
                    MessageBox.Show(RM.GetString("MsgNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                //myPane.YAxis.Scale.Max = (double)valMax + 1;
                //myPane.YAxis.Cross = 0.0;


                LineItem myLine = myPane.AddCurve(RM.GetString("Pression"), list, Color.Blue, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMax"), listTolPrMax, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMin"), listTolPrMin, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("RefPression"), listTolPrNom, Color.Green, SymbolType.Circle);
                //myLine.Line.IsSmooth = true;
                //myLine.Line.SmoothTension = 0.1F;
                // Calculate the Axis Scale Ranges
                GraphPression.AxisChange();
                GraphPression.Refresh();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void GraphPression_ZoomEvent(ZedGraphControl sender, ZoomState oldState, ZoomState newState)
        {
            LoadGraphPress_Bis();
        }

        private void dataGridViewDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

