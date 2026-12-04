using System;
using System.IO;
using System.Net;

namespace Project_Mint
{
    internal static class NewModuleNetwork
    {
        private const string DefaultIp = "192.168.25.33";
        private static readonly string ConfigDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Project_Mint");
        private static readonly string ConfigPath = Path.Combine(ConfigDirectory, "new-module-ip.txt");
        private static string moduleIp;

        public static string Ip
        {
            get
            {
                if (string.IsNullOrWhiteSpace(moduleIp))
                    moduleIp = LoadIp();
                return moduleIp;
            }
            set
            {
                string normalized = NormalizeIp(value);
                moduleIp = normalized;
                SaveIp(normalized);
            }
        }

        public static string BaseUrl
        {
            get { return "http://" + Ip + "/"; }
        }

        public static string RpcUrl
        {
            get { return BaseUrl + "rpc.api"; }
        }

        public static string OtaUrl
        {
            get { return BaseUrl + "ota.api"; }
        }

        public static bool IsValidIp(string value)
        {
            IPAddress address;
            return IPAddress.TryParse((value ?? string.Empty).Trim(), out address);
        }

        public static bool TestConnection(int timeoutMs)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(BaseUrl + "getdatas.api");
            request.Method = "GET";
            request.KeepAlive = false;
            request.ProtocolVersion = HttpVersion.Version10;
            request.Timeout = timeoutMs;
            request.ReadWriteTimeout = timeoutMs;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                return response.StatusCode == HttpStatusCode.OK;
            }
        }

        private static string LoadIp()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string saved = File.ReadAllText(ConfigPath).Trim();
                    if (IsValidIp(saved))
                        return saved;
                }
            }
            catch { }

            return DefaultIp;
        }

        private static void SaveIp(string ip)
        {
            try
            {
                if (!Directory.Exists(ConfigDirectory))
                    Directory.CreateDirectory(ConfigDirectory);
                File.WriteAllText(ConfigPath, ip);
            }
            catch { }
        }

        private static string NormalizeIp(string value)
        {
            string ip = (value ?? string.Empty).Trim();
            if (!IsValidIp(ip))
                throw new ArgumentException("IP do módulo inválido.");
            return ip;
        }
    }
}

