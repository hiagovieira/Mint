namespace Project_Mint
{
    partial class Debug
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
            this.tabControlDebug = new System.Windows.Forms.TabControl();
            this.tabPageExportLang = new System.Windows.Forms.TabPage();
            this.checkBoxBR = new System.Windows.Forms.CheckBox();
            this.checkBoxEN = new System.Windows.Forms.CheckBox();
            this.checkBoxFR = new System.Windows.Forms.CheckBox();
            this.buttonImport = new System.Windows.Forms.Button();
            this.buttonExportXLS = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonSelectAll = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxResx = new System.Windows.Forms.ListBox();
            this.tabControlDebug.SuspendLayout();
            this.tabPageExportLang.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlDebug
            // 
            this.tabControlDebug.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlDebug.Controls.Add(this.tabPageExportLang);
            this.tabControlDebug.Location = new System.Drawing.Point(12, 12);
            this.tabControlDebug.Name = "tabControlDebug";
            this.tabControlDebug.SelectedIndex = 0;
            this.tabControlDebug.Size = new System.Drawing.Size(822, 558);
            this.tabControlDebug.TabIndex = 0;
            // 
            // tabPageExportLang
            // 
            this.tabPageExportLang.Controls.Add(this.checkBoxBR);
            this.tabPageExportLang.Controls.Add(this.checkBoxEN);
            this.tabPageExportLang.Controls.Add(this.checkBoxFR);
            this.tabPageExportLang.Controls.Add(this.buttonImport);
            this.tabPageExportLang.Controls.Add(this.buttonExportXLS);
            this.tabPageExportLang.Controls.Add(this.label2);
            this.tabPageExportLang.Controls.Add(this.buttonSelectAll);
            this.tabPageExportLang.Controls.Add(this.buttonRefresh);
            this.tabPageExportLang.Controls.Add(this.label1);
            this.tabPageExportLang.Controls.Add(this.listBoxResx);
            this.tabPageExportLang.Location = new System.Drawing.Point(4, 22);
            this.tabPageExportLang.Name = "tabPageExportLang";
            this.tabPageExportLang.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageExportLang.Size = new System.Drawing.Size(814, 532);
            this.tabPageExportLang.TabIndex = 0;
            this.tabPageExportLang.Text = Project_Mint.Data.UiTranslation.Text("Langues", "Idiomas");
            this.tabPageExportLang.UseVisualStyleBackColor = true;
            // 
            // checkBoxBR
            // 
            this.checkBoxBR.AutoSize = true;
            this.checkBoxBR.Location = new System.Drawing.Point(146, 8);
            this.checkBoxBR.Name = "checkBoxBR";
            this.checkBoxBR.Size = new System.Drawing.Size(35, 17);
            this.checkBoxBR.TabIndex = 10;
            this.checkBoxBR.Text = "br";
            this.checkBoxBR.UseVisualStyleBackColor = true;
            // 
            // checkBoxEN
            // 
            this.checkBoxEN.AutoSize = true;
            this.checkBoxEN.Location = new System.Drawing.Point(102, 8);
            this.checkBoxEN.Name = "checkBoxEN";
            this.checkBoxEN.Size = new System.Drawing.Size(38, 17);
            this.checkBoxEN.TabIndex = 9;
            this.checkBoxEN.Text = "en";
            this.checkBoxEN.UseVisualStyleBackColor = true;
            // 
            // checkBoxFR
            // 
            this.checkBoxFR.AutoSize = true;
            this.checkBoxFR.Checked = true;
            this.checkBoxFR.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxFR.Enabled = false;
            this.checkBoxFR.Location = new System.Drawing.Point(64, 8);
            this.checkBoxFR.Name = "checkBoxFR";
            this.checkBoxFR.Size = new System.Drawing.Size(32, 17);
            this.checkBoxFR.TabIndex = 8;
            this.checkBoxFR.Text = "fr";
            this.checkBoxFR.UseVisualStyleBackColor = true;
            // 
            // buttonImport
            // 
            this.buttonImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonImport.Location = new System.Drawing.Point(253, 445);
            this.buttonImport.Name = "buttonImport";
            this.buttonImport.Size = new System.Drawing.Size(96, 23);
            this.buttonImport.TabIndex = 7;
            this.buttonImport.Text = Project_Mint.Data.UiTranslation.Text("Import XLS", "Importar XLS");
            this.buttonImport.UseVisualStyleBackColor = true;
            this.buttonImport.Click += new System.EventHandler(this.buttonImport_Click);
            // 
            // buttonExportXLS
            // 
            this.buttonExportXLS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonExportXLS.Location = new System.Drawing.Point(9, 445);
            this.buttonExportXLS.Name = "buttonExportXLS";
            this.buttonExportXLS.Size = new System.Drawing.Size(96, 23);
            this.buttonExportXLS.TabIndex = 6;
            this.buttonExportXLS.Text = Project_Mint.Data.UiTranslation.Text("Export XLS", "Exportar XLS");
            this.buttonExportXLS.UseVisualStyleBackColor = true;
            this.buttonExportXLS.Click += new System.EventHandler(this.buttonExportXLS_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 493);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(441, 26);
            this.label2.TabIndex = 5;
            this.label2.Text = Project_Mint.Data.UiTranslation.Text("L\'export des langues ne fonctionnent que si Licorne V1 est exécuté à partir de Vi" +
                "sual Studio.\r\nLes fichiers RESX du projet doivent être accessible.", "A exportação de idiomas funciona quando o Licorne V1 é executado pelo Visual Studio.\r\nOs arquivos RESX do projeto devem estar acessíveis.");
            // 
            // buttonSelectAll
            // 
            this.buttonSelectAll.Location = new System.Drawing.Point(266, 4);
            this.buttonSelectAll.Name = "buttonSelectAll";
            this.buttonSelectAll.Size = new System.Drawing.Size(83, 23);
            this.buttonSelectAll.TabIndex = 4;
            this.buttonSelectAll.Text = Project_Mint.Data.UiTranslation.Text("(Dè)Selectionner tout", "Marcar/desmarcar tudo");
            this.buttonSelectAll.UseVisualStyleBackColor = true;
            this.buttonSelectAll.Click += new System.EventHandler(this.buttonSelectAll_Click);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Location = new System.Drawing.Point(202, 4);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(58, 23);
            this.buttonRefresh.TabIndex = 3;
            this.buttonRefresh.Text = Project_Mint.Data.UiTranslation.Text("MAJ", "Atualizar");
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = Project_Mint.Data.UiTranslation.Text("Langue : ", "Idioma: ");
            // 
            // listBoxResx
            // 
            this.listBoxResx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.listBoxResx.FormattingEnabled = true;
            this.listBoxResx.Location = new System.Drawing.Point(6, 32);
            this.listBoxResx.Name = "listBoxResx";
            this.listBoxResx.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBoxResx.Size = new System.Drawing.Size(343, 407);
            this.listBoxResx.TabIndex = 0;
            // 
            // Debug
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(846, 582);
            this.Controls.Add(this.tabControlDebug);
            this.Name = "Debug";
            this.ShowIcon = false;
            this.Text = Project_Mint.Data.UiTranslation.Text("Debug", "Depuração");
            this.tabControlDebug.ResumeLayout(false);
            this.tabPageExportLang.ResumeLayout(false);
            this.tabPageExportLang.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlDebug;
        private System.Windows.Forms.TabPage tabPageExportLang;
        private System.Windows.Forms.ListBox listBoxResx;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonSelectAll;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonExportXLS;
        private System.Windows.Forms.Button buttonImport;
        private System.Windows.Forms.CheckBox checkBoxBR;
        private System.Windows.Forms.CheckBox checkBoxEN;
        private System.Windows.Forms.CheckBox checkBoxFR;
    }
}
