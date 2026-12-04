using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace Project_Mint
{
    public partial class Warning : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        int cpt;
        public Warning()
        {
            RM = new System.Resources.ResourceManager("Project_Mint.Warning", typeof(Warning).Assembly);

            InitializeComponent();
            AfficherTexte();
            cpt = 10;
            txtSeconde.Text = cpt.ToString();
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!cpt.Equals(0))
            {
                cpt = cpt - 1;
                txtSeconde.Text = cpt.ToString();
            }
            else
            {
                this.Close();
            }
        }

        private void bOk_Click(object sender, EventArgs e)
        {
            FenPrincipal.FlagChangeEvent = true;
            this.Close();
        }
        public void AfficherTexte()
        {
            this.Text = RM.GetString("msgAttention");
            label1.Text = RM.GetString("msgAttention");
            bOk.Text = RM.GetString("msgCancel");
            lblLogout1.Text = RM.GetString("msgDeconnect1");
            lblLogout2.Text = RM.GetString("msgDeconnect2");
        }
        private void Warning_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }
    }
}

