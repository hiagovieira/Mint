namespace Project_Mint
{
    partial class RapportNipple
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RapportNipple));
            this.ListMach = new System.Windows.Forms.ListBox();
            this.mACHINERYBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.ListComp = new System.Windows.Forms.ListBox();
            this.cOMPONENTSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ListNipple = new System.Windows.Forms.ListBox();
            this.tRANSPONDERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePickerAu = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerDu = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.mACHINERYTableAdapter = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            this.cOMPONENTSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            this.tRANSPONDERSTableAdapter = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridViewNipple = new System.Windows.Forms.DataGridView();
            this.ColNippleID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDateLub = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQtyInjected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPressMeasured = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LTitle = new System.Windows.Forms.Label();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.txtNbrTot = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.bRefreshList = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cOMPONENTSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ListMach
            // 
            this.ListMach.DataSource = this.mACHINERYBindingSource;
            this.ListMach.DisplayMember = "MachineName";
            this.ListMach.FormattingEnabled = true;
            this.ListMach.ItemHeight = 17;
            this.ListMach.Location = new System.Drawing.Point(73, 46);
            this.ListMach.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListMach.Name = "ListMach";
            this.ListMach.Size = new System.Drawing.Size(159, 89);
            this.ListMach.TabIndex = 0;
            this.ListMach.ValueMember = "MachineID";
            this.ListMach.SelectedIndexChanged += new System.EventHandler(this.ListMach_SelectedIndexChanged);
            // 
            // mACHINERYBindingSource
            // 
            this.mACHINERYBindingSource.DataMember = "MACHINERY";
            this.mACHINERYBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ListComp
            // 
            this.ListComp.DataSource = this.cOMPONENTSBindingSource;
            this.ListComp.DisplayMember = "ComponentName";
            this.ListComp.FormattingEnabled = true;
            this.ListComp.ItemHeight = 17;
            this.ListComp.Location = new System.Drawing.Point(359, 46);
            this.ListComp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListComp.Name = "ListComp";
            this.ListComp.Size = new System.Drawing.Size(159, 89);
            this.ListComp.TabIndex = 1;
            this.ListComp.ValueMember = "ComponentID";
            this.ListComp.SelectedIndexChanged += new System.EventHandler(this.ListComp_SelectedIndexChanged);
            // 
            // cOMPONENTSBindingSource
            // 
            this.cOMPONENTSBindingSource.DataMember = "COMPONENTS";
            this.cOMPONENTSBindingSource.DataSource = this.mINTDataSet;
            // 
            // ListNipple
            // 
            this.ListNipple.DataSource = this.tRANSPONDERSBindingSource;
            this.ListNipple.DisplayMember = "TransponderName";
            this.ListNipple.FormattingEnabled = true;
            this.ListNipple.ItemHeight = 17;
            this.ListNipple.Location = new System.Drawing.Point(635, 46);
            this.ListNipple.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListNipple.Name = "ListNipple";
            this.ListNipple.Size = new System.Drawing.Size(159, 89);
            this.ListNipple.TabIndex = 2;
            this.ListNipple.ValueMember = "TransponderID";
            this.ListNipple.SelectedIndexChanged += new System.EventHandler(this.ListNipple_SelectedIndexChanged);
            // 
            // tRANSPONDERSBindingSource
            // 
            this.tRANSPONDERSBindingSource.DataMember = "TRANSPONDERS";
            this.tRANSPONDERSBindingSource.DataSource = this.mINTDataSet;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.dateTimePickerAu);
            this.groupBox1.Controls.Add(this.dateTimePickerDu);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.ListMach);
            this.groupBox1.Controls.Add(this.ListNipple);
            this.groupBox1.Controls.Add(this.ListComp);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(16, 137);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(1209, 198);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = Project_Mint.Data.UiTranslation.Text("Critères de recherche", "Critérios de pesquisa");
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(831, 118);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 17);
            this.label7.TabIndex = 9;
            this.label7.Text = Project_Mint.Data.UiTranslation.Text(" Au:", " Até:");
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(831, 76);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 17);
            this.label6.TabIndex = 8;
            this.label6.Text = Project_Mint.Data.UiTranslation.Text(" Du:", " De:");
            // 
            // dateTimePickerAu
            // 
            this.dateTimePickerAu.Location = new System.Drawing.Point(875, 111);
            this.dateTimePickerAu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePickerAu.Name = "dateTimePickerAu";
            this.dateTimePickerAu.Size = new System.Drawing.Size(320, 23);
            this.dateTimePickerAu.TabIndex = 7;
            // 
            // dateTimePickerDu
            // 
            this.dateTimePickerDu.Location = new System.Drawing.Point(875, 69);
            this.dateTimePickerDu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePickerDu.Name = "dateTimePickerDu";
            this.dateTimePickerDu.Size = new System.Drawing.Size(320, 23);
            this.dateTimePickerDu.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(573, 26);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(166, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = Project_Mint.Data.UiTranslation.Text("Composant/graisseur:", "Componente/ponto de lubrificação:");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(281, 26);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = Project_Mint.Data.UiTranslation.Text("Machine/equipement:", "Máquina/equipamento:");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = Project_Mint.Data.UiTranslation.Text("Ligne/section:", "Linha/seção:");
            // 
            // mACHINERYTableAdapter
            // 
            this.mACHINERYTableAdapter.ClearBeforeFill = true;
            // 
            // cOMPONENTSTableAdapter
            // 
            this.cOMPONENTSTableAdapter.ClearBeforeFill = true;
            // 
            // tRANSPONDERSTableAdapter
            // 
            this.tRANSPONDERSTableAdapter.ClearBeforeFill = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 393);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(495, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = Project_Mint.Data.UiTranslation.Text("Liste des derniers graissages du composant/graisseur sélectionné:", "Últimas lubrificações do componente/ponto selecionado:");
            // 
            // dataGridViewNipple
            // 
            this.dataGridViewNipple.AllowUserToAddRows = false;
            this.dataGridViewNipple.AllowUserToDeleteRows = false;
            this.dataGridViewNipple.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridViewNipple.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNipple.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColNippleID,
            this.ColDateLub,
            this.ColQtyInjected,
            this.ColPressMeasured});
            this.dataGridViewNipple.Location = new System.Drawing.Point(16, 416);
            this.dataGridViewNipple.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridViewNipple.Name = "dataGridViewNipple";
            this.dataGridViewNipple.ReadOnly = true;
            this.dataGridViewNipple.Size = new System.Drawing.Size(717, 282);
            this.dataGridViewNipple.TabIndex = 5;
            // 
            // ColNippleID
            // 
            this.ColNippleID.HeaderText = Project_Mint.Data.UiTranslation.Text("Identifiant composant/graisseur", "Identificador do componente/ponto de lubrificação");
            this.ColNippleID.Name = "ColNippleID";
            this.ColNippleID.ReadOnly = true;
            this.ColNippleID.Width = 120;
            // 
            // ColDateLub
            // 
            this.ColDateLub.HeaderText = Project_Mint.Data.UiTranslation.Text("Date de lubrifrication", "Data de lubrificação");
            this.ColDateLub.Name = "ColDateLub";
            this.ColDateLub.ReadOnly = true;
            this.ColDateLub.Width = 130;
            // 
            // ColQtyInjected
            // 
            this.ColQtyInjected.HeaderText = Project_Mint.Data.UiTranslation.Text("Quantité injectée", "Quantidade injetada");
            this.ColQtyInjected.Name = "ColQtyInjected";
            this.ColQtyInjected.ReadOnly = true;
            this.ColQtyInjected.Width = 120;
            // 
            // ColPressMeasured
            // 
            this.ColPressMeasured.HeaderText = Project_Mint.Data.UiTranslation.Text("Pression mesurée", "Pressão medida");
            this.ColPressMeasured.Name = "ColPressMeasured";
            this.ColPressMeasured.ReadOnly = true;
            this.ColPressMeasured.Width = 120;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(16, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(87, 84);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // LTitle
            // 
            this.LTitle.AutoSize = true;
            this.LTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.LTitle.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.LTitle.Location = new System.Drawing.Point(111, 39);
            this.LTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LTitle.Name = "LTitle";
            this.LTitle.Size = new System.Drawing.Size(312, 31);
            this.LTitle.TabIndex = 6;
            this.LTitle.Text = Project_Mint.Data.UiTranslation.Text("DETAILS GRAISSAGE", "DETALHES DA LUBRIFICAÇÃO");
            // 
            // lineShape1
            // 
            this.lineShape1.Name = "lineShape1";
            this.lineShape1.X1 = 77;
            this.lineShape1.X2 = 549;
            this.lineShape1.Y1 = 73;
            this.lineShape1.Y2 = 73;
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.Size = new System.Drawing.Size(1241, 831);
            this.shapeContainer1.TabIndex = 8;
            this.shapeContainer1.TabStop = false;
            // 
            // txtNbrTot
            // 
            this.txtNbrTot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNbrTot.Location = new System.Drawing.Point(212, 718);
            this.txtNbrTot.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNbrTot.Name = "txtNbrTot";
            this.txtNbrTot.Size = new System.Drawing.Size(53, 22);
            this.txtNbrTot.TabIndex = 9;
            this.txtNbrTot.Text = "100";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(17, 721);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(176, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = Project_Mint.Data.UiTranslation.Text("Nombre max à afficher:", "Número máximo a exibir:");
            // 
            // bRefreshList
            // 
            this.bRefreshList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bRefreshList.Image = ((System.Drawing.Image)(resources.GetObject("bRefreshList.Image")));
            this.bRefreshList.Location = new System.Drawing.Point(287, 706);
            this.bRefreshList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bRefreshList.Name = "bRefreshList";
            this.bRefreshList.Size = new System.Drawing.Size(52, 44);
            this.bRefreshList.TabIndex = 11;
            this.bRefreshList.UseVisualStyleBackColor = true;
            this.bRefreshList.Click += new System.EventHandler(this.bRefreshList_Click);
            // 
            // RapportNipple
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1241, 831);
            this.Controls.Add(this.bRefreshList);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtNbrTot);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LTitle);
            this.Controls.Add(this.dataGridViewNipple);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.shapeContainer1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "RapportNipple";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = Project_Mint.Data.UiTranslation.Text("RapportNipple", "Relatório de pontos de lubrificação");
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RapportNipple_FormClosing);
            this.Load += new System.EventHandler(this.RapportNipple_Load);
            ((System.ComponentModel.ISupportInitialize)(this.mACHINERYBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cOMPONENTSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRANSPONDERSBindingSource)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNipple)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox ListMach;
        private System.Windows.Forms.ListBox ListComp;
        private System.Windows.Forms.ListBox ListNipple;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource mACHINERYBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter mACHINERYTableAdapter;
        private System.Windows.Forms.BindingSource cOMPONENTSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter cOMPONENTSTableAdapter;
        private System.Windows.Forms.BindingSource tRANSPONDERSBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter tRANSPONDERSTableAdapter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridViewNipple;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LTitle;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private System.Windows.Forms.TextBox txtNbrTot;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button bRefreshList;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dateTimePickerAu;
        private System.Windows.Forms.DateTimePicker dateTimePickerDu;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNippleID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDateLub;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQtyInjected;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPressMeasured;
    }
}
