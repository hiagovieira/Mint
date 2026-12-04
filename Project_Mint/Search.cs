using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace Project_Mint
{
    public partial class Search : Form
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

        public Search(FenPrincipal _fen)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.Search", typeof(Search).Assembly);
            
            InitializeComponent();
            Fen = _fen;
        }

        private void Search_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.HISTORY_SEARCH' table. You can move, or remove it, as needed.
            this.hISTORY_SEARCHTableAdapter.Fill(this.mINTDataSet.HISTORY_SEARCH);
            cbbSearch.Text = "";
            AfficherTexte();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");
            this.LSearch.Text = RM.GetString("LSearch");
            this.bSearch.Text = RM.GetString("bSearch");
            this.bCancel.Text = RM.GetString("bCancel");
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter();
            MINTDataSet.HISTORY_SEARCHDataTable dtHist = new MINTDataSet.HISTORY_SEARCHDataTable();

            //Sauvegarde de la recherche
            taHist.Fill(dtHist);
            if (dtHist.Count > 10)
            {
                //Supprimer la recherche plus ancienne
                taHist.DeleteMINDate();
                if (CheckExistHistorySearch(cbbSearch.Text).Equals(false))
                    taHist.Insert(cbbSearch.Text, DateTime.Now);
            }
            else
            {
                if (CheckExistHistorySearch(cbbSearch.Text).Equals(false))
                    taHist.Insert(cbbSearch.Text, DateTime.Now);
            }
            //this.hISTORY_SEARCHTableAdapter.Fill(this.mINTDataSet.HISTORY_SEARCH);
            
            //Recherche dans treeview
            Fen.SearchNode(cbbSearch.Text);
            //this.Close();
        }

        private bool CheckExistHistorySearch(string txt)
        {
            MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter();
            MINTDataSet.HISTORY_SEARCHDataTable dtHist = new MINTDataSet.HISTORY_SEARCHDataTable();
            taHist.SelectByText(dtHist, txt);
            if (dtHist.Count > 0)
                return true;
            else
                return false;
        }

        private void Search_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Search");
        }
    }
}

