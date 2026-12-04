using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZedGraph;
using System.Threading;
using System.Globalization;

namespace Project_Mint
{
    public partial class RapportConsommations : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public RapportConsommations()
        {
            flag = false;
            InitializeComponent();
        }
        public bool flag;

        private void RapportConsommations_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            RM = new System.Resources.ResourceManager("Project_Mint.RapportConsommations", typeof(RapportConsommations).Assembly);
            
            SetDate();
            
            LoadGraphCons();
            flag = true;
            AfficherTexte();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LMois.Text = RM.GetString("LMois");
            this.BImprimer.Text = RM.GetString("BImprimer");
            this.LListe.Text = RM.GetString("LListe");
            this.bSearch.Text = RM.GetString("bSearch");
        }

        private void SetDate()
        {
            try
            {
                cbbAnnee.Items.Clear();
                for (int i = 0; i < Convert.ToInt32(DateTime.Now.Year.ToString().Substring(2,2)); i++)
                {
                    cbbAnnee.Items.Add(2001 + i);
                }

                cbbAnnee.Text = DateTime.Now.Year.ToString();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        

        public void LoadGraphCons()
        {
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            Dictionary<string, string> ListOp = new Dictionary<string, string>();
            List<PieItem> ListItem = new List<PieItem>();
            PieItem tmp = null;
            //bool found = false, add = true ;
            //string[] split = null;
            GraphPane myPane = GraphCons.GraphPane;

            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();


            // Set the Titles
            taConfig.Fill(dtConfig);
            myPane.XAxis.Title.Text = RM.GetString("Date");
            myPane.YAxis.Title.Text = RM.GetString("Consom") +"(" + dtConfig[0].GreaseUnity.ToString() +")";

            // Make up some random data points

            string[] labels = { RM.GetString("1"), RM.GetString("2"), RM.GetString("3"), 
                      RM.GetString("4"), RM.GetString("5"),RM.GetString("6"),RM.GetString("7"),RM.GetString("8"),RM.GetString("9"),RM.GetString("10"),RM.GetString("11"),RM.GetString("12")};
            double[] y = new double[12];

            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-01-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-01-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[0] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[0] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-02-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-02-28"), Convert.ToInt32(listMachines.SelectedValue));
            //y[1] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[1] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-03-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-03-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[2] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[2] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-04-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-04-30"), Convert.ToInt32(listMachines.SelectedValue));
            //y[3] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[3] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-05-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-05-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[4] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[4] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-06-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-06-30"), Convert.ToInt32(listMachines.SelectedValue));
            //y[5] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[5] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-07-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-07-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[6] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[6] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-08-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-08-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[7] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[7] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-09-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-09-30"), Convert.ToInt32(listMachines.SelectedValue));
            //y[8] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[8] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-10-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-10-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[9] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[9] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-11-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-11-30"), Convert.ToInt32(listMachines.SelectedValue));
            //y[10] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[10] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }
            taHist.SelectByDateIdMach(dtHist, Convert.ToDateTime($"{cbbAnnee.Text}-12-01 00:00:00"), Convert.ToDateTime($"{cbbAnnee.Text}-12-31"), Convert.ToInt32(listMachines.SelectedValue));
            //y[11] = dtHist.Count;
            foreach (DataRow dr in dtHist)
            {
                y[11] += Convert.ToDouble(dr["QtyInjected"].ToString());
            }

            BarItem myBar = myPane.AddBar(RM.GetString("Consom"), null, y,
                                               Color.Red);
            myBar.Bar.Fill = new Fill(Color.Red, Color.White,
                                                        Color.Red);


            myPane.XAxis.Type = AxisType.Ordinal;
            // Set the XAxis labels
            myPane.XAxis.Scale.TextLabels = labels;
            // Set the XAxis to Text type
            myPane.XAxis.Type = AxisType.Text;
            // Fill the Axis and Pane backgrounds
            myPane.Chart.Fill = new Fill(Color.White,
                  Color.FromArgb(255, 255, 166), 90F);
            myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));
            // Calculate the Axis Scale Ranges
            GraphCons.AxisChange();
            GraphCons.Refresh();

        }

        private void RapportConsommations_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportCons");
        }

        private void cbbAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            if (flag.Equals(true))
                LoadGraphCons();
            GraphCons.Refresh();
        }


    }
}

