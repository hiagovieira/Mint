using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GenerateKeyCmi
{
    public partial class GenerateKeyDialog : Form
    {
        public GenerateKeyDialog()
        {
            InitializeComponent();
        }

        private void GenerateLicenceButton_Click(object sender, EventArgs e)
        {
            string reference = ReferenceTextBox.Text;
            DateTime expiryDate = ExpiryDatePicker.Value;
            string uncipheredData = reference + "#" + expiryDate.ToString();

            if (reference == "")
            {
                MessageBox.Show("Please insert a reference");
                return;
            }

            LicenceTextBox.Text = Project_Mint.Licensing.Encrypt(uncipheredData, true);
        }
    }
}
