# Auditoria F2 — 03/12/2026

**Atualização posterior:** [CONFIGURACAO_F2_COMPLEMENTOS.md](CONFIGURACAO_F2_COMPLEMENTOS.md) registra HTTP/OTA, teste USB serial atual, idioma, depuração, log, aviso de inatividade e geração SQL. As pendências históricas abaixo foram parcialmente superadas. WinUSB/calibração antigos não fazem parte do fluxo atual solicitado.

## Resultado

### Reverificação solicitada

Executada novamente contra os arquivos atuais do legado e da migração: build sem erros/avisos; 132 verificações de regras; 139 verificações SQL isoladas; testes de interface em DOM simulado, inventário dos 39 botões e menus aprovados. Login e operações no banco real com rollback também aprovados. O esquema isolado foi removido ao terminar. Não houve alteração de cadastro/configuração real nem nova modificação funcional nesta reverificação.

**O resultado continua sendo conformidade parcial**, não equivalência completa: persistência/cadastros aprovados, mas as pendências de hardware e efeitos de configuração na web listadas abaixo permanecem. Não foi realizado teste visual em navegador nem validação com módulo físico.

**Não existe paridade total ainda.** As nove abas estão disponíveis e os cadastros/configurações foram testados no SQL com dados fictícios. A integração física e alguns efeitos de configuração na própria web continuam pendentes.

Inventário conferido diretamente no Designer: **39 botões**, sem repetição ou botão sem classificação. Outros dois pontos foram localizados no código: botão dinâmico de detecção IP e atalho oculto de limpeza.

## Cobertura por aba

| Aba | Conferido e aprovado | Limite / diferença |
|---|---|---|
| Geral | Inicializar, editar, cancelar, validar limites, converter unidades por densidade, atualização da planta | Seleção nativa de pasta adaptada para campo; idioma e log continuam configurações do desktop. Aviso de inatividade do legado não reproduzido; web aplica timeout entre chamadas à API |
| Planejado | Inicializar ID 1 compatível com legado; editar dias/semanas; cancelar; rejeitar dias inválidos/repetidos | Geração SQL de rotas não faz parte deste módulo e continua pendente |
| Usuários | Criar, editar, manter/trocar senha, desativar/reativar; proteger ADMIN e conta conectada | Compatibilidade com armazenamento de senha legado mantida, sem migração de formato |
| Grupos | Editar nome e 33 direitos, incluindo bootloader; permitir/negar em lote; cancelar; proteger último administrador válido | Seis entradas subordinadas abrem o formulário completo agrupado; não há criar/excluir perfil no legado |
| Lubrificadores | Criar RFID, editar, desativar/reativar, preservar RFID válido | Sem programação física de RFID |
| Lubrificantes | Criar, editar densidade, desativar/reativar, substituir e atualizar vínculos de pontos/módulos | Substituir não converte quantidades automaticamente, como no legado |
| Tipos de componente/ponto | Enviar/trocar/consultar imagem, remover associação sem uso, impedir remoção de tipo utilizado | Arquivo original não é apagado; prévia depende de arquivo acessível no servidor |
| Módulos | Criar com data válida, editar cadastro/parâmetros, desativar/reativar | Detectar IP, ler série do equipamento, enviar calibração e firmware ainda não implementados |
| Anomalias | Criar, editar, remover registro não utilizado; proteger histórico | Exclusão física exige confirmação; registro usado em histórico é preservado |

## Correções desta auditoria

1. Data de criação do módulo enviada como parâmetro `DateTime`, sem depender da conversão de texto ISO/fuso pelo SQL Server antigo.
2. Proteção do último **usuário administrativo efetivamente válido**, inclusive em desativação/troca de perfil e quando há permissões duplicadas em outro grupo. Usuário com login ambíguo, longo demais ou senha vazia não conta como alternativa válida.
3. Dias `01`, `1;;2`, `1;` e outros formatos que o desktop não lê passaram a ser rejeitados.
4. Densidade `1,2` em JSON não pode virar `12` por interpretação indevida de separador de milhar.
5. Objetos, listas, números e booleanos não podem ser gravados como texto de login/senha/nome.
6. Login limitado a **200 caracteres**, consistente com a autenticação; antes o cadastro aceitava até 255.
7. Caracteres incompatíveis com o `varchar` do banco são rejeitados em vez de gravados como `?`, inclusive em novas credenciais.
8. Envio repetido do formulário bloqueado enquanto salva; resposta antiga não troca a aba/registro escolhido durante a espera. Upload interrompido por navegação não envia cadastro antigo com versão nova.
9. Densidade alinhada ao `decimal(18,2)` real: de 0,01 a 9999, até duas casas. Antes, 0,001 podia virar zero no banco. Conversão também valida o limite da quantidade armazenada.
10. Marcador `DATE_MODIF` ausente passa a ser inicializado ao salvar, sem escrita durante consulta; duplicação de marcadores provoca rollback.

## Inventário de ações

**35 botões migrados:** salvar/cancelar Geral e Planejado, conversão, adicionar/modificar/desativar usuários, salvar/cancelar grupos e seus dez botões de habilitar/desabilitar conjuntos de direitos, adicionar/modificar/desativar lubrificadores, adicionar/modificar/desativar/substituir lubrificantes, adicionar/remover tipo, adicionar/modificar/desativar módulo, adicionar/modificar/remover anomalia.

**1 adaptado:** `BSearch_Click`, seletor de pasta Windows → campo de caminho do desktop.

**3 pendentes do Designer:** `bUpdateMod_Click` (bootloader), `button1_Click` (leitura de série), `buttonDebug_Click` (depuração técnica). **1 pendente dinâmico:** `bDetectNewModuleIp_Click` (detecção IP).

**Exclusão intencional:** `txtMsgDefault_KeyDown` / Ctrl+D apaga diversas tabelas. Não foi exposto como configuração normal nem executado.

## Evidências e limites dos testes

- **132 verificações** offline: schema, permissões, tipos, limites, dias, senha e arredondamento.
- **139 verificações SQL isoladas**: execução real de criação, edição, desativação/reativação, exclusão permitida, inicialização de tabelas vazias, substituição com vínculos, conversão, upload/leitura de imagem, controle administrativo, auditoria sem credenciais e rollback.
- SQL isolado: cria esquema aleatório `SLI_ConfigTest_<GUID>` e tabelas vazias clonadas da estrutura real; popula apenas dados fictícios; ao terminar remove exclusivamente os objetos desse esquema. Não usa cadastros nem senhas reais. Caminho alternativo de esquema é somente interno aos testes; não é configurável pela API.
- Banco real: login e alterações prévias executadas com rollback; nenhuma alteração de cadastro, senha ou configuração real confirmada.
- DOM simulado: nove abas, seis entradas de direitos, confirmação/If-Match, senha em branco, autorização, upload, descarte de resposta obsoleta e bloqueio de envio duplicado.
- Não foi realizado teste visual em navegador nem teste com equipamento conectado. Nenhuma transmissão/atualização de firmware foi simulada como sucesso.

## Comandos reproduzíveis

```powershell
dotnet build web/Mint.Web.csproj -o web/build-validation --nologo
dotnet run --project tests/ConfigurationRules/ConfigurationRules.csproj
dotnet run --project tests/ConfigurationSqlTests/ConfigurationSqlTests.csproj -- --isolated
node web/tests/configuration_web.test.cjs
node web/tests/configuration_legacy_coverage.test.cjs
node web/tests/menus_web.test.cjs
powershell -NoProfile -File web/tests/legacy_login.ps1 -UsarCredencialExistente -TestarConfiguracao
```
