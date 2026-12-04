namespace Project_Mint
{
    partial class Search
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Search));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LSearch = new System.Windows.Forms.Label();
            this.bSearch = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.cbbSearch = new System.Windows.Forms.ComboBox();
            this.hISTORYSEARCHBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.hISTORY_SEARCHTableAdapter = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYSEARCHBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // LSearch
            // 
            resources.ApplyResources(this.LSearch, "LSearch");
            this.LSearch.Name = "LSearch";
            // 
            // bSearch
            // 
            this.bSearch.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bSearch, "bSearch");
            this.bSearch.Name = "bSearch";
            this.bSearch.UseVisualStyleBackColor = false;
            this.bSearch.Click += new System.EventHandler(this.bSearch_Click);
            // 
            // bCancel
            // 
            this.bCancel.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.bCancel, "bCancel");
            this.bCancel.Name = "bCancel";
            this.bCancel.UseVisualStyleBackColor = false;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // cbbSearch
            // 
            this.cbbSearch.DataSource = this.hISTORYSEARCHBindingSource;
            this.cbbSearch.DisplayMember = "SearchText";
            this.cbbSearch.FormattingEnabled = true;
            resources.ApplyResources(this.cbbSearch, "cbbSearch");
            this.cbbSearch.Name = "cbbSearch";
            this.cbbSearch.ValueMember = "IdHist";
            // 
            // hISTORYSEARCHBindingSource
            // 
            this.hISTORYSEARCHBindingSource.DataMember = "HISTORY_SEARCH";
            this.hISTORYSEARCHBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hISTORY_SEARCHTableAdapter
            // 
            this.hISTORY_SEARCHTableAdapter.ClearBeforeFill = true;
            // 
            // Search
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.cbbSearch);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bSearch);
            this.Controls.Add(this.LSearch);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Search";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Search_FormClosing);
            this.Load += new System.EventHandler(this.Search_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hISTORYSEARCHBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LSearch;
        private System.Windows.Forms.Button bSearch;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.ComboBox cbbSearch;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource hISTORYSEARCHBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter hISTORY_SEARCHTableAdapter;
    }
}
