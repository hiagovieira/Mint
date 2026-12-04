using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace Project_Mint
{
    public partial class Waiting : Form
    {

        public Waiting()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            if (progressBar1.Value.Equals(progressBar1.Maximum))
                progressBar1.Value = 0;
            progressBar1.PerformStep();
        }

        private void Waiting_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }
    }
}

