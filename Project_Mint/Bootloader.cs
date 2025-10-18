using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using GenericHid;
using System.Runtime.InteropServices;
using System.IO;
using Microsoft.Win32.SafeHandles;
using Project_Mint.Data;
using System.Threading;
using System.Xml;


namespace Project_Mint
{
    public partial class Bootloader : Form
    {

        List<byte[]> ListBuffer;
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
        internal Bootloader frmMy;
        private IntPtr deviceNotificationHandle;

        FenPrincipal fen;

        public FenPrincipal Fen
        {
            get { return fen; }
            set { fen = value; }
        }

        private FileStream fileStreamDeviceData;
        private SafeFileHandle hidHandle;
        private DeviceManagement MyDeviceManagement = new DeviceManagement();
        private Hid MyHid = new Hid();
        internal Bootloader FrmMy;
        private String hidUsage;
        private Boolean exclusiveAccess;

        Thread ProgramThread = null;
        int memoryRegionsDetected;
         char pData;
		 char pData0;
		 char pData1;
		 char pData2;
		 char pData3;
		 char pData4;
		 char pData5;
         public MemoryRegions[] memoryRegions;
         char bytesPerAddress;
        public Bootloader(FenPrincipal _fen)
        {
            memoryRegions = null;
            Fen = _fen;
            InitializeComponent();
            RM = new System.Resources.ResourceManager("Project_Mint.Bootloader", typeof(Bootloader).Assembly);

            ListBuffer = new List<byte[]>();
            AfficherTexte();
            bFindDevice.Enabled = false;
            bLoadFirmware.Enabled = false;
        }

        public void AfficherTexte()
        {
            this.Text = RM.GetString("lTitle");
            this.lTitle.Text = RM.GetString("lTitle");
            this.bActiveCalib.Text = RM.GetString("bActiveCalib");
            this.bOpenFile.Text = RM.GetString("bOpenFile");
            this.bFindDevice.Text = RM.GetString("bFindDevice");
            this.bLoadFirmware.Text = RM.GetString("bLoadFirmware");
            this.lInfo.Text = RM.GetString("lInfo");
            bUpdate.Text = RM.GetString("bUpdate");

        }

        private void bActiveCalib_Click(object sender, EventArgs e)
        {
            bool check = false;

            frmMy = this;
            Startup();
            FindMyDevice();
            check = Paquet6(0xB0);
            if (check.Equals(true))
            {
                txtInfo.Text += DateTime.Now.ToString() + " - " + RM.GetString("MsgModeActive") +"\r\n";
                bFindDevice.Enabled = true;
                bLoadFirmware.Enabled = false;
                //MessageBox.Show("Mode Bootloader activé", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                txtInfo.Text += DateTime.Now.ToString() + " - "+ RM.GetString("MsgErrModeactive") + "\r\n";
            
            FenPrincipal.listFen.Add("Bootloader");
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
        private delegate void ReadFromDeviceDelegate
            (Byte pipeID,
            UInt32 bufferLength,
            ref Byte[] buffer,
            ref UInt32 lengthTransferred,
            ref Boolean success);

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

        private void bFindDevice_Click(object sender, EventArgs e)
        {
            try
            {
                FindTheHid();
                bLoadFirmware.Enabled = true;
            }
            catch (Exception ex)
            {
                ex.ToString();
                txtInfo.Text+="Erreur find device";
            } 
        }

        private void GetVendorAndProductIDsFromTextBoxes(ref Int32 myVendorID, ref Int32 myProductID)
        {
            try
            {
                myVendorID = Int32.Parse("04D8", NumberStyles.AllowHexSpecifier);
                myProductID = Int32.Parse("003C", NumberStyles.AllowHexSpecifier);
            }
            catch (Exception ex)
            {
                ex.ToString();
                txtInfo.Text+=DateTime.Now.ToString()+" - Error GetVendorAndProductIDsFromTextBoxes" + "\r\n";
            }
        } 

        private Boolean FindTheHid()
        {
            Boolean deviceFound = false;
            String[] devicePathName = new String[128];
            String functionName = "";
            Guid hidGuid = Guid.Empty;
            Int32 memberIndex = 0;
            Int32 myProductID = 0;
            Int32 myVendorID = 0;
            Boolean success = false;

            try
            {
                myDeviceDetected = false;
                CloseCommunications();

                //  Get the device's Vendor ID and Product ID from the form's text boxes.

                GetVendorAndProductIDsFromTextBoxes(ref myVendorID, ref myProductID);

                //  ***
                //  API function: 'HidD_GetHidGuid

                //  Purpose: Retrieves the interface class GUID for the HID class.

                //  Accepts: 'A System.Guid object for storing the GUID.
                //  ***

                Hid.HidD_GetHidGuid(ref hidGuid);

                functionName = "GetHidGuid";

                //  Fill an array with the device path names of all attached HIDs.

                deviceFound = MyDeviceManagement.FindDeviceFromGuid(hidGuid, ref devicePathName);

                //  If there is at least one HID, attempt to read the Vendor ID and Product ID
                //  of each device until there is a match or all devices have been examined.

                if (deviceFound)
                {
                    memberIndex = 0;

                    do
                    {
                        //  ***
                        //  API function:
                        //  CreateFile

                        //  Purpose:
                        //  Retrieves a handle to a device.

                        //  Accepts:
                        //  A device path name returned by SetupDiGetDeviceInterfaceDetail
                        //  The type of access requested (read/write).
                        //  FILE_SHARE attributes to allow other processes to access the device while this handle is open.
                        //  A Security structure or IntPtr.Zero. 
                        //  A creation disposition value. Use OPEN_EXISTING for devices.
                        //  Flags and attributes for files. Not used for devices.
                        //  Handle to a template file. Not used.

                        //  Returns: a handle without read or write access.
                        //  This enables obtaining information about all HIDs, even system
                        //  keyboards and mice. 
                        //  Separate handles are used for reading and writing.
                        //  ***

                        // Open the handle without read/write access to enable getting information about any HID, even system keyboards and mice.

                        hidHandle = FileIO.CreateFile(devicePathName[memberIndex], 0, FileIO.FILE_SHARE_READ | FileIO.FILE_SHARE_WRITE, IntPtr.Zero, FileIO.OPEN_EXISTING, 0, 0);

                        functionName = "CreateFile";

                        if (!hidHandle.IsInvalid)
                        {
                            //  The returned handle is valid, 
                            //  so find out if this is the device we're looking for.

                            //  Set the Size property of DeviceAttributes to the number of bytes in the structure.

                            MyHid.DeviceAttributes.Size = Marshal.SizeOf(MyHid.DeviceAttributes);

                            //  ***
                            //  API function:
                            //  HidD_GetAttributes

                            //  Purpose:
                            //  Retrieves a HIDD_ATTRIBUTES structure containing the Vendor ID, 
                            //  Product ID, and Product Version Number for a device.

                            //  Accepts:
                            //  A handle returned by CreateFile.
                            //  A pointer to receive a HIDD_ATTRIBUTES structure.

                            //  Returns:
                            //  True on success, False on failure.
                            //  ***                            

                            success = Hid.HidD_GetAttributes(hidHandle, ref MyHid.DeviceAttributes);

                            if (success)
                            {

                                //  Find out if the device matches the one we're looking for.

                                if ((MyHid.DeviceAttributes.VendorID == myVendorID) && (MyHid.DeviceAttributes.ProductID == myProductID))
                                {

                                    //  Display the information in form's list box.

                                    txtInfo.Text += DateTime.Now.ToString()+" - Device detected"+ "\r\n";

                                    myDeviceDetected = true;

                                    //  Save the DevicePathName for OnDeviceChange().

                                    myDevicePathName = devicePathName[memberIndex];
                                }
                                else
                                {
                                    //  It's not a match, so close the handle.

                                    myDeviceDetected = false;
                                    hidHandle.Close();
                                }
                            }
                            else
                            {
                                //  There was a problem in retrieving the information.

                                myDeviceDetected = false;
                                hidHandle.Close();
                            }
                        }

                        //  Keep looking until we find the device or there are no devices left to examine.

                        memberIndex = memberIndex + 1;
                    }
                    while (!((myDeviceDetected || (memberIndex == devicePathName.Length))));
                }

                if (myDeviceDetected)
                {
                    //  The device was detected.
                    //  Register to receive notifications if the device is removed or attached.

                    success = MyDeviceManagement.RegisterForDeviceNotifications(myDevicePathName, FrmMy.Handle, hidGuid, ref deviceNotificationHandle);


                    //  Learn the capabilities of the device.

                    MyHid.Capabilities = MyHid.GetDeviceCapabilities(hidHandle);

                    if (success)
                    {
                        //  Find out if the device is a system mouse or keyboard.

                        hidUsage = MyHid.GetHidUsage(MyHid.Capabilities);

                        //  Get the Input report buffer size.

                        GetInputReportBufferSize();

                        //Close the handle and reopen it with read/write access.

                        hidHandle.Close();
                        hidHandle = FileIO.CreateFile(myDevicePathName, FileIO.GENERIC_READ | FileIO.GENERIC_WRITE, FileIO.FILE_SHARE_READ | FileIO.FILE_SHARE_WRITE, IntPtr.Zero, FileIO.OPEN_EXISTING, 0, 0);

                        if (hidHandle.IsInvalid)
                        {
                            exclusiveAccess = true;
                        }

                        else
                        {
                            if (MyHid.Capabilities.InputReportByteLength > 0)
                            {
                                //  Set the size of the Input report buffer. 

                                Byte[] inputReportBuffer = null;

                                inputReportBuffer = new Byte[MyHid.Capabilities.InputReportByteLength];

                                fileStreamDeviceData = new FileStream(hidHandle, FileAccess.Read | FileAccess.Write, inputReportBuffer.Length, false);
                            }

                            if (MyHid.Capabilities.OutputReportByteLength > 0)
                            {
                                Byte[] outputReportBuffer = null;
                                outputReportBuffer = new Byte[MyHid.Capabilities.OutputReportByteLength];
                            }

                            //  Flush any waiting reports in the input buffer. (optional)

                            MyHid.FlushQueue(hidHandle);
                        }
                    }
                }
                else
                {
                    //  The device wasn't detected.
                    txtInfo.Text += DateTime.Now.ToString() + " - Device not found" + "\r\n";
                }
                return myDeviceDetected;
            }
            catch (Exception ex)
            {
                ex.ToString();
                return false;
            }
        }

        private void GetInputReportBufferSize()
        {
            Int32 numberOfInputBuffers = 0;
            Boolean success;

            try
            {
                //  Get the number of input buffers.

                success = MyHid.GetNumberOfInputBuffers(hidHandle, ref numberOfInputBuffers);

                //  Display the result in the text box.

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        } 

        private void CloseCommunications()
        {
            if (fileStreamDeviceData != null)
            {
                fileStreamDeviceData.Close();
            }

            if ((hidHandle != null) && (!(hidHandle.IsInvalid)))
            {
                hidHandle.Close();
            }

            // The next attempt to communicate will get new handles and FileStreams.

            myDeviceDetected = false;
        }

        private void bOpenFile_Click(object sender, EventArgs e)
        {
            String  fileSupportBuffer;
            FileStream  fileSupportFileStream;
            StreamReader  fileSupportStreamReader;
            Stream  myStream;
            int i;
			bool hexFileError;
			long extendedAddress=0;
			bool hexFileEOF;

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.CheckPathExists = true;
            dlg.CheckFileExists = true;
            dlg.Filter = "Hex files (*.hex)|*.hex|All files (*.*)|*.*";
            dlg.FilterIndex = 1;
            dlg.RestoreDirectory = true;
            hexFileError = false;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                // code si l'utilisateur a bien sélectionner un fichier
                //textBoxCool.Text = dlg.FileName;
                fileSupportFileStream = new FileStream(dlg.FileName, FileMode.Open);
                fileSupportStreamReader = new StreamReader(fileSupportFileStream);

                hexFileEOF = false;
                //Start to read the file by reading a new line
                fileSupportBuffer = fileSupportStreamReader.ReadLine();

                while ((fileSupportStreamReader.EndOfStream.Equals(false)) && (hexFileEOF == false))
                {
                    Int64 recordLength;
                    Int64 addressField;
					Int64 recordType;
                    Int64 checksum;
					String dataPayload;

                    //Trim off the white space from the line
                    fileSupportBuffer = fileSupportBuffer.Trim();

                    //If the line wasn't blank
                    if (fileSupportBuffer.Length > 0)
                    {
                        if (fileSupportBuffer[0] != ':')
                        {
                            //If the first character of the line wasn't ":" then
                            //  something is wrong with the hex file
                            txtInfo.Text+=DateTime.Now.ToString()+ " - ERROR: no leading ':' in row" +"\r\n";
                            hexFileError = true;
                        }
                        else
                        {
                            //remove the ":" from the record
                            fileSupportBuffer = fileSupportBuffer.Substring(1, (fileSupportBuffer.Length - 1));

                            //get the record length, address, record type, data, and checksum of the line
                            recordLength = StringToHex(fileSupportBuffer.Substring(0, 2));
                            String temp = fileSupportBuffer.Substring(2, 4);
                            addressField = StringToHex(fileSupportBuffer.Substring(2, 4));
                            recordType = StringToHex(fileSupportBuffer.Substring(6, 2));
                            dataPayload = fileSupportBuffer.Substring(8, (int)recordLength * 2);
                            checksum = StringToHex(fileSupportBuffer.Substring((int)(recordLength * 2) + 8, 2));

                            int j;
							long checksumCalculated;

							//Initialize the checksum value to 0
							checksumCalculated = 0;

							//For each byte in the data payload length
							for(j=0;j<(recordLength+4);j++)
							{
								//Calculate it into the checksum
								checksumCalculated += StringToHex(fileSupportBuffer.Substring((int)j*2,2));
							}

                            //complete the checksum calculation
                            checksumCalculated = (~checksumCalculated) + 1;

                            //If the calculated checksum doesn't match the checksum read
                            //  from the file
                            if ((checksumCalculated & 0x000000FF) != checksum)
                            {
                                //then error out of the function
                                txtInfo.Text+=DateTime.Now+ " - ERROR: Checksum error"+"\r\n";
                                txtInfo.Text += DateTime.Now + " - ERROR: There is a checksum error in the hex file." + "\r\n";
                                hexFileError = true;
                            }
                            if(hexFileError == false)
							{
								switch(recordType)
								{
									case 0x04:
										//if this record is an extended address record then 
										//  save off the extended address value so we can later
										//  add it to each of the address fields that we read
										extendedAddress = StringToHex(dataPayload);
										break;
									case 0x01:
										hexFileEOF = true;
										break;
									case 0x00:
									{
										long totalAddress;
										//bool savedData; DSO 5/5/15
										//bool foundMemoryRegion;  5/5/15

										//savedData = false;
										//foundMemoryRegion = false;

										//The total address is the extended address plus the current
										//  address field.
										totalAddress = (extendedAddress << 16) + addressField;

										//for each of the valid memory regions we got from the query
										//  command
										for(i=0;i<memoryRegionsDetected;i++)
										{			
											pData = getMemoryRegion(i);
											//If the total address read from the hex file falls within 
											//  the valid memory range found in the query results
											if((totalAddress >= (memoryRegions[i].Address * bytesPerAddress)) && (totalAddress < ((memoryRegions[i].Address + memoryRegions[i].Size) * bytesPerAddress)))
											{
												for(j=0;j<(recordLength);j++)
												{
													long data;
													char p;
													char limit;

													//Record the data from the hex file into the memory allocated
													//  for that specific memory region.
													p = (char)((totalAddress-(memoryRegions[i].Address * bytesPerAddress)) + j); 
													data = StringToHex(dataPayload.Substring(j*2,2));
													p = (char)(pData + (totalAddress-(memoryRegions[i].Address * bytesPerAddress)) + j); 
													limit = (char)(pData + ((memoryRegions[i].Size + 1)*bytesPerAddress));
													if(p>=limit)
													{
														break;
													}

													p = (char)(data);
												}
												break;
											}
										}
										break;
									}
									default:
										break;
								}
							}
							else
							{
								//If there was an error in the hex file then 
								//  return from the function
								txtInfo.Text+=DateTime.Now.ToString()+" - ERROR: Error in hex file somewhere"+"\r\n";

								return;
							}
                        }
                    }
                    else
                        txtInfo.Text += DateTime.Now.ToString() + "---- Couldn't read the specified hex file ----" + "\r\n";
                    fileSupportBuffer = fileSupportStreamReader.ReadLine();
                }
                txtInfo.Text += DateTime.Now.ToString() + "---- Loading Hex File Complete ----" + "\r\n";
                fileSupportFileStream.Close();
                fileSupportStreamReader.Close();
            }
			else
			{
                txtInfo.Text += DateTime.Now.ToString() + "---- Open hex file terminated ----" + "\r\n";
			}
            
		}

        Int64 StringToHex(String s)
		{
			Int64 returnAddress;
			Int64 placeMultiplier;
			int i;
            uint c;
            
			returnAddress = 0;
			placeMultiplier = 1;

			for(i=0;i<s.Length;i++)
			{
				c = s[s.Length-1-i];
				if((c >= 'A') && (c <= 'F'))
				{
					c = 10 + (c - 'A');
				}
				else if((c >= 'a') && (c <= 'f'))
				{
					c = 10 + (c - 'a');
				}
				else
				{
					c = c - '0';
				}

				returnAddress += (c * placeMultiplier);
				placeMultiplier *= 16;
			}

			return returnAddress;
		}

        char getMemoryRegion( int region)
			{
				switch(region)
				{
				case 0:
					return pData0;
				case 1:
					return pData1;
				case 2:
					return pData2;
				case 3:
					return pData3;
				case 4:
					return pData4;
				case 5:
					return pData5;
				default:
					return '0';
				}
			}

        private void Bootloader_FormClosing(object sender, FormClosingEventArgs e)
        {
            FenPrincipal.ListFen.Remove("Bootloader");
        }

        private void bLoadFirmware_Click(object sender, EventArgs e)
        {
            try
            {
                XmlDocument config = new XmlDocument();
                config.Load("Config.xml");
                string PathFile = config.SelectSingleNode("/config/pathLoadFirmware/@path").Value;
                System.Diagnostics.Process.Start(PathFile);
            }
            catch (Exception ex) { ex.ToString(); MessageBox.Show(RM.GetString("FileNotFound"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool check = false;

            try
            {
                frmMy = this;
                Startup();
                FindMyDevice();
                check = Paquet6(0xB0);
                if (check.Equals(true))
                {
                    txtInfo.Text += DateTime.Now.ToString() + " - " + RM.GetString("MsgModeActive") + "\r\n";
                    Thread.Sleep(500);
                    FindTheHid();
                    Thread.Sleep(300);
                    XmlDocument config = new XmlDocument();
                    config.Load("Config.xml");
                    string PathFile = config.SelectSingleNode("/config/pathLoadFirmware/@path").Value;
                    System.Diagnostics.Process.Start(PathFile);
                }
                else
                    txtInfo.Text += DateTime.Now.ToString() + " - " + RM.GetString("MsgErrModeactive") + "\r\n";

                FenPrincipal.listFen.Add("Bootloader");
            }
            catch (Exception ex) { ex.ToString(); }
        }

        private void bSendProg_Click(object sender, EventArgs e)
        {

        }


        

    }
}
