using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using Project_Mint.Data;

namespace Project_Mint
{
    public partial class ReportIndex : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public RapportMensuel FenChartM;
        public RapportConsommations FenChartC;
        public RapportNbrAnomalies FenChartA;
        public ReportTournee FenChartT;
        public ReportCalibration FenCalib;
        public RapportNipple FenNipple;
        public Analyse FenAnalyse;

        Users currentUser = null;
        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }

        public ReportIndex(FenPrincipal _fen)
        {
            InitializeComponent();
            RM = new System.Resources.ResourceManager("Project_Mint.ReportIndex", typeof(ReportIndex).Assembly);
            AfficherTexte();
            Fen = _fen;
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.LRapportMens.Text = RM.GetString("LRapportMens");
            this.LRapportCons.Text = RM.GetString("LRapportCons");
            this.LRapportAnom.Text = RM.GetString("LRapportAnom");
            this.LRapportData.Text = RM.GetString("LRapportData");
            this.LRapportCalib.Text = RM.GetString("LRapportCalib");
            this.LAnalyse.Text = RM.GetString("LAnalyse");
            
        }

        private void ReportIndex_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportIndex");
        }

        private void bReportMensuel_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            if (FenPrincipal.listFen.Contains("RapportMensuel"))
            {//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenChartM.Focus();
                //FenChartM.WindowState = FormWindowState.Maximized;
            }
            else
            {
                FenChartM = new RapportMensuel();
                //FenChartM.WindowState = FormWindowState.Maximized;
                FenChartM.MdiParent = Fen;
                FenChartM.WindowState = FormWindowState.Maximized;
                FenChartM.Show();
                FenPrincipal.listFen.Add("RapportMensuel");
            }
        }

        private void bRapportCons_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            if (FenPrincipal.listFen.Contains("RapportCons"))
            {// MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenChartC.Focus();
                //FenChartC.WindowState = FormWindowState.Maximized;
            }
            else
            {
                FenChartC = new RapportConsommations();
                //FenChartC.WindowState = FormWindowState.Maximized;
                FenChartC.MdiParent = Fen;
                FenChartC.WindowState = FormWindowState.Maximized;
                FenChartC.Show();
                FenPrincipal.listFen.Add("RapportCons");
            }
        }

        private void bRapportAnomalie_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            if (FenPrincipal.listFen.Contains("RapportAnomalies"))
            {//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenChartA.Focus();
                //FenChartA.WindowState = FormWindowState.Maximized;
            }
            else
            {
                FenChartA = new RapportNbrAnomalies();
                //FenChartA.WindowState = FormWindowState.Maximized;
                FenChartA.MdiParent = Fen;
                FenChartA.WindowState = FormWindowState.Maximized;
                FenChartA.Show();
                FenPrincipal.listFen.Add("RapportAnomalies");
            }
        }

        private void bRapportTournee_Click(object sender, EventArgs e)
        {

            FenPrincipal.FlagChangeEvent = true;
            if (FenPrincipal.listFen.Contains("RapportTournee"))
            {//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenChartT.Focus();
                //FenChartT.WindowState = FormWindowState.Maximized;
            }
            else
            {
                FenChartT = new ReportTournee();
                //FenChartT.WindowState = FormWindowState.Maximized;
               // FenChartT.Show();
                FenPrincipal.listFen.Add("RapportTournee");
                FenChartT.MdiParent = Fen;
                FenChartT.WindowState = FormWindowState.Maximized;
                FenChartT.Show();
            }
        }

        private void bRapportCalib_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            if (FenPrincipal.listFen.Contains("RapportCalib"))
            {
                FenCalib.Focus();
                //FenCalib.WindowState = FormWindowState.Maximized;
            }
            else
            {
                FenCalib = new ReportCalibration();
                //FenCalib.WindowState = FormWindowState.Maximized;
                FenCalib.MdiParent = Fen;
                FenCalib.WindowState = FormWindowState.Maximized;
                FenCalib.Show();
                FenPrincipal.listFen.Add("RapportCalib");
            }
        }

        private void bReportNipple_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            if (FenPrincipal.listFen.Contains("RapportAnalyse"))
            {
                FenAnalyse.Focus();
            }
            else
            {
                FenAnalyse = new Analyse();
                //FenAnalyse.WindowState = FormWindowState.Maximized;
                FenAnalyse.MdiParent = Fen;
                FenAnalyse.WindowState = FormWindowState.Maximized;
                FenAnalyse.Show();
                FenPrincipal.listFen.Add("RapportAnalyse");
            }
        }

        //private void bReportNipple_Click(object sender, EventArgs e)
        //{
        //    FenPrincipal.FlagChangeEvent = true;
        //    if (FenPrincipal.listFen.Contains("RapportNipple"))
        //    {
        //        FenNipple.Focus();
        //        FenNipple.WindowState = FormWindowState.Maximized;
        //    }
        //    else
        //    {
        //        FenNipple = new RapportNipple();
        //        FenNipple.WindowState = FormWindowState.Maximized;
        //        FenNipple.Show();
        //        FenPrincipal.listFen.Add("RapportNipple");
        //    }
        //}

       


    }
}

