namespace Project_Mint
{
    partial class ChangeNippleGroup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeNippleGroup));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.dataGridViewNipple = new System.Windows.Forms.DataGridView();
            this.ColSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColMach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColComp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNipple = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIdNipple = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LListe = new System.Windows.Forms.Label();
            this.bEnreg = new System.Windows.Forms.Button();
            this.bDesactiveConfig = new System.Windows.Forms.Button();
            this.bActiverConfig = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Project_Mint.Properties.Resources.Sys_Workgroup_128;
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
            // dataGridViewNipple
            // 
            this.dataGridViewNipple.AllowUserToAddRows = false;
            this.dataGridViewNipple.AllowUserToDeleteRows = false;
            this.dataGridViewNipple.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNipple.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSelect,
            this.ColMach,
            this.ColComp,
            this.ColNipple,
            this.ColIdNipple});
            resources.ApplyResources(this.dataGridViewNipple, "dataGridViewNipple");
            this.dataGridViewNipple.Name = "dataGridViewNipple";
            // 
            // ColSelect
            // 
            resources.ApplyResources(this.ColSelect, "ColSelect");
            this.ColSelect.Name = "ColSelect";
            // 
            // ColMach
            // 
            this.ColMach.DataPropertyName = "TransponderID";
            resources.ApplyResources(this.ColMach, "ColMach");
            this.ColMach.Name = "ColMach";
            this.ColMach.ReadOnly = true;
            // 
            // ColComp
            // 
            this.ColComp.DataPropertyName = "TransponderID";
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
            // ColIdNipple
            // 
            resources.ApplyResources(this.ColIdNipple, "ColIdNipple");
            this.ColIdNipple.Name = "ColIdNipple";
            this.ColIdNipple.ReadOnly = true;
            // 
            // LListe
            // 
            resources.ApplyResources(this.LListe, "LListe");
            this.LListe.Name = "LListe";
            // 
            // bEnreg
            // 
            this.bEnreg.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bEnreg, "bEnreg");
            this.bEnreg.Name = "bEnreg";
            this.bEnreg.UseVisualStyleBackColor = false;
            this.bEnreg.Click += new System.EventHandler(this.bEnreg_Click);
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
            // ChangeNippleGroup
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bDesactiveConfig);
            this.Controls.Add(this.bActiverConfig);
            this.Controls.Add(this.bEnreg);
            this.Controls.Add(this.LListe);
            this.Controls.Add(this.dataGridViewNipple);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LTitle);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "ChangeNippleGroup";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.ChangeNippleGroup_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.DataGridView dataGridViewNipple;
        private System.Windows.Forms.Label LListe;
        private System.Windows.Forms.Button bEnreg;
        private System.Windows.Forms.Button bDesactiveConfig;
        private System.Windows.Forms.Button bActiverConfig;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMach;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComp;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNipple;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIdNipple;
    }
}
