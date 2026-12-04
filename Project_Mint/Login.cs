using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using Project_Mint.Data;
using System.IO;
using System.Management;
using System.Configuration;
using System.Diagnostics;

namespace Project_Mint
{
	public partial class Login : Form
	{
		#region data
		private System.Resources.ResourceManager RM = null;
		// Liste des CultureInfo
		private CultureInfo EnglishCulture = new CultureInfo("en-US");
		private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
		private CultureInfo PortugueseCulture = new CultureInfo("pt-BR"); ///("pt-BR"); //

		Users currentUser = null;
		public bool debug = false;

		public Users CurrentUser
		{
			get { return currentUser; }
			set
			{
				currentUser = value;
			}
		}

		private string key;

		public string Key
		{
			get { return key; }
			set { key = value; }
		}

		#endregion

		public Login()
		{
			// Définition de la culture par défaut
			System.Threading.Thread.CurrentThread.CurrentUICulture = FrenchCulture;
			InitializeComponent();
			Key = "AZE321SQKJDHAZE25362DSJAZAEDNSKJQ123";

			System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
			FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
			string version = fvi.FileVersion;
			LVersion.Text = Project_Mint.Data.UiTranslation.Text("Version : ", "Versão: ") + version;
		}

		private string NormalizeLanguage(string languageUsed)
		{
			if (string.IsNullOrWhiteSpace(languageUsed))
				return "fr-FR";

			string value = languageUsed.Trim();

			if (value.Equals("pt-BR", StringComparison.OrdinalIgnoreCase) ||
				value.Equals("Português", StringComparison.OrdinalIgnoreCase) ||
				value.Equals("Portugues", StringComparison.OrdinalIgnoreCase))
				return "pt-BR";

			if (value.Equals("en-US", StringComparison.OrdinalIgnoreCase) ||
				value.Equals("English", StringComparison.OrdinalIgnoreCase))
				return "en-US";

			if (value.Equals("fr-FR", StringComparison.OrdinalIgnoreCase) ||
				value.Equals("Français", StringComparison.OrdinalIgnoreCase) ||
				value.Equals("Francais", StringComparison.OrdinalIgnoreCase))
				return "fr-FR";

			return value;
		}

		private void ApplyCultureFromLanguage(string languageUsed)
		{
			switch (NormalizeLanguage(languageUsed))
			{
				case "en-US":
					System.Threading.Thread.CurrentThread.CurrentUICulture = EnglishCulture;
					break;
				case "pt-BR":
					System.Threading.Thread.CurrentThread.CurrentUICulture = PortugueseCulture;
					break;
				default:
					System.Threading.Thread.CurrentThread.CurrentUICulture = FrenchCulture;
					break;
			}
		}

		private void Login_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'mINTDataSet.LANGUES' table. You can move, or remove it, as needed.
			this.lANGUESTableAdapter.Fill(this.mINTDataSet.LANGUAGES);
			RM = new System.Resources.ResourceManager("Project_Mint.Login", typeof(Login).Assembly);
			try
			{
				MINTDataSetTableAdapters.CONFIGTableAdapter taConf = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
				MINTDataSet.CONFIGDataTable dtConf = new MINTDataSet.CONFIGDataTable();
				taConf.Fill(dtConf);
				string configuredLanguage = NormalizeLanguage(dtConf[0].LanguageUsed.ToString());
				ApplyCultureFromLanguage(configuredLanguage);
				CbbLangues.Text = configuredLanguage;
				//TxtLogin.Text = "admin";
				//TxtPassword.Text = "admin";
			}
			catch (Exception ex) { ex.ToString(); }
			AfficherTexte();
		}

		private void BAnnuler_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void AfficherTexte()
		{
			this.Text = RM.GetString("MainTitle");
			this.LLangues.Text = RM.GetString("LabelLangue");
			this.LLogin.Text = RM.GetString("LabelLogin");
			this.LPassword.Text = RM.GetString("LabelPassword");
			this.BOk.Text = RM.GetString("ButtonOK");
			this.BAnnuler.Text = RM.GetString("ButtonCancel");
		}

		private void CbbLangues_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				bool changementLangue = false;

				MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
				MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
				//dr
				taConfig.Fill(dtConfig);
				if (dtConfig.Count == 1)
				{
					string LanguageUsed = NormalizeLanguage(dtConfig.Rows[0]["LanguageUsed"].ToString());
					if (LanguageUsed != NormalizeLanguage(CbbLangues.Text)) changementLangue = true;
				}

				string selectedLanguage = NormalizeLanguage(CbbLangues.Text);
				ApplyCultureFromLanguage(selectedLanguage);
				CbbLangues.Text = selectedLanguage;

				if (changementLangue)
				{
					MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
					MINTDataSet.DATE_MODIFDataTable dtDateModif = new MINTDataSet.DATE_MODIFDataTable();
					taDateModif.UpdateString(DateTime.Now);
				}

				AfficherTexte();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void BOk_Click(object sender, EventArgs e)
		{
			MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
			MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

			if (CheckLicense().Equals(true))
			{
				Users u = Users.CheckUserDB(TxtLogin.Text);
				if (u != null)
				{
					if (u.Password == TxtPassword.Text)
					{
						if (u.Status.Trim().Equals("ACTIVATED"))
						{
							taConfig.Fill(dtConfig);
							taConfig.UpdateQuery(dtConfig[0].TimeOutLogOut, dtConfig[0].LogStatus, dtConfig[0].LogPath, dtConfig[0].MsgLvl1, dtConfig[0].MsgLvl2, dtConfig[0].MsgLvl3, dtConfig[0].MsgLvl4, dtConfig[0].MsgLvl5, dtConfig[0].Company, CbbLangues.Text, dtConfig[0].MsgDefault, dtConfig[0].TimeOutModule, dtConfig[0].NivMsgSecurite, dtConfig[0].TransfertAllData, dtConfig[0].GreaseUnity.ToString());
							currentUser = u;
							FenPrincipal fenPrincipal = new FenPrincipal(u, this);
							fenPrincipal.Show();
							TxtLogin.Text = "";
							TxtPassword.Text = "";
							fenPrincipal.debug = this.debug;
							Hide();
						}
						else
							MessageBox.Show(RM.GetString("UserBlocked"), RM.GetString("ErrorLoginTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					else
					{
						MessageBox.Show(RM.GetString("ErrorLogin"), RM.GetString("ErrorLoginTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				else
					MessageBox.Show(RM.GetString("UnknownUser"), RM.GetString("ErrorLoginTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private bool CheckLicense()
		{
			bool check = false;

			try
			{
				string licensePath = Path.Combine(Application.StartupPath, "Licence.key");
				if (File.Exists(licensePath))
				{
					StreamReader SR;
					string S;
					SR = File.OpenText(licensePath);
					S = SR.ReadLine();
					string[] split = Licensing.Decrypt(S, true).Split('#');
					DateTime endOfLicenseDate = Convert.ToDateTime(split[1], FrenchCulture.DateTimeFormat);
					if (DateTime.Now.Date < endOfLicenseDate)
					{
						if (DateTime.Now.Date.AddDays(30) > endOfLicenseDate)
							MessageBox.Show(RM.GetString("LicenceAlmostExpired") + " :" + split[1], RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
						check = true;
					}
					else
					{
						MessageBox.Show(RM.GetString("LicenseExpired"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
						GenerateKey fenKey = new GenerateKey(this);
						fenKey.Show();
					}
					SR.Close();
				}
				else
				{
					//Recuperation des infos PC + Demande nouvelle key
					MessageBox.Show(RM.GetString("LicenseExpired"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
					GenerateKey fenKey = new GenerateKey(this);
					fenKey.Show();
					//MessageBox.Show(fp.Value());
					//File.Create("License.key");
				}
				return check;
			}
			catch (Exception ex)
			{
				ex.ToString();
				MessageBox.Show(RM.GetString("LicenseExpired"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
				GenerateKey fenKey = new GenerateKey(this);
				fenKey.Show();
				return false;
			}
		}

		private void Login_Activated(object sender, EventArgs e)
		{
			TxtLogin.Focus();
		}

		private void TxtPassword_KeyUp(object sender, KeyEventArgs e)
		{

			//BOk_Click(sender, e);
		}

		private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Enter)
			{
				BOk.PerformClick();
				e.SuppressKeyPress = true;
			}
		}

		private void TxtLogin_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Enter)
			{
				TxtPassword.Focus();
			}
		}
	}
}

