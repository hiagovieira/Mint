# Estado atual do modulo novo - comunicacao e mensagens

Data de referencia: 27/07/2026

Este documento descreve como o sistema MINT comunica hoje com o modulo novo, considerando o codigo atual em `NewModuleNetwork.cs`, `TransfertData.cs`, `DataRead.cs` e `ChoixActionModule.cs`.

## 1. Transporte e configuracao

O modulo novo e acessado por rede IP, usando HTTP na porta 80.

Configuracao atual:

- IP padrao: `192.168.25.33`
- IP salvo pelo sistema: `%APPDATA%\Project_Mint\new-module-ip.txt`
- URL base: `http://{IP}/`
- JSON-RPC: `http://{IP}/rpc.api`
- OTA: `http://{IP}/ota.api`

Padrao das requisicoes HTTP:

- HTTP/1.0
- `KeepAlive = false`
- encoding UTF-8
- timeout variavel por operacao

Teste de conexao:

```http
GET /getdatas.api HTTP/1.0
Host: {IP}
Connection: close
```

O sistema considera conectado quando a resposta HTTP e `200 OK`.

## 2. Formato JSON-RPC usado

Quando usa JSON-RPC, o sistema envia:

```json
{
  "jsonrpc": "2.0.0",
  "method": "nome_do_metodo",
  "params": [],
  "id": 1
}
```

Resposta esperada em operacoes confirmadas:

```json
{
  "jsonrpc": "2.0.0",
  "result": {
    "Chave": "Done"
  },
  "id": 1
}
```

O sistema tambem aceita respostas com espacos/quebras, pois compacta o texto antes de procurar `"Chave":"Done"` em alguns comandos.

## 3. Mensagens enviadas para carregar dados no modulo

O carregamento atual usa preferencialmente endpoints HTTP GET especificos. Quando alguns inserts falham por API direta, o codigo tenta fallback por JSON-RPC `insert`, exceto para rota, onde hoje a falha de `route.api` interrompe a carga.

### 3.1 Planta

Endpoint preferencial:

```http
GET /plant.api?name={name}&uuid={uuid}
```

Resposta esperada:

```json
{
  "result": {
    "Plant": "Done"
  }
}
```

Fallback JSON-RPC:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "Plant": ["Nome da planta", "uuid-da-planta"]
  },
  "id": 10
}
```

### 3.2 Lubrificante

Endpoint preferencial:

```http
GET /lubrificant.api?name={name}&uuid={uuid}&density={density}&viscosity={viscosity}
```

Resposta esperada:

```json
{
  "result": {
    "Lubrificant": "Done"
  }
}
```

Fallback JSON-RPC:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "Lubrificant": ["Nome", "uuid", 1.0, 0]
  },
  "id": 20
}
```

### 3.3 Maquina

Endpoint preferencial:

```http
GET /machine.api?name={name}&uuid={uuid}&plant={plantUuid}
```

Resposta esperada:

```json
{
  "result": {
    "Machine": "Done"
  }
}
```

Fallback JSON-RPC:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "Machine": ["Nome", "uuid", "plantUuid"]
  },
  "id": 1000
}
```

### 3.4 Componente

Endpoint preferencial:

```http
GET /component.api?name={name}&uuid={uuid}&machine={machineUuid}
```

Resposta esperada:

```json
{
  "result": {
    "Component": "Done"
  }
}
```

Fallback JSON-RPC:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "Component": ["Nome", "uuid", "machineUuid"]
  },
  "id": 2000
}
```

### 3.5 Ponto de lubrificacao

Endpoint preferencial:

```http
GET /point.api?name={name}&uuid={uuid}&lubrificant={lubUuid}&component={componentUuid}&amount={amount}&pressure={pressure}
```

Resposta esperada:

```json
{
  "result": {
    "LubrificationPoint": "Done"
  }
}
```

Fallback JSON-RPC:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "LubrificationPoint": ["Nome", "uuid", "lubUuid", "componentUuid", 42.0, 0.0]
  },
  "id": 3000
}
```

Campos enviados:

- `name`: nome do ponto
- `uuid`: identificador do ponto; se o RFID do banco for GUID valido, usa o proprio RFID
- `lubrificant`: UUID do lubrificante
- `component`: UUID do componente
- `amount`: quantidade nominal cadastrada no MINT
- `pressure`: pressao nominal cadastrada no MINT

### 3.6 Usuario/lubrificador

Endpoint preferencial:

```http
GET /user.api?name={name}&uuid={uuid}&password={password}
```

Resposta esperada:

```json
{
  "result": {
    "User": "Done"
  }
}
```

Fallback JSON-RPC:

```json
{
  "jsonrpc": "2.0.0",
  "method": "insert",
  "params": {
    "User": ["Nome", "uuid", ""]
  },
  "id": 4000
}
```

### 3.7 Rota

Antes de enviar rota, o sistema limpa as rotas do modulo:

```http
GET /clearroute.api
```

Resposta esperada:

```json
{
  "result": {
    "ClearRoutes": "Done"
  }
}
```

Depois envia cada ponto selecionado:

```http
GET /route.api?uuid={pointUuid}
```

Resposta esperada:

```json
{
  "result": {
    "Route": "Done"
  }
}
```

Limites atuais:

- maximo de pontos na rota: `256`
- pausa de `400 ms` entre requisicoes normais
- a cada `100` rotas enviadas, pausa de `5000 ms` e novo teste de conexao

## 4. Comandos de limpeza do modulo

Na tela principal do modulo existe o menu "Limpeza do modulo".

Comandos disponiveis:

- limpar modo planta: `ClearPlant`
- limpar modo rota: `ClearRoutes`
- limpar usuarios: `ClearUsers`

Para `ClearRoutes`:

```http
GET /clearroute.api
```

Para `ClearPlant`:

```http
GET /clearplant.api
```

Se a API direta nao confirmar e o comando permitir fallback, o sistema usa:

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
  "result": {
    "ClearRoutes": "Done"
  }
}
```

Observacao atual: se `ClearPlant` nao responder pela API `clearplant.api`, o sistema informa que o firmware ainda nao possui `clearplant.api` ativo e pede atualizacao de firmware.

## 5. Leitura de relatorio do modulo

A leitura manual do relatorio usa o botao "Ler modulo novo".

Sequencia atual:

1. le numero de serie por JSON-RPC `get` com parametro `NS_IOT`;
2. tenta ler todos os registros por `GET /getdatas.api?registers`;
3. se a rota `registers` nao estiver disponivel ou falhar, tenta fallback por JSON-RPC;
4. converte cada registro recebido para as grades de "realizados", "anomalias" ou "tags desconhecidas";
5. ao validar, grava no banco e permite gerar o relatorio.

### 5.1 Numero de serie

Requisicao:

```json
{
  "jsonrpc": "2.0.0",
  "method": "get",
  "params": ["NS_IOT"],
  "id": 2
}
```

Resposta esperada:

```json
{
  "result": {
    "NS_IOT": 2606282
  }
}
```

Se falhar, o sistema usa hoje o valor padrao `2606282`.

### 5.2 Descarga preferencial de registros

Requisicao:

```http
GET /getdatas.api?registers
```

Resposta esperada:

```json
{
  "result": {
    "RegisterQtd": 1,
    "Registers": [
      {
        "Tag": "uuid-ou-rfid-do-ponto",
        "Usuario": "uuid-ou-rfid-do-usuario",
        "Quantidade": 0.2,
        "Pressao Maxima": 0,
        "Pressao Media": 0,
        "Tempo": 12
      }
    ]
  }
}
```

Campos obrigatorios para leitura correta:

- `RegisterQtd`: total de registros existentes
- `Registers`: lista de registros
- `Tag`: ponto lubrificado, comparado com RFID ou UUID gerado pelo MINT
- `Quantidade`: quantidade injetada

Campos recomendados:

- `Usuario`: usuario/lubrificador
- `Pressao Maxima`: pressao maxima medida
- `Pressao Media`: fallback quando `Pressao Maxima <= 0`
- `Tempo`: duracao da lubrificacao em segundos

### 5.3 Fallback JSON-RPC para registros

Primeiro le a quantidade:

```json
{
  "jsonrpc": "2.0.0",
  "method": "read",
  "params": ["RegisterQtd"],
  "id": 7000
}
```

Resposta esperada:

```json
{
  "result": {
    "RegisterQtd": 1
  }
}
```

Depois le cada registro pelo indice:

```json
{
  "jsonrpc": "2.0.0",
  "method": "getdata",
  "params": {
    "Data": 0
  },
  "id": 7100
}
```

Resposta esperada:

```json
{
  "result": {
    "Data": {
      "Tag": "uuid-ou-rfid-do-ponto",
      "Usuario": "uuid-ou-rfid-do-usuario",
      "Quantidade": 0.2,
      "Pressao Maxima": 0,
      "Pressao Media": 0,
      "Tempo": 12
    }
  }
}
```

## 6. Campos aceitos no registro recebido

Hoje o sistema le estes campos:

| Campo | Uso |
| --- | --- |
| `Tag` | Identifica o ponto. Compara com `TRANSPONDERS.RFID` ou UUID gerado pelo MINT para o ponto. |
| `Usuario` | Identifica usuario. Compara com RFID do lubrificador ou UUID gerado pelo MINT para usuario. |
| `Quantidade` | Quantidade real injetada. |
| `Pressao Maxima` | Pressao medida principal. |
| `Pressao Media` | Usada se `Pressao Maxima <= 0`. |
| `Tempo` | Duracao em segundos. |
| `Duracao` | Alias aceito para duracao. |
| `Duration` | Alias aceito para duracao. |
| `Time` | Alias aceito para duracao. |
| `Duree` | Alias aceito para duracao. |
| `DureeGraissage` | Alias aceito para duracao. |
| `Tempo Lubrificacao` | Alias aceito para duracao. |

Observacao: o codigo tambem tenta aceitar nomes acentuados de duracao, mas por seguranca o firmware deve enviar `Tempo` ou `Duracao` sem acento.

## 7. Classificacao atual para relatorio

Depois de receber cada registro, o sistema localiza o ponto pelo `Tag`.

Se o ponto nao existir no banco:

- entra em "Tags desconhecidas".

Se o ponto existir:

- calcula quantidade nominal e tolerancia pelo cadastro do ponto;
- calcula minimo e maximo aceitos;
- classifica como realizado somente se a quantidade estiver dentro da faixa;
- se estiver fora da faixa, entra em anomalia.

Regra atual:

```text
minimo = quantidade_nominal - tolerancia
maximo = quantidade_nominal + tolerancia
```

Tratamento especial:

```text
se tolerancia <= 0 ou tolerancia >= quantidade_nominal:
    minimo = quantidade_nominal
    maximo = quantidade_nominal
```

Resultado:

- `Quantidade < minimo`: anomalia `PEU GRAISSE`
- `Quantidade > maximo`: anomalia `TROP GRAISSE`
- `minimo <= Quantidade <= maximo`: realizado

Exemplo do caso testado:

```text
Quantidade nominal: 42
Tolerancia: 42
Quantidade lida: 0.2

Como tolerancia >= quantidade nominal:
minimo = 42
maximo = 42

0.2 < 42 => anomalia PEU GRAISSE
```

Se o modulo enviar `50` nesse mesmo cadastro:

```text
50 > 42 => anomalia TROP GRAISSE
```

## 8. Normalizacao de nomes e IDs

Textos enviados ao modulo:

- sao aparados com `Trim()`;
- sao limitados a `31` caracteres;
- nomes de planta, lubrificante, maquina, componente, ponto e usuario passam por esse limite.

IDs/UUIDs:

- se o RFID ja for GUID valido, o sistema usa esse GUID;
- caso contrario, o sistema gera UUID deterministico com prefixo por tipo:
  - planta: `10000000`
  - maquina: `20000000`
  - componente: `30000000`
  - lubrificante: `40000000`
  - ponto: prefixo proprio no metodo `NewModuleUuid`
  - usuario: prefixo proprio no metodo `NewModuleUuid`

Na leitura, o sistema normaliza IDs removendo hifens, aplicando `Trim()` e caixa alta.

## 9. Arquivo de log

Durante carga para o modulo, o sistema grava log em:

```text
{pasta_do_executavel}\new-module-last-request.log
```

O log contem linhas `SEND`, `RECV`, `ERR` e pausas de lote. Esse arquivo e o melhor ponto para conferir a ultima mensagem enviada/recebida sem depurar o codigo.

## 10. Pontos de atencao atuais

1. O firmware deve enviar tempo no registro. Campo recomendado: `Tempo`.
2. A quantidade deve estar na mesma unidade do cadastro do MINT.
3. Para relatorio bater, o registro precisa trazer `Tag`, `Quantidade` e preferencialmente `Usuario`, `Pressao Maxima` e `Tempo`.
4. Se `/getdatas.api?registers` nao existir no firmware, o sistema tenta JSON-RPC `read` + `getdata`.
5. Para rota, o endpoint `route.api?uuid=...` precisa confirmar `"Route":"Done"`.
6. Para limpeza de planta, o firmware precisa ter `clearplant.api`; sem isso o sistema pede atualizacao.
