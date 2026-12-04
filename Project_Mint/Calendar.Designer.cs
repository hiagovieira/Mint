namespace Project_Mint
{
    partial class Calendar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calendar));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.aiCalendar1 = new AcceleratedIdeas.AICalendar();
            this.dataGridViewNipple = new System.Windows.Forms.DataGridView();
            this.transponderIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.drawingNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nippleRefDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.transponderNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pointTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.greaseQuantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.greaseUnitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.intervalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.intervalUnitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.intervalToleranceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstFillingDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.commentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.refPressureDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.realPressureDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.creationDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lubricantsIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roadsIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rFIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.componentIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.machineStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastLubricationDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categorieDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tRANSPONDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.LNbr = new System.Windows.Forms.Label();
            this.txtNbrPoints = new System.Windows.Forms.TextBox();
            this.dataGridViewDetailNipple = new System.Windows.Forms.DataGridView();
            this.ColSchedule = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColComp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNipple = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lList = new System.Windows.Forms.Label();
            this.txtQtyGraisse = new System.Windows.Forms.TextBox();
            this.lQty = new System.Windows.Forms.Label();
            this.txtDuree = new System.Windows.Forms.TextBox();
            this.LTempsApp = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lUnit = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Agenda = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.LTitre = new System.Windows.Forms.Label();
            this.bDeleteEff = new System.Windows.Forms.Button();
            this.bDeleteTimeLine = new System.Windows.Forms.Button();
            this.bPrint2 = new System.Windows.Forms.Button();
            this.bPrint = new System.Windows.Forms.Button();
            this.dataGridViewEffectif = new System.Windows.Forms.DataGridView();
            this.ColDateEff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDatetruncedEff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNbrHeureEff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bCancel = new System.Windows.Forms.Button();
            this.bValid = new System.Windows.Forms.Button();
            this.dataGridViewTimeLigne = new System.Windows.Forms.DataGridView();
            this.ColDatetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDateTrunced = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNbrHeure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bAddEffDispo = new System.Windows.Forms.Button();
            this.bAddTimeLine = new System.Windows.Forms.Button();
            this.GraphTemps = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.bLoadGraph = new System.Windows.Forms.Button();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.Lfin = new System.Windows.Forms.Label();
            this.dtpDebut = new System.Windows.Forms.DateTimePicker();
            this.LDebut = new System.Windows.Forms.Label();
            this.grpDetail = new System.Windows.Forms.GroupBox();
            this.lPlanifDate = new System.Windows.Forms.Label();
            this.LQtyAconsommer = new System.Windows.Forms.Label();
            this.LQtyConsommee = new System.Windows.Forms.Label();
            this.LtempsGraissage = new System.Windows.Forms.Label();
            this.LpointPlanifie = new System.Windows.Forms.Label();
            this.LpointRetard = new System.Windows.Forms.Label();
            this.LpointNonRealise = new System.Windows.Forms.Label();
            this.LpointsRealise = new System.Windows.Forms.Label();
            this.GraphMensuel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tRANSPONDERSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetailNipple)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.Agenda.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEffectif)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTimeLigne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GraphTemps)).BeginInit();
            this.grpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GraphMensuel)).BeginInit();
            this.SuspendLayout();
            // 
            // aiCalendar1
            // 
            resources.ApplyResources(this.aiCalendar1, "aiCalendar1");
            this.aiCalendar1.BackColor = System.Drawing.SystemColors.Control;
            this.aiCalendar1.CurrentMonth = 2;
            this.aiCalendar1.CurrentYear = 2011;
            this.aiCalendar1.ForeColor = System.Drawing.Color.Black;
            this.aiCalendar1.HeaderFont = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aiCalendar1.HeaderForeColor = System.Drawing.Color.Black;
            this.aiCalendar1.Name = "aiCalendar1";
            this.aiCalendar1.PaintDayPanelsDuringDesignMode = true;
            this.aiCalendar1.SelectedBorderColor = System.Drawing.Color.Blue;
            this.aiCalendar1.SelectExpand = false;
            this.aiCalendar1.StyleType = AcceleratedIdeas.AICalendar.AIStyleTypes._VISTA;
            this.aiCalendar1.WithContextMenu = true;
            //this.aiCalendar1.CalendarDayClick += new AcceleratedIdeas.AICalendar.AICalendarDayClickHandler(this.aiCalendar1_CalendarDayClick);
            //this.aiCalendar1.CalendarDayDayDoubleClick += new AcceleratedIdeas.AICalendar.AICalendarDayDoubleClickHandler(this.aiCalendar1_CalendarDayDayDoubleClick);
            //this.aiCalendar1.CalendarMonthChange += new AcceleratedIdeas.AICalendar.AICalendarMonthChangeHandler(this.aiCalendar1_CalendarMonthChange);
            // 
            // dataGridViewNipple
            // 
            this.dataGridViewNipple.AllowUserToAddRows = false;
            this.dataGridViewNipple.AllowUserToDeleteRows = false;
            this.dataGridViewNipple.AutoGenerateColumns = false;
            this.dataGridViewNipple.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNipple.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.transponderIDDataGridViewTextBoxColumn,
            this.drawingNumberDataGridViewTextBoxColumn,
            this.nippleRefDataGridViewTextBoxColumn,
            this.transponderNameDataGridViewTextBoxColumn,
            this.pointTypeDataGridViewTextBoxColumn,
            this.greaseQuantityDataGridViewTextBoxColumn,
            this.greaseUnitDataGridViewTextBoxColumn,
            this.intervalDataGridViewTextBoxColumn,
            this.intervalUnitDataGridViewTextBoxColumn,
            this.intervalToleranceDataGridViewTextBoxColumn,
            this.firstFillingDataGridViewTextBoxColumn,
            this.commentDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.refPressureDataGridViewTextBoxColumn,
            this.realPressureDataGridViewTextBoxColumn,
            this.creationDateDataGridViewTextBoxColumn,
            this.lubricantsIDDataGridViewTextBoxColumn,
            this.roadsIDDataGridViewTextBoxColumn,
            this.rFIDDataGridViewTextBoxColumn,
            this.componentIDDataGridViewTextBoxColumn,
            this.machineStatusDataGridViewTextBoxColumn,
            this.lastLubricationDateDataGridViewTextBoxColumn,
            this.categorieDataGridViewTextBoxColumn});
            this.dataGridViewNipple.DataSource = this.tRANSPONDERSBindingSource;
            resources.ApplyResources(this.dataGridViewNipple, "dataGridViewNipple");
            this.dataGridViewNipple.Name = "dataGridViewNipple";
            this.dataGridViewNipple.ReadOnly = true;
            this.dataGridViewNipple.RowTemplate.Height = 24;
            // 
            // transponderIDDataGridViewTextBoxColumn
            // 
            this.transponderIDDataGridViewTextBoxColumn.DataPropertyName = "TransponderID";
            resources.ApplyResources(this.transponderIDDataGridViewTextBoxColumn, "transponderIDDataGridViewTextBoxColumn");
            this.transponderIDDataGridViewTextBoxColumn.Name = "transponderIDDataGridViewTextBoxColumn";
            this.transponderIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // drawingNumberDataGridViewTextBoxColumn
            // 
            this.drawingNumberDataGridViewTextBoxColumn.DataPropertyName = "DrawingNumber";
            resources.ApplyResources(this.drawingNumberDataGridViewTextBoxColumn, "drawingNumberDataGridViewTextBoxColumn");
            this.drawingNumberDataGridViewTextBoxColumn.Name = "drawingNumberDataGridViewTextBoxColumn";
            this.drawingNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nippleRefDataGridViewTextBoxColumn
            // 
            this.nippleRefDataGridViewTextBoxColumn.DataPropertyName = "NippleRef";
            resources.ApplyResources(this.nippleRefDataGridViewTextBoxColumn, "nippleRefDataGridViewTextBoxColumn");
            this.nippleRefDataGridViewTextBoxColumn.Name = "nippleRefDataGridViewTextBoxColumn";
            this.nippleRefDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // transponderNameDataGridViewTextBoxColumn
            // 
            this.transponderNameDataGridViewTextBoxColumn.DataPropertyName = "TransponderName";
            resources.ApplyResources(this.transponderNameDataGridViewTextBoxColumn, "transponderNameDataGridViewTextBoxColumn");
            this.transponderNameDataGridViewTextBoxColumn.Name = "transponderNameDataGridViewTextBoxColumn";
            this.transponderNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // pointTypeDataGridViewTextBoxColumn
            // 
            this.pointTypeDataGridViewTextBoxColumn.DataPropertyName = "PointType";
            resources.ApplyResources(this.pointTypeDataGridViewTextBoxColumn, "pointTypeDataGridViewTextBoxColumn");
            this.pointTypeDataGridViewTextBoxColumn.Name = "pointTypeDataGridViewTextBoxColumn";
            this.pointTypeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // greaseQuantityDataGridViewTextBoxColumn
            // 
            this.greaseQuantityDataGridViewTextBoxColumn.DataPropertyName = "GreaseQuantity";
            resources.ApplyResources(this.greaseQuantityDataGridViewTextBoxColumn, "greaseQuantityDataGridViewTextBoxColumn");
            this.greaseQuantityDataGridViewTextBoxColumn.Name = "greaseQuantityDataGridViewTextBoxColumn";
            this.greaseQuantityDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // greaseUnitDataGridViewTextBoxColumn
            // 
            this.greaseUnitDataGridViewTextBoxColumn.DataPropertyName = "GreaseUnit";
            resources.ApplyResources(this.greaseUnitDataGridViewTextBoxColumn, "greaseUnitDataGridViewTextBoxColumn");
            this.greaseUnitDataGridViewTextBoxColumn.Name = "greaseUnitDataGridViewTextBoxColumn";
            this.greaseUnitDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // intervalDataGridViewTextBoxColumn
            // 
            this.intervalDataGridViewTextBoxColumn.DataPropertyName = "Interval";
            resources.ApplyResources(this.intervalDataGridViewTextBoxColumn, "intervalDataGridViewTextBoxColumn");
            this.intervalDataGridViewTextBoxColumn.Name = "intervalDataGridViewTextBoxColumn";
            this.intervalDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // intervalUnitDataGridViewTextBoxColumn
            // 
            this.intervalUnitDataGridViewTextBoxColumn.DataPropertyName = "IntervalUnit";
            resources.ApplyResources(this.intervalUnitDataGridViewTextBoxColumn, "intervalUnitDataGridViewTextBoxColumn");
            this.intervalUnitDataGridViewTextBoxColumn.Name = "intervalUnitDataGridViewTextBoxColumn";
            this.intervalUnitDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // intervalToleranceDataGridViewTextBoxColumn
            // 
            this.intervalToleranceDataGridViewTextBoxColumn.DataPropertyName = "IntervalTolerance";
            resources.ApplyResources(this.intervalToleranceDataGridViewTextBoxColumn, "intervalToleranceDataGridViewTextBoxColumn");
            this.intervalToleranceDataGridViewTextBoxColumn.Name = "intervalToleranceDataGridViewTextBoxColumn";
            this.intervalToleranceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // firstFillingDataGridViewTextBoxColumn
            // 
            this.firstFillingDataGridViewTextBoxColumn.DataPropertyName = "FirstFilling";
            resources.ApplyResources(this.firstFillingDataGridViewTextBoxColumn, "firstFillingDataGridViewTextBoxColumn");
            this.firstFillingDataGridViewTextBoxColumn.Name = "firstFillingDataGridViewTextBoxColumn";
            this.firstFillingDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // commentDataGridViewTextBoxColumn
            // 
            this.commentDataGridViewTextBoxColumn.DataPropertyName = "Comment";
            resources.ApplyResources(this.commentDataGridViewTextBoxColumn, "commentDataGridViewTextBoxColumn");
            this.commentDataGridViewTextBoxColumn.Name = "commentDataGridViewTextBoxColumn";
            this.commentDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            resources.ApplyResources(this.statusDataGridViewTextBoxColumn, "statusDataGridViewTextBoxColumn");
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // refPressureDataGridViewTextBoxColumn
            // 
            this.refPressureDataGridViewTextBoxColumn.DataPropertyName = "RefPressure";
            resources.ApplyResources(this.refPressureDataGridViewTextBoxColumn, "refPressureDataGridViewTextBoxColumn");
            this.refPressureDataGridViewTextBoxColumn.Name = "refPressureDataGridViewTextBoxColumn";
            this.refPressureDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // realPressureDataGridViewTextBoxColumn
            // 
            this.realPressureDataGridViewTextBoxColumn.DataPropertyName = "RealPressure";
            resources.ApplyResources(this.realPressureDataGridViewTextBoxColumn, "realPressureDataGridViewTextBoxColumn");
            this.realPressureDataGridViewTextBoxColumn.Name = "realPressureDataGridViewTextBoxColumn";
            this.realPressureDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // creationDateDataGridViewTextBoxColumn
            // 
            this.creationDateDataGridViewTextBoxColumn.DataPropertyName = "CreationDate";
            resources.ApplyResources(this.creationDateDataGridViewTextBoxColumn, "creationDateDataGridViewTextBoxColumn");
            this.creationDateDataGridViewTextBoxColumn.Name = "creationDateDataGridViewTextBoxColumn";
            this.creationDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // lubricantsIDDataGridViewTextBoxColumn
            // 
            this.lubricantsIDDataGridViewTextBoxColumn.DataPropertyName = "LubricantsID";
            resources.ApplyResources(this.lubricantsIDDataGridViewTextBoxColumn, "lubricantsIDDataGridViewTextBoxColumn");
            this.lubricantsIDDataGridViewTextBoxColumn.Name = "lubricantsIDDataGridViewTextBoxColumn";
            this.lubricantsIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // roadsIDDataGridViewTextBoxColumn
            // 
            this.roadsIDDataGridViewTextBoxColumn.DataPropertyName = "RoadsID";
            resources.ApplyResources(this.roadsIDDataGridViewTextBoxColumn, "roadsIDDataGridViewTextBoxColumn");
            this.roadsIDDataGridViewTextBoxColumn.Name = "roadsIDDataGridViewTextBoxColumn";
            this.roadsIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // rFIDDataGridViewTextBoxColumn
            // 
            this.rFIDDataGridViewTextBoxColumn.DataPropertyName = "RFID";
            resources.ApplyResources(this.rFIDDataGridViewTextBoxColumn, "rFIDDataGridViewTextBoxColumn");
            this.rFIDDataGridViewTextBoxColumn.Name = "rFIDDataGridViewTextBoxColumn";
            this.rFIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // componentIDDataGridViewTextBoxColumn
            // 
            this.componentIDDataGridViewTextBoxColumn.DataPropertyName = "ComponentID";
            resources.ApplyResources(this.componentIDDataGridViewTextBoxColumn, "componentIDDataGridViewTextBoxColumn");
            this.componentIDDataGridViewTextBoxColumn.Name = "componentIDDataGridViewTextBoxColumn";
            this.componentIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // machineStatusDataGridViewTextBoxColumn
            // 
            this.machineStatusDataGridViewTextBoxColumn.DataPropertyName = "MachineStatus";
            resources.ApplyResources(this.machineStatusDataGridViewTextBoxColumn, "machineStatusDataGridViewTextBoxColumn");
            this.machineStatusDataGridViewTextBoxColumn.Name = "machineStatusDataGridViewTextBoxColumn";
            this.machineStatusDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // lastLubricationDateDataGridViewTextBoxColumn
            // 
            this.lastLubricationDateDataGridViewTextBoxColumn.DataPropertyName = "LastLubricationDate";
            resources.ApplyResources(this.lastLubricationDateDataGridViewTextBoxColumn, "lastLubricationDateDataGridViewTextBoxColumn");
            this.lastLubricationDateDataGridViewTextBoxColumn.Name = "lastLubricationDateDataGridViewTextBoxColumn";
            this.lastLubricationDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // categorieDataGridViewTextBoxColumn
            // 
            this.categorieDataGridViewTextBoxColumn.DataPropertyName = "Categorie";
            resources.ApplyResources(this.categorieDataGridViewTextBoxColumn, "categorieDataGridViewTextBoxColumn");
            this.categorieDataGridViewTextBoxColumn.Name = "categorieDataGridViewTextBoxColumn";
            this.categorieDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tRANSPONDERSBindingSource
            // 
            this.tRANSPONDERSBindingSource.DataMember = "TRANSPONDERS";
            this.tRANSPONDERSBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // LNbr
            // 
            resources.ApplyResources(this.LNbr, "LNbr");
            this.LNbr.Name = "LNbr";
            // 
            // txtNbrPoints
            // 
            resources.ApplyResources(this.txtNbrPoints, "txtNbrPoints");
            this.txtNbrPoints.Name = "txtNbrPoints";
            this.txtNbrPoints.ReadOnly = true;
            // 
            // dataGridViewDetailNipple
            // 
            this.dataGridViewDetailNipple.AllowUserToAddRows = false;
            this.dataGridViewDetailNipple.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridViewDetailNipple, "dataGridViewDetailNipple");
            this.dataGridViewDetailNipple.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDetailNipple.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSchedule,
            this.ColGroup,
            this.ColMach,
            this.ColComp,
            this.ColNipple});
            this.dataGridViewDetailNipple.Name = "dataGridViewDetailNipple";
            this.dataGridViewDetailNipple.ReadOnly = true;
            this.dataGridViewDetailNipple.RowTemplate.Height = 24;
            // 
            // ColSchedule
            // 
            resources.ApplyResources(this.ColSchedule, "ColSchedule");
            this.ColSchedule.Name = "ColSchedule";
            this.ColSchedule.ReadOnly = true;
            // 
            // ColGroup
            // 
            resources.ApplyResources(this.ColGroup, "ColGroup");
            this.ColGroup.Name = "ColGroup";
            this.ColGroup.ReadOnly = true;
            // 
            // ColMach
            // 
            resources.ApplyResources(this.ColMach, "ColMach");
            this.ColMach.Name = "ColMach";
            this.ColMach.ReadOnly = true;
            // 
            // ColComp
            // 
            resources.ApplyResources(this.ColComp, "ColComp");
            this.ColComp.Name = "ColComp";
            this.ColComp.ReadOnly = true;
            // 
            // ColNipple
            // 
            resources.ApplyResources(this.ColNipple, "ColNipple");
            this.ColNipple.Name = "ColNipple";
            this.ColNipple.ReadOnly = true;
            // 
            // lList
            // 
            resources.ApplyResources(this.lList, "lList");
            this.lList.Name = "lList";
            // 
            // txtQtyGraisse
            // 
            resources.ApplyResources(this.txtQtyGraisse, "txtQtyGraisse");
            this.txtQtyGraisse.Name = "txtQtyGraisse";
            this.txtQtyGraisse.ReadOnly = true;
            // 
            // lQty
            // 
            resources.ApplyResources(this.lQty, "lQty");
            this.lQty.Name = "lQty";
            // 
            // txtDuree
            // 
            resources.ApplyResources(this.txtDuree, "txtDuree");
            this.txtDuree.Name = "txtDuree";
            this.txtDuree.ReadOnly = true;
            // 
            // LTempsApp
            // 
            resources.ApplyResources(this.LTempsApp, "LTempsApp");
            this.LTempsApp.Name = "LTempsApp";
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lUnit);
            this.groupBox1.Controls.Add(this.txtNbrPoints);
            this.groupBox1.Controls.Add(this.LTempsApp);
            this.groupBox1.Controls.Add(this.LNbr);
            this.groupBox1.Controls.Add(this.txtDuree);
            this.groupBox1.Controls.Add(this.lQty);
            this.groupBox1.Controls.Add(this.txtQtyGraisse);
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // lUnit
            // 
            resources.ApplyResources(this.lUnit, "lUnit");
            this.lUnit.Name = "lUnit";
            // 
            // tabControl1
            // 
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Controls.Add(this.Agenda);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // Agenda
            // 
            this.Agenda.Controls.Add(this.aiCalendar1);
            this.Agenda.Controls.Add(this.lList);
            this.Agenda.Controls.Add(this.dataGridViewDetailNipple);
            this.Agenda.Controls.Add(this.groupBox1);
            this.Agenda.Controls.Add(this.dataGridViewNipple);
            resources.ApplyResources(this.Agenda, "Agenda");
            this.Agenda.Name = "Agenda";
            this.Agenda.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.LTitre);
            this.tabPage2.Controls.Add(this.bDeleteEff);
            this.tabPage2.Controls.Add(this.bDeleteTimeLine);
            this.tabPage2.Controls.Add(this.bPrint2);
            this.tabPage2.Controls.Add(this.bPrint);
            this.tabPage2.Controls.Add(this.dataGridViewEffectif);
            this.tabPage2.Controls.Add(this.bCancel);
            this.tabPage2.Controls.Add(this.bValid);
            this.tabPage2.Controls.Add(this.dataGridViewTimeLigne);
            this.tabPage2.Controls.Add(this.bAddEffDispo);
            this.tabPage2.Controls.Add(this.bAddTimeLine);
            this.tabPage2.Controls.Add(this.GraphTemps);
            this.tabPage2.Controls.Add(this.bLoadGraph);
            this.tabPage2.Controls.Add(this.dtpFin);
            this.tabPage2.Controls.Add(this.Lfin);
            this.tabPage2.Controls.Add(this.dtpDebut);
            this.tabPage2.Controls.Add(this.LDebut);
            this.tabPage2.Controls.Add(this.grpDetail);
            this.tabPage2.Controls.Add(this.GraphMensuel);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // LTitre
            // 
            resources.ApplyResources(this.LTitre, "LTitre");
            this.LTitre.Name = "LTitre";
            // 
            // bDeleteEff
            // 
            resources.ApplyResources(this.bDeleteEff, "bDeleteEff");
            this.bDeleteEff.BackColor = System.Drawing.Color.White;
            this.bDeleteEff.Name = "bDeleteEff";
            this.bDeleteEff.UseVisualStyleBackColor = false;
            this.bDeleteEff.Click += new System.EventHandler(this.bDeleteEff_Click);
            // 
            // bDeleteTimeLine
            // 
            resources.ApplyResources(this.bDeleteTimeLine, "bDeleteTimeLine");
            this.bDeleteTimeLine.BackColor = System.Drawing.Color.White;
            this.bDeleteTimeLine.Name = "bDeleteTimeLine";
            this.bDeleteTimeLine.UseVisualStyleBackColor = false;
            this.bDeleteTimeLine.Click += new System.EventHandler(this.bDeleteTimeLine_Click);
            // 
            // bPrint2
            // 
            resources.ApplyResources(this.bPrint2, "bPrint2");
            this.bPrint2.BackColor = System.Drawing.Color.White;
            this.bPrint2.Name = "bPrint2";
            this.bPrint2.UseVisualStyleBackColor = false;
            this.bPrint2.Click += new System.EventHandler(this.bPrint2_Click);
            // 
            // bPrint
            // 
            resources.ApplyResources(this.bPrint, "bPrint");
            this.bPrint.BackColor = System.Drawing.Color.White;
            this.bPrint.Name = "bPrint";
            this.bPrint.UseVisualStyleBackColor = false;
            this.bPrint.Click += new System.EventHandler(this.bPrint_Click);
            // 
            // dataGridViewEffectif
            // 
            resources.ApplyResources(this.dataGridViewEffectif, "dataGridViewEffectif");
            this.dataGridViewEffectif.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEffectif.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColDateEff,
            this.ColDatetruncedEff,
            this.ColNbrHeureEff});
            this.dataGridViewEffectif.Name = "dataGridViewEffectif";
            this.dataGridViewEffectif.RowTemplate.Height = 24;
            this.dataGridViewEffectif.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEffectif_CellContentClick);
            // 
            // ColDateEff
            // 
            resources.ApplyResources(this.ColDateEff, "ColDateEff");
            this.ColDateEff.Name = "ColDateEff";
            // 
            // ColDatetruncedEff
            // 
            resources.ApplyResources(this.ColDatetruncedEff, "ColDatetruncedEff");
            this.ColDatetruncedEff.Name = "ColDatetruncedEff";
            // 
            // ColNbrHeureEff
            // 
            resources.ApplyResources(this.ColNbrHeureEff, "ColNbrHeureEff");
            this.ColNbrHeureEff.Name = "ColNbrHeureEff";
            // 
            // bCancel
            // 
            resources.ApplyResources(this.bCancel, "bCancel");
            this.bCancel.BackColor = System.Drawing.Color.White;
            this.bCancel.Name = "bCancel";
            this.bCancel.UseVisualStyleBackColor = false;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // bValid
            // 
            resources.ApplyResources(this.bValid, "bValid");
            this.bValid.BackColor = System.Drawing.Color.White;
            this.bValid.Name = "bValid";
            this.bValid.UseVisualStyleBackColor = false;
            this.bValid.Click += new System.EventHandler(this.bValid_Click);
            // 
            // dataGridViewTimeLigne
            // 
            resources.ApplyResources(this.dataGridViewTimeLigne, "dataGridViewTimeLigne");
            this.dataGridViewTimeLigne.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTimeLigne.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColDatetime,
            this.ColDateTrunced,
            this.ColNbrHeure});
            this.dataGridViewTimeLigne.Name = "dataGridViewTimeLigne";
            this.dataGridViewTimeLigne.RowTemplate.Height = 24;
            // 
            // ColDatetime
            // 
            resources.ApplyResources(this.ColDatetime, "ColDatetime");
            this.ColDatetime.Name = "ColDatetime";
            // 
            // ColDateTrunced
            // 
            resources.ApplyResources(this.ColDateTrunced, "ColDateTrunced");
            this.ColDateTrunced.Name = "ColDateTrunced";
            // 
            // ColNbrHeure
            // 
            resources.ApplyResources(this.ColNbrHeure, "ColNbrHeure");
            this.ColNbrHeure.Name = "ColNbrHeure";
            // 
            // bAddEffDispo
            // 
            resources.ApplyResources(this.bAddEffDispo, "bAddEffDispo");
            this.bAddEffDispo.BackColor = System.Drawing.Color.White;
            this.bAddEffDispo.Name = "bAddEffDispo";
            this.bAddEffDispo.UseVisualStyleBackColor = false;
            this.bAddEffDispo.Click += new System.EventHandler(this.bAddEffDispo_Click);
            // 
            // bAddTimeLine
            // 
            resources.ApplyResources(this.bAddTimeLine, "bAddTimeLine");
            this.bAddTimeLine.BackColor = System.Drawing.Color.White;
            this.bAddTimeLine.Name = "bAddTimeLine";
            this.bAddTimeLine.UseVisualStyleBackColor = false;
            this.bAddTimeLine.Click += new System.EventHandler(this.bAddTimeLine_Click);
            // 
            // GraphTemps
            // 
            resources.ApplyResources(this.GraphTemps, "GraphTemps");
            chartArea1.Name = "ChartArea1";
            this.GraphTemps.ChartAreas.Add(chartArea1);
            this.GraphTemps.Name = "GraphTemps";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            this.GraphTemps.Series.Add(series1);
            // 
            // bLoadGraph
            // 
            this.bLoadGraph.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bLoadGraph, "bLoadGraph");
            this.bLoadGraph.Name = "bLoadGraph";
            this.bLoadGraph.UseVisualStyleBackColor = false;
            this.bLoadGraph.Click += new System.EventHandler(this.bLoadGraph_Click);
            // 
            // dtpFin
            // 
            resources.ApplyResources(this.dtpFin, "dtpFin");
            this.dtpFin.Name = "dtpFin";
            // 
            // Lfin
            // 
            resources.ApplyResources(this.Lfin, "Lfin");
            this.Lfin.Name = "Lfin";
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
            // grpDetail
            // 
            resources.ApplyResources(this.grpDetail, "grpDetail");
            this.grpDetail.Controls.Add(this.lPlanifDate);
            this.grpDetail.Controls.Add(this.LQtyAconsommer);
            this.grpDetail.Controls.Add(this.LQtyConsommee);
            this.grpDetail.Controls.Add(this.LtempsGraissage);
            this.grpDetail.Controls.Add(this.LpointPlanifie);
            this.grpDetail.Controls.Add(this.LpointRetard);
            this.grpDetail.Controls.Add(this.LpointNonRealise);
            this.grpDetail.Controls.Add(this.LpointsRealise);
            this.grpDetail.Name = "grpDetail";
            this.grpDetail.TabStop = false;
            // 
            // lPlanifDate
            // 
            resources.ApplyResources(this.lPlanifDate, "lPlanifDate");
            this.lPlanifDate.Name = "lPlanifDate";
            // 
            // LQtyAconsommer
            // 
            resources.ApplyResources(this.LQtyAconsommer, "LQtyAconsommer");
            this.LQtyAconsommer.Name = "LQtyAconsommer";
            // 
            // LQtyConsommee
            // 
            resources.ApplyResources(this.LQtyConsommee, "LQtyConsommee");
            this.LQtyConsommee.Name = "LQtyConsommee";
            // 
            // LtempsGraissage
            // 
            resources.ApplyResources(this.LtempsGraissage, "LtempsGraissage");
            this.LtempsGraissage.Name = "LtempsGraissage";
            // 
            // LpointPlanifie
            // 
            resources.ApplyResources(this.LpointPlanifie, "LpointPlanifie");
            this.LpointPlanifie.ForeColor = System.Drawing.Color.Blue;
            this.LpointPlanifie.Name = "LpointPlanifie";
            // 
            // LpointRetard
            // 
            resources.ApplyResources(this.LpointRetard, "LpointRetard");
            this.LpointRetard.ForeColor = System.Drawing.Color.Red;
            this.LpointRetard.Name = "LpointRetard";
            // 
            // LpointNonRealise
            // 
            resources.ApplyResources(this.LpointNonRealise, "LpointNonRealise");
            this.LpointNonRealise.Name = "LpointNonRealise";
            // 
            // LpointsRealise
            // 
            resources.ApplyResources(this.LpointsRealise, "LpointsRealise");
            this.LpointsRealise.Name = "LpointsRealise";
            // 
            // GraphMensuel
            // 
            resources.ApplyResources(this.GraphMensuel, "GraphMensuel");
            chartArea2.Name = "ChartArea1";
            this.GraphMensuel.ChartAreas.Add(chartArea2);
            this.GraphMensuel.Name = "GraphMensuel";
            series2.ChartArea = "ChartArea1";
            series2.Name = "Series1";
            this.GraphMensuel.Series.Add(series2);
            this.GraphMensuel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.GraphMensuel_MouseDown);
            // 
            // tRANSPONDERSTableAdapter
            // 
            this.tRANSPONDERSTableAdapter.ClearBeforeFill = true;
            // 
            // Calendar
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.tabControl1);
            this.Name = "Calendar";
            this.ShowIcon = false;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Calendar_FormClosing);
            this.Load += new System.EventHandler(this.Calendar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDetailNipple)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.Agenda.ResumeLayout(false);
            this.Agenda.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEffectif)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTimeLigne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GraphTemps)).EndInit();
            this.grpDetail.ResumeLayout(false);
            this.grpDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GraphMensuel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewNipple;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource tRANSPONDERSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter tRANSPONDERSTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn transponderIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn drawingNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nippleRefDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn transponderNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pointTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn greaseQuantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn greaseUnitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn intervalDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn intervalUnitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn intervalToleranceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstFillingDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn commentDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn refPressureDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn realPressureDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn creationDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lubricantsIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roadsIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rFIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn componentIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn machineStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastLubricationDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn categorieDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label LNbr;
        private System.Windows.Forms.TextBox txtNbrPoints;
        private System.Windows.Forms.DataGridView dataGridViewDetailNipple;
        private System.Windows.Forms.Label lList;
        private System.Windows.Forms.TextBox txtQtyGraisse;
        private System.Windows.Forms.Label lQty;
        private System.Windows.Forms.TextBox txtDuree;
        private System.Windows.Forms.Label LTempsApp;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lUnit;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Agenda;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataVisualization.Charting.Chart GraphMensuel;
        private System.Windows.Forms.GroupBox grpDetail;
        private System.Windows.Forms.Label LQtyAconsommer;
        private System.Windows.Forms.Label LQtyConsommee;
        private System.Windows.Forms.Label LtempsGraissage;
        private System.Windows.Forms.Label LpointPlanifie;
        private System.Windows.Forms.Label LpointRetard;
        private System.Windows.Forms.Label LpointNonRealise;
        private System.Windows.Forms.Label LpointsRealise;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label Lfin;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Label LDebut;
        private System.Windows.Forms.Button bLoadGraph;
        private System.Windows.Forms.DataVisualization.Charting.Chart GraphTemps;
        private System.Windows.Forms.DataGridView dataGridViewTimeLigne;
        private System.Windows.Forms.Button bAddEffDispo;
        private System.Windows.Forms.Button bAddTimeLine;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Button bValid;
        private System.Windows.Forms.DataGridView dataGridViewEffectif;
        private System.Windows.Forms.Button bPrint;
        private System.Windows.Forms.Button bPrint2;
        private System.Windows.Forms.Button bDeleteEff;
        private System.Windows.Forms.Button bDeleteTimeLine;
        private System.Windows.Forms.Label LTitre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDateEff;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDatetruncedEff;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNbrHeureEff;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDatetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDateTrunced;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNbrHeure;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMach;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNipple;
        private AcceleratedIdeas.AICalendar aiCalendar1;
        private System.Windows.Forms.Label lPlanifDate;
        private System.Windows.Forms.Label label1;
    }
}
