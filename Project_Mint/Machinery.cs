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

namespace Project_Mint
{
    public partial class Machinery : Form
    {
        #region data
        #region Print member
        StringFormat strFormat; //Used to format the grid rows.
        ArrayList arrColumnLefts = new ArrayList();//Used to save left coordinates of columns
        ArrayList arrColumnWidths = new ArrayList();//Used to save column widths
        int iCellHeight = 0; //Used to get/set the datagridview cell height
        int iTotalWidth = 0; //
        int iRow = 0;//Used as counter
        bool bFirstPage = false; //Used to check whether we are printing first page
        bool bNewPage = false;// Used to check whether we are printing a new page
        int iHeaderHeight = 0; //Used for the header height
        #endregion

        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        Users currentUser = null;

        public string tmpId;
        public string tmpNum;
        public string tmpNom;
        public string tmpDesc;
        public int tmpNivDanger;

        private FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        #endregion

        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }

        public Machinery(Users u,int idMach,int mode,FenPrincipal _fen)
        {
            InitializeComponent();
            CurrentUser = u;
            if(!idMach.Equals(-1))
                RefreshData(idMach);
            HideComponents();
            switch (mode)
            {
                case 1:
                    EnableComponents();
                    break;
                case 2:
                    PushAdd();
                    break;
                case 3:
                    
                    break;
                case 4:
                    PushDel();
                    break;
            }
            Fen = _fen;
            
        }

        //private void test()
        //{
        //    DisableComponents();
        //    TxtIdMachine.Enabled = true;
        //}

        public bool IsNumeric(string Nombre)
        {
            try
            {
                int.Parse(Nombre);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void Machinery_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            RM = new System.Resources.ResourceManager("Project_Mint.Machinery", typeof(Machinery).Assembly);
            
            AfficherTexte();
            //if (DataGridMachine.Rows.Count > 0)
            //    RefreshDataInfo(0);
            DetectUserRights();
        }

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["MachAjout"].ToString().Equals("False"))
                    BAjouterMachine.Enabled = false;
                if (dr["MachSuppr"].ToString().Equals("False"))
                    BSupprimerMachine.Enabled = false;
                if (dr["MachModif"].ToString().Equals("False"))
                    BModifierMachine.Enabled = false;
            }
        }

        public void SetModifDate()
        {
            MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
            taDateModif.UpdateArborescence(DateTime.Now);
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");
            this.LMachineID.Text = RM.GetString("LabelIdMachine");
            this.LMachineNumber.Text = RM.GetString("LabelNumMachine");
            this.LMachineName.Text = RM.GetString("LabelNameMachine");
            this.LMachineDesc.Text = RM.GetString("LabelDescMachine"); 
            this.BAjouterMachine.Text = RM.GetString("ButtonAdd");
            this.BSupprimerMachine.Text = RM.GetString("ButtonDel");
            this.BModifierMachine.Text = RM.GetString("ButtonModif");
            this.BokAjout.Text = RM.GetString("ButtonOk");
            this.BokModifier.Text = RM.GetString("ButtonOk");
            this.BokSupprimer.Text = RM.GetString("ButtonOk");
            this.BCancelAjout.Text = RM.GetString("ButtonCancel");
            this.BCancelModif.Text = RM.GetString("ButtonCancel");
            this.BCancelSuppr.Text = RM.GetString("ButtonCancel");
            this.LFacultatif.Text = RM.GetString("LFacultatif");
            this.LNiveauDanger.Text = RM.GetString("LNiveauDanger");
            this.LMachineNumber.Text = RM.GetString("LabelMachineNumber");
            this.labelDescLigneSection.Text = RM.GetString("labelDescLigneSection");
        }

        private void HideComponents()
        {
            BokAjout.Visible = false;
            BokModifier.Visible = false;
            BokSupprimer.Visible = false;
            BCancelAjout.Visible = false;
            BCancelModif.Visible = false;
            BCancelSuppr.Visible = false;
        }

        private void ShowComponents()
        {            
            LMachineID.Visible = true;
            //LMachineNumber.Visible = true;
            LMachineName.Visible = true;
            LMachineDesc.Visible = true;
            TxtIdMachine.Visible = true;
            //TxtNumMachine.Visible = true;
            TxtNomMachine.Visible = true;
            TxtDescriptionMachine.Visible = true;
            //LFacultatif.Visible = true;
            DisableComponents();
        }

        private void ResetData()
        {
            TxtIdMachine.Text = "";
            TxtNumMachine.Text = "";
            TxtNomMachine.Text = "";
            TxtDescriptionMachine.Text = "";
            rbLvl0.Checked = true;
        }

        private void EnableComponents()
        {
            TxtIdMachine.Enabled = false;
            //TxtNumMachine.Enabled = false;
            TxtNomMachine.Enabled = false;
            TxtDescriptionMachine.Enabled = false;
            rbLvl0.Enabled = false;
            rbLvl1.Enabled = false;
            rbLvl2.Enabled = false;
            rbLvl3.Enabled = false;
            rbLvl4.Enabled = false;
            rbLvl5.Enabled = false;
        }

        private void DisableComponents()
        {
            TxtIdMachine.Enabled = true;
            //TxtNumMachine.Enabled = true;
            TxtNomMachine.Enabled = true;
            TxtDescriptionMachine.Enabled = true;
            rbLvl0.Enabled = true;
            rbLvl1.Enabled = true;
            rbLvl2.Enabled = true;
            rbLvl3.Enabled = true;
            rbLvl4.Enabled = true;
            rbLvl5.Enabled = true;
        }

        private void BAjouterMachine_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            PushAdd();
            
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
            BAjouterMachine.Enabled = true;
            BSupprimerMachine.Enabled = true;
            BModifierMachine.Enabled = true;
        }

        private void HiddeButtons()
        {
            BAjouterMachine.Enabled = false;
            BSupprimerMachine.Enabled = false;
            BModifierMachine.Enabled = false;
        }

        private void PushAdd()
        {
            FenPrincipal.FlagChangeEvent = true;
            tmpDesc = TxtDescriptionMachine.Text;
            tmpId = TxtIdMachine.Text;
            tmpNom = TxtNomMachine.Text;
            tmpNum = TxtNumMachine.Text;
            if (rbLvl0.Checked.Equals(true))
                tmpNivDanger = 0;
            if (rbLvl1.Checked.Equals(true))
                tmpNivDanger = 1;
            if (rbLvl2.Checked.Equals(true))
                tmpNivDanger = 2;
            if (rbLvl3.Checked.Equals(true))
                tmpNivDanger = 3;
            if (rbLvl4.Checked.Equals(true))
                tmpNivDanger = 4;
            if (rbLvl5.Checked.Equals(true))
                tmpNivDanger = 5;
            ShowComponents();
            ResetData();
            BokAjout.Visible = true;
            BokModifier.Visible = false;
            BokSupprimer.Visible = false;
            BCancelAjout.Visible = true;
            BCancelModif.Visible = false;
            BCancelSuppr.Visible = false;            
            TxtIdMachine.Enabled = false;
            HiddeButtons();
        }

        private void BSupprimerMachine_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            PushDel();
            
        }

        private void PushDel()
        {
            FenPrincipal.FlagChangeEvent = true;
            try
            {
                BokAjout.Visible = false;
                BokModifier.Visible = false;
                BokSupprimer.Visible = true;
                BCancelAjout.Visible = false;
                BCancelModif.Visible = false;
                BCancelSuppr.Visible = true;
                LMachineID.Visible = true;
                TxtIdMachine.Visible = true;
                ShowComponents();
                EnableComponents();
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectList"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BModifierMachine_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            FenPrincipal.FlagChangeEvent = true;            
            try
            {
                tmpDesc = TxtDescriptionMachine.Text;
                tmpId = TxtIdMachine.Text;
                tmpNom = TxtNomMachine.Text;
                tmpNum = TxtNumMachine.Text;
                if (rbLvl0.Checked.Equals(true))
                    tmpNivDanger = 0;
                if (rbLvl1.Checked.Equals(true))
                    tmpNivDanger = 1;
                if (rbLvl2.Checked.Equals(true))
                    tmpNivDanger = 2;
                if (rbLvl3.Checked.Equals(true))
                    tmpNivDanger = 3;
                if (rbLvl4.Checked.Equals(true))
                    tmpNivDanger = 4;
                if (rbLvl5.Checked.Equals(true))
                    tmpNivDanger = 5;
                BokAjout.Visible = false;
                BokModifier.Visible = true;
                BokSupprimer.Visible = false;
                BCancelAjout.Visible = false;
                BCancelModif.Visible = true;
                BCancelSuppr.Visible = false;
                LMachineID.Visible = true;
                TxtIdMachine.Visible = true;
                ShowComponents();
                TxtIdMachine.Enabled = false;
                //TxtNumMachine.Enabled = false;
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectList"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BokSupprimer_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            DialogResult reply = MessageBox.Show(RM.GetString("DelQuestion"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (reply == DialogResult.Yes)
            {
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp=new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                SetModifDate();

                int machineId = Int32.Parse(TxtIdMachine.Text);
                try
                {
                    //Modifier le status de la machine,des composants,des points de graissage
                    taMachine.UpdateStatutFromID("DISABLED", machineId);
                    taComponent.FindByIDMachine(dtComp, machineId);
                    foreach (DataRow dr in dtComp)
                    {
                        taComponent.UpdateStatus("DISABLED", Int32.Parse(dr["MachineryID"].ToString()));
                        taTransponder.UpdateStatusCompID("DISABLED", Int32.Parse(dr["ComponentID"].ToString()));
                    }                   
                    
                    //Supprimer la machine des groupes
                    string list = string.Empty, tmp = string.Empty;
                    string[] split = null;

                    taGroup.Fill(dtGroup);
                    foreach (DataRow dr in dtGroup)
                    {
                        list = dr["ListeNumMachine"].ToString();
                        split = list.Split(';');
                        foreach (string str in split)
                        {
                            if (!str.Equals(""))
                            {
                                if (!str.Equals(TxtIdMachine.Text))
                                    tmp = tmp + str + ";";
                            }
                        }
                        taGroup.UpdateListMachFromID(tmp, Convert.ToInt32(dr["NumGroupTransponder"].ToString()));
                        tmp = string.Empty;
                    }
                }
                catch (Exception ex) { ex.ToString(); }
                //Refresh du datagrid
                //taMachine.Fill(dtMachine);
                //DataGridMachine.DataSource = dtMachine;
                ResetData();
                MessageBox.Show(RM.GetString("DelMachine"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                HideComponents();
                Fen.RemoveNodeFromBothTreeViewsByKey("M" + machineId);
                //Ecrire dans la table log si le parametre est activé
                //if (FenPrincipal.logStatus.Equals("True"))
                //{
                //    FonctionGlobale fct = new FonctionGlobale();
                //    fct.WriteLog(CurrentUser, "Suppression machine", "");
                //}
                this.Close();
            }
            ShowButtons();
        }

        private int GetDangerLvl()
        {
            int nbr = 0;
            if (rbLvl0.Checked.Equals(true))
                nbr = 0;
            if (rbLvl1.Checked.Equals(true))
                nbr = 1;
            if (rbLvl2.Checked.Equals(true))
                nbr = 2;
            if (rbLvl3.Checked.Equals(true))
                nbr = 3;
            if (rbLvl4.Checked.Equals(true))
                nbr = 4;
            if (rbLvl5.Checked.Equals(true))
                nbr = 5;
            return nbr;
        }

        private void SetDangerLvl(int lvl)
        {
            if (lvl.Equals(0))
                rbLvl0.Checked = true;
            if (lvl.Equals(1))
                rbLvl1.Checked = true;
            if (lvl.Equals(2))
                rbLvl2.Checked = true;
            if (lvl.Equals(3))
                rbLvl3.Checked = true;
            if (lvl.Equals(4))
                rbLvl4.Checked = true;
            if (lvl.Equals(5))
                rbLvl5.Checked = true;
        }

        private void BokModifier_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            //Tester les champs vide
            if (TxtNomMachine.Text != "" && TxtNomMachine.Text.Contains("/")) //TxtNumMachine.Text != "" &&
            {
                if (IsNumeric(TxtNumMachine.Text))
                {
                    MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                    MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
                    taMachine.UpdateQuery(Int32.Parse(TxtNumMachine.Text), TxtNomMachine.Text, TxtDescriptionMachine.Text, GetDangerLvl(), Int32.Parse(TxtIdMachine.Text));
                    //Refresh du datagrid
                    SetModifDate();
                    //taMachine.Fill(dtMachine);
                    //DataGridMachine.DataSource = dtMachine;
                    //ResetData();
                    MessageBox.Show(RM.GetString("ChangeMachine"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideComponents();
                    EnableComponents();
                    //Ecrire dans la table log si le parametre est activé
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Modification machine", "");
                    //}
                    Fen.RenameNodeInBothTreeViewsByKey('M' + TxtIdMachine.Text, TxtNomMachine.Text);
                    //RefreshDataInfo(0);
                }
                else
                {
                    MessageBox.Show(RM.GetString("EnterNumber"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowButtons();
        }

        private void BokAjout_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            //bool flagExist = false;

            //Tester les champs vide
            if (TxtNomMachine.Text != "" && TxtNomMachine.Text.Contains("/")) //TxtNumMachine.Text != "" && 
            {
                //if (IsNumeric(TxtNumMachine.Text))
                //{
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
                SetModifDate();
                //Verifier le nom machine pour doublon
                //taMachine.Fill(dtMachine);
                //foreach (DataRow dr in dtMachine)
                //{
                //    if (dr["MachineName"].ToString().Equals(TxtNomMachine.Text))
                //        flagExist = true;
                //}

                //if (flagExist.Equals(false))
                //{
                int? maxMachineNum = taMachine.SelectMAXMachineNum();
                if (maxMachineNum == null)
                    maxMachineNum = 1;
                else maxMachineNum = maxMachineNum + 1;


                //Tester si le numéro de machine existe déja
                dtMachine = taMachine.SelectID(maxMachineNum);
                if (dtMachine.Count > 0)
                    MessageBox.Show(RM.GetString("NumExist"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    TxtNumMachine.Text = maxMachineNum.ToString();
                    taMachine.Insert(Int32.Parse(TxtNumMachine.Text), TxtNomMachine.Text, TxtDescriptionMachine.Text, "ACTIVATED", 255, GetDangerLvl());
                    //Refresh Treeview
                    TxtIdMachine.Text = taMachine.SelectMAX().ToString();
                    MessageBox.Show(RM.GetString("AddMachine"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideComponents();
                    //Ecrire dans la table log si le parametre est activé
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Ajout machine", "");
                    //}
                    EnableComponents();
                    Fen.AddAndSelectNewlyCreatedMachine(TxtNumMachine.Text, TxtNomMachine.Text);
                }
                //}
                //else
                //    MessageBox.Show(RM.GetString("ComponentExist"), RM.GetString("Information"));                    
                //}
                //else
                //{
                //    MessageBox.Show(RM.GetString("EnterNumber"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
            }
            else
            {
                MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                
            ShowButtons();
        }

        private void BCancelAjout_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            ResetData();
            HideComponents();
            EnableComponents();
            TxtDescriptionMachine.Text = tmpDesc;
            TxtIdMachine.Text = tmpId;
            TxtNomMachine.Text = tmpNom;
            TxtNumMachine.Text = tmpNum;
            SetDangerLvl(tmpNivDanger);
            ShowButtons();
        }

        private void BCancelSuppr_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            ShowButtons();
        }

        private void BCancelModif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            EnableComponents();
            TxtDescriptionMachine.Text = tmpDesc;
            TxtIdMachine.Text = tmpId;
            TxtNomMachine.Text = tmpNom;
            TxtNumMachine.Text = tmpNum;
            SetDangerLvl(tmpNivDanger);
            ShowButtons();
        }
       
        private void Machinery_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Machine");
        }

        public void RefreshData(int idMach)
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();

            taMachine.FillBy2(dtMachine, idMach);
            foreach (DataRow r in dtMachine)
            {
                TxtIdMachine.Text = r["MachineID"].ToString();
                TxtNomMachine.Text = r["MachineName"].ToString();
                TxtNumMachine.Text = r["MachineNumber"].ToString();
                TxtDescriptionMachine.Text = r["MachineDesc"].ToString();
                switch (r["DangerLevel"].ToString())
                {
                    case "0":
                        rbLvl0.Checked = true;
                        break;
                    case "1":
                        rbLvl1.Checked = true;
                        break;
                    case "2":
                        rbLvl2.Checked = true;
                        break;
                    case "3":
                        rbLvl3.Checked = true;
                        break;
                    case "4":
                        rbLvl4.Checked = true;
                        break;
                    case "5":
                        rbLvl5.Checked = true;
                        break;
                }
            }
        }

        private void rbLvl0_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLvl0.Checked.Equals(true))
                rbLvl0.BackColor = Color.Red;
            else
                rbLvl0.BackColor = Color.Transparent;
        }

        private void rbLvl1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLvl1.Checked.Equals(true))
                rbLvl1.BackColor = Color.Red;
            else
                rbLvl1.BackColor = Color.Transparent;
        }

        private void rbLvl2_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLvl2.Checked.Equals(true))
                rbLvl2.BackColor = Color.Red;
            else
                rbLvl2.BackColor = Color.Transparent;
        }

        private void rbLvl3_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLvl3.Checked.Equals(true))
                rbLvl3.BackColor = Color.Red;
            else
                rbLvl3.BackColor = Color.Transparent;
        }

        private void rbLvl4_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLvl4.Checked.Equals(true))
                rbLvl4.BackColor = Color.Red;
            else
                rbLvl4.BackColor = Color.Transparent;
        }

        private void rbLvl5_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLvl5.Checked.Equals(true))
                rbLvl5.BackColor = Color.Red;
            else
                rbLvl5.BackColor = Color.Transparent;
        }
    }
}

