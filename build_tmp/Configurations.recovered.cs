using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Project_Mint.Data;
using System.Globalization;
using System.Collections;
using System.Threading;
using System.Net;
using System.Data.SqlClient;

namespace Project_Mint
{
	public partial class Configurations : Form
	{
		#region data
		private System.Resources.ResourceManager RM = null;
		// Liste des CultureInfo
		private CultureInfo EnglishCulture = new CultureInfo("en-US");
		private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
		private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

		Users currentUser = null;
		private Boolean myDeviceDetected = false;
		private String myDevicePathName;
		internal Configurations frmMy;
		private IntPtr deviceNotificationHandle;

		// VID/PID (ajuste conforme hardware)
		private const int NEW_MODULE_SERIAL = 2606282;
		private System.Windows.Forms.Label LNewModuleIp;
		private System.Windows.Forms.TextBox txtNewModuleIp;
		private System.Windows.Forms.Button bDetectNewModuleIp;

		List<byte[]> ListBuffer;
		#endregion

		private delegate void ReadFromDeviceDelegate
			(Byte pipeID,
			UInt32 bufferLength,
			ref Byte[] buffer,
			ref UInt32 lengthTransferred,
			ref Boolean success);

		public Users CurrentUser
		{
			get { return currentUser; }
			set
			{
				currentUser = value;
			}
		}

		FenPrincipal fen;

		public FenPrincipal Fen
		{
			get { return fen; }
			set { fen = value; }
		}

		public Configurations(Users u, FenPrincipal _fen)
		{
			InitializeComponent();
			CurrentUser = u;
			Fen = _fen;
			ListBuffer = new List<byte[]>();
			txtRFIDGraisseur.Enabled = true;
			txtRFIDGraisseur.ReadOnly = true;

			buttonDebug.Visible = Fen.debug;
			CreateNewModuleIpControls();
		}

		private void CreateNewModuleIpControls()
		{
			if (txtNewModuleIp != null)
				return;

			int labelX = LNumSerie.Left;
			int fieldX = txtNumSerie.Left;
			int rowY = txtNumSerie.Bottom + 18;

			LNewModuleIp = new System.Windows.Forms.Label();
			LNewModuleIp.Name = "LNewModuleIp";
			LNewModuleIp.Text = "IP do módulo novo:";
			LNewModuleIp.AutoSize = false;
			LNewModuleIp.Size = new Size(Math.Max(LLubModule.Width, 175), txtNumSerie.Height);
			LNewModuleIp.Location = new Point(labelX, rowY + 3);
			LNewModuleIp.Font = LNumSerie.Font;
			LNewModuleIp.TextAlign = ContentAlignment.MiddleRight;

			txtNewModuleIp = new System.Windows.Forms.TextBox();
			txtNewModuleIp.Name = "txtNewModuleIp";
			txtNewModuleIp.Text = NewModuleNetwork.Ip;
			txtNewModuleIp.Size = new Size(txtNumSerie.Width, txtNumSerie.Height);
			txtNewModuleIp.Location = new Point(fieldX, rowY);
			txtNewModuleIp.Leave += new EventHandler(txtNewModuleIp_Leave);

			bDetectNewModuleIp = new System.Windows.Forms.Button();
			bDetectNewModuleIp.Name = "bDetectNewModuleIp";
			bDetectNewModuleIp.Text = "Detectar módulo";
			bDetectNewModuleIp.BackColor = Color.White;
			bDetectNewModuleIp.UseVisualStyleBackColor = false;
			bDetectNewModuleIp.Size = new Size(130, bNumSerie.Height);
			bDetectNewModuleIp.Location = new Point(txtNewModuleIp.Right + 8, rowY - 6);
			bDetectNewModuleIp.Click += new EventHandler(bDetectNewModuleIp_Click);

			grbInfoModule.Controls.Add(LNewModuleIp);
			grbInfoModule.Controls.Add(txtNewModuleIp);
			grbInfoModule.Controls.Add(bDetectNewModuleIp);
			LNewModuleIp.BringToFront();
			txtNewModuleIp.BringToFront();
			bDetectNewModuleIp.BringToFront();
		}

		private bool TryApplyNewModuleIpFromText()
		{
			try
			{
				if (txtNewModuleIp == null)
					return true;

				NewModuleNetwork.Ip = txtNewModuleIp.Text;
				txtNewModuleIp.Text = NewModuleNetwork.Ip;
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, RM != null ? RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")) : "Informação", MessageBoxButtons.OK, MessageBoxIcon.Error);
				if (txtNewModuleIp != null)
					txtNewModuleIp.Focus();
				return false;
			}
		}

		private void txtNewModuleIp_Leave(object sender, EventArgs e)
		{
			TryApplyNewModuleIpFromText();
		}

		private void bDetectNewModuleIp_Click(object sender, EventArgs e)
		{
			if (!TryApplyNewModuleIpFromText())
				return;

			if (TryApplyNewModuleIpFromText() && NewModuleConnected())
			{
				if (string.IsNullOrWhiteSpace(txtNumSerie.Text))
					txtNumSerie.Text = NEW_MODULE_SERIAL.ToString();
				if (string.IsNullOrWhiteSpace(txtNomModule.Text) || txtNomModule.Text.Equals("A MODIFIER"))
					txtNomModule.Text = Project_Mint.Data.UiTranslation.Text("Modulo novo", "Módulo novo");

				MessageBox.Show("Módulo novo conectado em " + NewModuleNetwork.Ip + ".", RM != null ? RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")) : "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else
			{
				MessageBox.Show((RM != null ? RM.GetString("ModuleNotConnected") : "O m�dulo n�o est� conectado...") + " (" + NewModuleNetwork.Ip + ")", RM != null ? RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")) : "Informação", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void Configurations_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'mINTDataSet.NIPPLES' table. You can move, or remove it, as needed.
			this.nIPPLESTableAdapter.Fill(this.mINTDataSet.NIPPLES);
			// TODO: This line of code loads data into the 'mINTDataSet.LUBRICANTS' table. You can move, or remove it, as needed.
			this.lUBRICANTSTableAdapter.Fill(this.mINTDataSet.LUBRICANTS);
			RM = new System.Resources.ResourceManager("Project_Mint.Configurations", typeof(Configurations).Assembly);

			// TODO: This line of code loads data into the 'mINTDataSet.LANGUAGES' table. You can move, or remove it, as needed.
			this.lANGUAGESTableAdapter.Fill(this.mINTDataSet.LANGUAGES);

			cbbStatusUser.Items.Clear();
			cbbStatusUser.Items.Add(RM.GetString("ComboACTIVATED"));
			cbbStatusUser.Items.Add(RM.GetString("ComboDISABLED"));

			cbbStatus.Items.Clear();
			cbbStatus.Items.Add(RM.GetString("ComboACTIVATED"));
			cbbStatus.Items.Add(RM.GetString("ComboDISABLED"));

			cbbMensuelAnnuel.Items.Clear();
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYMonday"));
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYTuesday"));
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYWednesday"));
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYThursday"));
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYFriday"));
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYSaturday"));
			cbbMensuelAnnuel.Items.Add(RM.GetString("DAYSunday"));


			checkedListBox4.Items.Clear();
			checkedListBox4.Items.Add(RM.GetString("DAYMonday"));
			checkedListBox4.Items.Add(RM.GetString("DAYTuesday"));
			checkedListBox4.Items.Add(RM.GetString("DAYWednesday"));
			checkedListBox4.Items.Add(RM.GetString("DAYThursday"));
			checkedListBox4.Items.Add(RM.GetString("DAYFriday"));
			checkedListBox4.Items.Add(RM.GetString("DAYSaturday"));
			checkedListBox4.Items.Add(RM.GetString("DAYSunday"));

			checkedListBox1.Items.Clear();
			checkedListBox1.Items.Add(RM.GetString("DAYMonday"));
			checkedListBox1.Items.Add(RM.GetString("DAYTuesday"));
			checkedListBox1.Items.Add(RM.GetString("DAYWednesday"));
			checkedListBox1.Items.Add(RM.GetString("DAYThursday"));
			checkedListBox1.Items.Add(RM.GetString("DAYFriday"));
			checkedListBox1.Items.Add(RM.GetString("DAYSaturday"));
			checkedListBox1.Items.Add(RM.GetString("DAYSunday"));


			checkedListBox2.Items.Clear();
			checkedListBox2.Items.Add(RM.GetString("DAYMonday"));
			checkedListBox2.Items.Add(RM.GetString("DAYTuesday"));
			checkedListBox2.Items.Add(RM.GetString("DAYWednesday"));
			checkedListBox2.Items.Add(RM.GetString("DAYThursday"));
			checkedListBox2.Items.Add(RM.GetString("DAYFriday"));
			checkedListBox2.Items.Add(RM.GetString("DAYSaturday"));
			checkedListBox2.Items.Add(RM.GetString("DAYSunday"));

			AfficherTexte();
			RefreshGeneralTab();
			CheckData();

		}

		public void CheckData()
		{
			MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
			MINTDataSet.DATE_MODIFDataTable dtDateModif = new MINTDataSet.DATE_MODIFDataTable();

			taDateModif.Fill(dtDateModif);
			if (dtDateModif.Count.Equals(0))
				taDateModif.Insert(DateTime.Now, DateTime.Now, DateTime.Now, 1);
		}

		public void AfficherTexte()
		{
			this.tabPage1.Text = RM.GetString("tabPage1");
			this.tabPage2.Text = RM.GetString("tabPage2");
			this.tabPage3.Text = RM.GetString("tabPage3");
			this.tabPage4.Text = RM.GetString("tabPage4");
			this.tabPage5.Text = RM.GetString("tabPage5");
			this.tabPage6.Text = RM.GetString("tabPage6");
			this.tabPage7.Text = RM.GetString("tabPage7");
			tabGreaseUser.Text = RM.GetString("tabGreaseUser");
			this.Groupes.Text = RM.GetString("Groupes");

			BEnreg.Text = RM.GetString("Enregistrer");
			BAnnuler.Text = RM.GetString("Annuler");
			LTitle.Text = RM.GetString("LTitle");

			this.LNomLigne.Text = RM.GetString("LNomLigne");
			this.LLangue.Text = RM.GetString("LLangue");
			this.LTempsLogout.Text = RM.GetString("LTempsLogout");
			this.LSecondes.Text = RM.GetString("LSecondes");
			this.LLog.Text = RM.GetString("LLog");
			this.LPathLog.Text = RM.GetString("LPathLog");
			this.groupBox7.Text = RM.GetString("groupBox7");
			this.LLvl1.Text = RM.GetString("LLvl1");
			this.LLvl2.Text = RM.GetString("LLvl2");
			this.LLvl3.Text = RM.GetString("LLvl3");
			this.LLvl4.Text = RM.GetString("LLvl4");
			this.LLvl5.Text = RM.GetString("LLvl5");
			this.LMsgDefault.Text = RM.GetString("LMsgDefault");
			this.groupBox1.Text = RM.GetString("groupBox1");
			this.groupBox4.Text = RM.GetString("groupBox4");
			this.groupBox5.Text = RM.GetString("groupBox5");
			this.groupBox6.Text = RM.GetString("groupBox6");
			this.bEnregPlanning.Text = RM.GetString("Enregistrer");
			this.bAnnulerPlanning.Text = RM.GetString("Annuler");
			this.rbPremier.Text = RM.GetString("rbPremier");
			this.rbDeux.Text = RM.GetString("rbDeux");
			this.rbTrois.Text = RM.GetString("rbTrois");
			this.rbQuatre.Text = RM.GetString("rbQuatre");
			this.rbDernier.Text = RM.GetString("rbDernier");

			this.BAjouterUser.Text = RM.GetString("add");
			this.BModifierUser.Text = RM.GetString("change");
			this.BSupprimerUser.Text = RM.GetString("del");

			this.groupBox2.Text = RM.GetString("Information");
			this.groupBox8.Text = RM.GetString("Information");
			this.LNomUser.Text = RM.GetString("LNomUser");
			this.LMdp.Text = RM.GetString("LMdp");
			this.groupBox3.Text = RM.GetString("groupBox3");
			this.rbOperator.Text = RM.GetString("rbOperator");
			this.rbManager.Text = RM.GetString("rbManager");
			this.rbAdmin.Text = RM.GetString("rbAdmin");
			this.LStatus.Text = RM.GetString("LStatus");
			this.bEnregGroupe.Text = RM.GetString("Enregistrer");
			this.bAnnulerGroupe.Text = RM.GetString("Annuler");

			this.GroupeInfo.Text = RM.GetString("GroupeInfo");
			this.Configuration.Text = RM.GetString("Configuration");
			this.Administration.Text = RM.GetString("Administration");
			this.Planification.Text = RM.GetString("Planification");
			this.Rapports.Text = RM.GetString("Rapports");
			this.module.Text = RM.GetString("module");
			this.LGroupeID.Text = RM.GetString("LGroupeID");
			this.LNomGroupe.Text = RM.GetString("LNomGroupe");
			this.grbMachine.Text = RM.GetString("grbMachine");
			this.grbComposant.Text = RM.GetString("grbComposant");
			this.grbTransponder.Text = RM.GetString("grbTransponder");
			this.grbRoute.Text = RM.GetString("grbRoute");

			this.LConsultMachine.Text = RM.GetString("Consult");
			this.LAjoutMachine.Text = RM.GetString("Ajout");
			this.LSuppMachine.Text = RM.GetString("Desact");
			this.LModifMachine.Text = RM.GetString("Modif");

			this.LConsultComposant.Text = RM.GetString("Consult");
			this.LAjoutComposant.Text = RM.GetString("Ajout");
			this.LSupprComposant.Text = RM.GetString("Desact");
			this.LModifComposant.Text = RM.GetString("Modif");

			this.LConsultTransponder.Text = RM.GetString("Consult");
			this.LAjoutTransponder.Text = RM.GetString("Ajout");
			this.LSupprTransponder.Text = RM.GetString("Desact");
			this.LModifTransponder.Text = RM.GetString("Modif");

			this.LConsultRoute.Text = RM.GetString("Consult");
			this.LAjoutRoute.Text = RM.GetString("Ajout");
			this.LSupprRoute.Text = RM.GetString("Desact");
			this.LModifRoute.Text = RM.GetString("Modif");

			this.LConsultPlanif.Text = RM.GetString("Consult");
			this.LAjoutPlanif.Text = RM.GetString("Ajout");
			this.LSupprPlanif.Text = RM.GetString("Desact");
			this.LModifPlanif.Text = RM.GetString("Modif");

			this.bAddGraisseur.Text = RM.GetString("add");
			this.bModifGraisseur.Text = RM.GetString("change");
			this.bDeleteGraisseur.Text = RM.GetString("del");
			this.lIdGraisseur.Text = RM.GetString("lIdGraisseur");
			this.lNomGraisseur.Text = RM.GetString("lNomGraisseur");
			this.LConsultRapport.Text = RM.GetString("Consult");

			this.LModifMdp.Text = RM.GetString("LModifMdp");
			this.LImport.Text = RM.GetString("LImport");
			this.LExport.Text = RM.GetString("LExport");
			this.LBackup.Text = RM.GetString("LBackup");
			this.LExport.Text = RM.GetString("LExport");
			this.LRestore.Text = RM.GetString("LRestore");

			this.LLoad.Text = RM.GetString("LLoad");
			this.LTranfert.Text = RM.GetString("LTranfert");
			this.LCalib.Text = RM.GetString("LCalib");
			this.LSynchro.Text = RM.GetString("LSynchro");
			this.LDelTag.Text = RM.GetString("LDelTag");

			this.bActiverConfig.Text = RM.GetString("Activer");
			this.bDesactiveConfig.Text = RM.GetString("Desactiver");

			this.bAdminActive.Text = RM.GetString("Activer");
			this.bAdminDesactive.Text = RM.GetString("Desactiver");

			this.bPlannifActive.Text = RM.GetString("Activer");
			this.bPlannifDesactive.Text = RM.GetString("Desactiver");

			this.bRapportActive.Text = RM.GetString("Activer");
			this.bRapportDesactive.Text = RM.GetString("Desactiver");

			this.bActiveModule.Text = RM.GetString("Activer");
			this.bDesactiveModule.Text = RM.GetString("Desactiver");

			this.grbInfoLub.Text = RM.GetString("Information");
			this.LLubrifiantID.Text = RM.GetString("LLubrifiantID");
			this.LLubrifianttName.Text = RM.GetString("LLubrifianttName");
			this.LReplace.Text = RM.GetString("LReplace");
			this.bAddLub.Text = RM.GetString("add");
			this.bDeleteLub.Text = RM.GetString("del");
			this.bModifLub.Text = RM.GetString("change");
			this.BRemplaceLub.Text = RM.GetString("BRemplaceLub");

			this.grbInfNipple.Text = RM.GetString("Information");
			this.bAddNipple.Text = RM.GetString("add");
			this.bDelNipple.Text = RM.GetString("del");

			this.grbInfoModule.Text = RM.GetString("Information");
			this.LIdModule.Text = RM.GetString("LIdModule");
			this.LNomModule.Text = RM.GetString("LNomModule");
			this.LLubModule.Text = RM.GetString("LLubModule");
			this.LNumSerie.Text = RM.GetString("LNumSerie");
			this.bNumSerie.Text = RM.GetString("bNumSerie");
			this.Lval1.Text = RM.GetString("Lval1");
			this.Lval2.Text = RM.GetString("Lval2");
			this.Lval3.Text = RM.GetString("Lval3");
			this.Lval4.Text = RM.GetString("Lval4");
			this.bAdd.Text = RM.GetString("add");
			this.bModif.Text = RM.GetString("change");
			this.bDel.Text = RM.GetString("del");

			this.grbInfoMsgError.Text = RM.GetString("Information");
			this.LIdMsg.Text = RM.GetString("LIdMsg");
			this.LMsg.Text = RM.GetString("LMsg");
			this.bAjoutMsg.Text = RM.GetString("add");
			this.bModifMsg.Text = RM.GetString("change");
			this.bDesMsg.Text = RM.GetString("del");

			this.LTempsDecoMod.Text = RM.GetString("LTempsDecoMod");
			this.LSec.Text = RM.GetString("LSecondes");
			this.grpAffMessSec.Text = RM.GetString("grpAffMessSec");
			this.rbMach.Text = RM.GetString("rbMach");
			this.rbComp.Text = RM.GetString("rbComp");

			this.LOption.Text = RM.GetString("LOption");
			this.cbbTransfert.Text = RM.GetString("cbbTransfert");
			this.rbAucunNiv.Text = RM.GetString("rbAucunNiv");
			this.bConvertData.Text = RM.GetString("bConvertData");
			this.lDensite.Text = RM.GetString("lDensite");

			this.bUpdateMod.Text = RM.GetString("bUpdateMod");

			this.lUnity.Text = RM.GetString("lUnity");

			this.grbRapport.Text = RM.GetString("grbRapport");
			this.grbModule.Text = RM.GetString("grbModule");
			this.grbAdmin.Text = RM.GetString("grbAdmin");
			grbPlanification.Text = RM.GetString("grbPlanification");
		}

		private void RefreshGeneralTab()
		{
			try
			{
				MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
				MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
				//dr["LanguageUsed"]
				taConfig.Fill(dtConfig);
				foreach (DataRow dr in dtConfig)
				{
					TxtTmpsLogout.Text = dr["TimeOutLogOut"].ToString();

					if (dr["LogStatus"].ToString().Equals("True"))
						cbbStatus.Text = RM.GetString("ComboACTIVATED");
					else
						cbbStatus.Text = RM.GetString("ComboDISABLED");
					//if (dr["TransfertAllData"].ToString().Equals("True"))  // DSO 10 nov 2016 -> doit tj �tre activ� !
					cbbTransfert.Checked = true;
					//else
					//    cbbTransfert.Checked = false;
					TxtPath.Text = dr["LogPath"].ToString();
					TxtMsgLvl1.Text = dr["MsgLvl1"].ToString();
					TxtMsgLvl2.Text = dr["MsgLvl2"].ToString();
					TxtMsgLvl3.Text = dr["MsgLvl3"].ToString();
					TxtMsgLvl4.Text = dr["MsgLvl4"].ToString();
					TxtMsgLvl5.Text = dr["MsgLvl5"].ToString();
					txtMsgDefault.Text = dr["MsgDefault"].ToString();
					txtCompanyName.Text = dr["Company"].ToString();
					cbbLangue.Text = dr["LanguageUsed"].ToString();
					txtTimeOutModule.Text = dr["TimeOutModule"].ToString();
					if (dr["NivMsgSecurite"].ToString().Equals("0"))
						rbMach.Checked = true;
					else if (dr["NivMsgSecurite"].ToString().Equals("1"))
						rbComp.Checked = true;
					else
						rbAucunNiv.Checked = true;
					cbbGreaseUnity.Text = dr["GreaseUnity"].ToString();
				}
			}
			catch (Exception ex)
			{ MessageBox.Show(ex.ToString()); }
		}

		private void BSearch_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			folderBrowserDialog1.ShowDialog();
			TxtPath.Text = folderBrowserDialog1.SelectedPath;
		}

		private void BAnnuler_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			RefreshGeneralTab();
		}

		private void BEnreg_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			try
			{
				MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
				MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
				MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
				MINTDataSet.DATE_MODIFDataTable dtDateModif = new MINTDataSet.DATE_MODIFDataTable();
				//taDateModif.UpdateString(DateTime.Now);

				if (Convert.ToInt32(txtTimeOutModule.Text) < 0 || Convert.ToInt32(txtTimeOutModule.Text) > 255)
				{ MessageBox.Show(RM.GetString("ErrorValue"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); txtTimeOutModule.Focus(); }
				else
				{
					if (Convert.ToInt32(TxtTmpsLogout.Text) < 0 || Convert.ToInt32(TxtTmpsLogout.Text) > 7200)
					{ MessageBox.Show(RM.GetString("ErrorValue1"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); TxtTmpsLogout.Focus(); }
					else
					{
						ModifyGlobalValues();
						int niv = 0;
						if (rbMach.Checked.Equals(true))
							niv = 0;
						else if (rbComp.Checked.Equals(true))
							niv = 1;
						else
							niv = 2;
						taConfig.UpdateQuery(Convert.ToInt32(TxtTmpsLogout.Text), cbbStatus.Text.StartsWith("A", StringComparison.OrdinalIgnoreCase) ? true : false, TxtPath.Text, TxtMsgLvl1.Text, TxtMsgLvl2.Text, TxtMsgLvl3.Text, TxtMsgLvl4.Text, TxtMsgLvl5.Text, txtCompanyName.Text, cbbLangue.Text, txtMsgDefault.Text, Convert.ToInt32(txtTimeOutModule.Text), niv, cbbTransfert.Checked.Equals(true) ? true : false, cbbGreaseUnity.Text);
						MessageBox.Show(RM.GetString("Enreg"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
						//ChangeLangue(cbbLangue.Text);
						//Ecrire dans la table log si le parametre est activ�
						//if (FenPrincipal.logStatus.Equals("True"))
						//{
						//    FonctionGlobale fct = new FonctionGlobale();
						//    fct.WriteLog(CurrentUser, "Enregistrement configurations globale", "");
						//}
						//Fen.CreateTreeview();
						Fen.UpdateFirstNodeTV(txtCompanyName.Text);
						Fen.UpdateFirstNodeTVGroupe(txtCompanyName.Text);

						//Fen.CreateTreeviewGroup();
						Fen.ChangeLangue(cbbLangue.Text);
						this.AfficherTexte();
						Configurations_Load(null, null);
						taDateModif.UpdateString(DateTime.Now);
					}
				}
			}
			catch (Exception ex)
			{ MessageBox.Show(ex.ToString()); }

		}

		private void ModifyGlobalValues()
		{
			FenPrincipal.TimeOutValue = Convert.ToInt32(TxtTmpsLogout.Text);
			if (cbbStatus.Text.StartsWith("A", StringComparison.OrdinalIgnoreCase))
				FenPrincipal.logStatus = "ACTIVATED";
			else
				FenPrincipal.logStatus = "DISABLED";
		}

		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (tabControl1.SelectedIndex)
			{
				case 0:
					RefreshGeneralTab();
					break;
				case 1:
					RefreshPlanningTab();
					break;
				case 2:
					RefreshUserTab();
					break;
				case 3:
					RefreshGroupTab();
					break;
				case 4:
					RefreshLubricatorTab();
					break;
				case 5:
					RefreshLubrifiantTab();
					break;
				case 6:
					RefreshNippleTab();
					break;
				case 7:
					RefreshModuleTab();
					break;
				case 8:
					RefreshMsgTab();
					break;
			}
		}

		private void RefreshPlanningTab()
		{
			MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();
			MINTDataSet.CONFIG_PLANNINGDataTable dtPlanning = new MINTDataSet.CONFIG_PLANNINGDataTable();
			string[] split = null;

			taPlanning.Fill(dtPlanning);
			checkedListBox1.ClearSelected();
			checkedListBox2.ClearSelected();
			checkedListBox4.ClearSelected();

			foreach (DataRow dr in dtPlanning)
			{
				#region quotidiennement
				split = dr["Quotidiennement"].ToString().Split(';');
				if (checkIfResteNeeded(split, taPlanning) == true) return;
				foreach (string str in split)
				{
					switch (str)
					{
						case "1":
						case "2":
						case "3":
						case "4":
						case "5":
						case "6":
						case "7":
							checkedListBox4.SetItemChecked(int.Parse(str) - 1, true);
							break;
					}


					//if (str.Equals(RM.GetString("DAYMonday")))
					//    checkedListBox4.SetItemChecked(0, true);
					//if (str.Equals(RM.GetString("DAYTuesday")))
					//    checkedListBox4.SetItemChecked(1, true);
					//if (str.Equals(RM.GetString("DAYWednesday")))
					//    checkedListBox4.SetItemChecked(2, true);
					//if (str.Equals(RM.GetString("DAYThursday")))
					//    checkedListBox4.SetItemChecked(3, true);
					//if (str.Equals(RM.GetString("DAYFriday")))
					//    checkedListBox4.SetItemChecked(4, true);
					//if (str.Equals(RM.GetString("DAYSaturday")))
					//    checkedListBox4.SetItemChecked(5, true);
					//if (str.Equals(RM.GetString("DAYSunday")))
					//    checkedListBox4.SetItemChecked(6, true);
				}
				#endregion

				#region hebdo
				split[0] = dr["Hebdo"].ToString();
				if (checkIfResteNeeded(split, taPlanning) == true) return;
				switch (dr["Hebdo"].ToString())
				{
					case "1":
					case "2":
					case "3":
					case "4":
					case "5":
					case "6":
					case "7":
						checkedListBox1.SetItemChecked(int.Parse(dr["Hebdo"].ToString()) - 1, true);
						break;
				}
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYMonday")))
				//    checkedListBox1.SetItemChecked(0, true);
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYTuesday")))
				//    checkedListBox1.SetItemChecked(1, true);
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYWednesday")))
				//    checkedListBox1.SetItemChecked(2, true);
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYThursday")))
				//    checkedListBox1.SetItemChecked(3, true);
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYFriday")))
				//    checkedListBox1.SetItemChecked(4, true);
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYSaturday")))
				//    checkedListBox1.SetItemChecked(5, true);
				//if (dr["Hebdo"].ToString().Equals(RM.GetString("DAYSunday")))
				//    checkedListBox1.SetItemChecked(6, true);
				#endregion

				#region deux fois hebdo
				split = dr["DeuxHebdo"].ToString().Split(';');
				if (checkIfResteNeeded(split, taPlanning) == true) return;
				foreach (string str in split)
				{
					switch (str)
					{
						case "1":
						case "2":
						case "3":
						case "4":
						case "5":
						case "6":
						case "7":
							checkedListBox2.SetItemChecked(int.Parse(str) - 1, true);
							break;
					}
					//if (str.Equals(RM.GetString("DAYMonday")))
					//    checkedListBox2.SetItemChecked(0, true);
					//if (str.Equals(RM.GetString("DAYTuesday")))
					//    checkedListBox2.SetItemChecked(1, true);
					//if (str.Equals(RM.GetString("DAYWednesday")))
					//    checkedListBox2.SetItemChecked(2, true);
					//if (str.Equals(RM.GetString("DAYThursday")))
					//    checkedListBox2.SetItemChecked(3, true);
					//if (str.Equals(RM.GetString("DAYFriday")))
					//    checkedListBox2.SetItemChecked(4, true);
					//if (str.Equals(RM.GetString("DAYSaturday")))
					//    checkedListBox2.SetItemChecked(5, true);
					//if (str.Equals(RM.GetString("DAYSunday")))
					//    checkedListBox2.SetItemChecked(6, true);
				}
				#endregion

				#region mensuel/Annuel
				split[0] = dr["Mensuel_Annuel"].ToString();
				if (checkIfResteNeeded(split, taPlanning) == true) return;
				cbbMensuelAnnuel.SelectedIndex = int.Parse(dr["Mensuel_Annuel"].ToString()) - 1;
				switch (dr["WeekMensuel_Annuel"].ToString())
				{
					case "0":
						rbPremier.Checked = true;
						break;
					case "1":
						rbDeux.Checked = true;
						break;
					case "2":
						rbTrois.Checked = true;
						break;
					case "3":
						rbQuatre.Checked = true;
						break;
					case "4":
						rbDernier.Checked = true;
						break;
				}
				#endregion
			}

		}

		private bool checkIfResteNeeded(string[] s, MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taPlanning)
		{
			if (s.Count() > 0)
			{
				Int32 o;
				if (Int32.TryParse(s[0], out o) == false)
				{
					taPlanning.UpdateQuery("", "", "", "", "", 1);
					checkedListBox1.ClearSelected();
					checkedListBox2.ClearSelected();
					checkedListBox4.ClearSelected();
					cbbMensuelAnnuel.SelectedIndex = -1;
					return true;
				}
			}
			return false;
		}


		private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			if (e.NewValue == CheckState.Checked)
			{
				IEnumerator myEnumerator;
				myEnumerator = checkedListBox1.CheckedIndices.GetEnumerator();
				int y;
				while (myEnumerator.MoveNext() != false)
				{
					y = (int)myEnumerator.Current;
					checkedListBox1.SetItemChecked(y, false);
				}
			}
		}

		private void checkedListBox2_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			if (e.NewValue == CheckState.Checked)
			{
				IEnumerator myEnumerator;
				myEnumerator = checkedListBox2.CheckedIndices.GetEnumerator();
				int y;
				if (checkedListBox2.CheckedIndices.Count > 1)
				{
					myEnumerator.MoveNext();
					y = (int)myEnumerator.Current;
					checkedListBox2.SetItemChecked(y, false);
				}
			}
		}

		private void bAnnulerPlanning_Click(object sender, EventArgs e)
		{
			RefreshPlanningTab();
		}

		private void bEnregPlanning_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			DialogResult reply = MessageBox.Show(RM.GetString("ConfigPlanning"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (reply == DialogResult.Yes)
			{
				try
				{
					MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIG_PLANNINGTableAdapter();

					string quotidien = GetStringFromCheckList(checkedListBox4);
					string hebdo = GetStringFromCheckList(checkedListBox1);
					string deuxHebdo = GetStringFromCheckList(checkedListBox2);
					string mensuelAnnuel = (cbbMensuelAnnuel.SelectedIndex + 1).ToString();//.Text;
					string week = string.Empty;
					if (rbPremier.Checked.Equals(true))
						week = "0";
					if (rbDeux.Checked.Equals(true))
						week = "1";
					if (rbTrois.Checked.Equals(true))
						week = "2";
					if (rbQuatre.Checked.Equals(true))
						week = "3";
					if (rbDernier.Checked.Equals(true))
						week = "4";

					taConfig.UpdateQuery(quotidien, hebdo, deuxHebdo, mensuelAnnuel, week, 1);

					//Ecrire dans la table log si le parametre est activ�
					//if (FenPrincipal.logStatus.Equals("True"))
					//{
					//    FonctionGlobale fct = new FonctionGlobale();
					//    fct.WriteLog(CurrentUser, "Enregistrement configurations planning", "");
					//}
				}
				catch (Exception ex)
				{ MessageBox.Show(ex.ToString()); }
			}
		}

		private string GetStringFromCheckList(CheckedListBox _list)
		{
			string str = string.Empty;

			if (_list.CheckedItems.Count != 0)
			{
				for (int x = 0; x <= _list.Items.Count - 1; x++)
				{
					if ((_list.GetItemChecked(x)))
						str = str + ";" + (x + 1).ToString();//_list.CheckedItems[x].ToString();
				}
			}
			if (str != string.Empty)
				str = str.Remove(0, 1);
			return str;
		}

		private void Configurations_FormClosing(object sender, FormClosingEventArgs e)
		{
			FenPrincipal.ListFen.Remove("Configuration");
		}

		private void RefreshUserTab()
		{
			MINTDataSetTableAdapters.USERSTableAdapter taUser = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
			MINTDataSet.USERSDataTable dtUser = new MINTDataSet.USERSDataTable();

			ListUser.Items.Clear();
			taUser.SelectActiveUser(dtUser);
			foreach (DataRow dr in dtUser)
			{
				ListUser.Items.Add(dr["Login"].ToString());
			}
			if (ListUser.Items.Count > 0)
				ListUser.SelectedIndex = 0;
			//RefreshUserInfo(ListUser.Items[0].ToString());
		}

		private void RefreshModuleTab()
		{
			MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
			MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();

			// TODO: This line of code loads data into the 'mINTDataSet.NIPPLES' table. You can move, or remove it, as needed.
			this.nIPPLESTableAdapter.Fill(this.mINTDataSet.NIPPLES);
			// TODO: This line of code loads data into the 'mINTDataSet.LUBRICANTS' table. You can move, or remove it, as needed.
			this.lUBRICANTSTableAdapter.Fill(this.mINTDataSet.LUBRICANTS);

			listModule.Items.Clear();
			taModule.SelectActivated(dtModule);
			foreach (DataRow dr in dtModule)
			{
				listModule.Items.Add(dr["IdModule"].ToString() + "-" + dr["ModuleName"].ToString());
			}
			//if (listModule.Items.Count > 0)
			//    listModule.SelectedIndex = 0;
		}

		private void RefreshMsgTab()
		{
			MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
			MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

			ListMsg.Items.Clear();
			taMsg.Fill(dtMsg);
			foreach (DataRow dr in dtMsg)
			{
				ListMsg.Items.Add(dr["IdError"].ToString() + "-" + dr["ErrorMsg"].ToString());
			}

			if (ListMsg.Items.Count > 0)
				ListMsg.SelectedIndex = 0;

		}
		private void RefreshModule(string _id)
		{
			MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
			MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();
			MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
			MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
			try
			{
				taModule.SelectFromID(dtModule, Convert.ToInt32(_id));
				foreach (DataRow dr in dtModule)
				{
					txtIdModule.Text = dr["IdModule"].ToString();
					txtNomModule.Text = dr["ModuleName"].ToString();
					taLub.SelectByID(dtLub, Convert.ToInt32(dr["IdLubrifiant"].ToString()));
					cbbLub.Text = dtLub[0].LubricantName;
					txtNumSerie.Text = dr["NumSerie"].ToString();
					txtVolum.Text = dr["IncremGrease"].ToString();
					txtADCPressNull.Text = dr["P0ref"].ToString();
					txtADCPressRef.Text = dr["PMAXref"].ToString();
					txtPressRef.Text = dr["PMAX"].ToString();
				}
				if (txtNumSerie.Text.Equals(""))
					bNumSerie.Enabled = true;
				else
					bNumSerie.Enabled = false;
			}
			catch (Exception ex) { ex.ToString(); }
		}

		private void RefreshMsg(string _id)
		{
			MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
			MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

			taMsg.SelectByID(dtMsg, Convert.ToInt32(_id));
			foreach (DataRow dr in dtMsg)
			{
				txtIdMsg.Text = dr["IdError"].ToString();
				txtMsg.Text = dr["ErrorMsg"].ToString();
			}
		}

		private void RefreshUserInfo(string _login)
		{
			MINTDataSetTableAdapters.USERSTableAdapter taUser = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
			MINTDataSet.USERSDataTable dtUser = new MINTDataSet.USERSDataTable();
			MINTDataSetTableAdapters.GROUPESTableAdapter taGroupe = new Project_Mint.MINTDataSetTableAdapters.GROUPESTableAdapter();
			MINTDataSet.GROUPESDataTable dtGroupe = new MINTDataSet.GROUPESDataTable();

			taUser.FillBy(dtUser, _login);
			foreach (DataRow dr in dtUser)
			{
				TxtUserName.Text = dr["Login"].ToString();
				txtPass.Text = dr["Password"].ToString();
				txtOldNameUser.Text = dr["Login"].ToString();

				int groupId = Convert.ToInt32(dr["GroupesID"]);

				rbAdmin.Checked = false;
				rbManager.Checked = false;
				rbOperator.Checked = false;

				if (groupId == 1)
					rbAdmin.Checked = true;
				else if (groupId == 2)
					rbManager.Checked = true;
				else if (groupId == 3)
					rbOperator.Checked = true;
			}
		}

		private void ListUser_SelectedIndexChanged(object sender, EventArgs e)
		{
			RefreshUserInfo(ListUser.SelectedItem.ToString());
		}

		private void BAjouterUser_Click(object sender, EventArgs e)
		{
			MINTDataSetTableAdapters.USERSTableAdapter taUser = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
			MINTDataSet.USERSDataTable dtUser = new MINTDataSet.USERSDataTable();

			taUser.Fill(dtUser);

			//if (UserExist().Equals(false))
			//{
			/* DSO
                int group = 0;
                if (rbOperator.Checked.Equals(true))
                    group = 9;
                if (rbManager.Checked.Equals(true))
                    group = 7;
                if (rbAdmin.Checked.Equals(true))
                    group = 1;
             * */
			//taUser.Insert(TxtUserName.Text, txtPass.Text, cbbStatus.Text, group);

			string Status = "ACTIVATED";
			if (cbbStatusUser.Text.StartsWith("D", StringComparison.OrdinalIgnoreCase))
			{
				Status = "DISABLED";
			}
			int group = 0;

			if (rbAdmin.Checked)
				group = 1;
			else if (rbManager.Checked)
				group = 2;
			else if (rbOperator.Checked)
				group = 3;
			else
			{
				MessageBox.Show(
					"Selecione um grupo para o usuário.",
					"Informação",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);

				return;
			}

			DataRow[] dr = dtUser.Select("Login LIKE 'A_MODIFIER%'");
			taUser.Insert("A_MODIFIER_" + (dr.Count() + 1).ToString(),"CMI",Status,group);
			MessageBox.Show(RM.GetString("AddUser"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			RefreshUserTab();

		}

		private bool UserExist()
		{
			MINTDataSetTableAdapters.USERSTableAdapter taUser = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
			MINTDataSet.USERSDataTable dtUser = new MINTDataSet.USERSDataTable();
			bool found = false;

			taUser.Fill(dtUser);
			foreach (DataRow dr in dtUser)
			{
				if (dr["Login"].ToString().Equals(TxtUserName.Text))
				{
					found = true;
					break;
				}
			}

			return found;
		}

		private void BModifierUser_Click(object sender, EventArgs e)
		{
			try
			{


				if (txtOldNameUser.Text.ToUpper() == "ADMIN")
				{
					MessageBox.Show(RM.GetString("msgChangeAdmin"));
					return;
				}
				MINTDataSetTableAdapters.USERSTableAdapter taUser = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
				MINTDataSet.USERSDataTable dtUser = new MINTDataSet.USERSDataTable();
				MINTDataSetTableAdapters.GROUPESTableAdapter taGroupe = new Project_Mint.MINTDataSetTableAdapters.GROUPESTableAdapter();
				MINTDataSet.GROUPESDataTable dtGroupe = new MINTDataSet.GROUPESDataTable();

					int group = 0;

					if (rbAdmin.Checked)
						group = 1;
					else if (rbManager.Checked)
						group = 2;
					else if (rbOperator.Checked)
						group = 3;
					else
					{
						MessageBox.Show(
							"Selecione um grupo para o usuário.",
							"Informação",
							MessageBoxButtons.OK,
							MessageBoxIcon.Warning
						);

						return;
					}

				taUser.Fill(dtUser);

				if (txtOldNameUser.Text != TxtUserName.Text)
					if (dtUser.Select("Login = '" + TxtUserName.Text + "'").Count() > 0)
					{
						MessageBox.Show(RM.GetString("UserExistDesactive"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
						RefreshUserInfo(ListUser.SelectedItem.ToString());
						return;
					}

				string Status = "ACTIVATED";
				if (cbbStatusUser.Text.StartsWith("D", StringComparison.OrdinalIgnoreCase))
				{
					Status = "DISABLED";
				}
				taUser.UpdateAll1(TxtUserName.Text, txtPass.Text, Status, group, txtOldNameUser.Text);
				MessageBox.Show(RM.GetString("ChangeUser"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);


				//Refresh du datagrid


				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Modification User", "");
				//}
				RefreshUserTab();
			}
			catch (Exception ex) { MessageBox.Show(ex.ToString()); }
		}

		private void BSupprimerUser_Click(object sender, EventArgs e)
		{
			try
			{
				if (TxtUserName.Text.ToUpper() == "ADMIN")
				{
					MessageBox.Show(RM.GetString("msgChangeAdmin"));
					return;
				}
				if (TxtUserName.Text == currentUser.Login)
				{
					MessageBox.Show(RM.GetString("MsgDelCurUser"));
					return;
				}
				FenPrincipal.FlagChangeEvent = true;
				MINTDataSetTableAdapters.USERSTableAdapter taUser = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
				MINTDataSet.USERSDataTable dtUser = new MINTDataSet.USERSDataTable();

				int group = 0;
				if (rbOperator.Checked.Equals(true))
					group = 9;
				if (rbManager.Checked.Equals(true))
					group = 7;
				if (rbAdmin.Checked.Equals(true))
					group = 1;

				if (TxtUserName.Text != "A MODIFIER")
				{
					taUser.UpdateQueryNotlog("DISABLED", group, TxtUserName.Text);
					MessageBox.Show(RM.GetString("DelUser"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{

				}


				//Refresh du datagrid


				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "D�sactivation User", "");
				//}
				RefreshUserTab();
			}
			catch (Exception ex) { MessageBox.Show(ex.ToString()); }
		}

		private void RefreshGroupTab()
		{
			MINTDataSetTableAdapters.GROUPESTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUPESTableAdapter();
			MINTDataSet.GROUPESDataTable dtGroup = new MINTDataSet.GROUPESDataTable();

			ListGroup.Items.Clear();
			taGroup.Fill(dtGroup);
			foreach (DataRow dr in dtGroup)
			{
				ListGroup.Items.Add(dr["GroupeName"].ToString());
			}
			if (ListGroup.Items.Count > 0)
				ListGroup.SelectedIndex = 0;
		}

		private void RefreshInfoGroup(string _groupName)
		{
			MINTDataSetTableAdapters.GROUPESTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUPESTableAdapter();
			MINTDataSet.GROUPESDataTable dtGroup = new MINTDataSet.GROUPESDataTable();
			MINTDataSetTableAdapters.USER_RIGHTTableAdapter taUserRight = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
			MINTDataSet.USER_RIGHTDataTable dtUserRight = new MINTDataSet.USER_RIGHTDataTable();

			taGroup.SelectByName(dtGroup, _groupName);
			foreach (DataRow dr in dtGroup)
			{
				TxtGroupeID.Text = dr["GroupeID"].ToString();
				TxtGroupName.Text = dr["GroupeName"].ToString();

				//Remplir les combobox
				dtUserRight = taUserRight.GetDataBy1(Convert.ToInt32(TxtGroupeID.Text));
				foreach (DataRow dr2 in dtUserRight)
				{
					SetCbbRight(dr2, cbbConsultMachine);
				}
			}
		}

		private void SetCbbRight(DataRow dr, ComboBox cbb)
		{
			int cpt = 0;

			List<string> rightsList = new List<string>//Liste des champs de la base de donn�e
            {
				"MachConsult","MachAjout","MachSuppr","MachModif","CompConsult","CompAjout","CompSuppr","CompModif",
				"GroupeConsult","GroupeAjout","GroupeSuppr","GroupeModif",
				"NippleConsult","NippleAjout","NippleSuppr","NippleModif","ConfigSite","Import","Export","Backup",
				"Restore","PlanConsult","PlanAjout","PlanSuppr","PlanModif","RappConsult","ModLoadData","ModTranfert",
				"ModCalib","ModSynch","ModDelTag","ModBootLoader"
			};

			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultMachine,cbbAjoutMachine,cbbSuppMachine,cbbModifMachine,cbbConsultComposant,cbbAjoutComposant,cbbSupprComposant,cbbModifComposant,
				cbbConsultRoute,cbbAjoutRoute,cbbSupprRoute,cbbModifRoute,cbbConsultTransponder,cbbAjoutTransponder,
				cbbSupprTransponder,cbbModifTransponder,cbbConfigSite,cbbImport,cbbExport,cbbBackup,cbbRestore,
				cbbConsultPlanif,cbbAjoutPlanif,cbbSupprPlanif,cbbModifPlanif,cbbConsultRapport,cbbLoadData,cbbTransfertData,cbbCalib,cbbSynchro,cbbDelTag,cbbBootloader
			};


			foreach (string rights in rightsList)
			{
				if (dr[rights].ToString().Equals("True"))
					cbbList.ElementAt(cpt).Text = "YES";
				else
					cbbList.ElementAt(cpt).Text = "NO";
				cpt += 1;
			}
		}

		private void bActiverConfig_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultMachine,cbbAjoutMachine,cbbSuppMachine,cbbModifMachine,cbbConsultComposant,cbbAjoutComposant,cbbSupprComposant,cbbModifComposant,
				cbbConsultRoute,cbbAjoutRoute,cbbSupprRoute,cbbModifRoute,cbbConsultTransponder,cbbAjoutTransponder,
				cbbSupprTransponder,cbbModifTransponder
			};
			SetYesToCbb(cbbList);
		}

		private void SetNoToCbb(List<ComboBox> cbbList)
		{
			foreach (ComboBox cbb in cbbList)
			{
				cbb.Text = "NO";
			}
		}

		private void SetYesToCbb(List<ComboBox> cbbList)
		{
			foreach (ComboBox cbb in cbbList)
			{
				cbb.Text = "YES";
			}
		}

		private void bDesactiveConfig_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultMachine,cbbAjoutMachine,cbbSuppMachine,cbbModifMachine,cbbConsultComposant,cbbAjoutComposant,cbbSupprComposant,cbbModifComposant,
				cbbConsultRoute,cbbAjoutRoute,cbbSupprRoute,cbbModifRoute,cbbConsultTransponder,cbbAjoutTransponder,
				cbbSupprTransponder,cbbModifTransponder
			};
			SetNoToCbb(cbbList);
		}

		private void bAdminActive_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConfigSite,cbbImport,cbbExport,cbbBackup,cbbRestore
			};
			SetYesToCbb(cbbList);
		}

		private void bAdminDesactive_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConfigSite,cbbImport,cbbExport,cbbBackup,cbbRestore
			};
			SetNoToCbb(cbbList);
		}

		private void bPlannifActive_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultPlanif,cbbAjoutPlanif,cbbSupprPlanif,cbbModifPlanif
			};
			SetYesToCbb(cbbList);
		}

		private void bPlannifDesactive_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultPlanif,cbbAjoutPlanif,cbbSupprPlanif,cbbModifPlanif
			};
			SetNoToCbb(cbbList);
		}

		private void bRapportActive_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultRapport
			};
			SetYesToCbb(cbbList);
		}

		private void bRapportDesactive_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbConsultRapport
			};
			SetNoToCbb(cbbList);
		}

		private void button3_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			if (TxtGroupName.Text != "")
			{
				MINTDataSetTableAdapters.USER_RIGHTTableAdapter taUserRight = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
				MINTDataSetTableAdapters.GROUPESTableAdapter taGroupe = new Project_Mint.MINTDataSetTableAdapters.GROUPESTableAdapter();
				MINTDataSet.GROUPESDataTable dtGroupe = new MINTDataSet.GROUPESDataTable();
				taGroupe.UpdateQuery(TxtGroupName.Text, Int32.Parse(TxtGroupeID.Text));
				taUserRight.UpdateQuery(cbbConsultMachine.Text == "YES" ? true : false, cbbAjoutMachine.Text == "YES" ? true : false, cbbSuppMachine.Text == "YES" ? true : false, cbbModifMachine.Text == "YES" ? true : false,
					 cbbConsultComposant.Text == "YES" ? true : false, cbbAjoutComposant.Text == "YES" ? true : false, cbbSupprComposant.Text == "YES" ? true : false, cbbModifComposant.Text == "YES" ? true : false, cbbConsultRoute.Text == "YES" ? true : false, cbbAjoutRoute.Text == "YES" ? true : false, cbbSupprRoute.Text == "YES" ? true : false,
					cbbModifRoute.Text == "YES" ? true : false, cbbConsultTransponder.Text == "YES" ? true : false, cbbAjoutTransponder.Text == "YES" ? true : false, cbbSupprTransponder.Text == "YES" ? true : false, cbbModifTransponder.Text == "YES" ? true : false, cbbConfigSite.Text == "YES" ? true : false,
					cbbImport.Text == "YES" ? true : false, cbbExport.Text == "YES" ? true : false, cbbBackup.Text == "YES" ? true : false, cbbRestore.Text == "YES" ? true : false, cbbConfigSite.Text == "YES" ? true : false, cbbConsultPlanif.Text == "YES" ? true : false, cbbAjoutPlanif.Text == "YES" ? true : false, cbbSupprPlanif.Text == "YES" ? true : false, cbbModifPlanif.Text == "YES" ? true : false, cbbConsultRapport.Text == "YES" ? true : false,
					cbbLoadData.Text == "YES" ? true : false, cbbTransfertData.Text == "YES" ? true : false, cbbCalib.Text == "YES" ? true : false, cbbSynchro.Text == "YES" ? true : false, cbbDelTag.Text == "YES" ? true : false, Convert.ToInt32(TxtGroupeID.Text));

				//Refresh du datagrid
				MessageBox.Show(RM.GetString("ChangeGroup"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Modification groupe", "");
				//}
				RefreshGroupTab();
			}
			else
				MessageBox.Show(RM.GetString("CompleteField"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void button4_Click(object sender, EventArgs e)
		{
			RefreshGroupTab();
		}

		private void SetBackColorToCbb(ComboBox cbb)
		{
			if (cbb.Text.Equals("YES"))
				cbb.BackColor = Color.Green;
			else
				cbb.BackColor = Color.Red;
		}

		private void ListGroup_SelectedIndexChanged(object sender, EventArgs e)
		{
			RefreshInfoGroup(ListGroup.SelectedItem.ToString());
		}

		#region cbb_SelectedIndexChanged
		private void cbbConsultMachine_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConsultMachine);
		}

		private void cbbAjoutMachine_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbAjoutMachine);
		}

		private void cbbSuppMachine_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbSuppMachine);
		}

		private void cbbModifMachine_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbModifMachine);
		}

		private void cbbConsultComposant_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConsultComposant);
		}

		private void cbbAjoutComposant_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbAjoutComposant);
		}

		private void cbbSupprComposant_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbSupprComposant);
		}

		private void cbbModifComposant_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbModifComposant);
		}

		private void cbbConsultTransponder_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConsultTransponder);
		}

		private void cbbAjoutTransponder_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbAjoutTransponder);
		}

		private void cbbSupprTransponder_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbSupprTransponder);
		}

		private void cbbModifTransponder_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbModifTransponder);
		}

		private void cbbConsultRoute_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConsultRoute);
		}

		private void cbbAjoutRoute_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbAjoutRoute);
		}

		private void cbbSupprRoute_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbSupprRoute);
		}

		private void cbbModifRoute_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbModifRoute);
		}


		private void cbbPassword_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConfigSite);
		}

		private void cbbConsultPlanif_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConsultPlanif);
		}

		private void cbbAjoutPlanif_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbAjoutPlanif);
		}

		private void cbbSupprPlanif_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbSupprPlanif);
		}

		private void cbbModifPlanif_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbModifPlanif);
		}

		private void cbbConsultRapport_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbConsultRapport);
		}
		#endregion

		private void RefreshLubrifiantTab()
		{
			MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
			MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();

			ListLub.Items.Clear();
			taLub.Fill(dtLub);
			foreach (DataRow dr in dtLub)
			{
				ListLub.Items.Add(dr["LubricantName"].ToString());
			}
			if (ListLub.Items.Count > 0)
				ListLub.SelectedIndex = 0;
		}

		private void RefreshLubricatorTab()
		{
			MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
			MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();

			listGraisseurs.Items.Clear();
			taGraisseur.Fill(dtGraisseur);
			foreach (DataRow dr in dtGraisseur)
			{
				listGraisseurs.Items.Add(dr["LubricatorName"].ToString());
			}
			if (listGraisseurs.Items.Count > 0)
				listGraisseurs.SelectedIndex = 0;
		}

		private void RefreshInfoLub(string _LubName)
		{
			MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
			MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();

			taLub.SelectByName(dtLub, _LubName);
			foreach (DataRow dr in dtLub)
			{
				TxtIdLub.Text = dr["LubricantID"].ToString();
				TxtNomLub.Text = dr["LubricantName"].ToString();
				txtDensity.Text = dr["LubricantDensity"].ToString();
				TxtReplace.Text = "";
			}
		}

		private void RefreshInfoGraisseur(string _LubricatorName)
		{
			MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
			MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();

			taGraisseur.FillBy(dtGraisseur, _LubricatorName);
			foreach (DataRow dr in dtGraisseur)
			{
				txtIdGraisseur.Text = dr["IdLubricator"].ToString();
				textGraisseurName.Text = dr["LubricatorName"].ToString();
				txtRFIDGraisseur.Text = dr["RFID"].ToString();
			}
		}

		private string NormalizeLubricatorRfid(string value)
		{
			return (value ?? string.Empty).Trim().Replace(" ", string.Empty).Replace("-", string.Empty).ToUpperInvariant();
		}

		private bool IsNewModuleRfid(string value)
		{
			value = NormalizeLubricatorRfid(value);
			if (value.Length != 10)
				return false;
			foreach (char c in value)
			{
				if (!Uri.IsHexDigit(c))
					return false;
			}
			return true;
		}

		private string GenerateLubricatorRfid(int idLubricator)
		{
			long value = 0x6000000000L + Math.Max(0, idLubricator);
			return value.ToString("X10");
		}

		private int SelectLastLubricatorId()
		{
			using (SqlConnection connection = new SqlConnection(Project_Mint.Properties.Settings.Default.MINTConnectionString))
			using (SqlCommand command = new SqlCommand("SELECT ISNULL(MAX(IdLubricator), 0) FROM LUBRICATOR", connection))
			{
				connection.Open();
				return Convert.ToInt32(command.ExecuteScalar());
			}
		}

		private void UpdateLubricatorRfid(string rfid, int idLubricator)
		{
			using (SqlConnection connection = new SqlConnection(Project_Mint.Properties.Settings.Default.MINTConnectionString))
			using (SqlCommand command = new SqlCommand("UPDATE LUBRICATOR SET RFID = @RFID WHERE IdLubricator = @ID", connection))
			{
				command.Parameters.Add("@RFID", SqlDbType.NVarChar, 50).Value = (object)rfid ?? DBNull.Value;
				command.Parameters.Add("@ID", SqlDbType.Int).Value = idLubricator;
				connection.Open();
				command.ExecuteNonQuery();
			}
		}

		private void bAddLub_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			//if (TxtNomLub.Text != "")
			//{
			MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLubrifiant = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
			MINTDataSet.LUBRICANTSDataTable dtLubrifiant = new MINTDataSet.LUBRICANTSDataTable();
			//taLubrifiant.Insert(TxtNomLub.Text, "ACTIVATED");
			taLubrifiant.Insert("A MODIFIER", "ACTIVATED", 0.9);
			MessageBox.Show(RM.GetString("AddLub"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Ajout lubrifiant", "");
			//}
			RefreshLubrifiantTab();
			//}
			//else
			//    MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString("Information"));
		}

		private void ListLub_SelectedIndexChanged(object sender, EventArgs e)
		{
			RefreshInfoLub(ListLub.SelectedItem.ToString());
		}

		private void bModifLub_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			try
			{
				if (TxtNomLub.Text != "")
				{
					// KPU 17-11-2016 V�rifier si i lexiste d�j� 
					MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLubrifiant = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
					MINTDataSet.LUBRICANTSDataTable dtLubrifiant = new MINTDataSet.LUBRICANTSDataTable();

					dtLubrifiant = taLubrifiant.SelectAll();
					DataRow[] dtRowLub = dtLubrifiant.Select();
					//On v�rifie si il existe deja
					bool trouve = false;
					foreach (MINTDataSet.LUBRICANTSRow row in dtRowLub)
					{
						if (row.LubricantName == TxtNomLub.Text && row.LubricantID != Convert.ToInt32(TxtIdLub.Text))
							trouve = true;
					}

					if (trouve == false)
					{

						taLubrifiant.UpdateQuery(TxtNomLub.Text, Convert.ToDouble(txtDensity.Text), Int32.Parse(TxtIdLub.Text));

						MessageBox.Show(RM.GetString("ChangeLub"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
						//Ecrire dans la table log si le parametre est activ�
						//if (FenPrincipal.logStatus.Equals("True"))
						//{
						//    FonctionGlobale fct = new FonctionGlobale();
						//    fct.WriteLog(CurrentUser, "Modification lubrifiant", "");
						//}
						RefreshLubrifiantTab();
					}
					else
						MessageBox.Show(RM.GetString("DoublonLubrifiant"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				else
					MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("MsgPleaseDensity"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}

		private void bDeleteLub_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLubrifiant = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
			MINTDataSet.LUBRICANTSDataTable dtLubrifiant = new MINTDataSet.LUBRICANTSDataTable();
			taLubrifiant.UpdateStatus("DISABLED", Int32.Parse(TxtIdLub.Text));

			MessageBox.Show(RM.GetString("DelLub"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Suppression lubrifiant", "");
			//}
			RefreshLubrifiantTab();
		}

		private void BRemplaceLub_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			DialogResult reply = MessageBox.Show(RM.GetString("ReplaceLubQuestion"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			int tmpid = 0;

			if (reply == DialogResult.Yes)
			{
				//Tester les champs vide
				if (TxtNomLub.Text != "" && TxtReplace.Text != "")
				{
					MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLubrifiant = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
					MINTDataSet.LUBRICANTSDataTable dtLubrifiant = new MINTDataSet.LUBRICANTSDataTable();
					MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
					MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
					MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();

					taLubrifiant.Insert(TxtReplace.Text, "ACTIVATED", Convert.ToDouble(txtDensity.Text));
					dtLubrifiant = taLubrifiant.GetDataBy3(TxtReplace.Text);
					foreach (DataRow dr in dtLubrifiant)
					{
						tmpid = Convert.ToInt32(dr["LubricantID"].ToString());
					}
					//Update des points de graissage � remplacer par le nouveau lubrifiant
					taTransponder.UpdateLubrificantID(tmpid, Convert.ToInt32(TxtIdLub.Text));
					taLubrifiant.UpdateStatus("DISABLED", Convert.ToInt32(TxtIdLub.Text));
					taModule.UpdateQuery(tmpid, Convert.ToInt32(TxtIdLub.Text));
					MessageBox.Show(RM.GetString("ReplaceLub"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

					//Ecrire dans la table log si le parametre est activ�
					//if (FenPrincipal.logStatus.Equals("True"))
					//{
					//    FonctionGlobale fct = new FonctionGlobale();
					//    fct.WriteLog(CurrentUser, "Remplacer lubrifiant", "");
					//}
					RefreshLubrifiantTab();
				}
				else
					MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void RefreshNippleTab()
		{
			try
			{
				MINTDataSetTableAdapters.NIPPLESTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
				MINTDataSet.NIPPLESDataTable dtNipple = new MINTDataSet.NIPPLESDataTable();

				ListNipple.Items.Clear();
				taNipple.Fill(dtNipple);
				foreach (DataRow dr in dtNipple)
				{
					ListNipple.Items.Add(dr["ImgPath"].ToString());
				}
				if (ListNipple.Items.Count > 0)
					ListNipple.SelectedIndex = 0;
			}
			catch (Exception ex)
			{ ex.ToString(); MessageBox.Show(RM.GetString("MsgImgNotfound"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}

		private void RefreshInfoNipple(string _NipplePath)
		{
			try
			{
				pbImg.Image = Image.FromFile(_NipplePath);
			}
			catch (Exception ex)
			{
				ex.ToString();
				MessageBox.Show(RM.GetString("MsgImgNotfound"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ListNipple_SelectedIndexChanged(object sender, EventArgs e)
		{
			RefreshInfoNipple(ListNipple.SelectedItem.ToString());
		}

		private void bAddNipple_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			MINTDataSetTableAdapters.NIPPLESTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
			MINTDataSet.NIPPLESDataTable dtNipple = new MINTDataSet.NIPPLESDataTable();

			OfdImg.InitialDirectory = "C:";
			OfdImg.Title = RM.GetString("AddNipple");
			OfdImg.FileName = "";
			OfdImg.Filter = "JPEG Images|*.jpg|GIF Images|*.gif|BITMAPS|*.bmp|PNG|*.png";

			if (OfdImg.ShowDialog() == DialogResult.OK)
			{
				taNipple.Insert(OfdImg.FileName);
				RefreshNippleTab();
				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Ajout graisseur", "");
				//}
			}
		}

		private void bDelNipple_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			DialogResult reply = MessageBox.Show(RM.GetString("DelNippleQuestion"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (reply == DialogResult.Yes)
			{
				MINTDataSetTableAdapters.NIPPLESTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
				MINTDataSet.NIPPLESDataTable dtNipple = new MINTDataSet.NIPPLESDataTable();

				taNipple.DeleteFromPath(ListNipple.SelectedItem.ToString());
				RefreshNippleTab();

				MessageBox.Show(RM.GetString("DelNipple"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Suppression graisseur", "");
				//}
			}
		}

		private void listModule_SelectedIndexChanged(object sender, EventArgs e)
		{
			string[] split = listModule.SelectedItem.ToString().Split('-');
			RefreshModule(split[0].ToString());
		}

		private void bAdd_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			if (txtNomModule.Text != "")
			{
				MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
				MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();
				//taModule.Insert(txtNomModule.Text, Convert.ToInt32(cbbLub.SelectedValue.ToString()), Convert.ToInt32(cbbNipple.Text), "ACTIVATED", txtNumSerie.Text, Convert.ToInt64(txtVolum.Text), Convert.ToInt64(txtADCPressNull.Text), Convert.ToInt64(txtADCPressRef.Text), Convert.ToInt64(txtPressRef.Text));
				taModule.Insert("A MODIFIER", Convert.ToInt32(cbbLub.SelectedValue.ToString()), 1, "ACTIVATED", "", 655, 0, 4095, 70000, DateTime.Now);

				MessageBox.Show(RM.GetString("AddModule"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Ajout Module", "");
				//}
				RefreshModuleTab();
			}
			else
				MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")));
		}

		private void bModif_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			if (FenPrincipal.IsNumeric(txtIdModule.Text) == false)
			{
				MessageBox.Show("Selecione um m�dulo existente ou adicione um novo", RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else if (string.IsNullOrEmpty(txtNomModule.Text))
			{
				MessageBox.Show("Nome do m�dulo obrigat�rio", RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtNomModule.Focus();
			}
			else if (string.IsNullOrEmpty(cbbLub.SelectedValue.ToString()))
			{
				MessageBox.Show("Lubrificante obrigat�rio", RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
				cbbLub.Focus();
			}
			//Convert.ToInt64(txtVolum.Text), Convert.ToInt64(txtADCPressNull.Text), Convert.ToInt64(txtADCPressRef.Text), Convert.ToInt64(txtPressRef.Text)
			else if (!(FenPrincipal.IsNumeric(txtVolum.Text) && FenPrincipal.IsNumeric(txtADCPressNull.Text) && FenPrincipal.IsNumeric(txtADCPressRef.Text) && FenPrincipal.IsNumeric(txtPressRef.Text)))
			{
				MessageBox.Show("Os campos num�ricos s�o obrigat�rios e preenchidos com valores inteiros", RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else
			{
				MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
				MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();

				taModule.UpdateFromId(txtNomModule.Text, Convert.ToInt32(cbbLub.SelectedValue.ToString()), 1, "ACTIVATED", txtNumSerie.Text, Convert.ToInt64(txtVolum.Text), Convert.ToInt64(txtADCPressNull.Text), Convert.ToInt64(txtADCPressRef.Text), Convert.ToInt64(txtPressRef.Text), Convert.ToInt32(txtIdModule.Text));

				MessageBox.Show(RM.GetString("ChangeLub"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Modification Module", "");
				//}
				RefreshModuleTab();
			}
			//else
			//	MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void bDel_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
			MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();

			taModule.UpdateStatus("DISABLED", Convert.ToInt32(txtIdModule.Text));

			MessageBox.Show(RM.GetString("DelModule"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Suppression Module", "");
			//}
			RefreshModuleTab();
		}

		private void ListMsg_SelectedIndexChanged(object sender, EventArgs e)
		{
			string[] split = ListMsg.SelectedItem.ToString().Split('-');
			RefreshMsg(split[0].ToString());
		}

		private void bAjoutMsg_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			//if (txtMsg.Text != "")
			//{
			MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
			MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

			//taMsg.Insert(txtMsg.Text);
			taMsg.Insert("A MODIFIER");
			MessageBox.Show(RM.GetString("AddMsg"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Ajout message erreur", "");
			//}
			RefreshMsgTab();
			//}
			//else
			//    MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString("Information"));
		}

		private void bModifMsg_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			if (txtMsg.Text != "")
			{
				MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
				MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

				taMsg.UpdateFromID(txtMsg.Text, Convert.ToInt32(txtIdMsg.Text));

				MessageBox.Show(RM.GetString("ChangeMsg"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Modification message erreur", "");
				//}
				RefreshMsgTab();
			}
			else
				MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void bDesMsg_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
			MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

			taMsg.DeleteFromID(Convert.ToInt32(txtIdMsg.Text));

			MessageBox.Show(RM.GetString("DelMsg"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Suppression message erreur", "");
			//}
			RefreshMsgTab();
		}

		private void Startup()
		{
}

		private void button1_Click(object sender, EventArgs e)
		{
			byte[] tmp = null;
			byte[] data4 = new byte[4];

			if (txtNumSerie.Text.Equals(""))
			{
				if (TryApplyNewModuleIpFromText() && NewModuleConnected())
				{
					if (CheckSerialNumber(NEW_MODULE_SERIAL).Equals(false))
					{
						txtNumSerie.Text = NEW_MODULE_SERIAL.ToString();
						if (string.IsNullOrWhiteSpace(txtNomModule.Text) || txtNomModule.Text.Equals("A MODIFIER"))
							txtNomModule.Text = Project_Mint.Data.UiTranslation.Text("Modulo novo", "Módulo novo");
					}
					else
					{
						MessageBox.Show(RM.GetString("ModuleExist"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					return;
				}

				frmMy = this;
				Startup();
				if (ModuleConnected().Equals(true))
				{
					ListBuffer.Clear();
					SendPaquet1();
					Thread.Sleep(100);
					if (ListBuffer.Count > 0)
					{
						tmp = ListBuffer[0];
						//data4[0] = tmp[4];
						//data4[1] = tmp[5];
						//data4[2] = tmp[6];
						//data4[3] = tmp[7];
						string hexValue = tmp[4].ToString("X") + tmp[5].ToString("X") + tmp[6].ToString("X") + tmp[7].ToString("X");
						//hexValue = data4[0].ToString() + data4[1].ToString() + data4[2].ToString() + data4[3].ToString();
						int decValue = int.Parse(hexValue, System.Globalization.NumberStyles.HexNumber);
						//int Num= ConvertByteTab4ToInt(data4);
						if (CheckSerialNumber(decValue).Equals(false))
							txtNumSerie.Text = decValue.ToString();
						else
							MessageBox.Show(RM.GetString("ModuleExist"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					ResetModule();
				}
				else
					MessageBox.Show(RM.GetString("ModuleNotConnected"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else
				MessageBox.Show(RM.GetString("SerialNumberExist"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private bool CheckSerialNumber(int num)
		{
			MINTDataSetTableAdapters.MODULETableAdapter taModule = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
			MINTDataSet.MODULEDataTable dtModule = new MINTDataSet.MODULEDataTable();
			bool found = false;

			taModule.Fill(dtModule);
			foreach (DataRow dr in dtModule)
			{
				if (dr["NumSerie"].ToString().Equals(num.ToString()))
				{
					found = true;
					break;
				}
			}

			return found;
		}

		private void ResetModule()
		{
			bool check = false;
			check = Paquet6(0x01);
		}

		#region paquet 6
		private byte[] Write_Paquet6(byte b)
		{
			byte[] tab = new byte[2];

			tab[0] = 6;
			tab[1] = b;

			return tab;
		}

		private void SendPaquet6(byte b)
		{
}

		private void ReadPaquet6()
		{
}

		private void GetRcvPaquet6(IAsyncResult ar)
		{
			UInt32 bytesRead = 0;
			System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
			Byte[] receivedDataBuffer;
			Boolean success = false;

			try
			{
				receivedDataBuffer = null;
				ReadFromDeviceDelegate deleg =
					((ReadFromDeviceDelegate)(ar.AsyncState));

				deleg.EndInvoke
					(ref receivedDataBuffer,
					ref bytesRead,
					ref success, ar);

				if ((ar.IsCompleted && success))
				{
					//MyMarshalToForm("Comment", "Data received via bulk transfer.");

					ListBuffer.Add(receivedDataBuffer);
				}
				else
				{
					//MyMarshalToForm("Comment", "The attempt to read bulk data has failed.");
					myDeviceDetected = false;
				}
			}
			catch (Exception ex)
			{
				ex.ToString();
				//MessageBox.Show(ex.ToString());
				throw;
			}
		}

		private bool Paquet6(byte b)
		{
			//bool check = false;
			//byte[] tmp = null;
			ListBuffer = new List<byte[]>();
			SendPaquet6(b);
			//Thread.Sleep(200);
			//if (ListBuffer.Count > 0)
			//{
			//    tmp = ListBuffer[0];
			//    if (tmp[0].Equals(6))
			//        check = true;
			//    else
			//        MessageBox.Show("Erreur Send paquet 6");
			//}
			return true;
		}
		#endregion

		private delegate bool Find();

		public bool ModuleConnected()
		{
			return NewModuleConnected();
}

		private int ConvertByteTab4ToInt(byte[] tab)
		{
			int nbr = (int)tab[0] * (int)Math.Pow(256, 3);
			nbr = nbr + (int)tab[1] * (int)Math.Sqrt(256);
			nbr = nbr + ((int)tab[2] * (int)256);
			nbr = nbr + (int)tab[3];

			return nbr;
		}

		private bool NewModuleConnected()
		{
			try
			{
				HttpWebRequest request = (HttpWebRequest)WebRequest.Create(NewModuleNetwork.BaseUrl + "getdatas.api");
				request.Method = "GET";
				request.KeepAlive = false;
				request.ProtocolVersion = HttpVersion.Version10;
				request.Timeout = 2000;
				request.ReadWriteTimeout = 2000;
				using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
				{
					return response.StatusCode == HttpStatusCode.OK;
				}
			}
			catch
			{
				return false;
			}
		}

		private Boolean FindMyDevice()
		{
			return false;
}

		private byte[] Write_Paquet1()
		{
			byte[] tab = new byte[1];

			tab[0] = 1;//type


			return tab;
		}

		private void SendPaquet1()
		{
}

		private void ReadPaquet1()
		{
}

		private void GetRcvPaquet1(IAsyncResult ar)
		{
			UInt32 bytesRead = 0;
			System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
			Byte[] receivedDataBuffer;
			Boolean success = false;

			try
			{
				receivedDataBuffer = null;
				ReadFromDeviceDelegate deleg =
					((ReadFromDeviceDelegate)(ar.AsyncState));

				deleg.EndInvoke
					(ref receivedDataBuffer,
					ref bytesRead,
					ref success, ar);

				if ((ar.IsCompleted && success))
				{
					//MyMarshalToForm("Comment", "Data received via bulk transfer.");

					ListBuffer.Add(receivedDataBuffer);
				}
				else
				{
					//MyMarshalToForm("Comment", "The attempt to read bulk data has failed.");
					myDeviceDetected = false;
				}
			}
			catch (Exception ex)
			{
				ex.ToString();
				//MessageBox.Show(ex.ToString());
				throw;
			}
		}


		private void bActiveModule_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbLoadData,cbbTransfertData,cbbCalib,cbbSynchro,cbbDelTag
			};
			SetYesToCbb(cbbList);
		}

		private void bDesactiveModule_Click(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			List<ComboBox> cbbList = new List<ComboBox>//liste des combobox de l interface
            {
				cbbLoadData,cbbTransfertData,cbbCalib,cbbSynchro,cbbDelTag
			};
			SetNoToCbb(cbbList);
		}

		private void cbbImport_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbImport);
		}

		private void cbbExport_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbExport);
		}

		private void cbbBackup_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbBackup);
		}

		private void cbbRestore_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbRestore);
		}

		private void cbbLoadData_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbLoadData);
		}

		private void cbbTransfertData_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbTransfertData);
		}

		private void cbbCalib_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbCalib);
		}

		private void cbbSynchro_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbSynchro);
		}

		private void cbbDelTag_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbDelTag);
		}

		private void bUpdateMod_Click(object sender, EventArgs e)
		{
			Fen.FenBootLoader = new Bootloader(Fen);
			Fen.FenBootLoader.MdiParent = Fen;
			Fen.FenBootLoader.WindowState = FormWindowState.Maximized;
			Fen.FenBootLoader.Show();
			FenPrincipal.listFen.Add("Bootloader");
		}

		private void bAddGraisseur_Click(object sender, EventArgs e)
		{
			MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
			MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();
			MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();

			taGraisseur.Insert("A MODIFIER", "ACTIVATED", "");
			int idLubricator = SelectLastLubricatorId();
			UpdateLubricatorRfid(GenerateLubricatorRfid(idLubricator), idLubricator);
			MessageBox.Show(RM.GetString("AddUser"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Ajout User", "");
			//}
			RefreshLubricatorTab();
			taDateModif.UpdateGraisseurs(DateTime.Now);
		}

		private void bModifGraisseur_Click(object sender, EventArgs e)
		{

			FenPrincipal.FlagChangeEvent = true;
			//Tester les champs vide
			if (textGraisseurName.Text != "")
			{
				MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
				MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();
				MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
				int idLubricator = Int32.Parse(txtIdGraisseur.Text);
				txtRFIDGraisseur.Text = IsNewModuleRfid(txtRFIDGraisseur.Text) ? NormalizeLubricatorRfid(txtRFIDGraisseur.Text) : GenerateLubricatorRfid(idLubricator);
				taGraisseur.UpdateQuery(textGraisseurName.Text, idLubricator);
				UpdateLubricatorRfid(txtRFIDGraisseur.Text, idLubricator);

				//Ecrire dans la table log si le parametre est activ�
				//if (FenPrincipal.logStatus.Equals("True"))
				//{
				//    FonctionGlobale fct = new FonctionGlobale();
				//    fct.WriteLog(CurrentUser, "Modification lubrifiant", "");
				//}
				RefreshLubricatorTab();
				taDateModif.UpdateGraisseurs(DateTime.Now);
			}
			else
				MessageBox.Show(RM.GetString("CompleteFields"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void button3_Click_1(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			MINTDataSetTableAdapters.LUBRICATORTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
			MINTDataSet.LUBRICATORDataTable dtGraisseur = new MINTDataSet.LUBRICATORDataTable();
			MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
			taGraisseur.UpdateStatus("DISABLED", Int32.Parse(txtIdGraisseur.Text));

			//Ecrire dans la table log si le parametre est activ�
			//if (FenPrincipal.logStatus.Equals("True"))
			//{
			//    FonctionGlobale fct = new FonctionGlobale();
			//    fct.WriteLog(CurrentUser, "Suppression graisseur", "");
			//}
			RefreshLubricatorTab();
			taDateModif.UpdateGraisseurs(DateTime.Now);
		}

		private void listGraisseurs_SelectedIndexChanged(object sender, EventArgs e)
		{
			RefreshInfoGraisseur(listGraisseurs.SelectedItem.ToString());
		}

		private void bConvertData_Click(object sender, EventArgs e)
		{
			DialogResult reply = MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Attention, vous allez convertir toutes les quantit�s de graissage! Continuer ?", "Atenção, todas as quantidades de lubrificação serão convertidas! Continuar?"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			try
			{
				if (reply.Equals(DialogResult.Yes))
				{
					MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
					MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransUpdate = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
					MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
					MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
					MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
					MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
					MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

					taTrans.FillBy(dtTrans);
					foreach (DataRow dr in dtTrans)
					{
						if (cbbGreaseUnity.Text.Equals("gr"))
						{
							if (dr["GreaseUnit"].ToString().Equals("cm�"))
							{
								//Convertir cm� en gr
								taLub.SelectByID(dtLub, Convert.ToInt32(dr["LubricantsID"].ToString()));
								double tmp = Convert.ToDouble(dr["GreaseQuantity"].ToString()) * Convert.ToDouble(dtLub[0].LubricantDensity);
								taTransUpdate.UpdateGreaseQtyUnitFromID(Math.Round(tmp, 2), "gr", Convert.ToInt32(dr["TransponderID"].ToString()));
							}
						}
						else
						{
							if (dr["GreaseUnit"].ToString().Equals("gr"))
							{
								//Convertir gr en cm�
								taLub.SelectByID(dtLub, Convert.ToInt32(dr["LubricantsID"].ToString()));
								double tmp2 = Convert.ToDouble(dr["GreaseQuantity"].ToString()) / Convert.ToDouble(dtLub[0].LubricantDensity);
								taTransUpdate.UpdateGreaseQtyUnitFromID(Math.Round(tmp2, 2), "cm�", Convert.ToInt32(dr["TransponderID"].ToString()));
							}
						}
						taConfig.Fill(dtConfig);
						taConfig.UpdateQuery(dtConfig[0].TimeOutLogOut, dtConfig[0].LogStatus, dtConfig[0].LogPath, dtConfig[0].MsgLvl1, dtConfig[0].MsgLvl2, dtConfig[0].MsgLvl3, dtConfig[0].MsgLvl4, dtConfig[0].MsgLvl5, dtConfig[0].Company, dtConfig[0].LanguageUsed, dtConfig[0].MsgDefault, dtConfig[0].TimeOutModule, dtConfig[0].NivMsgSecurite, dtConfig[0].TransfertAllData, cbbGreaseUnity.Text);

					}
					MessageBox.Show(RM.GetString("ReplaceComplete"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorConvert")); }

		}

		private void cbbBootloader_SelectedIndexChanged(object sender, EventArgs e)
		{
			FenPrincipal.FlagChangeEvent = true;
			SetBackColorToCbb(cbbBootloader);
		}

		private void txtMsgDefault_KeyDown(object sender, KeyEventArgs e)
		{
			DialogResult result;
			if (e.Control && e.KeyCode == Keys.D)
			{
				result = MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Attention, vous allez supprimer toutes les donn�es! Poursuivre ?", "Atenção, todos os dados serão excluídos! Continuar?"), Project_Mint.Data.UiTranslation.Text("Suppression", "Exclusão"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result.Equals(DialogResult.Yes))
				{
					try
					{
						MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
						MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
						MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
						MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
						MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter taHistCalib = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
						MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter taHistLub = new Project_Mint.MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter();
						MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHistReport = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
						MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter taHistSearch = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter();
						MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHistSendData = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
						MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
						MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
						MINTDataSetTableAdapters.SCHEDULESTableAdapter taSched = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
						MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
						taBloc.DeleteAll();
						taComp.Deleteall();
						taGroup.DeleteAll();
						taHist.DeleteAll();
						taHistCalib.DeleteAll();
						taHistLub.DeleteAll();
						taHistReport.DeleteAll();
						taHistSearch.DeleteAll();
						taHistSendData.DeleteAll();
						taMach.DeleteAll();
						taPeriod.DeleteAll();
						taSched.DeleteAll();
						taTrans.DeleteAll();
						MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Suppression termin�e...", "Exclusão concluída..."));
					}
					catch (Exception ex) { MessageBox.Show(ex.ToString()); }
				}
			}
		}

		private void txtDensity_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '.')
			{
				e.KeyChar = ',';
			}
		}

		private void txtDensity_Leave(object sender, EventArgs e)
		{
			try
			{
				decimal tmp = Convert.ToDecimal(txtDensity.Text);
			}
			catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorValid"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); txtDensity.Focus(); }

		}

		private void txtTimeOutModule_Leave(object sender, EventArgs e)
		{
			try
			{
				Int32 tmp = Convert.ToInt32(txtTimeOutModule.Text);
				if (Convert.ToInt32(txtTimeOutModule.Text) < 0 || Convert.ToInt32(txtTimeOutModule.Text) > 255)
				{ MessageBox.Show(RM.GetString("ErrorValue"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); txtTimeOutModule.Focus(); }
			}
			catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorValue"), RM.GetString(Project_Mint.Data.UiTranslation.Text("Information", "Informação")), MessageBoxButtons.OK, MessageBoxIcon.Error); txtTimeOutModule.Focus(); }

		}

		private void buttonDebug_Click(object sender, EventArgs e)
		{
			Debug d = new Debug();
			d.ShowDialog();
		}

	}
}







