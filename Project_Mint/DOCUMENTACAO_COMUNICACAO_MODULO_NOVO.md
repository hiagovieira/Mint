# Documentacao de manutencao - comunicacao do sistema MINT com o modulo novo

Este documento descreve somente o lado do sistema MINT, ou seja, o codigo C# responsavel por configurar IP, testar conexao, transferir dados para o modulo novo, descarregar registros, limpar dados, apagar tags e atualizar firmware por OTA.

A conexao antiga por HID/WinUSB foi removida do projeto. A comunicacao ativa com o modulo novo e feita por HTTP no IP configurado.

## Visao geral

O sistema conversa com o modulo novo usando HTTP na porta 80. O IP padrao atual e `192.168.25.33`, mas pode ser alterado pela tela de configuracao do modulo.

Endpoints usados pelo sistema:

- `GET /getdatas.api`: teste de conexao e leitura de dados base do modulo.
- `GET /getdatas.api?route`: leitura das rotas configuradas no modulo.
- `GET /getdatas.api?registers`: descarga dos registros de lubrificacao quando o firmware disponibiliza essa rota.
- `POST /rpc.api`: comandos JSON-RPC e insercao de cadastros.
- `GET /route.api?uuid=...`: inclusao de rota ponto a ponto.
- `GET /tag.api`: verificacao/leitura de tag antes de gravar.
- `GET /erasetag.api`: apagar tag pelo modulo.
- `POST /ota.api`: envio de arquivo `.bin.ota` para atualizacao do firmware.
- `POST /rpc.api` com comando de reboot: reinicio apos OTA, quando aplicavel.

O sistema envia os dados um a um. Nao deve haver envio em lote, porque o modulo mostrou comportamento instavel/reinicio quando recebe muitas operacoes em sequencia sem pausa.

## Arquivos principais

### `NewModuleNetwork.cs`

Centraliza IP e URLs do modulo novo.

Funcoes/propriedades:

- `Ip`: propriedade global do IP do modulo. Carrega de arquivo local e salva quando alterado.
- `BaseUrl`: monta `http://{Ip}/`.
- `RpcUrl`: monta `http://{Ip}/rpc.api`.
- `OtaUrl`: monta `http://{Ip}/ota.api`.
- `IsValidIp(string value)`: valida se o texto informado e um IP valido.
- `TestConnection(int timeoutMs)`: testa conexao com `GET /getdatas.api` usando HTTP/1.0 e `KeepAlive = false`.
- `LoadIp()`: carrega o IP salvo em `%AppData%\Project_Mint\new-module-ip.txt`; se nao existir, usa `192.168.25.33`.
- `SaveIp(string ip)`: salva o IP configurado no arquivo local.
- `NormalizeIp(string value)`: limpa espacos e rejeita IP invalido.

Ponto de manutencao: qualquer mudanca de IP padrao, porta ou caminho base deve ser feita primeiro aqui.

### `Configurations.cs`

Contem a interface de configuracao do modulo na aba de planta.

Funcoes ligadas ao modulo novo:

- `CreateNewModuleIpControls()`: cria os controles visuais para informar o IP do modulo novo.
- `TryApplyNewModuleIpFromText()`: valida o IP digitado e atualiza `NewModuleNetwork.Ip`.
- `txtNewModuleIp_Leave(...)`: aplica o IP quando o campo perde foco.
- `bDetectNewModuleIp_Click(...)`: testa a conexao usando `NewModuleNetwork.TestConnection(...)`.
- `NewModuleConnected()`: faz teste HTTP em `GET /getdatas.api`.
- `CheckSerialNumber(int num)`: valida numero de serie do modulo. Atualmente o numero esperado do modulo novo esta definido em `NEW_MODULE_SERIAL = 2606282`.
- `NormalizeLubricatorRfid(string value)`: normaliza RFID de lubrificador no cadastro.
- `IsNewModuleRfid(string value)`: verifica se um valor parece RFID valido para o modulo novo.

Ponto de manutencao: se o equipamento passar a expor uma API propria para numero de serie, a deteccao deve ser ajustada aqui, mantendo `NewModuleNetwork` como origem do IP.

### `TransfertData.cs`

Arquivo principal de carregamento de dados do sistema para o modulo novo.

Fluxo principal:

- `TransfertNewModule()`: orquestra a transferencia completa para o modulo novo.
  1. Verifica conexao com `NewModuleConnected()`.
  2. Envia usuarios com `SendNewModuleUsers()`.
  3. Envia dados base selecionados com `SendNewModuleSelectedBaseData()`.
  4. Envia rota com `SendNewModuleRoute()`.
  5. Atualiza data/status de transferencia com `UpdateNewModuleTransferDate()`.

Conexao:

- `NewModuleConnected()`: testa `GET /tag.api`. Usado antes de transferir.
- `EnsureNewModuleStillConnected(string step)`: valida se o modulo continua respondendo entre etapas.
- `NewModuleRequestDelay()`: pausa entre requisicoes para evitar reinicio/travamento do modulo.
- `NewModuleLog(string text)`: registra envio e resposta de `rpc.api` para diagnostico.

Envio de usuarios:

- `SendNewModuleUsers()`: percorre os lubrificadores/usuarios do sistema e envia cada um ao modulo.
- `NewModuleUserId(DataRow row)`: define o identificador do usuario enviado ao modulo. Se houver RFID valido no banco, usa esse valor; se nao houver, gera um identificador automatico.
- `GenerateNewModuleUserRfid(object id)`: gera RFID automatico para usuarios sem RFID valido.
- `TryInsertNewModuleUserApi(string name, string uuid, string password)`: envia o usuario por JSON-RPC.

Formato enviado para usuario:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "User": ["Nome", "UUID ou RFID gerado", "Senha"]
  },
  "id": 4001
}
```

Observacao importante: no protocolo atual do sistema, o segundo campo do `User` e tratado como identificador principal do usuario no modulo. O sistema tenta usar o RFID do cadastro quando ele e valido.

Envio dos dados base:

- `SendNewModuleSelectedBaseData()`: envia somente os dados necessarios aos pontos selecionados na tela de transferencia. Esta e a rotina usada no fluxo atual para reduzir volume de dados e diminuir risco de reinicio.
- `SendNewModuleBaseData()`: rotina alternativa para envio mais amplo da base. Deve ser usada com cuidado porque envia mais cadastros.
- `FindNewModuleRow(DataTable table, object id, params string[] names)`: procura linhas auxiliares nas tabelas do DataSet.

Ordem de envio dos cadastros base:

1. `Plant`
2. `Lubrificant`
3. `Machine`
4. `Component`
5. `LubrificationPoint`
6. `Route`

Essa ordem precisa ser mantida porque os registros dependem uns dos outros. Por exemplo, `Machine` referencia `Plant`; `Component` referencia `Machine`; `LubrificationPoint` referencia `Lubrificant` e `Component`.

Formatos enviados por `InsertNewModule(...)`:

```json
{ "Plant": ["Nome da planta", "UUID da planta"] }
```

```json
{ "Lubrificant": ["Nome do lubrificante", "UUID do lubrificante", 1.0, 0] }
```

```json
{ "Machine": ["Nome da maquina", "UUID da maquina", "UUID da planta"] }
```

```json
{ "Component": ["Nome do componente", "UUID do componente", "UUID da maquina"] }
```

```json
{ "LubrificationPoint": ["Nome do ponto", "UUID do ponto", "UUID do lubrificante", "UUID do componente", quantidade, pressao] }
```

Envio da rota:

- `SendNewModuleRoute()`: percorre os pontos selecionados e envia uma rota por vez.
- `InsertNewModuleRoute(string uuid, string pointName, int id)`: encapsula a inclusao de uma rota e gera erro se falhar.
- `TryInsertNewModuleRouteApi(string uuid)`: chama `GET /route.api?uuid={uuid}`.
- `ReadNewModuleRoute()`: le `GET /getdatas.api?route` para confirmar rotas cadastradas.
- `NewModuleRouteContains(List<string> route, string pointName)`: compara rota lida com ponto esperado.
- `NormalizeModulePointName(string value)`: normaliza nomes para comparacao.

Leitura auxiliar durante transferencia:

- `ReadNewModulePoints()`: chama `GET /getdatas.api` e monta dicionario de pontos existentes.
- `ReadNewModuleRoute()`: chama `GET /getdatas.api?route`.

JSON-RPC generico:

- `NewModuleRpc(string method, object parameters, int id)`: monta e envia `POST /rpc.api` com `Content-Type: application/json`.
- `InsertNewModule(string key, object[] values, int id)`: envia `method = insert` e exige resposta `Done`.
- `TryInsertNewModule(string key, object[] values, int id)`: igual ao anterior, mas retorna `false` em falha.
- `NewModuleCommand(string command, int id)`: envia `method = command` e exige resposta `Done`.
- `TryNewModuleCommand(string command, int id)`: versao tolerante a erro.
- `NewModuleResultDone(...)`: interpreta resposta JSON-RPC e verifica se o item retornou `Done`.
- `NewModuleResultText(...)`: extrai texto de retorno para mensagem de erro.

Normalizacao e UUIDs:

- `NormalizeNewModuleValues(string key, object[] values)`: limpa textos antes do envio conforme tipo do registro.
- `NormalizeNewModuleTextAt(object[] values, int index)`: aplica normalizacao em uma posicao especifica do array.
- `NewModuleText(string value)`: remove/ajusta caracteres para reduzir problemas de display e protocolo.
- `NewModuleUuid(string kind, object id, string preferred)`: gera UUID deterministico por tipo e ID do sistema. Se `preferred` for RFID valido para ponto/usuario, ele pode ser usado como identificador.
- `NormalizeModuleId(string value)`: normaliza IDs para comparacao.
- `IsNewModuleRfid(string value)`: identifica se texto e RFID numerico valido.

Pontos criticos de manutencao:

- Nao trocar a ordem dos arrays sem alterar tambem o firmware/modulo.
- Nao enviar lote grande sem pausa. Usar `NewModuleRequestDelay()` entre chamadas.
- Quando houver reinicio do modulo, verificar primeiro qual etapa falhou pelo log de `NewModuleLog`.
- Se o lubrificante aparecer vazio no modulo, verificar o envio de `Lubrificant` e a posicao 2 do array de `LubrificationPoint`.
- Se planta/maquina/componente aparecerem trocados, revisar `SendNewModuleSelectedBaseData()` e os campos usados para `plantName`, `machineName`, `compName` e `pointName`.

### `DataRead.cs`

Responsavel pela descarga/leitura do modulo novo para o computador e pela tela de relatorio da rota.

Funcoes principais:

- `PrepareNewModuleDownloadScreen()`: prepara a tela para leitura do modulo novo.
- `AddNewModuleManualButton()`: cria o botao `Ler modulo novo`.
- `bReadNewModule_Click(...)`: dispara a leitura manual em thread separada.
- `ReadNewModuleSafeManual()`: envolve a leitura com tratamento de erro, status na tela e reabilitacao do botao.
- `TryReadCompleteDataFromNewModule()`: tenta usar a descarga completa via `GET /getdatas.api?registers`.
- `ReadCompleteDataFromNewModule(int total)`: busca registros individuais quando necessario.
- `ReadNewModuleSerial()`: tenta ler numero de serie pelo JSON-RPC `method = get`, parametro `NS_IOT`.
- `NewModuleGetDatas(string query)`: faz `GET /getdatas.api` com ou sem query.
- `NewModuleRpc(string method, object parameters, int id)`: implementacao de JSON-RPC usada nesta tela. Aqui foi usado socket TCP manual com `POST /rpc.api HTTP/1.0` para reduzir problemas de conexao persistente.

Tratamento dos registros recebidos:

- `AddNewModuleRegisterToGrid(Dictionary<string, object> data, int index)`: converte um registro retornado pelo modulo para as grades do relatorio.
- `FindTransponderByNewModuleTag(string tag)`: localiza no banco do sistema o ponto correspondente a tag/UUID recebida do modulo.
- `ResolveNewModuleUser(string userId)`: resolve o usuario/lubrificador pelo ID recebido do modulo.
- `NewModuleUuid(string kind, object id, string preferred)`: gera o mesmo UUID deterministico usado no carregamento, para conseguir casar o registro recebido com o cadastro local.
- `NormalizeModuleId(string value)`: normaliza IDs recebidos antes da comparacao.

Comportamento esperado da descarga:

- O modulo deve disponibilizar registros de lubrificacao com pelo menos identificador do usuario, identificador do ponto/tag, lubrificante, quantidade aplicada, pressao e tempo/data.
- Se `/getdatas.api?registers` nao existir, o sistema mostra erro informando que o firmware ainda nao possui a descarga de registros por essa rota.
- Quando o ponto nao e encontrado no banco local, a linha entra como desconhecida para permitir diagnostico sem perder o registro.

### `ChoixActionModule.cs`

Responsavel pela tela principal do modulo, incluindo limpeza e apagamento de tag.

Funcoes principais:

- `NewModuleConnected()`: testa `GET /getdatas.api`.
- `ClearNewModuleMode(string command, string description)`: executa limpeza selecionada pelo usuario.
- `NewModuleCommand(string command, int id)`: envia comando JSON-RPC para `POST /rpc.api`.
- `NewModuleCommand(string command, int id, int timeoutMs)`: versao com timeout especifico.
- `NewModuleCommandDone(string response, string command)`: interpreta resposta JSON-RPC de comando.
- `NewModuleResultIs(string response, string key, string value)`: verifica se a resposta contem o valor esperado.
- `NewModuleGetApi(string relativePath, int timeoutMs)`: executa `GET` simples no modulo.

Comandos de limpeza disponiveis no menu criado:

- `ClearPlant`: limpa modo planta.
- `ClearRoutes`: limpa modo rota.
- `ClearUsers`: limpa usuarios.

Formato enviado para limpeza:

```json
{
  "jsonrpc": "2.0.0",
  "method": "command",
  "params": ["ClearRoutes"],
  "id": 9000
}
```

Resposta esperada:

```json
{
  "jsonrpc": "2.0",
  "result": { "ClearRoutes": "Done" },
  "id": 9000
}
```

Apagamento de tag:

- Botao de apagamento chama `NewModuleGetApi("erasetag.api", 15000)`.
- A resposta e aceita quando contem `EraseTag = Started` ou `EraseTag = Done`.

### `Bootloader.cs`

Responsavel pela atualizacao de firmware do modulo novo via HTTP/OTA.

Funcoes principais:

- `ConfigureNewModuleFirmwareMode()`: configura a tela para modo de atualizacao via IP quando o modulo responde.
- `NewModuleConnected()`: testa se o modulo responde antes da atualizacao.
- `OpenNewModuleUpdatePage()`: abre/acessa a pagina de atualizacao, quando aplicavel.
- `UpdateNewModuleFirmware()`: seleciona arquivo `.bin.ota` e inicia upload.
- `UploadNewModuleOta(string path)`: envia o arquivo para `POST /ota.api`.
- `RebootNewModule()`: solicita reinicio apos upload, quando o firmware exige.
- `GetNewModuleFirmwareName()`: identifica nome/versao do firmware quando disponivel.

Pontos de manutencao:

- O arquivo aceito deve ser `.bin.ota`.
- A URL usada vem de `NewModuleNetwork.OtaUrl`.
- Se o modulo nao responder a `getdatas.api`, a atualizacao nao deve iniciar.

## Contrato de resposta usado pelo sistema

Para `insert` e `command`, o sistema espera resposta JSON-RPC contendo `result` e o nome do item/comando com valor `Done`.

Exemplo de sucesso para cadastro:

```json
{
  "jsonrpc": "2.0.0",
  "result": {
    "Plant": "Done"
  },
  "id": 10
}
```

Exemplo de falha interpretada pelo sistema:

```json
{
  "jsonrpc": "2.0.0",
  "result": {
    "Plant": "Fail"
  },
  "id": 10
}
```

Quando a resposta nao contem `Done`, `InsertNewModule(...)` gera excecao e interrompe a transferencia.

## Sequencia recomendada para transferencia de rota

1. Configurar IP em `F2 - Config. > Modulo`.
2. Usar detectar/conectar para confirmar `GET /getdatas.api`.
3. Na tela de transferencia, selecionar planejamento e pontos.
4. Clicar `Transferir a rota`.
5. O sistema executa:
   - `TransfertNewModule()`
   - `SendNewModuleUsers()`
   - `SendNewModuleSelectedBaseData()`
   - `SendNewModuleRoute()`
6. Conferir no modulo se a rota aparece em `Modo Rota - A Realizar`.
7. Se houver divergencia, consultar log gerado por `NewModuleLog`.

## Sequencia recomendada para descarga do modulo

1. Abrir `F8 - Modulo > Descarregamento dos dados para o computador`.
2. Clicar `Ler modulo novo`.
3. O sistema executa:
   - `ReadNewModuleSafeManual()`
   - `TryReadCompleteDataFromNewModule()`
   - `AddNewModuleRegisterToGrid(...)`
4. Validar as abas:
   - Realizado(s)
   - Nao Realizado(s)
   - Anomalia(s)
   - Tags programadas
   - Usuarios/Lubrificadores
   - Observacoes

## Problemas comuns e onde investigar

### Modulo reinicia durante transferencia

Verificar:

- Se `SendNewModuleSelectedBaseData()` esta enviando somente dados selecionados.
- Se `NewModuleRequestDelay()` esta sendo chamado apos cada requisicao.
- Se o firmware aceita exatamente uma insercao por requisicao.
- Se `route.api` esta ativo. Quando nao esta, `TryInsertNewModuleRouteApi()` falha.

### Usuario nao cadastrado no modulo

Verificar:

- `SendNewModuleUsers()` foi executado antes da rota.
- `NewModuleUserId(...)` esta gerando o mesmo identificador que o modulo le da tag.
- O cadastro do lubrificador no banco tem RFID valido.
- A tag do usuario foi realmente gravada com o identificador esperado.

### Lubrificante vazio no modulo

Verificar:

- `InsertNewModule("Lubrificant", ...)` esta sendo chamado antes do ponto.
- `LubrificationPoint` esta recebendo `lubUuid` na posicao correta.
- O nome do lubrificante esta vindo da coluna correta no DataSet.

### Planta, maquina e componente aparecem trocados

Verificar em `SendNewModuleSelectedBaseData()`:

- `plantName` deve vir da linha/secao do planejamento.
- `machineName` deve vir da maquina/equipamento.
- `compName` deve vir do componente/ponto de lubrificacao.
- `pointName` deve ser o nome do ponto enviado para `LubrificationPoint`.

### Limpar modo planta/rota falha ou reinicia

Verificar:

- `ClearNewModuleMode(...)` em `ChoixActionModule.cs`.
- Timeout usado em `NewModuleCommand(..., timeoutMs)`.
- Resposta aceita por `NewModuleCommandDone(...)`.
- O firmware deve responder `{ "Comando": "Done" }` mesmo que demore para apagar.

## Onde alterar no futuro

- Mudar IP padrao: `NewModuleNetwork.DefaultIp`.
- Mudar endpoint base: `NewModuleNetwork.BaseUrl`, `RpcUrl`, `OtaUrl`.
- Alterar ordem ou conteudo dos cadastros enviados: `TransfertData.SendNewModuleSelectedBaseData()`.
- Alterar envio de usuarios: `TransfertData.SendNewModuleUsers()` e `NewModuleUserId(...)`.
- Alterar inclusao de rota: `TransfertData.SendNewModuleRoute()` e `TryInsertNewModuleRouteApi(...)`.
- Alterar leitura/descarga: `DataRead.TryReadCompleteDataFromNewModule()` e `AddNewModuleRegisterToGrid(...)`.
- Alterar limpeza: `ChoixActionModule.ClearNewModuleMode(...)`.
- Alterar apagamento de tag: `ChoixActionModule.NewModuleGetApi("erasetag.api", ...)`.
- Alterar atualizacao de firmware: `Bootloader.UpdateNewModuleFirmware()` e `UploadNewModuleOta(...)`.

## Observacoes finais

- O sistema nao usa mais a conexao antiga por HID/WinUSB.
- O caminho correto de comunicacao do modulo novo e IP/HTTP.
- O sistema deve ser conservador no envio: uma requisicao por registro, resposta conferida e pequena pausa antes da proxima.
- A compatibilidade entre sistema e modulo depende principalmente da ordem dos arrays JSON-RPC e da estabilidade dos UUIDs gerados por `NewModuleUuid(...)`.
