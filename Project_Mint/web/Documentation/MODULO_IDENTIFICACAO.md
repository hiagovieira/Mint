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
