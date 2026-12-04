using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AcceleratedIdeas;
using System.Threading;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;
using Project_Mint.Data;

namespace Project_Mint
{

    public partial class Calendar : Form
    {
        #region data
        private FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        int PointARealiser;

        public int PointARealiser1
        {
            get { return PointARealiser; }
            set { PointARealiser = value; }
        }

        private decimal qtyGraisse;

        public decimal QtyGraisse
        {
            get { return qtyGraisse; }
            set { qtyGraisse = value; }
        }

        private int dureeGraiss;

        public int DureeGraiss
        {
            get { return dureeGraiss; }
            set { dureeGraiss = value; }
        }
        public Dictionary<int, List<int>> ListPlanif = new Dictionary<int, List<int>>();
        public Dictionary<string, DateTime> ListIdExec = new Dictionary<string, DateTime>();
        public Dictionary<string, DateTime> ListIdExec2 = new Dictionary<string, DateTime>();
        public Dictionary<string, DateTime> ListIdExecGraph = new Dictionary<string, DateTime>();
        public Dictionary<string, DateTime> ListIdExec2Graph = new Dictionary<string, DateTime>();
        public DateTime LastDate;
        public List<DateTime> xvals;
        public List<int> yvals;
        public List<DateTime> xvalsTemps;
        public List<int> yvalsTemps;
        public List<DetailsGraphe> tabDetailGraph;
        public int TempsGraissage;
        public int cpt;
        public string[] tabPlanif;
        public int max;
        public int maxTemps;
        public int NbrRetard;
        public int NbrPlanifie;
        public int NbrRealise;
        public int NbrNonRealise;
        public decimal QtyConsomme;
        public decimal QtyAConsomme;
        public bool first;
        public bool firstGraph;
        public DateTime dateFirstPlanif;
        public DateTime CurrentDate;
        public decimal qtyTot ;
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");
        #endregion

        public Calendar(FenPrincipal _fen)
        {
            DateTime start = DateTime.Now;
            RM = new System.Resources.ResourceManager("Project_Mint.Calendar", typeof(Calendar).Assembly);
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            Fen = _fen;
            AfficheTexte();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            taConfig.Fill(dtConfig);
            lUnit.Text = dtConfig[0].GreaseUnity.ToString();
            TimeSpan timeItTook = DateTime.Now - start;
            //MessageBox.Show(timeItTook.TotalSeconds.ToString());
        }

        public void AfficheTexte()
        {
            this.Text = RM.GetString("lTitle");
            this.lList.Text = RM.GetString("lList");
            this.groupBox1.Text = RM.GetString("groupBox1");
            this.LNbr.Text = RM.GetString("LNbr");
            this.lQty.Text = RM.GetString("lQty");
            this.LTempsApp.Text = RM.GetString("LTempsApp");

            this.LpointRetard.Text = RM.GetString("LpointRetard");
            this.LpointsRealise.Text = RM.GetString("LpointsRealise");
            this.LpointPlanifie.Text = RM.GetString("LpointPlanifie");
            this.LpointNonRealise.Text = RM.GetString("LpointNonRealise");
            this.LtempsGraissage.Text = RM.GetString("LtempsGraissage");
            this.LQtyAconsommer.Text = RM.GetString("LQtyAconsommer");
            this.LQtyConsommee.Text = RM.GetString("LQtyConsommee");
            this.grpDetail.Text = RM.GetString("grpDetail");
            this.LDebut.Text = RM.GetString("LDebut");
            this.Lfin.Text = RM.GetString("Lfin");
            this.bLoadGraph.Text = RM.GetString("bLoadGraph");

            dataGridViewDetailNipple.Columns["ColSchedule"].HeaderText = RM.GetString("ColSchedule");
            dataGridViewDetailNipple.Columns["ColGroup"].HeaderText = RM.GetString("ColGroup");
            dataGridViewDetailNipple.Columns["ColMach"].HeaderText = RM.GetString("ColMach");
            dataGridViewDetailNipple.Columns["ColComp"].HeaderText = RM.GetString("ColComp");
            dataGridViewDetailNipple.Columns["ColNipple"].HeaderText = RM.GetString("ColNipple");

            bAddTimeLine.Text = RM.GetString("LblTempsArret");
            bAddEffDispo.Text = RM.GetString("LblEffectifsDispo");
            Agenda.Text = RM.GetString("lTitle");
            tabPage2.Text = RM.GetString("lGraphique");
            ColNbrHeureEff.HeaderText = RM.GetString("ColNombreHeures");
            ColDateEff.HeaderText = RM.GetString("AxeX");
            ColDatetruncedEff.HeaderText = RM.GetString("AxeX");
            ColDateTrunced.HeaderText = RM.GetString("AxeX");
            ColDatetime.HeaderText=RM.GetString("AxeX");
            ColNbrHeure.HeaderText = RM.GetString("ColNombreHeures");
        }

        private void Calendar_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Calendar");
        }

        private void Calendar_Load(object sender, EventArgs e)
        {
            DateTime start = DateTime.Now;

            //aiCalendar1.Parent = null;
            //SuspendLayout();
            

            // TODO: This line of code loads data into the 'mINTDataSet.TRANSPONDERS' table. You can move, or remove it, as needed.
            this.tRANSPONDERSTableAdapter.Fill(this.mINTDataSet.TRANSPONDERS);
            ListIdExec = new Dictionary<string, DateTime>();
            ListIdExec2 = new Dictionary<string, DateTime>();
            qtyTot = 0;
            LastDate = new DateTime();
            xvals = new List<DateTime>();
            yvals = new List<int>();
            xvalsTemps = new List<DateTime>();
            yvalsTemps = new List<int>();
            tabDetailGraph = new List<DetailsGraphe>();
            first = true;
            firstGraph = true;
            aiCalendar1.SetDisplayDate(DateTime.Now.Year, DateTime.Now.Month);
            CurrentDate = DateTime.Now;
            //aiCalendar1.AdjustToFit();
            //aiCalendar1.Invalidate();
            
            grpDetail.Visible = false;
            DateTimeFormatInfo beDtfi = new CultureInfo("fr-BE", false).DateTimeFormat;
            dtpDebut.Value = Convert.ToDateTime("01/" + DateTime.Now.Date.Month + "/" + DateTime.Now.Date.Year, beDtfi);
            dtpFin.Value = Convert.ToDateTime(DateTime.DaysInMonth(DateTime.Now.Date.Year, DateTime.Now.Month) + "/" + DateTime.Now.Date.Month + "/" + DateTime.Now.Date.Year, beDtfi);
            AddCalendarItems();
            try
            {
                grpDetail.Visible = false;
                firstGraph = true;
                CreateGraph();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            //aiCalendar1.Parent = Agenda;
            //ResumeLayout();

            TimeSpan timeItTook = DateTime.Now - start;
            //MessageBox.Show(timeItTook.TotalSeconds.ToString());
        }

        private void CreateGraphTemps()
        {
            GraphTemps.Series.Clear();
            GraphTemps.ChartAreas.Clear();
            GraphTemps.Legends.Clear();
            var chartArea = new ChartArea();
            chartArea.AxisX.LabelStyle.Format = "dd/MM/yyyy";// "dd/MMM\nhh:mm";
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.LabelStyle.Font = new Font("Consolas", 8);
            chartArea.AxisY.LabelStyle.Font = new Font("Consolas", 8);

            //nombre de fois pour affiche la date
            //TimeSpan Diff = dtpFin.Value.Date - dtpDebut.Value.Date;
            //int tmp = (int)Diff.TotalDays/28;
            //if (tmp <= 1)
            //{
            //    chartArea.AxisX.LabelStyle.Interval = 1;
            //}
            //else if (tmp >= 2 && tmp <= 30)
            //{
            //    chartArea.AxisX.LabelStyle.IntervalType = DateTimeIntervalType.Weeks;
            //    chartArea.AxisX.LabelStyle.Interval = 1;
            //}
            //else
            //{
            //    chartArea.AxisX.LabelStyle.IntervalType = DateTimeIntervalType.Months;
            //    chartArea.AxisX.LabelStyle.Interval = 1;
            //}

            chartArea.AxisX.MajorGrid.Interval = 1;
            chartArea.AxisX.MajorTickMark.Interval = 1;
            
            chartArea.AxisX.Title = RM.GetString("AxeX");
            chartArea.AxisX.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);

            chartArea.AxisY.Title = RM.GetString("AxeY2");
            chartArea.AxisY.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);
            GraphTemps.ChartAreas.Add(chartArea);

            var series = new Series();
            series.Name = RM.GetString("LegendToday");
            series.ChartType = SeriesChartType.Line;
            series.XValueType = ChartValueType.DateTime;
            series.IsValueShownAsLabel = false;
            series.BorderWidth = 5;
            series.BorderDashStyle = ChartDashStyle.Solid;
            series.Color = Color.Red;
            GraphTemps.Series.Add(series);

            series = new Series();
            series.Name = RM.GetString("LegendTimeGrease");
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 10;
            series.ChartType = SeriesChartType.Spline;
            series.XValueType = ChartValueType.DateTime;
            series.IsValueShownAsLabel = true;
            //series.IsXValueIndexed = true;

            GraphTemps.Series.Add(series);
            //GraphMensuel.Legends[0].Enabled = false;

            List<DateTime> xvals2 = new List<DateTime>();
            List<int> yvals2 = new List<int>();
            xvals2.Add(DateTime.Now.Date);
            yvals2.Add(0);
            xvals2.Add(DateTime.Now.Date);
           // yvals2.Add((maxTemps / 3600) + 2);
            // bind the datapoints

            for (int j = 0; j < xvalsTemps.Count; j++)
            {
                decimal tmptemps =Convert.ToDecimal( yvalsTemps[j]) / 3600;
                if (maxTemps < yvalsTemps[j])
                    maxTemps = yvalsTemps[j];
                GraphTemps.Series[RM.GetString("LegendTimeGrease")].Points.AddXY(xvalsTemps[j].ToOADate(), tmptemps);
                GraphTemps.Series[RM.GetString("LegendTimeGrease")].Points[j].Label = decimal.Round(tmptemps, 2, MidpointRounding.AwayFromZero).ToString() + " h";// tmptemps.ToString("#.#") + " h";
                GraphTemps.Series[RM.GetString("LegendTimeGrease")].Points[j].Font = new Font("Times New Roman", 10, FontStyle.Regular);
            }
            yvals2.Add((maxTemps / 3600) + 2);
            GraphTemps.Series[RM.GetString("LegendToday")].Points.DataBindXY(xvals2, yvals2);
            GraphTemps.ChartAreas[0].AxisY.Maximum = (maxTemps / 3600) + 2;

            GraphTemps.Legends.Add(RM.GetString("LegendTimeGrease"));
            GraphTemps.Legends[0].Docking = Docking.Bottom;
            GraphTemps.Legends.Add(RM.GetString("LegendToday"));
            GraphTemps.Legends[1].Docking = Docking.Bottom;

            // draw!
            GraphTemps.Invalidate();
        }

        private void CreateGraph()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();

            max = 0;
            maxTemps = 0;
            cpt = 0;
            NbrRetard = 0;
            NbrPlanifie = 0;
            PointARealiser1 = 0;
            QtyAConsomme = 0;
            QtyConsomme = 0;
            NbrRealise = 0;
            NbrNonRealise = 0;
            TempsGraissage = 0;
            xvals.Clear();
            yvals.Clear();
            xvalsTemps.Clear();
            yvalsTemps.Clear();
            GraphMensuel.Series.Clear();
            GraphMensuel.ChartAreas.Clear();
            GraphMensuel.Legends.Clear();
            var chartArea = new ChartArea();
            chartArea.AxisX.LabelStyle.Format = "dd/MM/yyyy";// "dd/MMM\nhh:mm";
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisX.LabelStyle.Font = new Font("Consolas", 8);
            chartArea.AxisY.LabelStyle.Font = new Font("Consolas", 8);
            //chartArea.AxisX.LabelStyle.Interval = 1;
            chartArea.AxisX.MajorGrid.Interval = 1;
            chartArea.AxisX.MajorTickMark.Interval = 1;

            chartArea.AxisX.Title = RM.GetString("AxeX");
            chartArea.AxisX.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);

            chartArea.AxisY.Title = RM.GetString("AxeY");
            chartArea.AxisY.TitleFont = new Font("Times New Roman", 10, FontStyle.Bold);
            GraphMensuel.ChartAreas.Add(chartArea);

            var series = new Series();
            series.Name = RM.GetString("LegendToday");
            series.ChartType = SeriesChartType.Line;
            series.XValueType = ChartValueType.DateTime;
            series.IsValueShownAsLabel = false;
            series.BorderWidth = 5;
            series.BorderDashStyle = ChartDashStyle.Solid;
            series.Color = Color.Red;
            GraphMensuel.Series.Add(series);

             series = new Series();
             series.Name = RM.GetString("LegendNbrPoints");
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 10;
            series.ChartType = SeriesChartType.Spline;
            series.XValueType = ChartValueType.DateTime;
            series.IsValueShownAsLabel = true;
            //series.IsXValueIndexed = true;

            GraphMensuel.Series.Add(series);
            //GraphMensuel.Legends[0].Enabled = false;

            
            DateTime tmp;
            int nbr=0;
            taPlanning.SelectBetweenDate(dtPlanning, dtpDebut.Value.Year + "/" + dtpDebut.Value.Month + "/" + dtpDebut.Value.Day, dtpFin.Value.Year + "/" + dtpFin.Value.Month + "/" + dtpFin.Value.Day);//, "2000/" + dtpFin.Value.Month + "/" + dtpFin.Value.Day);
            tabPlanif = new string[dtPlanning.Count];
            string type = string.Empty;
            int j = 0; int time;
            foreach (DataRow dr in dtPlanning)
            {
                tmp = Convert.ToDateTime(dr["PlannedDate"].ToString());
                RefreshData(Convert.ToInt32(dr["PlanningID"].ToString()));
                if (tmp >= DateTime.Now.Date && Convert.ToDateTime(dr["PerformedDate"].ToString()) < DateTime.Now.AddYears(-1000))
                { nbr = CalculateCategorieGraph(tmp, Convert.ToInt32(dr["PlanningID"].ToString())); time = 1; }
                else
                { nbr = SearchInfoSchedule(Convert.ToDateTime(dr["PerformedDate"].ToString()), dr["SchedulesName"].ToString()); time = 2; }
                xvals.Add(tmp);
                yvals.Add(nbr);
                if (max < nbr)
                    max = nbr;
                int ind = 0;
                if (xvalsTemps.Contains(tmp))
                {
                    foreach (DateTime dt in xvalsTemps)
                    {
                        if (dt.Equals(tmp))
                            break;
                            ind++;
                    }
                    yvalsTemps[ind] += TempsGraissage;
                }
                else
                {
                    xvalsTemps.Add(tmp);
                    yvalsTemps.Add(TempsGraissage);
                }
                if (maxTemps < TempsGraissage)
                    maxTemps = TempsGraissage;

                if (time.Equals(1))//planif apres ajourd'hui
                    tabDetailGraph.Add(new DetailsGraphe(cpt, dr["SchedulesName"].ToString(), -1, -1, NbrRetard, NbrPlanifie, TempsGraissage, -1, QtyGraisse, tmp));
                else
                {
                    tabDetailGraph.Add(new DetailsGraphe(cpt, dr["SchedulesName"].ToString(), NbrRealise, NbrNonRealise, -1, -1, TempsGraissage, QtyConsomme, -1, tmp));
                }
                cpt++;
                tabPlanif[j] = dr["SchedulesName"].ToString();
                j++;
                TempsGraissage = 0;
                QtyAConsomme = 0;
                QtyConsomme = 0;
            }

            List<DateTime> xvals2=new List<DateTime>();
            List<int> yvals2=new List<int>();
            xvals2.Add(DateTime.Now.Date);
            yvals2.Add(0);
            xvals2.Add(DateTime.Now.Date);
            yvals2.Add(max+10);
            // bind the datapoints
            
            for (j = 0; j < xvals.Count; j++)
            {
                GraphMensuel.Series[RM.GetString("LegendNbrPoints")].Points.AddXY(xvals[j].ToOADate(), yvals[j]);
            }
            GraphMensuel.Series[RM.GetString("LegendToday")].Points.DataBindXY(xvals2, yvals2);
            GraphMensuel.ChartAreas[0].AxisY.Maximum = max + 10;
            //ajoute le nom de la planif dans le label
            //for (int i = 0; i < tabPlanif.Length; i++)
            //{
            //    GraphMensuel.Series[RM.GetString("LegendNbrPoints")].Points[i].Label = tabPlanif[i];
            //    GraphMensuel.Series[RM.GetString("LegendNbrPoints")].Points[i].Font = new Font("Times New Roman", 10, FontStyle.Regular);
            //}

            GraphMensuel.Legends.Add(RM.GetString("LegendNbrPoints"));
            GraphMensuel.Legends[0].Docking = Docking.Bottom;
            GraphMensuel.Legends.Add(RM.GetString("LegendToday"));
            GraphMensuel.Legends[1].Docking = Docking.Bottom;
            // draw!
            GraphMensuel.Invalidate();
            CreateGraphTemps();
        }

        private int SearchTimeGrease(int idNipple)
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();

                taHist.SelectFromIDNipple(dtHist, idNipple);

                return dtHist[0].DureeGraissage;
            }
            catch (Exception ex) {
                ex.ToString();
                return 0; 
            }
        }

        private int SearchInfoSchedule(DateTime performDate,string PlanifName)
        {
            MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHistReport = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            MINTDataSet.HISTORY_REPORTDataTable dtHistReport =new MINTDataSet.HISTORY_REPORTDataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist=new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist=new MINTDataSet.HISTORYDataTable();
            int nbrTotal = 0;
            try
            {
                DateTime tmp = new DateTime(performDate.Year, performDate.Month, performDate.Day, 23, 59, 59);
                taHistReport.SelectReportByDateByName(dtHistReport, performDate, tmp, PlanifName);
                taHist.SelectByIdReport(dtHist, Convert.ToInt32(dtHistReport[0].IdReportHistory));
                foreach (DataRow dr in dtHist)
                {
                    if (dr["Type"].ToString().Equals("1") || dr["Type"].ToString().Equals("0")) //anomalies+tag reconnu
                    {
                        NbrRealise += 1;
                    }
                    if (dr["Type"].ToString().Equals("3"))
                    {
                        NbrNonRealise += 1;
                    }
                    QtyConsomme += Convert.ToDecimal(dr["QtyInjected"].ToString());
                    nbrTotal += 1;
                    TempsGraissage += SearchTimeGrease(Convert.ToInt32(dr["IdNipple"].ToString()));
                }
            }
            catch (Exception ex) { ex.ToString(); NbrRealise = 0; NbrNonRealise = 0; QtyConsomme = 0; nbrTotal = 0; TempsGraissage = 0; }

            return nbrTotal;

        }

        private void AddCalendarItems()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            DateTime aDate = new DateTime(aiCalendar1.CurrentYear, aiCalendar1.CurrentMonth, 1);
            AIDayPanel aDay = aiCalendar1.GetPanel(aDate);

            DateTime tmp=new DateTime(aDate.Year,aDate.Month,DateTime.DaysInMonth(aDate.Year, aDate.Month));
            if (aDate.Ticks < dateFirstPlanif.Ticks && dateFirstPlanif.Ticks < tmp.Ticks)
                first = true;
            PointARealiser1 = 0;
            //taPlanning.SelectAllOrderByType(dtPlanning);
            taPlanning.SelectBetweenDate(dtPlanning, aDate.Year + "/" + aDate.Month + "/" + aDate.Day, aDate.Year + "/" + aDate.Month + "/" + DateTime.DaysInMonth(aDate.Year, aDate.Month).ToString());//, "2000/" + dtpFin.Value.Month + "/" + dtpFin.Value.Day);
            string type = string.Empty;
            ListPlanif.Clear();
            ListIdExec.Clear();
            QtyGraisse = 0;
            DureeGraiss = 0;
            foreach (DataRow dr in dtPlanning)
            {
                CalculateAllPoints(Convert.ToInt32(dr["PlanningID"].ToString()));
            }

            for (int i = 0; i < DateTime.DaysInMonth(aDate.Year, aDate.Month)-1; i++)
            {
                aDay = aiCalendar1.GetPanel(aDate);
                aDay.Title = aDate.Day + "    " + aDate.DayOfWeek;

                if (aDate.Day.Equals(DateTime.Now.Day) && aDate.Month.Equals(DateTime.Now.Month) && aDate.Year.Equals(DateTime.Now.Year))
                {
                    aDay.BlendColor = Color.Blue;
                }
                aDate = aDate.AddDays(1);
            }
            
        }

        private void CalculateAllPoints(int typePlanning)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            DateTime aDate = new DateTime(aiCalendar1.CurrentYear, aiCalendar1.CurrentMonth, 1);
            AIDayPanel aDay = aiCalendar1.GetPanel(aDate);
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            //taPlanif.SelectByTypePlanning(dtPlanning, typePlanning);
            taPlanif.SelectFromID(dtPlanning, typePlanning);
            LastDate = dtPlanning[0].PlannedDate;
            
            int secTot = 0;
            foreach (DataRow dr in dtPlanning)
            {
                DateTime d = Convert.ToDateTime(dr["PlannedDate"].ToString());
                aDay = aiCalendar1.GetPanel(d);
                if (aDay != null)
                {
                    int nbr = 0;

                    //if (d.Date.Year >= DateTime.Now.Year && d.Date.Month >= DateTime.Now.Month && d.Date.Day >= DateTime.Now.Day)
                    if (d >= DateTime.Now.Date)
                        nbr = CalculatePoints(Convert.ToInt32(dr["PlanningID"].ToString()), aDay.Date);

                    if (d.Year.Equals(aDate.Year) && d.Month.Equals(aDate.Month))
                    {
                        aDay.BlendColor = Color.Firebrick;
                        aDay.Description = aDay.Description?.ToString() + "\r\n" + dr["SchedulesName"].ToString() + " (" + nbr.ToString() + ")";
                        aDay.RePaint();
                        PointARealiser1 += nbr;
                        qtyTot += QtyGraisse;
                        secTot += DureeGraiss;
                    }
                }
                else
                {
                    int nbr = 0;
                    //if (d.Date.Year >= DateTime.Now.Year && d.Date.Month >= DateTime.Now.Month && d.Date.Day >= DateTime.Now.Day)
                    if (d >= DateTime.Now.Date)
                        nbr = CalculatePoints(Convert.ToInt32(dr["PlanningID"].ToString()), d.Date);
                    //PointARealiser1 += nbr;
                }
                LastDate = d;
            }
            txtNbrPoints.Text = PointARealiser1.ToString();
            if (PointARealiser1 > 0)
            {
                decimal QtyTot = 0;

                QtyTot = Math.Round(qtyTot / 1000, 3);

                txtQtyGraisse.Text = QtyTot.ToString();
                TimeSpan ts = TimeSpan.FromSeconds(secTot);
                txtDuree.Text = ts.ToString();
            }
            else
            {
                txtQtyGraisse.Text = "0";
                txtDuree.Text = "00:00:00";
            }
        }

        private void CalculateAllPointsPrec(int typePlanning)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            DateTime aDate = new DateTime(aiCalendar1.CurrentYear, aiCalendar1.CurrentMonth, 1);
            AIDayPanel aDay = aiCalendar1.GetPanel(aDate);

            //taPlanif.SelectByTypePlanning(dtPlanning, typePlanning);
            taPlanif.SelectFromID(dtPlanning, typePlanning);
            LastDate = dtPlanning[0].PlannedDate;
            decimal qtyTot = 0;
            int secTot = 0;
            foreach (DataRow dr in dtPlanning)
            {
                DateTime d = Convert.ToDateTime(dr["PlannedDate"].ToString());
                aDay = aiCalendar1.GetPanel(d);
                if (aDay != null)
                {
                    int nbr = 0;

                    //if (d.Date.Year >= DateTime.Now.Year && d.Date.Month >= DateTime.Now.Month && d.Date.Day >= DateTime.Now.Day)
                    if (d >= DateTime.Now.Date)
                        nbr = CalculatePoints(Convert.ToInt32(dr["PlanningID"].ToString()), aDay.Date);

                    if (d.Year.Equals(aDate.Year) && d.Month.Equals(aDate.Month))
                    {
                        
                        PointARealiser1 += nbr;
                        qtyTot += QtyGraisse;
                        secTot += DureeGraiss;
                    }
                }
                else
                {
                    int nbr = 0;
                    //if (d.Date.Year >= DateTime.Now.Year && d.Date.Month >= DateTime.Now.Month && d.Date.Day >= DateTime.Now.Day)
                    if (d >= DateTime.Now.Date)
                        nbr = CalculatePoints(Convert.ToInt32(dr["PlanningID"].ToString()), d.Date);
                    //PointARealiser1 += nbr;
                }
                LastDate = d;
            }
            txtNbrPoints.Text = PointARealiser1.ToString();
            if (PointARealiser1 > 0)
            {
                txtQtyGraisse.Text = qtyTot.ToString();
                TimeSpan ts = TimeSpan.FromSeconds(secTot);
                txtDuree.Text = ts.ToString();
            }
            else
            {
                txtQtyGraisse.Text = "0";
                txtDuree.Text = "00:00:00";
            }
        }

        private int CalculatePoints(int idPlanning,DateTime d)
        {
            RefreshData(idPlanning);
            return CalculateCategorie(d, idPlanning);
        }

        private bool CheckFirstPlanif(int idPlanning)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningFirst = new MINTDataSet.SCHEDULESDataTable();
            
            bool check = false;

            taPlanif.SelectFromID(dtPlanning, idPlanning);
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
            return check;
        }

        private DateTime GetLastDateFromNipple(DateTime PlannedDate, int idPlanning)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningTable = new MINTDataSet.SCHEDULESDataTable();
            DateTime dateLast = PlannedDate;
            try
            {
                //taPlanif.SelectFromID(dtPlanning, idPlanning);
                //taPlanif.SelectFromIdPeriod(dtPlanningTable, dtPlanning[0].IdPeriodicity);
                //foreach (DataRow dr in dtPlanningTable)
                //{
                //    if (idPlanning.Equals(Convert.ToInt32(dr["PlanningID"].ToString())))
                //        break;
                //    dateLast = Convert.ToDateTime(dr["PlannedDate"].ToString());
                //}
                taPlanif.SelectFromID(dtPlanning, idPlanning);
                taPlanif.SelectFirstPlanning(dtPlanningTable, dtPlanning[0].TypePlanning);

                //if (dtPlanning[0].PlanningID.Equals(dtPlanningTable[0].PlanningID))
                dateLast = dtPlanningTable[0].PlannedDate;

                return dateLast;
            }
            catch (Exception ex) { ex.ToString(); return dateLast; }
        }

        private int CalculateCategorieGraph(DateTime d, int idPlanning)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSet.SCHEDULESDataTable dtPlanningFirst = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
            MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
            MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable dtIndex = new MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanningPrec = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanningPrec = new MINTDataSet.SCHEDULESDataTable();
            DateTime tj = d;//Date du jour de graissage
            DateTime tg = DateTime.Now;//Date du dernier graissage
            DateTime td = DateTime.Now;//Date pr�vision graissage
            int tol = 0;//Tol�rance graissage
            int intervalJour = 0;
            int nbrTotal = 0;
            List<int> tabId = new List<int>();

            //ListIdExec.Clear();
            //ListIdNExec.Clear();
            //ListPlanif.Clear();
            QtyGraisse = 0;
            NbrPlanifie = 0;
            NbrRetard = 0;
            taPlanning.SelectFromID(dtPlanning, idPlanning);
            if (CheckFirstPlanif(idPlanning).Equals(true))
            {
                if (firstGraph.Equals(true))
                { ListIdExec.Clear(); firstGraph = false; }
                for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
                {
                    taHist.SelectLastGreaseTimeFromIdNipple(dtHist, Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                    
                    TempsGraissage+=SearchTimeGrease(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                    QtyAConsomme += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    intervalJour = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            //intervalJour = intervalJour * 7;
                            td = tg.AddDays(intervalJour * 7);
                            break;
                        case "Mois":
                            //intervalJour = intervalJour * 30;
                            td = tg.AddMonths(intervalJour);
                            break;
                        case "Ann�e(s)":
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
                    tol = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    if (tj < td && tj >= td.AddDays(-tol))//Categorie 3
                    {
                        NbrPlanifie += 1;
                        nbrTotal += 1;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        //ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    }
                    else if (tj.Equals(td))//Categorie 2
                    {
                        NbrPlanifie += 1;
                        nbrTotal += 1;
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), d);
                    }
                    else if (tj > td && tj < td.AddDays(tol))//Categorie 1
                    {
                        NbrPlanifie += 1;
                        nbrTotal += 1;
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), d);
                    }
                    else if (tj >= td.AddDays(tol))//Categorie 0
                    {
                        NbrRetard += 1;
                        nbrTotal += 1;
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), d);
                    }
                    else
                    {
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(tg.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                }
                //if (!ListPlanif.ContainsKey(idPlanning))
                //    ListPlanif.Add(idPlanning, tabId);
            }
            else
            {
                ListIdExec2 = ListIdExec;
                for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
                {

                    //tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    try
                    {
                        taIndex.SelectByIdTransIdPeriod(dtIndex, Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        if (dtIndex[0].LastAgendaDate.Equals(DateTime.MinValue))
                            tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        else
                            tg = dtIndex[0].LastAgendaDate;
                    }
                    catch (Exception ex)
                    {
                        ex.ToString();
                        tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    }
                    TimeSpan Diff = d - tg;
                    int totDays = (int)Diff.TotalDays;

                    intervalJour = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            intervalJour = intervalJour * 7;
                            break;
                        case "Mois":
                            intervalJour = intervalJour * 30;
                            break;
                        case "Ann�e(s)":
                            intervalJour = intervalJour * 365;
                            break;
                        default:
                            break;
                    }
                    tol = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    int tmp = totDays / intervalJour;
                    if (totDays.Equals(tmp * intervalJour))
                    {
                        nbrTotal += 1; NbrPlanifie += 1;
                        TempsGraissage += SearchTimeGrease(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        QtyAConsomme += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                    else
                    {
                        tmp = totDays / (intervalJour - tol);
                        if (totDays.Equals(tmp * (intervalJour - tol)))
                        {
                            nbrTotal += 1; NbrPlanifie += 1;
                            TempsGraissage += SearchTimeGrease(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                            QtyAConsomme += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                            taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                            QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        
                            tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        }
                        else
                        {
                            tmp = totDays / (intervalJour + tol);
                            if (totDays.Equals(tmp * (intervalJour + tol)))
                            {
                                nbrTotal += 1; NbrPlanifie += 1;
                                TempsGraissage += SearchTimeGrease(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                QtyAConsomme += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                                taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                                QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        
                                tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                            }
                            else
                            {
                                try
                                {
                                    taPlanningPrec.SelectFromID(dtPlanningPrec, idPlanning);
                                    taPlanningPrec.SelectLastPlannif(dtPlanningPrec, dtPlanningPrec[0].PlannedDate.ToShortDateString(), dtPlanningPrec[0].IdPeriodicity);

                                    if ((dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour) && dtIndex[0].LastAgendaDate.AddDays(intervalJour) < d)
                                        || (dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour + tol) && dtIndex[0].LastAgendaDate.AddDays(intervalJour + tol) < d)
                                        || (dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour - tol) && dtIndex[0].LastAgendaDate.AddDays(intervalJour - tol) < d))
                                    {
                                        nbrTotal += 1; NbrPlanifie += 1;
                                        TempsGraissage += SearchTimeGrease(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                        QtyAConsomme += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        
                                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                        //flagLastAgenda = true;
                                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);

                                    }
                                }
                                catch (Exception ex) { ex.ToString(); }
                            }
                        }
                    }
                }
                NbrRetard = 0;
                nbrTotal = NbrPlanifie;
            }


            return nbrTotal;
        }
        
        private int CalculateCategorie(DateTime d, int idPlanning)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanningPrec = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanningPrec = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
            MINTDataSet.PERIODICITYDataTable dtPeriod = new MINTDataSet.PERIODICITYDataTable();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
            MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
            MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable dtIndex = new MINTDataSet.INDEX_TRANSPONDER_AGENDADataTable();

            DateTime tj = d;//Date du jour de graissage
            DateTime tg = DateTime.Now;//Date du dernier graissage
            DateTime td = DateTime.Now;//Date pr�vision graissage
            int tol = 0;//Tol�rance graissage
            int intervalJour = 0;
            int nbrTotal = 0;
            List<int> tabId = new List<int>();
            //bool flagLastAgenda=false;
            //ListIdExec.Clear();
            //ListIdNExec.Clear();
            //ListPlanif.Clear();
            QtyGraisse = 0;
            taPlanning.SelectFromID(dtPlanning, idPlanning);
            //taPeriod.SelectFromID(dtPeriod, dtPlanning[0].IdPeriodicity);
            if (CheckFirstPlanif(idPlanning).Equals(true))
            {
                dateFirstPlanif = d.Date;
                if (first.Equals(true))
                { ListIdExec.Clear(); first = false; }
                for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
                {
                    taHist.SelectLastGreaseTimeFromIdNipple(dtHist, Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));

                    tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    intervalJour = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            intervalJour = intervalJour * 7;
                            break;
                        case "Mois":
                            intervalJour = intervalJour * 30;
                            break;
                        case "Ann�e(s)":
                            intervalJour = intervalJour * 365;
                            break;
                        default:
                            break;
                    }
                    td = tg.AddDays(intervalJour);
                    tol = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    if (tj < td && tj >= td.AddDays(-tol))//Categorie 3
                    {
                        nbrTotal += 1;
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        //flagLastAgenda=true;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        //ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    }
                    else if (tj.Equals(td))//Categorie 2
                    {
                        nbrTotal += 1;
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        //flagLastAgenda=true;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        if(!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), d);
                    }
                    else if (tj > td && tj < td.AddDays(tol))//Categorie 1
                    {
                        nbrTotal += 1;
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        //flagLastAgenda=true;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), d);
                    }
                    else if (tj >= td.AddDays(tol))//Categorie 0
                    {
                        nbrTotal += 1;
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        //flagLastAgenda=true;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), d);
                    }
                    else
                    {
                        if (!ListIdExec.ContainsKey(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()))
                            ListIdExec.Add(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString(), Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        taIndex.UpdateQuery(tg.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        
                    }
                }
                //if(flagLastAgenda.Equals(true))
                //    taPeriod.UpdateLastAgendaDate(d.ToShortDateString(), dtPlanning[0].IdPeriodicity);
                //else
                //    taPeriod.UpdateLastAgendaDate(DateTime.MinValue.ToShortDateString(), dtPlanning[0].IdPeriodicity);
                ListPlanif.Add(idPlanning, tabId);
            }
            else
            {
                ListIdExec2 = ListIdExec;
                //taPeriod.SelectFromID(dtPeriod, dtPlanning[0].IdPeriodicity);
                for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
                {

                    //tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    // derniere date de graissage
                    //if (dtPeriod[0].LastAgendaDate.Equals(DateTime.MinValue))
                    //    tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    //else
                    //    tg = dtPeriod[0].LastAgendaDate;
                    try
                    {
                        taIndex.SelectByIdTransIdPeriod(dtIndex, Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        if (dtIndex[0].LastAgendaDate.Equals(DateTime.MinValue))
                            tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        else
                            tg = dtIndex[0].LastAgendaDate;
                    }
                    catch (Exception ex)
                    {
                        ex.ToString();
                        tg = Convert.ToDateTime(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["lastLubricationDateDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    }
                    TimeSpan Diff = d - tg;
                    int totDays = (int)Diff.TotalDays;
                    //DateTime DateNewPlanned = new DateTime();
                    intervalJour = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                    switch (dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalUnitDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString())
                    {
                        case "Semaine(s)":
                            intervalJour = intervalJour * 7;
                            break;
                        case "Mois":
                            intervalJour = intervalJour * 30;
                            break;
                        case "Ann�e(s)":
                            intervalJour = intervalJour * 365;
                            break;
                        default:
                            break;
                    }
                    tol = Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["intervalToleranceDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());

                    int tmp = totDays / intervalJour;
                    if (totDays.Equals(tmp * intervalJour))                    
                    {
                        nbrTotal += 1;
                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                        //flagLastAgenda = true;
                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                        if (dtHist.Count > 0)
                            DureeGraiss += dtHist[0].DureeGraissage;
                    }
                    else
                    {
                        tmp = totDays / (intervalJour - tol);
                        if (totDays.Equals(tmp * (intervalJour - tol)))
                        {
                            nbrTotal += 1;
                            tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                            //flagLastAgenda = true;
                            taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                            QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                            if (dtHist.Count > 0)
                                DureeGraiss += dtHist[0].DureeGraissage;
                        }
                        else
                        {
                            tmp = totDays / (intervalJour + tol);
                            if (totDays.Equals(tmp * (intervalJour + tol)))
                            {
                                nbrTotal += 1;
                                tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                //flagLastAgenda = true;
                                taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                                QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                                if (dtHist.Count > 0)
                                    DureeGraiss += dtHist[0].DureeGraissage;
                            }
                            else
                            {   //regarder si les dates sont entre planif -1 et planif
                                //recherche planif-1
                                try
                                {
                                    taPlanningPrec.SelectFromID(dtPlanningPrec, idPlanning);
                                    taPlanningPrec.SelectLastPlannif(dtPlanningPrec, dtPlanningPrec[0].PlannedDate.ToShortDateString(), dtPlanningPrec[0].IdPeriodicity);

                                    if ((dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour) && dtIndex[0].LastAgendaDate.AddDays(intervalJour) < d)
                                        || (dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour + tol) && dtIndex[0].LastAgendaDate.AddDays(intervalJour + tol) < d)
                                        || (dtPlanningPrec[0].PlannedDate < dtIndex[0].LastAgendaDate.AddDays(intervalJour - tol) && dtIndex[0].LastAgendaDate.AddDays(intervalJour - tol) < d))
                                    {
                                        nbrTotal += 1;
                                        tabId.Add(Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()));
                                        //flagLastAgenda = true;
                                        taIndex.UpdateQuery(d.ToShortDateString(), Convert.ToInt32(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["transponderIDDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString()), dtPlanning[0].IdPeriodicity);
                                        QtyGraisse += Convert.ToDecimal(dataGridViewNipple.Rows[i].Cells[dataGridViewNipple["greaseQuantityDataGridViewTextBoxColumn", i].ColumnIndex].Value.ToString());
                                        if (dtHist.Count > 0)
                                            DureeGraiss += dtHist[0].DureeGraissage;
                                    }
                                }
                                catch (Exception ex) { ex.ToString(); }
                            }
                        }
                    }
                
                }
                //if (flagLastAgenda.Equals(true))
                //    taPeriod.UpdateLastAgendaDate(d.ToShortDateString(), dtPlanning[0].IdPeriodicity);
                ListIdExec = ListIdExec2;
                ListIdExec2 = new Dictionary<string, DateTime>();
                ListPlanif.Add(idPlanning, tabId);
            }


            return nbrTotal;
        }

        private void RefreshData(int _IdPlanning)
        {
            BindingSource source1 = new BindingSource();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedule = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtSchedule = new MINTDataSet.SCHEDULESDataTable();
            string ListGroupId = string.Empty, tmp = string.Empty, intervalUnit = string.Empty;
          

            //Recherche des ID groupes
            taSchedule.SelectFromID(dtSchedule, _IdPlanning);
            foreach (DataRow dr in dtSchedule)
            {
                ListGroupId = dr["GroupTransponderID"].ToString();
            }

            //Affectation de la source pour le filtre
            taTransponder.SelectAllActive(dtTransponder);
            source1.DataSource = dtTransponder;
            dataGridViewNipple.DataSource = source1;
            //Construction de la cha�ne pour requ�te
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

        }

        private void aiCalendar1_CalendarMonthChange(object sender, EventArgs e)
        {
            DateTime start = DateTime.Now;

            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            DateTime aDate = new DateTime(aiCalendar1.CurrentYear, aiCalendar1.CurrentMonth, 1);
            AIDayPanel aDay = aiCalendar1.GetPanel(aDate);
            DateTime tmpDate = new DateTime();
            txtNbrPoints.Text = "0";
            txtQtyGraisse.Text = "0";
            qtyTot = 0;
            txtDuree.Text = "00:00:00";
            PointARealiser1 =0;
            QtyGraisse=0;
            DureeGraiss=0;
            if (CurrentDate.Month > aDate.Month && CurrentDate.Year >= aDate.Year)
            {
                tmpDate = aDate;
                if (tmpDate.Month.Equals(1))
                {
                    //tmpDate.AddYears(-1);
                    tmpDate=tmpDate.AddMonths(-1);
                }
                taPlanning.SelectBetweenDate(dtPlanning, tmpDate.Year + "/" + (tmpDate.Month) + "/" + tmpDate.Day, tmpDate.Year + "/" + (tmpDate.Month) + "/" + DateTime.DaysInMonth(tmpDate.Year, tmpDate.Month).ToString());//, "2000/" + dtpFin.Value.Month + "/" + dtpFin.Value.Day);
                string type = string.Empty;
                ListPlanif.Clear();
                ListIdExec.Clear();
                QtyGraisse = 0;
                DureeGraiss = 0;
                foreach (DataRow dr in dtPlanning)
                {
                    CalculateAllPointsPrec(Convert.ToInt32(dr["PlanningID"].ToString()));
                }
            }
            CurrentDate = aDate;
            AddCalendarItems();

            TimeSpan timeItTook = DateTime.Now - start;
            //MessageBox.Show(timeItTook.TotalSeconds.ToString());
        }

        private void aiCalendar1_CalendarDayDayDoubleClick(object sender, EventArgs e, AICalendarEventArgs DayPanelArgs)
        {
            DateTime date = DayPanelArgs.DayPanel.Date;

            if (FenPrincipal.listFen.Contains("Transfert"))
            {
                FenPrincipal.ListFen.Remove("Transfert");
                Fen.FenTransfert.Close();
                Fen.FenTransfert = new TransfertData(date, Fen);
                Fen.FenTransfert.MdiParent = Fen;
                Fen.FenTransfert.WindowState = FormWindowState.Maximized;
                Fen.FenTransfert.Show();
                FenPrincipal.listFen.Add("Transfert");
            }
            else
            {
                Fen.FenTransfert = new TransfertData(date, Fen);
                Fen.FenTransfert.MdiParent = Fen;
                Fen.FenTransfert.WindowState = FormWindowState.Maximized;
                Fen.FenTransfert.Show();
                FenPrincipal.listFen.Add("Transfert");
            }
            this.Close();
        }

        private void aiCalendar1_CalendarDayClick(object sender, EventArgs e, AICalendarEventArgs DayPanelArgs)
        {
            try
            {
                MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
                MINTDataSet.SCHEDULESDataTable dtPlanif = new MINTDataSet.SCHEDULESDataTable();
                MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
                DateTime date = DayPanelArgs.DayPanel.Date;

                dataGridViewDetailNipple.Rows.Clear();
                lList.Text = Project_Mint.Data.UiTranslation.Text("D�tails planification pour le : ", "Detalhes do planejamento para: ") + date.Date.ToString();
                taPlanif.SelectByDate(dtPlanif, date.ToString());
                foreach (DataRow dr in dtPlanif)
                {
                    foreach (KeyValuePair<int, List<int>> kvp in ListPlanif)
                    {
                        if (kvp.Key.ToString().Equals(dr["PlanningID"].ToString()))
                        {
                            foreach (int item in kvp.Value)
                            {
                                taTrans.SelectByIDNipple(dtTrans, item);
                                taGroup.SelectByID(dtGroup, dtTrans[0].RoadsID);
                                taComp.FillBy(dtComp, dtTrans[0].ComponentID);
                                taMach.FillBy2(dtMach, dtComp[0].MachineryID);
                                string[] row = new string[] { dr["SchedulesName"].ToString(), dtGroup[0].Nom.ToString(), dtMach[0].MachineName.ToString(), dtComp[0].ComponentName.ToString(), dtTrans[0].TransponderName.ToString() };
                                dataGridViewDetailNipple.Rows.Add(row);
                            }
                            break;
                        }
                    }
                }
            }
            catch (Exception ex) { ex.ToString(); }

        }


        private void GraphMensuel_MouseDown(object sender, MouseEventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taconfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            HitTestResult result = GraphMensuel.HitTest(e.X, e.Y);
           // MessageBox.Show(result.PointIndex.ToString());
            taconfig.Fill(dtConfig);
            
            if (!result.PointIndex.Equals(-1))
            {
                grpDetail.Visible = true;
                foreach (DetailsGraphe dr in tabDetailGraph)
                {
                    if (dr.Index.Equals(result.PointIndex)) //planification selectionnee
                    {
                        grpDetail.Text = RM.GetString("grpDetail") + dr.NomPlanif;
                        if (!dr.PointsPlanifie.Equals(-1)) //planification pas encore r�alis�
                        {                            
                            int tmp = Convert.ToInt32(dr.PointsRetard.ToString()) + Convert.ToInt32(dr.PointsPlanifie.ToString());
                            decimal retard; decimal planif;
                            if (!tmp.Equals(0))
                            {
                                retard = (Convert.ToDecimal(dr.PointsRetard.ToString()) / tmp);
                                planif = (Convert.ToDecimal(dr.PointsPlanifie.ToString()) / tmp);
                            }
                            else
                            {
                                retard = 0;
                                planif = 0;
                            }
                            LpointRetard.Text = RM.GetString("LpointRetard") + dr.PointsRetard.ToString() + " (" + String.Format("{0:P2}", retard) + ")";
                            LpointPlanifie.Text = RM.GetString("LpointPlanifie") + dr.PointsPlanifie.ToString() + " (" + String.Format("{0:P2}", planif) + ")";
                            lPlanifDate.Text = RM.GetString("lPlanifDate") + dr.DateReal.ToShortDateString();
                            LpointsRealise.Visible = false;
                            LpointNonRealise.Visible = false;
                            LpointRetard.Visible = true;
                            LpointPlanifie.Visible = true;
                            TimeSpan t = TimeSpan.FromSeconds(Convert.ToDouble(dr.TempsGraissage.ToString()));
                            LtempsGraissage.Text = RM.GetString("LtempsGraissage") + string.Format("{0:D2}:{1:D2}:{2:D2}",t.Hours,t.Minutes,t.Seconds);
                            if (dtConfig.Count > 0)
                            {
                                LQtyAconsommer.Text = RM.GetString("LQtyAconsommer") + dr.QtyAConsomme.ToString() + " " + dtConfig[0].GreaseUnity.ToString();
                            }
                            else
                                LQtyAconsommer.Text = RM.GetString("LQtyAconsommer") + dr.QtyAConsomme.ToString() + " gr";
                            LQtyConsommee.Visible = false;
                            LQtyAconsommer.Visible = true;
                        }
                        else    //planification deja effectuee
                        {
                            LpointRetard.Visible = false;
                            LpointPlanifie.Visible = false;
                            LpointsRealise.Visible = true;
                            LpointNonRealise.Visible = true;
                            int tmp = Convert.ToInt32(dr.PointsRealise.ToString()) + Convert.ToInt32(dr.PointsNonRealise.ToString());
                            decimal realise; decimal nonrealise;
                            if (!tmp.Equals(0))
                            {
                                realise = (Convert.ToDecimal(dr.PointsRealise.ToString()) / tmp);
                                nonrealise = (Convert.ToDecimal(dr.PointsNonRealise.ToString()) / tmp);
                            }
                            else
                            {
                                realise = 0;
                                nonrealise = 0;
                            }
                            lPlanifDate.Text = RM.GetString("lPlanifDate") + dr.DateReal.ToShortDateString();
                            LpointsRealise.Text = RM.GetString("LpointsRealise") + dr.PointsRealise.ToString() + " (" + String.Format("{0:P2}", realise) + ")";
                            LpointNonRealise.Text = RM.GetString("LpointNonRealise") + dr.PointsNonRealise.ToString() + " (" + String.Format("{0:P2}", nonrealise) + ")";
                            TimeSpan t = TimeSpan.FromSeconds(Convert.ToDouble(dr.TempsGraissage.ToString()));
                            LtempsGraissage.Text = RM.GetString("LtempsGraissage") + string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds);
                            
                            if (dtConfig.Count > 0)
                            {
                                LQtyConsommee.Text = RM.GetString("LQtyConsommee") + dr.QtyConsomme.ToString() + " " + dtConfig[0].GreaseUnity.ToString();
                            }
                            else
                                LQtyConsommee.Text = RM.GetString("LQtyConsommee") + dr.QtyConsomme.ToString() + "gr";
                            LQtyAconsommer.Visible = false;
                            LQtyConsommee.Visible = true;
                        }
                    }
                }
            }
        }

        private void bLoadGraph_Click(object sender, EventArgs e)
        {
            try
            {
                grpDetail.Visible = false;
                firstGraph = true ;    
                CreateGraph();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void bAddTimeLine_Click(object sender, EventArgs e)
        {
            dataGridViewTimeLigne.Visible = true;
            bValid.Visible = true;
            bCancel.Visible = true;
            LTitre.Visible = true;
            LTitre.Text = RM.GetString("LegendTimeStop");
            dataGridViewEffectif.Visible = false;
            dataGridViewTimeLigne.Rows.Clear();
            for (int i = 0; i < xvalsTemps.Count; i++)
            {
                dataGridViewTimeLigne.Rows.Add(xvalsTemps[i].ToString(), xvalsTemps[i].ToString().Substring(0, 10));
            }
        }

        private void bValid_Click(object sender, EventArgs e)
        {
            bool found = false;
            try
                {
            if (dataGridViewTimeLigne.Visible.Equals(true))
            {
                
                    for (int j = 0; j < dataGridViewTimeLigne.Rows.Count; j++)
                    {
                        int tmp = Convert.ToInt32(dataGridViewTimeLigne.Rows[j].Cells[dataGridViewTimeLigne["ColNbrHeure", j].ColumnIndex].Value);
                    }

                    foreach (Series s in GraphTemps.Series)
                    {
                        if (s.Name.CompareTo(RM.GetString("LegendTimeStop")) == 0)
                        {
                            found = true;
                        }
                    }
                    if (found.Equals(false))
                    {
                        var series = new Series();
                        series.Name = RM.GetString("LegendTimeStop");
                        series.ChartType = SeriesChartType.Point;
                        series.MarkerStyle = MarkerStyle.Triangle;
                        series.XValueType = ChartValueType.DateTime;
                        series.IsValueShownAsLabel = false;
                        series.MarkerSize = 15;
                        series.Color = Color.Green;
                        GraphTemps.Series.Add(series);
                        GraphTemps.Legends.Add(RM.GetString("LegendTimeStop"));
                    }
                    GraphTemps.Series[RM.GetString("LegendTimeStop")].Points.Clear();
                    for (int j = 0; j < dataGridViewTimeLigne.Rows.Count; j++)
                    {
                        if (!dataGridViewTimeLigne.Rows[j].Cells[dataGridViewTimeLigne["ColNbrHeure", j].ColumnIndex].FormattedValue.Equals(""))
                        {
                            GraphTemps.Series[RM.GetString("LegendTimeStop")].Points.AddXY(Convert.ToDateTime(dataGridViewTimeLigne.Rows[j].Cells[dataGridViewTimeLigne["ColDatetime", j].ColumnIndex].Value.ToString()), dataGridViewTimeLigne.Rows[j].Cells[dataGridViewTimeLigne["ColNbrHeure", j].ColumnIndex].Value);
                            if (maxTemps < Convert.ToInt32(dataGridViewTimeLigne.Rows[j].Cells[dataGridViewTimeLigne["ColNbrHeure", j].ColumnIndex].Value) * 3600)
                                maxTemps = Convert.ToInt32(dataGridViewTimeLigne.Rows[j].Cells[dataGridViewTimeLigne["ColNbrHeure", j].ColumnIndex].Value) * 3600;
                        }
                    }
                    List<DateTime> xvals2 = new List<DateTime>();
                    List<int> yvals2 = new List<int>();
                    xvals2.Add(DateTime.Now.Date);
                    yvals2.Add(0);
                    xvals2.Add(DateTime.Now.Date);
                    yvals2.Add((maxTemps / 3600) + 2);
                    GraphTemps.Series[RM.GetString("LegendToday")].Points.Clear();
                    GraphTemps.Series[RM.GetString("LegendToday")].Points.DataBindXY(xvals2, yvals2);
                    GraphTemps.ChartAreas[0].AxisY.Maximum = (maxTemps / 3600) + 2;                    

                    GraphTemps.Invalidate();
                
                    }
                else
                {
                    for (int j = 0; j < dataGridViewEffectif.Rows.Count; j++)
                    {
                        int tmp = Convert.ToInt32(dataGridViewEffectif.Rows[j].Cells[dataGridViewEffectif["ColNbrHeureEff", j].ColumnIndex].Value);
                    }

                    foreach (Series s in GraphTemps.Series)
                    {
                        if (s.Name.CompareTo(RM.GetString("LegendEff")) == 0)
                        {
                            found = true;
                        }
                    }
                    if (found.Equals(false))
                    {
                        var series = new Series();
                        series.Name = RM.GetString("LegendEff");
                        series.ChartType = SeriesChartType.Point;
                        series.MarkerStyle = MarkerStyle.Square;
                        series.XValueType = ChartValueType.DateTime;
                        series.IsValueShownAsLabel = false;
                        series.MarkerSize = 15;
                        series.Color = Color.Orange;
                        GraphTemps.Series.Add(series);
                        GraphTemps.Legends.Add(RM.GetString("LegendEff"));
                    }
                    GraphTemps.Series[RM.GetString("LegendEff")].Points.Clear();
                    for (int j = 0; j < dataGridViewEffectif.Rows.Count; j++)
                    {
                        if (!dataGridViewEffectif.Rows[j].Cells[dataGridViewEffectif["ColNbrHeureEff", j].ColumnIndex].FormattedValue.Equals(""))
                        {
                            GraphTemps.Series[RM.GetString("LegendEff")].Points.AddXY(Convert.ToDateTime(dataGridViewEffectif.Rows[j].Cells[dataGridViewEffectif["ColDateEff", j].ColumnIndex].Value.ToString()), dataGridViewEffectif.Rows[j].Cells[dataGridViewEffectif["ColNbrHeureEff", j].ColumnIndex].Value);
                            if (maxTemps < Convert.ToInt32(dataGridViewEffectif.Rows[j].Cells[dataGridViewEffectif["ColNbrHeureEff", j].ColumnIndex].Value) * 3600)
                                maxTemps = Convert.ToInt32(dataGridViewEffectif.Rows[j].Cells[dataGridViewEffectif["ColNbrHeureEff", j].ColumnIndex].Value) * 3600;
                        }
                    }
                    List<DateTime> xvals2 = new List<DateTime>();
                    List<int> yvals2 = new List<int>();
                    xvals2.Add(DateTime.Now.Date);
                    yvals2.Add(0);
                    xvals2.Add(DateTime.Now.Date);
                    yvals2.Add((maxTemps / 3600) + 2);
                    GraphTemps.Series[RM.GetString("LegendToday")].Points.Clear();
                    GraphTemps.Series[RM.GetString("LegendToday")].Points.DataBindXY(xvals2, yvals2);
                    GraphTemps.ChartAreas[0].AxisY.Maximum = (maxTemps / 3600) + 2;

                    

                    GraphTemps.Invalidate();
                }
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("MsgFormatInvalid")); }
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            //bool found = false;
            if (dataGridViewTimeLigne.Visible.Equals(true))
            {
                //foreach (Series s in GraphTemps.Series)
                //{
                //    if (s.Name.CompareTo(RM.GetString("LegendTimeStop")) == 0)
                //    {
                //        found = true;
                //    }
                //}
                //if (found.Equals(true))
                //{
                //    GraphTemps.Series[RM.GetString("LegendTimeStop")].Points.Clear();
                //    GraphTemps.Legends.RemoveAt(2);
                //}
                dataGridViewTimeLigne.Visible = false;
                bValid.Visible = false;
                bCancel.Visible = false;
                LTitre.Visible = false;
            }
            else
            {
                //foreach (Series s in GraphTemps.Series)
                //{
                //    if (s.Name.CompareTo(RM.GetString("LegendEff")) == 0)
                //    {
                //        found = true;
                //    }
                //}
                //if (found.Equals(true))
                //{
                //    GraphTemps.Series[RM.GetString("LegendEff")].Points.Clear();
                //    GraphTemps.Legends.RemoveAt(3);
                //}
                LTitre.Visible = false;
                dataGridViewEffectif.Visible = false;
                bValid.Visible = false;
                bCancel.Visible = false;
            }
        }

        private void bAddEffDispo_Click(object sender, EventArgs e)
        {
            dataGridViewEffectif.Visible = true;
            bValid.Visible = true;
            bCancel.Visible = true;
            LTitre.Visible = true;
            LTitre.Text = RM.GetString("LegendEff");
            dataGridViewTimeLigne.Visible = false;
            dataGridViewEffectif.Rows.Clear();
            for (int i = 0; i < xvalsTemps.Count; i++)
            {
                dataGridViewEffectif.Rows.Add(xvalsTemps[i].ToString(), xvalsTemps[i].ToString().Substring(0,10));
            }
        }

        private void bPrint_Click(object sender, EventArgs e)
        {
            GraphMensuel.Printing.Print(true);
        }

        private void bPrint2_Click(object sender, EventArgs e)
        {
            GraphTemps.Printing.Print(true);
        }

        private void bDeleteTimeLine_Click(object sender, EventArgs e)
        {
            bool found = false;
            try
            {
                foreach (Series s in GraphTemps.Series)
                {
                    if (s.Name.CompareTo(RM.GetString("LegendTimeStop")) == 0)
                    {
                        found = true;
                    }
                }
                if (found.Equals(true))
                {
                    GraphTemps.Series[RM.GetString("LegendTimeStop")].Points.Clear();
                    GraphTemps.Legends.RemoveAt(GraphTemps.Legends.IndexOf(RM.GetString("LegendTimeStop")));
                }
                dataGridViewTimeLigne.Visible = false;
                bValid.Visible = false;
                bCancel.Visible = false;
                LTitre.Visible = false;
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void bDeleteEff_Click(object sender, EventArgs e)
        {
            bool found = false;
            try
            {
                foreach (Series s in GraphTemps.Series)
                {
                    if (s.Name.CompareTo(RM.GetString("LegendEff")) == 0)
                    {
                        found = true;
                    }
                }
                if (found.Equals(true))
                {
                    GraphTemps.Series[RM.GetString("LegendEff")].Points.Clear();
                    GraphTemps.Legends.RemoveAt(GraphTemps.Legends.IndexOf(RM.GetString("LegendEff")));
                }
                dataGridViewEffectif.Visible = false;
                bValid.Visible = false;
                bCancel.Visible = false;
                LTitre.Visible = false;
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewEffectif_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}

