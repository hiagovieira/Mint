namespace Project_Mint
{
    partial class Calibration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calibration));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.bActiveCalib = new System.Windows.Forms.Button();
            this.bLoadData = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.LUnitPressRef = new System.Windows.Forms.Label();
            this.txtPressRef = new System.Windows.Forms.TextBox();
            this.LPressRef = new System.Windows.Forms.Label();
            this.txtPressRefADC = new System.Windows.Forms.TextBox();
            this.LADCRef = new System.Windows.Forms.Label();
            this.txtPressNullADC = new System.Windows.Forms.TextBox();
            this.LADCnulle = new System.Windows.Forms.Label();
            this.txtVolum = new System.Windows.Forms.TextBox();
            this.LVol = new System.Windows.Forms.Label();
            this.lUnitVol = new System.Windows.Forms.Label();
            this.bSaveData = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // lTitle
            // 
            resources.ApplyResources(this.lTitle, "lTitle");
            this.lTitle.Name = "lTitle";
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
            // bActiveCalib
            // 
            this.bActiveCalib.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bActiveCalib, "bActiveCalib");
            this.bActiveCalib.Name = "bActiveCalib";
            this.bActiveCalib.UseVisualStyleBackColor = false;
            this.bActiveCalib.Click += new System.EventHandler(this.bActiveCalib_Click);
            // 
            // bLoadData
            // 
            this.bLoadData.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bLoadData, "bLoadData");
            this.bLoadData.Name = "bLoadData";
            this.bLoadData.UseVisualStyleBackColor = false;
            this.bLoadData.Click += new System.EventHandler(this.bLoadData_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.LUnitPressRef);
            this.groupBox1.Controls.Add(this.txtPressRef);
            this.groupBox1.Controls.Add(this.LPressRef);
            this.groupBox1.Controls.Add(this.txtPressRefADC);
            this.groupBox1.Controls.Add(this.LADCRef);
            this.groupBox1.Controls.Add(this.txtPressNullADC);
            this.groupBox1.Controls.Add(this.LADCnulle);
            this.groupBox1.Controls.Add(this.txtVolum);
            this.groupBox1.Controls.Add(this.LVol);
            this.groupBox1.Controls.Add(this.lUnitVol);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // LUnitPressRef
            // 
            resources.ApplyResources(this.LUnitPressRef, "LUnitPressRef");
            this.LUnitPressRef.Name = "LUnitPressRef";
            // 
            // txtPressRef
            // 
            resources.ApplyResources(this.txtPressRef, "txtPressRef");
            this.txtPressRef.Name = "txtPressRef";
            // 
            // LPressRef
            // 
            resources.ApplyResources(this.LPressRef, "LPressRef");
            this.LPressRef.Name = "LPressRef";
            // 
            // txtPressRefADC
            // 
            resources.ApplyResources(this.txtPressRefADC, "txtPressRefADC");
            this.txtPressRefADC.Name = "txtPressRefADC";
            // 
            // LADCRef
            // 
            resources.ApplyResources(this.LADCRef, "LADCRef");
            this.LADCRef.Name = "LADCRef";
            // 
            // txtPressNullADC
            // 
            resources.ApplyResources(this.txtPressNullADC, "txtPressNullADC");
            this.txtPressNullADC.Name = "txtPressNullADC";
            // 
            // LADCnulle
            // 
            resources.ApplyResources(this.LADCnulle, "LADCnulle");
            this.LADCnulle.Name = "LADCnulle";
            // 
            // txtVolum
            // 
            resources.ApplyResources(this.txtVolum, "txtVolum");
            this.txtVolum.Name = "txtVolum";
            // 
            // LVol
            // 
            resources.ApplyResources(this.LVol, "LVol");
            this.LVol.Name = "LVol";
            // 
            // lUnitVol
            // 
            resources.ApplyResources(this.lUnitVol, "lUnitVol");
            this.lUnitVol.Name = "lUnitVol";
            // 
            // bSaveData
            // 
            this.bSaveData.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bSaveData, "bSaveData");
            this.bSaveData.Name = "bSaveData";
            this.bSaveData.UseVisualStyleBackColor = false;
            this.bSaveData.Click += new System.EventHandler(this.bSaveData_Click);
            // 
            // Calibration
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bSaveData);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.bLoadData);
            this.Controls.Add(this.bActiveCalib);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lTitle);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Calibration";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Calibration_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.Button bActiveCalib;
        private System.Windows.Forms.Button bLoadData;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPressRefADC;
        private System.Windows.Forms.Label LADCRef;
        private System.Windows.Forms.TextBox txtPressNullADC;
        private System.Windows.Forms.Label LADCnulle;
        private System.Windows.Forms.TextBox txtVolum;
        private System.Windows.Forms.Label LVol;
        private System.Windows.Forms.Label lUnitVol;
        private System.Windows.Forms.Label LUnitPressRef;
        private System.Windows.Forms.TextBox txtPressRef;
        private System.Windows.Forms.Label LPressRef;
        private System.Windows.Forms.Button bSaveData;
    }
}