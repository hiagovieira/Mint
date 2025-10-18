namespace Project_Mint
{
    partial class Block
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Block));
            this.LInfo = new System.Windows.Forms.Label();
            this.TxtRFID = new System.Windows.Forms.TextBox();
            this.LRFID = new System.Windows.Forms.Label();
            this.LAjout = new System.Windows.Forms.Label();
            this.LNomMachine = new System.Windows.Forms.Label();
            this.LEtatMachine = new System.Windows.Forms.Label();
            this.LComponent = new System.Windows.Forms.Label();
            this.LLubrifiant = new System.Windows.Forms.Label();
            this.TxtLub = new System.Windows.Forms.TextBox();
            this.TxtComp = new System.Windows.Forms.TextBox();
            this.TxtEtat = new System.Windows.Forms.TextBox();
            this.TxtNomMach = new System.Windows.Forms.TextBox();
            this.rectangleShape1 = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.dataGridViewNipple = new System.Windows.Forms.DataGridView();
            this.ColNippleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ref = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTolPress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyGraisse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTolGraisse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IntervalGraisse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitInterval = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Tolerance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bCancel = new System.Windows.Forms.Button();
            this.bEnreg = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).BeginInit();
            this.SuspendLayout();
            // 
            // LInfo
            // 
            resources.ApplyResources(this.LInfo, "LInfo");
            this.LInfo.Name = "LInfo";
            // 
            // TxtRFID
            // 
            resources.ApplyResources(this.TxtRFID, "TxtRFID");
            this.TxtRFID.Name = "TxtRFID";
            // 
            // LRFID
            // 
            resources.ApplyResources(this.LRFID, "LRFID");
            this.LRFID.Name = "LRFID";
            // 
            // LAjout
            // 
            resources.ApplyResources(this.LAjout, "LAjout");
            this.LAjout.Name = "LAjout";
            // 
            // LNomMachine
            // 
            resources.ApplyResources(this.LNomMachine, "LNomMachine");
            this.LNomMachine.Name = "LNomMachine";
            // 
            // LEtatMachine
            // 
            resources.ApplyResources(this.LEtatMachine, "LEtatMachine");
            this.LEtatMachine.Name = "LEtatMachine";
            // 
            // LComponent
            // 
            resources.ApplyResources(this.LComponent, "LComponent");
            this.LComponent.Name = "LComponent";
            // 
            // LLubrifiant
            // 
            resources.ApplyResources(this.LLubrifiant, "LLubrifiant");
            this.LLubrifiant.Name = "LLubrifiant";
            // 
            // TxtLub
            // 
            resources.ApplyResources(this.TxtLub, "TxtLub");
            this.TxtLub.Name = "TxtLub";
            // 
            // TxtComp
            // 
            resources.ApplyResources(this.TxtComp, "TxtComp");
            this.TxtComp.Name = "TxtComp";
            // 
            // TxtEtat
            // 
            resources.ApplyResources(this.TxtEtat, "TxtEtat");
            this.TxtEtat.Name = "TxtEtat";
            // 
            // TxtNomMach
            // 
            resources.ApplyResources(this.TxtNomMach, "TxtNomMach");
            this.TxtNomMach.Name = "TxtNomMach";
            // 
            // rectangleShape1
            // 
            resources.ApplyResources(this.rectangleShape1, "rectangleShape1");
            this.rectangleShape1.Name = "rectangleShape1";
            // 
            // shapeContainer1
            // 
            resources.ApplyResources(this.shapeContainer1, "shapeContainer1");
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.rectangleShape1});
            this.shapeContainer1.TabStop = false;
            // 
            // dataGridViewNipple
            // 
            resources.ApplyResources(this.dataGridViewNipple, "dataGridViewNipple");
            this.dataGridViewNipple.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dataGridViewNipple.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNipple.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColNippleName,
            this.Ref,
            this.ColTolPress,
            this.QtyGraisse,
            this.ColTolGraisse,
            this.IntervalGraisse,
            this.UnitInterval,
            this.Tolerance});
            this.dataGridViewNipple.Name = "dataGridViewNipple";
            this.dataGridViewNipple.RowTemplate.Height = 24;
            this.dataGridViewNipple.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewNipple_CellEnter);
            // 
            // ColNippleName
            // 
            resources.ApplyResources(this.ColNippleName, "ColNippleName");
            this.ColNippleName.Name = "ColNippleName";
            // 
            // Ref
            // 
            resources.ApplyResources(this.Ref, "Ref");
            this.Ref.Name = "Ref";
            // 
            // ColTolPress
            // 
            resources.ApplyResources(this.ColTolPress, "ColTolPress");
            this.ColTolPress.Name = "ColTolPress";
            // 
            // QtyGraisse
            // 
            resources.ApplyResources(this.QtyGraisse, "QtyGraisse");
            this.QtyGraisse.Name = "QtyGraisse";
            // 
            // ColTolGraisse
            // 
            resources.ApplyResources(this.ColTolGraisse, "ColTolGraisse");
            this.ColTolGraisse.Name = "ColTolGraisse";
            // 
            // IntervalGraisse
            // 
            resources.ApplyResources(this.IntervalGraisse, "IntervalGraisse");
            this.IntervalGraisse.Name = "IntervalGraisse";
            // 
            // UnitInterval
            // 
            resources.ApplyResources(this.UnitInterval, "UnitInterval");
            this.UnitInterval.Items.AddRange(new object[] {
            "Jour(s)",
            "Semaine(s)",
            "Mois",
            "Année(s)"});
            this.UnitInterval.Name = "UnitInterval";
            this.UnitInterval.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.UnitInterval.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Tolerance
            // 
            resources.ApplyResources(this.Tolerance, "Tolerance");
            this.Tolerance.Name = "Tolerance";
            // 
            // bCancel
            // 
            this.bCancel.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancel, "bCancel");
            this.bCancel.Name = "bCancel";
            this.bCancel.UseVisualStyleBackColor = false;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // bEnreg
            // 
            this.bEnreg.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bEnreg, "bEnreg");
            this.bEnreg.Name = "bEnreg";
            this.bEnreg.UseVisualStyleBackColor = false;
            this.bEnreg.Click += new System.EventHandler(this.bEnreg_Click);
            // 
            // Block
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bEnreg);
            this.Controls.Add(this.dataGridViewNipple);
            this.Controls.Add(this.TxtNomMach);
            this.Controls.Add(this.TxtEtat);
            this.Controls.Add(this.TxtComp);
            this.Controls.Add(this.TxtLub);
            this.Controls.Add(this.LNomMachine);
            this.Controls.Add(this.LEtatMachine);
            this.Controls.Add(this.LComponent);
            this.Controls.Add(this.LLubrifiant);
            this.Controls.Add(this.LAjout);
            this.Controls.Add(this.TxtRFID);
            this.Controls.Add(this.LRFID);
            this.Controls.Add(this.LInfo);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Block";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Block_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LInfo;
        private System.Windows.Forms.TextBox TxtRFID;
        private System.Windows.Forms.Label LRFID;
        private System.Windows.Forms.Label LAjout;
        private System.Windows.Forms.Label LNomMachine;
        private System.Windows.Forms.Label LEtatMachine;
        private System.Windows.Forms.Label LComponent;
        private System.Windows.Forms.Label LLubrifiant;
        private System.Windows.Forms.TextBox TxtLub;
        private System.Windows.Forms.TextBox TxtComp;
        private System.Windows.Forms.TextBox TxtEtat;
        private System.Windows.Forms.TextBox TxtNomMach;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.DataGridView dataGridViewNipple;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.Button bEnreg;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNippleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ref;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTolPress;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyGraisse;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTolGraisse;
        private System.Windows.Forms.DataGridViewTextBoxColumn IntervalGraisse;
        private System.Windows.Forms.DataGridViewComboBoxColumn UnitInterval;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tolerance;
    }
}