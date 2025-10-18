namespace Project_Mint
{
    partial class Warning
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Warning));
            this.label1 = new System.Windows.Forms.Label();
            this.txtSeconde = new System.Windows.Forms.TextBox();
            this.lblLogout2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.bOk = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblLogout1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(197, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Attention !";
            // 
            // txtSeconde
            // 
            this.txtSeconde.Enabled = false;
            this.txtSeconde.Location = new System.Drawing.Point(481, 42);
            this.txtSeconde.Name = "txtSeconde";
            this.txtSeconde.Size = new System.Drawing.Size(55, 20);
            this.txtSeconde.TabIndex = 2;
            // 
            // lblLogout2
            // 
            this.lblLogout2.AutoSize = true;
            this.lblLogout2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogout2.Location = new System.Drawing.Point(542, 45);
            this.lblLogout2.Name = "lblLogout2";
            this.lblLogout2.Size = new System.Drawing.Size(73, 13);
            this.lblLogout2.TabIndex = 3;
            this.lblLogout2.Text = "seconde(s).";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // bOk
            // 
            this.bOk.BackColor = System.Drawing.Color.White;
            this.bOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bOk.Image = ((System.Drawing.Image)(resources.GetObject("bOk.Image")));
            this.bOk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bOk.Location = new System.Drawing.Point(465, 132);
            this.bOk.Name = "bOk";
            this.bOk.Size = new System.Drawing.Size(146, 39);
            this.bOk.TabIndex = 1;
            this.bOk.Text = "Annuler logout";
            this.bOk.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.bOk.UseVisualStyleBackColor = false;
            this.bOk.Click += new System.EventHandler(this.bOk_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(170, 159);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // lblLogout1
            // 
            this.lblLogout1.AutoSize = true;
            this.lblLogout1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogout1.Location = new System.Drawing.Point(197, 45);
            this.lblLogout1.Name = "lblLogout1";
            this.lblLogout1.Size = new System.Drawing.Size(280, 13);
            this.lblLogout1.TabIndex = 10;
            this.lblLogout1.Text = "Vous allez être déconnecté du programme dans ";
            // 
            // Warning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(623, 178);
            this.Controls.Add(this.lblLogout1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblLogout2);
            this.Controls.Add(this.txtSeconde);
            this.Controls.Add(this.bOk);
            this.Controls.Add(this.label1);
            this.Name = "Warning";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Warning";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Warning_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bOk;
        private System.Windows.Forms.TextBox txtSeconde;
        private System.Windows.Forms.Label lblLogout2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblLogout1;
    }
}