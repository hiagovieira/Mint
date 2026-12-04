using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZedGraph;
using Project_Mint.Data;
using System.Globalization;

namespace Project_Mint
{
    public partial class Statistic : Form
    {
        #region data
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        GraphPane myPane;
        Dictionary<int, string> tabIndex;

        Users currentUser = null;
        
        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        #endregion

        public Statistic(Users u,FenPrincipal _fen)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.Statistic", typeof(Statistic).Assembly);
            
            InitializeComponent();
            tabIndex = new Dictionary<int, string>();
            CurrentUser = u;
            Fen = _fen;
            AfficherTexte();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.grbLegend.Text = RM.GetString("grbLegend");
            this.LMachOK.Text = RM.GetString("LMachOK");
            this.LError.Text = RM.GetString("LError");
            this.LListe.Text = RM.GetString("LListe");
            this.LTitleError.Text = RM.GetString("LTitleError");
            this.LMachOK.Text = RM.GetString("LMachOK");
        }
        private void Statistic_Load(object sender, EventArgs e)
        {
            ListErreurSite.Items.Clear();
            tabIndex = new Dictionary<int, string>();
            CreateGraph_GradientByZBars(GraphGroupe);
        }

        private void CreateGraph_GradientByZBars(ZedGraphControl z1)
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            //List<string> labels;
            myPane = z1.GraphPane;
            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();
            myPane.Title.Text = "";
            myPane.XAxis.Title.Text = "";
            myPane.YAxis.Title.Text = "";
            z1.GraphPane.Legend.IsVisible = false;
            z1.GraphPane.Border.IsVisible = false;
            z1.GraphPane.XAxis.IsVisible = false;
            z1.GraphPane.YAxis.IsVisible = false;

            PointPairList list = new PointPairList();
            Random rand = new Random();

            taMach.Fill(dtMach);
            double cpt=0;
            foreach (DataRow dr in dtMach)
            {
                if (CheckMachine(Convert.ToInt32(dr["MachineID"].ToString())).Equals(true))
                {
                    list.Add(cpt + 1, 1, 1, dr["MachineID"].ToString());
                    tabIndex.Add((int)cpt, dr["MachineID"].ToString() );
                }
                else
                {
                    list.Add(cpt + 1, 1, 0, dr["MachineID"].ToString());
                    tabIndex.Add((int)cpt, dr["MachineID"].ToString());
                }
                cpt += 1;
            }
            //labels = new List<string>();
            
            BarItem myCurve = myPane.AddBar("Machines", list, Color.Blue);

            Color[] colors = { Color.Red, Color.Green };
            myCurve.Bar.Fill = new Fill(colors);
            myCurve.Bar.Fill.Type = FillType.GradientByZ;

            myCurve.Bar.Fill.RangeMin = 0;
            myCurve.Bar.Fill.RangeMax = 1;

            myPane.Chart.Fill = new Fill(Color.White, Color.FromArgb(220, 220, 255), 45);
            myPane.Fill = new Fill(Color.White, Color.FromArgb(255, 255, 225), 45);
            // Tell ZedGraph to calculate the axis ranges
            z1.AxisChange();

            // Create TextObj's to provide labels for each bar
            //myPane.XAxis.Scale.TextLabels = labels.ToArray();
            //BarItem.CreateBarLabels(myPane, true, "f0");
        }

        private void Statistic_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Statistic");
        }

        private void GraphGroupe_MouseClick(object sender, MouseEventArgs e)
        {
            CurveItem dragCurve;
            int dragIndex;
            
            PointF mousePt = new PointF( e.X, e.Y );
            myPane.FindNearestPoint(mousePt, out dragCurve, out dragIndex);

            ListErreurSite.Items.Clear();
            LTitleError.Text = "";
            foreach (KeyValuePair<int, string> kvp in tabIndex)
            {
                if (kvp.Key.Equals(dragIndex))
                    ShowErrorFromMachine(Convert.ToInt32(kvp.Value.ToString()));
            }
        }

        private void ShowErrorFromMachine(int _IdMach)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();

            string[] msg = null;
            List<string> listMsg = new List<string>();
            int idTrans = -1;
            string name = string.Empty;

            ListErreurSite.Items.Clear();
            taMach.FillBy2(dtMach, _IdMach);
            LTitleError.Text = RM.GetString("ListeAnomalie") +dtMach[0].MachineName + " (" + dtMach[0].MachineID + ")";
            taComp.FindByIDMachine(dtComp, _IdMach);
            foreach (DataRow dr in dtComp)
            {
                taTransponder.SelectByCompID(dtTransponder, Convert.ToInt32(dr["ComponentID"].ToString()));
                foreach (DataRow dr2 in dtTransponder)
                {
                    listMsg.Clear();
                    idTrans = Convert.ToInt32(dr2["TransponderID"].ToString());
                    name = dr2["TransponderName"].ToString();
                    if (dr2["RoadsID"].ToString().Equals("0"))
                        listMsg.Add(RM.GetString("NoGroup"));
                    if (dr2["GreaseQuantity"].ToString().Equals("0"))
                        listMsg.Add(RM.GetString("NoQty"));
                    if (dr2["Interval"].ToString().Equals("0"))
                        listMsg.Add(RM.GetString("NoInterval"));
                    if(dr2["IntervalTolerance"].ToString().Equals(""))
                        listMsg.Add(RM.GetString("NoTolInterval"));
                    if(dr2["RefPressure"].ToString().Equals("0"))
                        listMsg.Add(RM.GetString("NoRefPress"));
                    string tmp=string.Empty;
                    foreach (string str in listMsg)
                    {
                        tmp = tmp + str + " - ";
                    }
                    if (!tmp.Equals(string.Empty))
                    {
                        ListErreurSite.Items.Add(idTrans.ToString() +" - "+ name + " - " + tmp);                        
                    }
                }
            }           
        }


        private bool CheckMachine(int _IdMach)
        {

            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            bool check = true;

            taComp.FindByIDMachine(dtComp, _IdMach);
            foreach (DataRow dr in dtComp)
            {
                taTransponder.SelectByCompID(dtTransponder, Convert.ToInt32(dr["ComponentID"].ToString()));
                foreach (DataRow dr2 in dtTransponder)
                {
                    if (dr2["RoadsID"].ToString().Equals("0") || dr2["GreaseQuantity"].ToString().Equals("0") || dr2["Interval"].ToString().Equals("0") || dr2["IntervalTolerance"].ToString().Equals("") || dr2["RefPressure"].ToString().Equals("0"))
                    {
                        check = false;
                        break;                        
                    }
                }
            }

            return check;
        }

        private void ListErreurSite_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                string file = ListErreurSite.SelectedItem.ToString();
                string[] split = file.Split('-');

                Fen.OpenNippleWithId(Convert.ToInt32(split[0].ToString()));
            }
            catch (Exception ex)
            { MessageBox.Show(ex.ToString()); }
        }

        private void Statistic_Enter(object sender, EventArgs e)
        {
            ListErreurSite.Items.Clear();
            tabIndex = new Dictionary<int, string>();
            CreateGraph_GradientByZBars(GraphGroupe);
        }

    }
}

