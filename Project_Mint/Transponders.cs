using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Project_Mint.Data;
using System.Globalization;
using System.Collections;
using ZedGraph;

namespace Project_Mint
{
    public partial class Transponders : Form
    {
        #region data
        #region Print member
        //StringFormat strFormat; //Used to format the grid rows.
        ArrayList arrColumnLefts = new ArrayList();//Used to save left coordinates of columns
        ArrayList arrColumnWidths = new ArrayList();//Used to save column widths
        //int iCellHeight = 0; //Used to get/set the datagridview cell height
        //int iTotalWidth = 0; //
        //int iRow = 0;//Used as counter
        //bool bFirstPage = false; //Used to check whether we are printing first page
        //bool bNewPage = false;// Used to check whether we are printing a new page
        //int iHeaderHeight = 0; //Used for the header height
        #endregion

        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        private decimal PressionMaxPrevValue = 0;
        private decimal PressionMinPrevValue = 0;

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        Users currentUser = null;
        int idNipple;

        public int IdNipple
        {
            get { return idNipple; }
            set { idNipple = value; }
        }

        public string tmpId;
        public string tmpRFID;
        public DateTime tmpDate;
        public string tmpType;
        public string tmpStatus;
        public string tmpLub;
        public string tmpComp;
        public string tmpEtatM;
        public string tmpNomM;
        public string tmpPressN;
        public string tmpRef;
        public string tmpQtyGr;
        public string tmpUnitGr;
        public string tmpInterGr;
        public string tmpUniteInter;
        public string tmpTol;
        public string tmpNumGr;
        public string tmpDraw;
        public string tmpFirstF;
        public string tmpComment;
        public string tmpNomNipple;
        public string tmpTolPression;
        public string tmpTolGraisse;
        public DateTime? tmpLastDate;
        public string tmpNumAnomalieFuite;
        public string tmpNumAnomalieBouchon;
        #endregion

        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }
        public bool showHistorique = true;
        public bool flagFirst;
        public Transponders(Users u,int _idNipple,int _mode,FenPrincipal _fen,int _IdComp)
        {
            flagFirst = true;
            InitializeComponent();
            // TODO: This line of code loads data into the 'mINTDataSet.COMPONENTS' table. You can move, or remove it, as needed.
            this.cOMPONENTSTableAdapter.Fill(this.mINTDataSet.COMPONENTS);

            RM = new System.Resources.ResourceManager("Project_Mint.Transponders", typeof(Transponders).Assembly);

            cbbStatus.Items.Clear();
            cbbStatus.Items.Add(RM.GetString("ComboACTIVATED"));
            cbbStatus.Items.Add(RM.GetString("ComboDISABLED"));

            CurrentUser = u;
            IdNipple = _idNipple;
            HideComponents();
            switch (_mode)
            {
                case 1:
                    EnableComponents();
                    break;
                case 2:
                    PushAdd(_IdComp);
                    break;
                case 3:
                    break;
                case 4:
                    PushDel();
                    break;
            }
            Fen = _fen;


        }



        private void Transponders_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.BLOCK' table. You can move, or remove it, as needed.
            this.bLOCKTableAdapter.Fill(this.mINTDataSet.BLOCK);
            // TODO: This line of code loads data into the 'mINTDataSet.GROUP_TRANSPONDERS' table. You can move, or remove it, as needed.
            this.gROUP_TRANSPONDERSTableAdapter.Fill(this.mINTDataSet.GROUP_TRANSPONDERS);
            
            // TODO: This line of code loads data into the 'mINTDataSet.NIPPLES' table. You can move, or remove it, as needed.
            this.nIPPLESTableAdapter.Fill(this.mINTDataSet.NIPPLES);
            // TODO: This line of code loads data into the 'mINTDataSet.TRANSPONDERS' table. You can move, or remove it, as needed.
            this.tRANSPONDERSTableAdapter.Fill(this.mINTDataSet.TRANSPONDERS);            
            // TODO: This line of code loads data into the 'mINTDataSet.LUBRICANTS' table. You can move, or remove it, as needed.
            this.lUBRICANTSTableAdapter.Fill(this.mINTDataSet.LUBRICANTS);
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            MINTDataSetTableAdapters.CONFIGTableAdapter taconfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            taconfig.Fill(dtConfig);
            if (dtConfig.Count > 0)
            {
                lUnity.Text = dtConfig[0].GreaseUnity.ToString();
                lTolUnit.Text = dtConfig[0].GreaseUnity.ToString();
            }
            else
            {
                lUnity.Text = "???";
                lTolUnit.Text = "???";
            }
            AfficherTexte();
            //if(dtgTransponder.Rows.Count>0)
            //    RefreshDataInfo(0);
            DetectUserRights();
            RefreshData(IdNipple);
            RefreshNippleImg();
        }

        //private void test()
        //{
        //    DisableComponents();
        //    TxtRFID.Enabled = true;
        //    TxtNomMachine.Enabled = true;
        //}

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["NippleAjout"].ToString().Equals("False"))
                    BAjouterTransponder.Enabled = false;
                if (dr["NippleSuppr"].ToString().Equals("False"))
                    BSupprimerTransponder.Enabled = false;
                if (dr["NippleModif"].ToString().Equals("False"))
                    BModifierTransponder.Enabled = false;
            }
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");
            this.LTransponderID.Text = RM.GetString("LTransponderID");
            this.LRFID.Text = RM.GetString("LRFID");
            this.LDateCreation.Text = RM.GetString("LDateCreation");
            this.LTypePoint.Text = RM.GetString("LTypePoint");
            this.LStatus.Text = RM.GetString("LStatus");
            this.LLubrifiant.Text = RM.GetString("LLubrifiant");
            this.LComponent.Text = RM.GetString("LComponent");
            this.LEtatMachine.Text = RM.GetString("LEtatMachine");
            this.LPression.Text = RM.GetString("LPression");
            this.LGreaseQty.Text = RM.GetString("LGreaseQty");
            this.LUnitInterval.Text = RM.GetString("LUnit");
            this.LInterval.Text = RM.GetString("LInterval");
            this.LTolerance.Text = RM.GetString("LTolerance");
            this.LJours.Text = RM.GetString("LJours");
            this.LNippleRef.Text = RM.GetString("LNippleRef");
            this.LDrawing.Text = RM.GetString("LDrawing");
            this.LFirstFilling.Text = RM.GetString("LFirstFilling");
            this.LComment.Text = RM.GetString("LComment");
            this.LFacultatif.Text = RM.GetString("LFacultatif");
            this.BAjouterTransponder.Text = RM.GetString("BAjouterTransponder");
            this.BSupprimerTransponder.Text = RM.GetString("BSupprimerTransponder");
            this.BModifierTransponder.Text = RM.GetString("BModifierTransponder");
            this.bokAjouter.Text = RM.GetString("Ok");
            this.BokModifier.Text = RM.GetString("Ok");
            this.bokSupprimer.Text = RM.GetString("Ok");
            this.bCancelAjout.Text = RM.GetString("Cancel");
            this.BCancelModif.Text = RM.GetString("Cancel");
            this.bCancelSupprimer.Text = RM.GetString("Cancel");
            this.LNomMachine.Text = RM.GetString("LNomMachine");
            this.LNomNipple.Text = RM.GetString("LNomTransponder");
            this.lDateLastGraissage.Text = RM.GetString("lDateLastGraissage");
            //this.numTolPress.Text = RM.GetString("LTolPression");
            //this.LBar.Text = RM.GetString("LBar");
            this.LTolGraisse.Text = RM.GetString("LTolGraisse");
            this.grpInfo.Text = RM.GetString("grpInfo");
            this.LNomNipple.Text = RM.GetString("LNomTransponder");
            this.tabPageHistorique.Text = RM.GetString("tabPageHistorique");
            this.tabPageGraphique.Text = RM.GetString("tabPageGraphique");
            this.LAnomalieFuite.Text = RM.GetString("LAnomalieFuite");
            this.LAnomalieBouchon.Text = RM.GetString("LAnomalieBouchon");
            this.LDateDu.Text = RM.GetString("LDateDu");
            this.LDateAu.Text = RM.GetString("LDateAu");
            this.LPressionMin.Text = RM.GetString("LPressionMin");
            this.LPressionMax.Text = RM.GetString("LPressionMax");

            tabPageQuant.Text = RM.GetString("tabPageQuant");
            tabPagePression.Text = RM.GetString("tabPagePression");
            tabPageAnomalies.Text = RM.GetString("tabPageAnomalies");
            cbbUniteInterval.Items.Clear();
            cbbUniteInterval.Items.Add(new ComboBoxItem(RM.GetString("LJours"),"Jour(s)"));
            cbbUniteInterval.Items.Add(new ComboBoxItem(RM.GetString("LSemaines"), "Semaine(s)"));
            cbbUniteInterval.Items.Add(new ComboBoxItem(RM.GetString("LMois"), "Mois"));
            cbbUniteInterval.Items.Add(new ComboBoxItem(RM.GetString("LAnnees"), "Année(s)"));

            labelDescComposantGraisseur.Text = RM.GetString("labelDescComposantGraisseur");

        }

        private void HideComponents()
        {
            bokAjouter.Visible = false;
            BokModifier.Visible = false;
            bokSupprimer.Visible = false;
            bCancelAjout.Visible = false;
            BCancelModif.Visible = false;
            bCancelSupprimer.Visible = false;
        }

        private void ShowComponents()
        {
            LTransponderID.Visible = true;
            LRFID.Visible = true;
            LDateCreation.Visible = true;
            LTypePoint.Visible = true;
            LStatus.Visible = true;
            LLubrifiant.Visible = true;
            LComponent.Visible = true;
            LPression.Visible = true;
            LGreaseQty.Visible = true;
            LInterval.Visible = true;
            LNippleRef.Visible = true;
            LDrawing.Visible = true;
            LFirstFilling.Visible = true;
            LComment.Visible = true;
            TxtIdTransponder.Visible = true;
            TxtRFID.Visible = true;
            TxtdateCreation.Visible = true;
            cbbTypePoint.Visible = true;
            cbbStatus.Visible = true;
            cbbLubrifiant.Visible = true;
            cbbComposant.Visible = true;
            TxtPressRef.Visible = true;
            TxtGreaseQty.Visible = true;
            numIntGraiss.Visible = true;
            numTolGr.Visible = true;
            numTolInt.Visible = true;
            numTolPress.Visible = true;
            LJours.Visible = true;
            LFacultatif.Visible = true;
            cbbUniteInterval.Visible = true;
            LTolerance.Visible = true;
            TxtDrawing.Visible = true;
            TxtFirstFilling.Visible = true;
            TxtComment.Visible = true;
            cbbNipple.Visible = true;
            pbNipple.Visible = true;
            cbbEtatMachine.Visible = true;
            LEtatMachine.Visible = true;
            txtNippleName.Visible = true;
            grpInfo.Visible = true;
            numAnomalieBouchon.Visible = true;
            numAnomalieFuite.Visible = true;
            TxtPressionMax.Visible = true;
            TxtPressionMin.Visible = true;
            DisableComponents();
        }

        private void EnableComponents()
        {
            cbbNipple.Enabled = false;
            TxtIdTransponder.Enabled = false;
            //TxtRFID.Enabled = false;
            TxtdateCreation.Enabled = false;
            cbbTypePoint.Enabled = false;
            cbbStatus.Enabled = false;
            cbbLubrifiant.Enabled = false;
            cbbComposant.Enabled = false;
            TxtPressRef.Enabled = false;
            TxtGreaseQty.Enabled = false;
            numTolPress.Enabled = false;
            numTolInt.Enabled = false;
            numTolGr.Enabled = false;
            numIntGraiss.Enabled = false;
            cbbUniteInterval.Enabled = false;
            TxtDrawing.Enabled = false;
            TxtFirstFilling.Enabled = false;
            TxtComment.Enabled = false;
            cbbEtatMachine.Enabled = false;
            txtNippleName.Enabled = false;
            numAnomalieBouchon.Enabled = false;
            numAnomalieFuite.Enabled = false;
            TxtPressionMax.Enabled = false;
            TxtPressionMin.Enabled = false;
            //grpInfo.Enabled = false;
        }

        private void DisableComponents()
        {
            cbbNipple.Enabled = true;
            TxtIdTransponder.Enabled = true;
            //TxtRFID.Enabled = true;
            TxtdateCreation.Enabled = true;
            cbbTypePoint.Enabled = true;
            cbbStatus.Enabled = true;
            cbbLubrifiant.Enabled = true;
            cbbComposant.Enabled = true;
            //TxtPressRef.Enabled = true;
            TxtGreaseQty.Enabled = true;
            //numTolPress.Enabled = true;
            numTolInt.Enabled = true;
            numTolGr.Enabled = true;
            numIntGraiss.Enabled = true;
            cbbUniteInterval.Enabled = true;
            TxtDrawing.Enabled = true;
            TxtFirstFilling.Enabled = true;
            TxtComment.Enabled = true;
            cbbEtatMachine.Enabled = true;
            txtNippleName.Enabled = true;
            numAnomalieBouchon.Enabled = true;
            numAnomalieFuite.Enabled = true;
            TxtPressionMax.Enabled = true;
            TxtPressionMin.Enabled = true;
            //grpInfo.Enabled = true;
        }

        private void ResetData()
        {
            TxtIdTransponder.Text = "";
            TxtRFID.Text = "";
            TxtdateCreation.Text = "";
            cbbTypePoint.SelectedItem = 0;
            cbbStatus.SelectedItem = 0;
            cbbLubrifiant.SelectedItem = 0;
            cbbComposant.SelectedItem = 0;
            cbbNipple.SelectedItem = 0;
            cbbEtatMachine.SelectedItem = 0;
            cbbUniteInterval.SelectedItem = 0;
            TxtPressRef.Text = "";
            TxtGreaseQty.Text = "";
            numIntGraiss.Value = 0;
            numTolGr.Value = 0;
            numTolInt.Value = 0;
            numTolPress.Text = "0";
            TxtDrawing.Text = "";
            TxtFirstFilling.Text = "";
            TxtComment.Text = "";
            dateTimePickerLast.Text = "";
            numAnomalieBouchon.Value = 0;
            numAnomalieFuite.Value = 0;
            TxtPressionMax.Text = "";
            TxtPressionMin.Text = "";
        }

        private void SetTmpData()
        {
            tmpComment = TxtComment.Text;
            tmpComp = cbbComposant.Text;
            tmpDate = TxtdateCreation.Value;
            tmpDraw = TxtDrawing.Text;
            tmpEtatM = cbbEtatMachine.Text;
            tmpFirstF = TxtFirstFilling.Text;
            tmpId = TxtIdTransponder.Text;
            tmpInterGr = numIntGraiss.Value.ToString();
            tmpLub = cbbLubrifiant.Text;
            tmpNomM = TxtNomMachine.Text;
            tmpNumGr = cbbNipple.Text;
            tmpQtyGr = TxtGreaseQty.Text;
            tmpRef = TxtPressRef.Text;
            tmpRFID = TxtRFID.Text;
            tmpStatus = cbbStatus.Text;
            tmpTol = numTolInt.Value.ToString();
            tmpType = cbbTypePoint.Text;
            tmpUniteInter = cbbUniteInterval.Text; //SelectedItem == null) ? "Jour(s)" : ((ComboBoxItem)cbbUniteInterval.SelectedItem).Value;
            tmpNomNipple = txtNippleName.Text;
            tmpTolGraisse = numTolGr.Value.ToString();
            tmpTolPression = numTolPress.Text;
            tmpLastDate = dateTimePickerLast.Value;
            tmpNumAnomalieBouchon = numAnomalieBouchon.Value.ToString();
            tmpNumAnomalieFuite = numAnomalieFuite.Value.ToString();

        }

        private void GetTmpData()
        {
            TxtComment.Text = tmpComment;
            cbbComposant.Text = tmpComp;
            TxtdateCreation.Value = tmpDate;
            TxtDrawing.Text = tmpDraw;
            cbbEtatMachine.Text = tmpEtatM;
            TxtFirstFilling.Text = tmpFirstF;
            TxtIdTransponder.Text = tmpId;
            numIntGraiss.Value = Convert.ToInt32(tmpInterGr);
            cbbLubrifiant.Text = tmpLub;
            TxtNomMachine.Text = tmpNomM;
            cbbNipple.Text = tmpNumGr;
            TxtGreaseQty.Text = tmpQtyGr;
            TxtPressRef.Text = tmpRef;
            TxtRFID.Text = tmpRFID;
            cbbStatus.Text = tmpStatus;
            numTolInt.Value = Convert.ToInt32(tmpTol);
            cbbTypePoint.Text = tmpType;
            cbbUniteInterval.Text = tmpUniteInter;
            txtNippleName.Text=tmpNomNipple;
            numTolGr.Value = Convert.ToInt32(tmpTolGraisse);
            numTolPress.Text = tmpTolPression;
            dateTimePickerLast.Value = Convert.ToDateTime(tmpLastDate);
            numAnomalieBouchon.Value = Convert.ToInt32(tmpNumAnomalieBouchon);
            numAnomalieFuite.Value = Convert.ToInt32(tmpNumAnomalieFuite);
        }

        private void bCancelAjout_Click(object sender, EventArgs e)
        {
            flagFirst = true;
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            EnableComponents();
            GetTmpData();
            ShowButtons();
        }

        private void bCancelSupprimer_Click(object sender, EventArgs e)
        {
            flagFirst = true;
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            ShowButtons();
        }

        private void BCancelModif_Click(object sender, EventArgs e)
        {
            flagFirst = true;
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            EnableComponents();
            GetTmpData();
            ShowButtons();
        }

        private void BokModifier_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            //Tester les champs vide
            if (CheckToleranceValue().Equals(false))
            {
                if (txtNippleName.Text != "" && TxtdateCreation.Value.ToString() != "" && txtNippleName.Text.Contains("/"))
                {
                    MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                    MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
                    MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
                    SetModifDate();
                    int TypePoint;
                    char TypePointPrefix;

                    if (cbbTypePoint.Text.Equals("Individual"))
                    {
                        TypePoint = 1;
                        TypePointPrefix = 'G';
                    }
                    else
                    {
                        TypePoint = 2;
                        TypePointPrefix = 'B';
                    }
                    if (TypePoint.Equals(1))
                    {
                        //int numGroup = SearchTransponderGroup(TxtNomMachine.Text, cbbLubrifiant.SelectedValue.ToString(), cbbNipple.Text, cbbEtatMachine.Text);

                        string Status = "ACTIVATED";
                        if (cbbStatus.Text.Substring(0, 1).Equals("D"))
                        {
                            Status = "DISABLED";
                        }

                        taTransponder.UpdateQuery(TxtDrawing.Text, cbbNipple.Text, txtNippleName.Text, TypePoint, Convert.ToDouble(String.Format("{0:0.00}", TxtGreaseQty.Text)), lUnity.Text,
                            (int)numIntGraiss.Value,((ComboBoxItem) cbbUniteInterval.SelectedItem).Value, (int)numTolInt.Value, Convert.ToDouble(String.Format("{0:0.00}", TxtFirstFilling.Text)), TxtComment.Text, Status, Convert.ToDouble(TxtPressRef.Text),
                            0, Convert.ToDateTime(TxtdateCreation.Value).ToShortDateString(), Int32.Parse(cbbLubrifiant.SelectedValue.ToString()),
                            Int32.Parse(cbbComposant.SelectedValue.ToString()), cbbEtatMachine.Text, (int)numTolGr.Value, Convert.ToDouble(numTolPress.Text), 
                            (int)numAnomalieFuite.Value, (int)numAnomalieBouchon.Value,
                            Convert.ToInt32(TxtIdTransponder.Text)); // DSO 2/2/15
                        
                        MessageBox.Show(RM.GetString("ChangeTransponderMsg"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        DialogResult reply = DialogResult.Yes;

                        // Check whether this is a parent bloc. If it is, warn about cascading update.
                        // Note that code below, when given a block's child nipple ID, only updates this child. Not parent nor brothers.
                        taBloc.SelectParentNippleFromID(dtBloc, TxtIdTransponder.Text);
                        if (dtBloc.Count() > 0)
                            reply = MessageBox.Show(RM.GetString("ModifBloc"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        else
                            TypePointPrefix = 'G';

                        if (reply == DialogResult.Yes)
                        {
                            string Status = "ACTIVATED";
                            if (cbbStatus.Text.Substring(0, 1).Equals("D"))
                            {
                                Status = "DISABLED";
                            }

                            taTransponder.UpdateQuery(TxtDrawing.Text, cbbNipple.Text, txtNippleName.Text, TypePoint, Convert.ToDouble(String.Format("{0:0.00}", TxtGreaseQty.Text)), lUnity.Text,
                            (int)numIntGraiss.Value, ((ComboBoxItem) cbbUniteInterval.SelectedItem).Value, (int)numTolInt.Value, Convert.ToDouble(String.Format("{0:0.00}", TxtFirstFilling.Text)), TxtComment.Text, Status, Convert.ToDouble(String.Format("{0:0.00}", TxtPressRef.Text)),
                            0, Convert.ToDateTime(TxtdateCreation.Value).ToShortDateString(), Int32.Parse(cbbLubrifiant.SelectedValue.ToString()),
                            Int32.Parse(cbbComposant.SelectedValue.ToString()), cbbEtatMachine.Text, (int)numTolGr.Value, Convert.ToDouble(numTolPress.Text), 
                             (int)numAnomalieFuite.Value, (int)numAnomalieBouchon.Value,
                             Convert.ToInt32(TxtIdTransponder.Text)); // DSO 2/2/15

                            taBloc.SelectChildFromParentID(dtBloc, TxtIdTransponder.Text);
                            foreach (DataRow dr in dtBloc)
                            {
                                taTransponder.UpdateGroupBlocFromNippleID(cbbNipple.Text, Int32.Parse(cbbLubrifiant.SelectedValue.ToString()), Int32.Parse(cbbComposant.SelectedValue.ToString()), cbbEtatMachine.Text, Convert.ToInt32(dr["IdNipple"].ToString()));
                            }
                            MessageBox.Show(RM.GetString("ChangeTransponderMsg"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    if (!tmpLub.Equals(cbbLubrifiant.Text) || !tmpNumGr.Equals(cbbNipple.Text) || !tmpEtatM.Equals(cbbEtatMachine.Text) || !tmpNomM.Equals(TxtNomMachine.Text))
                    {
                        taTransponder.UpdateGroupID(0, Convert.ToInt32(TxtIdTransponder.Text));
                        Fen.RemoveTransponderFromGroupTreeViewByKey(TypePointPrefix + TxtIdTransponder.Text);
                    }

                    //Actualisation pour la modification du comp mais de la meme machine
                    if (!tmpComp.Equals(cbbComposant.Text) && tmpNomM.Equals(TxtNomMachine.Text))
                        Fen.MoveChildNodeToParentInBothTreeViewsByKey(TypePointPrefix + TxtIdTransponder.Text, "C"  + cbbComposant.SelectedValue.ToString());
                    
                    HideComponents();
                    EnableComponents();
                    Fen.RenameNodeInBothTreeViewsByKey(TypePointPrefix + TxtIdTransponder.Text, txtNippleName.Text);
                    //Ecrire dans la table log si le parametre est activé
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Modification point de graissage", "");
                    //}
                }
                else
                    MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show(RM.GetString("ToleranceError"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowButtons();
        }

        private void bokSupprimer_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            SetModifDate();
            string transponderId = TxtIdTransponder.Text;
            if (cbbTypePoint.Text.Equals("Block"))
            {
                taBloc.SelectChildFromParentID(dtBloc, transponderId);
                foreach (DataRow dr in dtBloc)
                {
                    taTransponder.UpdateStatus("DISABLED", Convert.ToInt32(dr["IdNipple"].ToString()));
                }
                taTransponder.UpdateStatus("DISABLED", Convert.ToInt32(transponderId));
                taBloc.DeleteAllFromNippleID(transponderId);
            }
            else
                taTransponder.UpdateStatus("DISABLED", Convert.ToInt32(transponderId));
            ResetData();
            MessageBox.Show(RM.GetString("DesactivateTransponder"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            HideComponents();
            //Ecrire dans la table log si le parametre est activé
            //if (FenPrincipal.logStatus.Equals("True"))
            //{
            //    FonctionGlobale fct = new FonctionGlobale();
            //    fct.WriteLog(CurrentUser, "Désactivation point de graissage", "");
            //}

            /* It's easier to remove B and G types than trying to determine whether
             * this is a block or a transponder (/!\ block's child is a "Block", but
             * it is "G", not "B" (which is for parent).
             * Both block and transponder share same id domain. */
            Fen.RemoveNodeFromBothTreeViewsByKey("B" + transponderId);
            Fen.RemoveNodeFromBothTreeViewsByKey("G" + transponderId);
            //if (tabControl1.SelectedIndex.Equals(0))
            //    RefreshDataInfo(0);
            //else
            //    RefreshDataInfoBloc(0);
            this.Close();
            ShowButtons();
        }

        public void SetModifDate()
        {
            MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
            taDateModif.UpdateArborescence(DateTime.Now);
        }

        private void bokAjouter_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            //Tester les champs vide
            if (CheckToleranceValue().Equals(false))
            {
                if (txtNippleName.Text != "" && TxtdateCreation.Value.ToString() != "" && txtNippleName.Text.Contains("/"))
                {
                    SetModifDate();
                    MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                    MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.BLOCKTableAdapter taBlock = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
                    MINTDataSetTableAdapters.RFIDTableAdapter taRFID = new Project_Mint.MINTDataSetTableAdapters.RFIDTableAdapter();
                    MINTDataSet.RFIDDataTable dtRFID = new MINTDataSet.RFIDDataTable();
                    MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();

                    int TypePoint;
                    char TypePointPrefix;

                    if (cbbTypePoint.Text.Equals("Individual"))
                    {
                        TypePoint = 1;
                        TypePointPrefix = 'G';
                    }
                    else
                    {
                        TypePoint = 2;
                        TypePointPrefix = 'B';
                    }

                    int componentId = Int32.Parse(cbbComposant.SelectedValue.ToString());
                    if (TypePoint.Equals(2))
                    {
                        if (FenPrincipal.listFen.Contains("Block"))
                            MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                        {
                            //Recherche du groupe adequat
                            //int numGroup = SearchTransponderGroup(TxtNomMachine.Text, cbbLubrifiant.SelectedValue.ToString(), cbbNipple.Text, cbbEtatMachine.Text);
                            taRFID.UpdateRFID();
                            taRFID.Fill(dtRFID);
                            string Status = "ACTIVATED";
                            if (cbbStatus.Text.Substring(0, 1).Equals("D"))
                            {
                                Status = "DISABLED";
                            }
                            string transponderName = "Bloc - " + txtNippleName.Text;
                            taTransponder.Insert(TxtDrawing.Text.Equals("") ? "" : TxtDrawing.Text, cbbNipple.Text, transponderName, TypePoint, Convert.ToDouble(String.Format("{0:0.00}", TxtGreaseQty.Text)), lUnity.Text,
                                (int)numIntGraiss.Value, ((ComboBoxItem)cbbUniteInterval.SelectedItem).Value, (int)numTolInt.Value, TxtFirstFilling.Text.Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0.00}", TxtFirstFilling.Text)), TxtComment.Text.Equals("") ? "" : TxtComment.Text, Status, Convert.ToDouble(String.Format("{0:0.00}", TxtPressRef.Text)),
                                0, TxtdateCreation.Value, Int32.Parse(cbbLubrifiant.SelectedValue.ToString()), 0,
                                dtRFID[0].RFID.ToString(), componentId, cbbEtatMachine.Text,
                                DateTime.Now, -1, (int)numTolGr.Value, Convert.ToDouble(numTolPress.Text), 255
                                , (int)numAnomalieBouchon.Value, (int)numAnomalieFuite.Value); //DSO à modifier 2/2/2015
                            TxtIdTransponder.Text = taTransponder.SelectMaxID().ToString();
                            if (TxtFirstFilling.Text.Equals(""))
                                TxtFirstFilling.Text = "0";
                            taComp.UpdateProgRFID(255, componentId);
                            MessageBox.Show(RM.GetString("AddTransponder"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //Ajouter dans table block
                            int maxId = (int)taTransponder.SelectMaxID();
                            taBlock.Insert(maxId.ToString(), "-1");

                            Fen.AddAndSelectNewlyCreatedBlock(maxId.ToString(), transponderName, componentId.ToString());
                            //Afficher la Fenêtre ajout bloc
                            FenPrincipal.listFen.Add("Block");
                            Block FenBlock = new Block(maxId, cbbLubrifiant.Text, cbbComposant.Text, cbbEtatMachine.Text, TxtNomMachine.Text, 0, cbbNipple.Text, TxtDrawing.Text, TxtFirstFilling.Text, Int32.Parse(cbbLubrifiant.SelectedValue.ToString()), Int32.Parse(cbbComposant.SelectedValue.ToString()), Fen);
                            FenBlock.Show();
                        }
                    }
                    else
                    {
                        //Recherche du groupe adequat
                        //int numGroup = SearchTransponderGroup(TxtNomMachine.Text, cbbLubrifiant.SelectedValue.ToString(), cbbNipple.Text, cbbEtatMachine.Text);
                        taRFID.UpdateRFID();
                        taRFID.Fill(dtRFID);
                        string Status = "ACTIVATED";
                        if (cbbStatus.Text.Substring(0, 1).Equals("D"))
                        {
                            Status = "DISABLED";
                        }
                        string transponderName = txtNippleName.Text;
                        int groupId = 0;
                        taTransponder.Insert(TxtDrawing.Text.Equals("") ? "" : TxtDrawing.Text, cbbNipple.Text, transponderName, TypePoint, Convert.ToDouble(String.Format("{0:0.00}", TxtGreaseQty.Text)), lUnity.Text,
                            (int)numIntGraiss.Value, ((ComboBoxItem)cbbUniteInterval.SelectedItem).Value, (int)numTolInt.Value, TxtFirstFilling.Text.Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0.00}", TxtFirstFilling.Text)), TxtComment.Text.Equals("") ? "" : TxtComment.Text, Status, Convert.ToDouble(String.Format("{0:0.00}", TxtPressRef.Text)),
                            0, TxtdateCreation.Value, Int32.Parse(cbbLubrifiant.SelectedValue.ToString()), groupId,
                            dtRFID[0].RFID.ToString(), componentId, cbbEtatMachine.Text, DateTime.Now, -1,
                            (int)numTolGr.Value, Convert.ToDouble(numTolPress.Text), 255,
                            (int)numAnomalieBouchon.Value, (int)numAnomalieFuite.Value); // DSO à modifier 02/02/2015 );
                        TxtIdTransponder.Text = taTransponder.SelectMaxID().ToString();
                        if (TxtFirstFilling.Text.Equals(""))
                            TxtFirstFilling.Text = "0";
                        taComp.UpdateProgRFID(255, componentId);

                        Fen.AddAndSelectNewlyCreatedTransponder(TxtIdTransponder.Text, transponderName, componentId.ToString(), groupId.ToString());
                        MessageBox.Show(RM.GetString("AddTransponder"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    //Refresh du datagrid
                    //taTransponder.Fill(dtTransponder);
                    //dtgTransponder.DataSource = dtTransponder;
                    //RefreshGridTransponder();
                    //RefreshGridBlock();
                    //CheckDefaultValueInGridView();                
                    //ResetData();
                    //MessageBox.Show(RM.GetString("AddTransponder"), RM.GetString("Information"));
                    HideComponents();
                    EnableComponents();
                    //Ecrire dans la table log si le parametre est activé
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Ajout point de graissage", "");
                    //}
                    //if (tabControl1.SelectedIndex.Equals(0))
                    //    RefreshDataInfo(0);
                    //else
                    //    RefreshDataInfoBloc(0);
                }
                else
                {
                    MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show(RM.GetString("ToleranceError"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ShowButtons();
        }

        //private int SearchTransponderGroup(string NomMachine,string NumLubrifiant,string NumNipple,string EtatMachine)
        //{
        //    MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
        //    MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
        //    MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
        //    MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
        //    string retour=string.Empty,NumMachine = string.Empty;

        //    //Recherche NumMachine
        //    taMachine.FillBy3(dtMachine, NomMachine.ToString());
        //    foreach (DataRow dr in dtMachine)
        //    {
        //        NumMachine = dr["MachineID"].ToString();
        //    }

        //    //Recherche du groupe
        //    taGroup.Fill(dtGroup);
        //    foreach (DataRow dr in dtGroup)
        //    {
        //        if (dr["ListeNumMachine"].ToString().Contains(NumMachine.ToString() + ";") && NumLubrifiant.Equals(dr["NumLubrifiant"].ToString()) && NumNipple.Equals(dr["NumNipple"].ToString()) && EtatMachine.Equals(dr["EtatMachine"].ToString()))
        //            retour = dr["NumGroupTransponder"].ToString();                
        //    }

        //    if (retour.Equals(string.Empty)) //groupe pas trouvé, création d'un nouveau groupe
        //    {
        //        taGroup.Insert("NewGroup " + DateTime.Now.ToString(), NumMachine.ToString() + ";", Convert.ToInt32(NumLubrifiant.ToString()), Convert.ToInt32(NumNipple.ToString()), cbbEtatMachine.Text,"ACTIVATED");
        //        MessageBox.Show(RM.GetString("CreateGroup"), RM.GetString("Information"));
        //        return Convert.ToInt32(taGroup.SelectMax());

        //    }
        //    else
        //        return Convert.ToInt32(retour);
        //}

        private void BAjouterTransponder_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            PushAdd(-1);
            
        }
        private void AfficheMsgWarning()
        {
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();
            string tmp = "";

            taHist.SelectDistinctModule(dtHist);
            foreach (DataRow dr in dtHist)
            {
                if (tmp.Equals(""))
                    tmp = dr["NumSerieModule"].ToString();
                else
                    tmp += "," + dr["NumSerieModule"].ToString();
            }
            if (!tmp.Equals(""))
                MessageBox.Show(RM.GetString("MsgWarning") + tmp, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void ShowButtons()
        {
            showHistorique = true;
            BAjouterTransponder.Enabled = true;
            BSupprimerTransponder.Enabled = true;
            BModifierTransponder.Enabled = true;
        }

        private void HiddeButtons()
        {
            BAjouterTransponder.Enabled = false ;
            BSupprimerTransponder.Enabled = false;
            BModifierTransponder.Enabled = false;
        }

        private void PushAdd(int IdComp)
        {
            FenPrincipal.FlagChangeEvent = true;
            SetTmpData();
            bokAjouter.Visible = true;
            BokModifier.Visible = false;
            bokSupprimer.Visible = false;
            bCancelAjout.Visible = true;
            BCancelModif.Visible = false;
            bCancelSupprimer.Visible = false;
            ShowComponents();
            TxtIdTransponder.Enabled = false;
            ResetData();
            // DSO
            cbbStatus.Text = RM.GetString("ComboACTIVATED");
            RefreshNippleImg();
            cbbTypePoint.Text = "Individual";
            TxtPressRef.Text = "0";
            TxtGreaseQty.Text = "0";
            numIntGraiss.Value = 0;
            numTolGr.Value = 0;
            numTolInt.Value = 0;
            numTolPress.Text = "0";
            cbbUniteInterval.SelectedIndex = 0;
            cbbEtatMachine.Text = "Stopped";
            showHistorique = false;
            HiddeButtons();
            try
            {
                if (!IdComp.Equals(-1))
                {
                    MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                    MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
                    taComp.Fill(dtComp);

                    int index = 0;
                    foreach (DataRow dr in dtComp)
                    {
                        if (Convert.ToInt32(dr["ComponentID"].ToString()).Equals(IdComp))
                            break;
                        index += 1;
                    }
                    cbbComposant.SelectedIndex = index;
                    TxtNomMachine.Text = SearchMachineName(Convert.ToInt32(cbbComposant.SelectedValue.ToString()));
                    dateTimePickerLast.Value = DateTime.Now;
                }
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void BSupprimerTransponder_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            PushDel();
            
        }

        private void PushDel()
        {
            FenPrincipal.FlagChangeEvent = true;
            #region tab nipple
            try
            {
                bokAjouter.Visible = false;
                BokModifier.Visible = false;
                bokSupprimer.Visible = true;
                bCancelAjout.Visible = false;
                BCancelModif.Visible = false;
                bCancelSupprimer.Visible = true;
                LTransponderID.Visible = true;
                TxtIdTransponder.Visible = true;
                ShowComponents();
                EnableComponents();
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectTransponderInList"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            #endregion
        }
        private void BModifierTransponder_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            FenPrincipal.FlagChangeEvent = true;

            #region tab nipple
            try
            {
                SetTmpData();
                bokAjouter.Visible = false;
                BokModifier.Visible = true;
                bokSupprimer.Visible = false;
                bCancelAjout.Visible = false;
                BCancelModif.Visible = true;
                bCancelSupprimer.Visible = false;
                LTransponderID.Visible = true;
                TxtIdTransponder.Visible = true;
                ShowComponents();
                TxtIdTransponder.Enabled = false;
                //TxtRFID.Enabled = false;
                cbbTypePoint.Enabled = false;
                TransTabControl.SelectedIndex = 0;
                showHistorique = false;
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectTransponderInList"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            #endregion
            
            
        }

        private void cbbNipple_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshNippleImg();
        }

        private void RefreshNippleImg()
        {
            try
            {
                pbNipple.Image = Image.FromFile(cbbNipple.SelectedValue.ToString());
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void Transponders_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Transponder");
        }

        private string SearchMachineName(int NumComponent)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            string tmp = string.Empty, nom = string.Empty;

            taComponent.FillBy1(dtComponent,NumComponent);           
            foreach (DataRow dr in dtComponent)
            {
                tmp = dr["MachineryID"].ToString();
            }

            taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp.ToString()));
            foreach (DataRow dr in dtMachine)
            {
                nom = dr["MachineName"].ToString();
            }
            
            return nom;
        }

        private void cbbComposant_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TxtNomMachine.Text = SearchMachineName(Convert.ToInt32(cbbComposant.SelectedValue.ToString()));
            }
            catch (Exception ex) { ex.ToString(); }
        }

       

        private void TxtPressRef_TextChanged(object sender, EventArgs e)
        {
            if (TxtPressRef.Text.Equals("0"))
                TxtPressRef.BackColor = Color.Yellow;
            else
                TxtPressRef.BackColor = Color.White;
            
        }

        private void TxtGreaseQty_TextChanged(object sender, EventArgs e)
        {
            if (TxtGreaseQty.Text.Equals("0"))
                TxtGreaseQty.BackColor = Color.Yellow;
            else
                TxtGreaseQty.BackColor = Color.White;
        }

        public void RefreshData(int _idNipple)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();

            taNipple.SelectByIDNipple(dtNipple, _idNipple);

            foreach (DataRow dr in dtNipple)
            {
                TxtIdTransponder.Text = dr["TransponderID"].ToString();
                TxtRFID.Text = dr["RFID"].ToString();
                txtNippleName.Text = dr["TransponderName"].ToString();
                grpInfo.Text = RM.GetString("grpInfo") + txtNippleName.Text;
                TxtdateCreation.Value = Convert.ToDateTime(dr["CreationDate"]);
                if(dr["PointType"].ToString().Equals("1"))
                    cbbTypePoint.Text = "Individual";
                else
                    cbbTypePoint.Text = "Block";

                if (dr["Status"].ToString().Substring(0, 1).Equals("A"))
                {
                    cbbStatus.Text = RM.GetString("ComboACTIVATED");
                    
                }
                else
                {
                    cbbStatus.Text = RM.GetString("ComboDISABLED");
      
                }

                //cbbStatus.Text = dr["Status"].ToString();
                cbbLubrifiant.SelectedValue = Convert.ToInt32(dr["LubricantsID"].ToString());
                cbbComposant.SelectedValue = Convert.ToInt32(dr["ComponentID"].ToString());
                TxtPressRef.Text = dr["RefPressure"].ToString();
                TxtGreaseQty.Text = dr["GreaseQuantity"].ToString();
                cbbEtatMachine.Text = dr["MachineStatus"].ToString();
                numIntGraiss.Value = Convert.ToInt32(dr["Interval"].ToString());
                //cbbUniteInterval.Text = dr["IntervalUnit"].ToString();
                List<ComboBoxItem> items = cbbUniteInterval.Items.Cast<ComboBoxItem>().ToList();
                int index=items.FindIndex(x => x.Value == dr["IntervalUnit"].ToString());
                if (index != -1)
                    cbbUniteInterval.SelectedIndex = index;
                numTolInt.Value = Convert.ToInt32(dr["IntervalTolerance"].ToString());
                cbbNipple.Text = dr["NippleRef"].ToString();
                TxtDrawing.Text = dr["DrawingNumber"].ToString();
                TxtFirstFilling.Text = dr["FirstFilling"].ToString();
                TxtComment.Text = dr["Comment"].ToString();
                TxtNomMachine.Text = SearchMachineName(Convert.ToInt32(dr["ComponentID"].ToString()));
                numTolGr.Value = Convert.ToInt32(dr["GreaseTolerance"].ToString());
                numTolPress.Text = dr["PressureTolerance"].ToString();
                dateTimePickerLast.Value = Convert.ToDateTime(dr["LastLubricationDate"]);
                numAnomalieBouchon.Value = Convert.ToInt32(dr["AnomalieBouchon"].ToString());   // DSO ajout 2/2/15
                numAnomalieFuite.Value = Convert.ToInt32(dr["AnomalieFuite"].ToString());     // DSO ajout 2/2/15                
                TxtPressionMin.Text = "0";
                double pressRef = Convert.ToDouble(TxtPressRef.Text);
                double pressTol = Convert.ToDouble(numTolPress.Text);
                TxtPressionMax.Text = (pressRef + pressTol).ToString();
                TxtPressionMin.Text = (pressRef - pressTol).ToString();
            }
        }

        private void TxtPressRef_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == '.')
            //{
            //    e.KeyChar = ',';
            //}
        }

        private void TxtGreaseQty_KeyPress(object sender, KeyPressEventArgs e)
        { // DSO 24/06
            base.OnKeyPress(e);

            NumberFormatInfo fi = CultureInfo.CurrentCulture.NumberFormat;

            string c = e.KeyChar.ToString();
            if (char.IsDigit(c, 0))
                return;

            //if ((SelectionStart == 0) && (c.Equals(fi.NegativeSign)))
            //    return;

            // copy/paste
            if ((((int)e.KeyChar == 22) || ((int)e.KeyChar == 3))
                && ((ModifierKeys & Keys.Control) == Keys.Control))
                return;

            if (e.KeyChar == '\b')
                return;

            e.Handled = true;
            /*
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }
             * */
        }

        private bool CheckToleranceValue()
        {
            bool check=false;
            if (Convert.ToDouble(numTolPress.Text) > Convert.ToDouble(TxtPressRef.Text))
                check = true;
            if (numTolGr.Value > Convert.ToDecimal(TxtGreaseQty.Text))
                check = true;
            int tmp = (int)numIntGraiss.Value;

            if (cbbUniteInterval.SelectedItem == null) cbbUniteInterval.SelectedIndex = 0;

            if (((ComboBoxItem)cbbUniteInterval.SelectedItem).Value.Equals("Semaine(s)"))
                tmp =(int) numIntGraiss.Value * 7;
            if (((ComboBoxItem)cbbUniteInterval.SelectedItem).Value.Equals("Mois"))
                tmp =(int) numIntGraiss.Value * 31;
            if (((ComboBoxItem)cbbUniteInterval.SelectedItem).Value.Equals("Année(s)"))
                tmp =(int) numIntGraiss.Value * 365;
            if (tmp < numTolInt.Value)
                check = true;
            if (numIntGraiss.Value <= 0)
                check = true;
            return check;
        }

        private void TxtPressRef_Leave(object sender, EventArgs e)
        {
            try
            {
                decimal tmp = Convert.ToDecimal(TxtPressRef.Text);
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorValid"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); TxtPressRef.Focus(); }

        }

        private void TxtGreaseQty_Leave(object sender, EventArgs e)
        {
            try
            {
                decimal tmp = Convert.ToDecimal(TxtGreaseQty.Text);
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorValid"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); TxtGreaseQty.Focus(); }

        }

        private void TxtFirstFilling_Leave(object sender, EventArgs e)
        {
            if (TxtFirstFilling.Text == "") return;
            try
            {
                Decimal tmp = Convert.ToDecimal(TxtFirstFilling.Text);
            }
            catch (Exception ex)
            {
                ex.ToString();
            MessageBox.Show(RM.GetString("ErrorValid"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            TxtFirstFilling.Focus();
            }
        }

        private void txtNippleName_TextChanged(object sender, EventArgs e)
        {
            grpInfo.Text = RM.GetString("grpInfo") + txtNippleName.Text;
        }

        private void TransTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (showHistorique == false) 
            {
                TransTabControl.SelectedIndex = 0;
            }

            if (TransTabControl.SelectedIndex == 1) // historique
            {
                
                RefreshHistorique();
            }

            if (TransTabControl.SelectedIndex == 2) // graphique
            {
                dtDebut.Value = FenPrincipal.TransponderDateDebut;
                dtFin.Value = FenPrincipal.TransponderDateFin;
                LoadGraphQuantite();
                LoadGraphPress();
            }

        }

        // DSO 9/2
        private void RefreshHistorique()
        {
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taErr = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtErr = new MINTDataSet.ERROR_MSGDataTable();
            //taErr.Fill(dtErr);

            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();

            taHist.SelectByIdNippleOrderByDate(dtHist, Convert.ToInt32(TxtIdTransponder.Text));
            //DataRow[] rowHistorique = dtHist.Select("RFID = '" + TxtRFID.Text.ToString() +"'");

            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(TxtIdTransponder.Text));


            DataRow[] dtRowHist = dtHist.Select("Type <= 1", "LubrifiantDate DESC");

            //dtHist.Select("
            CreateDataTable();
            //bool found = false;


            foreach (MINTDataSet.HISTORYRow r in dtRowHist)
            {
                DataRow[] dtRowHistError = dtHist.Select("Type <> '0' AND IdReport = '" + r["IdReport"] + "'");
                    
                //dr["Remarque"].ToString().Contains("GRAISSAGE HORS TOURNEE") ? "1" : "0", dr["Remarque"].ToString().Contains("GRAISSE INCOMP.") ? "1" : "0", dr["Remarque"].ToString().Contains("ABSENCE DE TAG") ? "1" : "0", dr["Remarque"].ToString().Contains("PEU GRAISSÉ") ? "1" : "0", dr["Remarque"].ToString().Contains("TROP GRAISSÉ") ? "1" : "0" };


                string raison = "", action = "", remarque = "";
                if (dtRowHistError.Count() > 0)
                {
                    taErr.SelectByID(dtErr, Convert.ToInt32(dtRowHistError[0]["IdError"].ToString()));
                    if (dtErr.Count > 0) raison = dtErr[0].ErrorMsg.ToString();
                    action = dtRowHistError[0]["CommentError"].ToString();
                    remarque = dtRowHistError[0]["Remarque"].ToString();
                }
                string[] rowHist = new string[] {   r["IdNipple"].ToString(),     //0
                                                    r["LubrifiantDate"].ToString(),
                                                    //DateTime.ParseExact(r["LubrifiantDate"].ToString(),"dd/MM/yyyy HH:mm", ), // 1
                                                    //r["Remarque"].ToString(), // 2
                                                    remarque,
                                                    Math.Round(Convert.ToDouble(r["QtyInjected"]) + Convert.ToDouble(r["QtyBouchon"]) ,1).ToString(), //  DSO 8/4/15 + , // + Convert.ToDouble(r["QtyFuite"]) + Convert.ToDouble(r["QtyBouchon"])).ToString(), // qty rééel
                                                    Math.Round(Convert.ToDouble(r["QtyFuite"]),1).ToString(),
                                                    Math.Round(Convert.ToDouble(r["QtyBouchon"]),1).ToString(),

                                                    r["QtyRef"].ToString() + " +/- " + r["TolGraisse"].ToString(),
                                                    Math.Round(Convert.ToDouble(r["PressMeasured"]),1).ToString(),
                                                    r["PressRef"].ToString()  + " +/- " + r["TolPression"].ToString(),
                                                    r["DureeGraissage"].ToString(),
                                                    
                                                    
                                                    r["PlannedDate"].ToString() }; //,
                                                    //r["Frequence"].ToString() + " " + dtTrans[0]["IntervalUnit"].ToString()  };

               table.Rows.Add(rowHist);

                


                /*
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    if (table.Rows[i][0].ToString().Equals(r["IdNipple"].ToString()))
                    {
                        if (table.Rows[i][2].ToString() == "")
                            table.Rows[i][2] = r["Remarque"].ToString();
                        found = true;
                    }
                }
                if (found.Equals(false))
                    table.Rows.Add(rowHist);
                found = false;
                */
                
            }

            dataGridViewHist.DataSource = table;

            dataGridViewHist.Columns[0].Visible = false;

            //this.dataGridViewHist.Sort(this.dataGridViewHist.Columns[1], ListSortDirection.Ascending);
            //this.dataGridViewHist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //this.dataGridViewHist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            this.dataGridViewHist.AllowUserToResizeColumns = true;
            this.dataGridViewHist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridViewHist.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

           
            for (int i = 0; i < dataGridViewHist.Columns.Count - 1; i++)
            {
                dataGridViewHist.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            foreach (DataGridViewRow row in dataGridViewHist.Rows)
            {
                string str = row.Cells[2].Value.ToString();
                if (str.Contains("FUITE") ||
                    str.Contains("BOUCHON") ||
                    str.Contains("GRAISSAGE HORS TOURNEE") ||
                    str.Contains("GRAISSE INCOMP.") ||
                    str.Contains("ABSENCE DE TAG") ||
                    str.Contains("PEU GRAISSÉ") ||
                    str.Contains("TROP GRAISSÉ"))
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                }
            }
        }

        DataTable table = new DataTable();
        private void CreateDataTable()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            taConfig.Fill(dtConfig);
            DataColumn myDataColumn;
            table = new DataTable();

            string[,] columns = {   {"ColHistIdNipple", "" },
                                    {"ColHistDateLub", "" },
                                    {"ColHistAnomalie", "" }, 
                                    {"ColHistQInj", " (gr)" },      // Quantité réel = Qté réél + Bouchon + Fuite 
                                    {"ColHistQFuite", " (gr)" },
                                    {"ColHistQBouchon", " (gr)" },
                                    {"ColHistQRef", " (gr)" },      // Quantité ref +/- tol
                                    //{"ColHistQTol", " (gr)" },
                                    {"ColHistPMesure", " (bars)" },
                                    {"ColHistPRef", " (bars)" },
                                    //{"ColHistPTol", " (bars)" },
                                    {"ColHistDureeGraissage", " (s)" },
                                    {"ColHistDatePlan", "" }
                                    //{"ColHistFreq",  "" }
                               };
            //int i = 0;
            
            for (int i = 0; i < columns.GetLength(0); i++)
            {
                myDataColumn =  new DataColumn();
                myDataColumn.DataType = Type.GetType("System.String");
                myDataColumn.ColumnName = RM.GetString(columns[i,0]) + columns[i,1];
                //myDataColumn.Namespace = RM.GetString(col);
                table.Columns.Add(myDataColumn);

            }

           // table.Columns["ColHistDateLub"].


        }


        public void LoadGraphPress()
        {
            labelNoData.Visible = false;
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();


                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(TxtIdTransponder.Text));
                GraphPane myPane = GraphPression.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();

                if (!myPane.GraphObjList.Count.Equals(0))
                    myPane.GraphObjList.Clear();

                // Set the GraphPane title
                // Set the titles and axis labels
                myPane.Title.Text = "";
                myPane.XAxis.Title.Text = RM.GetString("Date");
                myPane.YAxis.Title.Text = RM.GetString("Pression");
                myPane.XAxis.Type = AxisType.Date;
                myPane.XAxis.Scale.MinorUnit = DateUnit.Day;
                myPane.XAxis.Scale.MajorUnit = DateUnit.Day;
                myPane.XAxis.Scale.Format = "dd-MM-yyyy";


                myPane.Title.FontSpec.IsItalic = true;
                myPane.Title.FontSpec.Size = 24f;
                myPane.Title.FontSpec.Family = "Times New Roman";
                int cpt = 0;
                decimal valMax = 0;
                PointPairList listTolPrMax = new PointPairList();
                PointPairList listTolPrMin = new PointPairList();
                PointPairList listTolPrNom = new PointPairList();
                PointPairList list = new PointPairList();

                DataRow[] dtHistFilter = dtHist.Select("Type=0", "LubrifiantDate ASC");

                if (dtHistFilter.Length > 0)
                {
                    list.Clear();
                    //DateTime nd = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                    DateTime nd = Convert.ToDateTime(dtDebut.Value.Date);
                    myPane.XAxis.Scale.Min = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    double lastref = 0, lasttol = 0;

                        
                    listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].PressRef.ToString()) + Convert.ToDouble(dtHist[0].TolPression.ToString()));
                    listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].PressRef.ToString()) - Convert.ToDouble(dtHist[0].TolPression.ToString()));
                    listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHist[0].PressRef.ToString()));
                         
                    foreach (DataRow dr in dtHistFilter)
                    {
                        if (valMax < Convert.ToDecimal(dr["PressRef"].ToString()) + Convert.ToDecimal(dr["TolPression"].ToString()))
                            valMax = Convert.ToDecimal(dr["PressRef"].ToString()) + Convert.ToDecimal(dr["TolPression"].ToString()) + 5;
                        if (valMax < Convert.ToDecimal(dr["PressMeasured"].ToString()))
                            valMax = Convert.ToDecimal(dr["PressMeasured"].ToString()) + 10;
                        nd = Convert.ToDateTime(dr["LubrifiantDate"].ToString());
                        list.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressMeasured"].ToString()));
                        
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()) + Convert.ToDouble(dr["TolPression"].ToString()));
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()) - Convert.ToDouble(dr["TolPression"].ToString()));
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["PressRef"].ToString()));
                     
                        cpt += 1;
                        lastref = Convert.ToDouble(dr["PressRef"].ToString());
                        lasttol = Convert.ToDouble(dr["TolPression"].ToString());
                    }
                    if (lastref > 0)
                    {
                        nd = Convert.ToDateTime(dtFin.Value.Date);
                        listTolPrMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref + lasttol);
                        listTolPrMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref - lasttol);
                        listTolPrNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref);
                    
                        myPane.XAxis.Scale.Max = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    }
                    GraphPression.Visible = true;
                }
                else
                {
                    GraphPression.Visible = false;
                    labelNoData.Text = RM.GetString("MsgNoData");
                    labelNoData.Visible = true;

                }
                    //MessageBox.Show(RM.GetString("MsgNoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                myPane.YAxis.Scale.Max = (double)valMax + 5;
                myPane.YAxis.Scale.Min = 0;
                //myPane.YAxis.Cross = 0.0;


                LineItem myLine = myPane.AddCurve(RM.GetString("Pression"), list, Color.Blue, SymbolType.Circle);

                myLine.Line.Width = 2.0F;
                myLine.Symbol.Type = SymbolType.Star;

                myLine = myPane.AddCurve(RM.GetString("TolMax"), listTolPrMax, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMin"), listTolPrMin, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("PressionNominal"), listTolPrNom, Color.Green, SymbolType.Circle);

                /*
                double TolPMax = Convert.ToDouble(dtHist[0].PressRef.ToString()) + Convert.ToDouble(dtHist[0].TolPression.ToString());
                myPane.GraphObjList.Add(new LineObj(Color.Red, myPane.XAxis.Scale.Min, TolPMax, myPane.XAxis.Scale.Max, TolPMax));
                double TolPMin = Convert.ToDouble(dtHist[0].PressRef.ToString()) - Convert.ToDouble(dtHist[0].TolPression.ToString());
                myPane.GraphObjList.Add(new LineObj(Color.Red, myPane.XAxis.Scale.Min, TolPMin, myPane.XAxis.Scale.Max, TolPMin));
                double TolPNom = Convert.ToDouble(dtHist[0].PressRef.ToString());
                myPane.GraphObjList.Add(new LineObj(Color.Green, myPane.XAxis.Scale.Min, TolPNom, myPane.XAxis.Scale.Max, TolPNom));

                PointPairList dummy = new PointPairList();
                myLine = myPane.AddCurve(RM.GetString("TolMax"), dummy, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("TolMin"), dummy, Color.Red, SymbolType.Circle);
                myLine = myPane.AddCurve(RM.GetString("PressionNominal"), dummy, Color.Green, SymbolType.Circle);
                 * */
                //myLine.Line.IsSmooth = true;
                //myLine.Line.SmoothTension = 0.1F;
                // Calculate the Axis Scale Ranges
                GraphPression.AxisChange();
                GraphPression.Refresh();
            }
            catch (Exception ex) 
            {
                ex.ToString();
                //MessageBox.Show(ex.Message);
            }
        }

        public void LoadGraphAnomalies()
        {
            labelNoData.Visible = false;
            try
            {
                GraphPane myPane = GraphAnomalies.GraphPane;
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

                int valQtyFuite = 0;
                int valQtyBouchon = 0;
                int valGraissageHors = 0;
                int valGraisseIncomp = 0;
                int valAbsenceTag = 0;
                int valPeuGraisse = 0;
                int valTropGraisse = 0;


                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                taConfig.Fill(dtConfig);
                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(TxtIdTransponder.Text));

                foreach (MINTDataSet.HISTORYRow r in dtHist)
                {
                    //valQtyFuite += ((float)Convert.ToDouble(r["QtyFuite"].ToString())) > 0 ? 1 : 0;
                    //valQtyBouchon += ((float)Convert.ToDouble(r["QtyBouchon"].ToString())) > 0 ? 1 : 0;
                    valQtyFuite += r["Remarque"].ToString().Contains("FUITE") ? 1 : 0;
                    valQtyBouchon += r["Remarque"].ToString().Contains("BOUCHON") ? 1 : 0;
                    valGraissageHors += r["Remarque"].ToString().Contains("GRAISSAGE HORS TOURNEE") ? 1 : 0;
                    valGraisseIncomp += r["Remarque"].ToString().Contains("GRAISSE INCOMP.") ? 1 : 0;
                    valAbsenceTag += r["Remarque"].ToString().Contains("ABSENCE DE TAG") ? 1 : 0;
                    valPeuGraisse += r["Remarque"].ToString().Contains("PEU GRAISSÉ") ? 1 : 0;
                    valTropGraisse += r["Remarque"].ToString().Contains("TROP GRAISSÉ") ? 1 : 0;
                }

                myPane.Legend.FontSpec.Size = 14;
                if (valQtyFuite > 0)
                    myPane.AddPieSlice(valQtyFuite, Color.Violet, Color.White, 45f, 0, RM.GetString("AnFuite") + valQtyFuite);
                if (valQtyBouchon > 0)
                    myPane.AddPieSlice(valQtyBouchon, Color.Violet, Color.White, 45f, 0,  RM.GetString("AnBouchon") + valQtyBouchon);
                if (valGraissageHors > 0)
                    myPane.AddPieSlice(valGraissageHors, Color.Violet, Color.White, 45f, 0, RM.GetString("AnGrHorsT") + valGraissageHors);
                if (valGraisseIncomp > 0)
                    myPane.AddPieSlice(valGraisseIncomp, Color.Violet, Color.White, 45f, 0, RM.GetString("AnGrIncomp")  + valGraisseIncomp);
                if (valAbsenceTag > 0)
                    myPane.AddPieSlice(valAbsenceTag, Color.Violet, Color.White, 45f, 0, RM.GetString("AnAbsTag") + valAbsenceTag);
                if (valPeuGraisse > 0)
                    myPane.AddPieSlice(valPeuGraisse, Color.Violet, Color.White, 45f, 0, RM.GetString("AnPeuGrais") + valPeuGraisse);
                if (valTropGraisse > 0)
                    myPane.AddPieSlice(valTropGraisse, Color.Violet, Color.White, 45f, 0, RM.GetString("AnTropGrais")  + valTropGraisse);

                if ((valQtyFuite > 0) ||
                    (valQtyBouchon > 0) ||
                    (valGraissageHors > 0) ||
                    (valGraisseIncomp > 0) ||
                    (valAbsenceTag > 0) ||
                    (valPeuGraisse > 0) ||
                    (valTropGraisse > 0))
                {
                    labelNoData.Visible = false;
                    GraphAnomalies.Visible = true;
                }
                else
                {
                    GraphAnomalies.Visible = false;
                    labelNoData.Text = RM.GetString("MsgNoData");
                    labelNoData.Visible = true;

                }

                // Calculate the Axis Scale Ranges
                GraphAnomalies.AxisChange();
                GraphAnomalies.Refresh();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        public void LoadGraphQuantite()
        {
            labelNoData.Visible = false;
            try
            {
                MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
                MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
               

                taConfig.Fill(dtConfig);
                taHist.SelectByDateIDNipple(dtHist, Convert.ToDateTime(dtDebut.Value.Date), Convert.ToDateTime(dtFin.Value.Date), Convert.ToInt32(TxtIdTransponder.Text));
                GraphPane myPane = GraphQuantite.GraphPane;
                if (!myPane.CurveList.Count.Equals(0))
                    myPane.CurveList.Clear();

                // Set the GraphPane title
                // Set the titles and axis labels
                myPane.Title.Text = "";
                myPane.XAxis.Title.Text = RM.GetString("Date");
                myPane.YAxis.Title.Text = RM.GetString("QtyGraisse") + "(" + dtConfig[0].GreaseUnity.ToString() + ")";
                myPane.XAxis.Type = AxisType.Date;
                myPane.XAxis.Scale.MinorUnit = DateUnit.Day;
                myPane.XAxis.Scale.MajorUnit = DateUnit.Day;
                myPane.XAxis.Scale.Format = "dd-MM-yyyy";


                myPane.Title.FontSpec.IsItalic = true;
                myPane.Title.FontSpec.Size = 24f;
                myPane.Title.FontSpec.Family = "Times New Roman";
                int cpt = 0;
                decimal valMax = 0;

                PointPairList listTolQtMax = new PointPairList();
                PointPairList listTolQtMin = new PointPairList();
                PointPairList listTolQtNom = new PointPairList();
                PointPairList list = new PointPairList();

                DataRow[] dtHistFilter = dtHist.Select("Type=0", "LubrifiantDate ASC");

                if (dtHistFilter.Length > 0)
                {
                    list.Clear();
                    //DateTime nd = Convert.ToDateTime(dtHist[0].LubrifiantDate.ToString());
                    DateTime nd = Convert.ToDateTime(dtDebut.Value.Date);
                    myPane.XAxis.Scale.Min = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);

                    double lastref = 0, lasttol = 0;
                    listTolQtMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHistFilter[0]["QtyRef"].ToString()) + Convert.ToDouble(dtHistFilter[0]["TolGraisse"].ToString()));
                    listTolQtMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHistFilter[0]["QtyRef"].ToString()) - Convert.ToDouble(dtHistFilter[0]["TolGraisse"].ToString()));
                    listTolQtNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dtHistFilter[0]["QtyRef"].ToString()));

                    foreach (DataRow dr in dtHistFilter)
                    {
                        if (valMax < Convert.ToDecimal(dr["QtyRef"].ToString()) + Convert.ToDecimal(dr["TolGraisse"].ToString()))
                            valMax = Convert.ToDecimal(dr["QtyRef"].ToString()) + Convert.ToDecimal(dr["TolGraisse"].ToString()) + 5;
                        if (valMax < Convert.ToDecimal(dr["QtyInjected"].ToString()))
                            valMax = Convert.ToDecimal(dr["QtyInjected"].ToString()) + 10;
                        

                        nd = Convert.ToDateTime(dr["LubrifiantDate"].ToString());
                        list.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyInjected"]) + Convert.ToDouble(dr["QtyBouchon"]));

                        listTolQtMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()) + Convert.ToDouble(dr["TolGraisse"].ToString()));
                        listTolQtMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()) - Convert.ToDouble(dr["TolGraisse"].ToString()));
                        listTolQtNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), Convert.ToDouble(dr["QtyRef"].ToString()));

                        cpt += 1;
                        lastref = Convert.ToDouble(dr["QtyRef"].ToString());
                        lasttol = Convert.ToDouble(dr["TolGraisse"].ToString());
                    }
                    if (lastref > 0)
                    {
                        nd = Convert.ToDateTime(dtFin.Value.Date);

                        listTolQtMax.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref + lasttol);
                        listTolQtMin.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref - lasttol);
                        listTolQtNom.Add((double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day), lastref);

                        myPane.XAxis.Scale.Max = (double)new XDate(nd.Date.Year, nd.Date.Month, nd.Date.Day);
                    }
                    GraphQuantite.Visible = true;

                    myPane.YAxis.Scale.Max = (double)valMax + 5;
                    myPane.YAxis.Scale.Min = 0;

                    LineItem myLine = myPane.AddCurve(RM.GetString("QtyGraisseInj"), list, Color.Blue, SymbolType.Circle);
                    myLine.Line.Width = 2.0F;
                    myLine.Symbol.Type = SymbolType.Star;

                    myLine = myPane.AddCurve(RM.GetString("TolMax"), listTolQtMax, Color.Red, SymbolType.Circle);
                    myLine = myPane.AddCurve(RM.GetString("TolMin"), listTolQtMin, Color.Red, SymbolType.Circle);
                    myLine = myPane.AddCurve(RM.GetString("QtyGraisseNom"), listTolQtNom, Color.Green, SymbolType.Circle);

                    /*
                    double QRef = Convert.ToDouble(dtHistFilter[dtHistFilter.Length - 1]["QtyRef"].ToString());
                    double TolGr = Convert.ToDouble(dtHistFilter[dtHistFilter.Length - 1]["TolGraisse"].ToString());

                    double TolGrMax = QRef + TolGr;
                    myPane.GraphObjList.Add(new LineObj(Color.Red, myPane.XAxis.Scale.Min, TolGrMax, myPane.XAxis.Scale.Max, TolGrMax));
                    double TolGrMin = QRef - TolGr;
                    myPane.GraphObjList.Add(new LineObj(Color.Red, myPane.XAxis.Scale.Min, TolGrMin, myPane.XAxis.Scale.Max, TolGrMin));
                    double TolGrNom = Convert.ToDouble(dtHist[0].QtyRef.ToString());
                    myPane.GraphObjList.Add(new LineObj(Color.Green, myPane.XAxis.Scale.Min, TolGrNom, myPane.XAxis.Scale.Max, TolGrNom));
                 

                    PointPairList dummy = new PointPairList();
                    myLine = myPane.AddCurve(RM.GetString("TolMax"), dummy, Color.Red, SymbolType.Circle);
                    myLine = myPane.AddCurve(RM.GetString("TolMin"), dummy, Color.Red, SymbolType.Circle);
                    myLine = myPane.AddCurve(RM.GetString("QtyGraisseNom"), dummy, Color.Green, SymbolType.Circle);
                    */
                    GraphQuantite.AxisChange();
                    GraphQuantite.Refresh();
                }
                else
                {
                    GraphQuantite.Visible = false;
                    labelNoData.Text = RM.GetString("MsgNoData");
                    labelNoData.Visible = true;

                }
                
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void tabControlGraph_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGraphics();
        }

        private void dtDebut_ValueChanged(object sender, EventArgs e)
        {
            if (dtDebut.Value >= dtFin.Value)
            {
                MessageBox.Show(RM.GetString("DateDebutSupEgal"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtDebut.Value = dtFin.Value.AddMonths(-1);
                
            }
            FenPrincipal.TransponderDateDebut = dtDebut.Value;
           RefreshGraphics();
        }

        private void dtFin_ValueChanged(object sender, EventArgs e)
        {
            if (dtDebut.Value >= dtFin.Value)
            {
                MessageBox.Show(RM.GetString("DateFinLessEgal"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtFin.Value = dtDebut.Value.AddMonths(1);
            }
            FenPrincipal.TransponderDateFin = dtFin.Value;
            RefreshGraphics();
        }

        private void RefreshGraphics()
        {
            switch (tabControlGraph.SelectedIndex)
            {
                case 0: // quantité
                    {
                        LoadGraphQuantite();
                    } break;
                case 1: // pression
                    {
                        LoadGraphPress();
                    } break;
                case 2: // anomalies
                    {
                        LoadGraphAnomalies();
                    } break;

            }
        }

        private void TxtPressionMin_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (TxtPressionMin.Value >= TxtPressionMax.Value)
                    TxtPressionMax.Value = TxtPressionMin.Value + 2;

                if (((TxtPressionMax.Value - TxtPressionMin.Value) % 2) != 0)
                {
                    if (PressionMinPrevValue < TxtPressionMin.Value)
                    {
                        if (TxtPressionMax.Value == TxtPressionMax.Maximum)
                            TxtPressionMax.Value = TxtPressionMax.Value - 1;

                        TxtPressionMax.Value = TxtPressionMax.Value + 1;
                    }
                    else
                    {
                        TxtPressionMax.Value = TxtPressionMax.Value - 1;
                    }
                }

                TxtPressRef.Text = (TxtPressionMin.Value + ((TxtPressionMax.Value - TxtPressionMin.Value) / 2)).ToString().Replace('.', ',');
                numTolPress.Text = ((TxtPressionMax.Value - TxtPressionMin.Value) / 2).ToString().Replace('.', ',');

                PressionMinPrevValue = TxtPressionMin.Value;
            }
            catch (Exception ex)
            {
                TxtPressionMin.Value = PressionMinPrevValue;
            }
        }

        private void TxtPressionMax_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (TxtPressionMax.Value < 2) TxtPressionMax.Value = 2;

                if (TxtPressionMin.Value >= TxtPressionMax.Value)
                    TxtPressionMin.Value = TxtPressionMax.Value - 2;



                if (((TxtPressionMax.Value - TxtPressionMin.Value) % 2) != 0)
                {
                    if (PressionMaxPrevValue < TxtPressionMax.Value)
                    {
                        TxtPressionMax.Value = TxtPressionMax.Value + 1;
                    }
                    else
                    {
                        if (TxtPressionMax.Value > TxtPressionMax.Minimum)
                            TxtPressionMax.Value = TxtPressionMax.Value - 1;
                        else
                            TxtPressionMin.Value = 1;


                    }
                }

                TxtPressRef.Text = (TxtPressionMin.Value + ((TxtPressionMax.Value - TxtPressionMin.Value) / 2)).ToString().Replace('.', ',');
                numTolPress.Text = ((TxtPressionMax.Value - TxtPressionMin.Value) / 2).ToString();

                PressionMaxPrevValue = TxtPressionMax.Value;
            }
            catch (Exception ex)
            {
                TxtPressionMax.Value = PressionMaxPrevValue;
            }
        }

        private void Txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            NumberFormatInfo fi = CultureInfo.CurrentCulture.NumberFormat;

            string c = e.KeyChar.ToString();
            if (char.IsDigit(c, 0))
                return;

            //if ((SelectionStart == 0) && (c.Equals(fi.NegativeSign)))
            //    return;

            // copy/paste
            if ((((int)e.KeyChar == 22) || ((int)e.KeyChar == 3))
                && ((ModifierKeys & Keys.Control) == Keys.Control))
                return;

            if (e.KeyChar == '\b')
                return;

            e.Handled = true;
        }










    }
}
