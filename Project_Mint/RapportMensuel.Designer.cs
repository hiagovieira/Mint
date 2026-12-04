namespace Project_Mint
{
    partial class RapportMensuel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RapportMensuel));
            this.LMarche = new System.Windows.Forms.Label();
            this.LStop = new System.Windows.Forms.Label();
            this.GraphArretBar = new ZedGraph.ZedGraphControl();
            this.cbbAnnee = new System.Windows.Forms.ComboBox();
            this.GraphMarcheBar = new ZedGraph.ZedGraphControl();
            this.GraphMarcheCam = new ZedGraph.ZedGraphControl();
            this.GraphArretCam = new ZedGraph.ZedGraphControl();
            this.LAnnee = new System.Windows.Forms.Label();
            this.BImprimer = new System.Windows.Forms.Button();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.tRANSPONDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tRANSPONDERSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // LMarche
            // 
            resources.ApplyResources(this.LMarche, "LMarche");
            this.LMarche.Name = "LMarche";
            // 
            // LStop
            // 
            resources.ApplyResources(this.LStop, "LStop");
            this.LStop.Name = "LStop";
            // 
            // GraphArretBar
            // 
            resources.ApplyResources(this.GraphArretBar, "GraphArretBar");
            this.GraphArretBar.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.GraphArretBar.Name = "GraphArretBar";
            this.GraphArretBar.ScrollGrace = 0D;
            this.GraphArretBar.ScrollMaxX = 0D;
            this.GraphArretBar.ScrollMaxY = 0D;
            this.GraphArretBar.ScrollMaxY2 = 0D;
            this.GraphArretBar.ScrollMinX = 0D;
            this.GraphArretBar.ScrollMinY = 0D;
            this.GraphArretBar.ScrollMinY2 = 0D;
            // 
            // cbbAnnee
            // 
            this.cbbAnnee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAnnee.FormattingEnabled = true;
            resources.ApplyResources(this.cbbAnnee, "cbbAnnee");
            this.cbbAnnee.Name = "cbbAnnee";
            this.cbbAnnee.SelectedIndexChanged += new System.EventHandler(this.cbbAnnee_SelectedIndexChanged);
            // 
            // GraphMarcheBar
            // 
            resources.ApplyResources(this.GraphMarcheBar, "GraphMarcheBar");
            this.GraphMarcheBar.Name = "GraphMarcheBar";
            this.GraphMarcheBar.ScrollGrace = 0D;
            this.GraphMarcheBar.ScrollMaxX = 0D;
            this.GraphMarcheBar.ScrollMaxY = 0D;
            this.GraphMarcheBar.ScrollMaxY2 = 0D;
            this.GraphMarcheBar.ScrollMinX = 0D;
            this.GraphMarcheBar.ScrollMinY = 0D;
            this.GraphMarcheBar.ScrollMinY2 = 0D;
            // 
            // GraphMarcheCam
            // 
            resources.ApplyResources(this.GraphMarcheCam, "GraphMarcheCam");
            this.GraphMarcheCam.Name = "GraphMarcheCam";
            this.GraphMarcheCam.ScrollGrace = 0D;
            this.GraphMarcheCam.ScrollMaxX = 0D;
            this.GraphMarcheCam.ScrollMaxY = 0D;
            this.GraphMarcheCam.ScrollMaxY2 = 0D;
            this.GraphMarcheCam.ScrollMinX = 0D;
            this.GraphMarcheCam.ScrollMinY = 0D;
            this.GraphMarcheCam.ScrollMinY2 = 0D;
            // 
            // GraphArretCam
            // 
            resources.ApplyResources(this.GraphArretCam, "GraphArretCam");
            this.GraphArretCam.Name = "GraphArretCam";
            this.GraphArretCam.ScrollGrace = 0D;
            this.GraphArretCam.ScrollMaxX = 0D;
            this.GraphArretCam.ScrollMaxY = 0D;
            this.GraphArretCam.ScrollMaxY2 = 0D;
            this.GraphArretCam.ScrollMinX = 0D;
            this.GraphArretCam.ScrollMinY = 0D;
            this.GraphArretCam.ScrollMinY2 = 0D;
            // 
            // LAnnee
            // 
            resources.ApplyResources(this.LAnnee, "LAnnee");
            this.LAnnee.Name = "LAnnee";
            // 
            // BImprimer
            // 
            this.BImprimer.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BImprimer, "BImprimer");
            this.BImprimer.Name = "BImprimer";
            this.BImprimer.UseVisualStyleBackColor = false;
            this.BImprimer.Click += new System.EventHandler(this.BImprimer_Click);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tRANSPONDERSBindingSource
            // 
            this.tRANSPONDERSBindingSource.DataMember = "TRANSPONDERS";
            this.tRANSPONDERSBindingSource.DataSource = this.mINTDataSet;
            // 
            // tRANSPONDERSTableAdapter
            // 
            this.tRANSPONDERSTableAdapter.ClearBeforeFill = true;
            // 
            // RapportMensuel
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.BImprimer);
            this.Controls.Add(this.LAnnee);
            this.Controls.Add(this.GraphArretCam);
            this.Controls.Add(this.GraphMarcheCam);
            this.Controls.Add(this.GraphMarcheBar);
            this.Controls.Add(this.cbbAnnee);
            this.Controls.Add(this.GraphArretBar);
            this.Controls.Add(this.LStop);
            this.Controls.Add(this.LMarche);
            this.Name = "RapportMensuel";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RapportMensuel_FormClosing);
            this.Load += new System.EventHandler(this.RapportMensuel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LMarche;
        private System.Windows.Forms.Label LStop;
        private ZedGraph.ZedGraphControl GraphArretBar;
        private System.Windows.Forms.ComboBox cbbAnnee;
        private ZedGraph.ZedGraphControl GraphMarcheBar;
        private ZedGraph.ZedGraphControl GraphMarcheCam;
        private ZedGraph.ZedGraphControl GraphArretCam;
        private System.Windows.Forms.Label LAnnee;
        private System.Windows.Forms.Button BImprimer;
        private System.Windows.Forms.PrintDialog printDialog1;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource tRANSPONDERSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter tRANSPONDERSTableAdapter;
    }
}
