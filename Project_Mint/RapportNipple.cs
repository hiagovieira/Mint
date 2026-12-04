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
    public partial class RapportNipple : Form
    {
        public RapportNipple()
        {
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
        }

        private void RapportNipple_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.TRANSPONDERS' table. You can move, or remove it, as needed.
            this.tRANSPONDERSTableAdapter.Fill(this.mINTDataSet.TRANSPONDERS);
            // TODO: This line of code loads data into the 'mINTDataSet.COMPONENTS' table. You can move, or remove it, as needed.
            this.cOMPONENTSTableAdapter.Fill(this.mINTDataSet.COMPONENTS);
            // TODO: This line of code loads data into the 'mINTDataSet.MACHINERY' table. You can move, or remove it, as needed.
            this.mACHINERYTableAdapter.Fill(this.mINTDataSet.MACHINERY);

            if (ListMach.Items.Count > 0)
                RefreshListComp();
            if (ListComp.Items.Count > 0)
                RefreshListNipple();
        }

        private void RapportNipple_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("RapportNipple");
        }

        private void RefreshListComp()
        {
            BindingSource source1 = new BindingSource();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();

            taComp.FindByIDMachine(dtComp, Convert.ToInt32(ListMach.SelectedValue));
            source1.DataSource = dtComp;
            ListComp.DataSource = source1;
        }

        private void RefreshListNipple()
        {
            BindingSource source2 = new BindingSource();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();

            taNipple.SelectByCompID(dtNipple, Convert.ToInt32(ListComp.SelectedValue));
            source2.DataSource = dtNipple;
            ListNipple.DataSource = source2;
        }

        private void RefreshDataList()
        {
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSet.HISTORYDataTable dtHist = new MINTDataSet.HISTORYDataTable();

            dataGridViewNipple.Rows.Clear();
            taHist.SelectFromIDNippleOrderByDate(dtHist, Convert.ToInt32(ListNipple.SelectedValue),dateTimePickerDu.Value.Date,dateTimePickerAu.Value.Date);
            int cpt = 0;
            foreach (DataRow dr in dtHist)
            {               
                string[] row = new string[] { dr["IdNipple"].ToString(), dr["LubrifiantDate"].ToString(), dr["QtyInjected"].ToString(), dr["PressMeasured"].ToString() };
                dataGridViewNipple.Rows.Add(row);
                cpt += 1;
                if(cpt.Equals(Convert.ToInt32(txtNbrTot.Text)))
                    break;
            }

        }

        private void ListMach_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshListComp();
        }

        private void ListComp_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshListNipple();
        }

        private void ListNipple_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshDataList();
        }

        private void bRefreshList_Click(object sender, EventArgs e)
        {
            RefreshDataList();
        }

    }
}

