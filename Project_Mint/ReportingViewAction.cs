using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
namespace Project_Mint
{
   
    public partial class ReportingViewAction : Form
    {
        public string _RefRapport;
        public string _NomRapport;
        public string _NomGraisseur;
        public string _MsgSecurity;
        public string _NbrTotal;
        public string _NomLub;
        public string _QtyTotal;
        public string _EtatLigne;
        public string _Unity;

        public ReportingViewAction(string RefRapport, string NomRapport, string NomGraisseur, string MsgSecurity, int NbrTotal, string NomLub, string QtyTotal, string EtatLigne,string Unity)
        {
            _RefRapport = Project_Mint.Data.UiTranslation.Text("Référence du rapport: ", "Referência do relatório: ") + RefRapport;
            _NomRapport = Project_Mint.Data.UiTranslation.Text("Nom du rapport: ", "Nome do relatório: ") + NomRapport;
            _NomGraisseur = Project_Mint.Data.UiTranslation.Text("Nom du graisseur: ", "Nome do lubrificador: ") + NomGraisseur;
            _MsgSecurity = Project_Mint.Data.UiTranslation.Text("Message de sécurité: ", "Mensagem de segurança: ") + MsgSecurity;
            _NbrTotal = Project_Mint.Data.UiTranslation.Text("Nombre total de point à graisser: ", "Total de pontos a lubrificar: ") + NbrTotal.ToString();
            _NomLub = Project_Mint.Data.UiTranslation.Text("Nom du lubrifiant: ", "Nome do lubrificante: ") + NomLub;
            _QtyTotal = Project_Mint.Data.UiTranslation.Text("Total de graisse à utiliser: ", "Total de graxa a utilizar: ") + QtyTotal.ToString();
            _EtatLigne = Project_Mint.Data.UiTranslation.Text("Etat de la ligne: ", "Estado da linha: ") + EtatLigne.ToString();
            _Unity = " (" + Unity + ")";
            InitializeComponent();
        }

        private void ReportingViewAction_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'MINTDataSet.ReportView' table. You can move, or remove it, as needed.
            this.ReportViewTableAdapter.Fill(this.MINTDataSet.ReportView);
            try
            {
                ReportParameter p1 = new ReportParameter("ParamRefRapport", _RefRapport);
                ReportParameter p2 = new ReportParameter("ParamNomRapport", _NomRapport);
                ReportParameter p3 = new ReportParameter("ParamNomGraisseur", _NomGraisseur);
                ReportParameter p4 = new ReportParameter("ParamDateTransfert", Project_Mint.Data.UiTranslation.Text("Date de transfert: ", "Data de transferência: ") + DateTime.Now.ToShortDateString());
                ReportParameter p5 = new ReportParameter("ParamMsgSecurity", _MsgSecurity);
                ReportParameter p6 = new ReportParameter("ParamNbrTotal", _NbrTotal);
                ReportParameter p7 = new ReportParameter("ParamNomLubrifiant", _NomLub);
                ReportParameter p8 = new ReportParameter("ParamQtyTotal", _QtyTotal);
                ReportParameter p9 = new ReportParameter("ParamEtatLigne", _EtatLigne);
                ReportParameter p10 = new ReportParameter("ParamUnity", _Unity);
                this.reportViewer1.LocalReport.SetParameters(new ReportParameter[] { p1, p2, p3, p4, p5, p6, p7, p8, p9,p10 });
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }
    }
}

