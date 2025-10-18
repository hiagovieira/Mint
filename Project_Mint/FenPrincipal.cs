using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Project_Mint.Data;
using Excel = Microsoft.Office.Interop.Excel;
using System.Globalization;
using System.IO;
using Microsoft.Office.Interop.Excel;
using System.Threading;
using System.Diagnostics;
using System.IO.Ports;
//using Microsoft.SqlServer.Management.Smo;
using System.Data.SqlClient;
using System.Configuration;
using System.Xml;
using System.Reflection; 

namespace Project_Mint
{
    public partial class FenPrincipal : Form
    {
        #region data
        private static DateTime gTransponderDateDebut;
        public static DateTime TransponderDateDebut
        {
            get { return FenPrincipal.gTransponderDateDebut; }
            set { FenPrincipal.gTransponderDateDebut = value; }
        }

        private static DateTime gTransponderDateFin;
        public static DateTime TransponderDateFin
        {
            get { return FenPrincipal.gTransponderDateFin; }
            set { FenPrincipal.gTransponderDateFin = value; }
        }

        private static bool flagChangeEvent;

        public static bool FlagChangeEvent
        {
            get { return FenPrincipal.flagChangeEvent; }
            set { FenPrincipal.flagChangeEvent = value; }
        }

        public static string logStatus;

        public static string LogStatus
        {
            get { return FenPrincipal.logStatus; }
            set { FenPrincipal.logStatus = value; }
        }

        private static int timeOutValue;

        public static int TimeOutValue
        {
            get { return FenPrincipal.timeOutValue; }
            set { FenPrincipal.timeOutValue = value; }
        }

        Users currentUser = null;

        public Users CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
            }
        }
        public static List<string> listFen;

        public static List<string> ListFen
        {
            get { return listFen; }
            set { listFen = value; }
        }

        public const int constRead = 1;
        public const int constAdd = 2;
        public const int constModif = 3;
        public const int constDel = 4;

        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public Machinery FenMachinery;
        public Components FenComponent;
        public Transponders FenTransponder;
        public GroupTransponder FenGroupTransponder;
        public Planification FenPlanif;
        public TransfertData FenTransfert;
        public Block FenBlock;
        public ChoixActionModule FenChoixModule;
        public Calibration FenCalib;
        public Configurations FenConfig;
        public ReportIndex FenRapport;
        public Statistic FenStat;
        public Search FenSearch;
        public Calendar FenAgenda;
        public BackGround FenBackground;
        public Bootloader FenBootLoader;
        public Thread thr;
        public Thread thrConnection;
        public Analyse FenAnalyse;
        public ReportManuAssociation FenReportManu;

        public SerialPort scanPort;
        private WinUsbDevice myWinUsbDevice = new WinUsbDevice();
        private Boolean myDeviceDetected = false;
        private const String WINUSB_DEMO_GUID_STRING = "{D7904AE3-1693-435c-932D-0EAF8C5FE251}";
        private DeviceManagement myDeviceManagement = new DeviceManagement();
        private String myDevicePathName;
        internal FenPrincipal frmMy;
        private IntPtr deviceNotificationHandle;

        public string titreLigneSection;
        public string titreMachineEquipment;
        public string titreTranspondeur;
        public string titreGroupe;



        public bool debug = false;

        public byte[] dataBuffer;

        private delegate void ReadFromDeviceDelegate
            (Byte pipeID,
            UInt32 bufferLength,
            ref Byte[] buffer,
            ref UInt32 lengthTransferred,
            ref Boolean success);

        private delegate void MarshalToForm(String action, String textToAdd);

        private readonly SynchronizationContext syncContext;

        public string LastNodeSelected;

        Login fenLogin;

        public Login FenLogin
        {
            get { return fenLogin; }
            set { fenLogin = value; }
        }

        TreeNode OldNodePos;
        #endregion

        public FenPrincipal()
        {
            InitializeComponent();

            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            string version = fvi.FileVersion;
            LVersion.Text = "Version : "  + version;
            
        }

        public FenPrincipal(Users u,Login _login)
        {

            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig= new MINTDataSet.CONFIGDataTable();
            FenLogin = _login;
            LastNodeSelected = string.Empty;
            RM = new System.Resources.ResourceManager("Project_Mint.FenPrincipal", typeof(FenPrincipal).Assembly);
            FonctionGlobale fct = new FonctionGlobale();
            //Creation repertoire
            fct.CreateDirectory();
            OldNodePos = new TreeNode();
            taConfig.Fill(dtConfig);
            InitializeComponent();
            CurrentUser = u;
            this.Text = RM.GetString("MainTitle") + " - " + CurrentUser.Login.ToString() + " " + RM.GetString("MainTitle2");
            foreach (DataRow dr in dtConfig)
            {
                LogStatus = dr["LogStatus"].ToString();
                TimeOutValue = Convert.ToInt32(dr["TimeOutLogOut"].ToString());
            }
            listFen = new List<string>();
            //Ecrire dans la table log si le parametre est activé
            //if (LogStatus.Equals("True"))
            //    fct.WriteLog(CurrentUser, "Login user:"+currentUser.Login.ToString(), "");

            //Start du thread
            this.syncContext = SynchronizationContext.Current;
            thr = new Thread(new ThreadStart(this.LogOutEvent));
            thr.Start();

            frmMy = this;
            Startup();
            ////Start du thread connection module
            //thrConnection = new Thread(new ThreadStart(ThreadTestConnection));
            //thrConnection.Start();

            DetectUserRights();
            this.AfficherTexte();
            //OpenBackGround();
            SetBackGround();

            TransponderDateDebut = DateTime.Now.AddMonths(-1);
            TransponderDateFin = DateTime.Now.AddDays(+1);

            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            string version = fvi.FileVersion;
            LVersion.Text = "Version : "  + version;
        }

        internal void AddNewlyCreatedTransponderUnderBlock(string[] transponderIds, string[] transponderNames, string parentBlockId, string groupId)
        {
            TreeNode[] blockNodes = treeView.Nodes.Find('B' + parentBlockId, true);
            if (blockNodes.Count() > 0)
                for (int i = 0; i < transponderIds.Count(); ++i)
                    AddTransponderNodeToTreeView(blockNodes[0], transponderIds[i], transponderNames[i]);

            blockNodes = treeViewGroup.Nodes.Find('B' + parentBlockId, true);
            foreach (TreeNode blockNodeInGroupView in blockNodes)
            {
                // Add only under the group that is compatible
                TreeNode groupNode = blockNodeInGroupView.Parent.Parent.Parent;
                string parentNodeGroupId = groupNode.Name.Substring(1);

                if (parentNodeGroupId == groupId)
                    for (int i = 0; i < transponderIds.Count(); ++i)
                        AddTransponderNodeToGroupTreeView(blockNodeInGroupView, transponderIds[i], transponderNames[i]);
            }
        }

        internal void RefreshTreeViewGroupAndSelectGroup(string groupId)
        {
            CreateTreeviewGroup();
            TreeNode[] groupNodes = treeViewGroup.Nodes[0].Nodes.Find('G' + groupId, false);
            if (groupNodes.Count() > 0)
                treeViewGroup.SelectedNode = groupNodes[0];
        }

        private void SetBackGround()
        {
            MdiClient ctlMDI;

            // Loop through all of the form's controls looking
            // for the control of type MdiClient.
            foreach (Control ctl in this.Controls)
            {
                try
                {
                    // Attempt to cast the control to type MdiClient.
                    ctlMDI = (MdiClient)ctl;

                    // Set the BackColor of the MdiClient control.
                    ctlMDI.BackColor = this.BackColor;
                }
                catch (InvalidCastException exc)
                {
                    exc.ToString();
                    // Catch and ignore the error if casting failed.
                }
            }
        }

        private void Startup()
        {
            try
            {
                myWinUsbDevice = new WinUsbDevice();
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["MachAjout"].ToString().Equals("False"))
                    testToolStripMenuItem.Enabled = false;
                if (dr["MachSuppr"].ToString().Equals("False"))
                    supprimerComposantToolStripMenuItem.Enabled = false;
                if (dr["CompAjout"].ToString().Equals("False"))
                    ajouterComposantToolStripMenuItem.Enabled = false;
                if (dr["NippleAjout"].ToString().Equals("False"))
                    ajouterGraisseurToolStripMenuItem.Enabled = false;
                if (dr["CompSuppr"].ToString().Equals("False"))
                    supprimerGraisseurToolStripMenuItem.Enabled = false;
                if (dr["NippleSuppr"].ToString().Equals("False"))
                    supprimerGraisseurToolStripMenuItem1.Enabled = false;
                if (dr["NippleAjout"].ToString().Equals("False"))
                    ajouterNippleAuBlocToolStripMenuItem.Enabled = false;
                if (dr["NippleSuppr"].ToString().Equals("False"))
                    supprimerBlocToolStripMenuItem.Enabled = false;
                if (dr["GroupeModif"].ToString().Equals("False"))
                    ajouterMachineAuGroupeToolStripMenuItem.Enabled = false;
                if (dr["GroupeSuppr"].ToString().Equals("False"))
                    supprimerGroupeToolStripMenuItem.Enabled = false;
                if (dr["GroupeAjout"].ToString().Equals("False"))
                    ajouterGroupeToolStripMenuItem.Enabled = false;
                if (dr["GroupeModif"].ToString().Equals("False"))
                    supprimerToolStripMenuItem.Enabled = false;
                if (dr["ConfigSite"].ToString().Equals("False"))
                    configToolStripMenuItem.Enabled = false;
                if (dr["RappConsult"].ToString().Equals("False"))
                    rapportToolStripMenuItem.Enabled = false;
                if (dr["Import"].ToString().Equals("False"))
                {
                    importationDonnéesToolStripMenuItem.Enabled = false;
                    importationSimplifiéeToolStripMenuItem.Enabled = false;
                }
                    if (dr["Export"].ToString().Equals("False"))
                    exportationDeDonnéesToolStripMenuItem.Enabled = false;
                if (dr["Backup"].ToString().Equals("False"))
                    backupBaseDeDonnéesToolStripMenuItem.Enabled = false;
                if (dr["Restore"].ToString().Equals("False"))
                    restaurationBaseDeDonnéesToolStripMenuItem.Enabled = false;
                if (dr["PlanConsult"].ToString().Equals("False"))
                    planificationToolStripMenuItem1.Enabled = false;
                if (dr["PlanConsult"].ToString().Equals("False"))
                    calendarToolStripMenuItem.Enabled = false;

            }
        }

        private void LogOutEvent()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            int cpt = 0, maxTime = 0;
            bool flagTmp=false;

            FlagChangeEvent = false;

            taConfig.Fill(dtConfig);
            foreach (DataRow dr in dtConfig)
            {
                maxTime = Convert.ToInt32(dr["TimeOutLogOut"].ToString());
            }

            while (flagTmp.Equals(false))
            {
                if (FlagChangeEvent.Equals(false))
                {
                    Thread.Sleep(1000);
                    cpt = cpt + 1;
                }
                else
                {
                    cpt = 0;
                    FlagChangeEvent = false;
                }
                if (cpt.Equals(maxTime))
                {
                    this.syncContext.Post(delegate
                    {
                        Warning FenWarning = new Warning();
                        FenWarning.ShowDialog();
                        if (FlagChangeEvent.Equals(false))
                        {
                            this.Close();
                            FenLogin.Show();
                            flagTmp = true;
                        }
                    }, null);
                }
            }
            

        }

        internal void RemoveNodeFromBothTreeViewsByKey(string nodeKey)
        {
            TreeNode[] nodes = treeView.Nodes.Find(nodeKey, true);
            foreach (TreeNode node in nodes)
                node.Remove();
            nodes = treeViewGroup.Nodes.Find(nodeKey, true);
            foreach (TreeNode node in nodes)
                node.Remove();
        }

        private void FenPrincipal_Load(object sender, EventArgs e)
        {
            CreateToolTip();
            CreateTreeview();
            CreateTreeviewGroup();
        }

        private void CreateToolTip()
        {
            this.menuStrip2.Items[0].ToolTipText = RM.GetString("ToolTipFerme");
            this.menuStrip2.Items[1].ToolTipText = RM.GetString("ToolTipConfig");
            this.menuStrip2.Items[2].ToolTipText = RM.GetString("ToolTipGestionDonnee");
            this.menuStrip2.Items[3].ToolTipText = RM.GetString("ToolTipReport");
            this.menuStrip2.Items[4].ToolTipText = RM.GetString("ToolTipStat");
            this.menuStrip2.Items[5].ToolTipText = RM.GetString("ToolTipPlanif");
            this.menuStrip2.Items[6].ToolTipText = RM.GetString("ToolTipAgenda");
            this.menuStrip2.Items[7].ToolTipText = RM.GetString("ToolTipModule");
            this.menuStrip2.Items[8].ToolTipText = RM.GetString("ToolTipRecherche");
            this.menuStrip2.Items[9].ToolTipText = RM.GetString("ToolTipHelp");
        }

        private void paramètreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FlagChangeEvent = true;
            //if (listFen.Contains("Machine"))
            //    MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
            //else
            //{
            //    FenMachinery = new Machinery(currentUser);
            //    FenMachinery.MdiParent = this;
            //    FenMachinery.WindowState = FormWindowState.Maximized;
            //    FenMachinery.Show();
            //    listFen.Add("Machine");
            //}   
        }    

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void planningToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }   
        
        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }

        public void ChangeLangue(string langName)
        {
            bool changementLangue = false;
            switch (langName)
            {
                case "Français":
                    if (System.Threading.Thread.CurrentThread.CurrentUICulture != FrenchCulture)
                        changementLangue = true;
                    System.Threading.Thread.CurrentThread.CurrentUICulture = FrenchCulture;
                    break;
                case "English":
                    if (System.Threading.Thread.CurrentThread.CurrentUICulture != EnglishCulture)
                        changementLangue = true;
                    System.Threading.Thread.CurrentThread.CurrentUICulture = EnglishCulture;
                    break;
                case "Português":
                    if (System.Threading.Thread.CurrentThread.CurrentUICulture != PortugueseCulture)
                        changementLangue = true;
                    System.Threading.Thread.CurrentThread.CurrentUICulture = PortugueseCulture;
                    break;
            }
            this.AfficherTexte();

            if (changementLangue)
            {
                MINTDataSetTableAdapters.DATE_MODIFTableAdapter taDateModif = new Project_Mint.MINTDataSetTableAdapters.DATE_MODIFTableAdapter();
                MINTDataSet.DATE_MODIFDataTable dtDateModif = new MINTDataSet.DATE_MODIFDataTable();
                taDateModif.UpdateString(DateTime.Now);
            }

            if (ListFen.Contains("Machine"))
                FenMachinery.AfficherTexte();
            if (ListFen.Contains("Composant"))
                FenComponent.AfficherTexte();
            if (ListFen.Contains("Transponder"))
                FenTransponder.AfficherTexte();
            if (ListFen.Contains("GroupTransponder"))
                FenGroupTransponder.AfficherTexte();
            if (ListFen.Contains("Config"))
                FenConfig.AfficherTexte();
            if (ListFen.Contains("Planification"))
                FenPlanif.AfficherTexte();
            if (ListFen.Contains("Transfert"))
                FenTransfert.AfficherTexte();
            if (ListFen.Contains("Block"))
                FenBlock.AfficherTexte();
            if (ListFen.Contains("IndexModule"))
                FenChoixModule.AfficherTexte();
            if (ListFen.Contains("Calibration"))
                FenCalib.AfficherTexte();
            if (ListFen.Contains("RapportIndex"))
                FenRapport.AfficherTexte();
            if (ListFen.Contains("Statistic"))
                FenStat.AfficherTexte();
        }

        internal void AddAndSelectNewlyCreatedComponent(string componentId, string componentName, string machineId)
        {
            string nodeKey = 'M' + machineId;
            TreeNode[] machineNodes = treeView.Nodes.Find(nodeKey, true);
            if (machineNodes.Count() > 0)
            {
                TreeNode componentNode = AddComponentNodeToTreeView(machineNodes[0], componentId, componentName);
                treeView.SelectedNode = componentNode;
            }

            /* If this component has been added to a machine which belongs to a group,
             * then add a node under the corresponding machine in group tree view. */
            machineNodes = treeViewGroup.Nodes.Find(nodeKey, true);
            if (machineNodes.Count() > 0)
            {
                TreeNode componentNode = AddComponentNodeToGroupTreeView(machineNodes[0], componentId, componentName);
                treeViewGroup.SelectedNode = componentNode;
            }
        }

        internal void AddAndSelectNewlyCreatedBlock(string blockId, string blockName, string componentId)
        {
            string nodeKey = 'C' + componentId;
            TreeNode[] componentNodes = treeView.Nodes.Find(nodeKey, true);
            if (componentNodes.Count() > 0)
            {
                TreeNode blockNode = AddBlockNodeToTreeView(componentNodes[0], blockId, blockName);
                treeView.SelectedNode = blockNode;
            }

            // No impact on group since a block is always created as belonging to group 0 (=no group)
        }

        internal void AddAndSelectNewlyCreatedTransponder(string transponderId, string transponderName, string componentId, string groupId)
        {
            string nodeKey = 'C' + componentId;
            TreeNode[] componentNodes = treeView.Nodes.Find(nodeKey, true);
            if (componentNodes.Count() > 0)
            {
                TreeNode transponderNode = AddTransponderNodeToTreeView(componentNodes[0], transponderId, transponderName);
                treeView.SelectedNode = transponderNode;
            }

            // No impact on group since a individual transponder is always created as belonging to group 0 (=no group)
        }

        public void AfficherTexte()
        {            
            this.Text = RM.GetString("MainTitle") + " - " + CurrentUser.Login.ToString() + " " + RM.GetString("MainTitle2");
            this.tabPage1.Text = RM.GetString("tabPage1");
            this.tabPage2.Text = RM.GetString("tabPage2");
            this.importationDonnéesToolStripMenuItem.Text = RM.GetString("importationDonnéesToolStripMenuItem");
            this.exportationDeDonnéesToolStripMenuItem.Text = RM.GetString("exportationDeDonnéesToolStripMenuItem");
            this.backupBaseDeDonnéesToolStripMenuItem.Text = RM.GetString("backupBaseDeDonnéesToolStripMenuItem");
            this.restaurationBaseDeDonnéesToolStripMenuItem.Text = RM.GetString("restaurationBaseDeDonnéesToolStripMenuItem");
            this.machinesToolStripMenuItem2.Text = RM.GetString("machinesToolStripMenuItem2");
            this.composantsToolStripMenuItem2.Text = RM.GetString("composantsToolStripMenuItem2");
            this.nippleToolStripMenuItem.Text = RM.GetString("nippleToolStripMenuItem");
            this.lubrifiantsToolStripMenuItem2.Text = RM.GetString("lubrifiantsToolStripMenuItem2");
            this.machinesToolStripMenuItem3.Text = RM.GetString("machinesToolStripMenuItem2");
            this.composantsToolStripMenuItem4.Text = RM.GetString("composantsToolStripMenuItem2");

            this.ExportArborescenceToolStripMenuItem.Text = RM.GetString("ExportArborescenceToolStripMenuItem");
            this.nipplesToolStripMenuItem.Text = RM.GetString("nippleToolStripMenuItem");
            this.lubrifiantsToolStripMenuItem3.Text = RM.GetString("lubrifiantsToolStripMenuItem2");
            this.créationFichierTypeToolStripMenuItem1.Text = RM.GetString("créationFichierTypeToolStripMenuItem1");
            this.importationMachinesToolStripMenuItem.Text = RM.GetString("importationMachinesToolStripMenuItem");
            this.créationFichierTypeToolStripMenuItem2.Text = RM.GetString("créationFichierTypeToolStripMenuItem1");
            this.composantsToolStripMenuItem3.Text = RM.GetString("composantsToolStripMenuItem3");
            this.créationFichierTypeToolStripMenuItem3.Text = RM.GetString("créationFichierTypeToolStripMenuItem1");
            this.créationFichierTypeToolStripMenuItem.Text = RM.GetString("créationFichierTypeToolStripMenuItem1");
            
            this.importationNipplesToolStripMenuItem.Text = RM.GetString("importationNipplesToolStripMenuItem");
            this.créationFichierTypeToolStripMenuItem4.Text = RM.GetString("créationFichierTypeToolStripMenuItem1");
            this.importationLubrifiantsToolStripMenuItem.Text = RM.GetString("importationLubrifiantsToolStripMenuItem");

            this.importationSimplifiéeToolStripMenuItem.Text = RM.GetString("importationSimplifiéeToolStripMenuItem");
            this.créationFichierTypeToolStripMenuItem4.Text = RM.GetString("créationFichierTypeToolStripMenuItem1");
            this.importationArborescenceToolStripMenuItem.Text = RM.GetString("importationArborescenceToolStripMenuItem");

            titreLigneSection = RM.GetString("titreLigneSection");
            titreMachineEquipment = RM.GetString("titreMachineEquipment");
            titreTranspondeur = RM.GetString("titreTranspondeur");
            titreGroupe = RM.GetString("titreGroupe");

            //Menu composant
            ajouterComposantToolStripMenuItem.Text = RM.GetString("MenuAjMacEq");
            supprimerComposantToolStripMenuItem.Text = RM.GetString("MenuSupLigSec");
            afficherDétailsToolStripMenuItem1.Text = RM.GetString("MenuAffDetails");
            etendreToolStripMenuItem.Text = RM.GetString("MenuEtendre");
            masquerToolStripMenuItem.Text = RM.GetString("MenuMasquer");

            //menu machine
            testToolStripMenuItem.Text = RM.GetString("MenuAjLigSec");
            afficherDétailsToolStripMenuItem.Text = RM.GetString("MenuAffDetails");
            expandToolStripMenuItem.Text = RM.GetString("MenuEtendre");
            collapseToolStripMenuItem.Text = RM.GetString("MenuMasquer");

            //Menu graisseur
            ajouterGraisseurToolStripMenuItem.Text = RM.GetString("MenuAjCompGr");
            supprimerGraisseurToolStripMenuItem.Text = RM.GetString("MenuSupMacEq");
            afficherDétailsToolStripMenuItem2.Text = RM.GetString("MenuAffDetails");
            etendreToolStripMenuItem1.Text = RM.GetString("MenuEtendre");
            masquerToolStripMenuItem1.Text = RM.GetString("MenuMasquer");

            //Menu suppression Graisseur
            supprimerGraisseurToolStripMenuItem1.Text = RM.GetString("MenuSupCompGr");

            //MenuGroupe
            ajouterMachineAuGroupeToolStripMenuItem.Text = RM.GetString("MenuAjMacGroupe");
            supprimerGroupeToolStripMenuItem.Text = RM.GetString("MenuSupGroupe");
            afficherDétailsToolStripMenuItem4.Text = RM.GetString("MenuAffDetails");
            etendreToolStripMenuItem3.Text = RM.GetString("MenuEtendre");
            masquerToolStripMenuItem3.Text = RM.GetString("MenuMasquer");

            //MenuAddGroupe
            ajouterGroupeToolStripMenuItem.Text = RM.GetString("MenuAjGroupe");
            afficherDétailsToolStripMenuItem5.Text = RM.GetString("MenuAffDetails");
            etendreToolStripMenuItem4.Text = RM.GetString("MenuEtendre");
            masquerToolStripMenuItem4.Text = RM.GetString("MenuMasquer");

            //MenuDelMach
            supprimerToolStripMenuItem.Text = RM.GetString("MenuSupMacGroupe");
        }

        internal void AddAndSelectNewlyCreatedMachine(string machineId, string machineName)
        {
            // It is not yet related to any group, so create only under tree view
            TreeNode machineNode = AddMachineNodeToTreeView(treeView.Nodes[0], machineId, machineName);
            treeView.SelectedNode = machineNode;
        }

        internal void RenameNodeInBothTreeViewsByKey(string key, string displayName)
        {
            TreeNode[] nodes = treeView.Nodes.Find(key, true);
            foreach (TreeNode node in nodes)
                node.Text = displayName;
            treeView.Sort();
            nodes = treeViewGroup.Nodes.Find(key, true);
            foreach (TreeNode node in nodes)
                node.Text = displayName;
            treeViewGroup.Sort();
        }

        internal void RefreshGroupNodes(string groupId, string[] machineIdList)
        {
            TreeNode[] groupNodes = treeViewGroup.Nodes.Find("P" + groupId, true);
            if (groupNodes.Count() > 0)
            {
                groupNodes[0].Nodes.Clear();
                AddSubGroupNodesToGroupTreeView(groupNodes[0], groupId, machineIdList);
            }
        }

        private void FenPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult reply = MessageBox.Show(RM.GetString("MsgClose"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (reply == DialogResult.Yes)
            {
                thr.Abort();
                fenLogin.Close();
                System.Windows.Forms.Application.Exit();
                /*
                thr.Abort();
                fenLogin.Close();
                this.Close();
                e.Cancel = false;
                 * */
            }
            else
            {
                e.Cancel = true;
            }

            //Ecrire dans la table log si le parametre est activé
            //if (LogStatus.Equals("True"))
            //{
            //    FonctionGlobale fct = new FonctionGlobale();
            //    fct.WriteLog(CurrentUser, "Logout user:" + currentUser.Login.ToString(), "");
            //}
            //Arret du thread et du timer
            
            //thrConnection.Abort();
        }

        internal void RemoveTransponderFromGroupTreeViewByKey(string key)
        {
            TreeNode[] nodes = treeViewGroup.Nodes.Find(key, true);
            foreach (TreeNode node in nodes)
                node.Remove();
        }

        string[] ConvertToStringArray(System.Array values)
        {

            // create a new string array
            string[] theArray = new string[values.Length];

            // loop through the 2-D System.Array and populate the 1-D String Array
            for (int i = 1; i <= values.Length; i++)
            {
                if (values.GetValue(1, i) == null)
                    theArray[i - 1] = "";
                else
                    theArray[i - 1] = (string)values.GetValue(1, i).ToString();
            }

            return theArray;
        }

        internal void MoveChildNodeToParentInBothTreeViewsByKey(string childKey, string parentKey)
        {
            TreeNode[] newParentNodes = treeView.Nodes.Find(parentKey, true);
            if (newParentNodes.Count() > 0)
            {
                TreeNode newParentNode = newParentNodes[0];
                foreach (TreeNode child in treeView.Nodes.Find(childKey, true))
                {
                    child.Remove();
                    newParentNode.Nodes.Add(child);
                }
            }

            newParentNodes = treeViewGroup.Nodes.Find(parentKey, true);
            if (newParentNodes.Count() > 0)
            {
                TreeNode newParentNode = newParentNodes[0];
                foreach (TreeNode child in treeViewGroup.Nodes.Find(childKey, true))
                {
                    child.Remove();
                    newParentNode.Nodes.Add(child);
                }
            }
        }

        private int SearchTransponderGroup(string NomMachine, string NumLubrifiant, string NumNipple, string EtatMachine)
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            string retour = string.Empty, NumMachine = string.Empty;

            //Recherche NumMachine
            taMachine.FillBy3(dtMachine, NomMachine.ToString());
            foreach (DataRow dr in dtMachine)
            {
                NumMachine = dr["MachineID"].ToString();
            }

            //Recherche du groupe
            taGroup.Fill(dtGroup);
            foreach (DataRow dr in dtGroup)
            {
                if (dr["ListeNumMachine"].ToString().Contains(NumMachine.ToString() + ";") && NumLubrifiant.Equals(dr["NumLubrifiant"].ToString()) && NumNipple.Equals(dr["NumNipple"].ToString()) && EtatMachine.Equals(dr["EtatMachine"].ToString()))
                    retour = dr["NumGroupTransponder"].ToString();
            }

            if (retour.Equals(string.Empty)) //groupe pas trouvé, création d'un nouveau groupe
            {
                taGroup.Insert("NewGroup " + DateTime.Now.ToString(), NumMachine.ToString() + ";", Convert.ToInt32(NumLubrifiant.ToString()), Convert.ToInt32(NumNipple.ToString()), EtatMachine,"ACTIVATED");
                MessageBox.Show(RM.GetString("CreateGroup"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return Convert.ToInt32(taGroup.SelectMax());

            }
            else
                return Convert.ToInt32(retour);
        }

        private void aideToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
        }        

        //private void bTranfert_Click(object sender, EventArgs e)
        //{
        //    FlagChangeEvent = true;
        //    if (listFen.Contains("Transfert"))
        //        MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
        //    else
        //    {
        //        FenTransfert = new TransfertPlanification(currentUser);
        //        FenTransfert.MdiParent = this;
        //        FenTransfert.WindowState = FormWindowState.Maximized;
        //        FenTransfert.Show();
        //        listFen.Add("Transfert");
        //    }
        //}

        //private void bPlanning_Click(object sender, EventArgs e)
        //{
        //    FlagChangeEvent = true;
        //    if (listFen.Contains("Agenda"))
        //        MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
        //    else
        //    {
        //        Agenda FenAgenda = new Agenda();
        //        FenAgenda.MdiParent = this;
        //        FenAgenda.WindowState = FormWindowState.Maximized;
        //        FenAgenda.Show();
        //        listFen.Add("Agenda");
        //    }
        //}

        private void indexRapportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            if (listFen.Contains("RapportIndex"))
                MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                ReportIndex FenRapport = new ReportIndex(this);
                FenRapport.MdiParent = this;
                FenRapport.WindowState = FormWindowState.Maximized;
                FenRapport.Show();
                listFen.Add("RapportIndex");
            }
        }

        private void UnselectTreeSelected()
        {
            switch (tabControl1.SelectedIndex)
            {
                case 0:
                    {
                        treeView.SelectedNode = null;
                    } break;
                case 1:
                    {
                        treeViewGroup.SelectedNode = null;
                    } break;
            }
        }

        private void rapportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UnselectTreeSelected();
            FlagChangeEvent = true;
            if (listFen.Contains("RapportIndex"))
            {
                //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenRapport.Focus();
            }
            else
            {
                FenRapport = new ReportIndex(this);
                FenRapport.MdiParent = this;
                FenRapport.WindowState = FormWindowState.Maximized;
                FenRapport.Show();
                listFen.Add("RapportIndex");
            }
        }

        public void UpdateFirstNodeTV(string _txtCompanyName)
        {
            if (treeView.Nodes.Count > 0)
                treeView.Nodes[0].Text = _txtCompanyName;
        }

        public void UpdateFirstNodeTVGroupe(string _txtCompanyName)
        {

            if (treeViewGroup.Nodes.Count > 0)
                treeViewGroup.Nodes[0].Text = _txtCompanyName;
        }

        public void CreateTreeviewGroup()
        {
            try
            {
                MINTDataSetTableAdapters.CONFIGTableAdapter taConf = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                //treeViewGroup.Parent = null;
                //treeViewGroup.SuspendLayout();

                treeViewGroup.Nodes.Clear();
                treeViewGroup.Sorted = true;
                // Load the images in an ImageList.
                ImageList myImageList = new ImageList();
                myImageList.Images.Add(Properties.Resources.Home);
                myImageList.Images.Add(Properties.Resources.keyring_dll_16_13);
                myImageList.Images.Add(Properties.Resources.composant);
                myImageList.Images.Add(Properties.Resources.graisseur);
                myImageList.Images.Add(Properties.Resources.fleche);
                myImageList.Images.Add(Properties.Resources.Sys_Workgroup_128);

                // Assign the ImageList to the TreeView.
                treeViewGroup.ImageList = myImageList;
                treeViewGroup.SelectedImageIndex = 4;
                taConf.Fill(dtConfig);
                TreeNode rootNode = treeViewGroup.Nodes.Add("root", dtConfig[0].Company, 0);
                rootNode.ContextMenuStrip = MenuAddGroupe;
                AddGroupNodesToGroupTreeView(rootNode);
                treeViewGroup.ExpandAll();
                treeViewGroup.Refresh();
                treeViewGroup.SelectedNode = treeViewGroup.Nodes[0];
                //treeView.Parent = tabPage2;
                //treeView.ResumeLayout();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void AddGroupNodesToGroupTreeView(TreeNode rootNode)
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

            taGroup.Fill(dtGroup);
            foreach (DataRow dr in dtGroup)
            {
                string groupId = dr["NumGroupTransponder"].ToString();
                TreeNode groupNode = AddGroupNodeToGroupTreeView(rootNode, groupId, dr["Nom"].ToString());
                string[] machineIdList = dr["ListeNumMachine"].ToString().Split(';');
                AddSubGroupNodesToGroupTreeView(groupNode, groupId, machineIdList);
            }
        }

        private void AddSubGroupNodesToGroupTreeView(TreeNode groupNode, string groupId, string[] machineIdList)
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();

            foreach (string str in machineIdList)
            {
                if (str.Equals(""))
                    break;
                taMachine.FillBy2(dtMachine, Convert.ToInt32(str));

                int machineId = dtMachine[0].MachineID;
                TreeNode machineNode = AddMachineNodeToGroupTreeView(groupNode, machineId.ToString(), dtMachine[0].MachineName);
                AddSubMachineNodesToGroupTreeView(machineNode, machineId, groupId);
            }
        }

        private TreeNode AddGroupNodeToGroupTreeView(TreeNode rootNode, string groupId, string groupName)
        {
            TreeNode groupNode = rootNode.Nodes.Add("P" + groupId, groupName, 5);
            groupNode.ContextMenuStrip = MenuGroupe;
            return groupNode;
        }

        private TreeNode AddComponentNodeToGroupTreeView(TreeNode machineNode, string componentId, string componentName)
        {
            return AddBareComponentNode(machineNode, componentId, componentName);
        }

        private void AddSubMachineNodesToGroupTreeView(TreeNode machineNode, int machineId, string transponderGroup)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();

            taComponent.FindByIDMachine(dtComponent, machineId);
            foreach (DataRow dr2 in dtComponent)
            {
                string componentId = dr2["ComponentID"].ToString();
                TreeNode componentNode = AddComponentNodeToGroupTreeView(machineNode, componentId, dr2["ComponentName"].ToString());
                AddSubComponentNodesToGroupTreeView(componentNode, componentId, transponderGroup);
            }
        }

        private TreeNode AddMachineNodeToGroupTreeView(TreeNode groupNode, string machineId, string machineName)
        {
            TreeNode machineNode = AddBareMachineNode(groupNode, machineId, machineName);
            machineNode.ContextMenuStrip = MenuDelMach;
            return machineNode;
        }

        private TreeNode AddBlockNodeToGroupTreeView(TreeNode componentNode, string blockId, string blockName)
        {
            return AddBareBlockNode(componentNode, blockId, blockName);
        }

        private void AddSubComponentNodesToGroupTreeView(TreeNode componentNode, string componentId, string transponderGroup)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();

            taTransponder.SelectByCompIdAndType(dtTransponder, Convert.ToInt32(componentId), 1);
            foreach (DataRow dr3 in dtTransponder)
            {
                if (transponderGroup == dr3["RoadsID"].ToString())
                {
                    AddTransponderNodeToGroupTreeView(componentNode, dr3["TransponderID"].ToString(), dr3["TransponderName"].ToString());
                }
            }
            taTransponder.SelectByCompIdAndType(dtTransponder, Convert.ToInt32(componentId), 2);
            foreach (DataRow dr4 in dtTransponder)
            {
                if (transponderGroup == dr4["RoadsID"].ToString())
                {
                    /* Check first if this item is a parent block.
                        * If not, skip it
                        * If it is, create corresponding node and all its child nodes */
                    taBloc.SelectParentNippleFromID(dtBloc, dr4["TransponderId"].ToString());
                    if (dtBloc.Count() > 0) // it is a parent block
                    {
                        string blockId = dr4["TransponderID"].ToString();
                        TreeNode blockNode = AddBlockNodeToGroupTreeView(componentNode, blockId, dr4["TransponderName"].ToString());
                        AddBlockChildNodesToGroupTreeView(blockNode, blockId);
                    }
                }
            }
        }

        private TreeNode AddTransponderNodeToGroupTreeView(TreeNode parentNode, string transponderId, string transponderName)
        {
            return AddBareTransponderNode(parentNode, transponderId, transponderName);
        }

        private void AddBlockChildNodesToGroupTreeView(TreeNode blockNode, string blockId)
        {
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder2 = new MINTDataSet.TRANSPONDERSDataTable();

            taBloc.SelectChildFromParentID(dtBloc, blockId);
            foreach (DataRow dr5 in dtBloc)
            {
                taTransponder.SelectByIDNipple(dtTransponder2, Convert.ToInt32(dr5["IdNipple"].ToString()));
                AddTransponderNodeToGroupTreeView(blockNode, dtTransponder2[0].TransponderID.ToString(), dtTransponder2[0].TransponderName);
            }
        }

        public void CreateTreeview()
        {
            DateTime start = DateTime.Now;

            try
            {
                MINTDataSetTableAdapters.CONFIGTableAdapter taConf = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                //treeView.Parent = null;
                //treeView.SuspendLayout();
                treeView.Nodes.Clear();
                treeView.Sorted = true;
                // Load the images in an ImageList.
                ImageList myImageList = new ImageList();
                myImageList.Images.Add(Properties.Resources.Home);
                myImageList.Images.Add(Properties.Resources.keyring_dll_16_13);
                myImageList.Images.Add(Properties.Resources.composant);
                myImageList.Images.Add(Properties.Resources.graisseur);
                myImageList.Images.Add(Properties.Resources.fleche);

                // Assign the ImageList to the TreeView.
                treeView.ImageList = myImageList;
                treeView.SelectedImageIndex = 4;
                taConf.Fill(dtConfig);
                TreeNode rootNode = treeView.Nodes.Add("root", dtConfig[0].Company.ToString(), 0);
                rootNode.ContextMenuStrip = MenuMachine;
                AddMachineNodesToTreeView(rootNode);
                treeView.ExpandAll();

                treeView.SelectedNode = treeView.Nodes[0];
                //treeView.Parent = tabPage1;
                //treeView.ResumeLayout(true);
                treeView.Refresh();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            TimeSpan timeItTook = DateTime.Now - start;
            //MessageBox.Show(timeItTook.TotalSeconds.ToString());
        }

        private void AddMachineNodesToTreeView(TreeNode rootNode)
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();

            taMachine.Fill(dtMachine);
            foreach (DataRow dr in dtMachine)
            {
                string machineId = dr["MachineID"].ToString();
                TreeNode machineNode = AddMachineNodeToTreeView(rootNode, machineId, dr["MachineName"].ToString());
                AddSubMachineNodesToTreeView(machineNode, machineId);
            }
        }

        private void AddSubMachineNodesToTreeView(TreeNode machineNode, string machineId)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();

            taComponent.FindByIDMachine(dtComponent, Convert.ToInt32(machineId));
            foreach (DataRow dr2 in dtComponent)
            {
                string componentId = dr2["ComponentID"].ToString();
                TreeNode componentNode = AddComponentNodeToTreeView(machineNode, componentId, dr2["ComponentName"].ToString());
                AddSubComponentNodesToTreeView(componentNode, componentId);
            }
        }

        private TreeNode AddBareMachineNode(TreeNode parentNode, string machineId, string machineName)
        {
            return parentNode.Nodes.Add("M" + machineId, machineName, 1);
        }
        private TreeNode AddMachineNodeToTreeView(TreeNode rootNode, string machineId, string machineName)
        {
            TreeNode machineNode = AddBareMachineNode(rootNode, machineId, machineName);
            machineNode.ContextMenuStrip = MenuComposant;
            return machineNode;
        }

        private void AddSubComponentNodesToTreeView(TreeNode componentNode, string componentId)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();

            taTransponder.SelectByCompIdAndType(dtTransponder, Convert.ToInt32(componentId), 1);
            foreach (DataRow dr3 in dtTransponder)
            {
                AddTransponderNodeToTreeView(componentNode, dr3["TransponderID"].ToString(), dr3["TransponderName"].ToString());
            }
            taTransponder.SelectByCompIdAndType(dtTransponder, Convert.ToInt32(componentId), 2);
            foreach (DataRow dr4 in dtTransponder)
            {
                /* Check first if this item is a parent block.
                    * If not, skip it
                    * If it is, create corresponding node and all its child nodes */
                taBloc.SelectParentNippleFromID(dtBloc, dr4["TransponderId"].ToString());
                if (dtBloc.Count() > 0) // it is a parent block
                {
                    string blockId = dr4["TransponderID"].ToString();
                    TreeNode blockNode = AddBlockNodeToTreeView(componentNode, blockId, dr4["TransponderName"].ToString());
                    AddBlockChildNodesToTreeView(blockNode, blockId);
                }
            }
        }

        private TreeNode AddBareComponentNode(TreeNode machineNode, string componentId, string componentName)
        {
            return machineNode.Nodes.Add("C" + componentId, componentName, 2);
        }
        private TreeNode AddComponentNodeToTreeView(TreeNode machineNode, string componentId, string componentName)
        {
            TreeNode componentNode = AddBareComponentNode(machineNode, componentId, componentName);
            componentNode.ContextMenuStrip = MenuGraisseur;
            return componentNode;
        }

        private void AddBlockChildNodesToTreeView(TreeNode blockNode, string blockId)
        {
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();

            taBloc.SelectChildFromParentID(dtBloc, blockId);
            foreach (DataRow dr5 in dtBloc)
            {
                taTransponder.SelectByIDNipple(dtTransponder, Convert.ToInt32(dr5["IdNipple"].ToString()));
                AddTransponderNodeToTreeView(blockNode, dtTransponder[0].TransponderID.ToString(), dtTransponder[0].TransponderName);
            }
        }

        private TreeNode AddBareTransponderNode(TreeNode blockOrComponentNode, string transponderId, string transponderName)
        {
            return blockOrComponentNode.Nodes.Add("G" + transponderId, transponderName, 3);
        }
        private TreeNode AddTransponderNodeToTreeView(TreeNode blockOrComponentNode, string transponderID, string transponderName)
        {
            TreeNode transponderNode = AddBareTransponderNode(blockOrComponentNode, transponderID, transponderName);
            transponderNode.ContextMenuStrip = MenuDelGraisseur;
            return transponderNode;
        }

        private TreeNode AddBareBlockNode(TreeNode componentNode, string blockId, string blockName)
        {
            return componentNode.Nodes.Add("B" + blockId, blockName, 3);
        }
        private TreeNode AddBlockNodeToTreeView(TreeNode componentNode, string blockId, string blockName)
        {
            TreeNode blockNode = AddBareBlockNode(componentNode, blockId, blockName);
            blockNode.ContextMenuStrip = contextMenuBloc;
            return blockNode;
        }

        private void moduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UnselectTreeSelected();
            //if (ModuleConnected().Equals(true))
            //{
            //    Shutdown();
            //    DataRead d = new DataRead(this);
            //    d.Show();
            //}
            //else
            //    MessageBox.Show(RM.GetString("ModuleNotConnected"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);

            FlagChangeEvent = true;
            if (listFen.Contains("IndexModule"))
            {
                FenChoixModule.Focus();
                //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
            }
            else
            {
                FenChoixModule = new ChoixActionModule(this,CurrentUser);
                FenChoixModule.MdiParent = this;
                FenChoixModule.WindowState = FormWindowState.Maximized;
                FenChoixModule.Show();
                listFen.Add("IndexModule");
            }
        }

        //private void transfertToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    FlagChangeEvent = true;
        //    if (listFen.Contains("Transfert"))
        //        MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
        //    else
        //    {
        //        FenTransfert = new TransfertData(DateTime.MinValue);                
        //        FenTransfert.WindowState = FormWindowState.Maximized;
        //        FenTransfert.Show();
        //        listFen.Add("Transfert");
        //    }
        //}

        //public void ChangeLanguage()
        //{
        //    MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
        //    MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

        //    taConfig.Fill(dtConfig);

        //    switch (dtConfig[0].LanguageUsed)
        //    {
        //        case "Français":
        //            System.Threading.Thread.CurrentThread.CurrentUICulture = FrenchCulture;
        //            break;
        //        case "English":
        //            System.Threading.Thread.CurrentThread.CurrentUICulture = EnglishCulture;
        //            break;
        //        case "Russia":
        //            System.Threading.Thread.CurrentThread.CurrentUICulture = PortugueseCulture;
        //            break;
        //    }
        //    this.AfficherTexte();

        //    if (ListFen.Contains("Machine"))
        //        FenMachinery.AfficherTexte();
        //    if (ListFen.Contains("Composant"))
        //        FenComponent.AfficherTexte();
        //    if (ListFen.Contains("Transponder"))
        //        FenTransponder.AfficherTexte();
        //    //if (ListFen.Contains("Lubrifiant"))
        //    //    FenLubrifiant.AfficherTexte();
        //    if (ListFen.Contains("GroupTransponder"))
        //        FenGroupTransponder.AfficherTexte();
        //    //if (ListFen.Contains("Nipple"))
        //    //    FenNipple.AfficherTexte();
        //    //if (ListFen.Contains("User"))
        //    //    FenUser.AfficherTexte();
        //    //if (ListFen.Contains("Groupe"))
        //    //    FenGroupe.AfficherTexte();
        //    //if (ListFen.Contains("Config"))
        //    //    FenConfig.AfficherTexte();
        //    if (ListFen.Contains("Planification"))
        //        FenPlanif.AfficherTexte();
        //    //if (ListFen.Contains("Transfert"))
        //    //    FenTransfert.AfficherTexte();
        //    if (ListFen.Contains("Block"))
        //        FenBlock.AfficherTexte();
        //}

        public void OpenMachinery(string str,int mode)
        {
            FenMachinery = new Machinery(currentUser, Convert.ToInt32(str.Substring(1).ToString()), mode,this);//(user,id,mode)
            FenMachinery.labelTitre.Text = titreLigneSection;
            FenMachinery.MdiParent = this;
            FenMachinery.WindowState = FormWindowState.Maximized;
            FenMachinery.Show();
            listFen.Add("Machine");
         
        }

        public void OpenComponent(string str, int mode)
        {
            FenComponent = new Components(currentUser, Convert.ToInt32(str.Substring(1).ToString()), mode,this,-1);
            FenComponent.labelTitre.Text = titreMachineEquipment;
            FenComponent.MdiParent = this;
            FenComponent.WindowState = FormWindowState.Maximized;
            FenComponent.Show();
            listFen.Add("Composant");
        }

        public void OpenNipple(string str, int mode)
        {
            FenTransponder = new Transponders(currentUser, Convert.ToInt32(str.Substring(1).ToString()),mode,this,-1);
            FenTransponder.labelTitre.Text = titreTranspondeur;
            FenTransponder.MdiParent = this;
            FenTransponder.WindowState = FormWindowState.Maximized;
            FenTransponder.Show();
            listFen.Add("Transponder");
        }

        public void OpenNippleWithId(int IdNipple)
        {
            if (listFen.Contains("Transponder"))
                FenTransponder.Close();
            FenTransponder = new Transponders(currentUser, IdNipple, constRead, this,-1);
            FenTransponder.labelTitre.Text = titreTranspondeur;
            FenTransponder.MdiParent = this;
            FenTransponder.WindowState = FormWindowState.Maximized;
            FenTransponder.Show();
            listFen.Add("Transponder");
        }

        public void OpenGroupe(string str, int mode)
        {
            FenGroupTransponder = new GroupTransponder(currentUser, Convert.ToInt32(str.Substring(1).ToString()), mode,this);
            FenGroupTransponder.labelTitre.Text = titreGroupe;
            FenGroupTransponder.MdiParent = this;
            FenGroupTransponder.WindowState = FormWindowState.Maximized;
            FenGroupTransponder.Show();
            listFen.Add("GroupTransponder");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateTreeview();
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //TreeNode newNode = treeView.SelectedNode;
            if (listFen.Contains("Machine"))
                FenMachinery.Close();
            FenMachinery = new Machinery(currentUser, -1, constAdd,this);//(user,id,mode)
            FenMachinery.MdiParent = this;
            FenMachinery.WindowState = FormWindowState.Maximized;
            FenMachinery.Show();
            listFen.Add("Machine");
        }

        private void afficherDétailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string str=string.Empty;
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent= new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            
            int cpt = (int)taMachine.SelectCount();
            str = "Machine(s) :  " + cpt;
            cpt = (int)taComponent.SelectCount();
            str = str + ";Composant(s) :  " + cpt;
            cpt = (int)taTransponder.SelectCount();
            str = str + ";Nipple(s) :  " + cpt;

            Details FenDetails = new Details(treeView.SelectedNode.Name.ToString(), str);
            FenDetails.Show();

        }

        private void ExpandNode(TreeNode node)
        {
            try
            {
                node.ExpandAll();
            }
            catch (Exception ex) { ex.ToString();  MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void CollapseNode(TreeNode node)
        {
            try
            {
                treeView.SelectedNode.Collapse();
            }
            catch (Exception ex) { ex.ToString();  MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void expandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpandNode(treeView.SelectedNode);
        }

        private void collapseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CollapseNode(treeView.SelectedNode);
        }

        private void ajouterComposantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listFen.Contains("Composant"))
                    FenComponent.Close();
                FenComponent = new Components(currentUser, -1, constAdd, this, Convert.ToInt32(LastNodeSelected.Substring(1).ToString()));
                FenComponent.MdiParent = this;
                FenComponent.WindowState = FormWindowState.Maximized;
                FenComponent.Show();
                listFen.Add("Composant");
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void supprimerComposantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listFen.Contains("Machine"))
                    FenMachinery.Close();
                FenMachinery = new Machinery(currentUser, Convert.ToInt32(treeView.SelectedNode.Name.Substring(1).ToString()), constDel,this);//(user,id,mode)
                FenMachinery.MdiParent = this;
                FenMachinery.WindowState = FormWindowState.Maximized;
                FenMachinery.Show();
                listFen.Add("Machine");
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void afficherDétailsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string str = string.Empty;
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();

            str = "Machine(s) :  1";
            int cptC = 0,cptG=0;
            taComponent.FindByIDMachine(dtComponent, Convert.ToInt32(treeView.SelectedNode.Name.Substring(1).ToString()));
            foreach (DataRow dr in dtComponent)
            {
                cptC += 1;
                cptG = cptG + (int)taTransponder.SelectCountCompId(Convert.ToInt32(dr["ComponentID"].ToString()));
            }

            str = str + ";Composant(s) :  " + cptC;
            str = str + ";Nipple(s) :  " + cptG;

            Details FenDetails = new Details(treeView.SelectedNode.Name.ToString(), str);
            FenDetails.Show();
        }

        private void etendreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpandNode(treeView.SelectedNode);
        }

        private void masquerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CollapseNode(treeView.SelectedNode);
        }

        private void ajouterGraisseurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try{
            if (listFen.Contains("Transponder"))
                FenTransponder.Close();
            FenTransponder = new Transponders(currentUser, -1, constAdd, this, Convert.ToInt32(LastNodeSelected.Substring(1).ToString()));
            FenTransponder.MdiParent = this;
            FenTransponder.WindowState = FormWindowState.Maximized;
            FenTransponder.Show();
            listFen.Add("Transponder");
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void supprimerGraisseurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listFen.Contains("Composant"))
                    FenComponent.Close();
                FenComponent = new Components(currentUser, Convert.ToInt32(treeView.SelectedNode.Name.Substring(1).ToString()), constDel,this,-1);
                FenComponent.MdiParent = this;
                FenComponent.WindowState = FormWindowState.Maximized;
                FenComponent.Show();
                listFen.Add("Composant");
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void afficherDétailsToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string str = string.Empty;
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();

            str = "Machine(s) :  1;Composant(s) : 1";
            int cpt = (int)taTransponder.SelectCountCompId(Convert.ToInt32(treeView.SelectedNode.Name.Substring(1).ToString()));
            str = str + ";Nipple(s) :  " + cpt;

            Details FenDetails = new Details(treeView.SelectedNode.Name.ToString(), str);
            FenDetails.Show();
        }

        private void etendreToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ExpandNode(treeView.SelectedNode);
        }

        private void masquerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CollapseNode(treeView.SelectedNode);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            treeView.Nodes[0].ExpandAll();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            treeView.Nodes[0].Collapse();
        }

        private void supprimerGraisseurToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (listFen.Contains("Transponder"))
                FenTransponder.Close();
            FenTransponder = new Transponders(currentUser, Convert.ToInt32(treeView.SelectedNode.Name.Substring(1).ToString()), constDel,this,-1);
            FenTransponder.MdiParent = this;
            FenTransponder.WindowState = FormWindowState.Maximized;
            FenTransponder.Show();
            listFen.Add("Transponder");
        }

        private void ajouterNippleAuBlocToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTransponder = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
                MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
                MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
                Block FenBlock = null;

                taTransponder.SelectByIDNipple(dtTransponder, Convert.ToInt32(treeView.SelectedNode.Name.Substring(1).ToString()));

                foreach (DataRow dr in dtTransponder)
                {
                    taLub.SelectByID(dtLub, Convert.ToInt32(dr["LubricantsID"].ToString()));
                    taComp.FillBy(dtComp, Convert.ToInt32(dr["ComponentID"].ToString()));
                    FenBlock = new Block(Convert.ToInt32(dr["TransponderID"].ToString()), dtLub[0].LubricantName, dtComp[0].ComponentName, dr["MachineStatus"].ToString(), "", Convert.ToInt32(dr["RoadsID"].ToString()), dr["NippleRef"].ToString(), dr["DrawingNumber"].ToString(), dr["FirstFilling"].ToString(), Convert.ToInt32(dr["LubricantsID"].ToString()), Convert.ToInt32(dr["ComponentID"].ToString()),this);
                }
                FenPrincipal.listFen.Add("Block");
                FenBlock.Show();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        #region Fonction Excel
        private void créationFichierTypeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColMachine");
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColMacNbr");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColMacName");
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColCom");
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColMacStatus");
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColDangerlvl");
            #endregion

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "f2");
                chartRange.Font.Bold = true;
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }        
        }

        private void créationFichierTypeToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColComposant");
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColCompNom");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColCommentaire");
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColMacID");
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColCompStatus");
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColDangerlvl");
            #endregion

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "f2");
                chartRange.Font.Bold = true;
                //chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }        
        }

        private void créationFichierTypeToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig=new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig=new MINTDataSet.CONFIGDataTable();

            FlagChangeEvent = true;
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            taConfig.Fill(dtConfig);
            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColGraisseur");
            //xlWorkSheet.Cells[2, 1] = "Drawing Number";
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColGrType");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColGraisseur");
            //xlWorkSheet.Cells[2, 4] = "Point Type";
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColGrQty");
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColGrUnit");
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColInterval");
            xlWorkSheet.Cells[2, 6] = RM.GetString("ColIntervalUnit");
            xlWorkSheet.Cells[2, 7] = RM.GetString("ColIntervalTol");
            //xlWorkSheet.Cells[2, 10] = "First Filling";
            //xlWorkSheet.Cells[2, 11] = "Comment";
            xlWorkSheet.Cells[2, 8] = RM.GetString("ColStatus");
            xlWorkSheet.Cells[2, 9] = RM.GetString("ColRefPres");
            //xlWorkSheet.Cells[2, 14] = "Real Pressure";
            xlWorkSheet.Cells[2, 10] = RM.GetString("ColLubID");
            //xlWorkSheet.Cells[2, 16] = "RFID";
            xlWorkSheet.Cells[2, 11] = RM.GetString("ColCompID");
            xlWorkSheet.Cells[2, 12] = RM.GetString("ColMacStatus");
            xlWorkSheet.Cells[2, 13] = "RFID";
            xlWorkSheet.Cells[2, 14] = RM.GetString("ColLastGr");
            xlWorkSheet.Cells[2, 15] = RM.GetString("ColGrTol");
            xlWorkSheet.Cells[2, 16] = RM.GetString("ColTolPres");
            #endregion


            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "q2");
                chartRange.Font.Bold = true;
                //chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }
        }

        private void créationFichierTypeToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColLubrifiant");
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColLubName");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColLubStatus");
            #endregion

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "c2");
                chartRange.Font.Bold = true;
                //chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }
        }

        private void importationMachinesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();

            openFileDialog1.Title = RM.GetString("OpenFileTitle");
            openFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            openFileDialog1.InitialDirectory = @"C:\";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                //Excel.Sheets sheets = null;
                Excel.Worksheet newSheet = null;
                //bool flag = true;
                Array myvalues;
                int cpt = 0;
                try
                {
                    FileInfo file = new FileInfo(openFileDialog1.FileName.ToString());
                    if (file.Exists)
                    {

                        // 02/08/2017 DSO : 
                        CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
                        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
                        excelApp = new Excel.Application();
                        workbook = excelApp.Workbooks.Open(openFileDialog1.FileName.ToString(), 0, false, 5, "", "",
                                                            false, XlPlatform.xlWindows, "",
                                                            true, false, 0, true, false, false);

                        System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

                        newSheet = (Excel.Worksheet)workbook.ActiveSheet;

                        Excel.Range range = newSheet.get_Range("A1", "b1".ToString());
                        myvalues = (System.Array)range.Cells.Value2;
                        string[] strArray = ConvertToStringArray(myvalues);

                        if (strArray[0].Equals("Machine") || strArray[0].Equals("Máquina"))
                        {
                            DeleteMachine();
                            for (int i = 3; i < newSheet.Rows.Count; i++)
                            {
                                range = newSheet.get_Range("A" + i.ToString(), "F" + i.ToString());
                                myvalues = (System.Array)range.Cells.Value2;
                                strArray = ConvertToStringArray(myvalues);
                                if (!strArray[0].ToString().Equals(""))
                                {
                                    taMachine.Insert(Convert.ToInt32(strArray[0].ToString()), strArray[1].ToString(), strArray[2].ToString(), strArray[3].ToString(), 255, Convert.ToInt32(strArray[4].ToString()));
                                    cpt = cpt + 1;
                                }
                                else
                                    i = newSheet.Rows.Count + 1;
                            }
                            AddMachineNodesToTreeView(treeView.Nodes[0]);
                            AddGroupNodesToGroupTreeView(treeViewGroup.Nodes[0]);
                            MessageBox.Show(RM.GetString("AddDBMsg") + cpt, RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show(RM.GetString("FileNotCompatible") + " - 1", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("FileNotCompatible") + " - 2", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally
                {
                    excelApp.Quit();
                    releaseObject(newSheet);
                    releaseObject(workbook);
                    releaseObject(excelApp);
                }
            }
        }

        private void DeleteMachine()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            taMach.DeleteAll();
            treeView.Nodes[0].Nodes.Clear();
            treeViewGroup.Nodes[0].Nodes.Clear(); // groups without machines in non sense
        }

        private void composantsToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComposant = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComposant = new MINTDataSet.COMPONENTSDataTable();

            openFileDialog1.Title = RM.GetString("OpenFileTitle");
            openFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            openFileDialog1.InitialDirectory = @"C:\";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                //Excel.Sheets sheets = null;
                Excel.Worksheet newSheet = null;
                //bool flag = true;
                Array myvalues;
                int cpt = 0;
                try
                {
                    FileInfo file = new FileInfo(openFileDialog1.FileName.ToString());
                    if (file.Exists)
                    {
                        // 02/08/2017 DSO : 
                        CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
                        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
                        excelApp = new Excel.Application();
                        workbook = excelApp.Workbooks.Open(openFileDialog1.FileName.ToString(), 0, false, 5, "", "",
                                                            false, XlPlatform.xlWindows, "",
                                                            true, false, 0, true, false, false);

                        System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

                        newSheet = (Excel.Worksheet)workbook.ActiveSheet;

                        Excel.Range range = newSheet.get_Range("A1", "b1".ToString());
                        myvalues = (System.Array)range.Cells.Value2;
                        string[] strArray = ConvertToStringArray(myvalues);
                        
                        if (strArray[0].Equals("Component"))
                        {
                            DeleteComponent();
                            for (int i = 3; i < newSheet.Rows.Count; i++)
                            {
                                range = newSheet.get_Range("A" + i.ToString(), "F" + i.ToString());
                                myvalues = (System.Array)range.Cells.Value2;
                                strArray = ConvertToStringArray(myvalues);
                                if (!strArray[0].ToString().Equals(""))
                                {
                                    taComposant.Insert(strArray[0].ToString(), strArray[1].ToString(), Convert.ToInt32(strArray[2].ToString()), strArray[3].ToString(), Convert.ToInt32(strArray[4].ToString()),255);
                                    
                                    cpt = cpt + 1;
                                }
                                else
                                    i = newSheet.Rows.Count + 1;
                            }
                            foreach (TreeNode machineNode in treeView.Nodes[0].Nodes)
                                AddSubMachineNodesToTreeView(machineNode, machineNode.Name.Substring(1));
                            foreach (TreeNode groupNode in treeView.Nodes[0].Nodes)
                                foreach (TreeNode machineNode in groupNode.Nodes)
                                    AddSubMachineNodesToGroupTreeView(machineNode, Int32.Parse(machineNode.Name.Substring(1)), groupNode.Name.Substring(1));
                            MessageBox.Show(RM.GetString("AddDBMsg") + cpt, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show(RM.GetString("FileNotCompatible") + " - 3", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("FileNotCompatible") + " - 4", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally
                {
                    excelApp.Quit();
                    releaseObject(newSheet);
                    releaseObject(workbook);
                    releaseObject(excelApp);
                }
            }
        }

        private void DeleteComponent()
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            taComp.Deleteall();
            foreach (TreeNode machineNode in treeView.Nodes[0].Nodes)
                machineNode.Nodes.Clear();
            foreach (TreeNode groupNode in treeViewGroup.Nodes[0].Nodes)
                foreach (TreeNode machineNode in groupNode.Nodes)
                    machineNode.Nodes.Clear();
        }

        private void importationNipplesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSetTableAdapters.RFIDTableAdapter taRFID = new Project_Mint.MINTDataSetTableAdapters.RFIDTableAdapter();
            MINTDataSet.RFIDDataTable dtRFID = new MINTDataSet.RFIDDataTable();

            openFileDialog1.Title = RM.GetString("OpenFileTitle");
            openFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            openFileDialog1.InitialDirectory = @"C:\";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                //Excel.Sheets sheets = null;
                Excel.Worksheet newSheet = null;
                //bool flag = true;
                Array myvalues;
                int cpt = 0;
                try
                {
                    FileInfo file = new FileInfo(openFileDialog1.FileName.ToString());
                    if (file.Exists)
                    {
                        // 02/08/2017 DSO : 
                        CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
                        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
                        excelApp = new Excel.Application();
                        workbook = excelApp.Workbooks.Open(openFileDialog1.FileName.ToString(), 0, false, 5, "", "",
                                                            false, XlPlatform.xlWindows, "",
                                                            true, false, 0, true, false, false);

                        System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

                        newSheet = (Excel.Worksheet)workbook.ActiveSheet;

                        Excel.Range range = newSheet.get_Range("A1", "b1".ToString());
                        myvalues = (System.Array)range.Cells.Value2;
                        string[] strArray = ConvertToStringArray(myvalues);
                        if (strArray[0].Equals("Transponder") || strArray[0].Equals("Graisseur") || strArray[0].Equals("Lubrificador"))
                        {
                            DeleteTransponder();
                            for (int i = 3; i < newSheet.Rows.Count; i++)
                            {
                                range = newSheet.get_Range("A" + i.ToString(), "O" + i.ToString());
                                myvalues = (System.Array)range.Cells.Value2;
                                strArray = ConvertToStringArray(myvalues);
                                if (!strArray[0].ToString().Equals(""))
                                {
                                    taRFID.UpdateRFID();
                                    taRFID.Fill(dtRFID); 
                                    taTransponder.Insert("", strArray[0].ToString(), strArray[1].ToString(), 1, Convert.ToDouble(strArray[2].ToString()), strArray[3].ToString(),
                                        Convert.ToInt32(strArray[4].ToString()), strArray[5].ToString(), Convert.ToInt32(strArray[6].ToString()), 0, "", strArray[7].ToString(),
                                        Convert.ToDouble(strArray[8].ToString()), 0, DateTime.Now, Convert.ToInt32(strArray[9].ToString()), 0, dtRFID[0].RFID.ToString(),
                                        Convert.ToInt32(strArray[10].ToString()), strArray[11].ToString(), Convert.ToDateTime(strArray[12].ToString()),
                                        -1, Convert.ToInt32(strArray[13].ToString()), Convert.ToInt32(strArray[14].ToString()),255, 0 , 0); // DSO à modifier 02/02/2015
                                    taComponent.UpdateProgRFID(255, Convert.ToInt32(strArray[10].ToString()));
                                    cpt = cpt + 1;
                                }
                                else
                                    i = newSheet.Rows.Count + 1;
                            }
                            // Assumption: this loading does not reference previously dangling components !
                            foreach (TreeNode machineNode in treeView.Nodes[0].Nodes)
                                foreach (TreeNode componentNode in machineNode.Nodes)
                                    AddSubComponentNodesToTreeView(componentNode, componentNode.Name.Substring(1));
                            // load transponders are not in any group: cf RoadsId == 0 here above
                            MessageBox.Show(RM.GetString("AddDBMsg") + cpt, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show(RM.GetString("FileNotCompatible") + " - 5", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("FileNotCompatible") + " - 6", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally
                {
                    excelApp.Quit();
                    releaseObject(newSheet);
                    releaseObject(workbook);
                    releaseObject(excelApp);
                }
            }

        }

        private void DeleteTransponder()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBlock = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taSchedule = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();

            taTrans.DeleteAll();
            foreach (TreeNode machineNode in treeView.Nodes[0].Nodes)
                foreach (TreeNode componentNode in machineNode.Nodes)
                    componentNode.Nodes.Clear();
            foreach (TreeNode groupNode in treeViewGroup.Nodes[0].Nodes)
                foreach (TreeNode machineNode in groupNode.Nodes)
                    foreach (TreeNode componentNode in machineNode.Nodes)
                        componentNode.Nodes.Clear();
            //taBlock.DeleteAll();
            //taGroup.DeleteAll();
            //taPeriod.DeleteAll();
            //taSchedule.DeleteAll();
        }

        private void importationLubrifiantsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLubrifiant = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();

            openFileDialog1.Title = RM.GetString("OpenFileTitle");
            openFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            openFileDialog1.InitialDirectory = @"C:\";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                //Excel.Sheets sheets = null;
                Excel.Worksheet newSheet = null;
                //bool flag = true;
                Array myvalues;
                int cpt = 0;
                try
                {
                    FileInfo file = new FileInfo(openFileDialog1.FileName.ToString());
                    if (file.Exists)
                    {
                        // 02/08/2017 DSO : 
                        CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
                        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
                        excelApp = new Excel.Application();
                        workbook = excelApp.Workbooks.Open(openFileDialog1.FileName.ToString(), 0, false, 5, "", "",
                                                            false, XlPlatform.xlWindows, "",
                                                            true, false, 0, true, false, false);

                        System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

                        newSheet = (Excel.Worksheet)workbook.ActiveSheet;

                        Excel.Range range = newSheet.get_Range("A1", "b1".ToString());
                        myvalues = (System.Array)range.Cells.Value2;
                        string[] strArray = ConvertToStringArray(myvalues);

                        if (strArray[0].Equals("Lubricant") ||strArray[0].Equals("Lubrifiant") ||strArray[0].Equals("Lubrificante"))
                        {
                            taLubrifiant.DeleteAll();
                            for (int i = 3; i < newSheet.Rows.Count; i++)
                            {
                                range = newSheet.get_Range("A" + i.ToString(), "B" + i.ToString());
                                myvalues = (System.Array)range.Cells.Value2;
                                strArray = ConvertToStringArray(myvalues);
                                if (!strArray[0].ToString().Equals(""))
                                {
                                    taLubrifiant.Insert(strArray[0].ToString(), strArray[1].ToString(),0);
                                    cpt = cpt + 1;
                                }
                                else
                                    i = newSheet.Rows.Count + 1;
                            }
                            MessageBox.Show(RM.GetString("AddDBMsg") + cpt, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show(RM.GetString("FileNotCompatible") + " - 7", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("FileNotCompatible") + " - 8", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally
                {
                    excelApp.Quit();
                    releaseObject(newSheet);
                    releaseObject(workbook);
                    releaseObject(excelApp);
                }
            }
        }

        #endregion

        private void configToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            if (listFen.Contains("Configuration"))
            {
                //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenConfig.Focus();
            }
            else
            {
                FenConfig = new Configurations(currentUser, this);
                FenConfig.MdiParent = this;
                FenConfig.WindowState = FormWindowState.Maximized;
                FenConfig.Show();
                listFen.Add("Configuration");
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void bRefreshGroup_Click(object sender, EventArgs e)
        {
            CreateTreeviewGroup();
        }

        private void bExpandGroup_Click(object sender, EventArgs e)
        {
            treeViewGroup.ExpandAll();
        }

        private void bCollapseGroup_Click(object sender, EventArgs e)
        {
            treeViewGroup.Nodes[0].Collapse();
        }

        private void treeView_ItemDrag(object sender, ItemDragEventArgs e)
        {
            DoDragDrop(e.Item, DragDropEffects.Move);
        }

        private void treeView_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.AllowedEffect; 
        }

        private void treeView_DragDrop(object sender, DragEventArgs e)
        {
            TreeNode NewNode;

            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false))
            {
                System.Drawing.Point pt = ((TreeView)sender).PointToClient(new System.Drawing.Point(e.X, e.Y));
                TreeNode DestinationNode = ((TreeView)sender).GetNodeAt(pt);
                NewNode = (TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode");

                if (DestinationNode.Name != NewNode.Name)
                {
                    if (NewNode.Name.Substring(0, 1).Equals("G"))
                        InsertNipple(NewNode, DestinationNode);
                    if(NewNode.Name.Substring(0, 1).Equals("C"))
                        InsertComponent(NewNode, DestinationNode);
                    if (NewNode.Name.Substring(0, 1).Equals("B"))
                        InsertGroup(NewNode, DestinationNode);
                }
                else
                    MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void InsertNipple(TreeNode _Newnode,TreeNode _DestNode)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtGraisseur = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBlock = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSetTableAdapters.RFIDTableAdapter taRFID = new Project_Mint.MINTDataSetTableAdapters.RFIDTableAdapter();
            MINTDataSet.RFIDDataTable dtRFID = new MINTDataSet.RFIDDataTable();

            DialogResult reply = MessageBox.Show(RM.GetString("InsertNippleQuestion"), RM.GetString("Information"),MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (reply.Equals(DialogResult.Yes))
            {
                if (_DestNode.Name.Substring(0, 1).Equals("C") && !_Newnode.Text.Equals(""))
                {
                    taGraisseur.SelectByIDNipple(dtGraisseur, Convert.ToInt32(_Newnode.Name.Substring(1)));
                    foreach (DataRow dr in dtGraisseur)
                    {
                        taRFID.UpdateRFID();
                        taRFID.Fill(dtRFID);
                        string transponderName = dr["TransponderName"].ToString();
                        int groupId = Convert.ToInt32(dr["RoadsID"].ToString());
                        int componentId = Convert.ToInt32(_DestNode.Name.Substring(1));
                        taGraisseur.Insert(dr["DrawingNumber"].ToString(), dr["NippleRef"].ToString(), transponderName, 1, Convert.ToDouble(dr["GreaseQuantity"].ToString()), dr["GreaseUnit"].ToString(),
                            Convert.ToInt32(dr["Interval"].ToString()), dr["IntervalUnit"].ToString(), Convert.ToInt32(dr["IntervalTolerance"].ToString()), Convert.ToDouble(dr["FirstFilling"].ToString()), dr["Comment"].ToString(), dr["Status"].ToString(),
                            Convert.ToDouble(dr["RefPressure"].ToString()), Convert.ToDouble(dr["RealPressure"].ToString()), DateTime.Now, Convert.ToInt32(dr["LubricantsID"].ToString()), groupId,
                            dtRFID[0].RFID.ToString(), componentId, dr["MachineStatus"].ToString(), DateTime.Now, -1, Convert.ToInt32(dr["GreaseTolerance"].ToString()), 
                            Convert.ToInt32(dr["PressureTolerance"].ToString()),255,Convert.ToInt32(dr["AnomalieBouchon"]),Convert.ToInt32(dr["AnomalieFuite"])); // DSO à modifier 02/02/2015 );
                        taComponent.UpdateProgRFID(255, componentId);
                        string newId = taGraisseur.SelectMaxID().ToString();

                        TreeNode newlyAddedNode = AddTransponderNodeToTreeView(_DestNode, newId, transponderName);
                        treeView.SelectedNode = newlyAddedNode;
                        TreeNode[] groupNodes = treeViewGroup.Nodes[0].Nodes.Find("P" + groupId, false);
                        foreach (TreeNode groupNode in groupNodes)
                        {
                            TreeNode[] componentNodes = groupNode.Nodes.Find("C" + componentId, true);
                            if (componentNodes.Count() > 0)
                                AddTransponderNodeToGroupTreeView(componentNodes[0], newId, transponderName);
                            else // component & machine nodes may be missing -> recreate the group
                            {
                                MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                                MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

                                taGroup.SelectByID(dtGroup, groupId);
                                if (dtGroup.Count > 0)
                                {
                                    string[] listNumMachine = dtGroup[0].ListeNumMachine.Split(';');

                                    groupNode.Nodes.Clear();
                                    AddSubGroupNodesToGroupTreeView(groupNode, groupNode.Name.Substring(1), listNumMachine);
                                }
                            }
                        }
                    }
                }
                else if (_DestNode.Name.Substring(0, 1).Equals("B") && !_Newnode.Text.Equals(""))
                {
                    if (GraisseurCompatibleWithGroup(Convert.ToInt32(_Newnode.Name.Substring(1)), Convert.ToInt32(_DestNode.Name.Substring(1))).Equals(true))
                    {
                        taGraisseur.SelectByIDNipple(dtGraisseur, Convert.ToInt32(_Newnode.Name.Substring(1)));
                        foreach (DataRow dr in dtGraisseur)
                        {
                            taRFID.UpdateRFID();
                            taRFID.Fill(dtRFID);
                            string transponderName = dr["TransponderName"].ToString();
                            string groupId = dr["RoadsID"].ToString();
                            string blockId = _DestNode.Name.Substring(1);
                            taGraisseur.Insert(dr["DrawingNumber"].ToString(), dr["NippleRef"].ToString(), transponderName, 2, Convert.ToDouble(dr["GreaseQuantity"].ToString()), dr["GreaseUnit"].ToString(),
                                Convert.ToInt32(dr["Interval"].ToString()), dr["IntervalUnit"].ToString(), Convert.ToInt32(dr["IntervalTolerance"].ToString()), Convert.ToDouble(dr["FirstFilling"].ToString()), dr["Comment"].ToString(), dr["Status"].ToString(),
                                Convert.ToDouble(dr["RefPressure"].ToString()), Convert.ToDouble(dr["RealPressure"].ToString()), DateTime.Now, Convert.ToInt32(dr["LubricantsID"].ToString()), Convert.ToInt32(groupId),
                                dtRFID[0].RFID.ToString(), Convert.ToInt32(dr["ComponentID"].ToString()), dr["MachineStatus"].ToString(), DateTime.Now, -1, Convert.ToInt32(dr["GreaseTolerance"].ToString()),
                                Convert.ToInt32(dr["PressureTolerance"].ToString()), 255, Convert.ToInt32(dr["AnomalieBouchon"]), Convert.ToInt32(dr["AnomalieFuite"])); // DSO à modifier 02/02/2015 );
                            taComponent.UpdateProgRFID(255, Convert.ToInt32(dr["ComponentID"].ToString()));
                            int maxId = (int)taGraisseur.SelectMaxID();
                            taBlock.Insert(maxId.ToString(), blockId);

                            TreeNode newlyAddedNode = AddTransponderNodeToTreeView(_DestNode, maxId.ToString(), transponderName);
                            treeView.SelectedNode = newlyAddedNode;
                            TreeNode[] blockNodes = treeViewGroup.Nodes.Find("B" + blockId, true);
                            foreach (TreeNode blockNode in blockNodes)
                                AddTransponderNodeToGroupTreeView(blockNode, maxId.ToString(), transponderName);
                        }
                    }
                    else
                        MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                    MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool GraisseurCompatibleWithGroup(int _idGraisseur,int _idGroup)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtGraisseur = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taGraisseurGroup = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtGraisseurGroup = new MINTDataSet.TRANSPONDERSDataTable();

            taGraisseur.SelectByIDNipple(dtGraisseur, _idGraisseur);
            taGraisseurGroup.SelectByIDNipple(dtGraisseurGroup, _idGroup);

            if (dtGraisseurGroup[0].LubricantsID.Equals(dtGraisseur[0].LubricantsID) && dtGraisseurGroup[0].MachineStatus.Equals(dtGraisseur[0].MachineStatus) && dtGraisseurGroup[0].ComponentID.Equals(dtGraisseur[0].ComponentID))
            {
                return true;
            }
            else
                return false;
        }

        private void InsertComponent(TreeNode _Newnode, TreeNode _DestNode)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtGraisseur = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSetTableAdapters.RFIDTableAdapter taRFID = new Project_Mint.MINTDataSetTableAdapters.RFIDTableAdapter();
            MINTDataSet.RFIDDataTable dtRFID = new MINTDataSet.RFIDDataTable();

            if (_DestNode.Name.Substring(0, 1).Equals("M"))
            {
                int idParent = 0,idComp=0;
                DialogResult reply = MessageBox.Show(RM.GetString("InsertComponentQuestion"), RM.GetString("Information"), MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (reply.Equals(DialogResult.Yes))
                {
                    taComponent.FillBy(dtComponent, Convert.ToInt32(_Newnode.Name.Substring(1)));
                    foreach (DataRow dr in dtComponent)
                    {
                        int machineId = Convert.ToInt32(_DestNode.Name.Substring(1));
                        string componentName = dr["ComponentName"].ToString();
                        taComponent.Insert(componentName, dr["ComponentDesc"].ToString(), machineId, dr["ComponentStatus"].ToString(), Convert.ToInt32(dr["DangerLevel"].ToString()),255);
                        taMach.UpdateProgRFID(255, machineId);
                        idComp = (int)taComponent.SelectMAXID();
                        taGraisseur.SelectByCompIdAndType(dtGraisseur, Convert.ToInt32(dr["ComponentID"].ToString()),1);
                        foreach (DataRow dr2 in dtGraisseur)
                        {
                            taRFID.UpdateRFID();
                            taRFID.Fill(dtRFID);

                            taGraisseur.Insert(dr2["DrawingNumber"].ToString(), dr2["NippleRef"].ToString(), dr2["TransponderName"].ToString(), Convert.ToInt32(dr2["PointType"].ToString()), Convert.ToDouble(dr2["GreaseQuantity"].ToString()), dr2["GreaseUnit"].ToString(),
                                Convert.ToInt32(dr2["Interval"].ToString()), dr2["IntervalUnit"].ToString(), Convert.ToInt32(dr2["IntervalTolerance"].ToString()), Convert.ToDouble(dr2["FirstFilling"].ToString()), dr2["Comment"].ToString(), dr2["Status"].ToString(),
                                Convert.ToDouble(dr2["RefPressure"].ToString()), Convert.ToDouble(dr2["RealPressure"].ToString()), DateTime.Now, Convert.ToInt32(dr2["LubricantsID"].ToString()), Convert.ToInt32(dr2["RoadsID"].ToString()),
                                dtRFID[0].RFID.ToString(), idComp, dr2["MachineStatus"].ToString(), DateTime.Now, -1, Convert.ToInt32(dr2["GreaseTolerance"].ToString()), Convert.ToInt32(dr2["PressureTolerance"].ToString()), 255, Convert.ToInt32(dr2["AnomalieBouchon"]), Convert.ToInt32(dr2["AnomalieFuite"])); // DSO à modifier 02/02/2015 );
                            taComponent.UpdateProgRFID(255, idComp);
                        }
                        taGraisseur.SelectByCompIdAndType(dtGraisseur, Convert.ToInt32(dr["ComponentID"].ToString()), 2);
                        foreach (DataRow dr3 in dtGraisseur)
                        {
                            taRFID.UpdateRFID();
                            taRFID.Fill(dtRFID);

                            taGraisseur.Insert(dr3["DrawingNumber"].ToString(), dr3["NippleRef"].ToString(), dr3["TransponderName"].ToString(), Convert.ToInt32(dr3["PointType"].ToString()), Convert.ToDouble(dr3["GreaseQuantity"].ToString()), dr3["GreaseUnit"].ToString(),
                                Convert.ToInt32(dr3["Interval"].ToString()), dr3["IntervalUnit"].ToString(), Convert.ToInt32(dr3["IntervalTolerance"].ToString()), Convert.ToDouble(dr3["FirstFilling"].ToString()), dr3["Comment"].ToString(), dr3["Status"].ToString(),
                                Convert.ToDouble(dr3["RefPressure"].ToString()), Convert.ToDouble(dr3["RealPressure"].ToString()), DateTime.Now, Convert.ToInt32(dr3["LubricantsID"].ToString()), Convert.ToInt32(dr3["RoadsID"].ToString()),
                                dtRFID[0].RFID.ToString(), idComp, dr3["MachineStatus"].ToString(), DateTime.Now, -1, Convert.ToInt32(dr3["GreaseTolerance"].ToString()), Convert.ToInt32(dr3["PressureTolerance"].ToString()), 255, Convert.ToInt32(dr3["AnomalieBouchon"]), Convert.ToInt32(dr3["AnomalieFuite"])); // DSO à modifier 02/02/2015 );
                            taComponent.UpdateProgRFID(255, idComp);
                            taBloc.SelectByIdNipple(dtBloc, dr3["TransponderID"].ToString());
                            if (dtBloc[0].IdParentNipple.Equals("-1"))
                            {
                                int maxId = (int)taGraisseur.SelectMaxID();
                                taBloc.Insert(maxId.ToString(), "-1");
                                idParent = maxId;
                            }
                            else
                            {
                                int maxId = (int)taGraisseur.SelectMaxID();
                                taBloc.Insert(maxId.ToString(), idParent.ToString());
                            }
                        }

                        TreeNode newAddedComponentNode = AddComponentNodeToTreeView(_DestNode, idComp.ToString(), componentName);
                        AddSubComponentNodesToTreeView(newAddedComponentNode, idComp.ToString());
                        treeView.SelectedNode = newAddedComponentNode;

                        TreeNode[] machineNodes = treeViewGroup.Nodes.Find(_DestNode.Name, true);
                        foreach (TreeNode machineNode in machineNodes)
                        {
                            string groupId = machineNode.Parent.Name.Substring(1);
                            TreeNode newlyAddedNode = AddComponentNodeToGroupTreeView(machineNode, idComp.ToString(), componentName);
                            AddSubComponentNodesToGroupTreeView(newlyAddedNode, idComp.ToString(), groupId);
                        }
                    }
                }
                else
                    MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CheckComponentExist(int _idComp, int _idMach)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();

            taComponent.FindByIDMachine(dtComponent, _idMach);
            if (dtComponent.Count > 0)
                return true;
            else
                return false;
        }

        private void InsertGroup(TreeNode _Newnode, TreeNode _DestNode)
        {
            try
            {
                if (_DestNode.Name.Substring(0, 1).Equals("C"))
                {
                    MINTDataSetTableAdapters.BLOCKTableAdapter taBlock = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
                    MINTDataSet.BLOCKDataTable dtBlock = new MINTDataSet.BLOCKDataTable();
                    MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taGraisseur = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                    MINTDataSet.TRANSPONDERSDataTable dtGraisseur = new MINTDataSet.TRANSPONDERSDataTable();
                    MINTDataSetTableAdapters.RFIDTableAdapter taRFID = new Project_Mint.MINTDataSetTableAdapters.RFIDTableAdapter();
                    MINTDataSet.RFIDDataTable dtRFID = new MINTDataSet.RFIDDataTable();
                    MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
                    int newParent = 0;

                    DialogResult reply = MessageBox.Show(RM.GetString("InsertGroupQuestion"), RM.GetString("Information"), MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                    if (reply.Equals(DialogResult.Yes))
                    {
                        //string tmp = DateTime.Now.ToString();
                        int transponderIdToCopy = Convert.ToInt32(_Newnode.Name.Substring(1));
                        TreeNode newlyCreatedBlock = null;

                        taGraisseur.SelectByIDNipple(dtGraisseur, transponderIdToCopy);
                        taRFID.UpdateRFID();
                        taRFID.Fill(dtRFID);
                        foreach (DataRow dr in dtGraisseur)
                        {
                            string blockName = dr["TransponderName"].ToString();
                            int groupId = Convert.ToInt32(dr["RoadsID"].ToString());
                            taGraisseur.Insert(dr["DrawingNumber"].ToString(), dr["NippleRef"].ToString(), blockName, Convert.ToInt32(dr["PointType"].ToString()), Convert.ToDouble(dr["GreaseQuantity"].ToString()), dr["GreaseUnit"].ToString(),
                                Convert.ToInt32(dr["Interval"].ToString()), dr["IntervalUnit"].ToString(), Convert.ToInt32(dr["IntervalTolerance"].ToString()), Convert.ToDouble(dr["FirstFilling"].ToString()), dr["Comment"].ToString(), dr["Status"].ToString(),
                                Convert.ToDouble(dr["RefPressure"].ToString()), Convert.ToDouble(dr["RealPressure"].ToString()), DateTime.Now, Convert.ToInt32(dr["LubricantsID"].ToString()), groupId,
                                dtRFID[0].RFID.ToString(), Convert.ToInt32(_DestNode.Name.Substring(1).ToString()), dr["MachineStatus"].ToString(), DateTime.Now, -1, Convert.ToInt32(dr["GreaseTolerance"].ToString()), Convert.ToInt32(dr["PressureTolerance"].ToString()),
                                255,Convert.ToInt32(dr["AnomalieBouchon"]),Convert.ToInt32(dr["AnomalieFuite"])); // DSO 3/2/15
                            taComp.UpdateProgRFID(255, Convert.ToInt32(_DestNode.Name.Substring(1).ToString()));
                            newParent = (int)taGraisseur.SelectMaxID();
                            taBlock.Insert(newParent.ToString(), "-1");

                            newlyCreatedBlock = AddBlockNodeToTreeView(_DestNode, newParent.ToString(), blockName);
                        }

                        taBlock.SelectChildFromParentID(dtBlock, transponderIdToCopy.ToString());
                        foreach (DataRow dr2 in dtBlock)
                        {
                            taGraisseur.SelectByIDNipple(dtGraisseur,Convert.ToInt32(dr2["IdNipple"].ToString()));
                            foreach (DataRow dr in dtGraisseur)
                            {
                                string transponderName = dr["TransponderName"].ToString();
                                taGraisseur.Insert(dr["DrawingNumber"].ToString(), dr["NippleRef"].ToString(), transponderName, Convert.ToInt32(dr["PointType"].ToString()), Convert.ToDouble(dr["GreaseQuantity"].ToString()), dr["GreaseUnit"].ToString(),
                                    Convert.ToInt32(dr["Interval"].ToString()), dr["IntervalUnit"].ToString(), Convert.ToInt32(dr["IntervalTolerance"].ToString()), Convert.ToDouble(dr["FirstFilling"].ToString()), dr["Comment"].ToString(), dr["Status"].ToString(),
                                    Convert.ToDouble(dr["RefPressure"].ToString()), Convert.ToDouble(dr["RealPressure"].ToString()), DateTime.Now, Convert.ToInt32(dr["LubricantsID"].ToString()), Convert.ToInt32(dr["RoadsID"].ToString()),
                                    dtRFID[0].RFID.ToString(), Convert.ToInt32(_DestNode.Name.Substring(1).ToString()), dr["MachineStatus"].ToString(), DateTime.Now, -1, Convert.ToInt32(dr["GreaseTolerance"].ToString()), Convert.ToInt32(dr["PressureTolerance"].ToString()),
                                    255,Convert.ToInt32(dr["AnomalieBouchon"]),Convert.ToInt32(dr["AnomalieFuite"])); // DSO 3/2/15
                                taComp.UpdateProgRFID(255, Convert.ToInt32(_DestNode.Name.Substring(1).ToString()));

                                int maxId = (int)taGraisseur.SelectMaxID();
                                taBlock.Insert(maxId.ToString(), newParent.ToString());

                                if (newlyCreatedBlock != null)
                                    AddTransponderNodeToTreeView(newlyCreatedBlock, maxId.ToString(), transponderName);
                            }
                        }

                        // Too many modifications possible in this case on the groups!
                        CreateTreeviewGroup();
                    }
                }
                else
                    MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void treeView_DragOver(object sender, DragEventArgs e)
        {
            
        }

        private void ChangeColor(TreeNode _node)
        {
            foreach (TreeNode tn in _node.Nodes)
            {
                tn.ForeColor = Color.Black;
                ChangeColor(tn);
            }
        }

        public byte[] Write_Paquet1()
        {
            byte[] tab = new byte[1];

            tab[0] = 1;//type


            return tab;
        }

        private delegate bool Find();

        public void ThreadTestConnection()
        {
            try
            {
                while (true)
                {
                    Thread.Sleep(1000);

                    if (ModuleConnected().Equals(true) && !ListFen.Contains("Transfert"))
                    {
                        Shutdown();
                        DataRead FenRead = new DataRead(this);
                        FenRead.ShowDialog();       
                    }
                }
            }
            catch (Exception ex) 
            {
                ex.ToString();
                //MessageBox.Show(ex.ToString());
            }
        }

        private void Shutdown()
        {
            try
            {
                myWinUsbDevice.CloseDeviceHandle();

                myDeviceManagement.StopReceivingDeviceNotifications
                    (deviceNotificationHandle);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        public bool ModuleConnected()
        {
            myDeviceDetected = false;
            if ((bool)this.Invoke(new Find(FindMyDevice)).Equals(true))
                return true;
            else
                return false;
        }

        #region Methode module
        public void SendAndReceiveViaBulkTransfers(byte[] writeTab)
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                //String dataToSend = "";
                Byte[] databuffer;
                //String formText = "";
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                //  Get data to send from the textbox.
                //dataToSend = txtBulkDataToSend.Text;
                //  Convert the String to a byte array.
                //databuffer = myEncoder.GetBytes(dataToSend);

                databuffer = writeTab;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                // If the device hasn't been detected, was removed, or timed out on a previous attempt
                // to access it, look for the device.

                //myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);

                    //if (success)
                    //{
                    //    LCommentMsg.Text = "Data sent transfer success.";
                    //}
                    //else
                    //{
                    //    LCommentMsg.Text = "Data sent transfer failed.";
                    //}

                    ReadDataViaBulkTransfer();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }


        public byte[] Write_Paquet5(int mode, int adrOctet, int nbrOctet)
        {
            byte[] tab = new byte[4];

            tab[0] = 5;//type
            tab[1] = Convert.ToByte(mode); //1=lecture de log,2=lecture des modifs,3=lecture adresse memoire
            tab[2] = Convert.ToByte(adrOctet);
            tab[3] = Convert.ToByte(nbrOctet);

            return tab;
        }

        private Boolean FindMyDevice()
        {
            Boolean deviceFound;
            String devicePathName = "";
            //Boolean lastDevice;
            Boolean success;

            try
            {
                if (!(myDeviceDetected))
                {

                    //  Convert the device interface GUID String to a GUID object: 

                    System.Guid winUsbDemoGuid =
                        new System.Guid(WINUSB_DEMO_GUID_STRING);

                    // Fill an array with the device path names of all attached devices with matching GUIDs.

                    deviceFound = myDeviceManagement.FindDeviceFromGuid
                        (winUsbDemoGuid,
                        ref devicePathName);

                    if (deviceFound == true)
                    {
                        success = myWinUsbDevice.GetDeviceHandle(devicePathName);

                        if (success)
                        {
                            //LEtatModule.Text = "CONNECTED";
                            //LEtatModule.BackColor = Color.Green;

                            myDeviceDetected = true;

                            // Save DevicePathName so OnDeviceChange() knows which name is my device.

                            myDevicePathName = devicePathName;
                        }
                        else
                        {
                            // There was a problem in retrieving the information.

                            myDeviceDetected = false;
                            myWinUsbDevice.CloseDeviceHandle();
                        }
                    }

                    if (myDeviceDetected)
                    {

                        // The device was detected.
                        // Register to receive notifications if the device is removed or attached.

                        success = myDeviceManagement.RegisterForDeviceNotifications
                            (myDevicePathName,
                            frmMy.Handle,
                            winUsbDemoGuid,
                            ref deviceNotificationHandle);

                        if (success)
                        {
                            myWinUsbDevice.InitializeDevice();

                            //Commented out due to unreliable response from WinUsb_QueryDeviceInformation.                            
                            //DisplayDeviceSpeed(); 
                        }
                    }
                    else
                    {
                        //LEtatModule.Text = "DISCONNECTED";
                        //LEtatModule.BackColor = Color.Red;
                    }
                }
                else
                {
                    //LEtatModule.Text = "CONNECTED";
                    //LEtatModule.BackColor = Color.Green;
                }

                return myDeviceDetected;

            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void SendData(byte[] writeTab)
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                //String dataToSend = "";
                Byte[] databuffer;
                //String formText = "";
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = writeTab;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                // If the device hasn't been detected, was removed, or timed out on a previous attempt
                // to access it, look for the device.

                myDeviceDetected = FindMyDevice();
                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);

                    //if (success)
                    //{
                    //    LCommentMsg.Text = "Data sent transfer success.";
                    //}
                    //else
                    //{
                    //    LCommentMsg.Text = "Data sent transfer failed.";
                    //}
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }
        
        private void ReadDataViaBulkTransfer()
        {

            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            //  Define a delegate for the ReadViaBulkTransfer method of WinUsbDevice.

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                //  The BeginInvoke method calls MyWinUsbDevice.ReadViaBulkTransfer to attempt 
                //  to read data. The method has the same parameters as ReadViaBulkTransfer,
                //  plus two additional parameters:
                //  GetReceivedBulkData is the callback routine that executes when 
                //  ReadViaBulkTransfer returns.
                //  MyReadFromDeviceDelegate is the asynchronous delegate object.

                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetReceivedBulkData),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void ReadData()
        {

            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            //  Define a delegate for the ReadViaBulkTransfer method of WinUsbDevice.

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                //  The BeginInvoke method calls MyWinUsbDevice.ReadViaBulkTransfer to attempt 
                //  to read data. The method has the same parameters as ReadViaBulkTransfer,
                //  plus two additional parameters:
                //  GetReceivedBulkData is the callback routine that executes when 
                //  ReadViaBulkTransfer returns.
                //  MyReadFromDeviceDelegate is the asynchronous delegate object.

                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetData),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetData(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            //String receivedtext = "";
            Boolean success = false;

            try
            {
                receivedDataBuffer = null;

                // Define a delegate using the IAsyncResult object.

                ReadFromDeviceDelegate deleg =
                    ((ReadFromDeviceDelegate)(ar.AsyncState));

                // Get the IAsyncResult object and the values of other paramaters that the
                // BeginInvoke method passed ByRef.

                deleg.EndInvoke
                    (ref receivedDataBuffer,
                    ref bytesRead,
                    ref success, ar);

                // Display the received data in the form's list box.

                if ((ar.IsCompleted && success))
                {
                    dataBuffer= receivedDataBuffer;
                }
                else
                {
                    dataBuffer=null;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetReceivedBulkData(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            //String receivedtext = "";
            Boolean success = false;

            try
            {
                receivedDataBuffer = null;

                // Define a delegate using the IAsyncResult object.

                ReadFromDeviceDelegate deleg =
                    ((ReadFromDeviceDelegate)(ar.AsyncState));

                // Get the IAsyncResult object and the values of other paramaters that the
                // BeginInvoke method passed ByRef.

                deleg.EndInvoke
                    (ref receivedDataBuffer,
                    ref bytesRead,
                    ref success, ar);

                // Display the received data in the form's list box.

                if ((ar.IsCompleted && success))
                {
                    MyMarshalToForm("Comment", "Data received via bulk transfer.");

                    //  Convert the received bytes to a String for display.
                    string StringIWant = BitConverter.ToString(receivedDataBuffer);
                    //receivedtext = myEncoder.GetString(receivedDataBuffer);
                    //System.Text.UTF8Encoding enc = new System.Text.UTF8Encoding();
                    //receivedtext = enc.GetString(receivedDataBuffer);
                    MyMarshalToForm("ShowResult", StringIWant);
                }
                else
                {
                    MyMarshalToForm("Comment", "The attempt to read bulk data has failed.");
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void MyMarshalToForm(String action, String textToDisplay)
        {
            object[] args = { action, textToDisplay };
            MarshalToForm MarshalToFormDelegate = null;

            try
            {
                //  The AccessForm routine contains the code that accesses the form.

                MarshalToFormDelegate = new MarshalToForm(AccessForm);

                //  Execute AccessForm, passing the parameters in args.

                base.Invoke(MarshalToFormDelegate, args);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void AccessForm(String action, String formText)
        {
            try
            {
                //  Select an action to perform on the form:

                switch (action)
                {
                    case "ShowResult":
                        MessageBox.Show(formText);
                        break;
                    case "Comment":
                        MessageBox.Show(formText);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        #endregion

        private void ajouterMachineAuGroupeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listFen.Contains("GroupTransponder"))
                    FenGroupTransponder.Close();
                FenGroupTransponder = new GroupTransponder(currentUser, Convert.ToInt32(treeViewGroup.SelectedNode.Name.Substring(1).ToString()), 3, this);
                FenGroupTransponder.MdiParent = this;
                FenGroupTransponder.WindowState = FormWindowState.Maximized;
                FenGroupTransponder.Show();
                listFen.Add("GroupTransponder");
            }
            catch (Exception ex) { ex.ToString();  MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void supprimerGroupeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listFen.Contains("GroupTransponder"))
                    FenGroupTransponder.Close();
                FenGroupTransponder = new GroupTransponder(currentUser, Convert.ToInt32(treeViewGroup.SelectedNode.Name.Substring(1).ToString()), constDel, this);
                FenGroupTransponder.MdiParent = this;
                FenGroupTransponder.WindowState = FormWindowState.Maximized;
                FenGroupTransponder.Show();
                listFen.Add("GroupTransponder");
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void afficherDétailsToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            string str = string.Empty;
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup=new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            string[] split = null;

            if (!treeViewGroup.SelectedNode.Name.Equals("root"))
            {
                taGroup.SelectByID(dtGroup, Convert.ToInt32(treeViewGroup.SelectedNode.Name.Substring(1).ToString()));
                if (dtGroup.Count > 0)
                {
                    split = dtGroup[0].ListeNumMachine.Split(';');
                    str = "Machine(s) : " + (Convert.ToInt32(split.Length) - 1);
                }
                else
                    str = "Machine(s) : 0";

                int cptC = 0, cptG = 0;
                foreach (string idMach in split)
                {
                    if (!idMach.Equals(""))
                    {
                        taComponent.FindByIDMachine(dtComponent, Convert.ToInt32(idMach));
                        foreach (DataRow dr in dtComponent)
                        {
                            cptC += 1;
                            cptG = cptG + (int)taTransponder.SelectCountCompId(Convert.ToInt32(dr["ComponentID"].ToString()));
                        }
                    }
                }

                str = str + ";Composant(s) :  " + cptC;
                str = str + ";Nipple(s) :  " + cptG;

                Details FenDetails = new Details(treeViewGroup.SelectedNode.Name.ToString(), str);
                FenDetails.Show();
            }
            else
                MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void etendreToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            ExpandNode(treeViewGroup.SelectedNode);
        }

        private void masquerToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            CollapseNode(treeViewGroup.SelectedNode);
        }

        private void ajouterGroupeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (listFen.Contains("GroupTransponder"))
                    FenGroupTransponder.Close();
                FenGroupTransponder = new GroupTransponder(currentUser, -1, constAdd, this);
                FenGroupTransponder.MdiParent = this;
                FenGroupTransponder.WindowState = FormWindowState.Maximized;
                FenGroupTransponder.Show();
                listFen.Add("GroupTransponder");
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("SelectElem"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void afficherDétailsToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string str = string.Empty;
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTransponder = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();

            string[] split = null;
            int cptM = 0, cptC = 0, cptT = 0,cptG=0;

            taGroup.Fill(dtGroup);
            foreach (DataRow dr in dtGroup)
            {
                cptG += 1;
                split = dr["ListeNumMachine"].ToString().Split(';');
                cptM = cptM + split.Length - 1;
                foreach (string idMach in split)
                {
                    if (!idMach.Equals(""))
                    {
                        taComponent.FindByIDMachine(dtComp, Convert.ToInt32(idMach));
                        foreach (DataRow dr2 in dtComp)
                        {
                            cptC += 1;
                            cptT = cptT + (int)taTransponder.SelectCountCompId(Convert.ToInt32(dr2["ComponentID"].ToString()));
                        }
                    }
                }
            }

            str = "Groupe(s) : " + cptG;
            str = str + ";Machine(s) : " + cptM;
            str = str + ";Composant(s) :  " + cptC;
            str = str + ";Nipple(s) :  " + cptT;

            Details FenDetails = new Details(treeViewGroup.SelectedNode.Name.ToString(), str);
            FenDetails.Show();
        }

        private void etendreToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            ExpandNode(treeViewGroup.SelectedNode);
        }

        private void masquerToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            CollapseNode(treeViewGroup.SelectedNode);
        }

        private void treeViewGroup_DragDrop(object sender, DragEventArgs e)
        {
            TreeNode NewNode;

            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false))
            {
                System.Drawing.Point pt = ((TreeView)sender).PointToClient(new System.Drawing.Point(e.X, e.Y));
                TreeNode DestinationNode = ((TreeView)sender).GetNodeAt(pt);
                NewNode = (TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode");
                if (DestinationNode.Name != NewNode.Name)
                {
                    if (NewNode.Name.Substring(0, 1).Equals("M"))
                        InsertMachineInGroupe(NewNode, DestinationNode);
                }
                else
                    MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                CreateTreeviewGroup();
            }
        }

        private void InsertMachineInGroupe(TreeNode _NewNode, TreeNode _DestNode)
        {
            try
            {
                DialogResult reply = MessageBox.Show(RM.GetString("InsertMachineInGroup"), RM.GetString("Information"), MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (reply.Equals(DialogResult.Yes))
                {
                    MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                    MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                    string list = string.Empty;

                    if (_DestNode.Name.Substring(0, 1).Equals("P"))
                    {
                        taGroup.SelectByID(dtGroup, Convert.ToInt32(_DestNode.Name.Substring(1)));
                        list = dtGroup[0].ListeNumMachine;
                        list = list + _NewNode.Name.Substring(1).ToString() + ";";
                        taGroup.UpdateListMachFromID(list, Convert.ToInt32(_DestNode.Name.Substring(1)));
                    }
                    else
                        MessageBox.Show(RM.GetString("InsertNotPossible"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void treeViewGroup_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.AllowedEffect; 
        }

        private void treeViewGroup_ItemDrag(object sender, ItemDragEventArgs e)
        {
            DoDragDrop(e.Item, DragDropEffects.Move);
        }

        private void supprimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult reply = MessageBox.Show(RM.GetString("DelMachineInGroup"), RM.GetString("Information"), MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (reply.Equals(DialogResult.Yes))
                {
                    MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
                    MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
                    string list = string.Empty,tmp=string.Empty;
                    string[] split = null;

                    taGroup.SelectByID(dtGroup, Convert.ToInt32(treeViewGroup.SelectedNode.Parent.Name.Substring(1)));
                    list = dtGroup[0].ListeNumMachine;
                    split = list.Split(';');
                    foreach (string str in split)
                    {
                        if (!str.Equals(""))
                        {
                            if (!str.Equals(treeViewGroup.SelectedNode.Name.Substring(1)))
                                tmp = tmp + str + ";";
                        }
                    }
                    taGroup.UpdateListMachFromID(tmp, Convert.ToInt32(treeViewGroup.SelectedNode.Parent.Name.Substring(1)));
                    treeViewGroup.Nodes.Remove(treeViewGroup.SelectedNode);
                }
                
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void statistiqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UnselectTreeSelected();
            FlagChangeEvent = true;
            if (listFen.Contains("Statistic"))
            {
                FenStat.Focus();
                //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
            }
            else
            {
                FenStat = new Statistic(currentUser, this);
                FenStat.MdiParent = this;
                FenStat.WindowState = FormWindowState.Maximized;
                FenStat.Show();
                listFen.Add("Statistic");
            }
        }

        private void OpenBackGround()
        {
            FenBackground = new BackGround();
            FenBackground.MdiParent = this;
            FenBackground.WindowState = FormWindowState.Maximized;
            FenBackground.Show();
        }

        private void backupBaseDeDonnéesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                MINTDataSetTableAdapters.QueriesTableAdapter taQuerie = new Project_Mint.MINTDataSetTableAdapters.QueriesTableAdapter();

                saveFileDialog1.Filter = "bak files (*.bak)|*.bak";
                saveFileDialog1.FilterIndex = 2;
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    taQuerie.BACKUP_DATABASE(saveFileDialog1.FileName);
                    MessageBox.Show(RM.GetString("BackupSave") + saveFileDialog1.FileName, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex) {
                string msg = ex.Message;
                MessageBox.Show(RM.GetString("ErrorRight"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void calendarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            UnselectTreeSelected();
            FlagChangeEvent = true;
            if (listFen.Contains("Calendar"))
            {//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                FenAgenda.Focus();
            }
            else
            {
                FenAgenda = new Calendar(this);
                FenAgenda.MdiParent = this;
                FenAgenda.WindowState = FormWindowState.Maximized;
                FenAgenda.Show();
                listFen.Add("Calendar");
            }

        }

        private void planificationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            UnselectTreeSelected();
            FlagChangeEvent = true;
            if (listFen.Contains("Planification"))
            {
                FenPlanif.Focus();
                //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
            }
            else
            {
                FenPlanif = new Planification(currentUser);
                FenPlanif.MdiParent = this;
                FenPlanif.WindowState = FormWindowState.Maximized;
                FenPlanif.Show();
                listFen.Add("Planification");
            }
        }
       
        private void machinesToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;

            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColMachine") ;
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColMacNbr");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColMacName");
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColCommentaire");
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColMacStatus");
            #endregion

            //Remplissage des données
            taMach.SelectExportData(dtMach);
            int row = 3;
            foreach (DataRow dr in dtMach)
            {
                xlWorkSheet.Cells[row, 1] = dr["MachineNumber"].ToString();
                xlWorkSheet.Cells[row, 2] = dr["MachineName"].ToString();
                xlWorkSheet.Cells[row, 3] = dr["MachineDesc"].ToString();
                xlWorkSheet.Cells[row, 4] = dr["MachineStatut"].ToString();
                row += 1;
            }

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "e2");
                chartRange.Font.Bold = true;
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }        
        }

        private void composantsToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;

            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColComposant");
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColCompNom");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColCommentaire");
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColMacID");
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColCompStatus");
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColDangerlvl");
            #endregion

            //Remplissage des données
            taComp.SelectExportData(dtComp);
            int row = 3;
            foreach (DataRow dr in dtComp)
            {
                xlWorkSheet.Cells[row, 1] = dr["ComponentName"].ToString();
                xlWorkSheet.Cells[row, 2] = dr["ComponentName"].ToString();
                xlWorkSheet.Cells[row, 3] = dr["MachineryID"].ToString();
                xlWorkSheet.Cells[row, 4] = dr["ComponentStatus"].ToString();
                xlWorkSheet.Cells[row, 5] = dr["DangerLevel"].ToString();
                row += 1;
            }

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "f2");
                chartRange.Font.Bold = true;
                //chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }
        }

        private void nipplesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;

            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColGraisseur");
            //xlWorkSheet.Cells[2, 1] = "Drawing Number";
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColGrType"); 
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColGrNom"); 
            //xlWorkSheet.Cells[2, 4] = "Point Type";
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColGrQty");
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColGrUnit");
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColInterval");
            xlWorkSheet.Cells[2, 6] = RM.GetString("ColIntervalUnit");
            xlWorkSheet.Cells[2, 7] = RM.GetString("ColIntervalTol"); 
            //xlWorkSheet.Cells[2, 10] = "First Filling";
            //xlWorkSheet.Cells[2, 11] = "Comment";
            xlWorkSheet.Cells[2, 8] = RM.GetString("ColStatus");
            xlWorkSheet.Cells[2, 9] = RM.GetString("ColRefPres");
            //xlWorkSheet.Cells[2, 14] = "Real Pressure";
            xlWorkSheet.Cells[2, 10] = RM.GetString("ColLubID");
            //xlWorkSheet.Cells[2, 16] = "RFID";
            xlWorkSheet.Cells[2, 11] = RM.GetString("ColCompID");
            xlWorkSheet.Cells[2, 12] = RM.GetString("ColMacStatus");
            //xlWorkSheet.Cells[2, 13] = "RFID";
            #endregion

            //Remplissage des données
            taNipple.SelectExportData(dtNipple);
            int row = 3;
            foreach (DataRow dr in dtNipple)
            {
                xlWorkSheet.Cells[row, 1] = dr["NippleRef"].ToString();
                xlWorkSheet.Cells[row, 2] = dr["TransponderName"].ToString();
                xlWorkSheet.Cells[row, 3] = dr["GreaseQuantity"].ToString();
                xlWorkSheet.Cells[row, 4] = dr["GreaseUnit"].ToString();
                xlWorkSheet.Cells[row, 5] = dr["Interval"].ToString();
                xlWorkSheet.Cells[row, 6] = dr["IntervalUnit"].ToString();
                xlWorkSheet.Cells[row, 7] = dr["IntervalTolerance"].ToString();
                xlWorkSheet.Cells[row, 8] = dr["Status"].ToString();
                xlWorkSheet.Cells[row, 9] = dr["RefPressure"].ToString();
                xlWorkSheet.Cells[row, 10] = dr["LubricantsID"].ToString();
                xlWorkSheet.Cells[row, 11] = dr["ComponentID"].ToString();
                xlWorkSheet.Cells[row, 12] = dr["MachineStatus"].ToString();
                row+=1;
            }

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "m2");
                chartRange.Font.Bold = true;
                //chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }
        }

        private void lubrifiantsToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;

            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            #region SetColumnName
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColLubrifiant") ;
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColLubName");
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColLubStatus");
            #endregion

            //Remplissage de données
            int row = 3;
            taLub.SelectExportData(dtLub);
            foreach (DataRow dr in dtLub)
            {
                xlWorkSheet.Cells[row, 1] = dr["LubricantName"].ToString();
                xlWorkSheet.Cells[row, 2] = dr["LubricantStatus"].ToString();
                row += 1;
            }

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a1", "c2");
                chartRange.Font.Bold = true;
                //chartRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Green);
                chartRange.EntireColumn.AutoFit();
                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }
        }

        public void SearchNode(string txt)
        {
            FindNodeInHierarchy(treeView.Nodes, txt);
        }

        public bool m_bNodeFound = false;
        
        private void FindNodeInHierarchy(TreeNodeCollection nodes, string strSearchValue)
        {           

            for (int iCount = 0; iCount < nodes.Count; iCount++)
            {
                if (nodes[iCount].Text.ToUpper().Contains(strSearchValue.ToUpper()))
                {
                    treeView.SelectedNode = nodes[iCount];
                    treeView.Select();
                    m_bNodeFound = true;
                    return;
                }
                else
                {
                    m_bNodeFound = false;
                }
                //expand the nodes
                nodes[iCount].Expand();
                //Recursively search the text in the child nodes
                FindNodeInHierarchy(nodes[iCount].Nodes, strSearchValue);
                if (m_bNodeFound)
                {
                    return;
                }
                //collapses the nodes
                nodes[iCount].Collapse();
                //return;
            }
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            if (listFen.Contains("Search"))
            {
                FenSearch.Focus();
                //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
            }
            else
            {
                FenSearch = new Search(this);
                FenSearch.Show();
                listFen.Add("Search");
            }
        }

        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            //MessageBox.Show(e.Node.Name.ToString());
            LastNodeSelected = e.Node.Name.ToString();
            switch (e.Node.Name.Substring(0, 1))
            {
                case "r"://Root
                    break;
                case "M"://Machine
                    if (dtRights[0].MachConsult.ToString().Equals("True"))
                    {
                        if (listFen.Contains("Machine"))
                            FenMachinery.Close();
                        OpenMachinery(e.Node.Name, constRead);
                    }
                    else
                        MessageBox.Show(RM.GetString("NoMachCons"),RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
                    break;
                case "C"://Composant
                    if (dtRights[0].CompConsult.ToString().Equals("True"))
                    {
                        if (listFen.Contains("Composant"))
                            FenComponent.Close();
                        OpenComponent(e.Node.Name, constRead);
                    }
                    else
                        MessageBox.Show(RM.GetString("NoMachCons"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    break;
                case "G"://Graisseur
                    if (dtRights[0].NippleConsult.ToString().Equals("True"))
                    {
                        if (listFen.Contains("Transponder"))
                            FenTransponder.Close();
                        OpenNipple(e.Node.Name, constRead);
                    }
                    else
                        MessageBox.Show(RM.GetString("NoMachCons"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    break;
                case "B"://bloc
                    if (dtRights[0].NippleConsult.ToString().Equals("True"))
                    {
                        if (listFen.Contains("Transponder"))
                            FenTransponder.Close();
                        OpenNipple(e.Node.Name, constRead);
                    }
                    else
                        MessageBox.Show(RM.GetString("NoMachCons"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    break;
            }
        }

        private void treeViewGroup_AfterSelect(object sender, TreeViewEventArgs e)
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            //MessageBox.Show(e.Node.Name.ToString());
            switch (e.Node.Name.Substring(0, 1))
            {
                case "r"://Root
                    break;
                case "M"://Machine
                    //if (listFen.Contains("Machine"))
                    //    FenMachinery.Close();
                    //OpenMachinery(e.Node.Name, constRead);
                    break;
                case "C"://Composant
                    //if (listFen.Contains("Composant"))
                    //    FenComponent.Close();
                    //OpenComponent(e.Node.Name, constRead);
                    break;
                case "G"://Graisseur
                    //if (listFen.Contains("Transponder"))
                    //    FenTransponder.Close();
                    //OpenNipple(e.Node.Name, constRead);
                    break;
                case "P"://GROUPE
                    if (dtRights[0].GroupeConsult.ToString().Equals("True"))
                    {
                        if (listFen.Contains("GroupTransponder"))
                            FenGroupTransponder.Close();
                        OpenGroupe(e.Node.Name, constRead);
                    }
                    else
                        MessageBox.Show(RM.GetString("NoMachCons"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    break;
                case "B"://bloc
                    //if (listFen.Contains("Transponder"))
                    //    FenTransponder.Close();
                    //OpenNipple(e.Node.Name, constRead);
                    break;
            }
        }

        private void FenPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                FenLogin.Show();
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void restaurationBaseDeDonnéesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.QueriesTableAdapter taQuerie = new Project_Mint.MINTDataSetTableAdapters.QueriesTableAdapter();

            try
            {
               openFileDialog1.Filter = "bak files (*.bak)|*.bak";  
               openFileDialog1.Title = "Select a backup file"; 
               if ( openFileDialog1.ShowDialog() == DialogResult.OK )
               {
                   taQuerie.RESTORE_DATABASE(openFileDialog1.FileName);
                   MessageBox.Show("Restauration de la base de données terminée...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
               }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void FenPrincipal_SizeChanged(object sender, EventArgs e)
        {
            //CreateTreeview();
            //CreateTreeviewGroup();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists("Documentation\\" + RM.GetString("HelpFile")) == false)
                {
                    MessageBox.Show(RM.GetString("MsgNoHelpFileFound"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    System.Diagnostics.Process.Start("Documentation\\" + RM.GetString("HelpFile"));
                }

                //KPU  17-11-2016 ouverture du PDF à la racine
                //System.Diagnostics.Process.Start("UserGuide.pdf");

                /*XmlDocument config = new XmlDocument();
                config.Load("Config.xml");
                string PathFile = config.SelectSingleNode("/config/pathManual/@path").Value;
                System.Diagnostics.Process.Start(PathFile);*/
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void créationFichierTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            FlagChangeEvent = true;
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;
            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            xlApp = new Excel.Application(); //.ApplicationClass();
            xlWorkBook = xlApp.Workbooks.Add();
            //xlWorkBook = xlApp.Workbooks.Add(Type.Missing);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            taConfig.Fill(dtConfig);
            // DSO 3/2/15 : ajout 2 colonnes
            #region SetColumnName 
            //xlWorkSheet.Cells[1, 1] = "ARBORESCENCE SIMPLIFIEE";
            //xlWorkSheet.Cells[2, 1] = "LIGNE (10 car. max)";
            //xlWorkSheet.Cells[2, 2] = "SECTION (10 car. max)";
            //xlWorkSheet.Cells[2, 3] = "MACHINE (10 car. max)";
            //xlWorkSheet.Cells[2, 4] = "EQUIPEMENT (10 car. max)";
            //xlWorkSheet.Cells[2, 5] = "COMPOSANT (10 car. max)";
            //xlWorkSheet.Cells[2, 6] = "NOM DU POINT DE GRAISSAGE (10 car. max)";
            //xlWorkSheet.Cells[2, 7] = "NBR DE POINT DE GRAISSAGE";
            //xlWorkSheet.Cells[2, 8] = "TYPE DE GRAISSEUR (1:COUDE;2:PLAT;3:DROIT)";
            //xlWorkSheet.Cells[2, 9] = "CRITICITE DU GRAISSEUR (Entrer un nombre)";
            //xlWorkSheet.Cells[2, 10] = "COMMENTAIRE (400 car. max)";
            //xlWorkSheet.Cells[2, 11] = "MESSAGE MODULE (0-5)";
            //xlWorkSheet.Cells[2, 12] = "TYPE DE POINT (BLOC-IND.)";
            //xlWorkSheet.Cells[2, 13] = "LUBRIFIANTS (14 car. max)";
            //xlWorkSheet.Cells[2, 14] = "ETAT MACHINE (ARRET ou MARCHE)";
            //xlWorkSheet.Cells[2, 15] = "QUANTITE GRAISSE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            //xlWorkSheet.Cells[2, 16] = "PRESSION MIN (bar)"; // pression min / dso 1/7/2015
            //xlWorkSheet.Cells[2, 17] = "PRESSION MAX (bar)";
            //xlWorkSheet.Cells[2, 18] = "FREQUENCE (Entrer un nombre)";
            //xlWorkSheet.Cells[2, 19] = "UNITE FREQUENCE(SEM,JOUR,MOIS,ANNEE)";
            //xlWorkSheet.Cells[2, 20] = "DERNIERE DATE DE GRAISSAGE";
            //xlWorkSheet.Cells[2, 21] = "TOLERANCE QUANTITE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            
            //xlWorkSheet.Cells[2, 22] = "TOLERANCE FREQUENCE (jours)";
            //xlWorkSheet.Cells[2, 23] = "ANOMALIE FUITE 0-100";
            //xlWorkSheet.Cells[2, 24] = "ANOMALIE BOUCHON 0-100";
            //xlWorkSheet.Cells[2, 25] = "INFOS (15 car. max)";  // anc 23
            //xlWorkSheet.Cells[2, 26] = "RFID (NE PAS TOUCHER CETTE COLONNE)"; // anc 24
            //xlWorkSheet.Cells[2, 27] = "GROUPE (NE PAS TOUCHER CETTE COLONNE)"; // anc 25

            xlWorkSheet.Cells[1, 1] = RM.GetString("ColArbo"); //"ARBORESCENCE SIMPLIFIEE";
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColLig");//"LIGNE (10 car. max)";
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColSec");//"SECTION (10 car. max)";
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColMac");//"MACHINE (10 car. max)";
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColEq");//"EQUIPEMENT (10 car. max)";
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColComp");//"COMPOSANT (10 car. max)";
            xlWorkSheet.Cells[2, 6] = RM.GetString("ColNomGr");//"NOM DU POINT DE GRAISSAGE (10 car. max)";
            xlWorkSheet.Cells[2, 7] = RM.GetString("ColNbrGr");//"NBR DE POINT DE GRAISSAGE";
            xlWorkSheet.Cells[2, 8] = RM.GetString("ColTypGr");//"TYPE DE GRAISSEUR (1:COUDE;2:PLAT;3:DROIT)";
            xlWorkSheet.Cells[2, 9] = RM.GetString("ColCritGr");//"CRITICITE DU GRAISSEUR (Entrer un nombre)";
            xlWorkSheet.Cells[2, 10] = RM.GetString("ColCom");//"COMMENTAIRE (400 car. max)";
            xlWorkSheet.Cells[2, 11] = RM.GetString("ColMod");//"MESSAGE MODULE (0-5)";
            xlWorkSheet.Cells[2, 12] = RM.GetString("ColTypPt");//"TYPE DE POINT (BLOC-IND.)";
            xlWorkSheet.Cells[2, 13] = RM.GetString("ColLub");//"LUBRIFIANTS (14 car. max)";
            xlWorkSheet.Cells[2, 14] = RM.GetString("ColEtat");//"ETAT MACHINE (ARRET ou MARCHE)";
            xlWorkSheet.Cells[2, 15] = RM.GetString("ColQtyGr") + dtConfig[0].GreaseUnity.ToString() + ")"; //"QUANTITE GRAISSE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[2, 16] = RM.GetString("ColPresMn");//"PRESSION MIN (bar)";
            xlWorkSheet.Cells[2, 17] = RM.GetString("ColPresMx");//"PRESSION MAX (bar)";
            xlWorkSheet.Cells[2, 18] = RM.GetString("ColFreq");//"FREQUENCE (Entrer un nombre)";
            xlWorkSheet.Cells[2, 19] = RM.GetString("ColUFreq");//"UNITE FREQUENCE(SEM,JOUR,MOIS,ANNEE)";
            xlWorkSheet.Cells[2, 20] = RM.GetString("ColDateGr");//"DERNIERE DATE DE GRAISSAGE";
            xlWorkSheet.Cells[2, 21] = RM.GetString("ColTolQty") + dtConfig[0].GreaseUnity.ToString() + ")"; //"TOLERANCE QUANTITE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[2, 22] = RM.GetString("ColTolFreq");//"TOLERANCE FREQUENCE (jours)";
            xlWorkSheet.Cells[2, 23] = RM.GetString("ColAnoFt");//"ANOMALIE FUITE 0-100";   // 22
            xlWorkSheet.Cells[2, 24] = RM.GetString("ColAnoBch");//"ANOMALIE BOUCHON 0-100"; // 23
            xlWorkSheet.Cells[2, 25] = RM.GetString("ColInfo");//"INFOS (15 car. max)";  // anc 23  / 0 :22 -> 24
            xlWorkSheet.Cells[2, 26] = RM.GetString("ColRFID");//"RFID (NE PAS TOUCHER CETTE COLONNE)"; // anc 24  / 0 :23 -> 25
            xlWorkSheet.Cells[2, 27] = RM.GetString("ColGroupe");//"GROUPE (NE PAS TOUCHER CETTE COLONNE)"; // anc 25  / 0 :24 -> 26
            #endregion

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;

            if (result == DialogResult.OK)
            {
                chartRange = xlWorkSheet.get_Range("a2", "e2");
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);


                chartRange = xlWorkSheet.get_Range("g2", "h2");
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);


                chartRange = xlWorkSheet.get_Range("k2", "s2");
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);

                chartRange = xlWorkSheet.get_Range("u2", "v2");
                chartRange.Font.Bold = true;
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);

                chartRange = xlWorkSheet.get_Range("a2", "x2");
                chartRange.Font.Bold = true;
                chartRange.EntireColumn.AutoFit();

                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);

                MessageBox.Show(RM.GetString("AddDBMsg"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        

        public bool CheckCellNumber(object obj)
        {
            if (Equals(obj, null))
            {
                return false;
            }

            Type objType = obj.GetType();
            objType = Nullable.GetUnderlyingType(objType) ?? objType;

            if (objType.IsPrimitive)
            {
                return objType != typeof(bool) &&
                    objType != typeof(char) &&
                    objType != typeof(IntPtr) &&
                    objType != typeof(UIntPtr);
            }

            return objType == typeof(decimal);
        }

        public bool CheckCellString(object obj)
        {
            if (Equals(obj, null))
            {
                return false;
            }

            Type objType = obj.GetType();
            objType = Nullable.GetUnderlyingType(objType) ?? objType;

            if (objType.IsPrimitive)
            {
                return objType != typeof(bool) &&
                    objType != typeof(char) &&
                    objType != typeof(IntPtr) &&
                    objType != typeof(UIntPtr);
            }

            return objType == typeof(string);
        }

        private void importationArborescenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlagChangeEvent = true;
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.RFIDTableAdapter taRFID = new Project_Mint.MINTDataSetTableAdapters.RFIDTableAdapter();
            MINTDataSet.RFIDDataTable dtRFID = new MINTDataSet.RFIDDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub=new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub=new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBlock = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBlock = new MINTDataSet.BLOCKDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.NIPPLESTableAdapter taNipple =new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
            MINTDataSet.NIPPLESDataTable dtNipple =new MINTDataSet.NIPPLESDataTable();

            string message = "";

            openFileDialog1.Title = RM.GetString("OpenFileTitle");
            openFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            //openFileDialog1.InitialDirectory = System.Windows.Forms.Application.ExecutablePath;//  @"C:\"
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Excel.Application excelApp = null;
                Excel.Workbook wb = null;
                Excel.Workbooks wbs = null;
                //Excel.Sheets sheets = null;
                Excel.Worksheet newSheet = null;
                //bool flag = true;
                bool flagDelete = false;
                bool flagIgnoreGroupsFromImport = true;
                Array myvalues;
                int cpt = 0;
                int maxRFID = -1;
                int alreadyGroupedNipples = 0;
                try
                {
                    FileInfo file = new FileInfo(openFileDialog1.FileName.ToString());
                    if (file.Exists)
                    {
                        // 02/08/2017 DSO : 
                        CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
                        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
                        excelApp = new Excel.Application();
                        // excelApp = new Excel.Application(); dso 6/2/15
                        wbs = excelApp.Workbooks; // .Worksheets; // <-- the important part
                        wb = wbs.Open(openFileDialog1.FileName.ToString(), 0, false, 5, "", "",
                                                            false, XlPlatform.xlWindows, "",
                                                            true, false, 0, true, false, false);

                        System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

                        newSheet = (Excel.Worksheet)wb.ActiveSheet;

                        Excel.Range range = newSheet.get_Range("A1", "b1".ToString());
                        myvalues = (System.Array)range.Cells.Value2;
                        string[] strArray = ConvertToStringArray(myvalues);

                        // Check that file content is compliant - file "type"
                        if (strArray[0].Equals("ARBORESCENCE SIMPLIFIEE") || strArray[0].Equals("SIMPLIFIED TREEVIEW") || strArray[0].Equals("ARVORE SIMPLIFICADA"))
                        {

                            // Check that file content is compliant - column headers non void (== enough columns (?))
                            range = newSheet.get_Range("A2", "AA2");
                            myvalues = (System.Array)range.Cells.Value2;
                            for (int col = 1; col <= myvalues.Length; col++)
                            {
                                if (myvalues.GetValue(1, col).ToString() == "")
                                {
                                    //excelApp.Quit();
                                    //releaseObject(newSheet);
                                    //releaseObject(workbook);
                                    //releaseObject(excelApp);
                                    MessageBox.Show(message, "Mauvaise version du fichier Excel.");
                                    return;
                                }
                            }

                            range = newSheet.get_Range("A3", "AA3");
                            myvalues = (System.Array)range.Cells.Value2;
                            strArray = ConvertToStringArray(myvalues);
                            if (strArray[25].ToString().Trim().Equals("")) // DSO 3/2/15
                                taRFID.UpdateSetRFIDUnique(1);
                            taNipple.Fill(dtNipple);
                            uint c = 0;

                            Excel.Range usedRange = newSheet.UsedRange;

                            // vérification
                            for (int i = 3; i <= usedRange.Rows.Count; i++)
                            {

                                range = newSheet.get_Range("A" + i.ToString(), "AA" + i.ToString());
                                myvalues = (System.Array)range.Cells.Value2;
                                strArray = ConvertToStringArray(myvalues);

                                if (strArray[0].ToString().Trim().Length < 1) break;

                                string ligne = "", section = "", machine = "", equip = "", comp = "", nomPoint = "", comment = "", typePoint = "", lub = "", Etat = "", UniteFrequ = "", infos = "", anoFuite = "", anoBouchon = "", dateDerGraissage = "", pressionMin = "", pressionMax = "";
                                // A : ligne
                                c = 0;
                                ligne = strArray[c].ToString().Trim();
                                if (ligne.Length > 10)
                                    ligne = strArray[c].Substring(0, 10);

                                /*
                            else
                                if ((ligne[0] >= 48) && (ligne[0] <= 57)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit commencer par une lettre." + Environment.NewLine; } */

                                // B : section
                                c = 1;
                                section = strArray[c].ToString().Trim();
                                if (section.Length > 10)
                                    section = strArray[c].Substring(0, 10);

                                if ((ligne.Length < 1) && (section.Length < 1)) { message += "Cellules vides, ligne :" + i.ToString() + Environment.NewLine + "Ligne et Section non précisé !" + Environment.NewLine; }

                                /*
                            else
                                if ((section[0] >= 48) && (section[0] <= 57)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit commencer par une lettre." + Environment.NewLine; }*/

                                // C : machine
                                c = 2;
                                machine = strArray[c].ToString().Trim();
                                if (machine.Length > 10)
                                    machine = strArray[c].Substring(0, 10);
                                //if (machine.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                /*else
                                    if ((machine[0] >= 48) && (machine[0] <= 57)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit commencer par une lettre." + Environment.NewLine; }*/

                                // D : equipement
                                c = 3;
                                equip = strArray[c].ToString().Trim();
                                if (equip.Length > 10)
                                    equip = strArray[c].Substring(0, 10);
                                //if (equip.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }

                                if ((machine.Length < 1) && (equip.Length < 1)) { message += "Cellules vides, ligne :" + i.ToString() + Environment.NewLine + "Machine et Equipement non précisé !" + Environment.NewLine; }
                                /*else
                                    if ((equip[0] >= 48) && (equip[0] <= 57)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit commencer par une lettre." + Environment.NewLine; }*/

                                // E : composant
                                c = 4;
                                comp = strArray[c].ToString().Trim();
                                if (comp.Length > 10)
                                    comp = strArray[c].Substring(0, 10);
                                //if (comp.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                /*else
                                    if ((comp[0] >= 48) && (comp[0] <= 57)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit commencer par une lettre." + Environment.NewLine; }*/

                                // F : nom du point
                                c = 5;
                                nomPoint = strArray[c].ToString().Trim();
                                if (nomPoint.Length > 10)
                                    nomPoint = strArray[c].Substring(0, 10);
                                //if (nomPoint.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                if ((comp.Length < 1) && (nomPoint.Length < 1)) { message += "Cellules vides, ligne :" + i.ToString() + Environment.NewLine + "Composant et Nom du point non précisé !" + Environment.NewLine; }
                                /*else
                                    if ((nomPoint[0] >= 48) && (nomPoint[0] <= 57)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit commencer par une lettre." + Environment.NewLine; }*/

                                // J : Commentaire
                                comment = strArray[9].ToString().Trim();
                                if (comment.Length > 300)
                                    comment = strArray[9].Substring(0, 300);

                                // L : type de point
                                c = 11;
                                typePoint = strArray[11].ToString().Trim();
                                if (typePoint.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (!typePoint.ToUpper().Equals("BLOC") && !typePoint.ToUpper().Equals("IND"))
                                    { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir BLOC ou IND." + Environment.NewLine; }

                                // M : lubrifiant
                                c = 12;
                                lub = strArray[c].ToString().Trim();
                                if (lub.Length > 14)
                                    lub = strArray[c].Substring(0, 14);
                                if (lub.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                /*else
                                    if (!CheckCellNumber(lub)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir un numérique. " + Environment.NewLine; }*/

                                // N : etat machine
                                c = 13;
                                Etat = strArray[c].ToString().Trim();
                                if (Etat.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (!Etat.ToUpper().Equals("ARRET") && !Etat.ToUpper().Equals("MARCHE"))
                                    { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir ARRET ou MARCHE." + Environment.NewLine; }

                                // P : pression MIN
                                c = 15;
                                pressionMin = strArray[c].ToString().Trim();
                                if (pressionMin.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (!Microsoft.VisualBasic.CompilerServices.Versioned.IsNumeric(pressionMin))
                                    { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir une valeur numérique !" + Environment.NewLine; }
                                    else
                                        if (pressionMin.Contains('.') || pressionMin.Contains(','))
                                        { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit être une valeur entière !" + Environment.NewLine; }

                                // Q : pression MAX
                                c = 16;
                                pressionMax = strArray[c].ToString().Trim();
                                if (pressionMax.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (!Microsoft.VisualBasic.CompilerServices.Versioned.IsNumeric(pressionMax))
                                    { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir une valeur numérique !" + Environment.NewLine; }
                                    else
                                        if (Convert.ToDouble(pressionMax) <= Convert.ToDouble(pressionMin))
                                        { message += "Cellule : " + (char)(65 + c) + i.ToString() + " la pression Max doit être supérieure à la pression Min !" + Environment.NewLine; }
                                        else
                                            if (pressionMax.Contains('.') || pressionMax.Contains(','))
                                            { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit être une valeur entière !" + Environment.NewLine; }

                                // S : unité fréquence
                                c = 18;
                                UniteFrequ = strArray[c].ToString().Trim();
                                if (UniteFrequ.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (!UniteFrequ.ToUpper().Equals("SEM") &&
                                        !UniteFrequ.ToUpper().Equals("JOUR") &&
                                        !UniteFrequ.ToUpper().Equals("MOIS") &&
                                        !UniteFrequ.ToUpper().Equals("ANNEE") &&
                                        !UniteFrequ.ToUpper().Equals("ANNÉE"))
                                    { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir SEM, JOUR, MOIS ou ANNEE." + Environment.NewLine; }

                                infos = strArray[24].ToString().Trim();  // DSO 3/2/15
                                if (infos.Length > 15)
                                    infos = strArray[24].Substring(0, 15);

                                // T : date dernier graissage
                                c = 19;
                                //DateTime dateValue;
                                dateDerGraissage = strArray[c].ToString().Trim();
                                if (dateDerGraissage.Length < 5)
                                {
                                    message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir une date au format dd/MM/yyyy" + Environment.NewLine;
                                    /*
                                    DateTime tempDate = DateTime.FromOADate(Convert.ToDouble(dateDerGraissage));
                                    dateValue = 
                                    if (tempDate.Length != 10) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir une date au format dd/MM/yyyy" + Environment.NewLine; }
                                    else
                                    {
                                        if (DateTime.TryParse(DateTime.FromOADate(Convert.ToDouble(dateDerGraissage)).ToString(), out dateValue) == false)
                                        {
                                            message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir une date au format dd/MM/yyyy" + Environment.NewLine;
                                        }
                                    }
                                     * */
                                }
                                //        if (!DateTime.TryParseExact(DateTime.FromOADate(Convert.ToDouble(dateDerGraissage)), "dd/MM/yyyy",
                                //                        new CultureInfo("en-US"),
                                //                        DateTimeStyles.None,
                                //                        out dateValue))
                                //        {
                                //            message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit contenir une date au format dd/MM/yyyy" + Environment.NewLine;
                                //        }
                                //DateTime parsedDate;
                                //lastLub = dr["LastLubricationDate"].ToString();
                                //DateTime.TryParse(lastLub, out parsedDate);
                                //lastLub = parsedDate.Month + "/" + parsedDate.Day + "/" + parsedDate.Year;



                                // W : ano fuite
                                c = 22;
                                anoFuite = strArray[c].ToString().Trim(); // DSO 3/2/15
                                if (anoFuite.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (CheckCellNumber(anoFuite)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit être un numérique." + Environment.NewLine; }
                                    else
                                        if ((Convert.ToUInt32(anoFuite) < 0) || (Convert.ToUInt32(anoFuite) > 100))
                                        { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit être un numérique compris entre 0 et 100 y compris." + Environment.NewLine; }

                                // X : ano bouchon
                                c = 23;
                                anoBouchon = strArray[c].ToString().Trim();  // DSO 3/2/15
                                if (anoBouchon.Length < 1) { message += "Cellule vide : " + (char)(65 + c) + i.ToString() + Environment.NewLine; }
                                else
                                    if (CheckCellNumber(anoBouchon)) { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit être un numérique." + Environment.NewLine; }
                                    else
                                        if ((Convert.ToUInt32(anoBouchon) < 0) || (Convert.ToUInt32(anoBouchon) > 100))
                                        { message += "Cellule : " + (char)(65 + c) + i.ToString() + " doit être un numérique compris entre 0 et 100 y compris." + Environment.NewLine; }

                                // AA: group Id
                                c = 26;
                                int.TryParse(strArray[c].ToString(), out int groupId);
                                if (groupId != 0)
                                    ++alreadyGroupedNipples;

                                if (message.Split(Environment.NewLine.ToArray()).Length > 30) break;
                            }

                            if (message.Length > 0)
                            {
                                //excelApp.Quit();
                                //releaseObject(newSheet);
                                //releaseObject(workbook);
                                //releaseObject(excelApp);
                                Info inf = new Info();
                                inf.Text = "Erreur lors de l'import du fichier XLS, veuillez corriger :";
                                inf.textBoxContent.Text = message;
                                inf.ShowDialog();

                                return;
                            }


                            DeleteComponent();
                            DeleteMachine();
                            DeleteTransponder();
                            DeleteBloc();

                            // Ask the user whether he wants to delete all previous data
                            DialogResult dialogResult = MessageBox.Show(RM.GetString( "MsgDelTree"), RM.GetString("MsgAttention"), MessageBoxButtons.YesNo);
                            if (dialogResult == DialogResult.Yes)
                            {
                                DeleteAll(); DeleteIndex();
                                flagDelete = true;

                            }

                            /* Ask the user whether he wants to keep group associations from the imported file (only done if it makes sense).
                             * Note that if "keep" option is chosen, the group ID will be used whether or not this group exist in database !!!
                             * This is due to the lack of referential integrity constraints in database, and to the lack of such checks in software.
                             * Therefore, if a group ID does not exist (or is not automatically created "by chance"), corresponding
                             * nipples (points de graissage) will appear as not grouped !
                             * However it works well when loading data into the same database it was exported from.
                             */
                            if (alreadyGroupedNipples > 0) {
                                dialogResult = MessageBox.Show(RM.GetString("MsgKeepGroupingFromImport"), RM.GetString("MsgAttention"), MessageBoxButtons.YesNo);
                                flagIgnoreGroupsFromImport = dialogResult == DialogResult.No;
                            }

                            // Load data from file into database
                            for (int i = 3; i <= usedRange.Rows.Count; i++)
                            {
                                range = newSheet.get_Range("A" + i.ToString(), "AA" + i.ToString());
                                myvalues = (System.Array)range.Cells.Value2;
                                strArray = ConvertToStringArray(myvalues);
                                string ligne = "", section = "", machine = "", equip = "", comp = "", nomPoint = "", comment = "", typePoint = "", lub = "", Etat = "", UniteFrequ = "", infos = "", anoFuite = "", anoBouchon = "";
                                // A : ligne
                                c = 0;
                                ligne = strArray[c].ToString().Trim();
                                if (ligne.Length > 10)
                                    ligne = strArray[c].Substring(0, 10);

                                // B : section
                                c = 1;
                                section = strArray[c].ToString().Trim();
                                if (section.Length > 10)
                                    section = strArray[c].Substring(0, 10);

                                // C : machine
                                c = 2;
                                machine = strArray[c].ToString().Trim();
                                if (machine.Length > 10)
                                    machine = strArray[c].Substring(0, 10);

                                // D : equipement
                                c = 3;
                                equip = strArray[c].ToString().Trim();
                                if (equip.Length > 10)
                                    equip = strArray[c].Substring(0, 10);

                                // E : composant
                                c = 4;
                                comp = strArray[c].ToString().Trim();
                                if (comp.Length > 10)
                                    comp = strArray[c].Substring(0, 10);

                                // F : nom du point
                                c = 5;
                                nomPoint = strArray[c].ToString().Trim();
                                if (nomPoint.Length > 10)
                                    nomPoint = strArray[c].Substring(0, 10);

                                // J : Commentaire
                                comment = strArray[9].ToString().Trim();
                                if (comment.Length > 300)
                                    comment = strArray[9].Substring(0, 300);

                                // L : type de point
                                c = 11;
                                typePoint = strArray[11].ToString().Trim();

                                // M : lubrifiant
                                lub = strArray[12].ToString().Trim();
                                if (lub.Length > 14)
                                    lub = strArray[12].Substring(0, 14);
                                // if (CheckCellNumber(lub))

                                // N : etat machine
                                c = 13;
                                Etat = strArray[c].ToString().Trim();

                                // S : unité fréquence
                                c = 18;
                                UniteFrequ = strArray[c].ToString().Trim();

                                infos = strArray[24].ToString().Trim();  // DSO 3/2/15
                                if (infos.Length > 15)
                                    infos = strArray[24].Substring(0, 15);

                                // W : ano fuite
                                c = 22;
                                anoFuite = strArray[c].ToString().Trim(); // DSO 3/2/15

                                // X : ano bouchon
                                c = 23;
                                anoBouchon = strArray[c].ToString().Trim();  // DSO 3/2/15

                                // AA: groupeId
                                c = 26;
                                int groupId = 0;
                                if (!flagIgnoreGroupsFromImport)
                                    int.TryParse(strArray[c].ToString(), out groupId);

                                if (!ligne.Equals(""))
                                {
                                    taConfig.Fill(dtConfig);
                                    if (dtConfig[0].NivMsgSecurite.Equals(0))   //niveau machine
                                    {
                                        //Insert Machine
                                        if (MachineExist(ligne + "/" + section).Equals(false))
                                            taMachine.Insert(34, ligne + "/" + section, "", "ACTIVATED", 255, Convert.ToInt32(strArray[10].ToString()));
                                        //Insert Comp
                                        taMachine.FillBy3(dtMachine, ligne + "/" + section);
                                        if (CompExist(ligne + "/" + section, machine + "/" + equip).Equals(false))
                                            taComp.Insert(machine + "/" + equip, "", dtMachine[0].MachineID, "ACTIVATED", 0, 255);
                                    }
                                    else if (dtConfig[0].NivMsgSecurite.Equals(1))  //niveau composant
                                    {
                                        //Insert Machine
                                        if (MachineExist(ligne + "/" + section).Equals(false))
                                            taMachine.Insert(34, ligne + "/" + section, "", "ACTIVATED", 255, 0);
                                        //Insert Comp
                                        taMachine.FillBy3(dtMachine, ligne + "/" + section);
                                        if (CompExist(ligne + "/" + section, machine + "/" + equip).Equals(false))
                                            taComp.Insert(machine + "/" + equip, "", dtMachine[0].MachineID, "ACTIVATED", Convert.ToInt32(strArray[10].ToString()), 255);

                                    }
                                    else if (dtConfig[0].NivMsgSecurite.Equals(2))
                                    {
                                        //Insert Machine
                                        if (MachineExist(ligne + "/" + section).Equals(false))
                                            taMachine.Insert(34, ligne + "/" + section, "", "ACTIVATED", 255, 0);
                                        //Insert Comp
                                        taMachine.FillBy3(dtMachine, ligne + "/" + section);
                                        if (CompExist(ligne + "/" + section, machine + "/" + equip).Equals(false))
                                            taComp.Insert(machine + "/" + equip, "", dtMachine[0].MachineID, "ACTIVATED", 0, 255);

                                    }
                                    //Insert Nipple
                                    //string[] split = strArray[10].ToString().Split(' ');
                                    string InterValUnit = string.Empty;
                                    if (strArray[18].ToString().ToUpper().Substring(0, 3).Equals("SEM"))
                                        InterValUnit = "Semaine(s)";
                                    if (strArray[18].ToString().ToUpper().Substring(0, 3).Equals("JOU"))
                                        InterValUnit = "Jour(s)";
                                    if (strArray[18].ToString().ToUpper().Substring(0, 3).Equals("MOI"))
                                        InterValUnit = "Mois";
                                    if (strArray[18].ToString().ToUpper().Substring(0, 3).Equals("ANN"))
                                        InterValUnit = "Année(s)";

                                    //Insert Lub
                                    if (LubExist(lub).Equals(false))
                                        taLub.Insert(lub, "ACTIVATED", 0.9);
                                    taLub.FillBy(dtLub, lub);
                                    taMachine.FillBy3(dtMachine, ligne + "/" + section);
                                    taComp.SelectByCompNameMachID(dtComp, machine + "/" + equip, dtMachine[0].MachineID);
                                    string rfidTmp = "";
                                    string nomGraisseur = "";
                                    string machineStatus = "";
                                    string nippleRef = "";
                                    bool nothing = true;
                                    DateTime dateGraissage = DateTime.Now;
                                    if (typePoint.ToUpper().Equals("BLOC"))
                                    {
                                        //taTrans.SelectByRFID(dtTrans, strArray[23].ToString());

                                        if (strArray[25].ToString().Trim().Equals("")) //RFID vide = Nouveau bloc  // DSO 3/2/15
                                        {
                                            taRFID.UpdateRFID();
                                            taRFID.Fill(dtRFID);
                                            rfidTmp = dtRFID[0].RFID.ToString();

                                            if (nomPoint.Equals(""))
                                            {
                                                nothing = true;
                                                nomGraisseur = comp + "/Bloc-Graisseur ";
                                            }
                                            else
                                            { nothing = false; nomGraisseur = comp + "/Bloc-" + nomPoint + " "; }
                                            if (strArray[13].ToString().Trim().Equals("MARCHE"))
                                                machineStatus = "Started";
                                            else
                                                machineStatus = "Stopped";
                                            if (strArray[19].ToString().Trim().Equals(""))
                                                dateGraissage = DateTime.Now;
                                            else
                                            {
                                                double d = double.Parse(strArray[19].ToString());
                                                dateGraissage = DateTime.FromOADate(d);
                                                //dateGraissage = Convert.ToDateTime(strArray[18].ToString());
                                            }
                                            if (strArray[7].ToString().Trim().Equals("1"))
                                                nippleRef = dtNipple[0].NumNipple.ToString();
                                            else if (strArray[7].ToString().Trim().Equals("2"))
                                                nippleRef = dtNipple[1].NumNipple.ToString();
                                            else if (strArray[7].ToString().Trim().Equals("3"))
                                                nippleRef = dtNipple[2].NumNipple.ToString();

                                            //nomGraisseur = ModifName(nomGraisseur);
                                            double pressionTol = Math.Round( ((Convert.ToDouble(strArray[16].ToString()) - Convert.ToDouble(strArray[15].ToString())) / 2));
                                            double pressionRef = Math.Round( Convert.ToDouble(strArray[15].ToString()) + ((Convert.ToDouble(strArray[16].ToString()) - Convert.ToDouble(strArray[15].ToString())) / 2));

                                            taTrans.Insert(infos, nippleRef, nothing.Equals(true) ? nomGraisseur + "1" : nomGraisseur, 2, Convert.ToDouble(String.Format("{0:0.00}", strArray[14].ToString())), dtConfig[0].GreaseUnity.ToString(), Convert.ToInt32(strArray[17].ToString().Trim()), InterValUnit, Convert.ToInt32(strArray[21].ToString().Trim()), strArray[8].ToString().Trim().Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0}", strArray[8].ToString())), strArray[9].ToString().Trim(), "ACTIVATED", pressionRef, 0, DateTime.Now,
                                                       dtLub[0].LubricantID, groupId, rfidTmp, dtComp[0].ComponentID, machineStatus, dateGraissage, 0, Convert.ToInt32(strArray[20].ToString()), pressionTol, 255,
                                                       Convert.ToInt32(anoBouchon), Convert.ToInt32(anoFuite)); // DSO à modifier 02/02/2015 );
                                            int IdParent = (int)taTrans.SelectMaxID();
                                            taBlock.Insert(IdParent.ToString(), "-1");

                                            for (int j = 0; j < Convert.ToInt32(strArray[6].ToString()) - 1; j++)
                                            {
                                                taTrans.Insert(infos, nippleRef, nothing.Equals(true) ? nomGraisseur + (j + 2) : nomGraisseur, 2, Convert.ToDouble(String.Format("{0:0.00}", strArray[14].ToString())), dtConfig[0].GreaseUnity.ToString(), Convert.ToInt32(strArray[17].ToString()), InterValUnit, Convert.ToInt32(strArray[21].ToString()), strArray[8].ToString().Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0}", strArray[8].ToString())), strArray[9].ToString().Trim(), "ACTIVATED", pressionRef, 0, DateTime.Now,
                                                        dtLub[0].LubricantID, groupId, rfidTmp, dtComp[0].ComponentID, machineStatus, dateGraissage, 0, Convert.ToInt32(strArray[20].ToString()), pressionTol, 255,
                                                        Convert.ToInt32(anoBouchon), Convert.ToInt32(anoFuite)); // DSO à modifier 02/02/2015 );

                                                int maxId = (int)taTrans.SelectMaxID();
                                                taBlock.Insert(maxId.ToString(), IdParent.ToString());
                                                cpt = cpt + 1;
                                            }
                                        }
                                        else
                                        {
                                            rfidTmp = strArray[25].ToString().Trim();  // DSO 3/2/15
                                            if (maxRFID < Convert.ToInt32(rfidTmp))
                                                maxRFID = Convert.ToInt32(rfidTmp);
                                            taTrans.SelectByRFIDTypeAll(dtTrans, rfidTmp);
                                            int nbr = (dtTrans.Count + 1);
                                            if (nomPoint.Equals(""))
                                            {
                                                nothing = true;
                                                nomGraisseur = comp + "/Bloc-Graisseur ";
                                            }
                                            else
                                            { nothing = false; nomGraisseur = comp + "/" + nomPoint + " "; }
                                            if (strArray[13].ToString().Equals("MARCHE"))
                                                machineStatus = "Started";
                                            else
                                                machineStatus = "Stopped";
                                            if (strArray[19].ToString().Equals(""))
                                                dateGraissage = DateTime.Now;
                                            else
                                            {
                                                double d = double.Parse(strArray[19].ToString());
                                                dateGraissage = DateTime.FromOADate(d);
                                                //dateGraissage = Convert.ToDateTime(strArray[18].ToString());
                                            }
                                            if (strArray[7].ToString().Equals("1"))
                                                nippleRef = dtNipple[0].NumNipple.ToString();
                                            else if (strArray[7].ToString().Equals("2"))
                                                nippleRef = dtNipple[1].NumNipple.ToString();
                                            else if (strArray[7].ToString().Equals("3"))
                                                nippleRef = dtNipple[2].NumNipple.ToString();

                                            //nomGraisseur = ModifName(nomGraisseur);
                                            for (int j = 0; j < Convert.ToInt32(strArray[6].ToString().Trim()); j++)
                                            {
                                                int parentID = FoundParent(rfidTmp);
                                                double pressionTol = Math.Round(((Convert.ToDouble(strArray[16].ToString()) - Convert.ToDouble(strArray[15].ToString())) / 2));
                                                double pressionRef = Math.Round(Convert.ToDouble(strArray[15].ToString()) + ((Convert.ToDouble(strArray[16].ToString()) - Convert.ToDouble(strArray[15].ToString())) / 2));

                                                if (parentID.Equals(-1))
                                                {

                                                    taTrans.Insert(infos, nippleRef, nothing.Equals(true) ? nomGraisseur + nbr.ToString() : nomGraisseur, 2, Convert.ToDouble(String.Format("{0:0.00}", strArray[14].ToString())), dtConfig[0].GreaseUnity.ToString(), Convert.ToInt32(strArray[17].ToString()), InterValUnit, Convert.ToInt32(strArray[21].ToString()), strArray[8].ToString().Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0}", strArray[8].ToString())), strArray[9].ToString().Trim(), "ACTIVATED", pressionRef, 0, DateTime.Now,
                                                                                                            dtLub[0].LubricantID, groupId, rfidTmp, dtComp[0].ComponentID, machineStatus, dateGraissage, 0, Convert.ToInt32(strArray[20].ToString()), pressionTol,
                                                                                                            255, Convert.ToInt32(anoBouchon), Convert.ToInt32(anoFuite)); // DSO à modifier 02/02/2015 );
                                                    int IdParent = (int)taTrans.SelectMaxID();
                                                    taBlock.Insert(IdParent.ToString(), "-1");
                                                }
                                                else
                                                {
                                                    taTrans.Insert(infos, nippleRef, nothing.Equals(true) ? nomGraisseur + " " + nbr.ToString() : nomGraisseur, 2, Convert.ToDouble(String.Format("{0:0.00}", strArray[14].ToString())), dtConfig[0].GreaseUnity.ToString(), Convert.ToInt32(strArray[17].ToString()), InterValUnit, Convert.ToInt32(strArray[21].ToString()), strArray[8].ToString().Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0}", strArray[8].ToString())), strArray[9].ToString(), "ACTIVATED", pressionRef, 0, DateTime.Now,
                                                            dtLub[0].LubricantID, 0, rfidTmp, dtComp[0].ComponentID, machineStatus, dateGraissage, groupId, Convert.ToInt32(strArray[20].ToString()), pressionTol, 255,
                                                            Convert.ToInt32(anoBouchon), Convert.ToInt32(anoFuite)); // DSO à modifier 02/02/2015 );
                                                    int maxId = (int)taTrans.SelectMaxID();
                                                    taBlock.Insert(maxId.ToString(), parentID.ToString());
                                                }

                                                nbr += 1;
                                                cpt = cpt + 1;
                                            }
                                        }
                                    }
                                    else        //Individual nipple
                                    {
                                        int nbr = (int)taTrans.SelectCountCompId(Convert.ToInt32(dtComp[0].ComponentID.ToString()));
                                        nbr += 1;
                                        //int count = 1;
                                        for (int k = 0; k < Convert.ToInt32(strArray[6].ToString()); k++)
                                        {
                                            if (strArray[25].ToString().Trim().Equals("")) // DSO 3/2/15
                                            {
                                                taRFID.UpdateRFID();
                                                taRFID.Fill(dtRFID);
                                                rfidTmp = dtRFID[0].RFID.ToString();
                                            }
                                            else
                                            {
                                                rfidTmp = strArray[25].ToString();  // DSO 3/2/15
                                                if (maxRFID < Convert.ToInt32(rfidTmp))
                                                    maxRFID = Convert.ToInt32(rfidTmp);
                                            }
                                            if (nomPoint.Equals(""))
                                            {
                                                nothing = true;
                                                nomGraisseur = comp + "/Graisseur ";
                                            }
                                            else
                                            { nothing = false; nomGraisseur = comp + "/" + nomPoint + " "; }
                                            if (strArray[13].ToString().Equals("MARCHE"))
                                                machineStatus = "Started";
                                            else
                                                machineStatus = "Stopped";
                                            if (strArray[19].ToString().Equals(""))
                                                dateGraissage = DateTime.Now;
                                            else
                                            {
                                                double d = double.Parse(strArray[19].ToString());
                                                //DateTime.TryParse(lastLub, out parsedDate);
                                                //lastLub = parsedDate.Month + "/" + parsedDate.Day + "/" + parsedDate.Year;
                                                dateGraissage = DateTime.FromOADate(d);
                                                //dateGraissage = Convert.ToDateTime(strArray[18].ToString());
                                            }
                                            if (strArray[7].ToString().Equals("1"))
                                                nippleRef = dtNipple[0].NumNipple.ToString();
                                            else if (strArray[7].ToString().Equals("2"))
                                                nippleRef = dtNipple[1].NumNipple.ToString();
                                            else if (strArray[7].ToString().Equals("3"))
                                                nippleRef = dtNipple[2].NumNipple.ToString();

                                            double pressionTol = Math.Round(((Convert.ToDouble(strArray[16].ToString()) - Convert.ToDouble(strArray[15].ToString())) / 2));
                                            double pressionRef = Math.Round(Convert.ToDouble(strArray[15].ToString()) + ((Convert.ToDouble(strArray[16].ToString()) - Convert.ToDouble(strArray[15].ToString())) / 2));
                                            //nomGraisseur = ModifName(nomGraisseur);
                                            taTrans.Insert(infos, nippleRef, nothing.Equals(true) ? nomGraisseur + nbr.ToString() : nomGraisseur, 1, Convert.ToDouble(String.Format("{0:0.00}", strArray[14].ToString())), dtConfig[0].GreaseUnity.ToString(), Convert.ToInt32(strArray[17].ToString()), InterValUnit, Convert.ToInt32(strArray[21].ToString()), strArray[8].ToString().Equals("") ? 0 : Convert.ToDouble(String.Format("{0:0}", strArray[8].ToString())), strArray[9].ToString(), "ACTIVATED", pressionRef, 0, DateTime.Now,
                                                dtLub[0].LubricantID, groupId, rfidTmp, dtComp[0].ComponentID, machineStatus, dateGraissage, 0, Convert.ToInt32(strArray[20].ToString()), pressionTol, 255,
                                                Convert.ToInt32(anoBouchon), Convert.ToInt32(anoFuite)); // DSO à modifier 02/02/2015 );
                                            cpt = cpt + 1;
                                            nbr += 1;
                                            //count += 1;
                                        }
                                    }

                                }
                                else
                                    i = newSheet.Rows.Count + 1;
                            }
                            if (maxRFID != -1)
                                taRFID.UpdateSetRFIDUnique(maxRFID + 1);
                            if (flagDelete.Equals(true))
                            {
                                //Creation des groupes 
                                DialogResult result;
                                result = MessageBox.Show(RM.GetString("CreationGroupe"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                if (result == DialogResult.Yes)
                                {
                                    // If some group association exist in the imported file, should we keep them
                                    string tmp = string.Empty;
                                    taLub.Fill(dtLub);
                                    foreach (DataRow drLub in dtLub)
                                    {
                                        taTrans.SelectByStatusLubID(dtTrans, "Stopped", Convert.ToInt32(drLub["LubricantID"].ToString()));
                                        tmp = string.Empty;
                                        foreach (DataRow drTrans in dtTrans)
                                        {
                                            taComp.FillBy1(dtComp, Convert.ToInt32(drTrans["ComponentID"].ToString()));
                                            if (CheckIfExist(tmp, dtComp[0].MachineryID.ToString()).Equals(false))
                                            {
                                                if (tmp.Equals(string.Empty))
                                                    tmp = dtComp[0].MachineryID.ToString() + ";";
                                                else
                                                    tmp += dtComp[0].MachineryID.ToString() + ";";
                                            }
                                        }
                                        if (dtTrans.Count > 0)
                                        {
                                            taGroup.Insert(drLub["LubricantName"].ToString() + "-Stopped", tmp, Convert.ToInt32(drLub["LubricantID"].ToString()), 0, "Stopped", "ACTIVATED");
                                            string[] split = tmp.Split(';');
                                            int idGroup = (int)taGroup.SelectMax();
                                            foreach (string str in split)
                                            {
                                                if (!str.Equals(""))
                                                    UpdateGroupNipples(Convert.ToInt32(str), idGroup);
                                            }
                                        }

                                        taTrans.SelectByStatusLubID(dtTrans, "Started", Convert.ToInt32(drLub["LubricantID"].ToString()));
                                        tmp = string.Empty;
                                        foreach (DataRow drTrans in dtTrans)
                                        {
                                            taComp.FillBy1(dtComp, Convert.ToInt32(drTrans["ComponentID"].ToString()));
                                            if (CheckIfExist(tmp, dtComp[0].MachineryID.ToString()).Equals(false))
                                            {
                                                if (tmp.Equals(string.Empty))
                                                    tmp = dtComp[0].MachineryID.ToString() + ";";
                                                else
                                                    tmp += dtComp[0].MachineryID.ToString() + ";";
                                            }
                                        }
                                        if (dtTrans.Count > 0)
                                        {
                                            taGroup.Insert(drLub["LubricantName"].ToString() + "-Started", tmp, Convert.ToInt32(drLub["LubricantID"].ToString()), 0, "Started", "ACTIVATED");
                                            string[] split = tmp.Split(';');
                                            int idGroup = (int)taGroup.SelectMax();
                                            foreach (string str in split)
                                            {
                                                if (!str.Equals(""))
                                                    UpdateGroupNipples(Convert.ToInt32(str), idGroup);
                                            }
                                        }
                                    }
                                    MessageBox.Show(RM.GetString("GroupCreated"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                            MessageBox.Show(RM.GetString("AddDBMsg"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        else
                        {
                            MessageBox.Show(RM.GetString("FileNotCompatible") + " - 9" + "\r\n : EXCEL HEADER", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex) 
                {
                    ex.ToString();
                    // Get stack trace for the exception with source file information
                    var st = new StackTrace(ex, true);
                    // Get the top stack frame
                    var frame = st.GetFrame(0);
                    // Get the line number from the stack frame
                    var line = frame.GetFileLineNumber();
                    MessageBox.Show(RM.GetString("FileNotCompatible") + "\r\n" + ex.Source + "\r\n" + line + "\r\n" + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); 
                }//MessageBox.Show(ex.ToString()); }
                finally
                {

                    //workbook.Save();
                    
                    wb.Close(true);
                    excelApp.Quit();

                    //excelApp.Quit();
                    releaseObject(newSheet);
                    releaseObject(wb);
                    releaseObject(wbs);
                    releaseObject(excelApp);

                }
                CreateTreeview();
                CreateTreeviewGroup();
            }
        }

        private string ModifName(string name)   //supprime les numeros en fin de chaine
        {
            name = name.Trim();
            string[] split = name.Split(' ');
            string last = "";
            int tmp=0;
            foreach (string s in split)
            {
                last = s;
            }

            try
            {
                tmp = Convert.ToInt32(last.ToString());
                name = name.Substring(0, name.LastIndexOf(" "));
            }
            catch (Exception ex) { ex.ToString(); }

            return name;
        }

        private int FoundParent(string rfid)
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            int found = -1;

            taTrans.SelectByRFIDTypeAll(dtTrans, rfid);
            taBloc.SelectAllParent(dtBloc);
            foreach (DataRow dr in dtTrans)
            {
                foreach (DataRow drBloc in dtBloc)
                {
                    if (dr["TransponderID"].ToString().Equals(drBloc["IdNipple"].ToString()))
                        found = Convert.ToInt32(drBloc["IdNipple"].ToString());
                }
            }

            return found;
        }

        private bool CheckIfExist(string tmp, string id)
        {
            bool exist = false;
            string[] split = tmp.Split(';');
            foreach (string str in split)
            {
                if (str.Equals(id))
                    exist = true;
            }

            return exist;
        }

        private void UpdateGroupNipples(int _IdMach, int _IdGroup)
        {
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            MINTDataSet.GROUP_TRANSPONDERSDataTable dtGroup = new MINTDataSet.GROUP_TRANSPONDERSDataTable();

            taComp.FindByIDMachine(dtComp, _IdMach);
            taGroup.SelectByID(dtGroup, _IdGroup);
            foreach (DataRow dr in dtComp)
            {
                taNipple.SelectByCompID(dtNipple, Convert.ToInt32(dr["ComponentID"].ToString()));
                foreach (DataRow dr2 in dtNipple)
                {
                    if (dr2["RoadsID"].ToString().Equals("0") && dtGroup[0].NumLubrifiant.ToString().Equals(dr2["LubricantsID"].ToString()) && dtGroup[0].EtatMachine.ToString().Equals(dr2["MachineStatus"].ToString()))
                        taNipple.UpdateGroupID(_IdGroup, Convert.ToInt32(dr2["TransponderID"].ToString()));
                }
            }

        }

        private bool LubExist(string LubName)
        {
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            bool exist = false;

            taLub.FillBy(dtLub, LubName);
            if (dtLub.Count > 0)
                exist = true;

            return exist;
        }

        private bool CompExist(string NomMach,string NomComp)
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            bool exist = false;

            taMach.FillBy3(dtMach, NomMach);
            taComp.SelectByCompNameMachID(dtComp, NomComp, dtMach[0].MachineID);
            if (dtComp.Count > 0)
                exist = true;

            return exist;
        }

        private bool MachineExist(string NomMach)
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            bool exist = false;

            taMach.FillBy3(dtMach, NomMach);
            if (dtMach.Count > 0)
                exist = true;

            return exist;
        }

        private void DeleteAll()
        {
            
            DeleteGroup();
            DeleteLub();
            DeleteSchedule();
            DeleteHistory();
        }

        private void DeleteHistory()
        {
            MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter taCalib = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
            MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter();
            MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taReport = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter taSearch = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEARCHTableAdapter();
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taSendDate = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHistory = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter taHistReportComment = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter();

            taCalib.DeleteAll();
            taLub.DeleteAll();
            taReport.DeleteAll();
            taSearch.DeleteAll();
            taSendDate.DeleteAll();
            taHistory.DeleteAll();
            taHistReportComment.DeleteAll();
        }

        private void DeleteGroup()
        {
            MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter taGroup = new Project_Mint.MINTDataSetTableAdapters.GROUP_TRANSPONDERSTableAdapter();
            taGroup.DeleteAll();
        }

        private void DeleteSchedule()
        {
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanif = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSetTableAdapters.PERIODICITYTableAdapter taPeriod = new Project_Mint.MINTDataSetTableAdapters.PERIODICITYTableAdapter();
            taPlanif.DeleteAll();
            taPeriod.DeleteAll();
        }

        private void DeleteLub()
        {
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            taLub.DeleteAll();
        }

        private void DeleteBloc()
        {
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            taBloc.DeleteAll();
        }

        private void DeleteIndex()
        {
            MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter taIndex = new Project_Mint.MINTDataSetTableAdapters.INDEX_TRANSPONDER_AGENDATableAdapter();
            taIndex.DeleteAll();
        }

        private void ExportArborescenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.LUBRICANTSTableAdapter taLub = new Project_Mint.MINTDataSetTableAdapters.LUBRICANTSTableAdapter();
            MINTDataSet.LUBRICANTSDataTable dtLub = new MINTDataSet.LUBRICANTSDataTable();
            MINTDataSetTableAdapters.NIPPLESTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.NIPPLESTableAdapter();
            MINTDataSet.NIPPLESDataTable dtNipple = new MINTDataSet.NIPPLESDataTable();
            MINTDataSetTableAdapters.BLOCKTableAdapter taBloc = new Project_Mint.MINTDataSetTableAdapters.BLOCKTableAdapter();
            MINTDataSet.BLOCKDataTable dtBlocParent = new MINTDataSet.BLOCKDataTable();
            MINTDataSet.BLOCKDataTable dtBloc = new MINTDataSet.BLOCKDataTable();
            
            FlagChangeEvent = true;
            Excel.Application xlApp;
            Excel.Workbook xlWorkBook;
            Excel.Worksheet xlWorkSheet;
            
            object misValue = System.Reflection.Missing.Value;
            Excel.Range chartRange;
            // 02/08/2017 DSO : 
            CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            xlApp = new Excel.Application();
            xlWorkBook = xlApp.Workbooks.Add(misValue);

            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            taConfig.Fill(dtConfig);
            #region SetColumnName
/*  DSO le 1/07/2015
            xlWorkSheet.Cells[1, 1] = "ARBORESCENCE SIMPLIFIEE";
            xlWorkSheet.Cells[2, 1] = "LIGNE (10 car. max)";
            xlWorkSheet.Cells[2, 2] = "SECTION (10 car. max)";
            xlWorkSheet.Cells[2, 3] = "MACHINE (10 car. max)";
            xlWorkSheet.Cells[2, 4] = "EQUIPEMENT (10 car. max)";
            xlWorkSheet.Cells[2, 5] = "COMPOSANT (10 car. max)";
            xlWorkSheet.Cells[2, 6] = "NOM DU POINT DE GRAISSAGE (10 car. max)";
            xlWorkSheet.Cells[2, 7] = "NBR DE POINT DE GRAISSAGE";
            xlWorkSheet.Cells[2, 8] = "TYPE DE GRAISSEUR (1:COUDE;2:PLAT;3:DROIT)";
            xlWorkSheet.Cells[2, 9] = "CRITICITE DU GRAISSEUR (Entrer un nombre)";
            xlWorkSheet.Cells[2, 10] = "COMMENTAIRE (400 car. max)";
            xlWorkSheet.Cells[2, 11] = "MESSAGE MODULE (0-5)";
            xlWorkSheet.Cells[2, 12] = "TYPE DE POINT (BLOC-IND.)";
            xlWorkSheet.Cells[2, 13] = "LUBRIFIANTS (14 car. max)";
            xlWorkSheet.Cells[2, 14] = "ETAT MACHINE (ARRET ou MARCHE)";
            xlWorkSheet.Cells[2, 15] = "QUANTITE GRAISSE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[2, 16] = "PRESSION (bar)";
            xlWorkSheet.Cells[2, 17] = "FREQUENCE (Entrer un nombre)";
            xlWorkSheet.Cells[2, 18] = "UNITE FREQUENCE(SEM,JOUR,MOIS,ANNEE)";
            xlWorkSheet.Cells[2, 19] = "DERNIERE DATE DE GRAISSAGE";
            xlWorkSheet.Cells[2, 20] = "TOLERANCE QUANTITE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[2, 21] = "TOLERANCE PRESSION (bar)";
            xlWorkSheet.Cells[2, 22] = "TOLERANCE FREQUENCE (jours)";
            xlWorkSheet.Cells[2, 23] = "ANOMALIE FUITE 0-100";   // 22
            xlWorkSheet.Cells[2, 24] = "ANOMALIE BOUCHON 0-100"; // 23
            xlWorkSheet.Cells[2, 25] = "INFOS (15 car. max)";  // anc 23  / 0 :22 -> 24
            xlWorkSheet.Cells[2, 26] = "RFID (NE PAS TOUCHER CETTE COLONNE)"; // anc 24  / 0 :23 -> 25
            xlWorkSheet.Cells[2, 27] = "GROUPE (NE PAS TOUCHER CETTE COLONNE)"; // anc 25  / 0 :24 -> 26
*/
            xlWorkSheet.Cells[1, 1] = RM.GetString("ColArbo"); //"ARBORESCENCE SIMPLIFIEE";
            xlWorkSheet.Cells[2, 1] = RM.GetString("ColLig");//"LIGNE (10 car. max)";
            xlWorkSheet.Cells[2, 2] = RM.GetString("ColSec");//"SECTION (10 car. max)";
            xlWorkSheet.Cells[2, 3] = RM.GetString("ColMac");//"MACHINE (10 car. max)";
            xlWorkSheet.Cells[2, 4] = RM.GetString("ColEq");//"EQUIPEMENT (10 car. max)";
            xlWorkSheet.Cells[2, 5] = RM.GetString("ColComp");//"COMPOSANT (10 car. max)";
            xlWorkSheet.Cells[2, 6] = RM.GetString("ColNomGr");//"NOM DU POINT DE GRAISSAGE (10 car. max)";
            xlWorkSheet.Cells[2, 7] = RM.GetString("ColNbrGr");//"NBR DE POINT DE GRAISSAGE";
            xlWorkSheet.Cells[2, 8] = RM.GetString("ColTypGr");//"TYPE DE GRAISSEUR (1:COUDE;2:PLAT;3:DROIT)";
            xlWorkSheet.Cells[2, 9] = RM.GetString("ColCritGr");//"CRITICITE DU GRAISSEUR (Entrer un nombre)";
            xlWorkSheet.Cells[2, 10] = RM.GetString("ColCom");//"COMMENTAIRE (400 car. max)";
            xlWorkSheet.Cells[2, 11] = RM.GetString("ColMod");//"MESSAGE MODULE (0-5)";
            xlWorkSheet.Cells[2, 12] = RM.GetString("ColTypPt");//"TYPE DE POINT (BLOC-IND.)";
            xlWorkSheet.Cells[2, 13] = RM.GetString("ColLub");//"LUBRIFIANTS (14 car. max)";
            xlWorkSheet.Cells[2, 14] = RM.GetString("ColEtat");//"ETAT MACHINE (ARRET ou MARCHE)";
            xlWorkSheet.Cells[2, 15] = RM.GetString("ColQtyGr") + dtConfig[0].GreaseUnity.ToString() + ")"; //"QUANTITE GRAISSE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[2, 16] = RM.GetString("ColPresMn");//"PRESSION MIN (bar)";
            xlWorkSheet.Cells[2, 17] = RM.GetString("ColPresMx");//"PRESSION MAX (bar)";
            xlWorkSheet.Cells[2, 18] = RM.GetString("ColFreq");//"FREQUENCE (Entrer un nombre)";
            xlWorkSheet.Cells[2, 19] = RM.GetString("ColUFreq");//"UNITE FREQUENCE(SEM,JOUR,MOIS,ANNEE)";
            xlWorkSheet.Cells[2, 20] = RM.GetString("ColDateGr");//"DERNIERE DATE DE GRAISSAGE";
            xlWorkSheet.Cells[2, 21] = RM.GetString("ColTolQty") + dtConfig[0].GreaseUnity.ToString() + ")"; //"TOLERANCE QUANTITE (" + dtConfig[0].GreaseUnity.ToString() + ")";
            xlWorkSheet.Cells[2, 22] = RM.GetString("ColTolFreq");//"TOLERANCE FREQUENCE (jours)";
            xlWorkSheet.Cells[2, 23] = RM.GetString("ColAnoFt");//"ANOMALIE FUITE 0-100";   // 22
            xlWorkSheet.Cells[2, 24] = RM.GetString("ColAnoBch");//"ANOMALIE BOUCHON 0-100"; // 23
            xlWorkSheet.Cells[2, 25] = RM.GetString("ColInfo");//"INFOS (15 car. max)";  // anc 23  / 0 :22 -> 24
            xlWorkSheet.Cells[2, 26] = RM.GetString("ColRFID");//"RFID (NE PAS TOUCHER CETTE COLONNE)"; // anc 24  / 0 :23 -> 25
            xlWorkSheet.Cells[2, 27] = RM.GetString("ColGroupe");//"GROUPE (NE PAS TOUCHER CETTE COLONNE)"; // anc 25  / 0 :24 -> 26
            #endregion

            saveFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            saveFileDialog1.AddExtension = true;
            DialogResult result;
            result = saveFileDialog1.ShowDialog();
            string savFile = saveFileDialog1.FileName;
            try
            {
            if (result == DialogResult.OK)
            {
                int ligne = 3;
                //Recherche des points ind.
                taTrans.SelectAllActive(dtTrans);
                string[] split =null;
                foreach (DataRow dr in dtTrans)
                {
                    taComp.FillBy1(dtComp, Convert.ToInt32(dr["ComponentID"].ToString()));
                    taMach.FillBy2(dtMach, Convert.ToInt32(dtComp[0].MachineryID));
                    taLub.SelectByID(dtLub, Convert.ToInt32(dr["LubricantsID"].ToString()));
                    taNipple.Fill(dtNipple);
                    if (dtMach[0].MachineName.ToString().Contains('/'))
                    {
                        split = dtMach[0].MachineName.ToString().Split('/');
                        xlWorkSheet.Cells[ligne, 1] = split[0].ToString();
                        xlWorkSheet.Cells[ligne, 2] = split[1].ToString();
                    }
                    else
                    {
                        xlWorkSheet.Cells[ligne, 1] = dtMach[0].MachineName.ToString();
                    }

                    if (dtComp[0].ComponentName.ToString().Contains('/'))
                    {
                        split = dtComp[0].ComponentName.ToString().Split('/');
                        xlWorkSheet.Cells[ligne, 3] = split[0].ToString();
                        xlWorkSheet.Cells[ligne, 4] = split[1].ToString();
                    }
                    else
                    {
                        xlWorkSheet.Cells[ligne, 3] = dtComp[0].ComponentName.ToString();
                    }

                    if(dr["TransponderName"].ToString().Contains('/'))
                    {
                        split=dr["TransponderName"].ToString().Split('/');
                        xlWorkSheet.Cells[ligne, 5] =split[0].ToString();
                        if(split[1].Contains("n°"))
                            xlWorkSheet.Cells[ligne, 6] =split[1].Substring(0,split[1].IndexOf("n°")).Trim();//,split[1].Length-split[1].IndexOf("n°"));
                        else
                            xlWorkSheet.Cells[ligne, 6] =split[1].ToString();
                        xlWorkSheet.Cells[ligne, 7] ="1";
                    }
                    else
                    {
                        xlWorkSheet.Cells[ligne, 5] =dr["TransponderName"].ToString();
                        xlWorkSheet.Cells[ligne, 7]="1";
                    }

                    if (dr["NippleRef"].ToString().Equals(dtNipple[0].NumNipple.ToString()))
                        xlWorkSheet.Cells[ligne, 8] = "1";
                    else if (dr["NippleRef"].ToString().Equals(dtNipple[1].NumNipple.ToString()))
                        xlWorkSheet.Cells[ligne, 8] = "2";
                    else if (dr["NippleRef"].ToString().Equals(dtNipple[2].NumNipple.ToString()))
                        xlWorkSheet.Cells[ligne, 8] = "3";
                    xlWorkSheet.Cells[ligne, 9] = dr["FirstFilling"].ToString();
                    xlWorkSheet.Cells[ligne, 10] = dr["Comment"].ToString();

                    if (dtConfig[0].NivMsgSecurite.Equals(0))    //Niveau Machine
                        xlWorkSheet.Cells[ligne, 11] = dtMach[0].DangerLevel.ToString();
                    else if (dtConfig[0].NivMsgSecurite.Equals(1))   //Niveau composant
                        xlWorkSheet.Cells[ligne, 11] = dtComp[0].DangerLevel.ToString();
                    else if (dtConfig[0].NivMsgSecurite.Equals(2))  //Aucun 
                        xlWorkSheet.Cells[ligne, 11] = "0";

                    if (dr["PointType"].ToString().Equals("1"))
                        xlWorkSheet.Cells[ligne, 12] = "IND";
                    else
                        xlWorkSheet.Cells[ligne, 12] = "BLOC";
                    xlWorkSheet.Cells[ligne, 13] = dtLub[0].LubricantName;

                    if (dr["MachineStatus"].ToString().Equals("Started"))
                        xlWorkSheet.Cells[ligne, 14] = "MARCHE";
                    else
                        xlWorkSheet.Cells[ligne, 14] = "ARRET";
                    xlWorkSheet.Cells[ligne, 15] = dr["GreaseQuantity"].ToString();

                    // pression min
                    xlWorkSheet.Cells[ligne, 16] = (Convert.ToDouble(dr["RefPressure"]) - Convert.ToDouble(dr["PressureTolerance"])).ToString();
                    // pression max
                    xlWorkSheet.Cells[ligne, 17] = (Convert.ToDouble(dr["RefPressure"]) + Convert.ToDouble(dr["PressureTolerance"])).ToString();
                    xlWorkSheet.Cells[ligne, 18] = dr["Interval"].ToString();

                    string InterValUnit = "";
                    if (dr["IntervalUnit"].ToString().Length > 0)
                    {
                        if (dr["IntervalUnit"].ToString().ToUpper().Substring(0, 3).Equals("SEM"))
                                        InterValUnit = "SEM";
                        if (dr["IntervalUnit"].ToString().ToUpper().Substring(0, 3).Equals("JOU"))
                                        InterValUnit = "JOUR";
                        if (dr["IntervalUnit"].ToString().ToUpper().Substring(0, 3).Equals("MOI"))
                                        InterValUnit = "MOIS";
                        if (dr["IntervalUnit"].ToString().ToUpper().Substring(0, 3).Equals("ANN"))
                                        InterValUnit = "ANNEE";
                    }
                    xlWorkSheet.Cells[ligne, 19] = InterValUnit;

                    string lastLub = "";
                    if (dr["LastLubricationDate"].ToString().Length > 0)
                    {
                        //string pattern = "M/d/yyyy";
                        DateTime parsedDate;
                        lastLub = dr["LastLubricationDate"].ToString();
                        DateTime.TryParse(lastLub,out parsedDate);
                        lastLub = parsedDate.Month + "/" + parsedDate.Day + "/" + parsedDate.Year;
                        xlWorkSheet.Cells[ligne, 20] = lastLub;
                        //xlWorkSheet.get_Range("T" + ligne.ToString(), "T" + ligne.ToString()).NumberFormat = "DD/MM/yyyy";
                    }
                    
                    
                    xlWorkSheet.Cells[ligne, 21] = dr["GreaseTolerance"].ToString();
                    xlWorkSheet.Cells[ligne, 22] = dr["IntervalTolerance"].ToString();

                    xlWorkSheet.Cells[ligne, 23] = dr["AnomalieFuite"].ToString();
                    xlWorkSheet.Cells[ligne, 24] = dr["AnomalieBouchon"].ToString();

                    xlWorkSheet.Cells[ligne, 25] = dr["DrawingNumber"].ToString();
                    xlWorkSheet.Cells[ligne, 26] = dr["RFID"].ToString();
                    xlWorkSheet.Cells[ligne, 27] = dr["RoadsID"].ToString();
                    ligne += 1;
                }

                

                //taBloc.SelectAllParent(dtBlocParent);
                //foreach (DataRow dr in dtBlocParent)
                //{
                //    taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(dr["IdNipple"].ToString()));
                //    taComp.FillBy1(dtComp, Convert.ToInt32(dtTrans[0].ComponentID.ToString()));
                //    taMach.FillBy2(dtMach, Convert.ToInt32(dtComp[0].MachineryID));
                //    taLub.SelectByID(dtLub, Convert.ToInt32(dtTrans[0].LubricantsID.ToString()));
                //    taNipple.Fill(dtNipple);
                //    if (dtMach[0].MachineName.ToString().Contains('/'))
                //    {
                //        split = dtMach[0].MachineName.ToString().Split('/');
                //        xlWorkSheet.Cells[ligne, 1] = split[0].ToString();
                //        xlWorkSheet.Cells[ligne, 2] = split[1].ToString();
                //    }
                //    else
                //    {
                //        xlWorkSheet.Cells[ligne, 1] = dtMach[0].MachineName.ToString();
                //    }

                //    if (dtComp[0].ComponentName.ToString().Contains('/'))
                //    {
                //        split = dtComp[0].ComponentName.ToString().Split('/');
                //        xlWorkSheet.Cells[ligne, 3] = split[0].ToString();
                //        xlWorkSheet.Cells[ligne, 4] = split[1].ToString();
                //    }
                //    else
                //    {
                //        xlWorkSheet.Cells[ligne, 3] = dtComp[0].ComponentName.ToString();
                //    }
                //    int nbr =Convert.ToInt32( taBloc.SelectCountFromIdParent(dr["IdNipple"].ToString()))+1;
                //    if (dtTrans[0].TransponderName.ToString().Contains('/'))
                //    {
                //        split = dtTrans[0].TransponderName.ToString().Split('/');
                //        xlWorkSheet.Cells[ligne, 5] = split[0].ToString();
                //        if (split[1].Contains("n°"))
                //            xlWorkSheet.Cells[ligne, 6] = split[1].Substring(0,split[1].IndexOf("n°"));//, split[1].Length - split[1].IndexOf("n°"));
                //        else
                //            xlWorkSheet.Cells[ligne, 6] = split[1].ToString();
                //        xlWorkSheet.Cells[ligne, 7] = nbr.ToString();
                //    }
                //    else
                //    {
                //        xlWorkSheet.Cells[ligne, 5] = dtTrans[0].TransponderName.ToString();
                //        xlWorkSheet.Cells[ligne, 7] = nbr.ToString();
                //    }
                //    if (dtTrans[0].NippleRef.ToString().Equals(dtNipple[0].NumNipple.ToString()))
                //        xlWorkSheet.Cells[ligne, 8] = "1";
                //    else if (dtTrans[0].NippleRef.ToString().Equals(dtNipple[1].NumNipple.ToString()))
                //        xlWorkSheet.Cells[ligne, 8] = "2";
                //    else if (dtTrans[0].NippleRef.ToString().Equals(dtNipple[2].NumNipple.ToString()))
                //        xlWorkSheet.Cells[ligne, 8] = "3";
                //    xlWorkSheet.Cells[ligne, 9] = dtTrans[0].FirstFilling.ToString();
                //    xlWorkSheet.Cells[ligne, 10] = dtTrans[0].Comment.ToString();

                //    xlWorkSheet.Cells[ligne, 11] = "";

                //    xlWorkSheet.Cells[ligne, 12] = "BLOC";
                //    xlWorkSheet.Cells[ligne, 13] = dtLub[0].LubricantName;

                //    if (dtTrans[0].MachineStatus.ToString().Equals("Started"))
                //        xlWorkSheet.Cells[ligne, 14] = "MARCHE";
                //    else
                //        xlWorkSheet.Cells[ligne, 14] = "ARRET";
                //    xlWorkSheet.Cells[ligne, 15] = dtTrans[0].GreaseQuantity.ToString();

                //    xlWorkSheet.Cells[ligne, 16] = dtTrans[0].RefPressure.ToString();
                //    xlWorkSheet.Cells[ligne, 17] = dtTrans[0].Interval.ToString();
                //    xlWorkSheet.Cells[ligne, 18] = dtTrans[0].IntervalUnit.ToString();

                //    xlWorkSheet.Cells[ligne, 19] = dtTrans[0].LastLubricationDate.ToString();
                //    xlWorkSheet.Cells[ligne, 20] = dtTrans[0].GreaseTolerance.ToString();
                //    xlWorkSheet.Cells[ligne, 21] = dtTrans[0].PressureTolerance.ToString();
                //    xlWorkSheet.Cells[ligne, 22] = dtTrans[0].IntervalTolerance.ToString();

                //    xlWorkSheet.Cells[ligne, 23] = dtTrans[0].DrawingNumber.ToString();
                //    xlWorkSheet.Cells[ligne, 24] = dtTrans[0].RFID.ToString();
                //    ligne += 1;
                //}


                chartRange = xlWorkSheet.get_Range("a2", "e2");
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
               

                chartRange = xlWorkSheet.get_Range("g2", "h2");
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
                

                chartRange = xlWorkSheet.get_Range("k2", "s2");                
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);

                chartRange = xlWorkSheet.get_Range("u2", "v2");
                chartRange.Font.Bold = true;
                chartRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);

                chartRange = xlWorkSheet.get_Range("a2", "y2");
                chartRange.Font.Bold = true;
                chartRange.EntireColumn.AutoFit();

                xlWorkSheet.Columns.AutoFit();

                xlWorkBook.SaveAs(savFile.ToString(), Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();

                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
                MessageBox.Show(RM.GetString("ExportComplete"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            }catch(Exception ex){
                ex.ToString();
                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp); 
                MessageBox.Show(RM.GetString("ErreurExport") + " : " + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }



        private void testToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult reply = MessageBox.Show(RM.GetString("MsgClose"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (reply == DialogResult.Yes)
            {
                fenLogin.Close();
                this.Close();
            }
        }

        private void databaseToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exportationDeDonnéesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip2_DoubleClick(object sender, EventArgs e)
        {

        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void LVersion_DoubleClick(object sender, EventArgs e)
        {
            string text = "This version has been builded the : " + File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location).ToShortDateString() + "\n" +
                    " at " + File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location).ToShortTimeString();
            MessageBox.Show(text);
        }

        private void treeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            treeView.SelectedNode = e.Node;
        }

    }
}
