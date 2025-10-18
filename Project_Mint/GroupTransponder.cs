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
    public partial class GroupTransponder : Form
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

        public bool flag;

        Users currentUser = null;

        private int idGroup;

        public int IdGroup
        {
            get { return idGroup; }
            set { idGroup = value; }
        }

        private string tmpId;

        public string TmpId
        {
            get { return tmpId; }
            set { tmpId = value; }
        }

        private string tmpNomGroup;

        public string TmpNomGroup
        {
            get { return tmpNomGroup; }
            set { tmpNomGroup = value; }
        }

        private string tmpNumLub;

        public string TmpNumLub
        {
            get { return tmpNumLub; }
            set { tmpNumLub = value; }
        }

        private string tmpNomLub;

        public string TmpNomLub
        {
            get { return tmpNomLub; }
            set { tmpNomLub = value; }
        }

        private string tmpEtat;

        public string TmpEtat
        {
            get { return tmpEtat; }
            set { tmpEtat = value; }
        }

        private string tmpRefNipple;

        public string TmpRefNipple
        {
            get { return tmpRefNipple; }
            set { tmpRefNipple = value; }
        }

        private List<int> tmpListMach;

        public List<int> TmpListMach
        {
            get { return tmpListMach; }
            set { tmpListMach = value; }
        }

        Dictionary<int, int> ListMachineCheck; // (Index dans checkboxList,identifiant BD machine)
        #endregion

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

        public GroupTransponder(Users u ,int _idGroup,int _mode,FenPrincipal _fen)
        {
            ListMachineCheck = new Dictionary<int, int>();
            InitializeComponent();
            CurrentUser = u;
            IdGroup = _idGroup;
            HideComponents();
            LoadMachineList();
            switch (_mode)
            {
                case 1:
                    EnableComponents();                    
                    break;
                case 2:
                    PushAdd();
                    break;
                case 3:
                    PushModif();
                    break;
                case 4:
                    PushDel();
                    break;
            }
            Fen = _fen;
        }

        private void LoadMachineList()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            int index = 0;
            taMach.Fill(dtMach);
            checkedListBoxMachine.Items.Clear();
            ListMachineCheck.Clear();
            foreach (DataRow dr in dtMach)
            {
                checkedListBoxMachine.Items.Add(dr["MachineName"].ToString());
                ListMachineCheck.Add(index,Convert.ToInt32(dr["MachineID"].ToString()));
                index += 1;
            }            
        }

        private void CheckMachineList()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

            if (!TxtIdRoute.Text.Equals(""))
            {
                taGroup.SelectByID(dtGroup, Convert.ToInt32(TxtIdRoute.Text));
                if (dtGroup.Count > 0)
                {
                    string[] split = dtGroup[0].ListeNumMachine.ToString().Split(';');
                    foreach (string str in split)
                    {
                        if (!str.Equals(""))
                        {
                            foreach (KeyValuePair<int, int> kvp in ListMachineCheck)
                            {
                                if (kvp.Value.Equals(Convert.ToInt32(str)))
                                { checkedListBoxMachine.SetItemChecked(Convert.ToInt32(kvp.Key), true); }
                            }
                        }
                    }
                }
            }
        }

        private void GroupTransponder_Load(object sender, EventArgs e)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.GroupTransponder", typeof(GroupTransponder).Assembly);
            // TODO: This line of code loads data into the 'mINTDataSet.NIPPLES' table. You can move, or remove it, as needed.
            this.nIPPLESTableAdapter.Fill(this.mINTDataSet.NIPPLES);
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            // TODO: This line of code loads data into the 'mINTDataSet.LUBRICANTS' table. You can move, or remove it, as needed.
            this.lUBRICANTSTableAdapter.Fill(this.mINTDataSet.LUBRICANTS);
            // TODO: This line of code loads data into the 'mINTDataSet.GROUP_TRANSPONDERS' table. You can move, or remove it, as needed.
            this.gROUP_TRANSPONDERSTableAdapter.Fill(this.mINTDataSet.GROUP_TRANSPONDERS);
            try
            {
                      
            AfficherTexte();
            DetectUserRights();
            RefreshData(IdGroup);
            
            }
            catch (Exception ex)
            { ex.ToString(); }
            try
            {
                TxtNumLubrifiant.Text = cbbNomLubrifiant.SelectedValue.ToString();
            }
            catch (Exception ex) { ex.ToString(); }
            CheckMachineList();
        }

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["GroupeAjout"].ToString().Equals("False"))
                    BAjouterGroupe.Enabled = false;
                if (dr["GroupeSuppr"].ToString().Equals("False"))
                    BSupprimerGroupe.Enabled = false;
                if (dr["GroupeModif"].ToString().Equals("False"))
                    BModifierGroupe.Enabled = false;
                if (dr["GroupeModif"].ToString().Equals("False"))
                    bChangeGroup.Enabled = false;
            }
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");
            this.LGroupID.Text = RM.GetString("LGroupID");
            this.LNomGroupe.Text = RM.GetString("LNomGroupe");
            this.LNumLub.Text = RM.GetString("LNumLub");
            this.LNomLub.Text = RM.GetString("LNomLub");
            this.LListMachine.Text = RM.GetString("LListMachine");
            this.BAjouterGroupe.Text = RM.GetString("BAjouterGroupe");
            this.BSupprimerGroupe.Text = RM.GetString("BSupprimerGroupe");
            this.BModifierGroupe.Text = RM.GetString("BModifierGroupe");
            this.bokAjouter.Text = RM.GetString("Ok");
            this.BokModifier.Text = RM.GetString("Ok");
            this.bokSupprimer.Text = RM.GetString("Ok");
            this.bCancelAjout.Text = RM.GetString("Cancel");
            this.BCancelModif.Text = RM.GetString("Cancel");
            this.bCancelSupprimer.Text = RM.GetString("Cancel");
            this.LEtatMachine.Text=RM.GetString("LEtatMachine");
            this.bChangeGroup.Text = RM.GetString("bChangeGroup");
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

        private void ResetData()
        {
            TxtIdRoute.Text = "";
            TxtNomGroup.Text = "";
            TxtNumLubrifiant.Text = "";
            cbbNomLubrifiant.SelectedItem = 0;
            cbbEtatMachine.SelectedItem = 0;
        }

        private void GroupTransponder_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("GroupTransponder");
        }

        private void BAjouterGroupe_Click(object sender, EventArgs e)
        {
            PushAdd();
            HiddeButtons();
        }

        private void ShowButtons()
        {
            BAjouterGroupe.Enabled = true;
            BSupprimerGroupe.Enabled = true;
            BModifierGroupe.Enabled = true;
            bChangeGroup.Enabled = true;
        }

        private void HiddeButtons()
        {
            BAjouterGroupe.Enabled = false ;
            BSupprimerGroupe.Enabled = false;
            BModifierGroupe.Enabled = false;
            bChangeGroup.Enabled = false;
        }

        private void PushAdd()
        {
            FenPrincipal.FlagChangeEvent = true;
            SetTmpData();
            bokAjouter.Visible = true;
            BokModifier.Visible = false;
            bokSupprimer.Visible = false;
            bCancelAjout.Visible = true;
            BCancelModif.Visible = false;
            bCancelSupprimer.Visible = false;
            DisableComponents();
            TxtIdRoute.Enabled = false;
            ResetData();
        }

        private void EnableComponents()
        {
            TxtIdRoute.Enabled = false;
            TxtNomGroup.Enabled = false;
            TxtNumLubrifiant.Enabled = false;
            cbbNomLubrifiant.Enabled = false;
            cbbEtatMachine.Enabled = false;
            checkedListBoxMachine.Enabled = false;
            bActiverConfig.Enabled = false;
            bDesactiveConfig.Enabled = false;
        }

        private void DisableComponents()
        {
            TxtIdRoute.Enabled = true;
            TxtNomGroup.Enabled = true;
            TxtNumLubrifiant.Enabled = true;
            cbbNomLubrifiant.Enabled = true;
            cbbEtatMachine.Enabled = true;
            checkedListBoxMachine.Enabled = true;
            bActiverConfig.Enabled = true;
            bDesactiveConfig.Enabled = true;
        }

        private void BSupprimerGroupe_Click(object sender, EventArgs e)
        {
            PushDel();
            HiddeButtons();
        }

        private void PushDel()
        {
            FenPrincipal.FlagChangeEvent = true;

            try
            {
                bokAjouter.Visible = false;
                BokModifier.Visible = false;
                bokSupprimer.Visible = true;
                bCancelAjout.Visible = false;
                BCancelModif.Visible = false;
                bCancelSupprimer.Visible = true;
                DisableComponents();
                EnableComponents();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectComponent"), RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void BModifierGroupe_Click(object sender, EventArgs e)
        {
            PushModif();
            HiddeButtons();
        }

        private void PushModif()
        {
            FenPrincipal.FlagChangeEvent = true;

            try
            {
                SetTmpData();
                bokAjouter.Visible = false;
                BokModifier.Visible = true;
                bokSupprimer.Visible = false;
                bCancelAjout.Visible = false;
                BCancelModif.Visible = true;
                bCancelSupprimer.Visible = false;
                DisableComponents();
                TxtIdRoute.Enabled = false;
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void bokSupprimer_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();

            int groupId = Int32.Parse(TxtIdRoute.Text);
            taGroup.UpdateStatus("DISABLED", groupId);
            taTrans.UpdateGroupByGroupID(0, groupId);
            //Refresh du datagrid
            ResetData();
            MessageBox.Show(RM.GetString("DeleteComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            HideComponents();
            //Ecrire dans la table log si le parametre est activé
            //if (FenPrincipal.logStatus.Equals("True"))
            //{
            //    FonctionGlobale fct = new FonctionGlobale();
            //    fct.WriteLog(CurrentUser, "Suppression groupe transponder", "");
            //}
            Fen.RemoveNodeFromBothTreeViewsByKey("P" + groupId);
            this.Close();
            ShowButtons();
        }

        private int CountCheckedMachine()
        {
            int nbr = 0;
            for (int i = 0; i < checkedListBoxMachine.Items.Count; i++)
            {
                if (checkedListBoxMachine.GetItemChecked(i).Equals(true))
                    nbr += 1;
            }
            return nbr;
        }

        private void bokAjouter_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            string tmp=string.Empty;
            string data = string.Empty;
            string tmp2 = string.Empty;
            //Tester les champs vide
            if (TxtNomGroup.Text != "" && TxtNumLubrifiant.Text != "" && CountCheckedMachine() > 0)
            {
                
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();                
                MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

                for (int i = 0; i < checkedListBoxMachine.Items.Count; i++)
                {
                    if (checkedListBoxMachine.GetItemChecked(i).Equals(true))
                    {
                        foreach (KeyValuePair<int, int> kvp in ListMachineCheck)
                        {
                            if (kvp.Key.Equals(i))
                            {
                                if (tmp2.Equals(string.Empty))
                                    tmp2 = kvp.Value.ToString() + ";";
                                else
                                    tmp2 = tmp2 + kvp.Value.ToString() + ";";
                            }
                        }
                    }
                }

                taGroup.Insert(TxtNomGroup.Text, tmp2.ToString(), Convert.ToInt32(TxtNumLubrifiant.Text), 0,cbbEtatMachine.Text,"ACTIVATED");
                
                string[] split = tmp2.Split(';');
                int idGroup=(int)taGroup.SelectMax();
                foreach (string  str in split)
                {
                    if(!str.Equals(""))
                        UpdateGroupNipples(Convert.ToInt32(str), idGroup);
                }
                TxtIdRoute.Text = idGroup.ToString();
                //Refresh du datagrid
                //ResetData();
                MessageBox.Show(RM.GetString("AddComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                HideComponents();
                Fen.RefreshTreeViewGroupAndSelectGroup(idGroup.ToString());
                //Ecrire dans le fichier log si le parametre est activé
                //if (FenPrincipal.logStatus.Equals("True"))
                //{
                //    FonctionGlobale fct = new FonctionGlobale();
                //    fct.WriteLog(CurrentUser, "Ajout groupe transponder", "");
                //}
                EnableComponents();
                
            }
            else
                MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowButtons();
        }

        private void UpdateGroupNipples(int _IdMach,int _IdGroup)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup=new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup=new MINTDataSet.GROUP_TRANSPONDERSDataTable();

            taComp.FindByIDMachine(dtComp, _IdMach);
            taGroup.SelectByID(dtGroup,_IdGroup);
            foreach (DataRow dr in dtComp)
            {
                taNipple.SelectByCompID(dtNipple, Convert.ToInt32(dr["ComponentID"].ToString()));
                foreach (DataRow dr2 in dtNipple)
                {
                    if (dr2["RoadsID"].ToString().Equals("0") && dtGroup[0].NumLubrifiant.ToString().Equals(dr2["LubricantsID"].ToString()) && dtGroup[0].EtatMachine.ToString().Equals(dr2["MachineStatus"].ToString()))
                        taNipple.UpdateGroupID(_IdGroup, Convert.ToInt32(dr2["TransponderID"].ToString()));
                }
            }

        }

        private void BokModifier_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            string tmp=string.Empty;
            string data = string.Empty;
            string tmp2 = string.Empty;

            //Tester les champs vide
            if (TxtNomGroup.Text != "" && TxtNumLubrifiant.Text != "" && CountCheckedMachine ()> 0)
            {
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
                MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans=new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();

                for (int i = 0; i < checkedListBoxMachine.Items.Count; i++)
                {
                    if (checkedListBoxMachine.GetItemChecked(i).Equals(true))
                    {
                        foreach (KeyValuePair<int, int> kvp in ListMachineCheck)
                        {
                            if (kvp.Key.Equals(i))
                            {
                                if (tmp2.Equals(string.Empty))
                                    tmp2 = kvp.Value.ToString() + ";";
                                else
                                    tmp2 = tmp2 + kvp.Value.ToString() + ";";
                            }
                        }
                    }
                }
                //taMachine.Fill(dtMachine);
                //for(int i=0;i<ListMachine.Items.Count;i++)
                //{
                //    if(tmp.Equals(string.Empty))
                //        tmp=ListMachine.Items[i].ToString();
                //    else
                //        tmp=tmp+ ";" +ListMachine.Items[i].ToString();
                //}
                //string[] split = tmp.Split(';');
                //foreach (string morceau in split)
                //{
                //    foreach (DataRow dr in dtMachine)
                //    {
                //        if (morceau.Equals(dr["MachineName"].ToString()))
                //        {
                //            if (tmp2.Equals(string.Empty))
                //                tmp2 = dr["MachineID"].ToString() + ";";
                //            else
                //                tmp2 = tmp2 + dr["MachineID"].ToString() + ";";
                //        }
                //    }
                //}
                int idGroup = Convert.ToInt32(TxtIdRoute.Text);
                taTrans.UpdateGroupByGroupID(0, idGroup);
                taGroup.UpdateQuery(TxtNomGroup.Text, tmp2.ToString(), Convert.ToInt32(TxtNumLubrifiant.Text), 0,cbbEtatMachine.Text, idGroup);
                string[] split = tmp2.Split(';');
                foreach (string str in split)
                {
                    if (!str.Equals(""))
                        UpdateGroupNipples(Convert.ToInt32(str), idGroup);
                }
                //Refresh du datagrid
                //ResetData();
                MessageBox.Show(RM.GetString("ModifComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                HideComponents();
                //Ecrire dans le fichier log si le parametre est activé
                //if (FenPrincipal.logStatus.Equals("True"))
                //{
                //    FonctionGlobale fct = new FonctionGlobale();
                //    fct.WriteLog(CurrentUser, "Modification groupe transponder", "");
                //}
                EnableComponents();
                Fen.RefreshGroupNodes(idGroup.ToString(), split);
            }
            else
                MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowButtons();
        }        

        private void bCancelSupprimer_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            ShowButtons();
        }

        private void bCancelAjout_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            EnableComponents();
            GetTmpData();
            ShowButtons();
        }

        private void BCancelModif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            EnableComponents();
            GetTmpData();
            ShowButtons();
        }

        private void cbbNomLubrifiant_SelectedIndexChanged(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            try
            {
                TxtNumLubrifiant.Text = cbbNomLubrifiant.SelectedValue.ToString();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void RefreshData(int _idGroup)
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();

            string[] split=null;

            taGroup.SelectByID(dtGroup, _idGroup);
            foreach (DataRow dr in dtGroup)
            {
                TxtIdRoute.Text = dr["NumGroupTransponder"].ToString();
                TxtNomGroup.Text = dr["Nom"].ToString();
                TxtNumLubrifiant.Text = dr["NumLubrifiant"].ToString();
                taLub.SelectByID(dtLub,Convert.ToInt32(dr["NumLubrifiant"].ToString()));
                cbbNomLubrifiant.Text=dtLub[0].LubricantName;
                cbbEtatMachine.Text = dr["EtatMachine"].ToString();
                CheckMachineList();
                //split = dr["ListeNumMachine"].ToString().Split(';');
                
                //ListMachine.Items.Clear();
                //foreach (string str in split)
                //{
                //    if(str.Equals(""))
                //        break;
                //    taMach.FillBy2(dtMach, Convert.ToInt32(str));
                //    ListMachine.Items.Add(dtMach[0].MachineName);
                //}

            }
        }

        private void SetTmpData()
        {
            TmpEtat = cbbEtatMachine.Text;
            TmpId = TxtIdRoute.Text;
            TmpListMach = new List<int>();
            for (int i = 0; i < checkedListBoxMachine.Items.Count; i++)
			{
                if(checkedListBoxMachine.GetItemChecked(i).Equals(true))
                    TmpListMach.Add(i);
			}
            TmpNomGroup = TxtNomGroup.Text;
            TmpNomLub = cbbNomLubrifiant.Text;
            TmpNumLub = TxtNumLubrifiant.Text;         
        }

        private void GetTmpData()
        {
            cbbEtatMachine.Text = TmpEtat;
            TxtIdRoute.Text = TmpId;
            checkedListBoxMachine.Items.Clear();
            LoadMachineList();
            foreach (int ind in TmpListMach)
            {
                checkedListBoxMachine.SetItemChecked(ind, true);
            }
            TxtNomGroup.Text = TmpNomGroup;
            cbbNomLubrifiant.Text = TmpNomLub;
            TxtNumLubrifiant.Text = TmpNumLub;
        }

        private void bChangeGroup_Click(object sender, EventArgs e)
        {
            ChangeNippleGroup fenGroup = new ChangeNippleGroup(Convert.ToInt32(TxtIdRoute.Text),Fen);
            fenGroup.Show();
        }

        private void bActiverConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBoxMachine.Items.Count; i++)
            {
                checkedListBoxMachine.SetItemChecked(i, true);
            }
        }

        private void bDesactiveConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBoxMachine.Items.Count; i++)
            {
                checkedListBoxMachine.SetItemChecked(i, false);
            }
        }

     }
}
