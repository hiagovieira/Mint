using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Runtime.InteropServices;
using System.IO;
using System.Net;
using Microsoft.Win32.SafeHandles;
using Project_Mint.Data;
using System.Threading;
using System.Xml;
using System.Web.Script.Serialization;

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
		private Boolean myDeviceDetected = false;
		private String myDevicePathName;
		internal Bootloader frmMy;
		private IntPtr deviceNotificationHandle;

		FenPrincipal fen;

		public FenPrincipal Fen
		{
			get { return fen; }
			set { fen = value; }
		}

		// VID/PID (ajuste conforme hardware)
		private string NEW_MODULE_BASE_URL { get { return NewModuleNetwork.BaseUrl; } }
		private string NEW_MODULE_RPC_URL { get { return NewModuleNetwork.RpcUrl; } }
		private string NEW_MODULE_OTA_URL { get { return NewModuleNetwork.OtaUrl; } }

		// === Logging auxiliar ===
		private void Log(string msg)
		{
			try
			{
				System.Diagnostics.Debug.WriteLine($"[{this.Name}] {DateTime.Now:HH:mm:ss.fff} - {msg}");
			}
			catch { }
		}

		private FileStream fileStreamDeviceData;
		private SafeFileHandle hidHandle;
		//internal Bootloader FrmMy;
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
			ConfigureNewModuleFirmwareMode();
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
			if (NewModuleConnected().Equals(true))
			{
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Modulo novo detectado. OTA sera feita por IP.\r\n", " - Módulo novo detectado. A atualização OTA será feita por IP.\r\n");
				bFindDevice.Enabled = false;
				bLoadFirmware.Enabled = true;
				return;
			}

			txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Modulo novo nao conectado em ", " - Módulo novo não conectado em ") + NewModuleNetwork.Ip + ". Verifique o IP/rede.\r\n";
			bFindDevice.Enabled = false;
			bLoadFirmware.Enabled = false;
		}

		private void Startup()
		{
}

		private Boolean FindMyDevice()
		{
			return false;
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
		private delegate void ReadFromDeviceDelegate
			(Byte pipeID,
			UInt32 bufferLength,
			ref Byte[] buffer,
			ref UInt32 lengthTransferred,
			ref Boolean success);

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
				txtInfo.Text += Project_Mint.Data.UiTranslation.Text("Erreur find device", "Erro ao localizar o módulo");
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
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Error GetVendorAndProductIDsFromTextBoxes", " - Erro ao obter os identificadores do fabricante e do produto") + "\r\n";
			}
		}

		private Boolean FindTheHid()
		{
			return false;
}

		private void GetInputReportBufferSize()
		{
			return;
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
			String fileSupportBuffer;
			FileStream fileSupportFileStream;
			StreamReader fileSupportStreamReader;
			Stream myStream;
			int i;
			bool hexFileError;
			long extendedAddress = 0;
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
							txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - ERROR: no leading ':' in row", " - ERRO: a linha não começa com ':'") + "\r\n";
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
							for (j = 0; j < (recordLength + 4); j++)
							{
								//Calculate it into the checksum
								checksumCalculated += StringToHex(fileSupportBuffer.Substring((int)j * 2, 2));
							}

							//complete the checksum calculation
							checksumCalculated = (~checksumCalculated) + 1;

							//If the calculated checksum doesn't match the checksum read
							//  from the file
							if ((checksumCalculated & 0x000000FF) != checksum)
							{
								//then error out of the function
								txtInfo.Text += DateTime.Now + Project_Mint.Data.UiTranslation.Text(" - ERROR: Checksum error", " - ERRO: falha na soma de verificação") + "\r\n";
								txtInfo.Text += DateTime.Now + Project_Mint.Data.UiTranslation.Text(" - ERROR: There is a checksum error in the hex file.", " - ERRO: falha na soma de verificação do arquivo HEX.") + "\r\n";
								hexFileError = true;
							}
							if (hexFileError == false)
							{
								switch (recordType)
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
											for (i = 0; i < memoryRegionsDetected; i++)
											{
												pData = getMemoryRegion(i);
												//If the total address read from the hex file falls within 
												//  the valid memory range found in the query results
												if ((totalAddress >= (memoryRegions[i].Address * bytesPerAddress)) && (totalAddress < ((memoryRegions[i].Address + memoryRegions[i].Size) * bytesPerAddress)))
												{
													for (j = 0; j < (recordLength); j++)
													{
														long data;
														char p;
														char limit;

														//Record the data from the hex file into the memory allocated
														//  for that specific memory region.
														p = (char)((totalAddress - (memoryRegions[i].Address * bytesPerAddress)) + j);
														data = StringToHex(dataPayload.Substring(j * 2, 2));
														p = (char)(pData + (totalAddress - (memoryRegions[i].Address * bytesPerAddress)) + j);
														limit = (char)(pData + ((memoryRegions[i].Size + 1) * bytesPerAddress));
														if (p >= limit)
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
								txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - ERROR: Error in hex file somewhere", " - ERRO: conteúdo inválido no arquivo HEX") + "\r\n";

								return;
							}
						}
					}
					else
						txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text("---- Couldn't read the specified hex file ----", "---- Não foi possível ler o arquivo HEX selecionado ----") + "\r\n";
					fileSupportBuffer = fileSupportStreamReader.ReadLine();
				}
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text("---- Loading Hex File Complete ----", "---- Carregamento do arquivo HEX concluído ----") + "\r\n";
				fileSupportFileStream.Close();
				fileSupportStreamReader.Close();
			}
			else
			{
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text("---- Open hex file terminated ----", "---- Abertura do arquivo HEX encerrada ----") + "\r\n";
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

			for (i = 0; i < s.Length; i++)
			{
				c = s[s.Length - 1 - i];
				if ((c >= 'A') && (c <= 'F'))
				{
					c = 10 + (c - 'A');
				}
				else if ((c >= 'a') && (c <= 'f'))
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

		char getMemoryRegion(int region)
		{
			switch (region)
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
			if (NewModuleConnected().Equals(true))
			{
				OpenNewModuleUpdatePage();
				return;
			}

			MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Modulo novo nao conectado em ", "Módulo novo não conectado em ") + NewModuleNetwork.Ip + Project_Mint.Data.UiTranslation.Text(". Use atualizacao OTA por IP.", ". Use a atualização OTA por IP."), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (NewModuleConnected().Equals(true))
			{
				UpdateNewModuleFirmware();
				return;
			}

			MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Modulo novo nao conectado em ", "Módulo novo não conectado em ") + NewModuleNetwork.Ip + Project_Mint.Data.UiTranslation.Text(". Use atualizacao OTA por IP.", ". Use a atualização OTA por IP."), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void bSendProg_Click(object sender, EventArgs e)
		{

		}

		private void ConfigureNewModuleFirmwareMode()
		{
			if (NewModuleConnected().Equals(true))
			{
				bActiveCalib.Text = Project_Mint.Data.UiTranslation.Text("Verificar modulo novo", "Verificar módulo novo");
				bFindDevice.Enabled = false;
				bLoadFirmware.Enabled = true;
				bLoadFirmware.Text = Project_Mint.Data.UiTranslation.Text("Abrir pagina OTA", "Abrir página OTA");
				bUpdate.Text = "Enviar firmware OTA";
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Modulo novo conectado em ", " - Módulo novo conectado em ") + NewModuleNetwork.Ip + ".\r\n";
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Atualizacao via HTTP: /ota.api\r\n", " - Atualização via HTTP: /ota.api\r\n");
			}
		}

		private bool NewModuleConnected()
		{
			try
			{
				HttpWebRequest request = (HttpWebRequest)WebRequest.Create(NEW_MODULE_BASE_URL + "update.html");
				request.Method = "GET";
				request.ProtocolVersion = HttpVersion.Version10;
				request.KeepAlive = false;
				request.Timeout = 3000;
				request.ReadWriteTimeout = 3000;
				using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
					return response.StatusCode == HttpStatusCode.OK;
			}
			catch { return false; }
		}

		private void OpenNewModuleUpdatePage()
		{
			try
			{
				System.Diagnostics.Process.Start(NEW_MODULE_BASE_URL + "update.html");
				txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Pagina OTA aberta: ", " - Página OTA aberta: ") + NEW_MODULE_BASE_URL + "update.html\r\n";
			}
			catch (Exception ex)
			{
				MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Nao foi possivel abrir a pagina OTA: ", "Não foi possível abrir a página OTA: ") + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void UpdateNewModuleFirmware()
		{
			OpenFileDialog dlg = new OpenFileDialog();
			dlg.Title = "Selecionar firmware OTA";
			dlg.Filter = "Firmware OTA (*.ota;*.bin.ota)|*.ota;*.bin.ota|Todos os arquivos (*.*)|*.*";
			dlg.InitialDirectory = @"C:\Users\Theo\Downloads";
			if (dlg.ShowDialog() != DialogResult.OK)
				return;

			FileInfo file = new FileInfo(dlg.FileName);
			if (!file.Exists)
			{
				MessageBox.Show(RM.GetString("FileNotFound"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			DialogResult confirm = MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Enviar firmware para o modulo novo?\n\nArquivo: ", "Enviar firmware para o módulo novo?\n\nArquivo: ") + file.Name + "\nTamanho: " + file.Length + " bytes", RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (confirm != DialogResult.Yes)
				return;

			try
			{
				this.Cursor = Cursors.WaitCursor;
				txtInfo.Text += DateTime.Now.ToString() + " - Enviando OTA: " + file.Name + "\r\n";
				UploadNewModuleOta(file.FullName);
				txtInfo.Text += DateTime.Now.ToString() + " - OTA enviado com sucesso.\r\n";

				DialogResult reboot = MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Firmware enviado com sucesso. Reiniciar o modulo agora?", "Firmware enviado com sucesso. Reiniciar o módulo agora?"), RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (reboot == DialogResult.Yes)
				{
					RebootNewModule();
					txtInfo.Text += DateTime.Now.ToString() + Project_Mint.Data.UiTranslation.Text(" - Comando de reinicio enviado. Aguarde aproximadamente 30 segundos.\r\n", " - Comando de reinício enviado. Aguarde aproximadamente 30 segundos.\r\n");
				}
			}
			catch (Exception ex)
			{
				txtInfo.Text += DateTime.Now.ToString() + " - Erro OTA: " + ex.Message + "\r\n";
				MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Erro ao atualizar firmware do modulo novo: ", "Erro ao atualizar o firmware do módulo novo: ") + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				this.Cursor = Cursors.Default;
			}
		}

		private void UploadNewModuleOta(string path)
		{
			byte[] data = File.ReadAllBytes(path);
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(NEW_MODULE_OTA_URL);
			request.Method = "POST";
			request.ContentType = "application/octet-stream";
			request.Headers.Add("X-Filename", Path.GetFileName(path));
			request.ProtocolVersion = HttpVersion.Version10;
			request.KeepAlive = false;
			request.Timeout = 180000;
			request.ReadWriteTimeout = 180000;
			request.ContentLength = data.Length;
			using (Stream stream = request.GetRequestStream())
				stream.Write(data, 0, data.Length);
			using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
			{
				if (response.StatusCode != HttpStatusCode.OK)
					throw new InvalidOperationException("HTTP " + ((int)response.StatusCode).ToString());
			}
		}

		private void RebootNewModule()
		{
			string firmwareName = GetNewModuleFirmwareName();
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(NEW_MODULE_BASE_URL + "command?reboot=" + Uri.EscapeDataString(firmwareName));
			request.Method = "GET";
			request.ProtocolVersion = HttpVersion.Version10;
			request.KeepAlive = false;
			request.Timeout = 5000;
			request.ReadWriteTimeout = 5000;
			using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
			{
				if (response.StatusCode != HttpStatusCode.OK)
					throw new InvalidOperationException("HTTP " + ((int)response.StatusCode).ToString());
			}
		}

		private string GetNewModuleFirmwareName()
		{
			try
			{
				JavaScriptSerializer serializer = new JavaScriptSerializer();
				Dictionary<string, object> rpc = new Dictionary<string, object>();
				rpc["jsonrpc"] = "2.0.0";
				rpc["method"] = "get";
				rpc["params"] = new string[] { "PName" };
				rpc["id"] = 0;
				byte[] body = Encoding.UTF8.GetBytes(serializer.Serialize(rpc));

				HttpWebRequest request = (HttpWebRequest)WebRequest.Create(NEW_MODULE_RPC_URL);
				request.Method = "POST";
				request.ContentType = "application/json";
				request.ProtocolVersion = HttpVersion.Version10;
				request.KeepAlive = false;
				request.Timeout = 5000;
				request.ReadWriteTimeout = 5000;
				request.ContentLength = body.Length;
				using (Stream stream = request.GetRequestStream())
					stream.Write(body, 0, body.Length);
				using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
				using (Stream responseStream = response.GetResponseStream())
				using (StreamReader reader = new StreamReader(responseStream, Encoding.UTF8))
				{
					Dictionary<string, object> json = serializer.Deserialize<Dictionary<string, object>>(reader.ReadToEnd());
					Dictionary<string, object> result = json != null && json.ContainsKey("result") ? json["result"] as Dictionary<string, object> : null;
					if (result != null && result.ContainsKey("PName") && result["PName"] != null)
						return result["PName"].ToString();
				}
			}
			catch { }
			return "08388001_FW";
		}




	}
}








