namespace Project_Mint
{
    partial class BackGround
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
			this.PBBackGround = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.PBBackGround)).BeginInit();
			this.SuspendLayout();
			// 
			// PBBackGround
			// 
			this.PBBackGround.Image = global::Project_Mint.Properties.Resources.login02;
			this.PBBackGround.Location = new System.Drawing.Point(69, 55);
			this.PBBackGround.Name = "PBBackGround";
			this.PBBackGround.Size = new System.Drawing.Size(427, 260);
			this.PBBackGround.TabIndex = 0;
			this.PBBackGround.TabStop = false;
			// 
			// BackGround
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			this.ClientSize = new System.Drawing.Size(561, 378);
			this.Controls.Add(this.PBBackGround);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "BackGround";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = Project_Mint.Data.UiTranslation.Text("BackGround", "Plano de fundo");
			((System.ComponentModel.ISupportInitialize)(this.PBBackGround)).EndInit();
			this.ResumeLayout(false);

        }

		#endregion

		private System.Windows.Forms.PictureBox PBBackGround;
	}
}
