using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Web.Script.Serialization;

namespace Project_Mint
{
    // The firmware accepts the API path and query verbatim, terminated by CRLF.
    internal static class NewModuleConnection
    {
        private static readonly object Sync = new object();
        public static bool UseUsb { get; set; }
        public static string PortName { get; set; }
        public static int BaudRate { get; set; } = 115200;
        public static string Description { get { return UseUsb ? "USB (" + (PortName ?? "selecione a porta") + ")" : NewModuleNetwork.Ip; } }

        public static string Get(string relativePath, int timeoutMs)
        {
            return GetCore(relativePath, timeoutMs, UseUsb, PortName, BaudRate, NewModuleNetwork.BaseUrl, true);
        }

        public static Func<string, int, string> CreateUserCleanupRequest()
        {
            if (UseUsb)
                throw new NotSupportedException("A limpeza completa de usuários está disponível por Wi-Fi. Selecione Wi-Fi no F8 para limpar a memória do módulo.");
            // Keep the same device throughout the cleanup, even if UI settings change.
            string url = NewModuleNetwork.BaseUrl;
            Uri endpoint = new Uri(url + "rpc.api");
            return delegate(string command, int timeoutMs) {
                if (command == "ClearUsers") return SendUserCleanupCommand(endpoint, timeoutMs);
                if (command == "users.api") return GetCore(command, timeoutMs, false, null, 0, url, true);
                throw new ArgumentException("Comando fora da limpeza completa de usuários.");
            };
        }

        private static string SendUserCleanupCommand(Uri endpoint, int timeoutMs)
        {
            if (timeoutMs <= 0) throw new ArgumentOutOfRangeException("timeoutMs");
            const string body = "{\"jsonrpc\":\"2.0.0\",\"method\":\"command\",\"params\":[\"ClearUsers\"],\"id\":9000}";
            string headers = "POST " + endpoint.PathAndQuery + " HTTP/1.0\r\nHost: " + endpoint.Authority +
                "\r\nContent-Type: application/json\r\nContent-Length: " + Encoding.UTF8.GetByteCount(body) +
                "\r\nConnection: close\r\n\r\n";
            lock (Sync)
            using (TcpClient client = new TcpClient())
            {
                Stopwatch clock = Stopwatch.StartNew();
                IAsyncResult pending = client.BeginConnect(endpoint.Host, endpoint.Port, null, null);
                using (var ready = pending.AsyncWaitHandle)
                    if (!ready.WaitOne(timeoutMs)) throw new TimeoutException("O módulo não respondeu à conexão para limpar usuários.");
                client.EndConnect(pending);
                using (NetworkStream stream = client.GetStream())
                using (MemoryStream response = new MemoryStream())
                {
                    byte[] data = Encoding.UTF8.GetBytes(headers + body);
                    stream.WriteTimeout = Math.Max(1, timeoutMs - (int)clock.ElapsedMilliseconds);
                    stream.Write(data, 0, data.Length);
                    byte[] buffer = new byte[4096];
                    while (true)
                    {
                        int remaining = timeoutMs - (int)clock.ElapsedMilliseconds;
                        if (remaining <= 0) throw new TimeoutException("O módulo não concluiu a resposta de ClearUsers. Confira o estado antes de repetir a limpeza.");
                        stream.ReadTimeout = remaining;
                        int read = stream.Read(buffer, 0, buffer.Length);
                        if (read == 0) break;
                        response.Write(buffer, 0, read);
                        if (response.Length > 16 * 1024 * 1024)
                            throw new InvalidDataException("Resposta da limpeza excedeu o limite de 16 MB.");
                    }
                    string text = Encoding.UTF8.GetString(response.ToArray());
                    int headerEnd = text.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                    int lineEnd = text.IndexOf("\r\n", StringComparison.Ordinal);
                    if (headerEnd < 0 || lineEnd < 0)
                        throw new InvalidDataException("Resposta HTTP incompleta de ClearUsers.");
                    string[] status = text.Substring(0, lineEnd).Split(' ');
                    int code;
                    if (status.Length < 2 || !status[0].StartsWith("HTTP/", StringComparison.Ordinal) ||
                        !int.TryParse(status[1], out code) || code < 200 || code >= 300)
                        throw new InvalidDataException("O módulo recusou a limpeza: " + text.Substring(0, lineEnd));
                    string json = text.Substring(headerEnd + 4);
                    new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 }.DeserializeObject(json);
                    return json;
                }
            }
        }

        private static string GetCore(string relativePath, int timeoutMs, bool useUsb, string portName, int baudRate, string baseUrl, bool validateJson)
        {
            if (string.IsNullOrEmpty(relativePath) || relativePath.Contains("\r") || relativePath.Contains("\n"))
                throw new ArgumentException("Comando do módulo inválido.");
            // Only one outstanding request: serial replies have no request identifier.
            lock (Sync)
            {
                if (useUsb)
                {
                    if (string.IsNullOrWhiteSpace(portName))
                        throw new InvalidOperationException("Selecione a porta USB do módulo no F8.");
                    using (SerialPort port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One))
                    {
                        port.Encoding = new UTF8Encoding(false);
                        port.Handshake = Handshake.None;
                        port.ReadTimeout = timeoutMs;
                        port.WriteTimeout = timeoutMs;
                        // Do not toggle DTR/RTS: these lines can reset some devices.
                        port.Open();
                        port.DiscardInBuffer();
                        port.Write(relativePath + "\r\n");
                        return ReadJson(port, timeoutMs, validateJson);
                    }
                }
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(baseUrl + relativePath);
                request.Method = "GET";
                request.ProtocolVersion = HttpVersion.Version10;
                request.KeepAlive = false;
                request.Timeout = timeoutMs;
                request.ReadWriteTimeout = timeoutMs;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    return reader.ReadToEnd();
            }
        }

        private static string ReadJson(SerialPort port, int timeoutMs, bool validateJson)
        {
            Stopwatch clock = Stopwatch.StartNew();
            StringBuilder json = new StringBuilder();
            int depth = 0;
            bool inString = false, escaped = false;
            while (clock.ElapsedMilliseconds < timeoutMs)
            {
                port.ReadTimeout = Math.Max(1, timeoutMs - (int)clock.ElapsedMilliseconds);
                int value;
                try { value = port.ReadChar(); }
                catch (TimeoutException) { break; }
                char c = (char)value;
                if (json.Length == 0 && c != '{') continue;
                json.Append(c);
                if (json.Length > 16 * 1024 * 1024)
                    throw new InvalidDataException("Resposta USB excedeu o limite de 16 MB.");
                if (inString)
                {
                    if (escaped) escaped = false;
                    else if (c == '\\') escaped = true;
                    else if (c == '"') inString = false;
                }
                else if (c == '"') inString = true;
                else if (c == '{' || c == '[') depth++;
                else if (c == '}' || c == ']') depth--;
                if (depth == 0)
                {
                    string text = json.ToString();
                    if (validateJson)
                    {
                        JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 };
                        serializer.DeserializeObject(text);
                    }
                    return text;
                }
            }
            throw new TimeoutException("O módulo não enviou uma resposta JSON completa pela USB dentro do prazo.");
        }

        public static void RequireWifiRpc()
        {
            if (UseUsb)
                throw new NotSupportedException("Esta operação usa POST rpc.api. O formato serial desse comando ainda não foi especificado; use Wi-Fi para esta operação.");
        }
    }
}
