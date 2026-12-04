using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Collections;
using Project_Mint.Data;

namespace Project_Mint
{
    public partial class Planification : Form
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
        private System.Resources.ResourceManager RMDays = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public bool flag;

        Users currentUser = null;

        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }

        Dictionary<int, int> ListGroupCheck; // (Index dans checkboxList,identifiant BD groupe)
        #endregion

        public Planification(Users u)
        {
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            CurrentUser = u;
        }

        private void Planification_Load(object sender, EventArgs e)
        {
            ListGroupCheck = new Dictionary<int, int>();
            RM = new System.Resources.ResourceManager("Project_Mint.Planification", typeof(Planification).Assembly);
            RMDays = new System.Resources.ResourceManager("Project_Mint.Configurations", typeof(Configurations).Assembly);

            // TODO: This line of code loads data into the 'mINTDataSet.SCHEDULES' table. You can move, or remove it, as needed.
            this.sCHEDULESTableAdapter.Fill(this.mINTDataSet.SCHEDULES);
            // TODO: This line of code loads data into the 'mINTDataSet.GROUP_TRANSPONDERS' table. You can move, or remove it, as needed.
            this.gROUP_TRANSPONDERSTableAdapter.Fill(this.mINTDataSet.GROUP_TRANSPONDERS);

            var format = "dd/MM/yyyy";
            dtpDebutDate.Value = DateTime.ParseExact("01/" + DateTime.Now.Date.Month.ToString().PadLeft(2, '0') + "/" + DateTime.Now.Date.Year, format, CultureInfo.InvariantCulture); // CultureInfo.CurrentCulture);
            dtpFinDate.Value = DateTime.ParseExact(DateTime.DaysInMonth(DateTime.Now.Date.Year, DateTime.Now.Month).ToString().PadLeft(2, '0') + "/" + DateTime.Now.Date.Month.ToString().PadLeft(2, '0') + "/" + DateTime.Now.Date.Year, format, CultureInfo.InvariantCulture);
            HideComponents();
            RefreshDataGrid();
            AfficherTexte();
            if (dataGridPlanif.Rows.Count > 0)
                RefreshDataFromGrid(0);
            else
                EnableComponents();
            DetectUserRights();

            LoadGroupList();
            CheckGroupList();
            ApplicFiltre();

            cbbHebdo.SelectedIndex = 0;

            EnableComponents();
        }

        private void LoadGroupList()
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

            int index = 0;
            taGroup.Fill(dtGroup);
            checkedListBoxGroup.Items.Clear();
            ListGroupCheck.Clear();
            foreach (DataRow dr in dtGroup)
            {
                checkedListBoxGroup.Items.Add(dr["Nom"].ToString());
                ListGroupCheck.Add(index, Convert.ToInt32(dr["NumGroupTransponder"].ToString()));
                index += 1;
            }
        }

        private void CheckGroupList()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlan = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlan = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

            if (!TxtID.Text.Equals(""))
            {
                taPlan.SelectFromID(dtPlan, Convert.ToInt32(TxtID.Text));

                if (dtPlan.Count > 0)
                {
                    string[] split = dtPlan[0].GroupTransponderID.ToString().Split(';');
                    foreach (string str in split)
                    {
                        if (!str.Equals(""))
                        {
                            foreach (KeyValuePair<int, int> kvp in ListGroupCheck)
                            {
                                if (kvp.Value.Equals(Convert.ToInt32(str)))
                                { checkedListBoxGroup.SetItemChecked(Convert.ToInt32(kvp.Key), true); }
                            }
                        }
                    }
                }
            }
        }

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["PlanAjout"].ToString().Equals("False"))
                    BAjouterPlanif.Enabled = false;
                if (dr["PlanSuppr"].ToString().Equals("False"))
                    BSupprimerPlanif.Enabled = false;
                if (dr["PlanModif"].ToString().Equals("False"))
                    BModifierPlanif.Enabled = false;
            }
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

        private void EnableComponents()
        {
            TxtID.Enabled = false;
            TxtNomPlanif.Enabled = false;
            dateTimePlanif.Enabled = false;
            cbPeriod.Enabled = false;
            gbPeriodicite.Enabled = false;
            gbPlagePeriod.Enabled = false;
            checkedListBoxGroup.Enabled = false;
            bActiverConfig.Enabled = false;
            bDesactiveConfig.Enabled = false;
            txtComment.Enabled = false;
        }

        private void DisableComponents()
        {
            TxtID.Enabled = true;
            TxtNomPlanif.Enabled = true;
            dateTimePlanif.Enabled = true;
            cbPeriod.Enabled = true;
            gbPeriodicite.Enabled = true;
            gbPlagePeriod.Enabled = true;
            checkedListBoxGroup.Enabled = true;
            bActiverConfig.Enabled = true;
            bDesactiveConfig.Enabled = true;
            txtComment.Enabled = true;
        }

        private void RefreshDataGrid()
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroupe = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroupe = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            string tmp = string.Empty, Nom = string.Empty;

            taGroupe.Fill(dtGroupe);

            for (int i = 0; i < dataGridPlanif.Rows.Count; i++)
            {
                //Groupe
                Nom = string.Empty;
                tmp = dataGridPlanif["groupTransponderIDDataGridViewTextBoxColumn", i].Value.ToString();
                CheckGroupList();
                //string[] split = tmp.Split(';');
                //foreach (string morceau in split)
                //{
                //    foreach (DataRow dr in dtGroupe)
                //    {
                //        if (dr["NumGroupTransponder"].ToString().Equals(morceau.ToString()))
                //        {
                //            if (Nom.Equals(string.Empty))
                //                Nom = dr["Nom"].ToString();
                //            else
                //                Nom = Nom.ToString() + "," + dr["Nom"].ToString();
                //        }
                //    }
                //}

                //dataGridPlanif["ListeGroupe", i].Value = Nom.ToString();
            }
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("MainTitle");
            this.LListePlanif.Text = RM.GetString("LListePlanif");
            this.LInfo.Text = RM.GetString("LInfo");
            this.LId.Text = RM.GetString("LId");
            this.LNomPlanif.Text = RM.GetString("LNomPlanif");
            this.LListeGroup.Text = RM.GetString("LListeGroup");
            this.LDatePlanif.Text = RM.GetString("LDatePlanif");
            this.BAjouterPlanif.Text = RM.GetString("BAjouterPlanif");
            this.BSupprimerPlanif.Text = RM.GetString("BSupprimerPlanif");
            this.BModifierPlanif.Text = RM.GetString("BModifierPlanif");
            this.bokAjouter.Text = RM.GetString("Ok");
            this.BokModifier.Text = RM.GetString("Ok");
            this.bokSupprimer.Text = RM.GetString("Ok");
            this.bCancelAjout.Text = RM.GetString("Cancel");
            this.BCancelModif.Text = RM.GetString("Cancel");
            this.bCancelSupprimer.Text = RM.GetString("Cancel");

            LModif.Text = RM.GetString("LModif");
            rbOccurence.Text = RM.GetString("rbOccurence");
            rbPeriod.Text = RM.GetString("rbPeriod");

            this.gbPeriodicite.Text = RM.GetString("gbPeriodicite");
            this.rbQuotidienne.Text = RM.GetString("rbQuotidienne");
            this.rbHebdo.Text = RM.GetString("rbHebdo");
            this.lSemaine.Text = RM.GetString("lSemaine");
            this.rbMenusuelle.Text = RM.GetString("rbMenusuelle");
            this.rbAnnuelle.Text = RM.GetString("rbAnnuelle");
            this.rbAutre.Text = RM.GetString("rbAutre");
            this.gbPlagePeriod.Text = RM.GetString("gbPlagePeriod");
            this.LDebut.Text = RM.GetString("LDebut");

            this.rbFinApres.Text = RM.GetString("rbFinApres");
            this.LOccurence.Text = RM.GetString("LOccurence");
            this.rbFinLe.Text = RM.GetString("rbFinLe");
            this.rbPasdeDate.Text = RM.GetString("rbPasdeDate");
            //DataGridMachine
            dataGridPlanif.Columns["schedulesNameDataGridViewTextBoxColumn"].HeaderText = RM.GetString("GridNom");
            dataGridPlanif.Columns["ListeGroupe"].HeaderText = RM.GetString("GridListeGroupe");
            dataGridPlanif.Columns["plannedDateDataGridViewTextBoxColumn"].HeaderText = RM.GetString("GridDatePlanif");
            dataGridPlanif.Columns["performedDateDataGridViewTextBoxColumn"].HeaderText = RM.GetString("GridDateExec");

            this.LFiltre.Text = RM.GetString("LFiltre");
            this.LDateDu.Text = RM.GetString("LDateDu");
            this.LDateAu.Text = RM.GetString("LDateAu");
            this.bSearch.Text = RM.GetString("bSearch");
            this.bAnnulerRecherche.Text = RM.GetString("Cancel");

            lComment.Text = RM.GetString("lComment");

            labelOption.Text = RM.GetString("labelOption");

            cbPeriod.Text = RM.GetString("cbPeriod");

            cbbAutre.Items.Clear();
            cbbAutre.Items.Add(new ComboBoxItem(RM.GetString("LJours"), "Jour(s)"));
            cbbAutre.Items.Add(new ComboBoxItem(RM.GetString("LMois"), "Mois"));
            cbbAutre.Items.Add(new ComboBoxItem(RM.GetString("LAnnees"), "Ann�e(s)"));

        }

        private void RefreshDataFromGrid(int Row)
        {
            MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
            MINTDataSet.PERIODICITYDataTable dtPeriod = new MINTDataSet.PERIODICITYDataTable();
            try
            {
                if (Row >= 0)
                {
                    TxtID.Text = dataGridPlanif["planningIDDataGridViewTextBoxColumn", Row].Value.ToString();
                    TxtNomPlanif.Text = dataGridPlanif["schedulesNameDataGridViewTextBoxColumn", Row].Value.ToString();
                    dateTimePlanif.Value = Convert.ToDateTime(dataGridPlanif["plannedDateDataGridViewTextBoxColumn", Row].Value);
                    txtComment.Text = dataGridPlanif["Comment", Row].Value.ToString();
                    //ListGroupePlanif.Items.Clear();
                    //string[] listIdGroup = dataGridPlanif["groupTransponderIDDataGridViewTextBoxColumn", Row].Value.ToString().Split(';');
                    //string tmp2 = dataGridPlanif["ListeGroupe", Row].Value.ToString();
                    //string[] split = tmp2.Split(',');
                    //int ind = 0;
                    //foreach (string morceau in split)
                    //{
                    //    ListGroupePlanif.Items.Add(listIdGroup[ind].ToString()+"-"+ morceau.ToString());
                    //    ind+=1;
                    //}
                    LoadGroupList();
                    CheckGroupList();
                    if (!dataGridPlanif["IdPeriodicity", Row].Value.Equals(0))
                    {
                        cbPeriod.Checked = true;
                        taPeriod.SelectFromID(dtPeriod, Convert.ToInt32(dataGridPlanif["IdPeriodicity", Row].Value.ToString()));
                        if (dtPeriod[0].TypePeriodicity.Equals("Quotidienne"))
                            rbQuotidienne.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Hebdo"))
                            rbHebdo.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Mensuelle"))
                            rbMenusuelle.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Annuelle"))
                            rbAnnuelle.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Autre"))
                            rbAutre.Checked = true;
                        dtpDebut.Value = dtPeriod[0].StartPeriodicity; // DSO 18/08

                        if (!dtPeriod[0].FinishAfter.Equals("0"))
                        {
                            rbFinApres.Checked = true;
                            numOccurences.Value = Convert.ToDecimal(dtPeriod[0].FinishAfter);
                        }
                        try
                        {
                            if (!dtPeriod[0].FinishAt.Equals(FenPrincipal.DateTimeMinValue))
                            {
                                rbFinLe.Checked = true;
                                dtFinLe.Value = dtPeriod[0].FinishAt;
                            }
                        }
                        catch (Exception)
                        {
                            rbFinLe.Checked = false;
                            dtFinLe.Value = DateTime.Now;
                        }
                        if (!dtPeriod[0].OtherType.Equals(""))
                        {
                            nudAutre.Value = dtPeriod[0].HebdoWeekNumber;
                            ((ComboBoxItem)cbbAutre.SelectedItem).Value = dtPeriod[0].OtherType;
                        }
                        txtIdPeriod.Text = dtPeriod[0].IdPeriodicity.ToString();
                    }
                    else
                    {
                        txtIdPeriod.Text = "0";
                        cbPeriod.Checked = false;
                    }
                }
                else
                {
                    TxtID.Text = dataGridPlanif["planningIDDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                    TxtNomPlanif.Text = dataGridPlanif["schedulesNameDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                    dateTimePlanif.Value = Convert.ToDateTime(dataGridPlanif["plannedDateDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value);
                    txtComment.Text = dataGridPlanif["Comment", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                    //ListGroupePlanif.Items.Clear();
                    //string[] listIdGroup = dataGridPlanif["groupTransponderIDDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString().Split(';');                    
                    //string tmp2 = dataGridPlanif["ListeGroupe", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                    //string[] split = tmp2.Split(',');
                    //int ind = 0;
                    //foreach (string morceau in split)
                    //{
                    //    ListGroupePlanif.Items.Add(listIdGroup[ind].ToString() + "-" + morceau.ToString());
                    //    ind += 1;
                    //}
                    LoadGroupList();
                    CheckGroupList();
                    if (!dataGridPlanif["IdPeriodicity", dataGridPlanif.SelectedRows[0].Index].Value.Equals(0))
                    {
                        cbPeriod.Checked = true;
                        taPeriod.SelectFromID(dtPeriod, Convert.ToInt32(dataGridPlanif["IdPeriodicity", dataGridPlanif.SelectedRows[0].Index].Value.ToString()));
                        if (dtPeriod[0].TypePeriodicity.Equals("Quotidienne"))
                            rbQuotidienne.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Hebdo"))
                            rbHebdo.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Mensuelle"))
                            rbMenusuelle.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Annuelle"))
                            rbAnnuelle.Checked = true;
                        if (dtPeriod[0].TypePeriodicity.Equals("Autre"))
                            rbAutre.Checked = true;
                        dtpDebut.Value = dtPeriod[0].StartPeriodicity;
                        if (dtPeriod[0].Unlimited.Equals("true"))
                            rbPasdeDate.Checked = true;
                        if (!dtPeriod[0].FinishAfter.Equals("0"))
                        {
                            rbFinApres.Checked = true;
                            numOccurences.Value = Convert.ToDecimal(dtPeriod[0].FinishAfter);
                        }
                        try
                        {
                            if (!dtPeriod[0].FinishAt.Equals(FenPrincipal.DateTimeMinValue))
                            {
                                rbFinLe.Checked = true;
                                dtFinLe.Value = dtPeriod[0].FinishAt;
                            }
                        }
                        catch (Exception)
                        {
                            rbFinLe.Checked = false;
                            dtFinLe.Value = DateTime.Now;
                        }
                        if (!dtPeriod[0].OtherType.Equals(""))
                        {
                            nudAutre.Value = dtPeriod[0].HebdoWeekNumber;
                            ((ComboBoxItem)cbbAutre.SelectedItem).Value = dtPeriod[0].OtherType;
                        }
                        txtIdPeriod.Text = dtPeriod[0].IdPeriodicity.ToString();
                    }
                    else
                    {
                        txtIdPeriod.Text = "0";
                        cbPeriod.Checked = false;
                    }
                }
                EnableComponents();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        //private void cbbGroupe_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    FenPrincipal.FlagChangeEvent = true;
        //    try
        //    {
        //        if (flag.Equals(true))
        //        {
        //            if (!ListGroupePlanif.Items.Contains(cbbGroupe.SelectedValue + "-" + cbbGroupe.Text))
        //            {
        //                if (CheckCompatibleGroup((int)cbbGroupe.SelectedValue).Equals(true))
        //                {
        //                    ListGroupePlanif.Items.Add(cbbGroupe.SelectedValue+"-"+ cbbGroupe.Text);
        //                    //ListIdGroup.Items.Add(cbbGroupe.SelectedValue);
        //                    cbbGroupe.Visible = false;
        //                    ListGroupePlanif.Visible = true;
        //                    flag = false;
        //                }
        //                else
        //                {
        //                    MessageBox.Show(RM.GetString("GroupNotCompatible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    cbbGroupe.Visible = false;
        //                    ListGroupePlanif.Visible = true;
        //                }
        //            }
        //            else
        //            {
        //                MessageBox.Show(RM.GetString("Duplicated"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                cbbGroupe.Visible = false;
        //                ListGroupePlanif.Visible = true;
        //            }
        //        }
        //    }
        //    catch (Exception ex) { }
        //}



        private void ResetData()
        {
            TxtID.Text = "";
            TxtNomPlanif.Text = "";
            dateTimePlanif.Value = DateTime.Now;
            LoadGroupList();
            //ListIdGroup.Items.Clear();
        }

        private void ShowButtons()
        {
            BAjouterPlanif.Enabled = true;
            BSupprimerPlanif.Enabled = true;
            BModifierPlanif.Enabled = true;
        }

        private void HiddeButtons()
        {
            BAjouterPlanif.Enabled = false;
            BSupprimerPlanif.Enabled = false;
            BModifierPlanif.Enabled = false;
        }

        private void BAjouterPlanif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            bokAjouter.Visible = true;
            BokModifier.Visible = false;
            bokSupprimer.Visible = false;
            bCancelAjout.Visible = true;
            BCancelModif.Visible = false;
            bCancelSupprimer.Visible = false;
            DisableComponents();
            ResetData();
            TxtID.Enabled = false;
            cbPeriod.Checked = false;
            rbQuotidienne.Checked = false;
            rbHebdo.Checked = false;
            rbMenusuelle.Checked = false;
            rbAnnuelle.Checked = false;
            rbAutre.Checked = false;
            rbFinApres.Checked = false;
            rbFinLe.Checked = false;
            rbPasdeDate.Checked = false;
            HiddeButtons();
            //lComment.Visible = false;
            //txtComment.Visible = false;
        }

        private void BSupprimerPlanif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            try
            {
                TxtID.Text = dataGridPlanif["planningIDDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                TxtNomPlanif.Text = dataGridPlanif["schedulesNameDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                dateTimePlanif.Value = Convert.ToDateTime(dataGridPlanif["plannedDateDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value);
                //ListGroupePlanif.Items.Clear();
                ////ListIdGroup.Items.Clear();
                //string[] listIdGroup = dataGridPlanif["groupTransponderIDDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString().Split(';');                                 
                //string tmp2 = dataGridPlanif["ListeGroupe", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                //string[] split = tmp2.Split(',');
                //int ind = 0;
                //foreach (string morceau in split)
                //{
                //    ListGroupePlanif.Items.Add(listIdGroup[ind].ToString() + "-" + morceau.ToString());
                //    ind += 1;
                //}
                LoadGroupList();
                CheckGroupList();
                bokAjouter.Visible = false;
                BokModifier.Visible = false;
                bokSupprimer.Visible = true;
                bCancelAjout.Visible = false;
                BCancelModif.Visible = false;
                bCancelSupprimer.Visible = true;
                DisableComponents();
                EnableComponents();
                HiddeButtons();
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BModifierPlanif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            try
            {
                TxtID.Text = dataGridPlanif["planningIDDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                TxtNomPlanif.Text = dataGridPlanif["schedulesNameDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                dateTimePlanif.Value = Convert.ToDateTime(dataGridPlanif["plannedDateDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value);
                //ListGroupePlanif.Items.Clear();
                //string[] listIdGroup = dataGridPlanif["groupTransponderIDDataGridViewTextBoxColumn", dataGridPlanif.SelectedRows[0].Index].Value.ToString().Split(';');                 
                //string tmp2 = dataGridPlanif["ListeGroupe", dataGridPlanif.SelectedRows[0].Index].Value.ToString();
                //string[] split = tmp2.Split(',');
                //int ind = 0;
                //foreach (string morceau in split)
                //{
                //    ListGroupePlanif.Items.Add(listIdGroup[ind].ToString() + "-" + morceau.ToString());
                //    ind += 1;
                //}
                LoadGroupList();
                CheckGroupList();
                bokAjouter.Visible = false;
                BokModifier.Visible = true;
                bokSupprimer.Visible = false;
                bCancelAjout.Visible = false;
                BCancelModif.Visible = true;
                bCancelSupprimer.Visible = false;
                DisableComponents();
                TxtID.Enabled = false;
                HiddeButtons();
                LModif.Visible = true;
                rbOccurence.Visible = true;
                rbOccurence.Checked = true;
                rbPeriod.Visible = true;
            }
            catch (Exception ex)
            {
                ex.ToString();
                MessageBox.Show(RM.GetString("SelectComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bCancelAjout_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            RefreshDataFromGrid(0);
            cbPeriod.Checked = false;
            ShowButtons();
            EnableComponents();
            lComment.Visible = true;
            txtComment.Visible = true;
        }

        private void BCancelModif_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            RefreshDataFromGrid(-1);
            ShowButtons();
            LModif.Visible = false;
            rbOccurence.Visible = false;
            rbPeriod.Visible = false;
            EnableComponents();
        }

        private void bCancelSupprimer_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            HideComponents();
            RefreshDataFromGrid(-1);
            ShowButtons();
            EnableComponents();
        }

        private void bokSupprimer_Click(object sender, EventArgs e)
        {

            FenPrincipal.FlagChangeEvent = true;
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedules = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtSchedules = new MINTDataSet.SCHEDULESDataTable();

            //taSchedules.DeleteQuery(Convert.ToInt32(TxtID.Text));
            taSchedules.UpdateStatus("DISABLED", Convert.ToInt32(TxtID.Text));
            //Refresh du datagrid
            taSchedules.Fill(dtSchedules);
            dataGridPlanif.DataSource = dtSchedules;
            RefreshDataGrid();
            ResetData();
            MessageBox.Show(RM.GetString("DeleteComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            HideComponents();
            //Ecrire dans la table log si le parametre est activ�
            //if (FenPrincipal.logStatus.Equals("True"))
            //{
            //    FonctionGlobale fct = new FonctionGlobale();
            //    fct.WriteLog(CurrentUser, "Suppression planification", "");
            //}
            RefreshDataFromGrid(0);
            ShowButtons();
        }

        private int CountCheckedGroup()
        {
            int nbr = 0;
            for (int i = 0; i < checkedListBoxGroup.Items.Count; i++)
            {
                if (checkedListBoxGroup.GetItemChecked(i).Equals(true))
                    nbr += 1;
            }
            return nbr;
        }

        private void bokAjouter_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            string tmp = string.Empty;
            string data = string.Empty;
            int idPlanning = -1;
            //Tester les champs vide

            if (CheckCompatibleGroup().Equals(true))
            {
                if (TxtNomPlanif.Text != "" && CountCheckedGroup() > 0)
                {
                    MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedules = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
                    MINTDataSet.SCHEDULESDataTable dtSchedules = new MINTDataSet.SCHEDULESDataTable();
                    MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                    MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
                    MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                    MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
                    MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
                    MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
                    taConfig.Fill(dtConfig);
                    taGroup.Fill(dtGroup);

                    


                    for (int i = 0; i < checkedListBoxGroup.Items.Count; i++)
                    {
                        if (checkedListBoxGroup.GetItemChecked(i).Equals(true))
                        {
                            foreach (KeyValuePair<int, int> kvp in ListGroupCheck)
                            {
                                if (kvp.Key.Equals(i))
                                {
                                    if (tmp.Equals(string.Empty))
                                        tmp = kvp.Value.ToString() + ";";
                                    else
                                        tmp = tmp + kvp.Value.ToString() + ";";
                                }
                            }
                        }
                    }

                    DateTime dDebut = dateTimePlanif.Value;
                    // v�rifie si la DB contient une configuration minimum + choix du jour de d�part
                    if (cbPeriod.Checked.Equals(true))
                    {

                        if (rbQuotidienne.Checked.Equals(true))
                        {
                            if ((dtConfig.Count == 0) || (dtConfig[0].Quotidiennement == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            for (int i = 0; i < 7; )
                            {
                                
                                if (CheckDayofWeekInList(dtConfig[0].Quotidiennement, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                    break;
                                dDebut = dDebut.AddDays(1);
                            }
                        }
                        if (rbHebdo.Checked.Equals(true))
                        {
                            if ((dtConfig.Count == 0) || (dtConfig[0].Hebdo == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            if ((dtConfig.Count == 0) || (dtConfig[0].DeuxHebdo == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            if (cbbHebdo.Text.Equals("1"))
                            {
                                for (int i = 0; i < 7; )
                                {
                                    
                                    if (CheckDayofWeekInList(dtConfig[0].Hebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                        break;
                                    dDebut = dDebut.AddDays(1);
                                }
                            }
                            else
                            {
                                for (int i = 0; i < 7; )
                                {
                                    
                                    if (CheckDayofWeekInList(dtConfig[0].DeuxHebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                        break;
                                    dDebut = dDebut.AddDays(1);
                                }
                            }
                        }
                        if (rbMenusuelle.Checked.Equals(true))
                        {
                            if ((dtConfig.Count == 0) || (dtConfig[0].Mensuel_Annuel == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            if ((dtConfig.Count == 0) || (dtConfig[0].WeekMensuel_Annuel == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            for (int i = 0; i < 7; )
                            {
                                
                                if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                    break;
                                dDebut = dDebut.AddDays(1);
                            }
                        }
                        if (rbAnnuelle.Checked.Equals(true))
                        {
                                //dDebut = dDebut.AddDays(1);
                        }
                    }

                    int idPeriod = 0;
                    int nbrSem = 0;
                    string OtherType = string.Empty;
                    if (cbPeriod.Checked.Equals(true))
                    {
                        if (rbQuotidienne.Checked.Equals(false) &&
                            rbHebdo.Checked.Equals(false) &&
                            rbMenusuelle.Checked.Equals(false) &&
                            rbAnnuelle.Checked.Equals(false) &&
                            rbAutre.Checked.Equals(false))
                        {
                            MessageBox.Show(RM.GetString("ErreurPeriodicite"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        if (rbFinApres.Checked.Equals(false) &&
                            rbFinLe.Checked.Equals(false))
                        {
                            MessageBox.Show(RM.GetString("ErreurFinPeriodicite"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        string type = string.Empty;
                        if (rbQuotidienne.Checked.Equals(true))
                            type = "Quotidienne";
                        if (rbHebdo.Checked.Equals(true))
                        {
                            type = "Hebdo";
                            nbrSem = Convert.ToInt32(cbbHebdo.Text);
                        }
                        if (rbMenusuelle.Checked.Equals(true))
                            type = "Mensuelle";
                        if (rbAnnuelle.Checked.Equals(true))
                            type = "Annuelle";
                        string unlimited = string.Empty;
                        if (rbPasdeDate.Checked.Equals(true))
                            unlimited = "true";
                        else
                            unlimited = "false";
                        string finishAfter = string.Empty;
                        if (rbFinApres.Checked.Equals(true))
                            finishAfter = numOccurences.Value.ToString();
                        else
                            finishAfter = "0";
                        DateTime? d = null;
                        if (rbFinLe.Checked.Equals(true))
                            d = dtFinLe.Value;
                        if (rbAutre.Checked.Equals(true))
                        {
                            nbrSem = (int)nudAutre.Value;
                            type = "Autre";
                            OtherType = ((ComboBoxItem)cbbAutre.SelectedItem).Value;
                        }
                        taPeriod.Insert(type, dtpDebut.Value, unlimited, finishAfter, d, nbrSem, OtherType);
                        idPeriod = (int)taPeriod.SelectMAXId();

                    }
                    int typePlanning = 0;
                    try
                    {
                        typePlanning = (int)taSchedules.SelectMaxType() + 1;
                    }
                    catch (Exception ex) { ex.ToString(); typePlanning = 0; }
                    
                    taSchedules.Insert(dDebut, DateTime.Now, TxtNomPlanif.Text, tmp.ToString(), "ACTIVATED", idPeriod, typePlanning, txtComment.Text);
                    
                    idPlanning = (int)taSchedules.SelectMaxID();
                    if (cbPeriod.Checked.Equals(true))
                    {
                        if (rbQuotidienne.Checked.Equals(true))
                            CreatePlannigQuotidien(idPeriod, idPlanning, dDebut);
                        if (rbHebdo.Checked.Equals(true))
                            CreatePlanningHebdo(idPeriod, idPlanning, dDebut);
                        if (rbMenusuelle.Checked.Equals(true))
                            CreatePlanningMensuel(idPeriod, idPlanning, dDebut);
                        if (rbAnnuelle.Checked.Equals(true))
                            CreatePlanningAnnuel(idPeriod, idPlanning, dDebut);
                        if (rbAutre.Checked.Equals(true))
                            CreatePlanningAutre(idPeriod, idPlanning);
                    }
                    //Refresh du datagrid
                    taSchedules.Fill(dtSchedules);
                    dataGridPlanif.DataSource = dtSchedules;
                    RefreshDataGrid();
                    ResetData();
                    ApplicFiltre();
                    MessageBox.Show(RM.GetString("AddComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideComponents();
                    //Inserer dans table index les points avec idPeriod
                    taSchedules.SelectFromIdPeriod(dtSchedules, idPeriod);
                    string[] split = dtSchedules[0].GroupTransponderID.ToString().Split(';');
                    foreach (string str in split)
                    {
                        if (!str.Equals(""))
                        {
                            taTrans.SelectFromGroupe(dtTrans, Convert.ToInt32(str));
                            foreach (DataRow dr in dtTrans)
                            {
                                taIndex.Insert(Convert.ToInt32(dr["TransponderID"].ToString()), idPeriod, FenPrincipal.DateTimeMinValue);
                            }
                        }
                    }
                    //Ecrire dans le fichier log si le parametre est activ�
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Ajout planification", "");
                    //}
                    // RefreshDataFromGrid(0);

                }
                else
                {
                    MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show(RM.GetString("GroupNotCompatible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowButtons();
            ClearFields();

            selectedItemInGrid(idPlanning);
        }

        private void CreatePlanningAutre(int idPeriod, int idPlanning)
        {
            
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
            MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
            DateTime dDebut = dtpDebut.Value;
            DateTime dTmp = FenPrincipal.DateTimeMinValue;
            int nbrOcc = (int)numOccurences.Value;
            int nbrAutre = (int)nudAutre.Value;

            taPlanning.SelectFromID(dtPlanning, idPlanning);
            taConfig.Fill(dtConfig);
            dTmp = dDebut;
            if (rbFinApres.Checked.Equals(true))//Nombre occurences
            {
                if (((ComboBoxItem)cbbAutre.SelectedItem).Value.Equals("Jour(s)"))
                {
                    for (int i = 0; i < numOccurences.Value - 1; i++)
                    {
                        dDebut = dDebut.AddDays(nbrAutre);
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                    }
                }
                if (((ComboBoxItem)cbbAutre.SelectedItem).Value.Equals("Mois"))
                {
                    for (int i = 0; i < numOccurences.Value - 1; i++)
                    {
                        dDebut = dDebut.AddMonths(nbrAutre);
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                    }
                }
                if (((ComboBoxItem)cbbAutre.SelectedItem).Value.Equals("Ann�e(s)"))
                {
                    for (int i = 0; i < numOccurences.Value - 1; i++)
                    {
                        dDebut = dDebut.AddYears(nbrAutre);
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                    }
                }
            }
            if (rbFinLe.Checked.Equals(true))
            {
                if (((ComboBoxItem)cbbAutre.SelectedItem).Value.Equals("Jour(s)"))
                {
                    DateTime dFin = dtFinLe.Value;
                    dDebut = dDebut.AddDays(nbrAutre);
                    while (dDebut <= dFin)
                    {
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                        dDebut = dDebut.AddDays(nbrAutre);
                    }
                }
                if (((ComboBoxItem)cbbAutre.SelectedItem).Value.Equals("Mois"))
                {
                    DateTime dFin = dtFinLe.Value;
                    dDebut = dDebut.AddMonths(nbrAutre);
                    while (dDebut <= dFin)
                    {
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                        dDebut = dDebut.AddMonths(nbrAutre);
                    }
                }
                if (((ComboBoxItem)cbbAutre.SelectedItem).Value.Equals("Ann�e(s)"))
                {
                    DateTime dFin = dtFinLe.Value;
                    dDebut = dDebut.AddYears(nbrAutre);
                    while (dDebut <= dFin)
                    {
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                        dDebut = dDebut.AddYears(nbrAutre);
                    }
                }
            }

        }

        private void CreatePlannigQuotidien(int idPeriod, int idPlanning, DateTime dd)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
            MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
            DateTime dDebut = dd;
            int nbrOcc = (int)numOccurences.Value;

            taPlanning.SelectFromID(dtPlanning, idPlanning);
            taConfig.Fill(dtConfig);

            if (dtConfig.Count==0 || dtConfig[0].Quotidiennement.Split(';').Count()==0)
            {
                return;
            }

            if (rbFinApres.Checked.Equals(true))//Nombre occurences
            {
                for (int i = 0; i < numOccurences.Value - 1; )
                {
                    dDebut = dDebut.AddDays(1);
                    if (CheckDayofWeekInList(dtConfig[0].Quotidiennement, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                    {
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                        i++;
                    }
                }
            }
            if (rbFinLe.Checked.Equals(true))
            {
                DateTime dFin = dtFinLe.Value;
                dDebut = dDebut.AddDays(1);
                while (dDebut.Date <= dFin.Date)
                {
                    if (CheckDayofWeekInList(dtConfig[0].Quotidiennement, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                        taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                    dDebut = dDebut.AddDays(1);
                }
            }
        }

        private bool CheckDayofWeekInList(string list, string day)
        {
            bool found = false;
            string[] split = list.Split(';');
            foreach (string str in split)
            {
                if (str.Equals(day))
                    found = true;
            }
            return found;
        }

        private void CreatePlanningHebdo(int idPeriod, int idPlanning, DateTime dd)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
            MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
            DateTime dDebut = dd;
            int nbrOcc = (int)numOccurences.Value;
          
            taPlanning.SelectFromID(dtPlanning, idPlanning);
            taConfig.Fill(dtConfig);
            if (rbFinApres.Checked.Equals(true))//Nombre occurences
            {
                if (cbbHebdo.Text.Equals("1"))
                {
                    if (dtConfig.Count == 0 || dtConfig[0].Hebdo.Split(';')[0] == "")
                    {
                        return;
                    }
                    for (int i = 0; i < (numOccurences.Value - 1) * 7;)
                    {
                        dDebut = dDebut.AddDays(1);
                        if (CheckDayofWeekInList(dtConfig[0].Hebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                        {
                            taPlanning.Insert(dDebut, DateTime.Now, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                            i+=7;
                        }
                    }
                }
                else
                {
                    if (dtConfig.Count == 0 || dtConfig[0].DeuxHebdo.Split(';')[0] == "")
                    {
                        return;
                    }
                    for (int i = 0; i < (numOccurences.Value - 1) * 7;)
                    {
                        dDebut = dDebut.AddDays(1);
                        if (CheckDayofWeekInList(dtConfig[0].DeuxHebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                        {
                            taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                            i += 7;
                        }
                    }
                }
            }
            if (rbFinLe.Checked.Equals(true))
            {
                if (cbbHebdo.Text.Equals("1"))
                {
                    DateTime dFin = dtFinLe.Value;
                    dDebut = dDebut.AddDays(1);
                    while (dDebut.Date <= dFin.Date)
                    {
                        if (CheckDayofWeekInList(dtConfig[0].Hebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                            taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                        dDebut = dDebut.AddDays(1);
                    }
                }
                else
                {
                    DateTime dFin = dtFinLe.Value;
                    dDebut = dDebut.AddDays(1);
                    while (dDebut.Date <= dFin.Date)
                    {
                        if (CheckDayofWeekInList(dtConfig[0].DeuxHebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                            taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                        dDebut = dDebut.AddDays(1);
                    }
                }
            }

        }

        private void CreatePlanningMensuel(int idPeriod, int idPlanning, DateTime dd)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
            MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
            DateTime dDebut = dd;
            int nbrOcc = (int)numOccurences.Value;
            DateTime newd = DateTime.Now;
            taPlanning.SelectFromID(dtPlanning, idPlanning);
            taConfig.Fill(dtConfig);
            int month = 0;
            if (dtConfig.Count == 0 || dtConfig[0].Mensuel_Annuel.Split(';')[0] == "")
            {
                return;
            }
            if (rbFinApres.Checked.Equals(true))//Nombre occurences
            {
                newd = Convert.ToDateTime("01/" + dDebut.Month + "/" + dDebut.Year);
                newd = newd.AddMonths(1);
                for (int i = 0; i < numOccurences.Value - 1;)
                {
                    month = newd.Month;
                    for (int j = 0; j < GetMaxMonthday(newd.Month); j++)
                    {
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("0") && j <= 7)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                i++;
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("1") && j > 6 && j <= 14)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                i++;
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("2") && j > 13 && j <= 21)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                i++;
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("3") && j > 20 && j <= 28)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                i++;
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("4") && j > 27)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                i++;
                                break;
                            }
                        }
                        newd = newd.AddDays(1);
                    }
                    newd = Convert.ToDateTime("01/" + month + "/" + newd.Year);
                    newd = newd.AddMonths(1);
                }
            }

            if (rbFinLe.Checked.Equals(true))
            {
                newd = Convert.ToDateTime("01/" + dDebut.Month + "/" + dDebut.Year);
                newd = newd.AddMonths(1);
                DateTime dFin = dtFinLe.Value;
                while (newd <= dFin)
                {
                    month = newd.Month;
                    for (int j = 0; j < GetMaxMonthday(newd.Month); j++)
                    {
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("0") && j <= 7)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("1") && j > 6 && j <= 14)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("2") && j > 13 && j <= 21)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("3") && j > 20 && j <= 28)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                break;
                            }
                        }
                        if (dtConfig[0].WeekMensuel_Annuel.Equals("4") && j > 27)
                        {
                            if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(newd.DayOfWeek)).Equals(true))
                            {
                                taPlanning.Insert(newd, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                                break;
                            }
                        }
                        newd = newd.AddDays(1);
                    }
                    newd = Convert.ToDateTime("01/" + month + "/" + newd.Year);
                    newd = newd.AddMonths(1);
                }
            }
        }

        private void CreatePlanningAnnuel(int idPeriod, int idPlanning, DateTime dd)
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
            MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
            DateTime dDebut = dd;
            int nbrOcc = (int)numOccurences.Value;

            taPlanning.SelectFromID(dtPlanning, idPlanning);
            taConfig.Fill(dtConfig);
            if (rbFinApres.Checked.Equals(true))//Nombre occurences
            {
                for (int i = 0; i < numOccurences.Value - 1; )
                {
                    dDebut = dDebut.AddYears(1);
                    taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                    i++;
                }
            }
            if (rbFinLe.Checked.Equals(true))
            {
                DateTime dFin = dtFinLe.Value;
                dDebut = dDebut.AddYears(1);
                while (dDebut <= dFin)
                {
                    taPlanning.Insert(dDebut, FenPrincipal.DateTimeMinValue, dtPlanning[0].SchedulesName, dtPlanning[0].GroupTransponderID, dtPlanning[0].Status, dtPlanning[0].IdPeriodicity, dtPlanning[0].TypePlanning, "");
                    dDebut = dDebut.AddYears(1);
                }
            }
        }

        private int GetMaxMonthday(int _m)
        {
            int j = 0;
            switch (_m)
            {
                case 1: j = 31;
                    break;
                case 2: j = 28;
                    break;
                case 3: j = 31;
                    break;
                case 4: j = 30;
                    break;
                case 5: j = 31;
                    break;
                case 6: j = 30;
                    break;
                case 7: j = 31;
                    break;
                case 8: j = 31;
                    break;
                case 9: j = 30;
                    break;
                case 10: j = 31;
                    break;
                case 11: j = 30;
                    break;
                case 12: j = 31;
                    break;
            }
            return j;
        }

        private bool PeriodIsChecked()
        {
            if (cbPeriod.Checked.Equals(true))
            {
                if (rbQuotidienne.Checked.Equals(true) || rbHebdo.Checked.Equals(true) || rbMenusuelle.Checked.Equals(true) || rbAnnuelle.Checked.Equals(true) || rbAutre.Checked.Equals(true))
                {
                    if (rbFinApres.Checked.Equals(true) || rbFinLe.Checked.Equals(true))
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
            else
                return true;
        }

        private void BokModifier_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            string tmp = string.Empty;
            string data = string.Empty;
            int idPlanning = -1;

            //Tester les champs vide
            if (CheckCompatibleGroup().Equals(true))
            {
                if (TxtNomPlanif.Text != "" && CountCheckedGroup() > 0 && PeriodIsChecked().Equals(true))
                {
                    MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedules = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
                    MINTDataSet.SCHEDULESDataTable dtSchedules = new MINTDataSet.SCHEDULESDataTable();
                    MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                    MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
                    MINTDataSet.PERIODICITYDataTable dtPeriod = new MINTDataSet.PERIODICITYDataTable();
                    MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
                    MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                    //MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
                    MINTDataSet.CONFIG_PLANNINGDataTable dtConfig = new MINTDataSet.CONFIG_PLANNINGDataTable();
                    taConfig.Fill(dtConfig);

                    taGroup.Fill(dtGroup);

                    
                    for (int i = 0; i < checkedListBoxGroup.Items.Count; i++)
                    {
                        if (checkedListBoxGroup.GetItemChecked(i).Equals(true))
                        {
                            foreach (KeyValuePair<int, int> kvp in ListGroupCheck)
                            {
                                if (kvp.Key.Equals(i))
                                {
                                    if (tmp.Equals(string.Empty))
                                        tmp = kvp.Value.ToString() + ";";
                                    else
                                        tmp = tmp + kvp.Value.ToString() + ";";
                                }
                            }
                        }
                    }

                    DateTime dDebut = dateTimePlanif.Value;
                    // v�rifie si la DB contient une configuration minimum + choix du jour de d�part
                    if (cbPeriod.Checked.Equals(true))
                    {

                        if (rbQuotidienne.Checked.Equals(true))
                        {
                            if ((dtConfig.Count == 0) || (dtConfig[0].Quotidiennement == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            for (int i = 0; i < 7; )
                            {
                                
                                if (CheckDayofWeekInList(dtConfig[0].Quotidiennement, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                    break;
                                dDebut = dDebut.AddDays(1);
                            }
                        }
                        if (rbHebdo.Checked.Equals(true))
                        {
                            if ((dtConfig.Count == 0) || (dtConfig[0].Hebdo == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            if ((dtConfig.Count == 0) || (dtConfig[0].DeuxHebdo == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            if (cbbHebdo.Text.Equals("1"))
                            {
                                for (int i = 0; i < 7; )
                                {
                                    
                                    if (CheckDayofWeekInList(dtConfig[0].Hebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                        break;
                                    dDebut = dDebut.AddDays(1);
                                }
                            }
                            else
                            {
                                for (int i = 0; i < 7; )
                                {
                                    
                                    if (CheckDayofWeekInList(dtConfig[0].DeuxHebdo, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                        break;
                                    dDebut = dDebut.AddDays(1);
                                }
                            }
                        }
                        if (rbMenusuelle.Checked.Equals(true))
                        {
                            if ((dtConfig.Count == 0) || (dtConfig[0].Mensuel_Annuel == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            if ((dtConfig.Count == 0) || (dtConfig[0].WeekMensuel_Annuel == ""))
                            {
                                MessageBox.Show(RM.GetString("ErreurConfiguration"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            for (int i = 0; i < 7; )
                            {
                                
                                if (CheckDayofWeekInList(dtConfig[0].Mensuel_Annuel, GetTranslatedDay(dDebut.DayOfWeek)).Equals(true))
                                    break;
                                dDebut = dDebut.AddDays(1);
                            }
                        }
                        if (rbAnnuelle.Checked.Equals(true))
                        {
                                //dDebut = dDebut.AddDays(1);
                        }
                    }
                    int idPeriod = Convert.ToInt32(txtIdPeriod.Text);
                    int nbrSem = 0;
                    string OtherType = string.Empty;
                    //Update de la p�riodicit�
                    if (txtIdPeriod.Text.Equals("0"))
                    {
                        if (cbPeriod.Checked.Equals(true))
                        {
                            if (rbQuotidienne.Checked.Equals(false) &&
                            rbHebdo.Checked.Equals(false) &&
                            rbMenusuelle.Checked.Equals(false) &&
                            rbAnnuelle.Checked.Equals(false) &&
                            rbAutre.Checked.Equals(false))
                            {
                                MessageBox.Show(RM.GetString("ErreurPeriodicite"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            if (rbFinApres.Checked.Equals(false) &&
                                rbFinLe.Checked.Equals(false))
                            {
                                MessageBox.Show(RM.GetString("ErreurFinPeriodicite"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            string type = string.Empty;
                            if (rbQuotidienne.Checked.Equals(true))
                                type = "Quotidienne";
                            if (rbHebdo.Checked.Equals(true))
                            {
                                nbrSem = Convert.ToInt32(cbbHebdo.Text);
                                type = "Hebdo";
                            }
                            if (rbMenusuelle.Checked.Equals(true))
                                type = "Mensuelle";
                            if (rbAnnuelle.Checked.Equals(true))
                                type = "Annuelle";
                            string unlimited = string.Empty;
                            if (rbPasdeDate.Checked.Equals(true))
                                unlimited = "true";
                            else
                                unlimited = "false";
                            string finishAfter = string.Empty;
                            if (rbFinApres.Checked.Equals(true))
                                finishAfter = numOccurences.Value.ToString();
                            else
                                finishAfter = "0";
                            DateTime? d = null;
                            if (rbFinLe.Checked.Equals(true))
                                d = dtFinLe.Value;
                            if (rbAutre.Checked.Equals(true))
                            {
                                nbrSem = (int)nudAutre.Value;
                                type = "Autre";
                                OtherType = ((ComboBoxItem)cbbAutre.SelectedItem).Value;
                            }
                            taPeriod.Insert(type, dtpDebut.Value, unlimited, finishAfter, d, nbrSem, OtherType);
                            idPeriod = (int)taPeriod.SelectMAXId();
                            //Inserer dans table index les points avec idPeriod
                            taSchedules.SelectFromIdPeriod(dtSchedules, idPeriod);
                            string[] split = dtSchedules[0].GroupTransponderID.ToString().Split(';');
                            foreach (string str in split)
                            {
                                if (!str.Equals(""))
                                {
                                    taTrans.SelectFromGroupe(dtTrans, Convert.ToInt32(str));
                                    foreach (DataRow dr in dtTrans)
                                    {
                                        taIndex.Insert(Convert.ToInt32(dr["TransponderID"].ToString()), idPeriod, FenPrincipal.DateTimeMinValue);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        //Update periode
                        if (cbPeriod.Checked.Equals(true))
                        {
                            string type = string.Empty;
                            if (rbQuotidienne.Checked.Equals(true))
                                type = "Quotidienne";
                            if (rbHebdo.Checked.Equals(true))
                            {
                                if (cbbHebdo.Text.Length == 0)
                                {
                                    MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Veuillez s�lectionner un nombre de semaine svp", "Selecione o número de semanas."), Project_Mint.Data.UiTranslation.Text("P�riodicit� hebdomadaire", "Periodicidade semanal"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                                nbrSem = Convert.ToInt32(cbbHebdo.Text);
                                type = "Hebdo";
                            }
                            if (rbMenusuelle.Checked.Equals(true))
                                type = "Mensuelle";
                            if (rbAnnuelle.Checked.Equals(true))
                                type = "Annuelle";
                            string unlimited = string.Empty;
                            if (rbPasdeDate.Checked.Equals(true))
                                unlimited = "true";
                            else
                                unlimited = "false";
                            string finishAfter = string.Empty;
                            if (rbFinApres.Checked.Equals(true))
                                finishAfter = numOccurences.Value.ToString();
                            else
                                finishAfter = "0";
                            DateTime? d = null;
                            if (rbFinLe.Checked.Equals(true))
                                d = dtFinLe.Value;
                            OtherType = string.Empty;
                            if (rbAutre.Checked.Equals(true))
                            {
                                nbrSem = (int)nudAutre.Value;
                                type = "Autre";
                                OtherType = ((ComboBoxItem)cbbAutre.SelectedItem).Value;
                            }
                            taPeriod.UpdateQuery(type, dtpDebut.Value.ToShortDateString(), unlimited, finishAfter, d, nbrSem, OtherType, Convert.ToInt32(txtIdPeriod.Text));
                            //Inserer dans table index les points avec idPeriod
                            taIndex.DeleteFromIdPeriod(idPeriod);
                            taSchedules.SelectFromIdPeriod(dtSchedules, idPeriod);
                            string[] split = dtSchedules[0].GroupTransponderID.ToString().Split(';');
                            foreach (string str in split)
                            {
                                if (!str.Equals(""))
                                {
                                    taTrans.SelectFromGroupe(dtTrans, Convert.ToInt32(str));
                                    foreach (DataRow dr in dtTrans)
                                    {
                                        taIndex.Insert(Convert.ToInt32(dr["TransponderID"].ToString()), idPeriod, DateTime.Parse("1900-01-01"));
                                    }
                                }
                            }
                        }
                        else
                        {
                            idPeriod = 0;
                        }
                    }

                    //Modification des duplications de la planif
                    if (rbPeriod.Checked.Equals(true))
                    {
                        taSchedules.SelectFromIdPeriod(dtSchedules, idPeriod);
                        string[] tab = new string[dtSchedules.Count];
                        int i = 0;
                        foreach (DataRow dr in dtSchedules)
                        {
                            tab[i] = dr["Comment"].ToString(); i += 1;
                        }

                        taSchedules.DeleteFromIdPeriodAfterNow(idPeriod);
                        int typePlanning = 0;
                        try
                        {
                            typePlanning = (int)taSchedules.SelectMaxType() + 1;
                        }
                        catch (Exception ex) { ex.ToString(); typePlanning = 0; }
                        taSchedules.Insert(dDebut, DateTime.Parse("1900-01-01"), TxtNomPlanif.Text, tmp.ToString(), "ACTIVATED", idPeriod, typePlanning, txtComment.Text);
                        idPlanning = (int)taSchedules.SelectMaxID();
                        if (rbQuotidienne.Checked.Equals(true))
                            CreatePlannigQuotidien(idPeriod, idPlanning, dDebut);
                        if (rbHebdo.Checked.Equals(true))
                            CreatePlanningHebdo(idPeriod, idPlanning, dDebut);
                        if (rbMenusuelle.Checked.Equals(true))
                            CreatePlanningMensuel(idPeriod, idPlanning, dDebut);
                        if (rbAnnuelle.Checked.Equals(true))
                            CreatePlanningAnnuel(idPeriod, idPlanning, dDebut);
                        if (rbAutre.Checked.Equals(true))
                            CreatePlanningAutre(idPeriod, idPlanning);
                    }
                    else
                        taSchedules.UpdateQuery(dateTimePlanif.Value.ToString(), TxtNomPlanif.Text, tmp.ToString(), idPeriod, txtComment.Text.ToString(), Convert.ToInt32(TxtID.Text));



                    //Refresh du datagrid
                    taSchedules.Fill(dtSchedules);
                    dataGridPlanif.DataSource = dtSchedules;
                    RefreshDataGrid();
                    ResetData();
                    MessageBox.Show(RM.GetString("ModifComponent"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HideComponents();
                    //Ecrire dans le fichier log si le parametre est activ�
                    //if (FenPrincipal.logStatus.Equals("True"))
                    //{
                    //    FonctionGlobale fct = new FonctionGlobale();
                    //    fct.WriteLog(CurrentUser, "Modification planification", "");
                    //}
                    RefreshDataFromGrid(0);
                }
                else
                    MessageBox.Show(RM.GetString("CompleteField"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show(RM.GetString("GroupNotCompatible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ShowButtons();
            LModif.Visible = false;
            rbOccurence.Visible = false;
            rbPeriod.Visible = false;

            selectedItemInGrid(idPlanning);
        }

        private void Planification_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Planification");
        }

        private void dataGridPlanif_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void ClearFields()
        {
            nudAutre.Value = 1;
            cbbAutre.SelectedIndex = 1;
            numOccurences.Value = 1;
            rbAutre.Checked = false;

        }

        private void cbPeriod_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPeriod.Checked.Equals(true))
            {
                gbPeriodicite.Visible = true;
                gbPlagePeriod.Visible = true;
            }
            else
            {
                gbPeriodicite.Visible = false;
                gbPlagePeriod.Visible = false;
            }
        }

        private void dateTimePlanif_ValueChanged(object sender, EventArgs e)
        {
            dtpDebut.Value = dateTimePlanif.Value;
        }

        private void cbbHebdo_MouseClick(object sender, MouseEventArgs e)
        {
            rbHebdo.Checked = true;
        }

        private void nudAutre_MouseClick(object sender, MouseEventArgs e)
        {
            rbAutre.Checked = true;
        }

        private void cbbAutre_MouseClick(object sender, MouseEventArgs e)
        {
            rbAutre.Checked = true;
        }

        private void numOccurences_MouseClick(object sender, MouseEventArgs e)
        {
            rbFinApres.Checked = true;
        }

        private void dtFinLe_MouseDown(object sender, MouseEventArgs e)
        {
            rbFinLe.Checked = true;
        }

        private void nudAutre_ValueChanged(object sender, EventArgs e)
        {
            rbAutre.Checked = true;
        }

        private void numOccurences_ValueChanged(object sender, EventArgs e)
        {
            rbFinApres.Checked = true;
        }

        private void Planification_Enter(object sender, EventArgs e)
        {
            this.gROUP_TRANSPONDERSTableAdapter.Fill(this.mINTDataSet.GROUP_TRANSPONDERS);
        }

        private void bActiverConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBoxGroup.Items.Count; i++)
            {
                checkedListBoxGroup.SetItemChecked(i, true);
            }
        }

        private void bDesactiveConfig_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBoxGroup.Items.Count; i++)
            {
                checkedListBoxGroup.SetItemChecked(i, false);
            }
        }

        private bool CheckCompatibleGroup()
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroupNew = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            bool check = true;

            for (int i = 0; i < checkedListBoxGroup.Items.Count; i++)
            {
                if (checkedListBoxGroup.GetItemChecked(i).Equals(true))
                {
                    taGroup.SelectByID(dtGroup, ListGroupCheck[i]);
                    for (int y = 0; y < checkedListBoxGroup.Items.Count; y++)
                    {
                        if (checkedListBoxGroup.GetItemChecked(y).Equals(true))
                        {
                            taGroup.SelectByID(dtGroupNew, ListGroupCheck[y]);
                            if (!dtGroup[0].NumLubrifiant.ToString().Equals(dtGroupNew[0].NumLubrifiant.ToString()) || !dtGroup[0].EtatMachine.ToString().Equals(dtGroupNew[0].EtatMachine.ToString()))// || !dtGroup[0].NumNipple.ToString().Equals(dtGroupNew[0].NumNipple.ToString()))
                            { check = false; break; }
                        }
                    }
                    if (check.Equals(false))
                        break;
                }
            }
            return check;
        }
        public BindingSource source1;
        private void bSearch_Click(object sender, EventArgs e)
        {
            ApplicFiltre();
        }

        private void bAnnulerRecherche_Click(object sender, EventArgs e)
        {
            source1.RemoveFilter();
        }

        public void ApplicFiltre()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taplanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanif = new MINTDataSet.SCHEDULESDataTable();
            taplanif.Fill(dtPlanif);
            source1 = new BindingSource();
            source1.DataSource = dtPlanif;
            dataGridPlanif.DataSource = source1;
            source1.Filter = "PlannedDate <= '" + dtpFinDate.Value.ToString() + "' AND PlannedDate >= '" + dtpDebutDate.Value.ToString() + "'";
        }

        private void rbPeriod_CheckedChanged(object sender, EventArgs e)
        {
            //if (rbPeriod.Checked.Equals(true))
            //{
            //    lComment.Visible = false;
            //    txtComment.Visible = false;
            //}
            //else
            //{
            lComment.Visible = true;
            txtComment.Visible = true;
            //}
        }

        private void rbOccurence_CheckedChanged(object sender, EventArgs e)
        {
            if (rbOccurence.Checked.Equals(true))
            {
                lComment.Visible = true;
                txtComment.Visible = true;
            }
            else
            {
                lComment.Visible = false;
                txtComment.Visible = false;
            }
        }

        private string GetTranslatedDay(DayOfWeek Day)
        {
            string Translation = string.Empty;
            switch (Day)
            {
                case DayOfWeek.Monday:
                    Translation = "1";
                    break;
                case DayOfWeek.Tuesday:
                    Translation = "2";
                    break;
                case DayOfWeek.Wednesday:
                    Translation = "3";
                    break;
                case DayOfWeek.Thursday:
                    Translation = "4";
                    break;
                case DayOfWeek.Friday:
                    Translation = "5";
                    break;
                case DayOfWeek.Saturday:
                    Translation = "6";
                    break;
                case DayOfWeek.Sunday:
                    Translation = "7";
                    break;
            }
            return Translation;
        }

        private void dataGridPlanif_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            ClearFields();
            HideComponents();
            RefreshDataFromGrid(-1);
            DisableComponents();
            EnableComponents();
            BAjouterPlanif.Enabled = true;
            BModifierPlanif.Enabled = true;
            BSupprimerPlanif.Enabled = true;
            lComment.Visible = true;
            txtComment.Visible = true;
        }

        private void selectedItemInGrid(int ID)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridPlanif.Rows)
                {
                    if (Int32.Parse(row.Cells["planningIDDataGridViewTextBoxColumn"].Value.ToString()) == ID)
                    {
                        row.Selected = true;
                        dataGridPlanif.FirstDisplayedScrollingRowIndex = row.Index;
                        dataGridPlanif_CellMouseClick(this,null);
                        break;
                    }
                }
            }
            catch(Exception ex)
            {
            }
        }
    }
}

