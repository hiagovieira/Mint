using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace Project_Mint
{
    internal static class NewModuleClearUsers
    {
        public static string Execute(Func<string, int, string> request)
        {
            return Execute(request, delegate { System.Threading.Thread.Sleep(1000); }, null);
        }

        public static string Execute(Func<string, int, string> request, Action wait, Action<string> progress)
        {
            Report(progress, "Enviando limpeza completa de usuários...");
            // A zero count can be only a RAM state. Always issue the persistent cleanup,
            // even when users.api is already empty. Never substitute individual deletions.
            string reply = request("ClearUsers", 60000);
            object state;
            if (!Result(reply).TryGetValue("ClearUsers", out state) ||
                !string.Equals(Convert.ToString(state, CultureInfo.InvariantCulture), "Done", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("O módulo não confirmou ClearUsers. " + reply);

            Report(progress, "Limpeza aceita. Conferindo cadastro vazio...");
            Stopwatch clock = Stopwatch.StartNew();
            int emptyReads = 0;
            for (int attempt = 0; attempt < 30 && clock.ElapsedMilliseconds < 60000; attempt++)
            {
                wait();
                int remaining = 60000 - (int)clock.ElapsedMilliseconds;
                if (remaining <= 0) break;
                bool empty = IsEmpty(request("users.api", Math.Min(15000, remaining)));
                emptyReads = empty ? emptyReads + 1 : 0;
                if (emptyReads == 2)
                {
                    Report(progress, "Limpeza completa confirmada. Cadastro vazio conferido.");
                    return reply;
                }
            }
            throw new TimeoutException("ClearUsers foi aceito, mas a lista não permaneceu vazia em duas consultas. A limpeza não será reenviada automaticamente.");
        }

        private static bool IsEmpty(string text)
        {
            var result = Result(text);
            object rawRows, rawCount;
            int count;
            if (!result.TryGetValue("Users", out rawRows) || !result.TryGetValue("UserQtd", out rawCount) ||
                !(rawRows is IList) || !int.TryParse(Convert.ToString(rawCount, CultureInfo.InvariantCulture), NumberStyles.None, CultureInfo.InvariantCulture, out count))
                throw new InvalidDataException("Não foi possível confirmar Users e UserQtd após ClearUsers. Nenhum reenvio automático foi realizado.");
            return count == 0 && ((IList)rawRows).Count == 0;
        }

        private static Dictionary<string, object> Result(string text)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 };
            var response = serializer.Deserialize<Dictionary<string, object>>(text);
            object value;
            var result = response != null && response.TryGetValue("result", out value) ? value as Dictionary<string, object> : null;
            if (result == null) throw new InvalidDataException("Resposta inválida do módulo.");
            return result;
        }

        private static void Report(Action<string> progress, string text)
        {
            if (progress != null) progress(text);
        }
    }
}
