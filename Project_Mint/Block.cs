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
    public partial class Block : Form
    {
        #region data
        int numGroup;

        public int NumGroup
        {
            get { return numGroup; }
            set { numGroup = value; }
        }

        string drawing;

        public string Drawing
        {
            get { return drawing; }
            set { drawing = value; }
        }

        string firstFilling;

        public string FirstFilling
        {
            get { return firstFilling; }
            set { firstFilling = value; }
        }

        string nipple;

        public string Nipple
        {
            get { return nipple; }
            set { nipple = value; }
        }

        int lub;

        public int Lub
        {
            get { return lub; }
            set { lub = value; }
        }

        int comp;

        public int Comp
        {
            get { return comp; }
            set { comp = value; }
        }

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

        #endregion

        public Block(int _IdParent,string _LubName, string _CompName, string _Etat, string _NomMach,int _numGroup,string _nipple,string _drawing,string _firstFilling,int _lubNum,int _compNum,FenPrincipal _fen)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.Block", typeof(Block).Assembly);
            
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            TxtRFID.Text = _IdParent.ToString();
            TxtLub.Text = _LubName;
            TxtComp.Text = _CompName;
            TxtEtat.Text = _Etat;
            TxtNomMach.Text = _NomMach;
            NumGroup = _numGroup;
            Nipple = _nipple;
            Drawing = _drawing;
            FirstFilling = _firstFilling;
            Lub = _lubNum;
            Comp = _compNum;
            AfficherTexte();
            Fen = _fen;
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");
            this.LInfo.Text = RM.GetString("LInfo");
            this.LRFID.Text = RM.GetString("LRFID");
            this.LLubrifiant.Text = RM.GetString("LLubrifiant");
            this.LComponent.Text  = RM.GetString("LComponent");
            this.LEtatMachine .Text = RM.GetString("LEtatMachine");
            this.LNomMachine.Text  = RM.GetString("LNomMachine");
            this.LAjout.Text  = RM.GetString("LAjout");
            this.bEnreg.Text  = RM.GetString("bEnreg");
            this.bCancel .Text = RM.GetString("bCancel");

            //DataGrid
            dataGridViewNipple.Columns["Ref"].HeaderText = RM.GetString("GridRef");
            dataGridViewNipple.Columns["QtyGraisse"].HeaderText = RM.GetString("GridQtyGrease");
            dataGridViewNipple.Columns["IntervalGraisse"].HeaderText = RM.GetString("GridIntervalGrease");
            dataGridViewNipple.Columns["UnitInterval"].HeaderText = RM.GetString("GridUniteInterval");
            dataGridViewNipple.Columns["Tolerance"].HeaderText = RM.GetString("GridTolerance");
            dataGridViewNipple.Columns["ColNippleName"].HeaderText = RM.GetString("ColNippleName");
            dataGridViewNipple.Columns["ColTolPress"].HeaderText = RM.GetString("ColTolPress");
            dataGridViewNipple.Columns["ColTolGraisse"].HeaderText = RM.GetString("ColTolGraisse");
        }

        private void bEnreg_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            bool flag=false;

            for (int i = 0; i < dataGridViewNipple.Rows.Count-1; i++)
            {
                for (int j = 0; j < dataGridViewNipple.ColumnCount; j++)
                {
                    if (dataGridViewNipple.Rows[i].Cells[j].Value == null)
                        flag = true;
                }
            }
            if (flag.Equals(false))
            {
                try
                {
                    MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                    MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.BLOCKTableAdapter taBlock = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
                    

                    //tester si des blocs existe deja
                    int nbr = (int)taBlock.SelectCountFromIdParent(TxtRFID.Text);
                    taTransponder.SelectByIDNipple(dtTransponder,Convert.ToInt32(TxtRFID.Text));
                    string newRfid = dtTransponder[0].RFID;
                    string newName = dtTransponder[0].TransponderName;
                    string groupId = dtTransponder[0].RoadsID.ToString();
                    //newName = newName.Substring(0, newName.Length - 2);
                    if (nbr.Equals(0))
                        nbr = 2;
                    string[] newlyCreatedTransponderIds = new string[dataGridViewNipple.Rows.Count - 1];
                    string[] newlyCreatedTransponderNames = new string[dataGridViewNipple.Rows.Count - 1];
                    for (int i = 0; i < dataGridViewNipple.Rows.Count - 1; i++)
                    {

                        //taRFID.UpdateRFID();
                        //taRFID.Fill(dtRFID); 
                        string transponderName = "Bloc - " + dataGridViewNipple["ColNippleName", i].Value.ToString();
                        taTransponder.Insert(Drawing, Nipple, transponderName, 2, Convert.ToDouble(dataGridViewNipple["QtyGraisse", i].Value.ToString()), "cm³",
                            Convert.ToInt32(dataGridViewNipple["IntervalGraisse", i].Value.ToString()), dataGridViewNipple["UnitInterval", i].Value.ToString(),
                            Convert.ToInt32(dataGridViewNipple["Tolerance", i].Value.ToString()), FirstFilling.Equals("") ? 0 : Convert.ToDouble(FirstFilling), "", "ACTIVATED", Convert.ToDouble(dataGridViewNipple["Ref", i].Value.ToString()),
                            0, DateTime.Now, Lub, Convert.ToInt32(NumGroup), newRfid, Comp,
                            TxtEtat.Text, DateTime.Now, -1, Convert.ToInt32(dataGridViewNipple["ColTolGraisse", i].Value.ToString()), Convert.ToInt32(dataGridViewNipple["ColTolPress", i].Value.ToString()),255,
                             0 , 0); // DSO à modifier 02/02/2015 );
                        int maxId = (int)taTransponder.SelectMaxID();
                        taBlock.Insert(maxId.ToString() , TxtRFID.Text);
                        newlyCreatedTransponderIds[i] = maxId.ToString();
                        newlyCreatedTransponderNames[i] = transponderName;
                        nbr += 1;
                    }
                    Fen.AddNewlyCreatedTransponderUnderBlock(newlyCreatedTransponderIds, newlyCreatedTransponderNames, TxtRFID.Text, groupId);
                    MessageBox.Show(RM.GetString("Enreg"), RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.ToString()); }
            }
            else
                MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            this.Close();
        }

        private void Block_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Block");
        }

        private void dataGridViewNipple_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
        }
    }
}

