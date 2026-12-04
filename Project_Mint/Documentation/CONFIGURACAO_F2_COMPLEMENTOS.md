# Complementos implementados no F2

Esta entrega atualiza as pendências dos relatórios anteriores. Não equivale à validação física de um equipamento.

**Atualização operacional:** [Módulo web — legado atual](MODULO_WEB_IMPLEMENTACAO_ATUAL.md) registra conexão compartilhada, série, carga, descarga, tags e limpeza implementadas após este documento. O inventário de botões não substitui a validação física.

Inventário atual: 37 botões migrados e 2 adaptados (seletor de pasta e depuração de traduções), além do teste dinâmico de IP integrado. O atalho oculto de limpeza de tabelas continua intencionalmente fora da configuração normal.

## Comunicação e manutenção do módulo

- Painel no cadastro de módulo: IP, salvar IP compartilhado com o desktop, testar conexão e ler série. Usa `getdatas.api`, HTTP/1.0, tempo limite e IPv4 privado literal. Não varre a rede nem segue redirecionamentos.
- Série lida dos campos `serial`, `serialnumber`, `serial_number` ou `NumSerie` do JSON. Quando o firmware não expõe série, a tela explica que o legado usa a constante **2606282** e pede confirmação antes de preencher o cadastro; não apresenta essa constante como leitura real de série.
- OTA implementado conforme `Bootloader.UploadNewModuleOta`: POST `ota.api`, bytes brutos, `application/octet-stream`, cabeçalho `X-Filename`, arquivo `.ota` até 16 MB. Requer ConfigSite e ModBootLoader, origem válida, fonte SQL, edição habilitada, frase digitada com IP e confirmação no navegador.
- Reinício separado e confirmado. Lê PName por `rpc.api` (`jsonrpc=2.0.0`, método `get`, parâmetros `[PName]`) e chama `command?reboot=<PName>`. Não inventa nome de firmware se o RPC falhar e não reinicia automaticamente após OTA.
- Auditoria de tentativa e aceitação HTTP fora de wwwroot: usuário, IP, arquivo, SHA256 e horário. Timeout de escrita informa resultado indeterminado e não repete automaticamente.
- HTTP 200 é apresentado como **aceitação**, não comprovação de instalação ou inicialização. Cabe ao operador testar a conexão novamente.

### USB atual e exclusão do WinUSB antigo

O USB em uso é o de `NewModuleConnection.cs`: porta serial COM, 115200 baud por padrão, 8N1, sem handshake, sem ativar DTR/RTS. Envia o caminho da API e sua query literalmente, terminados por CRLF, e aguarda um objeto JSON completo. O painel web agora lista portas do servidor, permite escolher a velocidade entre 1200 e 3000000 e testa `getdatas.api?route`, exatamente como o teste atual do F8. Não abre a porta automaticamente.

O protocolo binário WinUSB encontrado no histórico Git foi descartado da implementação: é uma versão antiga, não o fluxo atual solicitado. Não há endpoint/botão de ativação de calibração antiga. Os parâmetros cadastrais continuam no MODULE; isso não representa transmissão física de calibração.

Conforme `RequireWifiRpc` e a verificação atual de firmware no F8, RPC/OTA não são enviados pela porta serial. O teste USB é somente leitura de rotas; carga/descarga completa por USB não está implementada nesta alteração. A porta pertence ao computador servidor, não ao navegador remoto. Feche a porta no desktop antes de usá-la na web. Validação física exige equipamento conectado; testes automatizados não acessam o módulo.

## Idioma e depuração de traduções

- Português, English e Français disponíveis no Geral; inclusão no LANGUAGES ocorre junto da gravação confirmada, quando necessária para compatibilidade com o desktop.
- Runtime aplica o idioma na interface web. Catálogo combina textos dos RESX PT/EN/FR com rótulos específicos da web. Texto sem tradução cadastrada conserva o original; não se altera nome de usuário, registro, árvore ou conteúdo de cadastro deliberadamente excluído da tradução.
- Painel de depuração/traduções: consulta, exportação JSON/CSV e importação JSON confirmada. CSV substitui a dependência do Excel Interop para exportação; para importar, usa-se o JSON exportado.
- Importação altera somente substituições da web em App_Data/web-locales.json, sem escrever nos RESX do desktop. If-Match impede sobrescrita concorrente e histórico guarda o arquivo anterior.
- Tradução de dados de negócio e cobertura textual integral de todas as telas legadas fora do F2 não são prometidas. Traduções específicas podem ser revisadas no catálogo.

## Log e inatividade

- LogStatus/LogPath passam a controlar também o log operacional web. POST autorizado e concluído grava usuário/rota/horário em `LogPath/LogFile/d-M-yyyy.txt`, sem corpo da requisição, senha ou firmware.
- Somente pasta local absoluta; UNC e wwwroot não são aceitos para o log. Falha de log não converte operação SQL já confirmada em falha aparente; o runtime mostra aviso para conferir pasta/permissões.
- Timeout usa atividade real do navegador, heartbeat autenticado e validação no servidor. Ao vencer o intervalo, modal de 10 segundos permite permanecer conectado; sem confirmação encerra a sessão. Zero desabilita inatividade; expiração absoluta de quatro horas permanece.
- Consultas periódicas de runtime não renovam atividade no servidor.

## Planejamento no SQL

- Geração agora usa a fonte SQL selecionada, sem gravar silenciosamente no armazenamento local.
- Grava PERIODICITY e SCHEDULES na mesma transação SERIALIZABLE, com série TypePlanning e identidades retornadas por OUTPUT INSERTED.
- Prévia não insere registros. Chave de operação e registro privado de IDs permitem repetição idempotente; nome/data/grupos impedem recriação equivalente por outra chave. Não há envio ao equipamento.
- Opção “Usar padrões do F2” aplica Quotidiennement, Hebdo ou DeuxHebdo e dia/semana mensal. Mensal usa a ocorrência real da semana, inclusive última segunda-feira de fevereiro; não copia a falha antiga que pressupunha mês de 28/30 dias.
- Frequência anual mantém avanço anual de calendário. Séries finitas, até 366 ocorrências e horizonte máximo de 20 anos. Não foi reproduzida geração ilimitada.
- No SQL, diária/semanal exigem os padrões do F2; não se grava metadado que o desktop interpretaria com outros dias. Com os padrões, intervalo 1; modos personalizados de dias/meses/anos usam PERIODICITY “Autre” e OtherType compatível. O modo local conserva as opções personalizadas anteriores.
- Requer PlanAjout e GroupeConsult, escrita SQL habilitada e grupos ativos compatíveis. O SQL antigo limita comentário e lista de grupos a 255 caracteres.

## Validação realizada

- Build sem erros/avisos.
- 132 verificações de regras de configuração.
- 146 verificações SQL em esquema isolado, incluindo gravação de ocorrências, PERIODICITY, prévia e idempotência. O esquema de teste é removido; nenhum cadastro real é modificado.
- 20 verificações de gateway HTTP simulado, confirmação OTA/reinício, log real em pasta temporária, idiomas, importação de tradução e regras de planejamento.
- Relógio simulado verifica aviso de inatividade, permanência explícita e encerramento após 10 segundos.
- Regressões de menus, nove abas, seis entradas de perfis, cadastros e fluxos existentes aprovadas.
- **Nenhum firmware foi enviado, nenhum módulo foi reiniciado e nenhum equipamento real foi acessado pelos testes.** Validação ponta a ponta com firmware instalado permanece necessária.

Comandos adicionais:

```powershell
dotnet build web/Mint.Web.csproj -o web/build-validation --nologo
dotnet run --project tests/RuntimeFeatures/RuntimeFeatures.csproj
dotnet run --project tests/ConfigurationSqlTests/ConfigurationSqlTests.csproj -- --isolated
node web/tests/runtime_web.test.cjs
```
