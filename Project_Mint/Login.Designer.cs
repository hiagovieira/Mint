namespace Project_Mint
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.LLangues = new System.Windows.Forms.Label();
            this.LLogin = new System.Windows.Forms.Label();
            this.LPassword = new System.Windows.Forms.Label();
            this.BOk = new System.Windows.Forms.Button();
            this.BAnnuler = new System.Windows.Forms.Button();
            this.CbbLangues = new System.Windows.Forms.ComboBox();
            this.lANGUAGESBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mINTDataSet = new Project_Mint.MINTDataSet();
            this.lANGUESBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.TxtLogin = new System.Windows.Forms.TextBox();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lANGUESTableAdapter = new Project_Mint.MINTDataSetTableAdapters.LANGUAGESTableAdapter();
            this.LVersion = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.lANGUAGESBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lANGUESBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // LLangues
            // 
            resources.ApplyResources(this.LLangues, "LLangues");
            this.LLangues.Name = "LLangues";
            // 
            // LLogin
            // 
            resources.ApplyResources(this.LLogin, "LLogin");
            this.LLogin.Name = "LLogin";
            // 
            // LPassword
            // 
            resources.ApplyResources(this.LPassword, "LPassword");
            this.LPassword.Name = "LPassword";
            // 
            // BOk
            // 
            this.BOk.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BOk, "BOk");
            this.BOk.Name = "BOk";
            this.BOk.UseVisualStyleBackColor = false;
            this.BOk.Click += new System.EventHandler(this.BOk_Click);
            // 
            // BAnnuler
            // 
            this.BAnnuler.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.BAnnuler, "BAnnuler");
            this.BAnnuler.Name = "BAnnuler";
            this.BAnnuler.UseVisualStyleBackColor = false;
            this.BAnnuler.Click += new System.EventHandler(this.BAnnuler_Click);
            // 
            // CbbLangues
            // 
            this.CbbLangues.DataSource = this.lANGUAGESBindingSource;
            this.CbbLangues.DisplayMember = "LanguageName";
            this.CbbLangues.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbbLangues.FormattingEnabled = true;
            resources.ApplyResources(this.CbbLangues, "CbbLangues");
            this.CbbLangues.Name = "CbbLangues";
            this.CbbLangues.ValueMember = "LanguageID";
            this.CbbLangues.SelectedIndexChanged += new System.EventHandler(this.CbbLangues_SelectedIndexChanged);
            // 
            // lANGUAGESBindingSource
            // 
            this.lANGUAGESBindingSource.DataMember = "LANGUAGES";
            this.lANGUAGESBindingSource.DataSource = this.mINTDataSet;
            // 
            // mINTDataSet
            // 
            this.mINTDataSet.DataSetName = "MINTDataSet";
            this.mINTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lANGUESBindingSource
            // 
            this.lANGUESBindingSource.DataMember = "LANGUAGES";
            this.lANGUESBindingSource.DataSource = this.mINTDataSet;
            // 
            // TxtLogin
            // 
            resources.ApplyResources(this.TxtLogin, "TxtLogin");
            this.TxtLogin.Name = "TxtLogin";
            this.TxtLogin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtLogin_KeyDown);
            // 
            // TxtPassword
            // 
            resources.ApplyResources(this.TxtPassword, "TxtPassword");
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtPassword_KeyDown);
            this.TxtPassword.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtPassword_KeyUp);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // lANGUESTableAdapter
            // 
            this.lANGUESTableAdapter.ClearBeforeFill = true;
            // 
            // LVersion
            // 
            resources.ApplyResources(this.LVersion, "LVersion");
            this.LVersion.Name = "LVersion";
            // 
            // Login
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.LVersion);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.TxtPassword);
            this.Controls.Add(this.TxtLogin);
            this.Controls.Add(this.CbbLangues);
            this.Controls.Add(this.BAnnuler);
            this.Controls.Add(this.BOk);
            this.Controls.Add(this.LPassword);
            this.Controls.Add(this.LLogin);
            this.Controls.Add(this.LLangues);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Login";
            this.Activated += new System.EventHandler(this.Login_Activated);
            this.Load += new System.EventHandler(this.Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lANGUAGESBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mINTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lANGUESBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LLangues;
        private System.Windows.Forms.Label LLogin;
        private System.Windows.Forms.Label LPassword;
        private System.Windows.Forms.Button BOk;
        private System.Windows.Forms.Button BAnnuler;
        private System.Windows.Forms.ComboBox CbbLangues;
        private System.Windows.Forms.TextBox TxtLogin;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.PictureBox pictureBox1;
        private MINTDataSet mINTDataSet;
        private System.Windows.Forms.BindingSource lANGUESBindingSource;
        private System.Windows.Forms.BindingSource lANGUAGESBindingSource;
        private Project_Mint.MINTDataSetTableAdapters.LANGUAGESTableAdapter lANGUESTableAdapter;
        private System.Windows.Forms.Label LVersion;
    }
}

