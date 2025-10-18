namespace Project_Mint
{
    partial class DataReadExcel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataReadExcel));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.LTotEffOublie = new System.Windows.Forms.Label();
            this.txtTotalEff = new System.Windows.Forms.TextBox();
            this.LTotEff = new System.Windows.Forms.Label();
            this.dataGridViewTagReconnu = new System.Windows.Forms.DataGridView();
            this.ColTagID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMachineName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCompName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNipple = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cbbErrCodeOublie = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAction2 = new System.Windows.Forms.TextBox();
            this.txtTotOublie = new System.Windows.Forms.TextBox();
            this.LTotOublie = new System.Windows.Forms.Label();
            this.dataGridViewOublier = new System.Windows.Forms.DataGridView();
            this.ColTagIdOublie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMachineNameOublie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCompNameOublie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNippleOublie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColErrOublie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColErrMsg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rectangleShape3 = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.bValid = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTagReconnu)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOublier)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // LTitle
            // 
            resources.ApplyResources(this.LTitle, "LTitle");
            this.LTitle.Name = "LTitle";
            // 
            // lineShape1
            // 
            this.lineShape1.Name = "lineShape1";
            resources.ApplyResources(this.lineShape1, "lineShape1");
            // 
            // shapeContainer1
            // 
            resources.ApplyResources(this.shapeContainer1, "shapeContainer1");
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.TabStop = false;
            // 
            // tabControl1
            // 
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.LTotEffOublie);
            this.tabPage1.Controls.Add(this.txtTotalEff);
            this.tabPage1.Controls.Add(this.LTotEff);
            this.tabPage1.Controls.Add(this.dataGridViewTagReconnu);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // LTotEffOublie
            // 
            resources.ApplyResources(this.LTotEffOublie, "LTotEffOublie");
            this.LTotEffOublie.Name = "LTotEffOublie";
            // 
            // txtTotalEff
            // 
            resources.ApplyResources(this.txtTotalEff, "txtTotalEff");
            this.txtTotalEff.Name = "txtTotalEff";
            // 
            // LTotEff
            // 
            resources.ApplyResources(this.LTotEff, "LTotEff");
            this.LTotEff.Name = "LTotEff";
            // 
            // dataGridViewTagReconnu
            // 
            this.dataGridViewTagReconnu.AllowUserToAddRows = false;
            this.dataGridViewTagReconnu.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridViewTagReconnu, "dataGridViewTagReconnu");
            this.dataGridViewTagReconnu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTagReconnu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColTagID,
            this.ColMachineName,
            this.ColCompName,
            this.ColNipple});
            this.dataGridViewTagReconnu.Name = "dataGridViewTagReconnu";
            this.dataGridViewTagReconnu.ReadOnly = true;
            // 
            // ColTagID
            // 
            resources.ApplyResources(this.ColTagID, "ColTagID");
            this.ColTagID.Name = "ColTagID";
            this.ColTagID.ReadOnly = true;
            // 
            // ColMachineName
            // 
            resources.ApplyResources(this.ColMachineName, "ColMachineName");
            this.ColMachineName.Name = "ColMachineName";
            this.ColMachineName.ReadOnly = true;
            // 
            // ColCompName
            // 
            resources.ApplyResources(this.ColCompName, "ColCompName");
            this.ColCompName.Name = "ColCompName";
            this.ColCompName.ReadOnly = true;
            // 
            // ColNipple
            // 
            resources.ApplyResources(this.ColNipple, "ColNipple");
            this.ColNipple.Name = "ColNipple";
            this.ColNipple.ReadOnly = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox4);
            this.tabPage3.Controls.Add(this.txtTotOublie);
            this.tabPage3.Controls.Add(this.LTotOublie);
            this.tabPage3.Controls.Add(this.dataGridViewOublier);
            resources.ApplyResources(this.tabPage3, "tabPage3");
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            resources.ApplyResources(this.groupBox4, "groupBox4");
            this.groupBox4.Controls.Add(this.cbbErrCodeOublie);
            this.groupBox4.Controls.Add(this.button1);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.txtAction2);
            this.groupBox4.ForeColor = System.Drawing.Color.Black;
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.TabStop = false;
            // 
            // cbbErrCodeOublie
            // 
            this.cbbErrCodeOublie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbErrCodeOublie.FormattingEnabled = true;
            resources.ApplyResources(this.cbbErrCodeOublie, "cbbErrCodeOublie");
            this.cbbErrCodeOublie.Name = "cbbErrCodeOublie";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // txtAction2
            // 
            resources.ApplyResources(this.txtAction2, "txtAction2");
            this.txtAction2.Name = "txtAction2";
            // 
            // txtTotOublie
            // 
            resources.ApplyResources(this.txtTotOublie, "txtTotOublie");
            this.txtTotOublie.Name = "txtTotOublie";
            // 
            // LTotOublie
            // 
            resources.ApplyResources(this.LTotOublie, "LTotOublie");
            this.LTotOublie.Name = "LTotOublie";
            // 
            // dataGridViewOublier
            // 
            this.dataGridViewOublier.AllowUserToAddRows = false;
            this.dataGridViewOublier.AllowUserToDeleteRows = false;
            resources.ApplyResources(this.dataGridViewOublier, "dataGridViewOublier");
            this.dataGridViewOublier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOublier.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColTagIdOublie,
            this.ColMachineNameOublie,
            this.ColCompNameOublie,
            this.ColNippleOublie,
            this.ColErrOublie,
            this.ColErrMsg});
            this.dataGridViewOublier.Name = "dataGridViewOublier";
            this.dataGridViewOublier.ReadOnly = true;
            this.dataGridViewOublier.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridViewOublier_RowHeaderMouseClick);
            // 
            // ColTagIdOublie
            // 
            resources.ApplyResources(this.ColTagIdOublie, "ColTagIdOublie");
            this.ColTagIdOublie.Name = "ColTagIdOublie";
            this.ColTagIdOublie.ReadOnly = true;
            // 
            // ColMachineNameOublie
            // 
            resources.ApplyResources(this.ColMachineNameOublie, "ColMachineNameOublie");
            this.ColMachineNameOublie.Name = "ColMachineNameOublie";
            this.ColMachineNameOublie.ReadOnly = true;
            // 
            // ColCompNameOublie
            // 
            resources.ApplyResources(this.ColCompNameOublie, "ColCompNameOublie");
            this.ColCompNameOublie.Name = "ColCompNameOublie";
            this.ColCompNameOublie.ReadOnly = true;
            // 
            // ColNippleOublie
            // 
            resources.ApplyResources(this.ColNippleOublie, "ColNippleOublie");
            this.ColNippleOublie.Name = "ColNippleOublie";
            this.ColNippleOublie.ReadOnly = true;
            // 
            // ColErrOublie
            // 
            resources.ApplyResources(this.ColErrOublie, "ColErrOublie");
            this.ColErrOublie.Name = "ColErrOublie";
            this.ColErrOublie.ReadOnly = true;
            // 
            // ColErrMsg
            // 
            resources.ApplyResources(this.ColErrMsg, "ColErrMsg");
            this.ColErrMsg.Name = "ColErrMsg";
            this.ColErrMsg.ReadOnly = true;
            // 
            // rectangleShape3
            // 
            this.rectangleShape3.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.rectangleShape3, "rectangleShape3");
            this.rectangleShape3.Name = "rectangleShape2";
            // 
            // progressBar1
            // 
            resources.ApplyResources(this.progressBar1, "progressBar1");
            this.progressBar1.Maximum = 200;
            this.progressBar1.Name = "progressBar1";
            // 
            // bValid
            // 
            resources.ApplyResources(this.bValid, "bValid");
            this.bValid.BackColor = System.Drawing.Color.White;
            this.bValid.Name = "bValid";
            this.bValid.UseVisualStyleBackColor = false;
            this.bValid.Click += new System.EventHandler(this.bValid_Click);
            // 
            // DataReadExcel
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bValid);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LTitle);
            this.Controls.Add(this.shapeContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DataReadExcel";
            this.ShowIcon = false;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTagReconnu)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOublier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label LTotEffOublie;
        private System.Windows.Forms.TextBox txtTotalEff;
        private System.Windows.Forms.Label LTotEff;
        private System.Windows.Forms.DataGridView dataGridViewTagReconnu;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ComboBox cbbErrCodeOublie;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAction2;
        private System.Windows.Forms.TextBox txtTotOublie;
        private System.Windows.Forms.Label LTotOublie;
        private System.Windows.Forms.DataGridView dataGridViewOublier;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShape3;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button bValid;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTagID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMachineName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCompName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNipple;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTagIdOublie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMachineNameOublie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCompNameOublie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNippleOublie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColErrOublie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColErrMsg;
    }
}