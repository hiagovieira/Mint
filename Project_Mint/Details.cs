using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Project_Mint
{
    public partial class Details : Form
    {
        public Details(string _Title,string _Liste)
        {
            InitializeComponent();
            LTitre.Text = Project_Mint.Data.UiTranslation.Text("Détails pour ", "Detalhes de ") + _Title;
            string[] split = null;
            split = _Liste.Split(';');
            foreach (string str in split)
            {
                txtListe.Text = txtListe.Text + str + "\r\n";
            }
        }
    }
}

