using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Project_Mint.Data;
using System.Web.Mail;
using System.Diagnostics;
using System.Configuration;
using System.IO;
using System.Globalization;

namespace Project_Mint
{
    public partial class GenerateKey : Form
    {
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");


        private Login fenLog;

        public Login FenLog
        {
            get { return fenLog; }
            set { fenLog = value; }
        }

        public GenerateKey(Login _log)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.GenerateKey", typeof(GenerateKey).Assembly);
            InitializeComponent();
            FenLog = _log;
            //Fingerprint fp = new Fingerprint();
            AfficherTexte();
        }

        public static string SendMail(StringBuilder Contenu, string Subject, string MailTo, string MailFrom, string SMTPServer, bool InHTML)
        {
            string Retour = string.Empty;
            MailMessage msg = null;
            System.Text.Encoding MyEncoding = System.Text.Encoding.GetEncoding("iso-8859-1");
            try
            {
                msg = new MailMessage();
                msg.Body = Contenu.ToString();
                msg.BodyEncoding = MyEncoding;
                if (InHTML)
                {
                    msg.BodyFormat = MailFormat.Html;
                }
                else
                {
                    msg.BodyFormat = MailFormat.Text;
                }
                msg.Subject = Subject;
                msg.From = MailFrom;
                msg.To = MailTo;
                SmtpMail.SmtpServer = SMTPServer;
                SmtpMail.Send(msg);
                Retour = "Mail sent to " + MailTo;
            }
            catch (Exception ex)
            {
                Retour = "Error in Sendmail function - Details : " + ex.ToString();
            }
            finally
            {
                msg = null;
                MyEncoding = null;
            }
            return Retour;
        }

        
        private void bSendMail_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            taConfig.Fill(dtConfig);

            string email = "li-corne.services@cmigroupe.com";
            string subject = "Reference of the license : ";

            if (dtConfig.Count == 1)
            {
                if (dtConfig[0].LanguageUsed == "Português")
                {
                    email = "li-corne.servicos.brasil@cmigroupe.com";
                    subject  = "Referência da licença : ";
                }
                else
                if (dtConfig[0].LanguageUsed == "Français")
                {
                    email = "li-corne.services@cmigroupe.com";
                    subject = "Référence de la licence : ";
                }
                else
                if (dtConfig[0].LanguageUsed == "English")
                {
                    email = "li-corne.services@cmigroupe.com";
                    subject  = "Reference of the license : ";
                }
            

            }

            Fingerprint fp = new Fingerprint();

            Process.Start("mailto:" + email + "?subject=" + subject + fp.Value().ToString());
        }

        private void bSaveLicence_Click(object sender, EventArgs e)
        {
            try
            {
                string[] split = Licensing.Decrypt(txtNewLicence.Text, true).Split('#');
                Fingerprint fp = new Fingerprint();
                if (fp.Value().ToString().Equals(split[0].ToString()))
                {
                    System.IO.StreamWriter file = new System.IO.StreamWriter("Licence.key");
                    file.WriteLine(txtNewLicence.Text);
                    file.Close();
                    MessageBox.Show("Licence enregistré ! Nouvelle licence valide jusqu'au " + split[1].ToString());
                    this.Close();
                    FenLog.Show();
                }
                else
                {
                    MessageBox.Show("Référence non correcte ! Veuillez contacter votre administrateur...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //MessageBox.Show(split[0].ToString() + "," + split[1].ToString());
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void GenerateKey_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenLog.Show();
        }

        private void GenerateKey_Load(object sender, EventArgs e)
        {
            AfficherTexte();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fingerprint fp = new Fingerprint();

            txtRef.Text= fp.Value().ToString();
            txtRef.Visible = true;
        }

        public void AfficherTexte()
        {
            /*
             * bSaveLicence	Enregistrement de la clé de licence	
btAffReference	Afficher la référence	
btSendEmail	Envoyer une demande par E-Mail	
labelNouvelCle	Encodage de la nouvelle clé de licence:	
Title	Demande de clé de licence	

             * */
            
            this.Text = RM.GetString("Title");
            this.bSaveLicence.Text = RM.GetString("bSaveLicence");
            this.btAffReference.Text = RM.GetString("btAffReference");
            this.btSendMail.Text = RM.GetString("btSendMail");
            this.labelNouvelCle.Text = RM.GetString("labelNouvelCle");

        }
    }
}
