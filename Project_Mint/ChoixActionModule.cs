using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
using Project_Mint.Data;
using Microsoft.Office.Interop.Excel;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
namespace Project_Mint
{
    public partial class ChoixActionModule : Form
    {
        #region data
        private WinUsbDevice myWinUsbDevice = new WinUsbDevice();
        private Boolean myDeviceDetected = false;
        private const String WINUSB_DEMO_GUID_STRING = "{D7904AE3-1693-435c-932D-0EAF8C5FE251}";
        private DeviceManagement myDeviceManagement = new DeviceManagement();
        private String myDevicePathName;
        internal ChoixActionModule frmMy;
        private IntPtr deviceNotificationHandle;

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        List<byte[]> ListBuffer;

        private delegate void ReadFromDeviceDelegate
            (Byte pipeID,
            UInt32 bufferLength,
            ref Byte[] buffer,
            ref UInt32 lengthTransferred,
            ref Boolean success);

        Users currentUser = null;

        public Users CurrentUser
        {
            get { return currentUser; }
            set { currentUser = value; }
        }

        #endregion

        public void AfficherTexte()
        {
            this.Text = RM.GetString("Text");
            this.LTitle.Text = RM.GetString("LTitle");
            this.LLoadData.Text = RM.GetString("LLoadData");
            this.LTransfertdata.Text = RM.GetString("LTransfertdata");
            //this.LCalib.Text = RM.GetString("LCalib");
            this.LSynchro.Text = RM.GetString("LSynchro");
            this.LDelTag.Text = RM.GetString("LDelTag");
            this.lMiseAJour.Text = RM.GetString("lMiseAJour");
            labelModeManu.Text = RM.GetString("labelModeManu");
        }

        public ChoixActionModule(FenPrincipal _fen, Users u)
        {
            InitializeComponent();
            RM = new System.Resources.ResourceManager("Project_Mint.ChoixActionModule", typeof(ChoixActionModule).Assembly);
            CurrentUser = u;
            Fen = _fen;
            frmMy = this;
            DetectUserRights();
            AfficherTexte();
        }

        private void DetectUserRights()
        {
            MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
            MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

            taRights.FillBy(dtRights, CurrentUser.Groupe);
            foreach (DataRow dr in dtRights)
            {
                if (dr["ModLoadData"].ToString().Equals("False"))
                    bLoadData.Enabled = false;
                if (dr["ModTranfert"].ToString().Equals("False"))
                    bTrans.Enabled = false;
                //if (dr["ModCalib"].ToString().Equals("False"))
                //    bCalibration.Enabled = false;
                if (dr["ModSynch"].ToString().Equals("False"))
                    bSynchro.Enabled = false;
                if (dr["ModDelTag"].ToString().Equals("False"))
                    bDelTag.Enabled = false;
                if (dr["ModBootLoader"].ToString().Equals("False"))
                    bBootloader.Enabled = false;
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

        
        private delegate bool Find();

        public bool ModuleConnected()
        {
            myDeviceDetected = false;
            if ((bool)this.Invoke(new Find(FindMyDevice)).Equals(true))
                return true;
            else
                return false;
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

        private void ChoixActionModule_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("IndexModule");
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Startup();
            if (ModuleConnected().Equals(true))
            {
                Shutdown();
                DataRead d = new DataRead(Fen);
                d.Show();
            }
            else
                MessageBox.Show(RM.GetString("ModuleNotConnected"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Synchro
            ListBuffer = new List<byte[]>();
            Startup();
            if (ModuleConnected().Equals(true))
            {
                bool check = Paquet2();
            }
            else
                MessageBox.Show(RM.GetString("ModuleNotConnected"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ResetModule();
            //Shutdown();
        }

        private void ResetModule()
        {
            bool check = false;
            check = Paquet6(0x01);
        }

        #region paquet 2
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

        private bool Paquet2()
        {
            bool check = false;
            byte[] tmp = null;
            ListBuffer.Clear();
            SendPaquet2();
            Thread.Sleep(500);
            if (ListBuffer.Count > 0)
            {
                tmp = ListBuffer[0];
                if (tmp[0].Equals(0))
                {
                    check = true;
                    MessageBox.Show(RM.GetString("SynchDone"),RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show(RM.GetString("SynchError"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return check;
        }
        #endregion

        private void button5_Click(object sender, EventArgs e)
        {
            //Effacement Tag
            ListBuffer = new List<byte[]>();
            Startup();
            if (ModuleConnected().Equals(true))
            {
                bool check = Paquet6(0xFF);
                MessageBox.Show(RM.GetString("DelTagDone"),RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
                MessageBox.Show(RM.GetString("ModuleNotConnected"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            ResetModule();
            //Shutdown();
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
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet6(b); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet6();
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

        private void ReadPaquet6()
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
                    new AsyncCallback(GetRcvPaquet6),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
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
            bool check = false;
            byte[] tmp = null;
            ListBuffer = new List<byte[]>();
            SendPaquet6(b);
            Thread.Sleep(200);
            if (ListBuffer.Count > 0)
            {
                tmp = ListBuffer[0];
                if (tmp[0].Equals(1))
                    check = true;
            }
            return check;
        }
        #endregion

        private void bTrans_Click(object sender, EventArgs e)
        {

            MINTDataSetTableAdapters.LUBRICATORTableAdapter taLUBRIFICATOR = new MINTDataSetTableAdapters.LUBRICATORTableAdapter();
            MINTDataSet.LUBRICATORDataTable dtLubrificator = new MINTDataSet.LUBRICATORDataTable();
            try
            {
                taLUBRIFICATOR.Fill(dtLubrificator);
                if (dtLubrificator.Count() == 0)
                {
                    MessageBox.Show(RM.GetString("RedirectionLub"));

                    if (FenPrincipal.listFen.Contains("Configuration"))
                    {
                        //MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                        Fen.FenConfig.Focus();
                    }
                    else
                    {
                        Fen.FenConfig = new Configurations(Fen.CurrentUser, Fen);
                        Fen.FenConfig.MdiParent = Fen;
                        Fen.FenConfig.WindowState = FormWindowState.Maximized;
                        Fen.FenConfig.Show();
                        FenPrincipal.listFen.Add("Configuration");
                    }

                    Fen.FenConfig.tabControl1.SelectedIndex = 4;
                    return;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }


            if (FenPrincipal.listFen.Contains("Transfert"))
            {// MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                Fen.FenTransfert.Focus();
            }
            else
            {
                Fen.FenTransfert = new TransfertData(DateTime.MinValue, Fen);
                Fen.FenTransfert.MdiParent = Fen;
                Fen.FenTransfert.WindowState = FormWindowState.Maximized;
                Fen.FenTransfert.Show();
                FenPrincipal.listFen.Add("Transfert");
            }
        }

        private void bCalibration_Click(object sender, EventArgs e)
        {
            Startup();
            if (ModuleConnected().Equals(true))
            {
                Shutdown();
                if (FenPrincipal.listFen.Contains("Calibration"))
                {//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                    Fen.FenCalib.Focus();
                }
                else
                {
                    Fen.FenCalib = new Calibration(0, 0, 0, 0, Fen);
                    Fen.FenCalib.MdiParent = Fen;
                    Fen.FenCalib.WindowState = FormWindowState.Maximized;
                    Fen.FenCalib.Show();
                    FenPrincipal.listFen.Add("Calibration");
                }
            }
            else
                MessageBox.Show(RM.GetString("ModuleNotConnected"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        
        }

        private void bBootloader_Click(object sender, EventArgs e)
        {
                //if (FenPrincipal.listFen.Contains("Bootloader"))
                //{//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
                //    Fen.FenBootLoader.Focus();
                //}
                //else
                //{
                    Fen.FenBootLoader = new Bootloader( Fen);
                    Fen.FenBootLoader.MdiParent = Fen;
                    Fen.FenBootLoader.WindowState = FormWindowState.Maximized;
                    Fen.FenBootLoader.Show();
                    FenPrincipal.listFen.Add("Bootloader");
                //}
        }

        private void bExcelImport_Click(object sender, EventArgs e)
        {
            //openFileDialog1.Title = RM.GetString("OpenFileTitle");
            //openFileDialog1.Filter = "Excel(*.xls)\"|*.xls";
            //openFileDialog1.InitialDirectory = @"C:\";
            //if (openFileDialog1.ShowDialog() == DialogResult.OK)
            //{
            //    DataReadExcel d = new DataReadExcel(Fen, openFileDialog1.FileName.ToString());
            //    d.Show();
            //}
            Fen.FenReportManu = new ReportManuAssociation(Fen);
            Fen.FenReportManu.MdiParent = Fen;
            Fen.FenReportManu.WindowState = FormWindowState.Maximized;
            Fen.FenReportManu.Show();
            FenPrincipal.listFen.Add("ReportManuAssociation");

        }

        

    }
}
