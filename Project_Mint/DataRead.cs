using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.IO.Ports;
using System.Threading;
using System.IO;
using Project_Mint.Data;
using ApplicTestModule.Data;
using System.Xml;

namespace Project_Mint
{
    internal delegate void SetProgressBarDelegateHandler2(ProgressBar pgb, int value);
    internal delegate void IncreaseProgressBarDelegateHandler2(ProgressBar pgb, int value);

    public partial class DataRead : Form
    {
        #region data
        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        public SerialPort scanPort;
        private WinUsbDevice myWinUsbDevice = new WinUsbDevice();
        private Boolean myDeviceDetected = false;
        private const String WINUSB_DEMO_GUID_STRING = "{D7904AE3-1693-435c-932D-0EAF8C5FE251}";
        private DeviceManagement myDeviceManagement = new DeviceManagement();
        private String myDevicePathName;
        internal DataRead frmMy;
        private IntPtr deviceNotificationHandle;

        List<byte[]> ListBuffer;

        private delegate void ReadFromDeviceDelegate
            (Byte pipeID,
            UInt32 bufferLength,
            ref Byte[] buffer,
            ref UInt32 lengthTransferred,
            ref Boolean success);

        private delegate void MarshalToForm(String action, String textToAdd);

        private delegate void MarshalToFormNew(String action, byte[] textToAdd);

        private readonly SynchronizationContext syncContext;

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        private int numSerie;

        public int NumSerie
        {
            get { return numSerie; }
            set { numSerie = value; }
        }

        private string msgComment;

        public string MsgComment
        {
            get { return MsgComment; }
            set { MsgComment = value; }
        }


        List<byte> listByte;
        public Thread thr;
        Waiting FenW;
        public bool synchro;

        Dictionary<int, string> listPtrMachZone3;
        Dictionary<int, string> listPtrCompZone3;
        Dictionary<int, string> listPtrGraisseurZone3;
        Dictionary<int, string> listNippleZone4;
        List<int> ListIdTournee;

        string StartAdrZ3;
        string StartAdrZ4;
        string StartAdrZ5;
        string StartAdrZ6;

        private int qtyMin;

        public int QtyMin
        {
            get { return qtyMin; }
            set { qtyMin = value; }
        }

        private int nbrTotPoint;

        public int NbrTotPoint
        {
            get { return nbrTotPoint; }
            set { nbrTotPoint = value; }
        }

        List<int> ListWriteRfid;
        private string nomGraisseur;

        public string NomGraisseur
        {
            get { return nomGraisseur; }
            set { nomGraisseur = value; }
        }

        private int CptBouchon;
        private int CptFuite;

        #endregion

        public DataRead(FenPrincipal _fen)
        {
            RM = new System.Resources.ResourceManager("Project_Mint.DataRead", typeof(DataRead).Assembly);            
            InitializeComponent();
            Fen = _fen;
            NumSerie = 0;
            frmMy = this;
            Startup();
            this.syncContext = SynchronizationContext.Current;
            listByte=  new List<byte>();
            ListBuffer = new List<byte[]>();
            ListWriteRfid = new List<int>();
            StartAdrZ3 = string.Empty;
            StartAdrZ4 = string.Empty;
            StartAdrZ5 = string.Empty;
            StartAdrZ6 = string.Empty;
            listNippleZone4 = new Dictionary<int, string>();
            listBoxAnomalie.Items.Clear();
            listBoxBouchon.Items.Clear();
            listBoxFuite.Items.Clear();
            CptBouchon = 0;
            CptFuite = 0;
            //groupBoxRemarques.Visible = false;
            //groupBox4.Visible = false;
            PaintCheckError();
            AfficherTexte();
            try
            {
                XmlDocument config = new XmlDocument();
                config.Load("Config.xml");
                QtyMin =Convert.ToInt32(config.SelectSingleNode("/config/QtyMinValue/@value").Value);
                
            }
            catch (Exception ex) { ex.ToString(); QtyMin = 3; }
        }

        public void AfficherTexte()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

            taConfig.Fill(dtConfig);

            this.Text = RM.GetString("LTitle");
            this.LTitle.Text = RM.GetString("LTitle");
            this.LMemory.Text = RM.GetString("LMemory");
            this.LSynchro.Text = RM.GetString("LSynchro");
            this.bValid.Text = RM.GetString("bValid");

            this.groupBoxRemarques.Text = RM.GetString("groupBoxRemarques");
            this.LRaison.Text = RM.GetString("LRaison");
            this.LAction.Text = RM.GetString("LAction");
            this.gbError.Text = RM.GetString("gbError");
            this.LTitle.Text = RM.GetString("LTitle");
            this.LMemory.Text = RM.GetString("LMemory");
            this.LSynchro.Text = RM.GetString("LSynchro");
            this.bValid.Text = RM.GetString("bValid");
            this.LTropGraisse.Text = RM.GetString("LTropGraisse");
            this.lPeuGraisse.Text = RM.GetString("lPeuGraisse");

            this.labelComment.Text = RM.GetString("labelComment");
            this.buttonValidComment.Text = RM.GetString("buttonValidComment");

            dataGridViewTagReconnu.Columns["ColQtyTotEff"].HeaderText = dataGridViewTagReconnu.Columns["ColQtyTotEff"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQty"].HeaderText = dataGridViewTagReconnu.Columns["ColQty"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQtyNom"].HeaderText = dataGridViewTagReconnu.Columns["ColQtyNom"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColTolGraisse"].HeaderText = dataGridViewTagReconnu.Columns["ColTolGraisse"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQtyFuite"].HeaderText = dataGridViewTagReconnu.Columns["ColQtyFuite"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColQtyBouch"].HeaderText = dataGridViewTagReconnu.Columns["ColQtyBouch"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewTagReconnu.Columns["ColPress"].HeaderText = dataGridViewTagReconnu.Columns["ColPress"].HeaderText + " (bars)" ;
            dataGridViewTagReconnu.Columns["ColPressNom"].HeaderText = dataGridViewTagReconnu.Columns["ColPressNom"].HeaderText + " (bars)";
            dataGridViewTagReconnu.Columns["ColTolPression"].HeaderText = dataGridViewTagReconnu.Columns["ColTolPression"].HeaderText + " (bars)";
            dataGridViewTagReconnu.Columns["ColTime"].HeaderText = dataGridViewTagReconnu.Columns["ColTime"].HeaderText + " (sec)";
            

            dataGridViewOublier.Columns["dataGridViewTextBoxColumn3"].HeaderText = dataGridViewOublier.Columns["dataGridViewTextBoxColumn3"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewOublier.Columns["ColQtyNomOublie"].HeaderText = dataGridViewOublier.Columns["ColQtyNomOublie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewOublier.Columns["ColTolGraisseOublie"].HeaderText = dataGridViewOublier.Columns["ColTolGraisseOublie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewOublier.Columns["dataGridViewTextBoxColumn4"].HeaderText = dataGridViewOublier.Columns["dataGridViewTextBoxColumn4"].HeaderText + " (bars)";
            dataGridViewOublier.Columns["ColPressNomOublie"].HeaderText = dataGridViewOublier.Columns["ColPressNomOublie"].HeaderText + " (bars)";
            dataGridViewOublier.Columns["ColTolPressOublie"].HeaderText = dataGridViewOublier.Columns["ColTolPressOublie"].HeaderText + " (bars)";
            dataGridViewOublier.Columns["dataGridViewTextBoxColumn2"].HeaderText = dataGridViewOublier.Columns["dataGridViewTextBoxColumn2"].HeaderText + " (sec)";


            dataGridViewAnomalies.Columns["ColQtyTotAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColQtyTotAnomalie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColQtyAnomalie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyNomAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColQtyNomAnomalie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColTolGraisseAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColTolGraisseAnomalie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyFuiteAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColQtyFuiteAnomalie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColQtyBouchAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColQtyBouchAnomalie"].HeaderText + " (" + dtConfig[0].GreaseUnity + ")";
            dataGridViewAnomalies.Columns["ColPressAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColPressAnomalie"].HeaderText + " (bars)";
            dataGridViewAnomalies.Columns["ColPressNomAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColPressNomAnomalie"].HeaderText + " (bars)";
            dataGridViewAnomalies.Columns["ColTolPressAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColTolPressAnomalie"].HeaderText + " (bars)";
            dataGridViewAnomalies.Columns["ColDureeAnomalie"].HeaderText = dataGridViewAnomalies.Columns["ColDureeAnomalie"].HeaderText + " (sec)";


        }

        private byte[] Write_Paquet5(int mode, int adrOctet, int nbrOctet)
        {
            byte[] tab = new byte[4];

            tab[0] = 5;//type
            tab[1] = Convert.ToByte(mode); //1=lecture de log,2=lecture des modifs,3=lecture adresse memoire
            tab[2] = Convert.ToByte(adrOctet);
            tab[3] = Convert.ToByte(nbrOctet);

            return tab;
        }

        //Mise à jour de l'horloge
        private byte[] Write_Paquet2()
        {
            byte[] tab = new byte[7];

            tab[0] = 2;//type
            tab[1] = Convert.ToByte(DateTime.Now.Year.ToString().Substring(2));
            tab[2] = Convert.ToByte(DateTime.Now.Month.ToString());
            tab[3] = Convert.ToByte(DateTime.Now.Day.ToString());
            tab[4] = Convert.ToByte(DateTime.Now.Hour.ToString());
            tab[5] = Convert.ToByte(DateTime.Now.Minute.ToString());
            tab[6] = Convert.ToByte(DateTime.Now.Second.ToString());

            return tab;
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

        private delegate bool Find();

        private void button1_Click(object sender, EventArgs e)
        {
            if ((dataGridViewTagReconnu.Rows.Count == 0) && (dataGridViewOublier.Rows.Count == 0)) return;
            if (CheckErrorListInGrid().Equals(true))
            {
                //MessageBox.Show(RM.GetString("Attention"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                var res = MessageBox.Show(RM.GetString("QuestionValid"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res.Equals(DialogResult.Yes))
                {
                    myDeviceDetected = false;
                    if ((bool)this.Invoke(new Find(FindMyDevice)).Equals(true))
                        MessageBox.Show(RM.GetString("DisconnectModule"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                    {
                        if (SaveHistoryInDB().Equals(true))
                        {  
                            this.Close();
                        }
                        else
                            MessageBox.Show(RM.GetString("ErrorEnreg"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show(RM.GetString("CompleteAnomalies"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                tabControl1.SelectedIndex= 1;
            }
        }        

        private bool CheckErrorListInGrid()
        {
            //bool res=true;
            //foreach (DataGridViewRow row in dataGridViewAnomalies.Rows)
            //{
            //    if (row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString().Equals(""))
            //        res = false;
            //}
            //return res;
            return true;
        }

        #region Methode module
     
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

        #endregion

        

        #region Zone

        private void CompleteTab0(byte[] tab)
        {
            for (int i = 0; i < tab.Length; i++)
            {
                tab[i] = 0x00;
            }
        }

        private void CompleteTab(byte[] tab)
        {
            for (int i = 0; i < tab.Length; i++)
            {
                tab[i] = 0xFF;
            }
        }

        #endregion  

        #region convertion
        public List<byte> AddString(List<byte> _listByte, string KeyString, int nbrOctets)
        {
            _listByte.Add(Convert.ToByte(KeyString.Length));
            Encoding iso = Encoding.GetEncoding("ISO-8859-15");
            Encoding utf8 = Encoding.UTF8;
            byte[] ub = utf8.GetBytes(KeyString);
            byte[] tmp = Encoding.Convert(utf8, iso, ub);
            //byte[] tmp = System.Text.Encoding.ASCII.GetBytes(KeyString);
            int i = 0;
            for (i = 0; i < tmp.Length; i++)
            {
                _listByte.Add(tmp[i]);
            }
            for (int j = i; j < nbrOctets - 1; j++)
            {
                _listByte.Add(0xFF);
            }
            return _listByte;
        }        

        public byte[] ConvertStrToByteNbr(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            //int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[2];
            b[0] = (byte)(inVal >> 8);
            b[1] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertStrToByteNbr2(string _adr)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[2];
            b[0] = (byte)(inVal >> 8);
            b[1] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertStrToByteAdr(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            //int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertStrToBytePression(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            //int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertStrToByte4(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            //int inVal = Convert.ToInt32(_adr);
            byte[] b = new byte[4];
            b[0] = (byte)(inVal >> 24);
            b[1] = (byte)(inVal >> 16);
            b[2] = (byte)(inVal >> 8);
            b[3] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertIntToByteTab4(string _str)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_str);
            byte[] b = new byte[4];
            b[0] = (byte)(inVal >> 24);
            b[1] = (byte)(inVal >> 16);
            b[2] = (byte)(inVal >> 8);
            b[3] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertIntToByteTab3(string _str)
        {
            //int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            int inVal = Convert.ToInt32(_str);
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }

        public string AddHexAdr(string adr, int nbr)
        {
            //Ajoute 1 pour le nombre de machine
            int tmp = HexToDec(adr);
            tmp = tmp + nbr;
            return DecToHex(tmp);
        }

        // Hexadecimal to Decimal
        public static int HexToDec(string hexValue)
        {
            return Int32.Parse(hexValue, System.Globalization.NumberStyles.HexNumber);
        }

        // Decimal to Hexadecimal
        public static string DecToHex(int decValue)
        {
            return string.Format("{0:x}", decValue);
        }

        #endregion        

        private void SetProgressBarMemory(int value)
        {
            pbMemory.CreateGraphics().DrawString(value.ToString() + "%", new Font("Arial", (float)8.25, FontStyle.Regular), Brushes.Black, new PointF(progressBar1.Width / 2 - 10, progressBar1.Height / 2 - 7));
            pbMemory.Value = value;
        }

        private int ConvertByteTab4ToInt(byte[] tab)
        {
            int nbr = (int)tab[0] * (int)Math.Pow(256, 3);
            nbr = nbr + (int)tab[1] * (int)Math.Sqrt(256);
            nbr = nbr + ((int)tab[2] * (int)256);
            nbr = nbr + (int)tab[3];

            return nbr;
        }

        private void ReadCompleteData()
        {
            bool check = false;
            byte[] tmp = null;
            byte[] tabTmp = new byte[3];
            byte[] data4 = new byte[4];
            try
            {
                grbWait.Visible = true;
                this.Cursor = Cursors.WaitCursor;
                this.Refresh();
                this.Invoke(SetProgressBarDelegate, this.progressBar1, 40);
                #region Paquet 1 pour l'initialisation
                SendPaquet1();
                IAsyncResult iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10);
                this.EndInvoke(iar2);
                Thread.Sleep(1000);
                if (ListBuffer.Count > 0)
                {
                    tmp = ListBuffer[0];
                    //data4[0] = tmp[4];
                    //data4[1] = tmp[5];
                    //data4[2] = tmp[6];
                    //data4[3] = tmp[7];
                    //NumSerie = ConvertByteTab4ToInt(data4);
                    string hexValue = tmp[4].ToString("X") + tmp[5].ToString("X") + tmp[6].ToString("X") + tmp[7].ToString("X");
                    //hexValue = data4[0].ToString() + data4[1].ToString() + data4[2].ToString() + data4[3].ToString();
                    NumSerie = int.Parse(hexValue, System.Globalization.NumberStyles.HexNumber);

                    if (CheckDataFromNumSerieInHistory().Equals(true))
                    {
                        if (tmp[0].Equals(1))
                        {
                            SetProgressBarMemory(Convert.ToInt32(tmp[21]));
                            switch (1)//tmp[1]
                            {
                                case 1://0X00
                                    if (CheckDataFromModule().Equals(true))
                                    {
                                        check = true;
                                        #region Paquet 2 pour la synchro
                                        if (check.Equals(true))
                                        {
                                            check = Paquet2();
                                        }
                                        #endregion
                                        iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10);
                                        this.EndInvoke(iar2);
                                        #region Paquet 5 pour le journal
                                        if (check.Equals(true))
                                        {
                                            check = Paquet5();
                                        }
                                        #endregion
                                        iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10);
                                        this.EndInvoke(iar2);
                                    }
                                    else
                                    {
                                        check = false;
                                        MessageBox.Show(RM.GetString("NoData"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    }
                                    break;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(RM.GetString("NoMoreData") + " " + NumSerie, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //check = false;
                    }
                }
                #endregion
                iar2 = this.BeginInvoke(IncreaseProgressBarDelegate, this.progressBar1, 10);
                this.EndInvoke(iar2);
                RefreshAllGrid();
                if (check.Equals(true))
                    MessageBox.Show(RM.GetString("TransfertComplete"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                PaintTolGreasePressure();
                grbWait.Visible = false;
                this.Cursor = Cursors.Default;
                this.Refresh();

                if (check == false)
                    Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private bool CheckDataFromModule()
        {
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();            

            taHist.SelectByNumSerie(dtHist, NumSerie);
            if (dtHist.Count > 0)
                return true;
            else
                return false;
        }

        #region paquet 1
        private byte[] Write_Paquet1()
        {
            byte[] tab = new byte[1];

            tab[0] = 1;//type


            return tab;
        }

        private void SendPaquet1()
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet1(); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet1();
                    //ReadDataViaBulkTransfer();
                }
                //else
                //    MessageBox.Show("Device not detected");
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void ReadPaquet1()
        {
            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetRcvPaquet1),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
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

        #endregion

        #region paquet 2
        private bool Paquet2()
        {
            bool check = false;
            byte[] tmp = null;
            ListBuffer.Clear();
            SendPaquet2();
            Thread.Sleep(1000);
            if (ListBuffer.Count > 0)
            {
                tmp = ListBuffer[0];
                if (tmp[0].Equals(0))
                {
                    check = true;
                }
                else
                    MessageBox.Show(RM.GetString("ErrorSynchro"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return check;
        }

        private void SendPaquet2()
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet2(); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet2();
                    //ReadDataViaBulkTransfer();
                }
                //else
                //    MessageBox.Show("Device not detected");
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void ReadPaquet2()
        {
            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetRcvPaquet2),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void GetRcvPaquet2(IAsyncResult ar)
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

        #endregion

        #region paquet 5
        private bool Paquet5()
        {
            bool check = false;

            ListBuffer.Clear();
            SendPaquet5();
            Thread.Sleep(1000);
            if (ListBuffer.Count > 0)
            {
                foreach (byte b in ListBuffer[0])
                {
                    if (b.Equals(5))
                    {
                        ReadLogPaquet5(ListBuffer[0]);
                        check = true;
                    }
                    break;
                }
            }

            return check;
        }

        private void SendPaquet5()
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet5(1, 0, 0); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet5();
                    //ReadDataViaBulkTransfer();
                }
                //else
                //    MessageBox.Show("Device not detected");
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void ReadPaquet5()
        {
            IAsyncResult ar = null;
            Byte[] buffer = new Byte[64];
            UInt32 bytesRead = 0;
            UInt32 bytesToRead = System.Convert.ToUInt32(64);
            Boolean success = false;

            ReadFromDeviceDelegate MyReadFromDeviceDelegate =
                new ReadFromDeviceDelegate(myWinUsbDevice.ReadViaBulkTransfer);

            try
            {
                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetRcvPaquet5),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void GetRcvPaquet5(IAsyncResult ar)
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

        public void ReadLogPaquet5(byte[] buffer)
        {
            int i = 0;
            int nbrPaquet = (int)buffer[1] * (int)Math.Sqrt(256);
            nbrPaquet = nbrPaquet + ((int)buffer[2] * (int)256);
            nbrPaquet = nbrPaquet + (int)buffer[3];

            ListBuffer = new List<byte[]>();
            for (i = 0; i < nbrPaquet; i++)
            {
                Thread.Sleep(5);
                ReadPaquet5();
            }

            if (i.Equals(nbrPaquet))
            {
                //MessageBox.Show("Data received complete");
                WorkData();
            }
            else
                MessageBox.Show("Error, " + i + " package from " + nbrPaquet + " received", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        private delegate void Exec();
        private void ReadInvoke()
        {
            this.Invoke(new Exec(ReadCompleteData));
        }

        private SetProgressBarDelegateHandler2 SetProgressBarDelegate;
        private IncreaseProgressBarDelegateHandler2 IncreaseProgressBarDelegate;

        private void SetProgressBar(ProgressBar pgb, int value)
        {
            pgb.Maximum = value;
            pgb.Value = 0;
        }
        private void IncreaseProgressBar(ProgressBar pgb, int value)
        {
            pgb.Increment(value);
        }

        private void DataRead_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mINTDataSet.ERROR_MSG' table. You can move, or remove it, as needed.
            this.eRROR_MSGTableAdapter.Fill(this.mINTDataSet.ERROR_MSG);
            this.SetProgressBarDelegate = new SetProgressBarDelegateHandler2(SetProgressBar);
            this.IncreaseProgressBarDelegate = new IncreaseProgressBarDelegateHandler2(IncreaseProgressBar);
            
            Thread thr = new Thread(new ThreadStart(ReadInvoke));
            thr.IsBackground = true;
            thr.Start();
            this.eRROR_MSGTableAdapter.Fill(this.mINTDataSet.ERROR_MSG);
            LoadCbbErrMsg();
        }

        private void LoadCbbErrMsg()
        {
            MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
            MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();

            taMsg.Fill(dtMsg);
            cbbErrCodeOublie.Items.Clear();
            cbbErrCodeAnomalie.Items.Clear();
            cbbErrCodeOublie.Items.Add("Veuillez sélectionner une raison");
            cbbErrCodeAnomalie.Items.Add("Veuillez sélectionner une raison");
            foreach (DataRow dr in dtMsg)
            {
                cbbErrCodeOublie.Items.Add(dr["ErrorMsg"].ToString());
                cbbErrCodeAnomalie.Items.Add(dr["ErrorMsg"].ToString());
            }
            cbbErrCodeOublie.SelectedIndex = 0;
            cbbErrCodeAnomalie.SelectedIndex = 0;
            findWidthForDropDown(cbbErrCodeOublie);
            findWidthForDropDown(cbbErrCodeAnomalie);
        }

        private bool CheckDataFromNumSerieInHistory()
        {
            bool check = false;
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();

            taHist.SelectByNumSerie(dtHist, NumSerie);
            if (dtHist.Count > 0)
                check = true;

            return check;
        }

        private int CalculNewAdr(byte[] tab)
        {
            int i = 4096;
            bool flag = false;
            while (flag.Equals(false))
            {
                if (tab.Length < i)
                    flag = true;
                else
                    i = i + 4096;
            }
            return i;
        }

        private int Convert4ByteToInt(byte[] tmp)
        {
            int nbrPaquet = (int)tmp[0] * (int)Math.Pow(256, 3);
            nbrPaquet = (int)tmp[1] * (int)Math.Pow(256, 2);
            nbrPaquet = nbrPaquet + ((int)tmp[2] * (int)256);
            nbrPaquet = nbrPaquet + (int)tmp[3];
            return nbrPaquet;
        }

        private int Convert3ByteToInt(byte[] tmp)
        {
            int nbrPaquet = (int)tmp[0] * (int)Math.Pow(256, 2);
            nbrPaquet = nbrPaquet + ((int)tmp[1] * (int)256);
            nbrPaquet = nbrPaquet + (int)tmp[2];
            return nbrPaquet;
        }

        private int Convert2ByteToInt(byte[] tmp)
        {
            int nbrPaquet = ((int)tmp[0] * (int)256);
            nbrPaquet = nbrPaquet + (int)tmp[1];
            return nbrPaquet;
        }

        private void WorkData()
        {
            for (int i = 0; i < ListBuffer.Count; i++)
            {
                byte[] paquet = ListBuffer[i];
                switch (paquet[0])
                {
                    case 0x01:
                        synchro = false;
                        break;
                    case 0x02:
                        WorkPackage2(paquet); // synchro Date
                        break;
                    case 0x04:
                        WorkPackage4(paquet);
                        break;
                    case 0x05:
                        WorkPackage5(paquet);
                        break;
                    case 0x10:
                        WorkPackage10(paquet);
                        break;
                    case 0x11:
                        WorkPackage11(paquet);
                        break;
                    case 0x12:
                        WorkPackage12(paquet);
                        break;
                    case 0x20:
                        WorkPackage20(paquet);
                        break;
                    case 0xCA:
                        WorkPackageCA(paquet);
                        break;
                }
            }
            CheckTagsOubli();
            //PaintZeroQtyAndCopy();
            CheckProgTagInTreeview();
            AfficheNbrTotalPoint();
            if (CptBouchon > 0)
                listBoxAnomalie.Items.Add("BOUCHON (" + CptBouchon + ")");
            if (CptFuite > 0)
                listBoxAnomalie.Items.Add("FUITE (" + CptFuite + ")");
        }

        private void CheckProgTagInTreeview()
        {
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
          
            bool checkComp = true;
            bool checkTrans = true;

            taMach.Fill(dtMach);
            foreach (DataRow drMach in dtMach)
            {
                if (drMach["ProgrammedRFID"].ToString().Equals("255"))//Pas encore programme au complet
                {
                    taComp.FindByIDMachine(dtComp, Convert.ToInt32(drMach["MachineID"].ToString()));                    
                    foreach (DataRow drComp in dtComp)
                    {                        
                        taTrans.SelectByCompID(dtTrans, Convert.ToInt32(drComp["ComponentID"].ToString()));
                        foreach (DataRow drTrans in dtTrans)
                        {
                            if (drTrans["ProgrammedRFID"].ToString().Equals("255"))
                                checkTrans = false;
                        }
                        if(checkTrans.Equals(true))
                            taComp.UpdateProgRFID(0, Convert.ToInt32(drComp["ComponentID"].ToString()));
                        checkTrans = true;
                        if (drComp["ProgrammedRFID"].ToString().Equals("255"))
                            checkComp = false;   
                    }
                    if (checkComp.Equals(true))
                        taMach.UpdateProgRFID(0, Convert.ToInt32(drMach["MachineID"].ToString()));
                    checkComp = true;
                }
            }
        }

        private void AfficheNbrTotalPoint()
        {
            txtTotalEff.Text = dataGridViewTagReconnu.Rows.Count.ToString();
            txtTotOublie.Text = dataGridViewOublier.Rows.Count.ToString();
            txtTotalAnomalie.Text = dataGridViewAnomalies.Rows.Count.ToString();
            txtTotalAddTag.Text = dataGridViewAddTag.Rows.Count.ToString();
            LTotEffOublie.Text = "/" + NbrTotPoint;
        }

        private void PaintTolGreasePressure()//Verifie que la quantite ne depasse pas la tolérance
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();

            foreach (DataGridViewRow rowGrid in dataGridViewTagReconnu.Rows)
            {
                decimal qty=Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColQty"].ColumnIndex].Value.ToString());
                decimal qtyTol = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColTolGraisse"].ColumnIndex].Value.ToString());
                decimal pres = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColPress"].ColumnIndex].Value.ToString());
                decimal presTol = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColTolPression"].ColumnIndex].Value.ToString());
                decimal qtyBouchon = Convert.ToDecimal(rowGrid.Cells[rowGrid.Cells["ColQtyBouch"].ColumnIndex].Value.ToString()); 
                taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(rowGrid.Cells[rowGrid.Cells["ColTagID"].ColumnIndex].Value.ToString()));
                if ( (qty + qtyBouchon) < ((decimal)dtTrans[0].GreaseQuantity) - qtyTol)  // || (pres<((decimal)dtTrans[0].RefPressure-presTol)))
                {
                    rowGrid.DefaultCellStyle.BackColor = Color.Yellow;
                }
                else if ( (qty + qtyBouchon) > ((decimal)dtTrans[0].GreaseQuantity) + qtyTol)// || pres > ((decimal)dtTrans[0].RefPressure + presTol))
                { rowGrid.DefaultCellStyle.BackColor = Color.DarkOrange; }
            }
        }

        private void PaintZeroQtyAndCopy()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
            string[] row2;
            int ind = 0;

            foreach (DataGridViewRow rowGrid in dataGridViewTagReconnu.Rows)
            {
                if (rowGrid.Cells[rowGrid.Cells["ColQty"].ColumnIndex].Value.ToString().Equals("0"))
                {
                    taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(rowGrid.Cells[rowGrid.Cells["ColTagID"].ColumnIndex].Value.ToString()));
                    //rowGrid.DefaultCellStyle.BackColor = Color.Red;
                        
                    if(dtTrans.Count>0)
                        row2 = new string[] { "", "", "", dtTrans[0].TransponderID.ToString(), "0", dtTrans[0].GreaseQuantity.ToString(),"", rowGrid.Cells[rowGrid.Cells["ColQtyFuite"].ColumnIndex].Value.ToString(), rowGrid.Cells[rowGrid.Cells["ColQtyBouch"].ColumnIndex].Value.ToString(), "0", dtTrans[0].RefPressure.ToString(), "", rowGrid.Cells[rowGrid.Cells["ColTime"].ColumnIndex].Value.ToString(), "1" ,"",""};
                    else
                        row2 = new string[] { "", "", "", "0", "0","0","0","0","0", "","0", "0", "", rowGrid.Cells[rowGrid.Cells["ColTime"].ColumnIndex].Value.ToString(), "1","",""};
                    dataGridViewOublier.Rows.Add(row2);
                    dataGridViewTagReconnu.Rows.RemoveAt(ind);
                }
                ind += 1;
            }
        }

        private void CheckTagsOubli()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();
            MINTDataSetTableAdapters.SCHEDULESTableAdapter taPlanning = new Project_Mint.MINTDataSetTableAdapters.SCHEDULESTableAdapter();
            MINTDataSet.SCHEDULESDataTable dtPlanning = new MINTDataSet.SCHEDULESDataTable();
            List<int> listEff = new List<int>();

            foreach (DataGridViewRow dr in dataGridViewTagReconnu.Rows)
            {
                listEff.Add(Convert.ToInt32(dr.Cells[dr.Cells["ColTagID"].ColumnIndex].Value));
            }

            foreach (DataGridViewRow dr in dataGridViewOublier.Rows)
            {
                listEff.Add(Convert.ToInt32(dr.Cells[dr.Cells["ColTagIdOublie"].ColumnIndex].Value));
            }
            foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
            {
                if (dr.Cells[dr.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString().Equals("0"))
                    taNipple.SelectByRFIDTypeAll(dtNipple, dr.Cells[dr.Cells["ColIdAnomalie"].ColumnIndex].Value.ToString());
                else
                    taNipple.SelectByIDNipple(dtNipple,Convert.ToInt32(dr.Cells[dr.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString()));
                if(dtNipple.Count>0)
                    listEff.Add(Convert.ToInt32(dtNipple[0].TransponderID));
            }

            taHist.SelectByNumSerie(dtHist, NumSerie);
            NomGraisseur = dtHist[0].NomGraisseur;
            int idPlanning=dtHist[0].IdPlanning;
            bool found = false;
            NbrTotPoint = dtHist.Count;
            int cpt = 0;
            foreach (DataRow dr in dtHist)
            {
                foreach (int tag in listEff)
                {
                    if (tag.ToString().Equals(dr["IdTagSend"].ToString()))
                    {
                        found = true; cpt += 1;
                        break;
                    }
                }
                if (found.Equals(false))
                {
                    if (!dr["IdTagSend"].ToString().Equals("0"))
                    {
                        bool found2 = false;
                        string[] row = new string[] { "","","",dr["IdTagSend"].ToString(), "0","","", "0","","", "0", "1","","" };
                        foreach (DataGridViewRow dr2 in dataGridViewOublier.Rows)
                        {
                            if (dr2.Cells[dr2.Cells["ColTagIdOublie"].ColumnIndex].Value.ToString().Equals(dr["IdTagSend"].ToString()))
                                found2 = true;
                        }
                        if(found2.Equals(false))
                            dataGridViewOublier.Rows.Add(row);
                    }
                }
                found = false;
            }
            //Mettre la date de plannif à jour
            DateTime d = new DateTime();
            try
            {
                d = Convert.ToDateTime(LSynchrodate.Text);
            }
            catch (Exception ex) { ex.ToString();  d = DateTime.Now; }
            taPlanning.UpdatePerformedDate(d.ToString(), idPlanning);
            taPlanning.SelectFromID(dtPlanning, idPlanning);
            msgComment = dtPlanning[0].Comment.ToString();
            //Effacer l historique dans send data
            //taHist.DeleteFromNumSerie(NumSerie);
        }

        private void WorkPackage2(byte[] paquet)
        {
            //MessageBox.Show("Paquet 2");
            synchro = true;
            LSynchrodate.Visible = true;
            LSynchrodate.Text = paquet[3].ToString() + "/" + paquet[2].ToString() + "/20" + paquet[1].ToString() + " " + paquet[4].ToString() + ":" + paquet[5].ToString() + ":" + paquet[6].ToString();
        }

        private void WorkPackage4(byte[] paquet)
        {
            try
            {
                //MessageBox.Show("Paquet 4");
                byte[] tmp = new byte[4];
                tmp[0] = paquet[1];
                tmp[1] = paquet[2];
                tmp[2] = paquet[3];
                tmp[3] = paquet[4];
                int nbr = Convert4ByteToInt(tmp);
                //Lprog.Text = nbr.ToString();
                //if (synchro.Equals(false))
                //    Lprog.BackColor = Color.Red;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void WorkPackage5(byte[] paquet)
        {
            try
            {
                MINTDataSetTableAdapters.LUBRICATORTableAdapter taLubricator=new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
                MINTDataSet.LUBRICATORDataTable dtLubricator=new MINTDataSet.LUBRICATORDataTable();

                byte[] tmp = new byte[4];
                byte tmp2 = new byte();
                string choix ="";

                tmp[0] = paquet[1];
                tmp[1] = paquet[2];
                tmp[2] = paquet[3];
                tmp[3] = paquet[4];
                int time = Convert4ByteToInt(tmp);

                tmp[0] = paquet[5];
                tmp[1] = paquet[6];
                tmp[2] = paquet[7];
                tmp[3] = paquet[8];

                int rfid = Convert4ByteToInt(tmp);

                tmp2 = paquet[9];
                if (tmp2.Equals(0x00))
                    choix = "Changement par menu";
                else
                    choix = "Changement par lecture RFID";
                taLubricator.SelectByRFID(dtLubricator,rfid.ToString());
                string[] row = new string[] { time.ToString(), rfid.ToString(), dtLubricator[0].IdLubricator.ToString(), dtLubricator[0].LubricatorName, choix };

                dataGridViewGraisseurs.Rows.Add(row);

            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private bool CheckInTournee(int id)
        {
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();

            taHist.SelectByNumSerieIdTag(dtHist, NumSerie, id);
            if (dtHist.Count > 0)
                return true;
            else
                return false;
        }

        /*****************************************************/
        /* Graissage d'un tag avec un TagID reconnu par RFID */
        /*****************************************************/
        private void WorkPackage10(byte[] paquet) 
        {
            try
            {
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtNipple=new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.LUBRICATORTableAdapter taLubricator = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
                MINTDataSet.LUBRICATORDataTable dtLubricator = new MINTDataSet.LUBRICATORDataTable();
                MINTDataSetTableAdapters.MODULETableAdapter taMod = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
                MINTDataSet.MODULEDataTable dtMod = new MINTDataSet.MODULEDataTable();

                //MessageBox.Show("Paquet 10");
                byte[] TtDebut = new byte[4];
                byte[] TtFin = new byte[4];
                byte[] Tid = new byte[3];
                byte[] Qty = new byte[4];
                byte[] QtyFuite = new byte[4];
                byte[] QtyBouchon = new byte[4];
                byte[] RFIDUser = new byte[4];
                byte[] Press = new byte[3];
                byte type = new byte();

                TtDebut[0] = paquet[1];
                TtDebut[1] = paquet[2];
                TtDebut[2] = paquet[3];
                TtDebut[3] = paquet[4];

                TtFin[0] = paquet[5];
                TtFin[1] = paquet[6];
                TtFin[2] = paquet[7];
                TtFin[3] = paquet[8];

                int temps = Convert4ByteToInt(TtFin) - Convert4ByteToInt(TtDebut);

                Tid[0] = paquet[9];
                Tid[1] = paquet[10];
                Tid[2] = paquet[11];
                int id = Convert3ByteToInt(Tid);


                //Appartient a la tournee,type = 1
                if (CheckInTournee(id).Equals(true))
                    type = 1;
                else
                    type = 0;

                QtyFuite[0] = paquet[12];
                QtyFuite[1] = paquet[13];
                QtyFuite[2] = paquet[14];
                QtyFuite[3] = paquet[15];
                float test = (float)Convert4ByteToInt(QtyFuite);
                float QtyInjFuite = test / 1000;

                Qty[0] = paquet[16];
                Qty[1] = paquet[17];
                Qty[2] = paquet[18];
                Qty[3] = paquet[19];
                test = (float)Convert4ByteToInt(Qty);
                float QtyInj = test / 1000;

                QtyBouchon[0] = paquet[20];
                QtyBouchon[1] = paquet[21];
                QtyBouchon[2] = paquet[22];
                QtyBouchon[3] = paquet[23];
                test = (float)Convert4ByteToInt(QtyBouchon);
                float QtyInjBouchon = test / 1000;

                Press[0] = paquet[24];
                Press[1] = paquet[25];
                Press[2] = paquet[26];
                float test2 = (float)Convert3ByteToInt(Press);
                float QtyPress = test2 / 1000;

                RFIDUser[0] = paquet[27];
                RFIDUser[1] = paquet[28];
                RFIDUser[2] = paquet[29];
                RFIDUser[3] = paquet[30];

                int rfid = Convert4ByteToInt(RFIDUser);
                taLubricator.SelectByRFID(dtLubricator, rfid.ToString());
                //float QtyPress = 0;
                taNipple.SelectByIDNipple(dtNipple, id);
                string tmpTxt = "";
                taMod.SelectByNumSerie(dtMod, NumSerie.ToString());
                         
                if (QtyInj > 0 || QtyInjFuite > 0 || QtyInjBouchon > 0)
                {
                    string[] row = null;
                    if (dtMod[0].IdLubrifiant.Equals(dtNipple[0].LubricantsID))
                        row = new string[] { (dataGridViewTagReconnu.Rows.Count + 1).ToString(), "", "", "", id.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "1", dtLubricator[0].LubricatorName};
                    else
                        row = new string[] { (dataGridViewTagReconnu.Rows.Count + 1).ToString(), "", "", "", id.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "Graisse incompatible", temps.ToString(), "1", dtLubricator[0].LubricatorName };

                    string[] row2 = null;

                    if (type.Equals(0))
                    {
                        if (dtNipple.Count > 0)//Hors tournee
                        {
                            if (dtMod[0].IdLubrifiant.Equals(dtNipple[0].LubricantsID))
                            {
                                tmpTxt = "GRAISSAGE HORS TOURNEE";
                                row2 = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName };
                            }
                            else
                            {
                                row2 = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName };
                                tmpTxt = "GRAISSE INCOMP./HORS TOURNEE";
                            }
                        }
                    }
                    else
                    {
                        if (dtNipple.Count > 0)//Dans tournee
                        {
                            if (dtMod[0].IdLubrifiant.Equals(dtNipple[0].LubricantsID))
                                row2 = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName, "" };
                            else
                            {
                                row2 = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(),QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName, "" };
                                tmpTxt = "GRAISSE INCOMP.";
                            }
                        }
                    }
                    bool found = false; //, found2 = false;

                    //decimal TmpQtyBouch, TmpQtyFuite, TmpQtyInj = 0;
                    //TmpQtyBouch = (decimal)QtyInjBouchon;
                    //TmpQtyFuite = (decimal)QtyInjFuite;
                    //TmpQtyInj = (decimal)QtyInj;
                    if (type.Equals(1)) //Dans la tournee
                    {
                        if(1==1)//if (dtNipple[0].PointType.Equals(1))
                        {
                            foreach (DataGridViewRow dr in dataGridViewTagReconnu.Rows)
                            {
                                if (dr.Cells[dr.Cells["ColTagID"].ColumnIndex].Value.ToString().Equals(id.ToString()))
                                {
                                    dr.Cells[dr.Cells["ColTime"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColTime"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row[14].ToString());
                                    dr.Cells[dr.Cells["ColQtyTotEff"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotEff"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[5].ToString());
                                    dr.Cells[dr.Cells["ColQty"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQty"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[6].ToString());
                                    dr.Cells[dr.Cells["ColQtyFuite"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuite"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[9].ToString());
                                    dr.Cells[dr.Cells["ColQtyBouch"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouch"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[10].ToString());
                                    if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPress"].ColumnIndex].Value) < Convert.ToDecimal(row[11].ToString()))
                                        dr.Cells[dr.Cells["ColPress"].ColumnIndex].Value = Convert.ToDecimal(row[11].ToString());
                                    dr.Cells[dr.Cells["ColNbrConnect"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnect"].ColumnIndex].Value.ToString()) + 1;
                                    found = true;
                                    QtyInjBouchon = float.Parse( dr.Cells[dr.Cells["ColQtyBouch"].ColumnIndex].Value.ToString());
                                    QtyInjFuite = float.Parse(dr.Cells[dr.Cells["ColQtyFuite"].ColumnIndex].Value.ToString());
                                    QtyInj = float.Parse(dr.Cells[dr.Cells["ColQty"].ColumnIndex].Value.ToString());
                                }
                            }
                        }
                        else
                            found = false;
                        if (found.Equals(false))
                        {


                            dataGridViewTagReconnu.Rows.Add(row);
                        }

                        // DSO 4/2/2015
                        float ToleranceBouchon = (float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieBouchon) / 100;
                        float ToleranceFuite = (float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieFuite) / 100;

                        //dupliquer row dans anomalies
                        if (QtyInjBouchon - ToleranceBouchon > 0 || QtyInjFuite - ToleranceFuite > 0 ||
                            (decimal)QtyInj < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance) ||
                            (decimal)QtyInj > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                        {
                            if(1==1)//if (dtNipple[0].PointType.Equals(1))
                            {
                                foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
                                {
                                    if (dr.Cells[dr.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString().Equals(dtNipple[0].TransponderID.ToString()))
                                    {
                                        //tmpTxt = "";
                                        if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[10].ToString()) > 0 && QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance)) // DSO 25/03/2015
                                        {
                                            if (tmpTxt.Equals(""))
                                                tmpTxt = "BOUCHON ";
                                            else
                                                tmpTxt = tmpTxt + "/ BOUCHON ";
                                        }
                                        if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[9].ToString()) > 0)
                                        {
                                            if (tmpTxt.Equals(""))
                                                tmpTxt = "FUITE";
                                            else
                                                tmpTxt = tmpTxt + "/ FUITE";
                                        }
                                        if (((decimal)QtyInj + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                                        {
                                            if (tmpTxt.Equals(""))
                                                tmpTxt = "PEU GRAISSÉ ";
                                            else
                                                tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                                        }
                                        if (((decimal)QtyInj + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                                        {
                                            if (tmpTxt.Equals(""))
                                                tmpTxt = "TROP GRAISSÉ ";
                                            else
                                                tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                                        }
                                        dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row2[14].ToString());
                                        dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[5].ToString());
                                        dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[6].ToString());
                                        dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[9].ToString());
                                        dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[10].ToString());
                                        if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value) < Convert.ToDecimal(row2[11].ToString()))
                                            dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(row2[11].ToString());
                                        dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()) + 1;
                                        //if(!dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value.ToString().Contains(tmpTxt))
                                        //    dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value = dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value.ToString() + tmpTxt;
                                        //if (tmpTxt.Contains("TROP"))
                                        dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value = tmpTxt;
                                        if (tmpTxt.Equals(""))
                                            dataGridViewAnomalies.Rows.Remove(dr);
                                        found = true;
                                    }
                                }
                            }
                            else
                                found = false;
                            if (found.Equals(false))
                            {
                                if (((QtyInjBouchon - ToleranceBouchon) > 0) && (QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance)))
                                {
                                    listBoxBouchon.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptBouchon += 1;
                                    if (tmpTxt.Equals(""))
                                        tmpTxt = "BOUCHON ";
                                    else
                                        tmpTxt = tmpTxt + "/ BOUCHON ";
                                }

                                if ((QtyInjFuite - ToleranceFuite) > 0)
                                {
                                    listBoxFuite.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptFuite += 1;
                                    if (tmpTxt.Equals(""))
                                        tmpTxt = "FUITE";
                                    else
                                        tmpTxt = tmpTxt + "/ FUITE";
                                }
                                if ((decimal)(QtyInj+QtyInjBouchon) < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                                {
                                    if (tmpTxt.Equals(""))
                                        tmpTxt = "PEU GRAISSÉ ";
                                    else
                                        tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                                }
                                if ((decimal)(QtyInj+QtyInjBouchon) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                                {
                                    if (tmpTxt.Equals(""))
                                        tmpTxt = "TROP GRAISSÉ ";
                                    else
                                        tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                                }
                                row2[3] = tmpTxt;
                                dataGridViewAnomalies.Rows.Add(row2);
                            }
                        }
                    }
                    else        //Hors tournee
                    {
                        
                        if(1==1)//if (dtNipple[0].PointType.Equals(1))
                        {
                            foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
                            {
                                if (dr.Cells[dr.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString().Equals(dtNipple[0].TransponderID.ToString()))
                                {
                                    if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[10].ToString()) > 0 || QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance))
                                    {
                                        if (tmpTxt.Equals(""))
                                            tmpTxt = "BOUCHON ";
                                        else
                                            tmpTxt = tmpTxt + "/ BOUCHON ";
                                    }
                                    if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[9].ToString()) > 0)
                                    {
                                        if (tmpTxt.Equals(""))
                                            tmpTxt = "FUITE";
                                        else
                                            tmpTxt = tmpTxt + "/ FUITE";
                                    }
                                    if (((decimal)(QtyInj+QtyInjBouchon) + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                                    {
                                        if (tmpTxt.Equals(""))
                                            tmpTxt = "PEU GRAISSÉ ";
                                        else
                                            tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                                    }
                                    if (((decimal)(QtyInj+QtyInjBouchon) + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                                    {
                                        if (tmpTxt.Equals(""))
                                            tmpTxt = "TROP GRAISSÉ ";
                                        else
                                            tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                                    }
                                    dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row2[14].ToString());
                                    dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[5].ToString());
                                    dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[6].ToString());
                                    dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[9].ToString());
                                    dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[10].ToString());
                                    if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value) < Convert.ToDecimal(row2[11].ToString()))
                                        dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(row2[11].ToString());
                                    dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()) + 1;
                                    dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value = tmpTxt;
                                    if (tmpTxt.Equals(""))
                                        dataGridViewAnomalies.Rows.Remove(dr);
                                    found = true;
                                }
                            }
                        }
                        else
                            found = false;
                        if (found.Equals(false))
                        {
                            // DSO 4/2/2015
                            float ToleranceBouchon = (float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieBouchon) / 100;
                            float ToleranceFuite = (float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieFuite) / 100;
                            if ((QtyInjBouchon - ToleranceBouchon) > 0 && QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance))
                            {
                                listBoxBouchon.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptBouchon += 1;
                                if (tmpTxt.Equals(""))
                                    tmpTxt = "BOUCHON ";
                                else
                                    tmpTxt = tmpTxt + "/ BOUCHON ";
                            }
                            if ((QtyInjFuite - ToleranceFuite) > 0)
                            {
                                listBoxFuite.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptFuite += 1;
                                if (tmpTxt.Equals(""))
                                    tmpTxt = "FUITE";
                                else
                                    tmpTxt = tmpTxt + "/ FUITE";
                            }
                            if ((decimal)(QtyInj + QtyInjBouchon) < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                            {
                                if (tmpTxt.Equals(""))
                                    tmpTxt = "PEU GRAISSÉ ";
                                else
                                    tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                            }
                            if ((decimal)(QtyInj+QtyInjBouchon) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                            {
                                if (tmpTxt.Equals(""))
                                    tmpTxt = "TROP GRAISSÉ ";
                                else
                                    tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                            }
                            row2[3] = tmpTxt;
                            dataGridViewAnomalies.Rows.Add(row2);
                        }
                    }
                }
                //if(synchro.Equals(true))
                if (QtyInj > 0)
                {
                    DateTime d = Convert.ToDateTime(LSynchrodate.Text).AddSeconds(temps);
                    taNipple.UpdateLastDateFromID(d.ToString(), id);
                }

             }
            catch (Exception ex) 
            {
                ex.ToString(); 
                //MessageBox.Show(ex.ToString()); 
            }
        }

        /*****************************************************/
        /* Graissage d'un tag séléctionné dans la liste      */
        /*****************************************************/
        private void WorkPackage11(byte[] paquet)
        {
             try
            {
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
                MINTDataSet.HISTORY_SEND_DATADataTable dtHist = new MINTDataSet.HISTORY_SEND_DATADataTable();
                MINTDataSetTableAdapters.LUBRICATORTableAdapter taLubricator = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
                MINTDataSet.LUBRICATORDataTable dtLubricator = new MINTDataSet.LUBRICATORDataTable();
                MINTDataSetTableAdapters.MODULETableAdapter taMod = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
                MINTDataSet.MODULEDataTable dtMod = new MINTDataSet.MODULEDataTable();
                //MessageBox.Show("Paquet 11");
                byte[] TtDebut = new byte[4];
                byte[] TtFin = new byte[4];
                byte[] Tid = new byte[3];
                byte[] Qty = new byte[4];
                byte[] Press = new byte[3];
                byte type = new byte();
                byte[] QtyFuite = new byte[4];
                byte[] QtyBouchon = new byte[4];
                byte[] RFIDUser = new byte[4];

                TtDebut[0] = paquet[1];
                TtDebut[1] = paquet[2];
                TtDebut[2] = paquet[3];
                TtDebut[3] = paquet[4];

                TtFin[0] = paquet[5];
                TtFin[1] = paquet[6];
                TtFin[2] = paquet[7];
                TtFin[3] = paquet[8];

                int temps = Convert4ByteToInt(TtFin) - Convert4ByteToInt(TtDebut);

                Tid[0] = paquet[9];
                Tid[1] = paquet[10];
                Tid[2] = paquet[11];
                int id = Convert3ByteToInt(Tid);

                if (CheckInTournee(id).Equals(true))
                    type = 0x01;
                else
                    type = 0x00;

                QtyFuite[0] = paquet[12];
                QtyFuite[1] = paquet[13];
                QtyFuite[2] = paquet[14];
                QtyFuite[3] = paquet[15];
                float test = (float)Convert4ByteToInt(QtyFuite);
                float QtyInjFuite = test / 1000;

                Qty[0] = paquet[16];
                Qty[1] = paquet[17];
                Qty[2] = paquet[18];
                Qty[3] = paquet[19];
                test = (float)Convert4ByteToInt(Qty);
                float QtyInj = test / 1000;
                //QtyInj = 14;
                QtyBouchon[0] = paquet[20];
                QtyBouchon[1] = paquet[21];
                QtyBouchon[2] = paquet[22];
                QtyBouchon[3] = paquet[23];
                test = (float)Convert4ByteToInt(QtyBouchon);
                float QtyInjBouchon = test / 1000;


                Press[0] = paquet[24];
                Press[1] = paquet[25];
                Press[2] = paquet[26];
                float test2 = (float)Convert3ByteToInt(Press);
                float QtyPress = test2 / 1000;

                RFIDUser[0] = paquet[27];
                RFIDUser[1] = paquet[28];
                RFIDUser[2] = paquet[29];
                RFIDUser[3] = paquet[30];

                int rfid = Convert4ByteToInt(RFIDUser);
                taLubricator.SelectByRFID(dtLubricator, rfid.ToString());
                //float QtyPress = 0;
                taNipple.SelectByIDNipple(dtNipple, id);
                string[] row = null;
                string[] row2 = null;
                 bool tournee=false;
                 if (QtyInj > 0 || QtyInjFuite > 0 || QtyInjBouchon > 0)
                 {
                     taHist.SelectByNumSerie(dtHist, NumSerie);
                     foreach (DataRow dr in dtHist)
                     {
                         if (dr["IdTagSend"].ToString().Equals(dtNipple[0].TransponderID.ToString()))
                         { tournee = true; break; }
                     }
                     string tmpTxt = "";
                     taMod.SelectByNumSerie(dtMod, NumSerie.ToString());
                     if (tournee.Equals(false))
                     {
                         if (dtNipple.Count > 0)
                         {
                             if (dtMod[0].IdLubrifiant.Equals(dtNipple[0].LubricantsID))
                             {
                                 row = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName };
                                 tmpTxt = "ABSENCE DE TAG/ HORS TOURNEE";
                             }
                             else
                             {
                                 row = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName };
                                 tmpTxt = "GRAISSE INCOMP./ ABSENCE DE TAG/ HORS TOURNEE";
                             }
                         }
                     }
                     else
                     {
                         if (dtNipple.Count > 0)
                         {
                             if (dtMod[0].IdLubrifiant.Equals(dtNipple[0].LubricantsID))
                             {
                                 row = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName };
                                 tmpTxt = "ABSENCE DE TAG";
                             }
                             else
                             {
                                 row = new string[] { "", "", "", "", dtNipple[0].RFID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "", "", "1", dtNipple[0].TransponderID.ToString(), dtLubricator[0].LubricatorName };
                                 tmpTxt = "GRAISSE INCOMP./ ABSENCE DE TAG";
                             }
                         }
                     }
                     row2 = new string[] { (dataGridViewTagReconnu.Rows.Count + 1).ToString(), "", "", "", dtNipple[0].TransponderID.ToString(), (QtyInj + QtyInjFuite + QtyInjBouchon).ToString(), QtyInj.ToString(), dtNipple[0].GreaseQuantity.ToString(), "", QtyInjFuite.ToString(), QtyInjBouchon.ToString(), QtyPress.ToString(), dtNipple[0].RefPressure.ToString(), "", temps.ToString(), "1", dtLubricator[0].LubricatorName };


                     
                     bool found = false;
                     if (dtNipple[0].PointType.Equals(1))
                     {
                         foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
                         {
                             if (dr.Cells[dr.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString().Equals(dtNipple[0].TransponderID.ToString()))
                             {
                                 //tmpTxt = "";
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[10].ToString()) > 0 || QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance))
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "BOUCHON ";
                                     else
                                         tmpTxt = tmpTxt + "/ BOUCHON ";
                                 }
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[9].ToString()) > 0)
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "FUITE";
                                     else
                                         tmpTxt = tmpTxt + "/ FUITE";
                                 }
                                 if (((decimal)(QtyInj+QtyInjBouchon) + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "PEU GRAISSÉ ";
                                     else
                                         tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                                 }
                                 if (((decimal)(QtyInj+QtyInjBouchon) + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "TROP GRAISSÉ ";
                                     else
                                         tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                                 }
                                 dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row[14].ToString());
                                 dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[5].ToString());
                                 dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[6].ToString());
                                 dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[9].ToString());
                                 dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[10].ToString());
                                 //dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[11].ToString());
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value) < Convert.ToDecimal(row[11].ToString()))
                                 { 
                                     dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(row[11].ToString());                                 
                                 }
                                 dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()) + 1;
                                 dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value = tmpTxt;
                                 found = true;
                             }
                         }
                     }
                     else
                         found = false;
                     if (found.Equals(false))
                     {
                         row[3] = tmpTxt;
                         foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
                         {
                             if (dr.Cells[dr.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString().Equals(dtNipple[0].TransponderID.ToString()))
                             {
                                 //tmpTxt = "";
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[10].ToString()) > 0 || QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance))
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "BOUCHON ";
                                     else
                                         tmpTxt = tmpTxt + "/ BOUCHON ";
                                 }
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row2[9].ToString()) > 0)
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "FUITE";
                                     else
                                         tmpTxt = tmpTxt + "/ FUITE";
                                 }
                                 if (((decimal)(QtyInj + QtyInjBouchon) + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) < ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "PEU GRAISSÉ ";
                                     else
                                         tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                                 }
                                 if (((decimal)(QtyInj +QtyInjBouchon) + Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString())) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                                 {
                                     if (tmpTxt.Equals(""))
                                         tmpTxt = "TROP GRAISSÉ ";
                                     else
                                         tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                                 }
                                 dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row[14].ToString());
                                 dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[5].ToString());
                                 dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[6].ToString());
                                 dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[9].ToString());
                                 dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[10].ToString());
                                 //dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[11].ToString());
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value) < Convert.ToDecimal(row[11].ToString()))
                                 {
                                     dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(row[11].ToString());
                                 }
                                 dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()) + 1;
                                 dr.Cells[dr.Cells["ColRemarque"].ColumnIndex].Value = tmpTxt;
                                 found = true;
                             }
                         }
                         if (found.Equals(false))
                         {

                                                     // DSO 24/3/2015
                            float ToleranceBouchon = (float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieBouchon) / 100;
                            float ToleranceFuite = (float)(dtNipple[0].GreaseQuantity * dtNipple[0].AnomalieFuite) / 100;

                             //DSO 25/3/2015 -> et au lieu de ou
                             if ((QtyInjBouchon - ToleranceBouchon > 0) && (QtyPress >= (dtNipple[0].RefPressure + dtNipple[0].PressureTolerance)))
                             {
                                 if (tmpTxt.Equals(""))
                                     tmpTxt = "BOUCHON ";
                                 else
                                     tmpTxt = tmpTxt + "/ BOUCHON ";
                             }
                             if (QtyInjFuite - ToleranceFuite > 0)
                             {
                                 if (tmpTxt.Equals(""))
                                     tmpTxt = "FUITE";
                                 else
                                     tmpTxt = tmpTxt + "/ FUITE";
                             }
                             if ((decimal)(QtyInj + QtyInjBouchon )< ((decimal)dtNipple[0].GreaseQuantity - (decimal)dtNipple[0].GreaseTolerance))
                             {
                                 if (tmpTxt.Equals(""))
                                     tmpTxt = "PEU GRAISSÉ ";
                                 else
                                     tmpTxt = tmpTxt + "/ PEU GRAISSÉ ";
                             }
                             if ((decimal)(QtyInj + QtyInjBouchon) > ((decimal)dtNipple[0].GreaseQuantity + (decimal)dtNipple[0].GreaseTolerance))
                             {
                                 if (tmpTxt.Equals(""))
                                     tmpTxt = "TROP GRAISSÉ ";
                                 else
                                     tmpTxt = tmpTxt + "/ TROP GRAISSÉ ";
                             }
                             row[3] = tmpTxt;
                             dataGridViewAnomalies.Rows.Add(row);
                         }
                     }
                     found = false;
                     //Ajouter anomalie dans tag effectué
                     //if (dtNipple[0].PointType.Equals(1))
                     //{
                         foreach (DataGridViewRow dr in dataGridViewTagReconnu.Rows)
                         {
                             if (dr.Cells[dr.Cells["ColTagID"].ColumnIndex].Value.ToString().Equals(id.ToString()))
                             {
                                 dr.Cells[dr.Cells["ColTime"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColTime"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row[14].ToString());
                                 dr.Cells[dr.Cells["ColQtyTotEff"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotEff"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[5].ToString());
                                 dr.Cells[dr.Cells["ColQty"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQty"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[6].ToString());
                                 dr.Cells[dr.Cells["ColQtyFuite"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyFuite"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[9].ToString());
                                 dr.Cells[dr.Cells["ColQtyBouch"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyBouch"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[10].ToString());
                                 if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPress"].ColumnIndex].Value) < Convert.ToDecimal(row[11].ToString()))
                                     dr.Cells[dr.Cells["ColPress"].ColumnIndex].Value = Convert.ToDecimal(row[11].ToString());
                                 dr.Cells[dr.Cells["ColNbrConnect"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnect"].ColumnIndex].Value.ToString()) + 1;
                                 found = true;
                             }
                         }
                     //}
                     //else
                     //    found = false;
                     if (found.Equals(false))
                     {
                         dataGridViewTagReconnu.Rows.Add(row2);
                         if (tmpTxt.Contains("BOUCHON"))
                         { listBoxBouchon.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptBouchon += 1; }
                         if (tmpTxt.Contains("FUITE"))
                         { listBoxFuite.Items.Add((dataGridViewTagReconnu.Rows.Count).ToString()); CptFuite += 1; }
                     }
                     
                        
                 }
            }
            catch (Exception ex) {
                ex.ToString();
                //MessageBox.Show(ex.ToString()); 
            }
        }

        /*****************************************************/
        /* Calibration                                       */
        /*****************************************************/
        private void WorkPackageCA(byte[] paquet)
        {
            try
            {

                MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
                MINTDataSet.HISTORY_CALIBRATIONDataTable dtHist = new MINTDataSet.HISTORY_CALIBRATIONDataTable();
                byte[] TtDebut = new byte[4];
                byte[] TtFin = new byte[4];

                byte[] Vol = new byte[2];
                byte[] PressNullADC = new byte[2];
                byte[] PressRefADC = new byte[2];
                byte[] PressRef = new byte[3];

                TtDebut[0] = paquet[1];
                TtDebut[1] = paquet[2];
                TtDebut[2] = paquet[3];
                TtDebut[3] = paquet[4];

                TtFin[0] = paquet[5];
                TtFin[1] = paquet[6];
                TtFin[2] = paquet[7];
                TtFin[3] = paquet[8];

                int temps = Convert4ByteToInt(TtFin) - Convert4ByteToInt(TtDebut);

                int Status = paquet[9];

                Vol[0] = paquet[10];
                Vol[1] = paquet[11];
                int vol = Convert2ByteToInt(Vol);

                PressNullADC[0] = paquet[12];
                PressNullADC[1] = paquet[13];
                int pressNullADC = Convert2ByteToInt(PressNullADC);

                PressRefADC[0] = paquet[14];
                PressRefADC[1] = paquet[15];
                int pressRefADC = Convert2ByteToInt(PressRefADC);

                PressRef[0] = paquet[16];
                PressRef[1] = paquet[17];
                PressRef[2] = paquet[18];
                int pressRef = Convert2ByteToInt(PressRef);
                int idRap = 0;
                try
                {
                    idRap = (int)taHist.SelectMAXIdRaportCalib();
                }
                catch (Exception ex) { ex.ToString(); idRap = 1; }
                taHist.Insert(DateTime.Now, temps, Status, vol, pressNullADC, pressRefADC, pressRef, idRap, NumSerie);
            }
            catch (Exception ex)
            {
                ex.ToString(); //MessageBox.Show(ex.ToString());
            }
        }

        /*****************************************************/
        /* Aucun tagID connu + pas de graisseur séléctionner */
        /*****************************************************/
        private void WorkPackage12(byte[] paquet)
        {
            try
            {
                MINTDataSetTableAdapters.LUBRICATORTableAdapter taLubricator = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
                MINTDataSet.LUBRICATORDataTable dtLubricator = new MINTDataSet.LUBRICATORDataTable();
                //MessageBox.Show("Paquet 12");
                byte[] TtDebut = new byte[4];
                byte[] TtFin = new byte[4];
                byte[] Trfid = new byte[4];
                byte[] Qty = new byte[4];
                byte[] Press = new byte[3];
                byte[] RFIDUser = new byte[4];

                TtDebut[0] = paquet[1];
                TtDebut[1] = paquet[2];
                TtDebut[2] = paquet[3];
                TtDebut[3] = paquet[4];

                TtFin[0] = paquet[5];
                TtFin[1] = paquet[6];
                TtFin[2] = paquet[7];
                TtFin[3] = paquet[8];

                int temps = Convert4ByteToInt(TtFin) - Convert4ByteToInt(TtDebut);

                Trfid[0]=paquet[9];
                Trfid[1]=paquet[10];
                Trfid[2]=paquet[11];
                Trfid[3] = paquet[12];

                int rfid = Convert4ByteToInt(Trfid);

                Qty[0] = paquet[13];
                Qty[1] = paquet[14];
                Qty[2] = paquet[15];
                Qty[3] = paquet[16];

                float test = (float)Convert4ByteToInt(Qty);
                float QtyInj = test / 1000;
                Press[0] = paquet[17];
                Press[1] = paquet[18];
                Press[2] = paquet[19];
                float test2 = (float)Convert3ByteToInt(Press);
                float QtyPress = test2 / 1000;

                RFIDUser[0] = paquet[20];
                RFIDUser[1] = paquet[21];
                RFIDUser[2] = paquet[22];
                RFIDUser[3] = paquet[23];

                int rfidUser = Convert4ByteToInt(RFIDUser);
                taLubricator.SelectByRFID(dtLubricator, rfidUser.ToString());
                //float QtyPress = 0;
                string[] row =null;

                if (rfid.Equals(0))
                {
                    if (QtyInj >= QtyMin)
                    {
                        row = new string[] { RM.GetString("INCONNU"), RM.GetString("INCONNU"), RM.GetString("INCONNU"), "GRAISSAGE DANS LE VIDE/ABSENCE DE TAG", "0", QtyInj.ToString(), QtyInj.ToString(), "0", "0", "0", "0", QtyPress.ToString(), "0", "0", temps.ToString(), "", "", "1", "0", dtLubricator[0].LubricatorName };
                        bool found = false;
                        
                        foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
                        {
                            if (dr.Cells[dr.Cells["ColIdAnomalie"].ColumnIndex].Value.ToString().Equals(rfid.ToString()))
                            {
                                dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row[14].ToString());
                                dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[5].ToString());
                                dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[6].ToString());
                                if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value) < Convert.ToDecimal(row[11].ToString()))
                                    dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(row[11].ToString());
                                dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()) + 1;
                                found = true;
                            }
                        }
                        if (found.Equals(false))
                        {
                            dataGridViewAnomalies.Rows.Add(row);
                        }
                    }
                }
                else
                {
                    row = new string[] { "", "", "", "TAG RFID INCONNU DANS LE SITE", rfid.ToString(), QtyInj.ToString(), QtyInj.ToString(), "0", "0", "0", "0", QtyPress.ToString(), "0", "0", temps.ToString(), "", "", "1", "0", dtLubricator[0].LubricatorName };
                       
                    bool found = false;                    
                        
                    foreach (DataGridViewRow dr in dataGridViewAnomalies.Rows)
                    {
                        if (dr.Cells[dr.Cells["ColIdAnomalie"].ColumnIndex].Value.ToString().Equals(rfid.ToString()))
                        {
                            dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToInt32(row[14].ToString());
                            dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyTotAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[5].ToString());
                            dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value = Convert.ToDecimal(dr.Cells[dr.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) + Convert.ToDecimal(row[6].ToString());
                            if (Convert.ToDecimal(dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value )< Convert.ToDecimal(row[11].ToString()))
                                dr.Cells[dr.Cells["ColPressAnomalie"].ColumnIndex].Value = Convert.ToDecimal(row[11].ToString());
                            dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()) + 1;
                            found = true;
                        }
                    }
                    if (found.Equals(false)) 
                    {
                        dataGridViewAnomalies.Rows.Add(row);  
                    }                    
                                      
                }
                //ListTadIDReconnuNGr.Items.Add(sec.ToString() + " sec-" + QtyInj.ToString() + " cm³-" + QtyPress.ToString() + " bar");
            }
            catch (Exception ex)
            {
                ex.ToString();//MessageBox.Show(ex.ToString()); 
            }
        }

        /*****************************************************/
        /* Ajout d'un tag                                    */
        /*****************************************************/
        private void WorkPackage20(byte[] paquet)
        {
            try
            {
                MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
                MINTDataSet.TRANSPONDERSDataTable dtTrans = new MINTDataSet.TRANSPONDERSDataTable();
                MINTDataSetTableAdapters.LUBRICATORTableAdapter taLubricator = new Project_Mint.MINTDataSetTableAdapters.LUBRICATORTableAdapter();
                MINTDataSet.LUBRICATORDataTable dtLubricator = new MINTDataSet.LUBRICATORDataTable();
                //MessageBox.Show("Paquet 20");
                byte[] TtDebut = new byte[4];
                byte CodeError=new byte();
                byte[] Rfid = new byte[4];
                byte[] RFIDUser = new byte[4];

                TtDebut[0] = paquet[1];
                TtDebut[1] = paquet[2];
                TtDebut[2] = paquet[3];
                TtDebut[3] = paquet[4];
                int sec = Convert4ByteToInt(TtDebut);

                Rfid[0] = paquet[5];
                Rfid[1] = paquet[6];
                Rfid[2] = paquet[7];
                Rfid[3] = paquet[8];
                int rfid = Convert4ByteToInt(Rfid);

                CodeError=paquet[9];

                RFIDUser[0] = paquet[10];
                RFIDUser[1] = paquet[11];
                RFIDUser[2] = paquet[12];
                RFIDUser[3] = paquet[13];

                int rfidUser = Convert4ByteToInt(RFIDUser);
                taLubricator.SelectByRFID(dtLubricator, rfidUser.ToString());
                string[] row = new string[] { "", "", "", rfid.ToString(), sec.ToString(), "1", CodeError.ToString(), dtLubricator[0].LubricatorName };
                bool found = false;
                foreach (DataGridViewRow dr in dataGridViewAddTag.Rows)
                {
                    if (dr.Cells[dr.Cells["ColRFID"].ColumnIndex].Value.ToString().Equals(rfid.ToString()) && !CodeError.Equals(0x00))
                    {
                        dr.Cells[dr.Cells["ColNbrConnectAddTag"].ColumnIndex].Value = Convert.ToInt32(dr.Cells[dr.Cells["ColNbrConnectAddTag"].ColumnIndex].Value.ToString()) + 1;
                        found = true;
                    }
                }
                if (found.Equals(false))
                {
                    dataGridViewAddTag.Rows.Add(row);
                    if (!CodeError.Equals(0x00))
                        dataGridViewAddTag.Rows[dataGridViewAddTag.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Red;

                    //bool trouve = false;
                    //foreach (int val in ListWriteRfid)
                    //{
                    //    if (val.Equals(rfid) && CodeError.Equals(0x00))
                    //    { trouve = true; break; }
                    //}
                    //dataGridViewAddTag.Rows.Add(row);
                    //if (trouve.Equals(false))
                    //    ListWriteRfid.Add(rfid);
                    //else
                    //{
                    //    dataGridViewAddTag.Rows[dataGridViewAddTag.Rows.Count - 1].DefaultCellStyle.BackColor = Color.Red;
                    //    dataGridViewAddTag.Rows[dataGridViewAddTag.Rows.Count - 1].Cells[6].Value = "3";
                    //    //row[6] = "9";
                    //}
                    
                }

                if (CodeError.Equals(0x00))
                {
                    taTrans.UpdateProgRFID(0, rfid.ToString());
                }              

            }
            catch (Exception ex)
            {
                ex.ToString();//MessageBox.Show(ex.ToString()); 
            }
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                taMsg.SelectByMsg(dtMsg, cbbErrCodeAnomalie.Text);
                foreach (DataGridViewRow r in dataGridViewAnomalies.SelectedRows)
                {
                    dataGridViewAnomalies["ColError", r.Index].Value = dtMsg[0].IdError;
                    dataGridViewAnomalies["ColAction", r.Index].Value = txtActionCor.Text;
                }
                MessageBox.Show(RM.GetString("SaveComplete"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ex.ToString();
                //    dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value = "";
                //dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value = "";
            }
        }

        private void dataGridViewAnomalies_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                if (dataGridViewAnomalies["ColError", dataGridViewAnomalies.SelectedRows[0].Index].Value.Equals(""))
                {
                    cbbErrCodeAnomalie.SelectedIndex = 0; txtActionCor.Text = "";
                }
                else
                {
                    taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewAnomalies["ColError", dataGridViewAnomalies.SelectedRows[0].Index].Value));
                    cbbErrCodeAnomalie.Text = dtMsg[0].ErrorMsg.ToString();
                    txtActionCor.Text = dataGridViewAnomalies["ColAction", dataGridViewAnomalies.SelectedRows[0].Index].Value.ToString();
                }
            }
            catch (Exception ex) { ex.ToString(); cbbErrCodeAnomalie.SelectedIndex = 0; txtActionCor.Text = ""; }
        }

        private void PaintCheckError()
        {
            //try
            //{
            //    foreach (DataGridViewRow row in dataGridViewAnomalies.Rows)
            //    {
            //        if (row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString().Equals(""))
            //            row.DefaultCellStyle.BackColor = Color.Yellow;
            //        else
            //            row.DefaultCellStyle.BackColor = Color.White;
            //    }
            //}
            //catch (Exception ex) { }
        }

        private void PaintCheckErrorAddTag()
        {
            try
            {
                //foreach (DataGridViewRow row in dataGridViewAddTag.Rows)
                //{
                //    if (Convert.ToInt32(row.Cells[row.Cells["ColNbrConnectAddTag"].ColumnIndex].Value.ToString()) > 1)
                //        row.DefaultCellStyle.BackColor = Color.Red;
                //    else
                //        row.DefaultCellStyle.BackColor = Color.White;
                //}
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex.Equals(1))
            {
                //groupBoxRemarques.Visible = false;
                PaintCheckError();
            }
            else
            {
                /*
                buttonValidComment.Visible = false;
                textBoxComment.Visible = false;
                labelComment.Visible = false;
                 * */
                if (tabControl1.SelectedIndex.Equals(2))
                {
                    PaintCheckErrorAddTag();
                }
            }
        }

        private bool SaveHistoryInDB()
        {
            MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter taHistSendData = new Project_Mint.MINTDataSetTableAdapters.HISTORY_SEND_DATATableAdapter();
            MINTDataSet.HISTORY_SEND_DATADataTable dtHistSendData=new MINTDataSet.HISTORY_SEND_DATADataTable();
            MINTDataSetTableAdapters.HISTORYTableAdapter taHist = new Project_Mint.MINTDataSetTableAdapters.HISTORYTableAdapter();
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taTrans=new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtTrans=new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter taHistReport = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORTTableAdapter();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMach=new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMach=new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComp=new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComp=new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter taHistLub = new Project_Mint.MINTDataSetTableAdapters.HISTORY_LUBRICATORTableAdapter();
            MINTDataSet.HISTORY_LUBRICATORDataTable dtHistLub = new MINTDataSet.HISTORY_LUBRICATORDataTable();
            MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter taReportComment = new Project_Mint.MINTDataSetTableAdapters.HISTORY_REPORT_COMMENTTableAdapter();
            MINTDataSet.HISTORY_REPORT_COMMENTDataTable dtReportComment = new MINTDataSet.HISTORY_REPORT_COMMENTDataTable();

            try
            {
                if (NomGraisseur.Equals(null))
                    NomGraisseur = "INCONNU";
            }
            catch (Exception ex) { ex.ToString(); NomGraisseur = "INCONNU"; }
            bool found = false;
            int idReport = 0;
            bool inserted = false;
            try
                {
                    idReport = (int)taHist.SelectMAXIdReport() + 1;
                }
            catch (Exception ex) { ex.ToString(); idReport = 0; }
                try
                {
                    try{
                //Save anomalies ;type=1
                foreach (DataGridViewRow row in dataGridViewAnomalies.Rows)
                {
                    found = true;
                    //taTrans.SelectByIDNipple(dtTrans,Convert.ToInt32(row.Cells[row.Cells["ColIdAnomalie"].ColumnIndex].Value.ToString()));
                    //if(dtTrans.Count.Equals(0))
                    if (row.Cells[row.Cells["ColMachineAnomalie"].ColumnIndex].Value.ToString().Equals("INCONNU"))
                    {
                        taHist.Insert("0", DateTime.Now, 1, Convert.ToDouble(row.Cells[row.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColPressAnomalie"].ColumnIndex].Value.ToString()), 0, 0, Convert.ToInt32(row.Cells[row.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString()), Convert.ToInt32(row.Cells[row.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString().Equals("") ? -1 : Convert.ToInt32(row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColAction"].ColumnIndex].Value.ToString(), DateTime.Now, "", 0, 0, idReport, Convert.ToInt32(row.Cells[row.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()), 0, 0, row.Cells[row.Cells["ColRemarque"].ColumnIndex].Value.ToString(), NomGraisseur, 0, "", Convert.ToDouble(row.Cells[row.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColUserAnom"].ColumnIndex].Value.ToString(), 0,NumSerie.ToString(), "");
                        inserted = true;
                    }
                    else
                    {
                        taTrans.SelectByIDNipple(dtTrans,Convert.ToInt32(row.Cells[row.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString()));
                        //taTrans.SelectByRFIDTypeAll(dtTrans, row.Cells[row.Cells["ColIdAnomalie"].ColumnIndex].Value.ToString());
                        taComp.FillBy(dtComp, dtTrans[0].ComponentID);
                        if (dtTrans.Count.Equals(0))
                        {
                            taHist.Insert("0", DateTime.Now, 1, Convert.ToDouble(row.Cells[row.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColPressAnomalie"].ColumnIndex].Value.ToString()), 0, 0, Convert.ToInt32(row.Cells[row.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString()), Convert.ToInt32(row.Cells[row.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString().Equals("") ? -1 : Convert.ToInt32(row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColAction"].ColumnIndex].Value.ToString(), DateTime.Now, "", 0, 0, idReport, Convert.ToInt32(row.Cells[row.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()), 0, 0, row.Cells[row.Cells["ColRemarque"].ColumnIndex].Value.ToString(), NomGraisseur, 0, "", Convert.ToDouble(row.Cells[row.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColUserAnom"].ColumnIndex].Value.ToString(), 0, NumSerie.ToString(), "");
                            inserted = true;
                        }
                        else
                        {
                            taHist.Insert(dtTrans[0].RFID, DateTime.Now, 1, Convert.ToDouble(row.Cells[row.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColPressAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(dtTrans[0].GreaseQuantity), Convert.ToDouble(dtTrans[0].RefPressure), Convert.ToInt32(row.Cells[row.Cells["ColIdAnomalieBloc"].ColumnIndex].Value.ToString()), Convert.ToInt32(row.Cells[row.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString().Equals("") ? -1 : Convert.ToInt32(row.Cells[row.Cells["ColError"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColAction"].ColumnIndex].Value.ToString(), DateTime.Now, dtTrans[0].MachineStatus.ToString(), dtTrans[0].ComponentID, dtTrans[0].LubricantsID, idReport, Convert.ToInt32(row.Cells[row.Cells["ColNbrConnectAnomalie"].ColumnIndex].Value.ToString()), dtTrans[0].GreaseTolerance, dtTrans[0].PressureTolerance, row.Cells[row.Cells["ColRemarque"].ColumnIndex].Value.ToString(), NomGraisseur, GetFrequence(dtTrans[0].Interval, dtTrans[0].IntervalUnit.ToString()), "", Convert.ToDouble(row.Cells[row.Cells["ColQtyFuiteAnomalie"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColQtyBouchAnomalie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColUserAnom"].ColumnIndex].Value.ToString(), dtComp[0].MachineryID, NumSerie.ToString(),"");
                            inserted = true;
                        }
                        if (Convert.ToDouble(row.Cells[row.Cells["ColQtyAnomalie"].ColumnIndex].Value.ToString()) > 0)
                        {
                            DateTime d = new DateTime();
                            try
                            {
                                d = Convert.ToDateTime(LSynchrodate.Text).AddSeconds(Convert.ToInt32(row.Cells[row.Cells["ColDureeAnomalie"].ColumnIndex].Value.ToString()));
                            }
                            catch (Exception ex) { ex.ToString(); d = DateTime.Now; }
                            taTrans.UpdateLastDateFromID(DateTime.Now.Date.ToString(), dtTrans[0].TransponderID);
                        }
                    }
                }
                    }catch(Exception ex){MessageBox.Show("Anomalie: " + ex.ToString());}

                try
                {
                    //Save add Tags ;type=2
                    foreach (DataGridViewRow row in dataGridViewAddTag.Rows)
                    {
                        found = true;
                        taTrans.SelectByRFIDTypeAll(dtTrans, row.Cells[row.Cells["ColRFID"].ColumnIndex].Value.ToString());
                        taComp.FillBy(dtComp,dtTrans[0].ComponentID);
                        taHist.Insert(dtTrans[0].RFID, DateTime.Now, 2, 0, 0, 0, 0, dtTrans[0].TransponderID, 0, Convert.ToInt32(row.Cells[row.Cells["ColErrorCode"].ColumnIndex].Value.ToString()), "", DateTime.Now, "", dtTrans[0].ComponentID, dtTrans[0].LubricantsID, idReport, Convert.ToInt32(row.Cells[row.Cells["ColNbrConnectAddTag"].ColumnIndex].Value.ToString()), dtTrans[0].GreaseTolerance, dtTrans[0].PressureTolerance, "", NomGraisseur, GetFrequence(dtTrans[0].Interval, dtTrans[0].IntervalUnit.ToString()), "", 0, 0, row.Cells[row.Cells["ColUserAddTag"].ColumnIndex].Value.ToString(), dtComp[0].MachineryID, NumSerie.ToString(), "");
                    }
                }catch(Exception ex){MessageBox.Show("AddTag: " + ex.ToString());}

                try
                {
                    //Save RFID Reconnu ;type=0
                    //if (inserted == false)
                    {
                        foreach (DataGridViewRow row in dataGridViewTagReconnu.Rows)
                        {
                            found = true;
                            taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(row.Cells[row.Cells["ColTagID"].ColumnIndex].Value.ToString()));
                            taComp.FillBy(dtComp, dtTrans[0].ComponentID);
                            string ColumnComment = (row.Cells[row.Cells["ColumnComment"].ColumnIndex].Value==null) ? "" : row.Cells[row.Cells["ColumnComment"].ColumnIndex].Value.ToString();
                            taHist.Insert(dtTrans[0].RFID, DateTime.Now, 0, Convert.ToDouble(row.Cells[row.Cells["ColQty"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColPress"].ColumnIndex].Value.ToString()), Convert.ToDouble(dtTrans[0].GreaseQuantity), Convert.ToDouble(dtTrans[0].RefPressure), Convert.ToInt32(row.Cells[row.Cells["ColTagID"].ColumnIndex].Value.ToString()), Convert.ToInt32(row.Cells[row.Cells["ColTime"].ColumnIndex].Value.ToString()), -1, "None", DateTime.Now, dtTrans[0].MachineStatus.ToString(), Convert.ToInt32(dtTrans[0].ComponentID), Convert.ToInt32(dtTrans[0].LubricantsID), idReport, Convert.ToInt32(row.Cells[row.Cells["ColNbrConnect"].ColumnIndex].Value.ToString()), Convert.ToInt32(dtTrans[0].GreaseTolerance), Convert.ToInt32(dtTrans[0].PressureTolerance), "", NomGraisseur.ToString(), GetFrequence(dtTrans[0].Interval, dtTrans[0].IntervalUnit.ToString()), GetAnomalie(Convert.ToInt32(row.Cells[row.Cells["ColIndex"].ColumnIndex].Value.ToString())), Convert.ToDouble(row.Cells[row.Cells["ColQtyFuite"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["ColQtyBouch"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColUserEff"].ColumnIndex].Value.ToString(), Convert.ToInt32(dtComp[0].MachineryID), NumSerie.ToString(), ColumnComment);
                            if (Convert.ToDouble(row.Cells[row.Cells["ColQty"].ColumnIndex].Value.ToString()) > 0)
                            {
                                DateTime d = new DateTime();
                                try
                                {
                                    d = Convert.ToDateTime(LSynchrodate.Text).AddSeconds(Convert.ToInt32(row.Cells[row.Cells["ColTime"].ColumnIndex].Value.ToString()));
                                }
                                catch (Exception ex) { ex.ToString(); d = DateTime.Now; }
                                taTrans.UpdateLastDateFromID(DateTime.Now.Date.ToString(), dtTrans[0].TransponderID);
                            }
                        }
                    }
                }
                catch (Exception ex) { ex.ToString(); MessageBox.Show("Reconnu: " + ex.ToString()); }

                try
                {
                    //Save tag oublié ;type=3
                    foreach (DataGridViewRow row in dataGridViewOublier.Rows)
                    {
                        found = true;
                        taTrans.SelectByIDNipple(dtTrans, Convert.ToInt32(row.Cells[row.Cells["ColTagIdOublie"].ColumnIndex].Value.ToString()));
                        taComp.FillBy(dtComp, dtTrans[0].ComponentID);
                        taHist.Insert(dtTrans[0].RFID, DateTime.Now, 3, Convert.ToDouble(row.Cells[row.Cells["dataGridViewTextBoxColumn3"].ColumnIndex].Value.ToString()), Convert.ToDouble(row.Cells[row.Cells["dataGridViewTextBoxColumn4"].ColumnIndex].Value.ToString()), Convert.ToDouble(dtTrans[0].GreaseQuantity), Convert.ToDouble(dtTrans[0].RefPressure), Convert.ToInt32(row.Cells[row.Cells["ColTagIdOublie"].ColumnIndex].Value.ToString()), Convert.ToInt32(row.Cells[row.Cells["dataGridViewTextBoxColumn2"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColErrOublie"].ColumnIndex].Value.ToString().Equals("") ? -1 : Convert.ToInt32(row.Cells[row.Cells["ColErrOublie"].ColumnIndex].Value.ToString()), row.Cells[row.Cells["ColErrMsg"].ColumnIndex].Value.ToString(), DateTime.Now, dtTrans[0].MachineStatus.ToString(), dtTrans[0].ComponentID, dtTrans[0].LubricantsID, idReport, Convert.ToInt32(row.Cells[row.Cells["dataGridViewTextBoxColumn5"].ColumnIndex].Value.ToString()), dtTrans[0].GreaseTolerance, Convert.ToDouble(dtTrans[0].PressureTolerance), "", NomGraisseur, GetFrequence(dtTrans[0].Interval, dtTrans[0].IntervalUnit.ToString()), "", 0, 0, "", dtComp[0].MachineryID, NumSerie.ToString(), "");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Oublie: " + ex.ToString()); }
                //Save Graisseur

                try
                {
                    foreach (DataGridViewRow row in dataGridViewGraisseurs.Rows)
                    {
                        found = true;
                        taHistLub.Insert(row.Cells[row.Cells["ColRFIDUser"].ColumnIndex].Value.ToString(), row.Cells[row.Cells["ColNameUser"].ColumnIndex].Value.ToString(), row.Cells[row.Cells["ColChangeUser"].ColumnIndex].Value.ToString(), idReport);

                    }
                }
                catch (Exception ex) { MessageBox.Show("NomGraisseur: " + ex.ToString()); }

                //Save comment report
                try
                {
                    taReportComment.InsertQuery(idReport, TxtRemarques.Text);
                }
                catch (Exception ex) { ex.ToString(); }

                //Effacer l historique dans send data
                if (found.Equals(true))
                {
                    taHistSendData.SelectByNumSerie(dtHistSendData, NumSerie);
                    taHistReport.Insert(DateTime.Now, idReport, dtHistSendData.Count, dtHistSendData[0].NomPlanification.ToString().TrimStart(), msgComment);
                    taHistSendData.DeleteFromNumSerie(NumSerie);
                }
                else
                    MessageBox.Show(RM.GetString("NoDataReport"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
                }
                catch (Exception ex) { ex.ToString(); return false; }
            
        }

        private string GetAnomalie(int num)
        {
            string res=string.Empty;

            for (int i = 0; i < listBoxBouchon.Items.Count; i++)
            {
                //string[] split=listBoxAnomalie.Items[i].ToString().Split('-');
                if (num.Equals(Convert.ToInt32(listBoxBouchon.Items[i].ToString())))
                {
                    res = "BOUCHON";                    
                }                
            }
            for (int i = 0; i < listBoxFuite.Items.Count; i++)
            {
                //string[] split=listBoxAnomalie.Items[i].ToString().Split('-');
                if (num.Equals(Convert.ToInt32(listBoxFuite.Items[i].ToString())))
                {
                    res = "FUITE";
                }
            }
            return res;
        }

        private int GetFrequence(int interval,string intervalUnit)
        {
            float nbrTot = 0;
            int tmp = 0;

            switch (intervalUnit)
            {
               case "Semaine(s)":
                    nbrTot = 7 / interval;
               break;
               case "Jour(s)":
                    nbrTot = interval;
               break;
                case "Mois":
               nbrTot = 30 / interval;
               break;
                case "Année(s)":
               nbrTot = 365 / interval;
               break;
                default: break;
            }

            tmp = Convert.ToInt32(nbrTot);
            if ((nbrTot - tmp) >= 0.5)
                tmp += 1;

            return tmp;
        }

        private void dataGridViewAddTag_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                string code = dataGridViewAddTag["ColErrorCode", dataGridViewAddTag.SelectedRows[0].Index].Value.ToString();
                if (!code.Equals("0"))
                {
                    if (code.Equals("1"))
                        txtError.Text = RM.GetString("ErrorWrite");
                    else
                        txtError.Text = RM.GetString("ErrorWrite");
                }
                else
                    txtError.Text = "OK";
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void RefreshGridTransponderEffectue()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
            {
                taNipple.SelectByIDNipple(dtNipple, Convert.ToInt32(dataGridViewTagReconnu["ColTagID", i].Value.ToString()));
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewTagReconnu["ColCompName", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewTagReconnu["ColMachineName", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewTagReconnu["ColNipple", i].Value = dtNipple[0].TransponderName.ToString();
                    dataGridViewTagReconnu["ColTolGraisse", i].Value = dtNipple[0].GreaseTolerance.ToString();
                    dataGridViewTagReconnu["ColTolPression", i].Value = dtNipple[0].PressureTolerance.ToString();
                }
            }
        }

        private void RefreshGridTransponderOublie()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewOublier.Rows.Count; i++)
            {
                taNipple.SelectByIDNipple(dtNipple, Convert.ToInt32(dataGridViewOublier["ColTagIdOublie", i].Value.ToString()));
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewOublier["ColCompNameOublie", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewOublier["ColMachineNameOublie", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewOublier["ColNippleOublie", i].Value = dtNipple[0].TransponderName.ToString();
                    dataGridViewOublier["ColTolGraisseOublie", i].Value = dtNipple[0].GreaseTolerance.ToString();
                    dataGridViewOublier["ColTolPressOublie", i].Value = dtNipple[0].PressureTolerance.ToString();
                    dataGridViewOublier["ColQtyNomOublie", i].Value = dtNipple[0].GreaseQuantity.ToString();
                    dataGridViewOublier["ColPressNomOublie", i].Value = dtNipple[0].RefPressure.ToString();
                }
            }
        }

        private void RefreshGridTransponderAnomalie()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewAnomalies.Rows.Count; i++)
            {
                if (dataGridViewAnomalies["ColIdAnomalieBloc", i].Value.ToString().Equals("0"))
                {
                    dataGridViewAnomalies["ColCompAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColNippleAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColMachineAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColTolGraisseAnomalie", i].Value = "0";
                    dataGridViewAnomalies["ColTolPressAnomalie", i].Value = "0";
                    //taNipple.SelectByRFIDTypeAll(dtNipple, dataGridViewAnomalies["ColIdAnomalie", i].Value.ToString());
                }
                else
                    taNipple.SelectByIDNipple(dtNipple, Convert.ToInt32(dataGridViewAnomalies["ColIdAnomalieBloc", i].Value.ToString()));
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewAnomalies["ColCompAnomalie", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewAnomalies["ColMachineAnomalie", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewAnomalies["ColNippleAnomalie", i].Value = dtNipple[0].TransponderName.ToString();
                    dataGridViewAnomalies["ColTolGraisseAnomalie", i].Value = dtNipple[0].GreaseTolerance.ToString();
                    dataGridViewAnomalies["ColTolPressAnomalie", i].Value = dtNipple[0].PressureTolerance.ToString();
                }
                else
                {
                    dataGridViewAnomalies["ColCompAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColNippleAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColMachineAnomalie", i].Value = "INCONNU";
                    dataGridViewAnomalies["ColTolGraisseAnomalie", i].Value = "0";
                    dataGridViewAnomalies["ColTolPressAnomalie", i].Value = "0";
                }
            }
        }

        private void RefreshGridTransponderAjoutTag()
        {
            MINTDataSetTableAdapters.TRANSPONDERSTableAdapter taNipple = new Project_Mint.MINTDataSetTableAdapters.TRANSPONDERSTableAdapter();
            MINTDataSet.TRANSPONDERSDataTable dtNipple = new MINTDataSet.TRANSPONDERSDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent = new MINTDataSet.COMPONENTSDataTable();
            MINTDataSetTableAdapters.MACHINERYTableAdapter taMachine = new Project_Mint.MINTDataSetTableAdapters.MACHINERYTableAdapter();
            MINTDataSet.MACHINERYDataTable dtMachine = new MINTDataSet.MACHINERYDataTable();
            MINTDataSetTableAdapters.COMPONENTSTableAdapter taComponent2 = new Project_Mint.MINTDataSetTableAdapters.COMPONENTSTableAdapter();
            MINTDataSet.COMPONENTSDataTable dtComponent2 = new MINTDataSet.COMPONENTSDataTable();
            string Nom = string.Empty, tmp2 = string.Empty, niveau = string.Empty;

            taComponent.Fill(dtComponent);
            for (int i = 0; i < dataGridViewAddTag.Rows.Count; i++)
            {
                taNipple.SelectByRFIDTypeAll(dtNipple, dataGridViewAddTag["ColRFID", i].Value.ToString());
                if (dtNipple.Count > 0)
                {
                    //Recherche composants
                    string tmp = dtNipple[0].ComponentID.ToString();
                    foreach (DataRow dr in dtComponent)
                    {
                        if (dr["ComponentID"].ToString().Equals(tmp.ToString()))
                        {
                            Nom = dr["ComponentName"].ToString();
                        }
                    }
                    dataGridViewAddTag["ColCompAjout", i].Value = Nom.ToString();

                    //Recherche Nom machine
                    tmp = dtNipple[0].ComponentID.ToString();
                    taComponent2.FillBy1(dtComponent2, Convert.ToInt32(tmp.ToString()));
                    foreach (DataRow dr in dtComponent2)
                    {
                        tmp2 = dr["MachineryID"].ToString();
                    }
                    taMachine.FillBy2(dtMachine, Convert.ToInt32(tmp2.ToString()));
                    foreach (DataRow dr in dtMachine)
                    {
                        dataGridViewAddTag["ColMachineAjout", i].Value = dr["MachineName"].ToString();
                    }

                    dataGridViewAddTag["ColNippleAjout", i].Value = dtNipple[0].TransponderName.ToString();
                }
            }
        }

        private void RefreshAllGrid()
        {
            RefreshGridTransponderEffectue();
            RefreshGridTransponderOublie();
            RefreshGridTransponderAnomalie();
            RefreshGridTransponderAjoutTag();            
        }

        private void listBoxAnomalie_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                //string[] split = listBoxAnomalie.SelectedItem.ToString().Split('-');
                //for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                //{
                //    dataGridViewTagReconnu.Rows[i].Selected = false;   
                //}
                //dataGridViewTagReconnu.Rows[Convert.ToInt32(split[0].ToString())-1].Selected = true;
                if (listBoxAnomalie.SelectedItem.ToString().Contains("BOUCHON"))
                {
                    for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[i].Selected = false;
                    }
                    for (int i = 0; i < listBoxBouchon.Items.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[Convert.ToInt32(listBoxBouchon.Items[i].ToString()) - 1].Selected = true;
                    }
                }
                else if (listBoxAnomalie.SelectedItem.ToString().Contains("FUITE"))
                {
                    for (int i = 0; i < dataGridViewTagReconnu.Rows.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[i].Selected = false;
                    }
                    for (int i = 0; i < listBoxFuite.Items.Count; i++)
                    {
                        dataGridViewTagReconnu.Rows[Convert.ToInt32(listBoxFuite.Items[i].ToString()) - 1].Selected = true;
                    }
                }
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show("Veuillez selectionner un element dans la liste", "Information"); }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                taMsg.SelectByMsg(dtMsg, cbbErrCodeOublie.Text);

                foreach (DataGridViewRow r in dataGridViewOublier.SelectedRows)
                {
                    dataGridViewOublier["ColErrOublie", r.Index].Value = dtMsg[0].IdError;
                    dataGridViewOublier["ColErrMsg", r.Index].Value = txtAction2.Text;
                }
                
                MessageBox.Show(RM.GetString("SaveComplete"), RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (Exception ex) {
                ex.ToString(); 
            //    dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value = "";
            //dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value = "";
            }
        }

        private void dataGridViewOublier_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                MINTDataSetTableAdapters.ERROR_MSGTableAdapter taMsg = new Project_Mint.MINTDataSetTableAdapters.ERROR_MSGTableAdapter();
                MINTDataSet.ERROR_MSGDataTable dtMsg = new MINTDataSet.ERROR_MSGDataTable();
                if (dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value.Equals(""))
                {
                    cbbErrCodeOublie.SelectedIndex = 0; txtAction2.Text = "";
                }
                else
                {
                    taMsg.SelectByID(dtMsg, Convert.ToInt32(dataGridViewOublier["ColErrOublie", dataGridViewOublier.SelectedRows[0].Index].Value));
                    cbbErrCodeOublie.Text = dtMsg[0].ErrorMsg.ToString();
                    txtAction2.Text = dataGridViewOublier["ColErrMsg", dataGridViewOublier.SelectedRows[0].Index].Value.ToString();
                }
            }
            catch (Exception ex) { ex.ToString();  cbbErrCodeOublie.SelectedIndex = 0; txtAction2.Text = ""; }
        }

        private void findWidthForDropDown(ComboBox comboBox)
        {
            bool isDatabound = comboBox.DataSource != null && comboBox.DisplayMember != null && comboBox.DisplayMember != "";
            int widestWidth = comboBox.DropDownWidth;
            string valueToMeasure;
            int currentWidth;

            using (Graphics g = comboBox.CreateGraphics())
            {
                for (int i = 0; i < comboBox.Items.Count; i++)
                {
                    if (isDatabound)
                        valueToMeasure = (string)((DataRowView)comboBox.Items[i])[comboBox.DisplayMember];
                    else
                        valueToMeasure = (string)comboBox.Items[i];

                    currentWidth = (int)g.MeasureString(valueToMeasure, comboBox.Font).Width;
                    if (currentWidth > widestWidth) { widestWidth = currentWidth; }
                }
            }

            comboBox.DropDownWidth = widestWidth+50;
        }

        private void dataGridViewTagReconnu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void buttonValidComment_Click(object sender, EventArgs e)
        {
            if (dataGridViewTagReconnu.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow dgvr in dataGridViewTagReconnu.SelectedRows)
                {
                    dgvr.Cells[dgvr.Cells["ColumnComment"].ColumnIndex].Value = textBoxComment.Text;                 
                }
            }
        }

        private void dataGridViewTagReconnu_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTagReconnu.SelectedRows.Count > 0)
            {
                string temp = "";
                bool diff = false;

                if (dataGridViewTagReconnu.SelectedRows.Count == 1)
                {
                    if (dataGridViewTagReconnu.SelectedRows[0].Cells["ColumnComment"].Value == null)
                        temp = "";
                    else
                        temp = dataGridViewTagReconnu.SelectedRows[0].Cells["ColumnComment"].Value.ToString();
                }
                else
                    foreach (DataGridViewRow dgvr in dataGridViewTagReconnu.SelectedRows)
                    {
                        if ((temp != "") && (temp != null))
                        {
                            if (temp != dgvr.Cells[dgvr.Cells["ColumnComment"].ColumnIndex].Value.ToString())
                            {
                                diff = true;
                                break;
                            }
                        }
                        if (temp == "")
                        {
                            if (dataGridViewTagReconnu.SelectedRows[0].Cells["ColumnComment"].Value == null)
                                temp = "";
                            else
                                temp = dataGridViewTagReconnu.SelectedRows[0].Cells["ColumnComment"].Value.ToString();
                        }

                    }

                if (diff)
                    textBoxComment.Text = "";
                else
                    textBoxComment.Text = temp;
            }
        }

    }
}
