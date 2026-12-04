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
    public partial class RapportNbrAnomalies : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");
        public RapportNbrAnomalies()
        {
            InitializeComponent();
        }

        private void RapportNbrAnomalies_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            RM = new System.Resources.ResourceManager("Project_Mint.RapportNbrAnomalies", typeof(RapportNbrAnomalies).Assembly);
            
            SetDate();
            LoadMonthDays();
           // LoadGraphBar();
            AfficherTexte();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LAnnee.Text = RM.GetString("LAnnee");
            this.BImprimer.Text = RM.GetString("BImprimer");
            this.tabPage1.Text = RM.GetString("tabPage1");
            this.tabPage2.Text = RM.GetString("tabPage2");
            this.lListe.Text = RM.GetString("lListe");
            this.bSearch.Text = RM.GetString("bSearch");
            this.lAnneeAnomalie.Text = RM.GetString("lAnneeAnomalie");
            this.lMoisAnomalies.Text = RM.GetString("lMoisAnomalies");
        }

        private void SetDate()
        {
            try
            {
                cbbAnnee.Items.Clear();
                cbbAnnee2.Items.Clear();
                for (int i = 0; i < Convert.ToInt32(DateTime.Now.Year.ToString().Substring(2, 2)); i++)
                {
                    cbbAnnee.Items.Add(2001 + i);
                    cbbAnnee2.Items.Add(2001 + i);
                }

                cbbAnnee.Text = DateTime.Now.Year.ToString();
                cbbAnnee2.Text = DateTime.Now.Year.ToString();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void LoadGraphBar()
        {
            GraphPane myPane = GraphNbrAnomalies.GraphPane;
            if (!myPane.CurveList.Count.Equals(0))
                myPane.CurveList.Clear();
            // Set the titles and axis labels
            myPane.Title.Text = RM.GetString("GraphTitle");
            myPane.XAxis.Title.Text = RM.GetString("XTitle");
            myPane.YAxis.Title.Text = RM.GetString("YTitle");

            MINTDataSetTableAdapters.HISTORYTableAdapter taHistory = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHistory = new MINTDataSet.HISTORYDataTable();

            string[] labels = { RM.GetString("1"), RM.GetString("2"), RM.GetString("3"), 
                      RM.GetString("4"), RM.GetString("5"),RM.GetString("6"),RM.GetString("7"),RM.GetString("8"),RM.GetString("9"),RM.GetString("10"),RM.GetString("11"),RM.GetString("12")};
            double[] y = new double[12];

            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/01/" + cbbAnnee.Text), Convert.ToDateTime("31/01/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[0] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/02/" + cbbAnnee.Text), Convert.ToDateTime("28/02/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[1] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/03/" + cbbAnnee.Text), Convert.ToDateTime("31/03/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[2] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/04/" + cbbAnnee.Text), Convert.ToDateTime("30/04/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[3] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/05/" + cbbAnnee.Text), Convert.ToDateTime("31/05/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[4] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/06/" + cbbAnnee.Text), Convert.ToDateTime("30/06/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[5] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/07/" + cbbAnnee.Text), Convert.ToDateTime("31/07/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[6] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/08/" + cbbAnnee.Text), Convert.ToDateTime("31/08/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[7] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/09/" + cbbAnnee.Text), Convert.ToDateTime("30/09/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[8] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/10/" + cbbAnnee.Text), Convert.ToDateTime("31/10/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[9] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/11/" + cbbAnnee.Text), Convert.ToDateTime("30/11/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[10] = dtHistory.Count;
            taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/12/" + cbbAnnee.Text), Convert.ToDateTime("31/12/" + cbbAnnee.Text), Convert.ToInt32(listMachines.SelectedValue));
            y[11] = dtHistory.Count;



            BarItem myBar = myPane.AddBar(RM.GetString("NbrAnomalies"), null, y,
                                               Color.Red);
            myBar.Bar.Fill = new Fill(Color.Red, Color.White,
                                                        Color.Red);

            // Draw the X tics between the labels instead of 
            // at the labels
            //myPane.XAxis.MajorTic.IsBetweenLabels = true;
            myPane.XAxis.Type = AxisType.Ordinal;
            // Set the XAxis labels
            myPane.XAxis.Scale.TextLabels = labels;
            // Set the XAxis to Text type
            myPane.XAxis.Type = AxisType.Text;

            // Fill the Axis and Pane backgrounds
            myPane.Chart.Fill = new Fill(Color.White,
                  Color.FromArgb(255, 255, 166), 90F);
            myPane.Fill = new Fill(Color.FromArgb(250, 250, 255));

            // Tell ZedGraph to refigure the
            // axes since the data have changed
            GraphNbrAnomalies.AxisChange();
            GraphNbrAnomalies.Refresh();
        }

        private void RapportNbrAnomalies_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportAnomalies");
        }

        private void cbbAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        public void LoadMonthDays()
        {
            cbbMois.Items.Clear();
            cbbMois.Items.Add(RM.GetString("1"));
            cbbMois.Items.Add(RM.GetString("2"));
            cbbMois.Items.Add(RM.GetString("3"));
            cbbMois.Items.Add(RM.GetString("4"));
            cbbMois.Items.Add(RM.GetString("5"));
            cbbMois.Items.Add(RM.GetString("6"));
            cbbMois.Items.Add(RM.GetString("7"));
            cbbMois.Items.Add(RM.GetString("8"));
            cbbMois.Items.Add(RM.GetString("9"));
            cbbMois.Items.Add(RM.GetString("10"));
            cbbMois.Items.Add(RM.GetString("11"));
            cbbMois.Items.Add(RM.GetString("12"));

        }

        public void LoadGraphAnomalies()
        {
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHistory = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHistory = new MINTDataSet.HISTORYDataTable();
                GraphPane myPane = GraphTypeAnomalies.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();
                // Set the GraphPane title
                myPane.Title.Text = RM.GetString("DetailsAnomalies");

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

                
                taHistory.SelectByDateMachAnomalie(dtHistory, Convert.ToDateTime("01/" + (cbbMois.SelectedIndex + 1) + "/" + cbbAnnee2.Text), Convert.ToDateTime(DateTime.DaysInMonth(Convert.ToInt32(cbbAnnee2.Text), cbbMois.SelectedIndex + 1) + "/" + (cbbMois.SelectedIndex + 1) + "/" + cbbAnnee2.Text), Convert.ToInt32(listMachines.SelectedValue));
                
                int Err1 = 0, Err2 = 0, Err3 = 0, Err4 = 0, Err5 = 0, Err6 = 0, Err7 = 0, Fuite = 0, Bouch = 0;
                foreach (DataRow dr in dtHistory)
                {
                    if (Convert.ToDecimal(dr["QtyFuite"].ToString()) > 0)
                        Fuite += 1;
                    if (Convert.ToDecimal(dr["QtyBouchon"].ToString()) > 0)
                        Bouch += 1;
                    if (dr["Remarque"].ToString().Equals("Graissage hors tournée"))
                        Err1 += 1;
                    if (dr["Remarque"].ToString().Equals("Graisse incomp./Hors tournée"))
                        Err2 += 1;
                    if (dr["Remarque"].ToString().Equals("Absence de tag/Hors tournée"))
                        Err3 += 1;
                    if (dr["Remarque"].ToString().Equals("Graisse incomp./Absence de tag/Hors tournée"))
                        Err4 += 1;
                    if (dr["Remarque"].ToString().Equals("Absence de tag"))
                        Err5 += 1;
                    if (dr["Remarque"].ToString().Equals("Graisse incomp./Absence de tag"))
                        Err6 += 1;
                    if (dr["Remarque"].ToString().Equals("Graissage dans le vide/Pas RFID installé"))
                        Err7 += 1;
                }

                if (Fuite > 0)
                    myPane.AddPieSlice(Fuite, Color.Violet, Color.White, 45f, 0, "Fuite : " + Fuite);
                if (Bouch > 0)
                    myPane.AddPieSlice(Bouch, Color.Tan, Color.White, 45f, 0, "Bouchon : " + Bouch);
                if (Err1 > 0)
                    myPane.AddPieSlice(Err1, Color.Blue, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graissage hors tournée : ", "Lubrificação fora de rota: ") + Err1);
                if (Err2 > 0)
                    myPane.AddPieSlice(Err2, Color.Beige, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graisse incomp./Hors tournée : ", "Graxa incompatível/Fora de rota: ") + Err2);
                if (Err3 > 0)
                    myPane.AddPieSlice(Err3, Color.Brown, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Absence de tag/Hors tournée : ", "Ausência de tag/Fora de rota: ") + Err3);
                if (Err4 > 0)
                    myPane.AddPieSlice(Err4, Color.Cyan, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graisse incomp./Absence de tag/Hors tournée : ", "Graxa incompatível/Ausência de tag/Fora de rota: ") + Err4);
                if (Err5 > 0)
                    myPane.AddPieSlice(Err5, Color.DarkGreen, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Absence de tag : ", "Ausência de tag: ") + Err5);
                if (Err6 > 0)
                    myPane.AddPieSlice(Err6, Color.Gold, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graisse incomp./Absence de tag : ", "Graxa incompatível/Ausência de tag: ") + Err6);
                if (Err7 > 0)
                    myPane.AddPieSlice(Err7, Color.Yellow, Color.White, 45f, 0, Project_Mint.Data.UiTranslation.Text("Graissage dans le vide/Pas RFID installé : ", "Lubrificação no vazio/Ausência de RFID: ") + Err7);

                // Calculate the Axis Scale Ranges
                GraphTypeAnomalies.AxisChange();
                GraphTypeAnomalies.Refresh();
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Veuillez spécifier une date correcte.", "Informe uma data válida.")); }
        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            LoadGraphBar();            
            GraphNbrAnomalies.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadGraphAnomalies();
        }
    }
}

