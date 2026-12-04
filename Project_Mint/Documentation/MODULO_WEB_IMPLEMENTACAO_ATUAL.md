# Módulo web — implementação do legado atual

**Entrega mais recente:** [complementos operacionais de 04/12/2026](MODULO_WEB_COMPLEMENTOS_2026-12-04.md), com histórico de envio, relatórios, revisão por registro, fallbacks e perfis corrigidos.

**Reauditoria posterior:** [pendências funcionais ainda existentes](MODULO_WEB_REAUDITORIA.md). A implementação abaixo não representa paridade completa: faltam contexto/histórico de envio, relatório operacional web, fallbacks e ajustes de perfis/revisão por registro.

## Escopo entregue

F8 agora abre a operação do módulo, não o antigo cartão de cadastro. F2/Módulos reutiliza o mesmo estado de conexão. O protocolo é o de `NewModuleConnection.cs`: Wi-Fi HTTP/1.0 e USB serial COM com caminho/query de API seguido de CRLF. O WinUSB binário antigo e a sincronização/calibração removidas no legado atual não foram reativados.

### Conexão e série

- Transporte, IP, porta COM e baud persistidos em `App_Data/module-connection.json`, com versão de conexão. IP também compartilhado com o arquivo utilizado pelo desktop.
- Padrão USB 115200, 8N1, sem handshake e sem habilitar DTR/RTS. USB refere-se ao computador servidor.
- Listagem de portas não abre dispositivo; teste, leituras e escritas são acionados pelo operador.
- Série real Wi-Fi usa RPC `get`, `params=[NS_IOT]`, `id=2`. Não usa a constante 2606282 como leitura real.
- RPC, firmware e limpeza persistente de usuários são recusados no modo USB, como no legado atual. Firmware/reinício também verificam modo e IP salvo no backend sob bloqueio exclusivo.

### Carga

- Seleção de até 256 pontos SQL, sem IDs repetidos; plano montado exclusivamente no servidor. Não envia senhas de login.
- Prévia privada de 15 minutos, vinculada ao operador, com versão dos cadastros e conexão. Troca de conexão/cadastro exige nova prévia.
- Lubrificadores e seus RFIDs conferidos antes de cadastros e rotas. Cada novo lubrificador deve aparecer na listagem sem desaparecerem os já confirmados; falha interrompe a carga.
- Ordem de dependência preservada para planta, lubrificante, máquina, componente e ponto. Nomes limitados a 31 caracteres, UUIDs conforme o código atual.
- Pausas de 400 ms e pausa maior a cada 100 rotas, como no legado atual.
- A carga substitui as rotas existentes via `clearroute.api`, sem apagar registros de execução. Esta alteração é descrita antes da confirmação digitada.
- Sucesso exige respostas semânticas e conferência final da quantidade/presença da rota. Timeout não causa reenvio automático.
- A mesma prévia não executa duas cargas: resultado confirmado é devolvido em repetição; resultado indeterminado exige conferir equipamento e gerar outra prévia.
- Data de transferência atualizada separadamente após confirmação e série real; erro SQL posterior não dispara nova carga. USB sem série gera aviso e não altera automaticamente a data de um cadastro.

### Descarga

- Lê `getdatas.api?registers`, com fallback RPC apenas no Wi-Fi. Confere estrutura/contagem, até 10.000 registros.
- Prévia resolve ponto, lubrificador, quantidade, pressão, duração e tolerâncias conforme o legado. Tags desconhecidas bloqueiam a gravação até associação no cadastro e nova leitura.
- Na USB, sem RPC de série, o operador precisa informar a série de um módulo ativo cadastrado e confirmar explicitamente sua associação à descarga. A associação manual não é apresentada como série lida.
- Token de prévia de 20 minutos, vinculado ao operador; dados recebidos ficam no servidor, não são aceitos do navegador para gravação.
- Grava HISTORY, HISTORY_REPORT e HISTORY_REPORT_COMMENT em uma transação. Atualiza a última lubrificação quando quantidade > 0. Revalida cadastro e situação do módulo antes do commit.
- Repetição do mesmo lote confirmado devolve o relatório existente. Os registros do equipamento não são apagados automaticamente.

### Tags e limpeza

- Leitura por API atual; apagamento exige prévia, frase e mesma versão de conexão. A tag é relida antes de apagar; mudança interrompe a operação.
- `EraseTag=Started` significa apenas aceitação, não conclusão.
- Limpezas de rotas, planta e usuários possuem frases específicas e auditoria. Limpeza de usuários requer RPC Wi-Fi e duas listagens vazias de confirmação.
- Uma operação física por vez, incluindo carga, leitura, OTA e reinício. Configuração não muda enquanto existe operação em andamento.

## Permissões e persistência

- Carga: `ModTranfert` e consultas da estrutura.
- Descarga/gravação: `ModLoadData`, consultas da estrutura e `RappConsult`.
- Tags: `ModDelTag`.
- Limpezas: `ConfigSite` e `ModTranfert`.
- OTA/reinício: `ConfigSite` e `ModBootLoader`.
- Fonte SQL obrigatória; operações desabilitadas quando a escrita está desabilitada no servidor. Origem, sessão e perfil são validados nas APIs.
- Auditoria e diários de repetição ficam fora de `wwwroot`. Histórico confirmado e transmissão física não são tratados como uma única transação reversível.

## Testes e limites

- Build sem erros/avisos; 34 testes de transporte simulado e 28 testes SQL em esquema isolado.
- 101 verificações de autorização da árvore/módulo; regressões de runtime, configuração, menus e interface F8 aprovadas em DOM simulado.
- Login legado e novos endpoints testados sem transmitir comandos ao dispositivo. Escritas SQL de teste foram isoladas ou revertidas.
- Não foi realizada validação com equipamento conectado nem QA visual de navegador nesta entrega. Nenhuma porta COM foi aberta, nenhum firmware enviado e nenhuma limpeza física executada pelos testes.
- Sem ID/timestamp individual nos registros do firmware, a deduplicação é **por lote completo (série + conteúdo)**, não por evento. Dois ciclos físicos com lotes idênticos não podem ser distinguidos automaticamente.
- Planos de carga selecionam pontos; vínculo completo com execução de agendamentos e relatório RDLC desktop não faz parte desta entrega. Relatório de descarga é persistido no SQL e seu identificador é exibido.

## Validação reproduzível

```powershell
dotnet build web/Mint.Web.csproj -o web/build-validation
dotnet run --project tests/ModuleOperations/ModuleOperationsTests.csproj
dotnet run --project tests/ModuleSqlTests -- --isolated
node web/tests/module_web.test.cjs
dotnet run --project tests/TreeAuthorization
powershell -NoProfile -File web/tests/legacy_login.ps1 -UsarCredencialExistente -TestarConfiguracao
```
