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
    public partial class ChangeNippleGroup : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        int idGroup;

        public int IdGroup
        {
            get { return idGroup; }
            set { idGroup = value; }
        }

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        public ChangeNippleGroup(int _idGroup,FenPrincipal _fen)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.ChangeNippleGroup", typeof(ChangeNippleGroup).Assembly);
            
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            IdGroup = _idGroup;
            Fen = _fen;
        }

        private void ChangeNippleGroup_Load(object sender, EventArgs e)
        {
            RefreshGrid();
            RefreshGridTransponder();
            AfficherTexte();
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.LListe.Text = RM.GetString("LListe");
            this.bEnreg.Text = RM.GetString("bEnreg");

            dataGridViewNipple.Columns["ColMach"].HeaderText = RM.GetString("ColMach");
            dataGridViewNipple.Columns["ColComp"].HeaderText = RM.GetString("ColComp");
            dataGridViewNipple.Columns["ColNipple"].HeaderText = RM.GetString("ColNipple");
            dataGridViewNipple.Columns["ColIdNipple"].HeaderText = RM.GetString("ColIdNipple");
        }

        private void RefreshGrid()
        {
            try
            {
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();

                dataGridViewNipple.Rows.Clear();
                taGroup.SelectByID(dtGroup, IdGroup);
                taNipple.SelectAllActiveZeroGroup(dtNipple);
                foreach (DataRow dr in dtNipple)
                {
                    if (dr["LubricantsID"].ToString().Equals(dtGroup[0].NumLubrifiant.ToString())  && dr["MachineStatus"].ToString().Equals(dtGroup[0].EtatMachine))
                    {
                        taComp.FillBy1(dtComp, Convert.ToInt32(dr["ComponentID"].ToString()));
                        string[] split = dtGroup[0].ListeNumMachine.Split(';');
                        foreach (string str in split)
                        {
                            if (str.Equals(dtComp[0].MachineryID.ToString()))
                            {
                                string[] row = new string[] { "False", "", "", "", dr["TransponderID"].ToString() };
                                dataGridViewNipple.Rows.Add(row);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void RefreshGridTransponder()
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
            {
                //Recherche du nipple
                taNipple.SelectByIDNipple(dtNipple, Convert.ToInt32(dataGridViewNipple["ColIdNipple", i].Value.ToString()));
                dataGridViewNipple["ColNipple", i].Value = dtNipple[0].TransponderName;
                //Recherche composants
                
                foreach (DataRow dr in dtComponent)
                {
                    if (dr["ComponentID"].ToString().Equals(dtNipple[0].ComponentID.ToString()))
                    {
                        Nom = dr["ComponentName"].ToString();
                    }
                }
                dataGridViewNipple["ColComp", i].Value = Nom.ToString();

                //Recherche Nom machine
                taComponent2.FillBy1(dtComponent2, Convert.ToInt32(dtNipple[0].ComponentID.ToString()));
                foreach (DataRow dr in dtComponent2)
                {
                    tmp2 = dr["MachineryID"].ToString();
                }
                taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                foreach (DataRow dr in dtMachine)
                {
                    dataGridViewNipple["ColMach", i].Value = dr["MachineName"].ToString();
                }

            }
        }

        private void bEnreg_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();

            var res = MessageBox.Show(RM.GetString("AddNipple"), RM.GetString("Information"), MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (res.Equals(DialogResult.Yes))
            {
                for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
                {
                    if (dataGridViewNipple.Rows[i].Cells[0].Value.Equals(true))
                    {
                        taNipple.UpdateGroupID(IdGroup, Convert.ToInt32(dataGridViewNipple["ColIdNipple", i].Value.ToString()));
                    }
                }
            }

            MessageBox.Show(RM.GetString("SaveFinish"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            Fen.RefreshTreeViewGroupAndSelectGroup(IdGroup.ToString());
            this.Close();
        }

        private void bActiverConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
            {
                dataGridViewNipple["ColSelect", i].Value = true;
            }
        }

        private void bDesactiveConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridViewNipple.Rows.Count; i++)
            {
                dataGridViewNipple["ColSelect", i].Value = false ;
            }
        }
    }
}

