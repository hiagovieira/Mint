namespace Project_Mint
{
    partial class Statistic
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Statistic));
            this.GraphGroupe = new ZedGraph.ZedGraphControl();
            this.LListe = new System.Windows.Forms.Label();
            this.rectangleShape1 = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.LMachOK = new System.Windows.Forms.Label();
            this.LError = new System.Windows.Forms.Label();
            this.rectangleShape2 = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.grbLegend = new System.Windows.Forms.GroupBox();
            this.shapeContainer2 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.ListErreurSite = new System.Windows.Forms.ListBox();
            this.LTitleError = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.grbLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // GraphGroupe
            // 
            resources.ApplyResources(this.GraphGroupe, "GraphGroupe");
            this.GraphGroupe.BackColor = System.Drawing.Color.White;
            this.GraphGroupe.EditButtons = System.Windows.Forms.MouseButtons.None;
            this.GraphGroupe.ForeColor = System.Drawing.Color.White;
            this.GraphGroupe.IsEnableHPan = false;
            this.GraphGroupe.IsEnableHZoom = false;
            this.GraphGroupe.IsEnableVPan = false;
            this.GraphGroupe.IsEnableVZoom = false;
            this.GraphGroupe.IsEnableWheelZoom = false;
            this.GraphGroupe.IsShowContextMenu = false;
            this.GraphGroupe.IsShowCopyMessage = false;
            this.GraphGroupe.LinkButtons = System.Windows.Forms.MouseButtons.None;
            this.GraphGroupe.Name = "GraphGroupe";
            this.GraphGroupe.PanButtons = System.Windows.Forms.MouseButtons.None;
            this.GraphGroupe.PanButtons2 = System.Windows.Forms.MouseButtons.None;
            this.GraphGroupe.ScrollGrace = 0D;
            this.GraphGroupe.ScrollMaxX = 0D;
            this.GraphGroupe.ScrollMaxY = 0D;
            this.GraphGroupe.ScrollMaxY2 = 0D;
            this.GraphGroupe.ScrollMinX = 0D;
            this.GraphGroupe.ScrollMinY = 0D;
            this.GraphGroupe.ScrollMinY2 = 0D;
            this.GraphGroupe.SelectButtons = System.Windows.Forms.MouseButtons.None;
            this.GraphGroupe.ZoomButtons = System.Windows.Forms.MouseButtons.None;
            this.GraphGroupe.MouseClick += new System.Windows.Forms.MouseEventHandler(this.GraphGroupe_MouseClick);
            // 
            // LListe
            // 
            resources.ApplyResources(this.LListe, "LListe");
            this.LListe.Name = "LListe";
            // 
            // rectangleShape1
            // 
            this.rectangleShape1.BackColor = System.Drawing.Color.Green;
            resources.ApplyResources(this.rectangleShape1, "rectangleShape1");
            this.rectangleShape1.Name = "rectangleShape1";
            // 
            // LMachOK
            // 
            resources.ApplyResources(this.LMachOK, "LMachOK");
            this.LMachOK.Name = "LMachOK";
            // 
            // LError
            // 
            resources.ApplyResources(this.LError, "LError");
            this.LError.Name = "LError";
            // 
            // rectangleShape2
            // 
            this.rectangleShape2.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.rectangleShape2, "rectangleShape2");
            this.rectangleShape2.Name = "rectangleShape2";
            // 
            // grbLegend
            // 
            resources.ApplyResources(this.grbLegend, "grbLegend");
            this.grbLegend.Controls.Add(this.LError);
            this.grbLegend.Controls.Add(this.LMachOK);
            this.grbLegend.Controls.Add(this.shapeContainer2);
            this.grbLegend.ForeColor = System.Drawing.Color.Black;
            this.grbLegend.Name = "grbLegend";
            this.grbLegend.TabStop = false;
            // 
            // shapeContainer2
            // 
            resources.ApplyResources(this.shapeContainer2, "shapeContainer2");
            this.shapeContainer2.Name = "shapeContainer2";
            this.shapeContainer2.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.rectangleShape2,
            this.rectangleShape1});
            this.shapeContainer2.TabStop = false;
            // 
            // ListErreurSite
            // 
            resources.ApplyResources(this.ListErreurSite, "ListErreurSite");
            this.ListErreurSite.ForeColor = System.Drawing.Color.Red;
            this.ListErreurSite.FormattingEnabled = true;
            this.ListErreurSite.Name = "ListErreurSite";
            this.ListErreurSite.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ListErreurSite_MouseDoubleClick);
            // 
            // LTitleError
            // 
            resources.ApplyResources(this.LTitleError, "LTitleError");
            this.LTitleError.Name = "LTitleError";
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
            // Statistic
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LTitle);
            this.Controls.Add(this.LTitleError);
            this.Controls.Add(this.ListErreurSite);
            this.Controls.Add(this.grbLegend);
            this.Controls.Add(this.LListe);
            this.Controls.Add(this.GraphGroupe);
            this.Controls.Add(this.shapeContainer1);
            this.Name = "Statistic";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Statistic_FormClosing);
            this.Load += new System.EventHandler(this.Statistic_Load);
            this.Enter += new System.EventHandler(this.Statistic_Enter);
            this.grbLegend.ResumeLayout(false);
            this.grbLegend.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ZedGraph.ZedGraphControl GraphGroupe;
        private System.Windows.Forms.Label LListe;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShape2;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape rectangleShape1;
        private System.Windows.Forms.Label LMachOK;
        private System.Windows.Forms.Label LError;
        private System.Windows.Forms.GroupBox grbLegend;
        private System.Windows.Forms.ListBox ListErreurSite;
        private System.Windows.Forms.Label LTitleError;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer2;
    }
}
