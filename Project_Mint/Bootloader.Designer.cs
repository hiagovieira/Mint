namespace Project_Mint
{
    partial class Bootloader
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bootloader));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.bActiveCalib = new System.Windows.Forms.Button();
            this.bFindDevice = new System.Windows.Forms.Button();
            this.txtInfo = new System.Windows.Forms.TextBox();
            this.lInfo = new System.Windows.Forms.Label();
            this.bOpenFile = new System.Windows.Forms.Button();
            this.bLoadFirmware = new System.Windows.Forms.Button();
            this.bUpdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            // bFindDevice
            // 
            this.bFindDevice.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bFindDevice, "bFindDevice");
            this.bFindDevice.Name = "bFindDevice";
            this.bFindDevice.UseVisualStyleBackColor = false;
            this.bFindDevice.Click += new System.EventHandler(this.bFindDevice_Click);
            // 
            // txtInfo
            // 
            resources.ApplyResources(this.txtInfo, "txtInfo");
            this.txtInfo.Name = "txtInfo";
            // 
            // lInfo
            // 
            resources.ApplyResources(this.lInfo, "lInfo");
            this.lInfo.Name = "lInfo";
            // 
            // bOpenFile
            // 
            this.bOpenFile.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bOpenFile, "bOpenFile");
            this.bOpenFile.Name = "bOpenFile";
            this.bOpenFile.UseVisualStyleBackColor = false;
            this.bOpenFile.Click += new System.EventHandler(this.bOpenFile_Click);
            // 
            // bLoadFirmware
            // 
            this.bLoadFirmware.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bLoadFirmware, "bLoadFirmware");
            this.bLoadFirmware.Name = "bLoadFirmware";
            this.bLoadFirmware.UseVisualStyleBackColor = false;
            this.bLoadFirmware.Click += new System.EventHandler(this.bLoadFirmware_Click);
            // 
            // bUpdate
            // 
            this.bUpdate.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bUpdate, "bUpdate");
            this.bUpdate.Name = "bUpdate";
            this.bUpdate.UseVisualStyleBackColor = false;
            this.bUpdate.Click += new System.EventHandler(this.button1_Click);
            // 
            // Bootloader
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.bUpdate);
            this.Controls.Add(this.bLoadFirmware);
            this.Controls.Add(this.bOpenFile);
            this.Controls.Add(this.lInfo);
            this.Controls.Add(this.txtInfo);
            this.Controls.Add(this.bFindDevice);
            this.Controls.Add(this.bActiveCalib);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lTitle);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Bootloader";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Bootloader_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.Button bActiveCalib;
        private System.Windows.Forms.Button bFindDevice;
        private System.Windows.Forms.TextBox txtInfo;
        private System.Windows.Forms.Label lInfo;
        private System.Windows.Forms.Button bOpenFile;
        private System.Windows.Forms.Button bLoadFirmware;
        private System.Windows.Forms.Button bUpdate;
    }
}