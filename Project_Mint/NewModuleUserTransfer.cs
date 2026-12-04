using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Diagnostics;
using System.IO;
using System.Web.Script.Serialization;

namespace Project_Mint
{
    internal static class NewModuleUserTransfer
    {
        public static void Send(IList<KeyValuePair<string, string>> users, Func<string, int, string> request, Action pause, Action confirmationPause, Action<string> progress = null)
        {
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var user in users)
                if (string.IsNullOrWhiteSpace(user.Key) || !unique.Add(user.Key))
                    throw new InvalidOperationException("Há lubrificadores com identificador vazio ou duplicado. Corrija o cadastro antes de transferir.");

            var received = ReadUsers(request("users.api", 15000));
            // Preserve every identifier present initially and every newly confirmed user.
            var required = new HashSet<string>(received, StringComparer.OrdinalIgnoreCase);
            int confirmed = 0;
            foreach (var user in users)
            {
                Report(progress, "Lubrificadores " + (confirmed + 1) + "/" + users.Count + ": " + user.Value);
                if (received.Contains(user.Key)) { confirmed++; continue; }
                string command = "user.api?name=" + Uri.EscapeDataString(user.Value ?? string.Empty) +
                    "&uuid=" + Uri.EscapeDataString(user.Key) + "&password=";
                try
                {
                    var result = Result(request(command, 15000));
                    object state;
                    if (!result.TryGetValue("User", out state) || !string.Equals(Convert.ToString(state, CultureInfo.InvariantCulture), "Done", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("O módulo não confirmou o envio: " + new JavaScriptSerializer().Serialize(result));
                    pause();
                    // Do not send the next user until this user and all previous ones are listed.
                    received = WaitForUser(user, required, request, confirmationPause);
                    required.Add(user.Key);
                    confirmed++;
                    Report(progress, "Lubrificadores confirmados: " + confirmed + "/" + users.Count);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Falha ao confirmar o lubrificador '" + user.Value + "' (" + user.Key + "). Confirmados " + confirmed + " de " + users.Count +
                        ". O próximo usuário não foi enviado. A rota não foi transferida. " + ex.Message, ex);
                }
            }

            // Also verify the case where all users were already present when the operation began.
            var final = ReadUsers(request("users.api", 15000));
            foreach (string id in required)
                if (!final.Contains(id))
                    throw new InvalidOperationException("O lubrificador " + id + " desapareceu da lista na confirmação final. A rota não foi transferida.");
            Report(progress, "Todos os lubrificadores confirmados: " + confirmed + "/" + users.Count);
        }

        private static HashSet<string> WaitForUser(KeyValuePair<string, string> user, HashSet<string> previous, Func<string, int, string> request, Action wait)
        {
            Stopwatch clock = Stopwatch.StartNew();
            HashSet<string> listed = null;
            for (int attempt = 0; attempt < 30 && clock.ElapsedMilliseconds < 60000; attempt++)
            {
                wait();
                int remaining = 60000 - (int)clock.ElapsedMilliseconds;
                if (remaining <= 0) break;
                listed = ReadUsers(request("users.api", Math.Min(15000, remaining)));
                bool previousPresent = true;
                foreach (string id in previous) if (!listed.Contains(id)) previousPresent = false;
                if (listed.Contains(user.Key) && previousPresent) return listed;
            }
            if (listed != null)
                foreach (string id in previous)
                    if (!listed.Contains(id))
                        throw new InvalidOperationException("O módulo deixou de listar o lubrificador já confirmado " + id + " após o envio de " + user.Value + ". Nenhum reenvio automático foi realizado.");
            throw new TimeoutException("O módulo respondeu Done, mas não confirmou a presença de " + user.Value + " na lista. Aguarde o processamento antes de tentar novamente.");
        }

        private static void Report(Action<string> progress, string message)
        {
            if (progress != null) progress(message);
        }

        private static HashSet<string> ReadUsers(string text)
        {
            var listed = Result(text);
            object rawRows, rawCount;
            if (!listed.TryGetValue("Users", out rawRows) || !listed.TryGetValue("UserQtd", out rawCount))
                throw new InvalidDataException("Não foi possível conferir os lubrificadores recebidos pelo módulo.");
            var rows = rawRows as IList;
            if (rows == null || Convert.ToInt32(rawCount, CultureInfo.InvariantCulture) != rows.Count)
                throw new InvalidDataException("O módulo retornou uma lista de lubrificadores incompleta.");
            var received = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (object item in rows)
            {
                var row = item as IList;
                if (row == null || row.Count < 2 || row[1] == null)
                    throw new InvalidDataException("O módulo retornou um lubrificador sem identificador.");
                string id = Convert.ToString(row[1], CultureInfo.InvariantCulture);
                if (string.IsNullOrWhiteSpace(id) || !received.Add(id))
                    throw new InvalidDataException("O módulo retornou identificadores vazios ou usuários duplicados. Use Limpar usuários por Wi-Fi antes de transferir novamente.");
            }
            return received;
        }

        private static Dictionary<string, object> Result(string text)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 };
            var response = serializer.Deserialize<Dictionary<string, object>>(text);
            object raw;
            var result = response != null && response.TryGetValue("result", out raw) ? raw as Dictionary<string, object> : null;
            if (result == null) throw new InvalidDataException("Resposta inválida do módulo.");
            return result;
        }
    }
}
