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
    public partial class DetailGraph : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");


        private double[] tab;

        public double[] Tab
        {
            get { return tab; }
            set { tab = value; }
        }

        private double[] tabAnom;

        public double[] TabAnom
        {
            get { return tabAnom; }
            set { tabAnom = value; }
        }

        private string planifName;

        public string PlanifName
        {
            get { return planifName; }
            set { planifName = value; }
        }

        public DetailGraph(double[] _tab,double[] _tabAnom,string _PlanifName)
        {
            InitializeComponent();
            RM = new System.Resources.ResourceManager("Project_Mint.DetailGraph", typeof(DetailGraph).Assembly);
            Tab = _tab;
            TabAnom = _tabAnom;
            LoadEffOubli();
            LoadGraphAnomalies();
            PlanifName = _PlanifName;
            lTitle.Text = PlanifName;
        }

        public void LoadEffOubli()
        {
            try
            {
                GraphPane myPane = GraphEffOublie.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();
                // Set the GraphPane title
                myPane.Title.Text = RM.GetString("TradTitreEffOubli");  //"Nipples éffectués/oubliés";
                string TradNippleeffectues = RM.GetString("TradNippleeffectues");
                string TradNippleoublies = RM.GetString("TradNippleoublies");

                // Fill the pane background with a color gradient
                myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));
                // No fill for the chart background
                myPane.Chart.Fill.Type = FillType.None;

                // Set the legend to an arbitrary location
                myPane.Legend.Position = LegendPos.BottomFlushLeft;
                myPane.Legend.Location = new Location(0.95f, 0.15f, CoordType.PaneFraction,
                               AlignH.Right, AlignV.Top);
                myPane.Legend.FontSpec.Size = 10f;
                myPane.Legend.IsHStack = false;

                if (Tab[0] > 0)
                    myPane.AddPieSlice(Tab[0], Color.Green, Color.White, 45f, 0, TradNippleeffectues + Tab[0]);
                if (Tab[1] > 0)
                    myPane.AddPieSlice(Tab[1], Color.Red, Color.White, 45f, 0, TradNippleoublies + Tab[1]);

                
                // Calculate the Axis Scale Ranges
                GraphEffOublie.AxisChange();
                GraphEffOublie.Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        public void LoadGraphAnomalies()
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHistory = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHistory = new MINTDataSet.HISTORYDataTable();
                GraphPane myPane = GraphAnomalie.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();
                // Set the GraphPane title

                myPane.Title.Text = RM.GetString("TradTitre");
                string TradBouchon = RM.GetString("TradBouchon");
                string TradFuite = RM.GetString("TradFuite");
                string TradGraissagehorstournee = RM.GetString("TradGraissagehorstournee");
                string TradGraisseincompatible = RM.GetString("TradGraisseincompatible");
                string TradAbsencetag = RM.GetString("TradAbsencetag");
                string TradPeugraisse = RM.GetString("TradPeugraisse");
                string TradTropgraisse = RM.GetString("TradTropgraisse");
                string TradGraissagedansvide = RM.GetString("TradGraissagedansvide");
                //myPane.Title.Text = "Détails des anomalies";

                // Fill the pane background with a color gradient
                myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));
                // No fill for the chart background
                myPane.Chart.Fill.Type = FillType.None;

                // Set the legend to an arbitrary location
                myPane.Legend.Position = LegendPos.BottomFlushLeft;
                myPane.Legend.Location = new Location(0.95f, 0.15f, CoordType.PaneFraction,
                               AlignH.Right, AlignV.Top);
                myPane.Legend.FontSpec.Size = 10f;
                myPane.Legend.IsHStack = false;

                if (TabAnom[0] > 0)
                    myPane.AddPieSlice(TabAnom[0], Color.Violet, Color.White, 45f, 0, TradFuite + TabAnom[0]);
                if (TabAnom[1] > 0)
                    myPane.AddPieSlice(TabAnom[1], Color.Tan, Color.White, 45f, 0, TradBouchon + TabAnom[1]);
                if (TabAnom[2] > 0)
                    myPane.AddPieSlice(TabAnom[2], Color.Blue, Color.White, 45f, 0, TradGraissagehorstournee + TabAnom[2]);
                if (TabAnom[3] > 0)
                    myPane.AddPieSlice(TabAnom[3], Color.Beige, Color.White, 45f, 0, TradGraisseincompatible + TabAnom[3]);
                if (TabAnom[4] > 0)
                    myPane.AddPieSlice(TabAnom[4], Color.Brown, Color.White, 45f, 0, TradAbsencetag + TabAnom[4]);
                if (TabAnom[5] > 0)
                    myPane.AddPieSlice(TabAnom[5], Color.Cyan, Color.White, 45f, 0, TradPeugraisse + TabAnom[5]);
                if (TabAnom[6] > 0)
                    myPane.AddPieSlice(TabAnom[6], Color.DarkGreen, Color.White, 45f, 0, TradTropgraisse + TabAnom[6]);
                if (TabAnom[7] > 0)
                    myPane.AddPieSlice(TabAnom[7], Color.Gold, Color.White, 45f, 0, TradGraissagedansvide + TabAnom[7]);
                //if (TabAnom[8] > 0)
                //    myPane.AddPieSlice(TabAnom[8], Color.Yellow, Color.White, 45f, 0, "Graissage dans le vide/Pas RFID installé : " + TabAnom[8]);

                // Calculate the Axis Scale Ranges
                GraphAnomalie.AxisChange();
                GraphAnomalie.Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void DetailGraph_Load(object sender, EventArgs e)
        {

        }

        private void GraphEffOublie_Load(object sender, EventArgs e)
        {

        }
    }
}

