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
using System.Threading.Tasks;
using Project_Mint.Data;
using Microsoft.Office.Interop.Excel;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Net;
using System.Collections;
using System.Web.Script.Serialization;
namespace Project_Mint
{
	public partial class ChoixActionModule : Form
	{
		#region data
		private Boolean myDeviceDetected = false;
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

		// VID/PID (ajuste conforme hardware)
		private string NEW_MODULE_RPC_URL { get { return NewModuleNetwork.RpcUrl; } }
		private string NEW_MODULE_BASE_URL { get { return NewModuleNetwork.BaseUrl; } }
		private System.Windows.Forms.Button bClearModes;
		private System.Windows.Forms.Label LClearModes;
		private ContextMenuStrip clearModesMenu;
		// === Logging auxiliar ===
		private void Log(string msg)
		{
			try
			{
				System.Diagnostics.Debug.WriteLine($"[{this.Name}] {DateTime.Now:HH:mm:ss.fff} - {msg}");
			}
			catch { }
		}

		public void AfficherTexte()
		{
			if (RM == null)
				RM = new System.Resources.ResourceManager("Project_Mint.ChoixActionModule", typeof(ChoixActionModule).Assembly);

			this.Text = RM.GetString("Text") ?? "Acoes modulo";
			if (this.LTitle != null) this.LTitle.Text = RM.GetString("LTitle") ?? "Modulo - Vista principal";
			if (this.LLoadData != null) this.LLoadData.Text = RM.GetString("LLoadData") ?? "Carregamento dos dados\r\npara o modulo";
			if (this.LTransfertdata != null) this.LTransfertdata.Text = RM.GetString("LTransfertdata") ?? "Descarregamento dos dados\r\npara o computador";
			//this.LCalib.Text = RM.GetString("LCalib");
			if (this.LSynchro != null) this.LSynchro.Text = RM.GetString("LSynchro") ?? "Sincronizacao do modulo";
			if (this.LDelTag != null) this.LDelTag.Text = RM.GetString("LDelTag") ?? "Apagamento do\r\ntag";
			if (this.lMiseAJour != null) this.lMiseAJour.Text = RM.GetString("lMiseAJour") ?? "Atualizacao do\r\nmodulo";
			if (labelModeManu != null) labelModeManu.Text = RM.GetString("labelModeManu") ?? "Carregando do relatorio\r\n- Modo manual";
			if (LClearModes != null) LClearModes.Text = Project_Mint.Data.UiTranslation.Text("Limpeza do\r\nmodulo", "Limpeza do\r\nmódulo");
			ArrangeModuleActions();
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
			CreateClearModesControls();
			CreateConnectionControls();
			ConfigureModuleActions();
		}

		private void DetectUserRights()
		{
			if (CurrentUser == null)
				return;

			MINTDataSetTableAdapters.USER_RIGHTTableAdapter taRights = new Project_Mint.MINTDataSetTableAdapters.USER_RIGHTTableAdapter();
			MINTDataSet.USER_RIGHTDataTable dtRights = new MINTDataSet.USER_RIGHTDataTable();

			try
			{
				taRights.FillBy(dtRights, CurrentUser.Groupe);
				foreach (DataRow dr in dtRights)
				{
					if (dr["ModLoadData"].ToString().Equals("False") && bLoadData != null)
						bLoadData.Enabled = false;
					if (dr["ModTranfert"].ToString().Equals("False") && bTrans != null)
						bTrans.Enabled = false;
					//if (dr["ModCalib"].ToString().Equals("False"))
					//    bCalibration.Enabled = false;
					if (dr["ModSynch"].ToString().Equals("False") && bSynchro != null)
						bSynchro.Enabled = false;
					if (dr["ModDelTag"].ToString().Equals("False") && bDelTag != null)
						bDelTag.Enabled = false;
					if (dr["ModBootLoader"].ToString().Equals("False") && bBootloader != null)
						bBootloader.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				Log("DetectUserRights: " + ex.Message);
			}
		}

		private void Startup()
		{
}


		private delegate bool Find();

		public bool ModuleConnected()
		{
			return NewModuleConnected();
}

		private Boolean FindMyDevice()
		{
			return false;
}


		private void Shutdown()
		{
}

		private bool NewModuleConnected()
		{
			try { NewModuleConnection.Get("getdatas.api", 5000); return true; }
			catch (Exception ex) { Log(ex.Message); return false; }
		}

		private void CreateClearModesControls()
		{
			if (bClearModes != null)
				return;

			clearModesMenu = new ContextMenuStrip();
			clearModesMenu.Items.Add("Limpar modo planta", null, delegate { ClearNewModuleMode("ClearPlant", "modo planta"); });
			clearModesMenu.Items.Add("Limpar modo rota", null, delegate { ClearNewModuleMode("ClearRoutes", "modo rota"); });
			clearModesMenu.Items.Add("Limpar usuários", null, delegate { ClearNewModuleMode("ClearUsers", "usuários"); });

			bClearModes = new System.Windows.Forms.Button();
			bClearModes.Name = "bClearModes";
			bClearModes.Size = bDelTag.Size;
			bClearModes.Location = new System.Drawing.Point(bDelTag.Left, bDelTag.Bottom + 62);
			bClearModes.FlatStyle = bDelTag.FlatStyle;
			bClearModes.FlatAppearance.BorderSize = bDelTag.FlatAppearance.BorderSize;
			bClearModes.UseVisualStyleBackColor = true;
			bClearModes.Image = bDelTag.Image;
			bClearModes.BackgroundImage = bDelTag.BackgroundImage;
			bClearModes.BackgroundImageLayout = bDelTag.BackgroundImageLayout;
			bClearModes.Cursor = Cursors.Hand;
			bClearModes.Click += new EventHandler(bClearModes_Click);

			LClearModes = new System.Windows.Forms.Label();
			LClearModes.Name = "LClearModes";
			LClearModes.Text = "Limpeza do\r\nmódulo";
			LClearModes.AutoSize = false;
			LClearModes.Size = new Size(Math.Max(LDelTag.Width, 180), LDelTag.Height + 18);
			LClearModes.Location = new System.Drawing.Point(bClearModes.Left + (bClearModes.Width - LClearModes.Width) / 2, bClearModes.Bottom + 8);
			LClearModes.Font = LDelTag.Font;
			LClearModes.ForeColor = LDelTag.ForeColor;
			LClearModes.BackColor = LDelTag.BackColor;
			LClearModes.TextAlign = ContentAlignment.MiddleCenter;
			LClearModes.Cursor = Cursors.Hand;
			LClearModes.Click += new EventHandler(bClearModes_Click);

			this.Controls.Add(bClearModes);
			this.Controls.Add(LClearModes);
			bClearModes.BringToFront();
			LClearModes.BringToFront();
		}



        private Panel connectionPanel;
        private void CreateConnectionControls()
        {
            connectionPanel = new Panel { Name = "connectionPanel", BackColor = Color.FromArgb(241, 246, 251) };
            var mode = new ComboBox { Name = "connectionMode", DropDownStyle = ComboBoxStyle.DropDownList, Width = 105 };
            mode.Items.AddRange(new object[] { "Wi-Fi", "USB" });
            mode.SelectedIndex = NewModuleConnection.UseUsb ? 1 : 0;
            var ports = new ComboBox { Name = "usbPort", DropDownStyle = ComboBoxStyle.DropDownList, Width = 90 };
            var baud = new NumericUpDown { Name = "usbBaud", Minimum = 1200, Maximum = 3000000, Value = NewModuleConnection.BaudRate, Width = 95 };
            var refresh = new System.Windows.Forms.Button { Name = "refreshUsbPorts", Text = "Atualizar portas", FlatStyle = FlatStyle.Flat, BackColor = Color.White };
            var test = new System.Windows.Forms.Button { Name = "testModuleConnection", Text = "Testar conexão", FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(32, 105, 178), ForeColor = Color.White };
            var status = new System.Windows.Forms.Label { Name = "connectionStatus", AutoSize = false, ForeColor = Color.FromArgb(68, 86, 104) };
            System.Action update = delegate {
                NewModuleConnection.UseUsb = mode.SelectedIndex == 1;
                NewModuleConnection.PortName = ports.SelectedItem as string;
                NewModuleConnection.BaudRate = (int)baud.Value;
                ports.Enabled = baud.Enabled = refresh.Enabled = NewModuleConnection.UseUsb;
                status.Text = NewModuleConnection.UseUsb
                    ? (ports.SelectedItem == null ? "Selecione a porta USB do módulo." : "USB: " + ports.SelectedItem + "  |  Carga e descarga de dados")
                    : "Wi-Fi: " + NewModuleNetwork.Ip;
                ArrangeModuleActions();
            };
            System.Action reload = delegate {
                string selected = ports.SelectedItem as string ?? NewModuleConnection.PortName;
                ports.Items.Clear();
                try {
                    string[] names = System.IO.Ports.SerialPort.GetPortNames();
                    Array.Sort(names);
                    ports.Items.AddRange(names);
                    if (selected != null && ports.Items.Contains(selected)) ports.SelectedItem = selected;
                    else if (ports.Items.Count == 1) ports.SelectedIndex = 0;
                } catch (Exception ex) { status.Text = ex.Message; }
                update();
            };
            mode.SelectedIndexChanged += delegate { update(); };
            ports.SelectedIndexChanged += delegate { update(); };
            baud.ValueChanged += delegate { update(); };
            refresh.Click += delegate { reload(); };
            test.Click += delegate {
                connectionPanel.Enabled = false;
                status.Text = "Testando...";
                System.Threading.ThreadPool.QueueUserWorkItem(delegate {
                    string result;
                    try { NewModuleConnection.Get("getdatas.api?route", 5000); result = "Conexão OK"; }
                    catch (Exception ex) { result = "Falha: " + ex.Message; }
                    if (!IsDisposed && IsHandleCreated) {
                        try { BeginInvoke((MethodInvoker)delegate { status.Text = result; connectionPanel.Enabled = true; ArrangeModuleActions(); }); }
                        catch (InvalidOperationException) { }
                    }
                });
            };
            connectionPanel.Controls.AddRange(new Control[] {
                new System.Windows.Forms.Label { Name = "connectionHeading", Text = "Conexão com o módulo", AutoSize = false, Font = new System.Drawing.Font(Font, FontStyle.Bold) },
                new System.Windows.Forms.Label { Name = "modeCaption", Text = "Conexão", AutoSize = false }, mode,
                new System.Windows.Forms.Label { Name = "portCaption", Text = "Porta USB", AutoSize = false }, ports,
                new System.Windows.Forms.Label { Name = "baudCaption", Text = "Velocidade (baud)", AutoSize = false }, baud,
                refresh, test, status });
            Controls.Add(connectionPanel);
            reload();
        }


        private int ArrangeConnectionPanel(int top, int margin, float scale)
        {
            int padding = (int)Math.Ceiling(18 * scale);
            int gap = (int)Math.Ceiling(12 * scale);
            int width = Math.Max(240, ClientSize.Width - 2 * margin);
            int innerWidth = width - 2 * padding;
            int columns = innerWidth >= 720 * scale ? 5 : innerWidth >= 420 * scale ? 3 : 2;
            int cellWidth = (innerWidth - (columns - 1) * gap) / columns;
            int captionHeight = TextRenderer.MeasureText("Velocidade (baud)", connectionPanel.Font).Height + (int)Math.Ceiling(6 * scale);
            int fieldHeight = Math.Max((int)Math.Ceiling(30 * scale), connectionPanel.Controls["connectionMode"].PreferredSize.Height);
            int headingHeight = TextRenderer.MeasureText("Conexão com o módulo", connectionPanel.Controls["connectionHeading"].Font).Height + gap;
            var heading = connectionPanel.Controls["connectionHeading"];
            heading.SetBounds(padding, padding, innerWidth, headingHeight);
            string[] fieldNames = { "connectionMode", "usbPort", "usbBaud", "refreshUsbPorts", "testModuleConnection" };
            string[] captions = { "modeCaption", "portCaption", "baudCaption" };
            int rowHeight = captionHeight + fieldHeight + gap;
            for (int i = 0; i < fieldNames.Length; i++)
            {
                int x = padding + (i % columns) * (cellWidth + gap);
                int y = padding + headingHeight + (i / columns) * rowHeight;
                if (i < captions.Length)
                    connectionPanel.Controls[captions[i]].SetBounds(x, y, cellWidth, captionHeight);
                Control field = connectionPanel.Controls[fieldNames[i]];
                field.SetBounds(x, y + captionHeight, cellWidth, fieldHeight);
                var button = field as System.Windows.Forms.Button;
                if (button != null) { button.FlatAppearance.BorderSize = 1; button.FlatAppearance.BorderColor = Color.FromArgb(185, 201, 217); }
            }
            int rows = (fieldNames.Length + columns - 1) / columns;
            var status = connectionPanel.Controls["connectionStatus"];
            int statusTop = padding + headingHeight + rows * rowHeight;
            int statusHeight = Math.Max(captionHeight, TextRenderer.MeasureText(status.Text, status.Font,
                new Size(innerWidth, int.MaxValue), TextFormatFlags.WordBreak).Height + gap);
            status.SetBounds(padding, statusTop, innerWidth, statusHeight);
            // Explicit height avoids measuring AutoSize before WinForms has finished its layout pass.
            connectionPanel.SetBounds(margin, top, width, statusTop + statusHeight + padding);
            return connectionPanel.Bottom;
        }

		private bool arrangingModuleActions;

		private void ConfigureModuleActions()
		{
			// Remove these shortcuts only from the F8 module menu.
			foreach (Control control in new Control[] { bExcelImport, labelModeManu, bDelTag, LDelTag })
			{
				control.Visible = false;
				control.TabStop = false;
				Controls.Remove(control);
			}
			AutoScroll = true;
			Resize += delegate { ArrangeModuleActions(); };
            Shown += delegate { ArrangeModuleActions(); };
            FontChanged += delegate { ArrangeModuleActions(); };
			ArrangeModuleActions();
		}

		private void ArrangeModuleActions()
		{
			if (bClearModes == null || arrangingModuleActions)
				return;

			arrangingModuleActions = true;
			SuspendLayout();
			try
			{
				System.Windows.Forms.Button[] buttons = { bTrans, bLoadData, bSynchro, bBootloader, bClearModes };
				System.Windows.Forms.Label[] labels = { LTransfertdata, LLoadData, LSynchro, lMiseAJour, LClearModes };
				float scale = bTrans.Width / 136f;
				int margin = (int)Math.Ceiling(24 * scale);
				int gap = (int)Math.Ceiling(8 * scale);
				int cellWidth = (int)Math.Ceiling(216 * scale);
				int availableWidth = Math.Max(cellWidth, ClientSize.Width - 2 * margin);
				int columns = Math.Max(1, Math.Min(3, (availableWidth + margin) / (cellWidth + margin)));
				int buttonHeight = buttons.Max(button => button.Height);
				int labelHeight = Math.Max((int)Math.Ceiling(46 * scale),
					labels.Max(label => TextRenderer.MeasureText(label.Text, label.Font,
						new Size(cellWidth - (int)Math.Ceiling(8 * scale), int.MaxValue),
						TextFormatFlags.WordBreak).Height + (int)Math.Ceiling(8 * scale)));
				int rowHeight = buttonHeight + gap + labelHeight + margin;
				int top = Math.Max(LTitle.Bottom, pictureBox1.Bottom) + (int)Math.Ceiling(16 * scale);
                if (connectionPanel != null)
                    top = ArrangeConnectionPanel(top, margin, scale) + (int)Math.Ceiling(28 * scale);

				for (int i = 0; i < buttons.Length; i++)
				{
					int row = i / columns;
					int count = Math.Min(columns, buttons.Length - row * columns);
					int rowWidth = count * cellWidth + (count - 1) * margin;
					int left = Math.Max(margin, (ClientSize.Width - rowWidth) / 2) + (i % columns) * (cellWidth + margin);
					int y = top + row * rowHeight;
					buttons[i].Location = new System.Drawing.Point(left + (cellWidth - buttons[i].Width) / 2, y);
					buttons[i].TabIndex = i;
					labels[i].AutoSize = false;
					labels[i].AutoEllipsis = false;
					labels[i].Padding = new Padding((int)Math.Ceiling(4 * scale));
					labels[i].TextAlign = ContentAlignment.MiddleCenter;
					labels[i].Bounds = new System.Drawing.Rectangle(left, y + buttonHeight + gap, cellWidth, labelHeight);
				}
				int rows = (buttons.Length + columns - 1) / columns;
				AutoScrollMinSize = new Size(0, top + rows * rowHeight);
			}
			finally
			{
				ResumeLayout();
				arrangingModuleActions = false;
			}
		}

		private void bClearModes_Click(object sender, EventArgs e)
		{
			if (clearModesMenu != null && bClearModes != null)
				clearModesMenu.Show(bClearModes, new System.Drawing.Point(0, bClearModes.Height));
		}

		private async void ClearNewModuleMode(string command, string description)
		{
			DialogResult confirm = MessageBox.Show("Deseja limpar " + description + " do módulo novo?", RM.GetString("Information"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (confirm != DialogResult.Yes)
				return;

            if (command.Equals("ClearUsers", StringComparison.OrdinalIgnoreCase))
            {
                await ClearModuleUsersAsync();
                return;
            }

			try
			{
				if (!NewModuleConnected())
				{
					MessageBox.Show(RM.GetString("ModuleNotConnected") + " (" + NewModuleConnection.Description + ")", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				string response;
				bool apiDone = TryClearNewModuleApi(command, out response);
				if (!apiDone)
				{
					if (command.Equals("ClearPlant", StringComparison.OrdinalIgnoreCase))
					{
						MessageBox.Show("O firmware carregado ainda não possui clearplant.api ativo. Atualize o firmware antes de limpar modo planta.", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					response = NewModuleCommand(command, 9000, 60000);
				}

				if (NewModuleCommandDone(response, command))
					MessageBox.Show("Limpeza de " + description + " concluída.", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
				else
					MessageBox.Show("Falha ao limpar " + description + ".\r\n" + response, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao limpar " + description + ": " + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

        private async Task ClearModuleUsersAsync()
        {
            bool wasEnabled = Enabled;
            Cursor previousCursor = Cursor;
            var progress = new Progress<string>(delegate(string message) {
                if (IsDisposed) return;
                if (connectionPanel != null) connectionPanel.Controls["connectionStatus"].Text = message;
                ArrangeModuleActions();
            });
            Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                var request = NewModuleConnection.CreateUserCleanupRequest();
                await Task.Run(delegate {
                    return NewModuleClearUsers.Execute(request, delegate { Thread.Sleep(1000); }, ((IProgress<string>)progress).Report);
                });
                if (!IsDisposed) MessageBox.Show(this, "Limpeza completa de usuários confirmada. Cadastro vazio conferido.", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) MessageBox.Show(this, "Erro ao limpar usuários: " + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) { Enabled = wasEnabled; Cursor = previousCursor; }
            }
        }

		private bool TryClearNewModuleApi(string command, out string response)
		{
			response = string.Empty;
            if (command.Equals("ClearUsers", StringComparison.OrdinalIgnoreCase))
            {
                response = NewModuleClearUsers.Execute(NewModuleConnection.CreateUserCleanupRequest());
                return NewModuleCommandDone(response, command);
            }
			string relativePath = string.Empty;
			if (command.Equals("ClearRoutes", StringComparison.OrdinalIgnoreCase))
				relativePath = "clearroute.api";
			else if (command.Equals("ClearPlant", StringComparison.OrdinalIgnoreCase))
				relativePath = "clearplant.api";

			if (string.IsNullOrEmpty(relativePath))
				return false;

			try
			{
				response = NewModuleGetApi(relativePath, 90000);
				return NewModuleCommandDone(response, command);
			}
			catch (Exception ex)
			{
				Log("TryClearNewModuleApi " + relativePath + ": " + ex.Message);
				return false;
			}
		}
		private bool NewModuleCommandDone(string response, string command)
		{
			if (string.IsNullOrEmpty(response) || string.IsNullOrEmpty(command))
				return false;

			string compact = response.Replace(" ", string.Empty).Replace("\r", string.Empty).Replace("\n", string.Empty).Replace("	", string.Empty);
			return compact.IndexOf("\"" + command + "\":\"Done\"", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		private bool NewModuleResultIs(string response, string key, string value)
		{
			if (string.IsNullOrEmpty(response) || string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
				return false;

			string compact = response.Replace(" ", string.Empty).Replace("\r", string.Empty).Replace("\n", string.Empty).Replace("	", string.Empty);
			return compact.IndexOf("\"" + key + "\":\"" + value + "\"", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		private bool IsNewModuleTagResponse(string response)
		{
			return NewModuleResultIs(response, "Tag", "Detected") ||
				NewModuleResultIs(response, "Tag", "Wrong") ||
				NewModuleResultIs(response, "Tag", "NotDetected") ||
				NewModuleResultIs(response, "Tag", "Fail") ||
				NewModuleResultIs(response, "Tag", "Error");
		}
		private string NewModuleGetApi(string relativePath, int timeoutMs)
		{
			using (StringReader reader = new StringReader(NewModuleConnection.Get(relativePath, timeoutMs)))
			{
				return reader.ReadToEnd();
			}
		}


		private string ReadNewModuleTagBeforeErase(out bool detected)
		{
			detected = false;
			string lastResponse = string.Empty;

			for (int attempt = 0; attempt < 3; attempt++)
			{
				try
				{
					lastResponse = NewModuleGetApi("readtag.api", 7000);
					if (!IsNewModuleTagResponse(lastResponse))
						lastResponse = NewModuleGetApi("tag.api", 3000);
				}
				catch
				{
					lastResponse = NewModuleGetApi("tag.api", 3000);
				}

				if (NewModuleResultIs(lastResponse, "Tag", "Detected") || NewModuleResultIs(lastResponse, "Tag", "Wrong"))
				{
					detected = true;
					return lastResponse;
				}

				if (NewModuleResultIs(lastResponse, "Tag", "Fail"))
					return lastResponse;

				Thread.Sleep(300);
			}

			return lastResponse;
		}
		private string FormatNewModuleTagResponse(string response)
		{
			if (string.IsNullOrWhiteSpace(response))
				return "Resposta vazia do modulo.";

			try
			{
				JavaScriptSerializer serializer = new JavaScriptSerializer();
				object data = serializer.DeserializeObject(response);
				StringBuilder sb = new StringBuilder();
				AppendNewModuleJsonValue(sb, string.Empty, data, 0);
				if (sb.Length > 0)
					return sb.ToString();
			}
			catch
			{
			}

			return response.Length > 1200 ? response.Substring(0, 1200) + "..." : response;
		}

		private void AppendNewModuleJsonValue(StringBuilder sb, string prefix, object value, int depth)
		{
			if (depth > 4 || value == null)
				return;

			Dictionary<string, object> dict = value as Dictionary<string, object>;
			if (dict != null)
			{
				foreach (KeyValuePair<string, object> item in dict)
				{
					string key = string.IsNullOrEmpty(prefix) ? item.Key : prefix + "." + item.Key;
					AppendNewModuleJsonValue(sb, key, item.Value, depth + 1);
				}
				return;
			}

			ArrayList list = value as ArrayList;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
					AppendNewModuleJsonValue(sb, prefix + "[" + i.ToString(CultureInfo.InvariantCulture) + "]", list[i], depth + 1);
				return;
			}

			if (sb.Length < 1600)
				sb.AppendLine((string.IsNullOrEmpty(prefix) ? "Valor" : prefix) + ": " + value.ToString());
		}
		private string NewModuleCommand(string command, int id)
		{
			return NewModuleCommand(command, id, 10000);
		}

		private string NewModuleCommand(string command, int id, int timeoutMs)
		{
			NewModuleConnection.RequireWifiRpc();
			string body = "{\"jsonrpc\":\"2.0.0\",\"method\":\"command\",\"params\":[\"" + command + "\"],\"id\":" + id.ToString(CultureInfo.InvariantCulture) + "}";
			byte[] data = Encoding.UTF8.GetBytes(body);
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(NEW_MODULE_RPC_URL);
			request.Method = "POST";
			request.ContentType = "application/json";
			request.ProtocolVersion = HttpVersion.Version10;
			request.KeepAlive = false;
			request.Timeout = timeoutMs;
			request.ReadWriteTimeout = timeoutMs;
			request.ContentLength = data.Length;

			using (Stream stream = request.GetRequestStream())
			{
				stream.Write(data, 0, data.Length);
			}

			using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
			using (Stream responseStream = response.GetResponseStream())
			using (StreamReader reader = new StreamReader(responseStream, Encoding.UTF8))
			{
				return reader.ReadToEnd();
			}
		}
		private void ChoixActionModule_FormClosing(object sender, FormClosingEventArgs e)
		{
			FenPrincipal.ListFen.Remove("IndexModule");
		}


		private void button1_Click(object sender, EventArgs e)
		{
			if (NewModuleConnected().Equals(true))
			{
				DataRead d = new DataRead(Fen);
				d.Show();
			}
			else
				MessageBox.Show(RM.GetString("ModuleNotConnected") + " (" + NewModuleConnection.Description + ")", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);

		}

				private void button4_Click(object sender, EventArgs e)
		{
			if (!NewModuleConnected())
			{
				MessageBox.Show(RM.GetString("ModuleNotConnected") + " (" + NewModuleConnection.Description + ")", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			MessageBox.Show("Sincronização antiga removida. O módulo novo deve ser sincronizado por API/firmware próprio.", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		private void ResetModule()
		{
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
}

		private void ReadPaquet2()
		{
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
					MessageBox.Show(RM.GetString("SynchDone"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
					MessageBox.Show(RM.GetString("SynchError"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			return check;
		}
		#endregion

				private void button5_Click(object sender, EventArgs e)
		{
			// Apagamento de tag no módulo novo via IP/HTTP.
			try
			{
				if (!NewModuleConnected())
				{
					MessageBox.Show(RM.GetString("ModuleNotConnected") + " (" + NewModuleConnection.Description + ")", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				bool eraseConfirmed = false;
				while (!eraseConfirmed)
				{
					bool tagDetected;
					string tagResponse = ReadNewModuleTagBeforeErase(out tagDetected);
					string tagInfo = FormatNewModuleTagResponse(tagResponse);
					if (tagDetected)
					{
						DialogResult confirmDetected = MessageBox.Show(
							"Dados lidos da tag:\r\n\r\n" + tagInfo + "\r\n\r\nDeseja realmente apagar esta tag?",
							RM.GetString("Information"),
							MessageBoxButtons.YesNo,
							MessageBoxIcon.Warning);
						if (confirmDetected != DialogResult.Yes)
							return;
						eraseConfirmed = true;
					}
					else
					{
						DialogResult confirmNotDetected = MessageBox.Show(
							"O modulo respondeu que nao detectou a tag em readtag.api/tag.api.\r\n\r\nResposta do modulo:\r\n" + tagInfo + "\r\n\r\nYes = apagar mesmo assim\r\nNo = tentar ler novamente\r\nCancel = cancelar",
							RM.GetString("Information"),
							MessageBoxButtons.YesNoCancel,
							MessageBoxIcon.Warning);
						if (confirmNotDetected == DialogResult.Yes)
							eraseConfirmed = true;
						else if (confirmNotDetected == DialogResult.No)
							continue;
						else
							return;
					}
				}

				string response = NewModuleGetApi("erasetag.api", 15000);
				if (NewModuleResultIs(response, "EraseTag", "Started") || NewModuleResultIs(response, "EraseTag", "Done"))
					MessageBox.Show(RM.GetString("DelTagDone"), RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
				else
					MessageBox.Show("Falha ao apagar tag no módulo novo.\r\n" + response, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao apagar tag no módulo novo: " + ex.Message, RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Error);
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
			MessageBox.Show("Calibração antiga removida para o módulo novo. Use a aba de configuração do módulo e as APIs por IP.", RM.GetString("Information"), MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
private void bBootloader_Click(object sender, EventArgs e)
		{
            if (NewModuleConnection.UseUsb) { MessageBox.Show("A atualização do firmware usa Wi-Fi. Selecione Wi-Fi no F8."); return; }
			//if (FenPrincipal.listFen.Contains("Bootloader"))
			//{//MessageBox.Show(RM.GetString("WindowExist"), RM.GetString("Information"));
			//    Fen.FenBootLoader.Focus();
			//}
			//else
			//{
			Fen.FenBootLoader = new Bootloader(Fen);
			Fen.FenBootLoader.MdiParent = Fen;
			Fen.FenBootLoader.WindowState = FormWindowState.Maximized;
			Fen.FenBootLoader.Show();
			FenPrincipal.listFen.Add("Bootloader");
			//}
		}



		private void bExcelImport_Click(object sender, EventArgs e)
		{
			Fen.FenReportManu = new ReportManuAssociation(Fen);
			Fen.FenReportManu.MdiParent = Fen;
			Fen.FenReportManu.WindowState = FormWindowState.Maximized;
			Fen.FenReportManu.Show();
			FenPrincipal.listFen.Add("ReportManuAssociation");
		}	}
}














