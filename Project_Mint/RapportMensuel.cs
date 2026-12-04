using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZedGraph;
using System.Globalization;

namespace Project_Mint
{
    public partial class RapportMensuel : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        private double nbrPointRealise;

        public double NbrPointRealise
        {
            get { return nbrPointRealise; }
            set { nbrPointRealise = value; }
        }

        private double nbrPointRetard;

        public double NbrPointRetard
        {
            get { return nbrPointRetard; }
            set { nbrPointRetard = value; }
        }

        private double nbrPointRealise2;

        public double NbrPointRealise2
        {
            get { return nbrPointRealise2; }
            set { nbrPointRealise2 = value; }
        }

        private double nbrPointRetard2;

        public double NbrPointRetard2
        {
            get { return nbrPointRetard2; }
            set { nbrPointRetard2 = value; }
        }

        public RapportMensuel()
        {
            InitializeComponent();
        }

        private void RapportMensuel_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportMensuel");
        }

        private void RefreshAllGraph()
        {
            LoadMarcheBarGraph();
            LoadMarcheCamGraph();
            LoadStopBarGraph();
            LoadStopCamGraph();
            GraphArretBar.Refresh();
            GraphArretCam.Refresh();
            GraphMarcheBar.Refresh();
            GraphMarcheCam.Refresh();
        }


        private void LoadMarcheBarGraph()
        {
            GraphPane myPane = GraphMarcheBar.GraphPane;
            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();
            // Set the titles and axis labels
            myPane.Title.Text = RM.GetString("GraphTitle");
            myPane.XAxis.Title.Text = RM.GetString("XTitle");
            myPane.YAxis.Title.Text = RM.GetString("YTitle");

            MINTDataSetTableAdapters.HISTORYTableAdapter taHistory = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHistory = new MINTDataSet.HISTORYDataTable();
            Dictionary<string, int> tabOperationValid = new Dictionary<string, int>();
            Dictionary<string, int> tabOperationNonValid = new Dictionary<string, int>();
            int tot = 0;
            taHistory.SelectMarcheExecPoint(dtHistory,Convert.ToDateTime( "01/01/" + cbbAnnee.Text),Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),1).ToString()+"/01/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("1"), dtHistory.Count);            
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/02/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),2).ToString()+"/02/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("2"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/03/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),3).ToString()+"/03/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("3"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/04/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),4).ToString()+"/04/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("4"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/05/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),5).ToString()+"/05/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("5"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/06/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),6).ToString()+"/06/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("6"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory,Convert.ToDateTime( "01/07/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),7).ToString()+"/07/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("7"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/08/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),8).ToString()+"/08/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("8"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/09/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),9).ToString()+"/09/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("9"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/10/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),10).ToString()+"/10/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("10"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory, Convert.ToDateTime("01/11/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),11).ToString()+"/11/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("11"), dtHistory.Count);
            taHistory.SelectMarcheExecPoint(dtHistory,Convert.ToDateTime( "01/12/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),12).ToString()+"/12/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("12"), dtHistory.Count);

            //Remplir les deux tableaux
            string[] MoisList = new string[tabOperationValid.Count];
            double[] NbrOp = new double[tabOperationValid.Count];
            int cpt = 0;
            NbrPointRealise = 0;
            foreach (KeyValuePair<string, int> keyValue in tabOperationValid)
            {
                MoisList[cpt] = keyValue.Key;
                NbrOp[cpt] = keyValue.Value;
                cpt = cpt + 1;
                NbrPointRealise = NbrPointRealise + keyValue.Value;
            }
            
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/01/2010"), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text)-1,12).ToString()+"/12/" +(Convert.ToInt32(cbbAnnee.Text)-1).ToString()));
            int totPoint = dtHistory.Count;            
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/01/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),1).ToString()+"/01/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),1).ToString()+"/01/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("1"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("1"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/02/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),2).ToString()+"/02/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),2).ToString()+"/02/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("2"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("2"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/03/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),3).ToString()+"/03/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),3).ToString()+"/03/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("3"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("3"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/04/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),4).ToString()+"/04/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),4).ToString()+"/04/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("4"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("4"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory,Convert.ToDateTime( "01/05/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),5).ToString()+"/05/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),5).ToString()+"/05/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("5"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("5"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/06/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),6).ToString()+"/06/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),6).ToString()+"/06/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("6"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("6"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/07/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),7).ToString()+"/07/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),7).ToString()+"/07/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("7"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("7"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory,Convert.ToDateTime( "01/08/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),8).ToString()+"/08/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),8).ToString()+"/08/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("8"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("8"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/09/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),9).ToString()+"/09/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),9).ToString()+"/09/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("9"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("9"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/10/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),10).ToString()+"/10/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),10).ToString()+"/10/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("10"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("10"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/11/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),11).ToString()+"/11/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),11).ToString()+"/11/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("11"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("11"), 0);
            taHistory.SelectMarcheRetardPoint(dtHistory, Convert.ToDateTime("01/12/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),12).ToString()+"/12/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),12).ToString()+"/12/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("12"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("12"), 0);
            double[] NbrOp2 = new double[tabOperationValid.Count];
            cpt = 0;
            NbrPointRetard = 0;
            foreach (KeyValuePair<string, int> keyValue in tabOperationNonValid)
            {
                NbrOp2[cpt] = keyValue.Value;
                cpt = cpt + 1;
                NbrPointRetard = NbrPointRetard + keyValue.Value;
            }

            // Generate a red bar with "Curve 1" in the legend
            BarItem myBar = myPane.AddBar(RM.GetString("Ok"), null, NbrOp,
                                                        Color.Blue);            
            myBar.Bar.Fill = new Fill(Color.Blue, Color.White,
                                                        Color.Blue);
           // myBar = myPane.AddBar(RM.GetString("Nok"), null, NbrOp2,Color.Red);

            // Draw the X tics between the labels instead of 
            // at the labels
            //myPane.XAxis.MajorTic.IsBetweenLabels = true;
            myPane.XAxis.Type = AxisType.Ordinal;
            // Set the XAxis labels
            myPane.XAxis.Scale.TextLabels = MoisList;
            // Set the XAxis to Text type
            myPane.XAxis.Type = AxisType.Text;

            // Fill the Axis and Pane backgrounds
            myPane.Chart.Fill = new Fill(Color.White,
                  Color.FromArgb(255, 255, 166), 90F);
            myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));

            // Tell ZedGraph to refigure the
            // axes since the data have changed
            GraphMarcheBar.AxisChange();
        }

        private void RapportMensuel_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.TRANSPONDERS' table. You can move, or remove it, as needed.
            this.tRANSPONDERSTableAdapter.Fill(this.mINTDataSet.TRANSPONDERS);
            RM = new System.Resources.ResourceManager("Project_Mint.RapportMensuel", typeof(RapportMensuel).Assembly);

            try
            {
                cbbAnnee.Items.Clear();
                for (int i = 0; i < Convert.ToInt32(DateTime.Now.Year.ToString().Substring(2, 2)); i++)
                {
                    cbbAnnee.Items.Add(2001 + i);
                }

                cbbAnnee.Text = DateTime.Now.Year.ToString();
            }
            catch (Exception ex) { ex.ToString(); }
            
            AfficherTexte();
            //RefreshAllGraph();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LAnnee.Text = RM.GetString("LAnnee");
            this.LMarche.Text = RM.GetString("LMarche");
            this.LStop.Text = RM.GetString("LStop");
            this.BImprimer.Text = RM.GetString("BImprimer");
            
        }

        public void LoadMarcheCamGraph()
        {
            GraphPane myPane = GraphMarcheCam.GraphPane;
            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();
            // Set the GraphPane title
            myPane.Title.Text = RM.GetString("GraphTitle");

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

            //Pourcentage
            double p1 = (NbrPointRealise / (NbrPointRealise + NbrPointRetard))*100;
            double p2 = (NbrPointRetard / (NbrPointRealise + NbrPointRetard)) * 100;
            decimal round1=0;
            decimal round2=0;
            PieItem segment1;
            PieItem segment3;
            if (p1 > 0)
            {
                round1 = decimal.Round((decimal)p1, 2);
                segment1 = myPane.AddPieSlice(NbrPointRealise, Color.Blue, Color.White, 45f, 0, RM.GetString("Ok") + round1 + "%");            
            }
            if (p2 > 0)
            {
                round2 = decimal.Round((decimal)p2, 2);
                segment3 = myPane.AddPieSlice(NbrPointRetard, Color.Red, Color.White, 45f, .0, RM.GetString("Nok") + round2 + "%");
            }
           
            // Sum up the pie values                                                               
            CurveList curves = myPane.CurveList;
            double total = 0;
            for (int x = 0; x < curves.Count; x++)
                total += ((PieItem)curves[x]).Value;

            // Calculate the Axis Scale Ranges
            GraphMarcheCam.AxisChange();

        }

        private void LoadStopBarGraph()
        {
            GraphPane myPane = GraphArretBar.GraphPane;

            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();
            // Set the titles and axis labels
            myPane.Title.Text = RM.GetString("GraphTitle");
            myPane.XAxis.Title.Text = RM.GetString("XTitle");
            myPane.YAxis.Title.Text = RM.GetString("YTitle");

            MINTDataSetTableAdapters.HISTORYTableAdapter taHistory = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHistory = new MINTDataSet.HISTORYDataTable();
            Dictionary<string, int> tabOperationValid = new Dictionary<string, int>();
            Dictionary<string, int> tabOperationNonValid = new Dictionary<string, int>();

            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/01/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),1).ToString()+"/01/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("1"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/02/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),2).ToString()+"/02/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("2"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory,Convert.ToDateTime( "01/03/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),3).ToString()+"/03/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("3"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory,Convert.ToDateTime( "01/04/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),4).ToString()+"/04/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("4"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/05/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),5).ToString()+"/05/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("5"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/06/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),6).ToString()+"/06/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("6"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/07/" + cbbAnnee.Text),Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),7).ToString()+ "/07/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("7"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/08/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),8).ToString()+"/08/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("8"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/09/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),9).ToString()+"/09/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("9"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/10/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),10).ToString()+"/10/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("10"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/11/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),11).ToString()+"/11/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("11"), dtHistory.Count);
            taHistory.SelectStopExecPoint(dtHistory, Convert.ToDateTime("01/12/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),12).ToString()+"/12/" + cbbAnnee.Text));
            tabOperationValid.Add(RM.GetString("12"), dtHistory.Count);

            //Remplir les deux tableaux
            string[] MoisList = new string[tabOperationValid.Count];
            double[] NbrOp = new double[tabOperationValid.Count];
            int cpt = 0;
            NbrPointRealise2 = 0;
            foreach (KeyValuePair<string, int> keyValue in tabOperationValid)
            {
                MoisList[cpt] = keyValue.Key;
                NbrOp[cpt] = keyValue.Value;
                cpt = cpt + 1;
                NbrPointRealise2 = NbrPointRealise2 + keyValue.Value;
            }
            
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/01/2010"), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text)-1,12).ToString()+"/12/" +(Convert.ToInt32(cbbAnnee.Text)-1).ToString()));
            int totPoint = dtHistory.Count;
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/01/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),1).ToString()+"/01/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),1).ToString()+"/01/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("1"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("1"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/02/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),2).ToString()+"/02/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),2).ToString()+"/02/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("2"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("2"), 0);
            taHistory.SelectStopRetardPoint(dtHistory,Convert.ToDateTime( "01/03/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),3).ToString()+"/03/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),3).ToString()+"/03/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("3"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }
            else
                tabOperationNonValid.Add(RM.GetString("3"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/04/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),4).ToString()+"/04/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),4).ToString()+"/04/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("4"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("4"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/05/" + cbbAnnee.Text),Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),5).ToString()+ "/05/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),5).ToString()+"/05/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("5"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("5"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/06/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),6).ToString()+"/06/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),6).ToString()+"/06/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("6"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("6"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/07/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),7).ToString()+"/07/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),7).ToString()+"/07/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("7"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }
            else
                tabOperationNonValid.Add(RM.GetString("7"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/08/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),8).ToString()+"/08/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),8).ToString()+"/08/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("8"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("8"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/09/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),9).ToString()+"/09/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),9).ToString()+"/09/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("9"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("9"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/10/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),10).ToString()+"/10/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),10).ToString()+"/10/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("10"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("10"), 0);
            taHistory.SelectStopRetardPoint(dtHistory, Convert.ToDateTime("01/11/" + cbbAnnee.Text),Convert.ToDateTime( DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),11).ToString()+"/11/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),11).ToString()+"/11/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("11"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("11"), 0);
            taHistory.SelectStopRetardPoint(dtHistory,Convert.ToDateTime( "01/12/" + cbbAnnee.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),12).ToString()+"/12/" + cbbAnnee.Text));
            if (DateTime.Now.Date >= Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee.Text),12).ToString()+"/12/" + cbbAnnee.Text))
            {
                tabOperationNonValid.Add(RM.GetString("12"), dtHistory.Count + totPoint);
                totPoint += dtHistory.Count;
            }else
                tabOperationNonValid.Add(RM.GetString("12"), 0);
            double[] NbrOp2 = new double[tabOperationValid.Count];
            cpt = 0;
            NbrPointRetard2 = 0;
            foreach (KeyValuePair<string, int> keyValue in tabOperationNonValid)
            {
                NbrOp2[cpt] = keyValue.Value;
                cpt = cpt + 1;
                NbrPointRetard2 = NbrPointRetard2 + keyValue.Value;
            }

            // Generate a red bar with "Curve 1" in the legend
            BarItem myBar = myPane.AddBar(RM.GetString("Ok"), null, NbrOp,
                                                        Color.Blue);
            myBar.Bar.Fill = new Fill(Color.Blue, Color.White,
                                                        Color.Blue);
            //myBar = myPane.AddBar(RM.GetString("Nok"), null, NbrOp2,Color.Red);

            // Draw the X tics between the labels instead of 
            // at the labels
            //myPane.XAxis.MajorTic.IsBetweenLabels = true;
            myPane.XAxis.Type = AxisType.Ordinal;
            // Set the XAxis labels
            myPane.XAxis.Scale.TextLabels = MoisList;
            // Set the XAxis to Text type
            myPane.XAxis.Type = AxisType.Text;

            // Fill the Axis and Pane backgrounds
            myPane.Chart.Fill = new Fill(Color.White,
                  Color.FromArgb(255, 255, 166), 90F);
            myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));

            // Tell ZedGraph to refigure the
            // axes since the data have changed
            GraphArretBar.AxisChange();
        }

        public void LoadStopCamGraph()
        {
            GraphPane myPane = GraphArretCam.GraphPane;
            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();
            // Set the GraphPane title
            myPane.Title.Text = RM.GetString("GraphTitle");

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

            //Pourcentage
            double p1 = (NbrPointRealise2 / (NbrPointRealise2 + NbrPointRetard2)) * 100;
            double p2 = (NbrPointRetard2 / (NbrPointRealise2 + NbrPointRetard2)) * 100;
            decimal round1 = 0;
            decimal round2 = 0;
            PieItem segment1;
            PieItem segment3;
            if (p1 > 0)
            {
                round1 = decimal.Round((decimal)p1, 2);
                segment1 = myPane.AddPieSlice(NbrPointRealise2, Color.Blue, Color.White, 45f, 0, RM.GetString("Ok") + round1 + "%");         
            }
            if(p2>0)
            {
                round2 = decimal.Round((decimal)p2, 2);
                segment3 = myPane.AddPieSlice(NbrPointRetard2, Color.Red, Color.White, 45f, .0, RM.GetString("Nok") + round2 + "%");
            }
            
            // Sum up the pie values                                                               
            CurveList curves = myPane.CurveList;
            double total = 0;
            for (int x = 0; x < curves.Count; x++)
                total += ((PieItem)curves[x]).Value;

            // Calculate the Axis Scale Ranges
            GraphArretCam.AxisChange();

        }

        private void cbbAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAllGraph();
        }

        private void BImprimer_Click(object sender, EventArgs e)
        {
            
        }
    }
}

