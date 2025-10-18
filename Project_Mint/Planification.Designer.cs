namespace Project_Mint
{
    partial class Planification
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Planification));
            this.LListeGroup = new System.Windows.Forms.Label();
            this.LNomPlanif = new System.Windows.Forms.Label();
            this.TxtNomPlanif = new System.Windows.Forms.TextBox();
            this.LListePlanif = new System.Windows.Forms.Label();
            this.dataGridPlanif = new System.Windows.Forms.DataGridView();
            this.planningIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.schedulesNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.plannedDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.performedDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupTransponderIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdPeriodicity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Comment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ListeGroupe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sCHEDULESBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.BModifierPlanif = new System.Windows.Forms.Button();
            this.BSupprimerPlanif = new System.Windows.Forms.Button();
            this.BAjouterPlanif = new System.Windows.Forms.Button();
            this.LInfo = new System.Windows.Forms.Label();
            this.LDatePlanif = new System.Windows.Forms.Label();
            this.dateTimePlanif = new System.Windows.Forms.DateTimePicker();
            this.bCancelSupprimer = new System.Windows.Forms.Button();
            this.bCancelAjout = new System.Windows.Forms.Button();
            this.bokSupprimer = new System.Windows.Forms.Button();
            this.bokAjouter = new System.Windows.Forms.Button();
            this.BCancelModif = new System.Windows.Forms.Button();
            this.BokModifier = new System.Windows.Forms.Button();
            this.LId = new System.Windows.Forms.Label();
            this.TxtID = new System.Windows.Forms.TextBox();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.cbPeriod = new System.Windows.Forms.CheckBox();
            this.labelOption = new System.Windows.Forms.Label();
            this.gbPeriodicite = new System.Windows.Forms.GroupBox();
            this.cbbAutre = new System.Windows.Forms.ComboBox();
            this.rbAutre = new System.Windows.Forms.RadioButton();
            this.nudAutre = new System.Windows.Forms.NumericUpDown();
            this.lSemaine = new System.Windows.Forms.Label();
            this.cbbHebdo = new System.Windows.Forms.ComboBox();
            this.rbAnnuelle = new System.Windows.Forms.RadioButton();
            this.rbMenusuelle = new System.Windows.Forms.RadioButton();
            this.rbHebdo = new System.Windows.Forms.RadioButton();
            this.rbQuotidienne = new System.Windows.Forms.RadioButton();
            this.gbPlagePeriod = new System.Windows.Forms.GroupBox();
            this.dtFinLe = new System.Windows.Forms.DateTimePicker();
            this.LOccurence = new System.Windows.Forms.Label();
            this.numOccurences = new System.Windows.Forms.NumericUpDown();
            this.rbFinLe = new System.Windows.Forms.RadioButton();
            this.rbFinApres = new System.Windows.Forms.RadioButton();
            this.rbPasdeDate = new System.Windows.Forms.RadioButton();
            this.dtpDebut = new System.Windows.Forms.DateTimePicker();
            this.LDebut = new System.Windows.Forms.Label();
            this.txtIdPeriod = new System.Windows.Forms.TextBox();
            this.rbOccurence = new System.Windows.Forms.RadioButton();
            this.rbPeriod = new System.Windows.Forms.RadioButton();
            this.LModif = new System.Windows.Forms.Label();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.rectangleShape2 = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.rectangleShape1 = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.bDesactiveConfig = new System.Windows.Forms.Button();
            this.bActiverConfig = new System.Windows.Forms.Button();
            this.checkedListBoxGroup = new System.Windows.Forms.CheckedListBox();
            this.dtpDebutDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFinDate = new System.Windows.Forms.DateTimePicker();
            this.LFiltre = new System.Windows.Forms.Label();
            this.LDateDu = new System.Windows.Forms.Label();
            this.LDateAu = new System.Windows.Forms.Label();
            this.bSearch = new System.Windows.Forms.Button();
            this.bAnnulerRecherche = new System.Windows.Forms.Button();
            this.gROUPTRANSPONDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gROUP_TRANSPONDERSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            this.sCHEDULESTableAdapter = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            this.lComment = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPlanif)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sCHEDULESBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            this.gbPeriodicite.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAutre)).BeginInit();
            this.gbPlagePeriod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOccurences)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gROUPTRANSPONDERSBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // LListeGroup
            // 
            resources.ApplyResources(this.LListeGroup, "LListeGroup");
            this.LListeGroup.Name = "LListeGroup";
            // 
            // LNomPlanif
            // 
            resources.ApplyResources(this.LNomPlanif, "LNomPlanif");
            this.LNomPlanif.Name = "LNomPlanif";
            // 
            // TxtNomPlanif
            // 
            resources.ApplyResources(this.TxtNomPlanif, "TxtNomPlanif");
            this.TxtNomPlanif.Name = "TxtNomPlanif";
            // 
            // LListePlanif
            // 
            resources.ApplyResources(this.LListePlanif, "LListePlanif");
            this.LListePlanif.Name = "LListePlanif";
            // 
            // dataGridPlanif
            // 
            this.dataGridPlanif.AllowUserToAddRows = false;
            this.dataGridPlanif.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridPlanif, "dataGridPlanif");
            this.dataGridPlanif.AutoGenerateColumns = false;
            this.dataGridPlanif.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dataGridPlanif.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridPlanif.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.planningIDDataGridViewTextBoxColumn,
            this.schedulesNameDataGridViewTextBoxColumn,
            this.plannedDateDataGridViewTextBoxColumn,
            this.performedDateDataGridViewTextBoxColumn,
            this.groupTransponderIDDataGridViewTextBoxColumn,
            this.IdPeriodicity,
            this.Comment,
            this.ListeGroupe});
            this.dataGridPlanif.DataSource = this.sCHEDULESBindingSource;
            this.dataGridPlanif.MultiSelect = false;
            this.dataGridPlanif.Name = "dataGridPlanif";
            this.dataGridPlanif.ReadOnly = true;
            this.dataGridPlanif.RowTemplate.Height = 24;
            this.dataGridPlanif.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridPlanif.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridPlanif_CellMouseClick);
            this.dataGridPlanif.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridPlanif_RowHeaderMouseClick);
            // 
            // planningIDDataGridViewTextBoxColumn
            // 
            this.planningIDDataGridViewTextBoxColumn.DataPropertyName = "PlanningID";
            resources.ApplyResources(this.planningIDDataGridViewTextBoxColumn, "planningIDDataGridViewTextBoxColumn");
            this.planningIDDataGridViewTextBoxColumn.Name = "planningIDDataGridViewTextBoxColumn";
            this.planningIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // schedulesNameDataGridViewTextBoxColumn
            // 
            this.schedulesNameDataGridViewTextBoxColumn.DataPropertyName = "SchedulesName";
            resources.ApplyResources(this.schedulesNameDataGridViewTextBoxColumn, "schedulesNameDataGridViewTextBoxColumn");
            this.schedulesNameDataGridViewTextBoxColumn.Name = "schedulesNameDataGridViewTextBoxColumn";
            this.schedulesNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // plannedDateDataGridViewTextBoxColumn
            // 
            this.plannedDateDataGridViewTextBoxColumn.DataPropertyName = "PlannedDate";
            resources.ApplyResources(this.plannedDateDataGridViewTextBoxColumn, "plannedDateDataGridViewTextBoxColumn");
            this.plannedDateDataGridViewTextBoxColumn.Name = "plannedDateDataGridViewTextBoxColumn";
            this.plannedDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // performedDateDataGridViewTextBoxColumn
            // 
            this.performedDateDataGridViewTextBoxColumn.DataPropertyName = "PerformedDate";
            resources.ApplyResources(this.performedDateDataGridViewTextBoxColumn, "performedDateDataGridViewTextBoxColumn");
            this.performedDateDataGridViewTextBoxColumn.Name = "performedDateDataGridViewTextBoxColumn";
            this.performedDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // groupTransponderIDDataGridViewTextBoxColumn
            // 
            this.groupTransponderIDDataGridViewTextBoxColumn.DataPropertyName = "GroupTransponderID";
            resources.ApplyResources(this.groupTransponderIDDataGridViewTextBoxColumn, "groupTransponderIDDataGridViewTextBoxColumn");
            this.groupTransponderIDDataGridViewTextBoxColumn.Name = "groupTransponderIDDataGridViewTextBoxColumn";
            this.groupTransponderIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // IdPeriodicity
            // 
            this.IdPeriodicity.DataPropertyName = "IdPeriodicity";
            resources.ApplyResources(this.IdPeriodicity, "IdPeriodicity");
            this.IdPeriodicity.Name = "IdPeriodicity";
            this.IdPeriodicity.ReadOnly = true;
            // 
            // Comment
            // 
            this.Comment.DataPropertyName = "Comment";
            resources.ApplyResources(this.Comment, "Comment");
            this.Comment.Name = "Comment";
            this.Comment.ReadOnly = true;
            // 
            // ListeGroupe
            // 
            resources.ApplyResources(this.ListeGroupe, "ListeGroupe");
            this.ListeGroupe.Name = "ListeGroupe";
            this.ListeGroupe.ReadOnly = true;
            // 
            // sCHEDULESBindingSource
            // 
            this.sCHEDULESBindingSource.DataMember = "SCHEDULES";
            this.sCHEDULESBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // BModifierPlanif
            // 
            this.BModifierPlanif.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BModifierPlanif, "BModifierPlanif");
            this.BModifierPlanif.Name = "BModifierPlanif";
            this.BModifierPlanif.UseVisualStyleBackColor = false;
            this.BModifierPlanif.Click += new System.EventHandler(this.BModifierPlanif_Click);
            // 
            // BSupprimerPlanif
            // 
            this.BSupprimerPlanif.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BSupprimerPlanif, "BSupprimerPlanif");
            this.BSupprimerPlanif.Name = "BSupprimerPlanif";
            this.BSupprimerPlanif.UseVisualStyleBackColor = false;
            this.BSupprimerPlanif.Click += new System.EventHandler(this.BSupprimerPlanif_Click);
            // 
            // BAjouterPlanif
            // 
            this.BAjouterPlanif.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BAjouterPlanif, "BAjouterPlanif");
            this.BAjouterPlanif.Name = "BAjouterPlanif";
            this.BAjouterPlanif.UseVisualStyleBackColor = false;
            this.BAjouterPlanif.Click += new System.EventHandler(this.BAjouterPlanif_Click);
            // 
            // LInfo
            // 
            resources.ApplyResources(this.LInfo, "LInfo");
            this.LInfo.Name = "LInfo";
            // 
            // LDatePlanif
            // 
            resources.ApplyResources(this.LDatePlanif, "LDatePlanif");
            this.LDatePlanif.Name = "LDatePlanif";
            // 
            // dateTimePlanif
            // 
            resources.ApplyResources(this.dateTimePlanif, "dateTimePlanif");
            this.dateTimePlanif.Name = "dateTimePlanif";
            this.dateTimePlanif.ValueChanged += new System.EventHandler(this.dateTimePlanif_ValueChanged);
            // 
            // bCancelSupprimer
            // 
            this.bCancelSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancelSupprimer, "bCancelSupprimer");
            this.bCancelSupprimer.Name = "bCancelSupprimer";
            this.bCancelSupprimer.UseVisualStyleBackColor = false;
            this.bCancelSupprimer.Click += new System.EventHandler(this.bCancelSupprimer_Click);
            // 
            // bCancelAjout
            // 
            this.bCancelAjout.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancelAjout, "bCancelAjout");
            this.bCancelAjout.Name = "bCancelAjout";
            this.bCancelAjout.UseVisualStyleBackColor = false;
            this.bCancelAjout.Click += new System.EventHandler(this.bCancelAjout_Click);
            // 
            // bokSupprimer
            // 
            this.bokSupprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bokSupprimer, "bokSupprimer");
            this.bokSupprimer.Name = "bokSupprimer";
            this.bokSupprimer.UseVisualStyleBackColor = false;
            this.bokSupprimer.Click += new System.EventHandler(this.bokSupprimer_Click);
            // 
            // bokAjouter
            // 
            this.bokAjouter.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bokAjouter, "bokAjouter");
            this.bokAjouter.Name = "bokAjouter";
            this.bokAjouter.UseVisualStyleBackColor = false;
            this.bokAjouter.Click += new System.EventHandler(this.bokAjouter_Click);
            // 
            // BCancelModif
            // 
            this.BCancelModif.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BCancelModif, "BCancelModif");
            this.BCancelModif.Name = "BCancelModif";
            this.BCancelModif.UseVisualStyleBackColor = false;
            this.BCancelModif.Click += new System.EventHandler(this.BCancelModif_Click);
            // 
            // BokModifier
            // 
            this.BokModifier.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BokModifier, "BokModifier");
            this.BokModifier.Name = "BokModifier";
            this.BokModifier.UseVisualStyleBackColor = false;
            this.BokModifier.Click += new System.EventHandler(this.BokModifier_Click);
            // 
            // LId
            // 
            resources.ApplyResources(this.LId, "LId");
            this.LId.Name = "LId";
            // 
            // TxtID
            // 
            resources.ApplyResources(this.TxtID, "TxtID");
            this.TxtID.Name = "TxtID";
            // 
            // cbPeriod
            // 
            resources.ApplyResources(this.cbPeriod, "cbPeriod");
            this.cbPeriod.Name = "cbPeriod";
            this.cbPeriod.UseVisualStyleBackColor = true;
            this.cbPeriod.CheckedChanged += new System.EventHandler(this.cbPeriod_CheckedChanged);
            // 
            // labelOption
            // 
            resources.ApplyResources(this.labelOption, "labelOption");
            this.labelOption.Name = "labelOption";
            // 
            // gbPeriodicite
            // 
            this.gbPeriodicite.Controls.Add(this.cbbAutre);
            this.gbPeriodicite.Controls.Add(this.rbAutre);
            this.gbPeriodicite.Controls.Add(this.nudAutre);
            this.gbPeriodicite.Controls.Add(this.lSemaine);
            this.gbPeriodicite.Controls.Add(this.cbbHebdo);
            this.gbPeriodicite.Controls.Add(this.rbAnnuelle);
            this.gbPeriodicite.Controls.Add(this.rbMenusuelle);
            this.gbPeriodicite.Controls.Add(this.rbHebdo);
            this.gbPeriodicite.Controls.Add(this.rbQuotidienne);
            resources.ApplyResources(this.gbPeriodicite, "gbPeriodicite");
            this.gbPeriodicite.ForeColor = System.Drawing.Color.Black;
            this.gbPeriodicite.Name = "gbPeriodicite";
            this.gbPeriodicite.TabStop = false;
            // 
            // cbbAutre
            // 
            this.cbbAutre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAutre.FormattingEnabled = true;
            this.cbbAutre.Items.AddRange(new object[] {
            resources.GetString("cbbAutre.Items"),
            resources.GetString("cbbAutre.Items1"),
            resources.GetString("cbbAutre.Items2")});
            resources.ApplyResources(this.cbbAutre, "cbbAutre");
            this.cbbAutre.Name = "cbbAutre";
            this.cbbAutre.MouseClick += new System.Windows.Forms.MouseEventHandler(this.cbbAutre_MouseClick);
            // 
            // rbAutre
            // 
            resources.ApplyResources(this.rbAutre, "rbAutre");
            this.rbAutre.Name = "rbAutre";
            this.rbAutre.TabStop = true;
            this.rbAutre.UseVisualStyleBackColor = true;
            // 
            // nudAutre
            // 
            resources.ApplyResources(this.nudAutre, "nudAutre");
            this.nudAutre.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAutre.Name = "nudAutre";
            this.nudAutre.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAutre.ValueChanged += new System.EventHandler(this.nudAutre_ValueChanged);
            this.nudAutre.MouseClick += new System.Windows.Forms.MouseEventHandler(this.nudAutre_MouseClick);
            // 
            // lSemaine
            // 
            resources.ApplyResources(this.lSemaine, "lSemaine");
            this.lSemaine.Name = "lSemaine";
            // 
            // cbbHebdo
            // 
            this.cbbHebdo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbHebdo.FormattingEnabled = true;
            this.cbbHebdo.Items.AddRange(new object[] {
            resources.GetString("cbbHebdo.Items"),
            resources.GetString("cbbHebdo.Items1")});
            resources.ApplyResources(this.cbbHebdo, "cbbHebdo");
            this.cbbHebdo.Name = "cbbHebdo";
            this.cbbHebdo.MouseClick += new System.Windows.Forms.MouseEventHandler(this.cbbHebdo_MouseClick);
            // 
            // rbAnnuelle
            // 
            resources.ApplyResources(this.rbAnnuelle, "rbAnnuelle");
            this.rbAnnuelle.Name = "rbAnnuelle";
            this.rbAnnuelle.TabStop = true;
            this.rbAnnuelle.UseVisualStyleBackColor = true;
            // 
            // rbMenusuelle
            // 
            resources.ApplyResources(this.rbMenusuelle, "rbMenusuelle");
            this.rbMenusuelle.Name = "rbMenusuelle";
            this.rbMenusuelle.TabStop = true;
            this.rbMenusuelle.UseVisualStyleBackColor = true;
            // 
            // rbHebdo
            // 
            resources.ApplyResources(this.rbHebdo, "rbHebdo");
            this.rbHebdo.Name = "rbHebdo";
            this.rbHebdo.TabStop = true;
            this.rbHebdo.UseVisualStyleBackColor = true;
            // 
            // rbQuotidienne
            // 
            resources.ApplyResources(this.rbQuotidienne, "rbQuotidienne");
            this.rbQuotidienne.Name = "rbQuotidienne";
            this.rbQuotidienne.TabStop = true;
            this.rbQuotidienne.UseVisualStyleBackColor = true;
            // 
            // gbPlagePeriod
            // 
            this.gbPlagePeriod.Controls.Add(this.dtFinLe);
            this.gbPlagePeriod.Controls.Add(this.LOccurence);
            this.gbPlagePeriod.Controls.Add(this.numOccurences);
            this.gbPlagePeriod.Controls.Add(this.rbFinLe);
            this.gbPlagePeriod.Controls.Add(this.rbFinApres);
            this.gbPlagePeriod.Controls.Add(this.rbPasdeDate);
            this.gbPlagePeriod.Controls.Add(this.dtpDebut);
            this.gbPlagePeriod.Controls.Add(this.LDebut);
            resources.ApplyResources(this.gbPlagePeriod, "gbPlagePeriod");
            this.gbPlagePeriod.ForeColor = System.Drawing.Color.Black;
            this.gbPlagePeriod.Name = "gbPlagePeriod";
            this.gbPlagePeriod.TabStop = false;
            // 
            // dtFinLe
            // 
            resources.ApplyResources(this.dtFinLe, "dtFinLe");
            this.dtFinLe.Name = "dtFinLe";
            this.dtFinLe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dtFinLe_MouseDown);
            // 
            // LOccurence
            // 
            resources.ApplyResources(this.LOccurence, "LOccurence");
            this.LOccurence.Name = "LOccurence";
            // 
            // numOccurences
            // 
            resources.ApplyResources(this.numOccurences, "numOccurences");
            this.numOccurences.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOccurences.Name = "numOccurences";
            this.numOccurences.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOccurences.ValueChanged += new System.EventHandler(this.numOccurences_ValueChanged);
            this.numOccurences.MouseClick += new System.Windows.Forms.MouseEventHandler(this.numOccurences_MouseClick);
            // 
            // rbFinLe
            // 
            resources.ApplyResources(this.rbFinLe, "rbFinLe");
            this.rbFinLe.Name = "rbFinLe";
            this.rbFinLe.TabStop = true;
            this.rbFinLe.UseVisualStyleBackColor = true;
            // 
            // rbFinApres
            // 
            resources.ApplyResources(this.rbFinApres, "rbFinApres");
            this.rbFinApres.Name = "rbFinApres";
            this.rbFinApres.TabStop = true;
            this.rbFinApres.UseVisualStyleBackColor = true;
            // 
            // rbPasdeDate
            // 
            resources.ApplyResources(this.rbPasdeDate, "rbPasdeDate");
            this.rbPasdeDate.Name = "rbPasdeDate";
            this.rbPasdeDate.TabStop = true;
            this.rbPasdeDate.UseVisualStyleBackColor = true;
            // 
            // dtpDebut
            // 
            resources.ApplyResources(this.dtpDebut, "dtpDebut");
            this.dtpDebut.Name = "dtpDebut";
            // 
            // LDebut
            // 
            resources.ApplyResources(this.LDebut, "LDebut");
            this.LDebut.Name = "LDebut";
            // 
            // txtIdPeriod
            // 
            resources.ApplyResources(this.txtIdPeriod, "txtIdPeriod");
            this.txtIdPeriod.Name = "txtIdPeriod";
            // 
            // rbOccurence
            // 
            resources.ApplyResources(this.rbOccurence, "rbOccurence");
            this.rbOccurence.Name = "rbOccurence";
            this.rbOccurence.TabStop = true;
            this.rbOccurence.UseVisualStyleBackColor = true;
            this.rbOccurence.CheckedChanged += new System.EventHandler(this.rbOccurence_CheckedChanged);
            // 
            // rbPeriod
            // 
            resources.ApplyResources(this.rbPeriod, "rbPeriod");
            this.rbPeriod.Name = "rbPeriod";
            this.rbPeriod.TabStop = true;
            this.rbPeriod.UseVisualStyleBackColor = true;
            this.rbPeriod.CheckedChanged += new System.EventHandler(this.rbPeriod_CheckedChanged);
            // 
            // LModif
            // 
            resources.ApplyResources(this.LModif, "LModif");
            this.LModif.Name = "LModif";
            // 
            // shapeContainer1
            // 
            resources.ApplyResources(this.shapeContainer1, "shapeContainer1");
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.rectangleShape2,
            this.rectangleShape1});
            this.shapeContainer1.TabStop = false;
            // 
            // rectangleShape2
            // 
            resources.ApplyResources(this.rectangleShape2, "rectangleShape2");
            this.rectangleShape2.Name = "rectangleShape2";
            // 
            // rectangleShape1
            // 
            resources.ApplyResources(this.rectangleShape1, "rectangleShape1");
            this.rectangleShape1.Name = "rectangleShape1";
            // 
            // bDesactiveConfig
            // 
            this.bDesactiveConfig.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bDesactiveConfig, "bDesactiveConfig");
            this.bDesactiveConfig.Name = "bDesactiveConfig";
            this.bDesactiveConfig.UseVisualStyleBackColor = false;
            this.bDesactiveConfig.Click += new System.EventHandler(this.bDesactiveConfig_Click);
            // 
            // bActiverConfig
            // 
            this.bActiverConfig.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bActiverConfig, "bActiverConfig");
            this.bActiverConfig.Name = "bActiverConfig";
            this.bActiverConfig.UseVisualStyleBackColor = false;
            this.bActiverConfig.Click += new System.EventHandler(this.bActiverConfig_Click);
            // 
            // checkedListBoxGroup
            // 
            this.checkedListBoxGroup.FormattingEnabled = true;
            resources.ApplyResources(this.checkedListBoxGroup, "checkedListBoxGroup");
            this.checkedListBoxGroup.Name = "checkedListBoxGroup";
            // 
            // dtpDebutDate
            // 
            resources.ApplyResources(this.dtpDebutDate, "dtpDebutDate");
            this.dtpDebutDate.Name = "dtpDebutDate";
            // 
            // dtpFinDate
            // 
            resources.ApplyResources(this.dtpFinDate, "dtpFinDate");
            this.dtpFinDate.Name = "dtpFinDate";
            // 
            // LFiltre
            // 
            resources.ApplyResources(this.LFiltre, "LFiltre");
            this.LFiltre.Name = "LFiltre";
            // 
            // LDateDu
            // 
            resources.ApplyResources(this.LDateDu, "LDateDu");
            this.LDateDu.Name = "LDateDu";
            // 
            // LDateAu
            // 
            resources.ApplyResources(this.LDateAu, "LDateAu");
            this.LDateAu.Name = "LDateAu";
            // 
            // bSearch
            // 
            this.bSearch.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bSearch, "bSearch");
            this.bSearch.Name = "bSearch";
            this.bSearch.UseVisualStyleBackColor = false;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // bAnnulerRecherche
            // 
            this.bAnnulerRecherche.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bAnnulerRecherche, "bAnnulerRecherche");
            this.bAnnulerRecherche.Name = "bAnnulerRecherche";
            this.bAnnulerRecherche.UseVisualStyleBackColor = false;
            this.bAnnulerRecherche.Click += new System.EventHandler(this.bAnnulerRecherche_Click);
            // 
            // gROUPTRANSPONDERSBindingSource
            // 
            this.gROUPTRANSPONDERSBindingSource.DataMember = "GROUP_TRANSPONDERS";
            this.gROUPTRANSPONDERSBindingSource.DataSource = this.mINTDataSet;
            // 
            // gROUP_TRANSPONDERSTableAdapter
            // 
            this.gROUP_TRANSPONDERSTableAdapter.ClearBeforeFill = true;
            // 
            // sCHEDULESTableAdapter
            // 
            this.sCHEDULESTableAdapter.ClearBeforeFill = true;
            // 
            // lComment
            // 
            resources.ApplyResources(this.lComment, "lComment");
            this.lComment.Name = "lComment";
            // 
            // txtComment
            // 
            resources.ApplyResources(this.txtComment, "txtComment");
            this.txtComment.Name = "txtComment";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Name = "label1";
            // 
            // Planification
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtComment);
            this.Controls.Add(this.lComment);
            this.Controls.Add(this.bAnnulerRecherche);
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.LDateAu);
            this.Controls.Add(this.LDateDu);
            this.Controls.Add(this.LFiltre);
            this.Controls.Add(this.dtpFinDate);
            this.Controls.Add(this.dtpDebutDate);
            this.Controls.Add(this.bDesactiveConfig);
            this.Controls.Add(this.bActiverConfig);
            this.Controls.Add(this.checkedListBoxGroup);
            this.Controls.Add(this.rbPeriod);
            this.Controls.Add(this.rbOccurence);
            this.Controls.Add(this.LModif);
            this.Controls.Add(this.txtIdPeriod);
            this.Controls.Add(this.gbPlagePeriod);
            this.Controls.Add(this.gbPeriodicite);
            this.Controls.Add(this.labelOption);
            this.Controls.Add(this.cbPeriod);
            this.Controls.Add(this.TxtID);
            this.Controls.Add(this.LId);
            this.Controls.Add(this.bCancelSupprimer);
            this.Controls.Add(this.bCancelAjout);
            this.Controls.Add(this.bokSupprimer);
            this.Controls.Add(this.bokAjouter);
            this.Controls.Add(this.BCancelModif);
            this.Controls.Add(this.BokModifier);
            this.Controls.Add(this.dateTimePlanif);
            this.Controls.Add(this.LDatePlanif);
            this.Controls.Add(this.LInfo);
            this.Controls.Add(this.BModifierPlanif);
            this.Controls.Add(this.BSupprimerPlanif);
            this.Controls.Add(this.BAjouterPlanif);
            this.Controls.Add(this.dataGridPlanif);
            this.Controls.Add(this.LListePlanif);
            this.Controls.Add(this.TxtNomPlanif);
            this.Controls.Add(this.LNomPlanif);
            this.Controls.Add(this.LListeGroup);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Planification";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Planification_FormClosing);
            this.Load += new System.EventHandler(this.Planification_Load);
            this.Enter += new System.EventHandler(this.Planification_Enter);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPlanif)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sCHEDULESBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            this.gbPeriodicite.ResumeLayout(false);
            this.gbPeriodicite.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAutre)).EndInit();
            this.gbPlagePeriod.ResumeLayout(false);
            this.gbPlagePeriod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOccurences)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gROUPTRANSPONDERSBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource gROUPTRANSPONDERSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter gROUP_TRANSPONDERSTableAdapter;
        private System.Windows.Forms.Label LListeGroup;
        private System.Windows.Forms.Label LNomPlanif;
        private System.Windows.Forms.TextBox TxtNomPlanif;
        private System.Windows.Forms.Label LListePlanif;
        private System.Windows.Forms.DataGridView dataGridPlanif;
        private System.Windows.Forms.Button BModifierPlanif;
        private System.Windows.Forms.Button BSupprimerPlanif;
        private System.Windows.Forms.Button BAjouterPlanif;
        private System.Windows.Forms.Label LInfo;
        private System.Windows.Forms.Label LDatePlanif;
        private System.Windows.Forms.DateTimePicker dateTimePlanif;
        private System.Windows.Forms.Button bCancelSupprimer;
        private System.Windows.Forms.Button bCancelAjout;
        private System.Windows.Forms.Button bokSupprimer;
        private System.Windows.Forms.Button bokAjouter;
        private System.Windows.Forms.Button BCancelModif;
        private System.Windows.Forms.Button BokModifier;
        private System.Windows.Forms.BindingSource sCHEDULESBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter sCHEDULESTableAdapter;
        private System.Windows.Forms.Label LId;
        private System.Windows.Forms.TextBox TxtID;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.CheckBox cbPeriod;
        private System.Windows.Forms.Label labelOption;
        private System.Windows.Forms.GroupBox gbPeriodicite;
        private System.Windows.Forms.RadioButton rbAnnuelle;
        private System.Windows.Forms.RadioButton rbMenusuelle;
        private System.Windows.Forms.RadioButton rbHebdo;
        private System.Windows.Forms.RadioButton rbQuotidienne;
        private System.Windows.Forms.GroupBox gbPlagePeriod;
        private System.Windows.Forms.DateTimePicker dtFinLe;
        private System.Windows.Forms.Label LOccurence;
        private System.Windows.Forms.NumericUpDown numOccurences;
        private System.Windows.Forms.RadioButton rbFinLe;
        private System.Windows.Forms.RadioButton rbFinApres;
        private System.Windows.Forms.RadioButton rbPasdeDate;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Label LDebut;
        private System.Windows.Forms.TextBox txtIdPeriod;
        private System.Windows.Forms.Label lSemaine;
        private System.Windows.Forms.ComboBox cbbHebdo;
        private System.Windows.Forms.RadioButton rbOccurence;
        private System.Windows.Forms.RadioButton rbPeriod;
        private System.Windows.Forms.Label LModif;
        private System.Windows.Forms.NumericUpDown nudAutre;
        private System.Windows.Forms.ComboBox cbbAutre;
        private System.Windows.Forms.RadioButton rbAutre;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShape1;
        private System.Windows.Forms.Button bDesactiveConfig;
        private System.Windows.Forms.Button bActiverConfig;
        private System.Windows.Forms.CheckedListBox checkedListBoxGroup;
        private System.Windows.Forms.DateTimePicker dtpDebutDate;
        private System.Windows.Forms.DateTimePicker dtpFinDate;
        private System.Windows.Forms.Label LFiltre;
        private System.Windows.Forms.Label LDateDu;
        private System.Windows.Forms.Label LDateAu;
        private System.Windows.Forms.Button bSearch;
        private System.Windows.Forms.Button bAnnulerRecherche;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShape2;
        private System.Windows.Forms.DataGridViewTextBoxColumn planningIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn schedulesNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn plannedDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn performedDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn groupTransponderIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdPeriodicity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ListeGroupe;
        private System.Windows.Forms.DataGridViewTextBoxColumn Comment;
        private System.Windows.Forms.Label lComment;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Label label1;
    }
}