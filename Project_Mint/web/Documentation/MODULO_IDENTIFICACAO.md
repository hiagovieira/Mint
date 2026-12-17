# Número de série automático no cadastro de módulos

No F2 > Módulos, informar/alterar IP, transporte, porta ou velocidade agenda uma consulta de identificação (650 ms após a última alteração). Campo vazio também é consultado ao carregar uma conexão válida. Registros existentes não são substituídos automaticamente só por abrir o editor.

- **Wi-Fi:** consulta RPC `get`, parâmetro `NS_IOT`, `id=2`.
- **USB:** consulta textual `getdatas.api` com CRLF. Aceita `NS_IOT`, `serial`, `serialnumber`, `numserie` ou `serial_number` diretamente em `result`. Não procura em usuários, pontos ou registros. Campos ausentes, conflitantes ou inválidos geram mensagem; não usa série fictícia ou de outro cadastro. Firmware que não expõe identidade por USB precisa fornecer esse dado para permitir preenchimento automático.
- Cadastro mostra porta COM do servidor e baud rate quando USB é selecionada. Se há uma só porta disponível, ela é selecionada automaticamente. “Atualizar portas USB” refaz a enumeração e identificação. Reconexão de USB salva e reconhecida dispara nova leitura.
- Endpoint autenticado: `GET /api/module/identity?transport=Wi-Fi&ip=...&port=...&baudRate=115200`. Continua exigindo fonte SQL configurada e permissão de comunicação com hardware; perfis somente de relatórios não acessam. Não depende de edição SQL habilitada por ser consulta GET.
- A identificação usa a conexão **do formulário**, sem salvar/mudar a conexão compartilhada nem gravar o cadastro. Usa o mesmo bloqueio de exclusão das operações do módulo. O usuário ainda deve revisar e salvar o cadastro.
- Respostas de outro IP, formulário abandonado ou campo editado durante a leitura são descartadas. O envio do formulário aguarda a identificação pendente/em curso.

Validação: `node web/tests/module_identity.test.cjs`, `node web/tests/module_web.test.cjs`, `node web/tests/configuration_web.test.cjs`; backend: `dotnet build web/Mint.Web.csproj -o web/build-validation` e `dotnet run --project tests/ModuleOperations/ModuleOperationsTests.csproj` (transportes simulados).

Leitura física tentada em 192.168.25.71 por RPC e getdatas.api, sem resposta no prazo. Não houve envio de carga, alteração SQL, calibração ou manutenção.

## Conexao e serie separadas

A identificacao retorna `connected: true`, `serial: null` e `serialVerified: false` quando a USB responde com um resultado valido, mas sem identidade unica e valida. Isso nao e falha de conexao. Erros de transporte, timeout ou resposta de erro continuam sendo erros reais.

O campo de serie permanece editavel e o cadastro pode ser salvo apos a consulta terminar, mesmo sem verificacao. A interface informa "Serie nao verificada nesta conexao"; nao persiste uma garantia de verificacao no banco legado. Ao reabrir, editar a serie ou trocar o alvo, a verificacao deve ser refeita. Apenas leitura automatica bem-sucedida marca a serie como verificada na tela atual.

Wi-Fi continua consultando `NS_IOT` via RPC. USB usa somente a consulta conhecida `getdatas.api`; nao envia RPC serial especulativo nem comandos de escrita. A analise do firmware fornecido e do legado nao confirmou outro comando USB de identidade. Nao usa o fallback fixo 2606282 do desktop.

## Leitura alternativa explicita por Wi-Fi (2026-12-08)

No cadastro com USB selecionado, o IP permanece visivel e o botao "Ler serie por Wi-Fi" consulta NS_IOT por HTTP/RPC. A consulta preenche o campo, mas nao muda o transporte salvo nem comprova a identidade da porta COM. A interface informa a origem Wi-Fi e pede conferir que e o mesmo equipamento. Nao ha fallback silencioso, serie fixa ou gravacao automatica do cadastro. Identificacao de leitura nao exige licenca; o cadastro continua validando a licenca no servidor.

Validacao fisica: resposta HTTP 200 a RPC get NS_IOT em 192.168.25.71 retornou serie 2606284. getdatas.api pela COM6 retornou pontos, sem identidade. Nenhum comando de escrita, reinicio ou atualizacao de firmware foi enviado.

## Carga USB com cadastro associado (2026-12-08)

A previa exige um cadastro ativo unico por serie e licenca valida. Na confirmacao USB, o operador confere que o equipamento corresponde ao cadastro selecionado. Se getdatas.api responde com resultado valido, mas SEM campo de identidade, a carga pode usar a serie do cadastro para validar a licenca e associar o historico de envio. Isso nao e leitura fisica da serie. A API revalida o cadastro e a licenca antes de enviar.

Identidade invalida, conflitante ou diferente, timeout e erro de comunicacao continuam bloqueando o envio. Essa associacao nao libera apagamentos independentes, firmware ou reinicio. Nao ha fallback Wi-Fi silencioso. O resultado continua com serial fisica nula e serialSource manual-association; associatedSerial identifica somente o cadastro associado.

## Firmware V.1.33: limite Plant -2 apos limpeza

Validacao fisica no modulo 2606284: clearplant.api respondeu ClearPlant Done e getdatas.api?route retornou Route vazia, mas o cadastro Plant continuou retornando Fail Code -2 tanto por HTTP quanto COM6. Apos reiniciar o modulo, a mesma requisicao USB plant.api?name=PLTCM%2FENTRADA&uuid=10000000-0000-4000-8000-000000000001 retornou Plant Done. Portanto, a limpeza neste firmware exige reinicio para recarregar o estado de armazenamento antes da nova carga. Nao repetir limpezas automaticamente.

O IP Wi-Fi anterior nao voltou a responder no prazo apos o reinicio; USB continuou operacional. A conexao salva foi ajustada explicitamente para USB COM6, mantendo o IP anterior disponivel para configuracao posterior. Apenas o cadastro da planta foi testado; carga completa e rotas nao foram enviadas neste diagnostico.

### Recorrência de Plant -2 em 08/12/2026

- Auditoria: tentativa de carga às 12:13:41 (America/Sao_Paulo), recusa Plant -2 às 12:13:42, antes de clearroute.api.
- Nova leitura física às 12:14: USB respondeu às seis consultas, mantendo 2 pontos na planta e na rota; Wi-Fi no IP salvo expirou. Não foram enviados comandos de escrita, reinício ou limpeza.
- Consultas somente leitura getdatas.api?plant, ?machine e ?component retornam a mesma lista LubrificationPoint neste equipamento. Não oferecem inventário com UUID dos pais; portanto, não é correto ignorar uma recusa Plant por mera coincidência de nomes/caminhos dos pontos.
- Análise local do arquivo Downloads/08388001_FW_v_1_34.ota: fInsertPlant em 0xA0023512; retornos -2 nos testes de limite de entradas (32) e posição de armazenamento (4096 bytes). Há caminho de atualização de UUID existente, logo o código sozinho não prova cadastro duplicado. Extração em output/communication-validation/plant-v134-disasm.txt. A versão deste arquivo não foi confirmada como a instalada no equipamento nesta ocorrência; esses limites não são apresentados como diagnóstico físico conclusivo.
- A interface agora orienta reiniciar manualmente, sem limpar a planta, e informa que a rota ainda não foi substituída. Se persistir, investigar estado/limite do cadastro no firmware. Não há recuperação destrutiva, reinício, RPC ou reenvio automático.
- Validação: 162 verificações de ModuleOperations com transportes simulados, incluindo recusa -2 e ausência de limpeza, reinício e repetição automática.
