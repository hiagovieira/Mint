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
    public partial class ReportManuAssociation : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");
        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        public ReportManuAssociation(FenPrincipal _fen)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.ReportManuAssociation", typeof(ReportManuAssociation).Assembly);
            InitializeComponent();
            Project_Mint.Data.UiTranslation.TranslateGridValues(this);
            AfficherTexte();
            fen = _fen;
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("Title");
            this.lRecherche.Text = RM.GetString("lRecherche");
            this.lListEff.Text = RM.GetString("lListEff");
            this.lListNonEff.Text = RM.GetString("lListNonEff");
            this.bSave.Text = RM.GetString("bSave");
            ColCompGraisseur.HeaderText = RM.GetString("ColCompGraisseur");
            ColLigneSection.HeaderText = RM.GetString("ColLigneSection");
            ColMachComp.HeaderText = RM.GetString("ColMachComp");

            
        }

        private void ReportManuAssociation_Load(object sender, EventArgs e)
        {

        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            string[] row = null;
            MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter taManuReport = new Project_Mint.MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter();
            MINTDataSet.REPORT_MANU_HISTORYDataTable dtReportManu = new MINTDataSet.REPORT_MANU_HISTORYDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();

            taManuReport.SelectByRef(dtReportManu, txtRefreport.Text);
            dataGridView1.Rows.Clear();
            listBoxEff.Items.Clear();
            listBoxNonEff.Items.Clear();
            if (dtReportManu.Count > 0)
            {
                if (dtReportManu[0].ListIdEff.Equals("") && dtReportManu[0].ListIdNonEff.Equals(""))
                {
                    string[] split = dtReportManu[0].ListIdTemp.Split(';');
                    foreach (string str in split)
                    {
                        if (!str.Equals(""))
                        {
                            try
                            {
                                taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(str));
                                taComp.FillBy1(dtComp, dtTrans[0].ComponentID);
                                taMach.FillBy2(dtMach, dtComp[0].MachineryID);
                                row = new string[] { dtTrans[0].TransponderID.ToString(), dtTrans[0].TransponderName, dtComp[0].ComponentName, dtMach[0].MachineName };
                                dataGridView1.Rows.Add(row);
                            }
                            catch (Exception ex) { ex.ToString(); }
                        }
                    }
                    
                    
                }
                else
                { MessageBox.Show( RM.GetString("MsgAlreadySave"));}
            }
            else
            {MessageBox.Show( RM.GetString("MsgNotFound"));  }
        }

        private void ReportManuAssociation_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("ReportManuAssociation");
        }

        private void bLeft_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow r in dataGridView1.SelectedRows)
                {
                    listBoxEff.Items.Add(r.Cells[0].Value.ToString() + "-" + r.Cells[1].Value.ToString());
                    dataGridView1.Rows.Remove(r);
                }
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void bLeft2_Click(object sender, EventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                string[] row = null;
                string[] split = listBoxEff.SelectedItem.ToString().Split('-');
            
            
                taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(split[0].ToString()));
                taComp.FillBy1(dtComp, dtTrans[0].ComponentID);
                taMach.FillBy2(dtMach, dtComp[0].MachineryID);
                row = new string[] { dtTrans[0].TransponderID.ToString(), dtTrans[0].TransponderName, dtComp[0].ComponentName, dtMach[0].MachineName };
                dataGridView1.Rows.Add(row);
                listBoxEff.Items.RemoveAt(listBoxEff.SelectedIndex);
            }
            catch (Exception ex) { ex.ToString(); }
                
        }

        private void bRight_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow r in dataGridView1.SelectedRows)
                {
                    listBoxNonEff.Items.Add(r.Cells[0].Value.ToString() + "-" + r.Cells[1].Value.ToString());
                    dataGridView1.Rows.Remove(r);
                }
            }
            catch (Exception ex) { ex.ToString();  }
        }

        private void bRight2_Click(object sender, EventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
                MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                string[] row = null;
                
                string[] split = listBoxNonEff.SelectedItem.ToString().Split('-');

            
                taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(split[0].ToString()));
                taComp.FillBy1(dtComp, dtTrans[0].ComponentID);
                taMach.FillBy2(dtMach, dtComp[0].MachineryID);
                row = new string[] { dtTrans[0].TransponderID.ToString(), dtTrans[0].TransponderName, dtComp[0].ComponentName, dtMach[0].MachineName };
                dataGridView1.Rows.Add(row);
                listBoxNonEff.Items.RemoveAt(listBoxNonEff.SelectedIndex);
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter taManuReport = new Project_Mint.MINTDataSetTableAdapters.REPORT_MANU_HISTORYTableAdapter();
            MINTDataSet.REPORT_MANU_HISTORYDataTable dtReportManu = new MINTDataSet.REPORT_MANU_HISTORYDataTable();

            if (dataGridView1.Rows.Count > 0)
            {
                MessageBox.Show(RM.GetString("MsgNotComplete"));
            }
            else
            {
                if (listBoxEff.Items.Count > 0 || listBoxNonEff.Items.Count > 0)
                {
                    string listEff = "";
                    string listNonEff = "";
                    string[] split = null;
                    for (int i = 0; i < listBoxEff.Items.Count; i++)
                    {
                        split = listBoxEff.Items[i].ToString().Split('-');
                        listEff += split[0] + ";";
                    }
                    for (int i = 0; i < listBoxNonEff.Items.Count; i++)
                    {
                        split = listBoxNonEff.Items[i].ToString().Split('-');
                        listNonEff += split[0] + ";";
                    }
                    taManuReport.UpdateListByRef(listEff, listNonEff, "", txtRefreport.Text);

                    DataReadExcel read = new DataReadExcel(Fen, txtRefreport.Text);
                    this.Close();
                    read.MdiParent = Fen;
                    read.WindowState = FormWindowState.Maximized;
                    read.Show();
                }else
                    MessageBox.Show(RM.GetString("ErrSaveReport"));
            }
        }

    }
}
