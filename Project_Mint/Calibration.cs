using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Globalization;
using System.IO;
using ApplicTestModule.Data;

namespace Project_Mint
{
    public partial class Calibration : Form
    {

        #region data

        int valCapt;

        public int ValCapt
        {
            get { return valCapt; }
            set { valCapt = value; }
        }

        int valADCNull;

        public int ValADCNull
        {
            get { return valADCNull; }
            set { valADCNull = value; }
        }

        int valADCRef;

        public int ValADCRef
        {
            get { return valADCRef; }
            set { valADCRef = value; }
        }

        int valRef;

        public int ValRef
        {
            get { return valRef; }
            set { valRef = value; }
        }

        string StartAdrZ3;
        string StartAdrZ4;
        string StartAdrZ5;
        string StartAdrZ6;

        Dictionary<int, string> listPtrMachZone3;
        Dictionary<int, string> listPtrCompZone3;
        Dictionary<int, string> listPtrGraisseurZone3;
        Dictionary<int, string> listNippleZone4;
        List<int> ListIdTournee;

        private System.Resources.ResourceManager RM = null;
        // Liste des CultureInfo
        private CultureInfo EnglishCulture = new CultureInfo("en-US");
        private CultureInfo FrenchCulture = new CultureInfo("fr-FR");
        private CultureInfo PortugueseCulture = new CultureInfo("pt-BR");

        private WinUsbDevice myWinUsbDevice = new WinUsbDevice();
        private Boolean myDeviceDetected = false;
        private const String WINUSB_DEMO_GUID_STRING = "{D7904AE3-1693-435c-932D-0EAF8C5FE251}";
        private DeviceManagement myDeviceManagement = new DeviceManagement();
        private String myDevicePathName;
        internal Calibration frmMy;
        private IntPtr deviceNotificationHandle;

        List<byte[]> ListBuffer;
        List<byte[]> ListBufferNew;

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        #endregion

        public void AfficherTexte()
        {
            this.Text = RM.GetString("Text");
            this.lTitle.Text = RM.GetString("lTitle");
            this.bActiveCalib.Text = RM.GetString("bActiveCalib");
            this.bLoadData.Text = RM.GetString("bLoadData");
            this.bSaveData.Text = RM.GetString("bSaveData");
            this.groupBox1.Text = RM.GetString("groupBox1");
            this.LVol.Text = RM.GetString("LVol");
            this.LADCnulle.Text = RM.GetString("LADCnulle");
            this.LADCRef.Text = RM.GetString("LADCRef");
            this.LPressRef.Text = RM.GetString("LPressRef");
            this.LUnitPressRef.Text = RM.GetString("LUnitPressRef");
        }

        private delegate void ReadFromDeviceDelegate
            (Byte pipeID,
            UInt32 bufferLength,
            ref Byte[] buffer,
            ref UInt32 lengthTransferred,
            ref Boolean success);

        public Calibration(int _valCapt,int _valADCNull,int _valADCRef,int _valRef,FenPrincipal _fen)
        {
            Fen = _fen;
            InitializeComponent();
            RM = new System.Resources.ResourceManager("Project_Mint.Calibration", typeof(Calibration).Assembly);
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            taConfig.Fill(dtConfig);
            if(dtConfig.Count>0)
                lUnitVol.Text = dtConfig[0].GreaseUnity.ToString();
            ListBuffer = new List<byte[]>();
            StartAdrZ3=string.Empty;
            StartAdrZ4 = string.Empty;
            StartAdrZ5 = string.Empty;
            StartAdrZ6 = string.Empty;
            AfficherTexte();
            ValADCNull = _valADCNull;
            ValADCRef = _valADCRef;
            ValCapt = _valCapt;
            ValRef = _valRef;
            txtVolum.Text = ValCapt.ToString();
            txtPressNullADC.Text = ValADCNull.ToString();
            txtPressRefADC.Text = ValADCRef.ToString();
            txtPressRef.Text = ValRef.ToString();
        }

        private void Calibration_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Calibration");
        }

        private void bActiveCalib_Click(object sender, EventArgs e)
        {
            bool check = false ;

            frmMy = this;
            Startup();
            FindMyDevice();
            check = Paquet6(0xCA);
            if (check.Equals(true))
                MessageBox.Show("Mode calibration activé", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Erreur activation mode calibration", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
            int val1 = (!txtVolum.Text.Equals("")) ? Convert.ToInt32(txtVolum.Text) : 0;
            int val2 = (!txtPressNullADC.Text.Equals("")) ? Convert.ToInt32(txtPressNullADC.Text) : 0;
            int val3 = (!txtPressRefADC.Text.Equals("")) ? Convert.ToInt32(txtPressRefADC.Text) : 0;
            int val4 = (!txtPressRef.Text.Equals("")) ? Convert.ToInt32(txtPressRef.Text) : 0;
            this.Close();
            Fen.FenCalib = new Calibration(val1, val2, val3, val4, Fen);
            Fen.FenCalib.MdiParent = Fen;
            Fen.FenCalib.WindowState = FormWindowState.Maximized;
            Fen.FenCalib.Show();
            FenPrincipal.listFen.Add("Calibration");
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
                    //ReadPaquet6();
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

        #region paquet 5
        private byte[] Write_Paquet5(int mode, int adrOctet, int nbrOctet)
        {
            byte[] tmp = new byte[3];
            byte[] tab = new byte[8];

            tab[0] = 5;//type
            tab[1] = Convert.ToByte(mode); //1=lecture de log,2=lecture des calib,3=lecture adresse memoire
            tmp = ConvertIntToByteTab3(adrOctet);
            tab[2] = tmp[0];
            tab[3] = tmp[1];
            tab[4] = tmp[2];
            tmp = ConvertIntToByteTab3(nbrOctet);
            tab[5] = tmp[0];
            tab[6] = tmp[1];
            tab[7] = tmp[2];

            return tab;
        }
        private void SendPaquet5()
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet5(2, 0, 0); ;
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
        private bool Paquet5()
        {
            bool check = false;

            ListBuffer.Clear();
            SendPaquet5();
            Thread.Sleep(1000);
            if (ListBuffer.Count > 0)
            {
                check = true;
                WorkData();
            }

            return check;
        }
        #endregion      

        #region paquet 5 Lecture
        private byte[] Write_Paquet5Read(int mode, int adrOctet, int nbrOctet)
        {
            byte[] tmp = new byte[3];
            byte[] tab = new byte[8];

            tab[0] = 5;//type
            tab[1] = Convert.ToByte(mode); //1=lecture de log,2=lecture des calib,3=lecture adresse memoire
            tmp = ConvertIntToByteTab3(adrOctet);
            tab[2] = tmp[0];
            tab[3] = tmp[1];
            tab[4] = tmp[2];
            tmp = ConvertIntToByteTab3(nbrOctet);
            tab[5] = tmp[0];
            tab[6] = tmp[1];
            tab[7] = tmp[2];

            return tab;
        }

        public byte[] ConvertIntToByteTab3(int _str)
        {
            int inVal = _str;
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }

        public byte[] ConvertIntToByteTab2(int _str)
        {
            int inVal = _str;
            byte[] b = new byte[2];
            b[0] = (byte)(inVal >> 8);
            b[1] = (byte)(inVal);

            return b;
        }

        private bool Paquet5Read()
        {
            bool check = false;

            ListBuffer.Clear();
            SendPaquet5Read();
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
        private void SendPaquet5Read()
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet5Read(3, 0, 4096); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet5Read();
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

        private void ReadPaquet5Read()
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
                    new AsyncCallback(GetRcvPaquet5Read),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
        }

        private void GetRcvPaquet5Read(IAsyncResult ar)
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
                ReadPaquet5Read();
            }

            if (i.Equals(nbrPaquet))
            {
                //MessageBox.Show("Data received complete");
                WorkDataRead();
            }
            else
                MessageBox.Show("Error, " + i + " package from " + nbrPaquet + " received", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        private Boolean FindMyDevice()
        {
            Boolean deviceFound;
            String devicePathName = "";
            Boolean lastDevice;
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

                            myDeviceDetected = true;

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
                }

                return myDeviceDetected;

            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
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

        private void bLoadData_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            bool check = false;
            frmMy = this;
            Startup();
            check = Paquet5();
            ResetModule();
            if (check.Equals(true))
                MessageBox.Show(RM.GetString("LoadDataFinish"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(RM.GetString("ErrorLoad"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Cursor = Cursors.Default;
            int val1 =(!txtVolum.Text.Equals("")) ? Convert.ToInt32(txtVolum.Text) : 0;
            int val2 =(!txtPressNullADC.Text.Equals("")) ? Convert.ToInt32(txtPressNullADC.Text) :0;
            int val3 =(!txtPressRefADC.Text.Equals("")) ?  Convert.ToInt32(txtPressRefADC.Text):0;
            int val4 =(!txtPressRef.Text.Equals("")) ? Convert.ToInt32(txtPressRef.Text):0;
            this.Close();
            Fen.FenCalib = new Calibration(val1, val2, val3, val4, Fen);
            Fen.FenCalib.MdiParent = Fen;
            Fen.FenCalib.WindowState = FormWindowState.Maximized;
            Fen.FenCalib.Show();
            FenPrincipal.listFen.Add("Calibration");
        }

        private void WorkData()
        {
            for (int i = 0; i < ListBuffer.Count; i++)
            {
                byte[] paquet = ListBuffer[i];
                switch (paquet[0])
                {
                    case 0xCA:
                        ShowData(paquet);      
                        break;
                    default:
                        MessageBox.Show(RM.GetString("NoCalibData"),RM.GetString("Information"),MessageBoxButtons.OK,MessageBoxIcon.Error);
                        break;
                }
            }
        }

        private void WorkDataRead()
        {
            byte[] data2 = new byte[2];
            byte[] data3 = new byte[3];
            byte[] tmp = new byte[64];
            tmp = ListBuffer[0];

            data2 = ConvertIntToByteTab2(Convert.ToInt32(txtVolum.Text));
            tmp[20] = data2[0];
            tmp[21] = data2[1];

            data2 = ConvertIntToByteTab2(Convert.ToInt32(txtPressNullADC.Text));
            tmp[22] = data2[0];
            tmp[23] = data2[1];

            data2 = ConvertIntToByteTab2(Convert.ToInt32(txtPressRefADC.Text));
            tmp[24] = data2[0];
            tmp[25] = data2[1];

            data3 = ConvertIntToByteTab3(Convert.ToInt32(txtPressRef.Text));
            tmp[26] = data3[0];
            tmp[27] = data3[1];
            tmp[28] = data3[2];

            //ListBuffer[0]=tmp;
            ListBufferNew = new List<byte[]>();

            int i = 0;
            foreach (byte[] tab in ListBuffer)
            {
                if (i.Equals(0))
                    ListBufferNew.Add(tmp);
                else
                    ListBufferNew.Add(tab);
                i += 1;
            }

            List<byte> listByte = new List<byte>();

            foreach (byte[] tab in ListBufferNew)
            {
                foreach (byte b in tab)
                {
                    listByte.Add(b);
                }
            }
            bool check = false;

            //Effacer la zone 1
            check = Paquet4(1);

            //Envoyer zone 1           
            ListBuffer.Clear();
            check = Paquet3(1, ListBufferNew.Count);
            Thread.Sleep(200);
            check = zone(listByte.ToArray(), 1);
        }

        private void ResetModule()
        {
            bool check = false;
            check = Paquet6(0x01);
        }

        #region zone 
        private bool Paquet3(int zone, int nbr)
        {
            SendPaquet3(zone, nbr);
            Thread.Sleep(200);

            return true;
        }
        private void SendPaquet3(int zone, int nbrPaquet)
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();


                databuffer = Write_Paquet3(zone, nbrPaquet); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet3();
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

        private byte[] Write_Paquet3(int zone_memory, int nbr_paquet)
        {
            byte[] tab = new byte[5];

            tab[0] = 3;//type
            tab[1] = Convert.ToByte(zone_memory);


            byte[] bytes = new byte[3];

            for (int i = 0; i < 3; i++)
            {
                bytes[i] = (byte)nbr_paquet; // Cast
                nbr_paquet = nbr_paquet >> 8; // Decalage a droite ou a gauche
            }

            tab[2] = bytes[2];
            tab[3] = bytes[1];
            tab[4] = bytes[0];

            return tab;
        }

        private void ReadPaquet3()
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
                    new AsyncCallback(GetRcvPaquet3),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void GetRcvPaquet3(IAsyncResult ar)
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

        private bool zone(byte[] tab, int zone)
        {
            bool check = false;
            byte[] tmp = null;
            ListBuffer = new List<byte[]>();
            SendZone(tab);
            Thread.Sleep(200);
            if (ListBuffer.Count > 0)
            {
                tmp = ListBuffer[0];
                if (tmp[0].Equals(3))
                    check = true;
            }
            return check;
        }

        private void SendZone(byte[] tmp)
        {
            try
            {
                int cpt = 0;
                byte[] res = new byte[64];
                for (int j = 0; j < res.Length; j++)
                {
                    res[j] = 0xFF;
                }
                int nbr = tmp.Length / 64;
                nbr = nbr * 64;
                for (int i = 0; i < tmp.Length; i++)
                {
                    res[cpt] = tmp[i];
                    if (cpt.Equals(63))
                    {
                        //envoie des données
                        Thread.Sleep(10);
                        SendDataNew(res);
                        cpt = 0;
                        for (int j = 0; j < res.Length; j++)
                        {
                            res[j] = 0xFF;
                        }
                        ReadResult();
                    }
                    else
                    {
                        cpt += 1;
                    }

                }
                if (!cpt.Equals(0))
                {
                    for (int i = cpt; i < 63; i++)
                    {
                        res[i] = 0xFF;
                    }
                    Thread.Sleep(10);
                    SendDataNew(res);
                }
                ReadDataViaBulkTransferNew();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void SendDataNew(byte[] writeTab)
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
                }
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }
        private void ReadDataViaBulkTransferNew()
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

                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetReceivedBulkDataNew),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }
        private void GetReceivedBulkDataNew(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            String receivedtext = "";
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
                    ListBuffer.Add(receivedDataBuffer);
                    //LInfo.Text = "Read data complete.";
                }
                else
                {
                    //LInfo.Text="The attempt to read bulk data has failed.";
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void ReadResult()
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

                ar = MyReadFromDeviceDelegate.BeginInvoke
                    (System.Convert.ToByte(myWinUsbDevice.myDevInfo.bulkInPipe),
                    bytesToRead,
                    ref buffer,
                    ref bytesRead,
                    ref success,
                    new AsyncCallback(GetResult),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }
        private void GetResult(IAsyncResult ar)
        {
            UInt32 bytesRead = 0;
            System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();
            Byte[] receivedDataBuffer;
            String receivedtext = "";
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
                    //ListBufferResult.Add(receivedDataBuffer);
                    //LInfo.Text = "Read data complete.";
                }
                else
                {
                    //LInfo.Text="The attempt to read bulk data has failed.";
                    myDeviceDetected = false;
                }
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }
        #endregion

        #region paquet 4
        private byte[] Write_Paquet4(int del_zone_memory)
        {
            byte[] tab = new byte[4];

            tab[0] = 4;//type
            tab[1] = Convert.ToByte(del_zone_memory);
            tab[2] = 0;
            tab[3] = 0;

            return tab;
        }

        private void SendPaquet4(int zone)
        {
            try
            {
                Boolean success;
                UInt32 bytesToSend;
                Byte[] databuffer;
                System.Text.ASCIIEncoding myEncoder = new System.Text.ASCIIEncoding();

                databuffer = Write_Paquet4(zone); ;
                bytesToSend = Convert.ToUInt32(databuffer.Length);

                myDeviceDetected = FindMyDevice();

                if (myDeviceDetected)
                {
                    success = myWinUsbDevice.SendViaBulkTransfer
                        (ref databuffer,
                        bytesToSend);
                    ReadPaquet4();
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

        private void ReadPaquet4()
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
                    new AsyncCallback(GetRcvPaquet4),
                    MyReadFromDeviceDelegate);
            }
            catch (Exception ex)
            {
                ex.ToString(); 
                throw;
            }
        }

        private void GetRcvPaquet4(IAsyncResult ar)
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

        private bool Paquet4(int zone)
        {
            bool check = false;
            byte[] tmp = null;
            ListBuffer.Clear();
            SendPaquet4(zone);
            Thread.Sleep(200);
            if (ListBuffer.Count > 0)
            {
                tmp = ListBuffer[0];
                if (tmp[0].Equals(4))
                    check = true;
            }
            return check;
        }
        #endregion

        private void ShowData(byte[] paquet)
        {
            byte[] data2 = new byte[2];
            byte[] data3 = new byte[3];

            data2[0] = paquet[1];
            data2[1] = paquet[2];
            txtVolum.Text = ConvertByteTab2ToInt(data2).ToString();

            data2[0] = paquet[3];
            data2[1] = paquet[4];
            txtPressNullADC.Text = ConvertByteTab2ToInt(data2).ToString();

            data2[0] = paquet[5];
            data2[1] = paquet[6];
            txtPressRefADC.Text = ConvertByteTab2ToInt(data2).ToString();

            data3[0] = paquet[7];
            data3[1] = paquet[8];
            data3[2] = paquet[9];
            txtPressRef.Text = ConvertByteTab3ToInt(data3).ToString();
        }

        private int ConvertByteTab3ToInt(byte[] tab)
        {
            int nbr = (int)tab[0] * (int)Math.Pow(256,2);
            nbr = nbr + ((int)tab[1] * (int)256);
            nbr = nbr + (int)tab[2];

            return nbr;
        }

        private int ConvertByteTab2ToInt(byte[] tab)
        {
            int nbr = ((int)tab[0] * (int)256);
            nbr = nbr + (int)tab[1];

            return nbr;
        }

        private int ConvertByteTab4ToInt(byte[] tab)
        {
            int nbr = (int)tab[0] * (int)Math.Pow(256, 3);
            nbr = nbr + (int)tab[1] * (int)Math.Sqrt(256);
            nbr = nbr + ((int)tab[2] * (int)256);
            nbr = nbr + (int)tab[3];

            return nbr;
        }

        private void bSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter taCalib = new Project_Mint.MINTDataSetTableAdapters.HISTORY_CALIBRATIONTableAdapter();
                MINTDataSet.HISTORY_CALIBRATIONDataTable dtCalib = new MINTDataSet.HISTORY_CALIBRATIONDataTable();
                MINTDataSetTableAdapters.MODULETableAdapter taMod = new Project_Mint.MINTDataSetTableAdapters.MODULETableAdapter();
                MINTDataSet.MODULEDataTable dtMod = new MINTDataSet.MODULEDataTable();

                //bool check = true;
                frmMy = this;
                byte[] tmp = null;
                byte[] data4 = new byte[4];
                int NumSerieMod;
                Startup();
                //check = Paquet5Read();
                SendPaquet1();
                Thread.Sleep(2000);
                if (ListBuffer.Count > 0)
                {
                    tmp = ListBuffer[0];
                    data4[0] = tmp[4];
                    data4[1] = tmp[5];
                    data4[2] = tmp[6];
                    data4[3] = tmp[7];
                    NumSerieMod = ConvertByteTab4ToInt(data4);
                    taCalib.Insert(DateTime.Now, 0, 0, Convert.ToInt64(txtVolum.Text), Convert.ToInt64(txtPressNullADC.Text), Convert.ToInt64(txtPressRefADC.Text), Convert.ToInt64(txtPressRef.Text), 0, NumSerieMod);
                    taMod.SelectByNumSerie(dtMod, NumSerieMod.ToString());
                    taMod.UpdateByNumSerie(Convert.ToInt64(txtVolum.Text), Convert.ToInt64(txtPressNullADC.Text), Convert.ToInt64(txtPressRefADC.Text), Convert.ToInt64(txtPressRef.Text), NumSerieMod.ToString());
                    MessageBox.Show(RM.GetString("SaveFinish"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("ErrorSave"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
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


    }
}
