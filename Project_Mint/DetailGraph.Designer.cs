namespace Project_Mint
{
    partial class DetailGraph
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
            this.GraphEffOublie = new ZedGraph.ZedGraphControl();
            this.GraphAnomalie = new ZedGraph.ZedGraphControl();
            this.lTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // GraphEffOublie
            // 
            this.GraphEffOublie.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.GraphEffOublie.Location = new System.Drawing.Point(12, 41);
            this.GraphEffOublie.Margin = new System.Windows.Forms.Padding(4);
            this.GraphEffOublie.Name = "GraphEffOublie";
            this.GraphEffOublie.ScrollGrace = 0D;
            this.GraphEffOublie.ScrollMaxX = 0D;
            this.GraphEffOublie.ScrollMaxY = 0D;
            this.GraphEffOublie.ScrollMaxY2 = 0D;
            this.GraphEffOublie.ScrollMinX = 0D;
            this.GraphEffOublie.ScrollMinY = 0D;
            this.GraphEffOublie.ScrollMinY2 = 0D;
            this.GraphEffOublie.Size = new System.Drawing.Size(579, 446);
            this.GraphEffOublie.TabIndex = 4;
            this.GraphEffOublie.Load += new System.EventHandler(this.GraphEffOublie_Load);
            // 
            // GraphAnomalie
            // 
            this.GraphAnomalie.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.GraphAnomalie.Location = new System.Drawing.Point(611, 41);
            this.GraphAnomalie.Margin = new System.Windows.Forms.Padding(4);
            this.GraphAnomalie.Name = "GraphAnomalie";
            this.GraphAnomalie.ScrollGrace = 0D;
            this.GraphAnomalie.ScrollMaxX = 0D;
            this.GraphAnomalie.ScrollMaxY = 0D;
            this.GraphAnomalie.ScrollMaxY2 = 0D;
            this.GraphAnomalie.ScrollMinX = 0D;
            this.GraphAnomalie.ScrollMinY = 0D;
            this.GraphAnomalie.ScrollMinY2 = 0D;
            this.GraphAnomalie.Size = new System.Drawing.Size(573, 448);
            this.GraphAnomalie.TabIndex = 5;
            // 
            // lTitle
            // 
            this.lTitle.AutoSize = true;
            this.lTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTitle.Location = new System.Drawing.Point(12, 9);
            this.lTitle.Name = "lTitle";
            this.lTitle.Size = new System.Drawing.Size(74, 26);
            this.lTitle.TabIndex = 6;
            this.lTitle.Text = Project_Mint.Data.UiTranslation.Text("TITLE", "Título");
            // 
            // DetailGraph
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1197, 675);
            this.Controls.Add(this.lTitle);
            this.Controls.Add(this.GraphAnomalie);
            this.Controls.Add(this.GraphEffOublie);
            this.Name = "DetailGraph";
            this.ShowIcon = false;
            this.Text = Project_Mint.Data.UiTranslation.Text("Details graphique", "Detalhes do gráfico");
            this.Load += new System.EventHandler(this.DetailGraph_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ZedGraph.ZedGraphControl GraphEffOublie;
        private ZedGraph.ZedGraphControl GraphAnomalie;
        private System.Windows.Forms.Label lTitle;
    }
}
