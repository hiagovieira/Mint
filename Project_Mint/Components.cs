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
    public partial class Components : Form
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

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        int idComp;

        public int IdComp
        {
            get { return idComp; }
            set { idComp = value; }
        }

        public string tmpId;
        public string tmpNomC;
        public string tmpNomM;
        public string tmpNumM;
        public int tmpNivDanger;
        public string tmpDesc;

        List<int> ListIdMach;

        #endregion

        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }

        public Components(Users u, int _idComp,int _mode,FenPrincipal _fen,int _IdMach)
        {
            InitializeComponent();
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);
            // TODO: This line of code loads data into the 'mINTDataSet.COMPONENTS' table. You can move, or remove it, as needed.
            this.cOMPONENTSTableAdapter.Fill(this.mINTDataSet.COMPONENTS);

            CurrentUser = u;
            IdComp = _idComp;
            HideComponents();
            switch (_mode)
            {
                case 1:
                    EnableComponents();
                    break;
                case 2:
                    PushAdd(_IdMach);
                    break;
                case 3:
                    break;
                case 4:
                    PushDel();
                    break;
            }
            Fen = _fen;
        }        
        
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

        private void Components_Load(object sender, EventArgs e)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.Components", typeof(Components).Assembly);
            
            ListIdMach = new List<int>();
            
            
            //RefreshGridNomMachine();
            AfficherTexte();
            ShowLevel0();
            //if(dataGridCompontents.Rows.Count>0)
            //    RefreshDataFromGrid(0);
            DetectUserRights();
            RefreshData(IdComp);
        }

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["CompAjout"].ToString().Equals("False"))
                    BAjouterComponents.Enabled = false;
                if (dr["CompSuppr"].ToString().Equals("False"))
                    BSupprimerComponents.Enabled = false;
                if (dr["CompModif"].ToString().Equals("False"))
                    BModifierComponents.Enabled = false;
            }
        }

        private void ShowLevel0()
        {
            rbLvl0.Checked = true;
            rbLvl0.BackColor = Color.Red;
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
            LComponentID.Visible = true;
            LComponentName.Visible = true;
            LMachineName.Visible = true;
            LComponentDesc.Visible = true;
            TxtIdComponent.Visible = true;
            TxtNumComponent.Visible = true;
            CbbMachineList.Visible = true;
            //TxtNumMachine.Visible = true;
            //LNumMachine.Visible = true;
            LFacultatif.Visible = true;
            TxtDescriptionComponent.Visible = true;
            LEtoile.Visible = true;
            DisableComponents();
        }

        private void EnableComponents()
        {
            TxtIdComponent.Enabled = false;
            TxtNumComponent.Enabled = false;
            CbbMachineList.Enabled = false;
            TxtDescriptionComponent.Enabled = false;
            //TxtNumMachine.Enabled = false;
            rbLvl0.Enabled = false;
            rbLvl1.Enabled = false;
            rbLvl2.Enabled = false;
            rbLvl3.Enabled = false;
            rbLvl4.Enabled = false;
            rbLvl5.Enabled = false;
        }

        private void DisableComponents()
        {
            TxtIdComponent.Enabled = true;
            TxtNumComponent.Enabled = true;
            CbbMachineList.Enabled = true;
            TxtDescriptionComponent.Enabled = true;
            //TxtNumMachine.Enabled = true;
            rbLvl0.Enabled = true;
            rbLvl1.Enabled = true;
            rbLvl2.Enabled = true;
            rbLvl3.Enabled = true;
            rbLvl4.Enabled = true;
            rbLvl5.Enabled = true;
        }

        private void SetTmpData()
        {
            tmpDesc = TxtDescriptionComponent.Text;
            tmpId = TxtIdComponent.Text;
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
            tmpNomC = TxtNumComponent.Text;
            tmpNomM = CbbMachineList.Text;
            tmpNumM = TxtNumMachine.Text;
        }

        public void GetTmpData()
        {
            TxtDescriptionComponent.Text = tmpDesc;
            TxtIdComponent.Text = tmpId;
            if (tmpNivDanger.Equals(0))
                rbLvl0.Checked = true;
            if (tmpNivDanger.Equals(1))
                rbLvl1.Checked = true;
            if (tmpNivDanger.Equals(2))
                rbLvl2.Checked = true;
            if (tmpNivDanger.Equals(3))
                rbLvl3.Checked = true;
            if (tmpNivDanger.Equals(4))
                rbLvl4.Checked = true;
            if (tmpNivDanger.Equals(5))
                rbLvl5.Checked = true;
            TxtNumComponent.Text = tmpNomC;
            CbbMachineList.Text = tmpNomM;
            TxtNumMachine.Text = tmpNumM;
        }

        private void BAjouterComponents_Click(object sender, EventArgs e)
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
                if(tmp.Equals(""))
                    tmp = dr["NumSerieModule"].ToString();
                else
                    tmp += "," + dr["NumSerieModule"].ToString();
            }
            if(!tmp.Equals(""))
                MessageBox.Show(RM.GetString("MsgWarning") + tmp, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowButtons()
        {
            BAjouterComponents.Enabled = true;
            BSupprimerComponents.Enabled = true;
            BModifierComponents.Enabled = true;
        }

        private void HiddeButtons()
        {
            BAjouterComponents.Enabled = false;
            BSupprimerComponents.Enabled = false;
            BModifierComponents.Enabled = false;
        }

        private void PushAdd(int _IdMach)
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
            //LComponentID.Visible = false;
            TxtIdComponent.Enabled = false;
            ResetData();
            HiddeButtons();
            try
            {
                if (!_IdMach.Equals(-1))
                {
                    MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                    MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
                    taMach.Fill(dtMach);
                    
                    int index = 0;                
                    foreach (DataRow dr in dtMach)
                    {
                        if (Convert.ToInt32(dr["MachineID"].ToString()).Equals(_IdMach))
                            break;
                        index += 1;
                    }
                    CbbMachineList.SelectedIndex = index;
                    TxtNumMachine.Text = CbbMachineList.SelectedValue.ToString();
                }
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void ResetData()
        {
            TxtIdComponent.Text = "";
            TxtNumComponent.Text = "";
            TxtDescriptionComponent.Text = "";
            CbbMachineList.SelectedItem = 0;
            rbLvl0.Checked = true;
        }

        private void bokSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                FenPrincipal.FlagChangeEvent = true;
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
                SetModifDate();

                int componentId = Int32.Parse(TxtIdComponent.Text);

                taComponent.UpdateStatus2("DISABLED", componentId);
                taNipple.UpdateStatusCompID("DISABLED", componentId);

                ResetData();
                MessageBox.Show(RM.GetString("DeleteComponent"), RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
                HideComponents();
                //Ecrire dans la table log si le parametre est activé
                //if (FenPrincipal.logStatus.Equals("True"))
                //{
                //    FonctionGlobale fct = new FonctionGlobale();
                //    fct.WriteLog(CurrentUser, "Suppression composant", "");
                //}
                //RefreshDataFromGrid(0);
                Fen.RemoveNodeFromBothTreeViewsByKey("C" + componentId);
                this.Close();
                ShowButtons();
            }
            catch (Exception ex) { ex.ToString(); ShowButtons(); }
        }

        private void bokAjouter_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            //bool flagExist = false;
            int level=0;
            //Tester les champs vide
            if (TxtNumComponent.Text != "" && TxtNumMachine.Text != "" && TxtNumComponent.Text.Contains("/"))
            {
                SetModifDate();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                if (rbLvl0.Checked.Equals(true))
                    level = 0;
                else
                {
                    if (rbLvl1.Checked.Equals(true))
                        level = 1;
                    else
                    {
                        if (rbLvl2.Checked.Equals(true))
                            level = 2;
                        else
                        {
                            if (rbLvl3.Checked.Equals(true))
                                level = 3;
                            else
                            {
                                if (rbLvl4.Checked.Equals(true))
                                    level = 4;
                                else
                                    level = 5;
                            }
                        }
                    }
                }
                //Verifier doublon nom composant
                //taComponent.Fill(dtComponent);
                //foreach (DataRow dr in dtComponent)
                //{
                //    if (dr["ComponentName"].ToString().Equals(TxtNumComponent.Text))
                //        flagExist = true;
                //}

                //if (flagExist.Equals(false))
                //{
                    taComponent.Insert(TxtNumComponent.Text, TxtDescriptionComponent.Text, Int32.Parse(TxtNumMachine.Text), "ACTIVATED", level,255);
                    int? newComponentId = taComponent.SelectMAXID();
                    TxtIdComponent.Text = newComponentId.ToString();    
                
                //Refresh du datagrid
                    taMach.UpdateProgRFID(255, Int32.Parse(TxtNumMachine.Text));
                    MessageBox.Show(RM.GetString("AddComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideComponents();
                    //Ecrire dans la table log si le parametre est activé
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Ajout composant", "");
                    //}
                    //RefreshDataFromGrid(0);
                    EnableComponents();
                    Fen.AddAndSelectNewlyCreatedComponent(TxtIdComponent.Text, TxtNumComponent.Text, TxtNumMachine.Text);
                //}
                //else
                //    MessageBox.Show(RM.GetString("ComponentExist"), RM.GetString("Information"));
            }
            else
                MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowButtons();
        }

        private void BokModifier_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            //Tester les champs vide
            if (TxtNumComponent.Text != "" && TxtNumMachine.Text != "" && TxtNumComponent.Text.Contains("/"))
            {
                int componentId = Int32.Parse(TxtIdComponent.Text);
                int machineId = Int32.Parse(TxtNumMachine.Text);
                string componentName = TxtNumComponent.Text;

                SetModifDate();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
                taComponent.UpdateQuery(componentName, TxtDescriptionComponent.Text, machineId, GetDangerLvl(), componentId);
                //Refresh du datagrid

                MessageBox.Show(RM.GetString("ModifComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                HideComponents();
                //Ecrire dans la table log si le parametre est activé
                //if (FenPrincipal.logStatus.Equals("True"))
                //{
                //    FonctionGlobale fct = new FonctionGlobale();
                //    fct.WriteLog(CurrentUser, "Modification composant", "");
                //}
                //RefreshDataFromGrid(0);
                EnableComponents();
                Fen.MoveChildNodeToParentInBothTreeViewsByKey("C" + componentId, "M" + machineId);
                Fen.RenameNodeInBothTreeViewsByKey("C" + componentId, componentName);
            }
            else
            {
                MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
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

        private void BCancelModif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            //RefreshDataFromGrid(-1);
            EnableComponents();
            GetTmpData();
            ShowButtons();
        }

        private void bCancelSupprimer_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            //RefreshDataFromGrid(-1);
            ShowButtons();
        }

        private void bCancelAjout_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            ResetData();
            HideComponents();
            EnableComponents();
            GetTmpData();
            //RefreshDataFromGrid(0);
            ShowButtons();
        }

        private void BSupprimerComponents_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
            PushDel();
            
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
                LComponentID.Visible = true;
                TxtIdComponent.Visible = true;
                ShowComponents();
                EnableComponents();
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BModifierComponents_Click(object sender, EventArgs e)
        {
            AfficheMsgWarning();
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
                LComponentID.Visible = true;
                TxtIdComponent.Visible = true;
                ShowComponents();
                TxtIdComponent.Enabled = false;
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
       
        private void CbbMachineList_SelectedIndexChanged(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            try
            {
                TxtNumMachine.Text = CbbMachineList.SelectedValue.ToString();
            }
            catch (Exception ex)
            { ex.ToString(); }
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");

            this.LComponentName.Text = RM.GetString("LNomRecherche");
            this.LMachineName.Text = RM.GetString("LMachineName");
            this.LNumMachine.Text = RM.GetString("LNumRecherche");
            this.LComponentDesc.Text = RM.GetString("LDescRecherche");
            this.LFacultatif.Text = RM.GetString("LFacultatif");
            this.BAjouterComponents.Text = RM.GetString("BAjouterComponents");
            this.BSupprimerComponents.Text = RM.GetString("BSupprimerComponents");
            this.BModifierComponents.Text = RM.GetString("BModifierComponents");
            this.bokAjouter.Text = RM.GetString("Ok");
            this.BokModifier.Text = RM.GetString("Ok");
            this.bokSupprimer.Text = RM.GetString("Ok");
            this.bCancelAjout.Text = RM.GetString("Cancel");
            this.BCancelModif.Text = RM.GetString("Cancel");
            this.bCancelSupprimer.Text = RM.GetString("Cancel");
            this.LNiveauDanger.Text = RM.GetString("LNiveauDanger");
            this.labelNomMachineEquipement.Text = RM.GetString("labelNomMachineEquipement");

        }

        public void SetModifDate()
        {
            MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
            taDateModif.UpdateArborescence(DateTime.Now);
        }

        private void Components_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Composant");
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

        public void RefreshData(int idComp)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();

            taComponent.FillBy1(dtComponent, idComp);
            foreach (DataRow dr in dtComponent)
            {
                TxtIdComponent.Text = dr["ComponentID"].ToString();
                TxtNumComponent.Text = dr["ComponentName"].ToString();
                TxtNumMachine.Text = dr["MachineryID"].ToString();
                taMachine.FillBy2(dtMachine,Convert.ToInt32(dr["MachineryID"].ToString()));
                //CbbMachineList.Text = dtMachine[0].MachineName;
                CbbMachineList.SelectedValue = dtMachine[0].MachineID;
                TxtDescriptionComponent.Text = dr["ComponentDesc"].ToString();
                switch (dr["DangerLevel"].ToString())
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

    }
}
