# F2 - Configuracao: levantamento do legado e implementacao web

Auditoria posterior e correções: [CONFIGURACAO_F2_AUDITORIA.md](CONFIGURACAO_F2_AUDITORIA.md). Esse relatório atualiza as contagens de testes e detalha pendências de paridade.

Data: 03/12/2026. Fontes: Configurations.cs (2.607 linhas), Designer, traducoes, FenPrincipal.cs, MINTDataSet.xsd e metadados do SQL Server MINT. Nenhum arquivo do desktop alterado.

## Inventario completo de campos e abas

### 1. Geral - CONFIG

Fonte: RefreshGeneralTab 476; BEnreg_Click 532; bConvertData_Click 2465.

Chave: registro unico sem chave. Adicionar: False. Registro unico: True. Campo de situacao: nao possui.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| Company | Nome da planta | text | True | 255 caracteres; conjunto: Dados |
| LanguageUsed | Idioma | text | True | referencia LANGUAGES; 255 caracteres; conjunto: Dados |
| TimeOutLogOut | Desconexão automática (segundos) | integer | True | min 0; max 7200; conjunto: Dados |
| TimeOutModule | Tempo limite do módulo | integer | True | min 0; max 255; conjunto: Dados |
| LogStatus | Registrar log | boolean | False | conjunto: Dados |
| LogPath | Pasta de log do desktop | text | False | 255 caracteres; conjunto: Dados |
| NivMsgSecurite | Exibir mensagens de segurança em | integer | True | min 0; max 2; 0=Linhas / seções; 1=Máquinas / equipamentos; 2=Nenhum nível; conjunto: Dados |
| TransfertAllData | Transferir todos os dados | boolean | False | conjunto: Dados |
| GreaseUnity | Unidade padrão | text | True | gr=Gramas (gr); cm³=Centímetros cúbicos (cm³); 255 caracteres; conjunto: Dados |
| MsgDefault | Mensagem padrão | text | False | 255 caracteres; conjunto: Mensagens de segurança |
| MsgLvl1 | Mensagem de nível 1 | text | False | 255 caracteres; conjunto: Mensagens de segurança |
| MsgLvl2 | Mensagem de nível 2 | text | False | 255 caracteres; conjunto: Mensagens de segurança |
| MsgLvl3 | Mensagem de nível 3 | text | False | 255 caracteres; conjunto: Mensagens de segurança |
| MsgLvl4 | Mensagem de nível 4 | text | False | 255 caracteres; conjunto: Mensagens de segurança |
| MsgLvl5 | Mensagem de nível 5 | text | False | 255 caracteres; conjunto: Mensagens de segurança |

### 2. Planejado - CONFIG_PLANNING

Fonte: RefreshPlanningTab 628; bEnregPlanning_Click 824; GetStringFromCheckList 868.

Chave: IdConfigPlanning. Adicionar: False. Registro unico: True. Campo de situacao: nao possui.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| Quotidiennement | Diariamente | days | True | conjunto: Dados |
| Hebdo | Semanalmente | day | True | conjunto: Dados |
| DeuxHebdo | Duas vezes por semana | two-days | True | conjunto: Dados |
| Mensuel_Annuel | Dia mensal / anual | day | True | conjunto: Dados |
| WeekMensuel_Annuel | Semana mensal / anual | text | True | 0=Primeira; 1=Segunda; 2=Terceira; 3=Quarta; 4=Última; 255 caracteres; conjunto: Dados |

### 3. Usuários - USERS

Fonte: RefreshUserInfo 981; adicionar 1015; modificar 1087; desativar 1156.

Chave: UserID. Adicionar: True. Registro unico: False. Campo de situacao: Status.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| Login | Login | text | True | 200 caracteres; conjunto: Dados |
| UserName | Nome completo | text | False | 255 caracteres; conjunto: Dados |
| GroupesID | Perfil | integer | True | referencia GROUPES; conjunto: Dados |
| Status | Situação | text | True | ACTIVATED=Ativo; DISABLED=Desativado; 255 caracteres; conjunto: Dados |
| Password | Nova senha (em branco: manter) | password | False | 255 caracteres; conjunto: Dados |

### 4. Grupos - GROUPES

Fonte: RefreshInfoGroup 1222; SetCbbRight 1244; button3_Click 1376.

Chave: GroupeID. Adicionar: False. Registro unico: False. Campo de situacao: nao possui.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| GroupeName | Nome do perfil | text | True | 255 caracteres; conjunto: Dados |
| MachConsult | Linhas / seções · Consultar | boolean | False | conjunto: Configuração da planta |
| MachAjout | Linhas / seções · Adicionar | boolean | False | conjunto: Configuração da planta |
| MachSuppr | Linhas / seções · Remover / desativar | boolean | False | conjunto: Configuração da planta |
| MachModif | Linhas / seções · Editar | boolean | False | conjunto: Configuração da planta |
| CompConsult | Máquinas / equipamentos · Consultar | boolean | False | conjunto: Configuração da planta |
| CompAjout | Máquinas / equipamentos · Adicionar | boolean | False | conjunto: Configuração da planta |
| CompSuppr | Máquinas / equipamentos · Remover / desativar | boolean | False | conjunto: Configuração da planta |
| CompModif | Máquinas / equipamentos · Editar | boolean | False | conjunto: Configuração da planta |
| GroupeConsult | Grupos de pontos · Consultar | boolean | False | conjunto: Configuração da planta |
| GroupeAjout | Grupos de pontos · Adicionar | boolean | False | conjunto: Configuração da planta |
| GroupeSuppr | Grupos de pontos · Remover / desativar | boolean | False | conjunto: Configuração da planta |
| GroupeModif | Grupos de pontos · Editar | boolean | False | conjunto: Configuração da planta |
| NippleConsult | Pontos de lubrificação · Consultar | boolean | False | conjunto: Configuração da planta |
| NippleAjout | Pontos de lubrificação · Adicionar | boolean | False | conjunto: Configuração da planta |
| NippleSuppr | Pontos de lubrificação · Remover / desativar | boolean | False | conjunto: Configuração da planta |
| NippleModif | Pontos de lubrificação · Editar | boolean | False | conjunto: Configuração da planta |
| ConfigSite | Configurar sistema | boolean | False | conjunto: Administração |
| Import | Importar | boolean | False | conjunto: Administração |
| Export | Exportar | boolean | False | conjunto: Administração |
| Backup | Backup | boolean | False | conjunto: Administração |
| Restore | Restaurar | boolean | False | conjunto: Administração |
| AdminPassword | Administrar senhas | boolean | False | conjunto: Administração |
| PlanConsult | Planejamento · Consultar | boolean | False | conjunto: Planejamento |
| PlanAjout | Planejamento · Adicionar | boolean | False | conjunto: Planejamento |
| PlanSuppr | Planejamento · Remover / desativar | boolean | False | conjunto: Planejamento |
| PlanModif | Planejamento · Editar | boolean | False | conjunto: Planejamento |
| RappConsult | Consultar relatórios | boolean | False | conjunto: Relatórios |
| ModLoadData | Carregar dados | boolean | False | conjunto: Módulo |
| ModTranfert | Transferir dados | boolean | False | conjunto: Módulo |
| ModCalib | Calibrar | boolean | False | conjunto: Módulo |
| ModSynch | Sincronizar | boolean | False | conjunto: Módulo |
| ModDelTag | Excluir tag | boolean | False | conjunto: Módulo |
| ModBootLoader | Bootloader | boolean | False | conjunto: Módulo |

### 5. Lubrificadores - LUBRICATOR

Fonte: RefreshInfoGraisseur 1605; RFID 1619-1653; adicionar 2393; modificar 2418; desativar 2445.

Chave: IdLubricator. Adicionar: True. Registro unico: False. Campo de situacao: Status.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| LubricatorName | Nome | text | True | 255 caracteres; conjunto: Dados |
| RFID | RFID (gerado automaticamente) | readonly | False | 255 caracteres; conjunto: Dados |
| Status | Situação | text | True | ACTIVATED=Ativo; DISABLED=Desativado; 255 caracteres; conjunto: Dados |

### 6. Lubrificantes - LUBRICANTS

Fonte: RefreshInfoLub 1590; adicionar 1665; modificar 1694; desativar 1739; substituir 1761.

Chave: LubricantID. Adicionar: True. Registro unico: False. Campo de situacao: LubricantStatus.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| LubricantName | Nome | text | True | 255 caracteres; conjunto: Dados |
| LubricantDensity | Densidade (g/cm³) | decimal | True | conjunto: Dados |
| LubricantStatus | Situação | text | True | ACTIVATED=Ativo; DISABLED=Desativado; 255 caracteres; conjunto: Dados |

### 7. Tipos de componente / ponto - NIPPLES

Fonte: RefreshNippleTab 1810; imagem 1836; adicionar 1858; remover 1885.

Chave: NumNipple. Adicionar: True. Registro unico: False. Campo de situacao: nao possui.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| ImgPath | Imagem do tipo | text | True | 255 caracteres; conjunto: Dados |

### 8. Módulos - MODULE

Fonte: RefreshModule 939; adicionar 1920; modificar 1951; desativar 2000; serial 2110; bootloader 2384.

Chave: IdModule. Adicionar: True. Registro unico: False. Campo de situacao: Statut.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| ModuleName | Nome | text | True | 255 caracteres; conjunto: Dados |
| IdLubrifiant | Lubrificante | integer | True | referencia LUBRICANTS; conjunto: Dados |
| NumSerie | Número de série | text | False | 255 caracteres; conjunto: Dados |
| IncremGrease | Incremento de volume (valor bruto) | numeric-string | True | min 0; max 2147483647; conjunto: Dados |
| P0ref | ADC de pressão zero | numeric-string | True | min 0; max 2147483647; conjunto: Dados |
| PMAXref | ADC de pressão de referência | numeric-string | True | min 0; max 2147483647; conjunto: Dados |
| PMAX | Pressão de referência (valor bruto) | numeric-string | True | min 0; max 2147483647; conjunto: Dados |
| Statut | Situação | text | True | ACTIVATED=Ativo; DISABLED=Desativado; 255 caracteres; conjunto: Dados |

### 9. Anomalias do relatório - ERROR_MSG

Fonte: RefreshMsg 968; adicionar 2027; modificar 2054; remover 2083.

Chave: IdError. Adicionar: True. Registro unico: False. Campo de situacao: nao possui.

| Campo legado | Rotulo web | Tipo | Obrigatorio | Limites / opcoes / referencia |
|---|---|---|---|---|
| ErrorMsg | Descrição da anomalia | text | True | 255 caracteres; conjunto: Dados |

## Regras adicionais implementadas

### Geral

Salvar/cancelar; Company recarrega a arvore. TimeOutLogOut: 0-7200 segundos, zero desabilita; web mede intervalo entre chamadas autenticadas a API e conserva limite absoluto de quatro horas. O aviso de inatividade do desktop nao foi reproduzido. TimeOutModule: 0-255. LanguageUsed vem de LANGUAGES e configura o desktop; a interface web permanece em portugues. LogStatus/LogPath referem-se ao desktop, nao ao ASP.NET/navegador. Seletor de pasta nativo substituido por campo de caminho. NivMsgSecurite: 0 linhas, 1 equipamentos, 2 nenhum. TransfertAllData permanece verdadeiro como imposto no legado.

Unidade padrao nao converte pontos. Dialogo separado e confirmado converte cm3 para gr multiplicando pela densidade, gr para cm3 dividindo, duas casas e arredondamento para par como Math.Round, usando decimal para evitar artefatos binarios. Quantidade negativa/ausente ou densidade ausente/nao positiva cancela a transacao inteira. Outras unidades sao preservadas. Pontos recebem ProgrammedRFID=255, sem programacao fisica. Unidade padrao e conversao sao atomicas.

### Planejado

Tokens 1-7 (segunda-domingo), separados por ponto e virgula. Quotidiennement aceita um ou mais dias; Hebdo exatamente um; DeuxHebdo exatamente dois distintos. Mensuel_Annuel: dia 1-7; WeekMensuel_Annuel: 0 primeira, 1 segunda, 2 terceira, 3 quarta, 4 ultima. Salvar confirmado/cancelar. Tabela inspecionada vazia: sugestoes revisaveis, insercao somente ao salvar. Nao foi copiada checkIfResteNeeded, que limpa a configuracao durante consulta de tokens invalidos. Consultar na web nao escreve. Geracao SQL de rotas continua fora deste modulo.

### Usuarios

Senha obrigatoria ao criar, sem conta temporaria/senha padrao embutida. Senha existente nunca retornada/exibida/auditada. Na edicao, campo vazio preserva credencial; nova senha exige repeticao e confirmacao do formulario. ADMIN protegido como no legado; conta conectada nao pode desativar a si mesma nem mudar seu login/perfil/situacao na sessao. Login duplicado rejeitado. Desativacao preserva GroupesID; nao reproduz o erro legado que troca grupos 2/3 por 7/9. ConfigSite + AdminPassword exigidos no servidor. Credenciais permanecem compativeis com o desktop; nenhuma senha real alterada nos testes.

### Grupos

33 direitos, distribuidos em informacao do perfil, planta, administracao, planejamento, relatorios e modulo. Seis entradas subordinadas do menu abrem o mesmo formulario completo, agrupado. Permitir/negar todos por conjunto; nome e direitos salvos atomicamente. Sem criar/excluir perfis, pois o legado nao oferece essas acoes. Exige ConfigSite + AdminPassword; impede remover os ultimos direitos administrativos de um perfil ativo. USER_RIGHT ausente/duplicado gera conflito, nao permissao implicita. AdminPassword e campo proprio, nao copia invisivel de ConfigSite; ModBootLoader e gravado, corrigindo a omissao do handler legado.

### Lubrificadores

Nome unico, criar/editar/desativar/reativar. RFID somente leitura, hexadecimal de dez posicoes: 0x6000000000 + IdLubricator. Criacao usa OUTPUT INSERTED, nao MAX concorrente. Edicao preserva RFID valido normalizado (10 hexadecimais), corrige antigos invalidos pela mesma formula. Atualiza DateModifGraisseurs/DateModifString. Nao grava RFID fisico.

### Lubrificantes

Nome unico; densidade de 0,01 a 9999, com ate duas casas decimais (decimal(18,2)), sugestao 0,9. Criar/editar/desativar/reativar preservam vinculos/historico. Substituir cria novo nome/densidade/situacao, atualiza TRANSPONDERS.LubricantsID e MODULE.IdLubrifiant, desativa anterior e marca pontos para programacao futura, atomicamente. Dialogo com confirmacao especifica. Nao converte quantidades automaticamente.

### Tipos de componente/ponto

Upload PNG/JPEG/GIF/BMP ate 1 MB substitui seletor Windows, valida assinatura binaria/tamanho, nome aleatorio fora de wwwroot. Nao aceita novo caminho arbitrario do cliente. Previa autenticada por ID e ConfigSite somente de arquivo registrado, com formato/tamanho verificados. Imagem inexistente nao expoe outro arquivo. Adicionar/trocar imagem; remover associacao confirmado, bloqueando tipo usado por modulo ou ponto. Arquivo original nao e apagado. Banco tinha tres registros com caminho vazio: preservados e editaveis para receber imagem.

### Modulos

Cadastro/calibracao persistidos no SQL; quatro parametros numericos como strings inteiras nao negativas ate Int32.MaxValue; ADC referencia maior que ADC zero; serie nao vazia unica. Novo: RefNipple=1 como legado, data inicial atual, sugestoes 655/0/4095/70000. Edicao preserva RefNipple e DateLastTransfert. Criar/editar/desativar/reativar implementados.

**Pendente de integracao fisica:** detectar IP, ler serie via protocolo, enviar calibracao, bootloader e depuracao. Legado usa NewModuleNetwork e pacotes/janelas de hardware. Nao ha coluna IP em MODULE. Salvar cadastro NAO calibra/transmite; nao foi criado sucesso simulado.

### Anomalias

Descricao explicita ao criar, editar, remover confirmado. Duplicacoes rejeitadas. Anomalia usada em HISTORY.IdError nao pode ser removida para preservar relatorios; demais exclusao fisica confirmada. Banco inspecionado vazio, sem insercao automatica de teste.

## API, autorizacao e persistencia

- GET /api/configuration; POST /api/configuration/action; GET /api/configuration/image/{id}.
- ConfigSite no servidor; AdminPassword adicional para usuarios/perfis. Autenticacao, fonte SQL, Origin e X-Mint-Request no POST.
- Escrita acompanha MINT_SQL_TREE_WRITES=true; iniciador -SomenteLeitura bloqueia.
- Tabelas/colunas compiladas, SQL parametrizado, validacao independente de HTML, textos ate 255 caracteres.
- If-Match obrigatorio: 428 ausente, 412 obsoleto. SHA256 do snapshot consistente, incluindo quantidades/vinculos de pontos. Hash interno de credenciais invalida versao, mas nunca sai em resposta/auditoria.
- SERIALIZABLE, HOLDLOCK, XACT_ABORT, ANSI_WARNINGS, ARITHABORT. Auditoria anterior sem senhas em App_Data/SqlChanges, com usuario/acao/data; nao e backup integral do banco.
- Imagens fora de wwwroot. Arquivo pode ficar orfao se commit SQL falhar depois da escrita; nao e servido sem associacao registrada.
- preview=true executa SQL e ROLLBACK. INSERT preview nao executado no banco real: identity pode consumir numeros mesmo com rollback.
- Nao migrado Ctrl+D oculto em MsgDefault, que apaga multiplas tabelas: manutencao destrutiva, nao configuracao ordinaria. Nenhuma limpeza executada.

## Verificacoes

- Build sem erros/avisos; 120 verificacoes de schema, obrigatorios, limites, dias, senhas, arredondamento e ConfigSite.
- DOM simulado: nove abas, seis entradas de direitos, envio tipado/If-Match/confirmacao, senha vazia, perfil sem edicao, upload e resposta obsoleta. Nao equivale a QA visual no navegador.
- SQL real com rollback: Geral, Grupos, Lubrificadores, Lubrificantes, Modulo e conversao; snapshot identico depois de cada rollback; resposta/auditoria sem senhas/fingerprints.
- Planejado/Anomalias vazios e tipos sem imagem. Criacao/upload nao testados no SQL real; regras/telas verificadas offline.
- Regressoes: 100 smoke HTTP, 73 fluxos, 13 arvore, 69 acoes, 86 autorizacao e menus/atalhos.

Comandos: `dotnet run --project tests/ConfigurationRules`; `node web/tests/configuration_web.test.cjs`; `powershell -File web/tests/legacy_login.ps1 -UsarCredencialExistente -TestarConfiguracao`.
