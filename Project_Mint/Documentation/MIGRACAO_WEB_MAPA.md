# Mapa da migração MINT para web

## Evidências e responsabilidade

Inventário levantado pelo coordenador a partir dos arquivos locais e consolidado pelo agente `mapeamento`. Os subagentes desta sessão não receberam ferramentas: entregaram análise/código/testes por mensagem; o coordenador fez as leituras, gravações e execuções. Não foi acessado banco de produção nem equipamento.

O inventário estrutural está em `MIGRACAO_WEB_INVENTARIO.json`: **42 telas, 40 estruturas de dados do XSD, 12 relatórios RDLC e 1.163 métodos identificados por análise textual**. Contagens incluem estruturas auxiliares; não equivalem a tabelas físicas verificadas. A extração de métodos por regex não substitui análise semântica ou execução.

## Arquitetura legada

- `Project_Mint.csproj`: Windows Forms, .NET Framework 4.8, aplicação `Licorne`.
- `Program.cs`: inicia `Login`; aplicação periódica da tradução portuguesa por `Data/ComboBoxItem.cs` (`UiTranslation`). Não é uma aplicação web existente.
- `Login.cs`, `Data/Users.cs`: usuário obtido pelo `USERSTableAdapter.GetDataBy(login)`; comparação direta `u.Password == TxtPassword.Text`. A estratégia web inicial é separada, não uma migração dessas identidades.
- `FenPrincipal.cs`: navegação/hierarquia, máquinas, componentes, pontos, grupos, configuração, calendário, planejamento, estatísticas, pesquisa, leitura e relatórios.
- `MINTDataSet.xsd` e `MINTDataSet.Designer.cs`: DataSet tipado e TableAdapters SQL Server. XSD contém 38 restrições `unique` e 390 definições de comandos (170 Select, 48 Insert, 91 Update, 81 Delete). Isso não demonstra quantidade de consultas únicas ou ausência de relacionamentos no banco.
- `Data/`: DTOs de usuários, endereço, grafo, rotas, regiões de memória, zonas 3/4/5/6 e arquivos binários. Parte serve à representação de comunicação, não à persistência web.
- `Licensing.cs`, `Data/Fingerprint.cs`, `GenerateKey.cs`: licenciamento e identificação do computador; compatibilidade e estratégia para servidor ainda pendentes.
- `Reporting/`: modelos RDLC; migração precisa comparar conteúdo, filtros e totais, não apenas criar páginas com os mesmos títulos.

## Domínios

| Domínio | Entidades/estruturas XSD |
|---|---|
| Hierarquia | MACHINERY, COMPONENTS, TRANSPONDERS, BLOCK |
| Lubrificação | LUBRICANTS, GREASE_TYPE, LUBRICATOR, NIPPLES, RFID |
| Grupos e rotas | GROUP_TRANSPONDERS, SCHEDULES, PERIODICITY, CONFIG_PLANNING, INDEX_TRANSPONDER_AGENDA |
| Acesso | USERS, GROUPES, USER_RIGHT |
| Configuração | MODULE, CONFIG, DATE_MODIF, LANGUAGES, DEBUG |
| Histórico | HISTORY, HISTORY_REPORT, HISTORY_CALIBRATION, HISTORY_SEND_DATA, HISTORY_SEARCH, HISTORY_LUBRICATOR, HISTORY_REPORT_COMMENT |
| Relatórios/auditoria | REPORT_MANU_HISTORY, ReportView, RapportTab*, RapportGraph*, LOG, ERROR_MSG |

Relação inicial comprovada pelos campos: `MACHINERY.MachineID → COMPONENTS.MachineryID → TRANSPONDERS.ComponentID`; ponto referencia `LUBRICANTS` por `LubricantsID`. Constraints reais, cascatas, índices, procedures, triggers e versão efetiva do servidor não foram consultados.

## Regras e diferenças

- `Machinery.cs`: verifica número de máquina existente antes de incluir (`NumExist`). Web inicial exige número inteiro não negativo e único.
- `Components.cs`: vínculo com máquina; a web valida a existência no armazenamento isolado.
- `Transponders.cs`: tolerâncias, bloco, enchimento, quantidades, referência e data de lubrificação. A web inicial só contém subconjunto; tolerâncias, blocos, anomalias e regras de operação **não migrados**.
- `SCHEDULES` na web é cadastro de data, não geração/execução de rotas, recorrência ou calendário operacional.
- `MODULE` na web é cadastro de nome/série/situação, não comunicação, transferência ou calibração.
- Unidades e status ficam como texto nesta etapa: seus domínios legados ainda precisam ser verificados.
- Usuários/grupos/permissões legados não devem ser substituídos silenciosamente por um único operador. Login local é exclusivo da demonstração.
- Datas do agendamento web são datas civis `AAAA-MM-DD`; o XSD tem `dateTime`. A integração futura precisa de conversão explícita.

## Equipamentos e rede

Fonte: `DOCUMENTACAO_COMUNICACAO_MODULO_NOVO.md` e arquivos `NewModule*.cs`.

`NewModuleNetwork` centraliza IP e URLs; IP salvo em `%AppData%/Project_Mint/new-module-ip.txt`. Comunicação ativa documentada: HTTP porta 80.

| Endpoint | Finalidade documentada |
|---|---|
| GET `/getdatas.api` | Conexão e dados base |
| GET `/getdatas.api?route` | Rotas |
| GET `/getdatas.api?registers` | Descarga, quando o firmware suporta |
| POST `/rpc.api` | JSON-RPC, cadastros/comandos |
| GET `/route.api?uuid=...` | Inclusão de rota ponto a ponto, apesar do verbo GET |
| GET `/tag.api` | Leitura/verificação |
| GET `/erasetag.api` | Apagamento, apesar do verbo GET |
| POST `/ota.api` | Atualização de firmware |
| POST `/rpc.api` | Reinício após OTA, conforme comando |

`TransfertData` envia usuários, base selecionada e rota, um por vez, com pausas obrigatórias para evitar reinício/travamento. Integração futura deve ficar em serviço backend/local com acesso à rede privada, fila por módulo, exclusão mútua, timeout, progresso, diagnóstico e tratamento de falha parcial. Não repetir automaticamente operações cujo efeito não é idempotente. Não conectar o browser diretamente à rede industrial.

A documentação informa remoção da comunicação ativa HID/WinUSB antiga; arquivos/classes binárias remanescentes não provam uso atual. Nenhum endpoint de equipamento foi chamado nesta tarefa.

## Implementação web entregue nesta etapa

`web/`, ASP.NET Core .NET 10, frontend HTML/CSS/JS sem bibliotecas externas. Sete cadastros: MACHINERY, COMPONENTS, LUBRICANTS, TRANSPONDERS, LUBRICATOR, MODULE, SCHEDULES. Consulta, criação e edição; sem exclusão.

Persistência JSON **demonstrativa e isolada**, inicialmente vazia. Não lê `app.config`, `Config.xml`, senhas, banco SQL Server ou IP do legado. Não há migração automática de dados.

## Prevenção de repetição

- Um catálogo de entidades/campos alimenta validação, formulário e tabela; um serviço de gravação, sem sete CRUDs copiados.
- IDs gerados no servidor, referências verificadas e rejeição de payloads com campos JSON repetidos/desconhecidos.
- Unicidade de número de máquina, nome de lubrificante, RFID nos respectivos cadastros e série de módulo; comparação textual sem diferença de caixa e com normalização Unicode.
- Rejeição de registro integralmente idêntico; nomes de componentes não são arbitrariamente declarados únicos globalmente.
- Arquivo de lock impede processos concorrentes no mesmo diretório; gravação serializada e troca de arquivo temporário; edição usa `If-Match` para detectar sobrescrita concorrente.
- Importações e recebimentos futuros exigem chave de origem/idempotência/transação. A web atual não garante deduplicação de fluxos que ainda não existem.

## Etapas para concluir a migração integral

1. Validar esquema e amostra anonimizada do SQL Server e decidir implantação servidor/rede.
2. Implementar repositório SQL e migração controlada; autenticação, hash de senha e permissões por grupo. Não copiar a comparação de senha do desktop.
3. Concluir regras/campos da hierarquia, grupos, blocos e configurações.
4. Migrar recorrências, calendário e ciclo de rota completo, com comparação de casos reais.
5. Implementar serviço de módulo HTTP e testar primeiro com simulador; OTA, limpeza e apagamento separados de consultas.
6. Migrar importação, histórico, indicadores, exportação e os 12 relatórios, comparando totais.
7. Validar licenciamento, e-mail, backup/restore, observabilidade, acesso concorrente e homologação.

**Não há paridade integral nem liberação de produção nesta entrega.** O mapa é estrutural; a equivalência de cada método ainda requer auditoria detalhada/testes.

## Matriz automática de telas

| Tela / arquivo | M?todos detectados | TableAdapters referidos | Situa??o |
|---|---:|---|---|
| `Analyse.cs` | 21 | `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `HISTORYTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter`, `mACHINERYTableAdapter` | Pendente; n?o migrada |
| `BackGround.cs` | 0 |  | Pendente; n?o migrada |
| `Block.cs` | 5 | `BLOCKTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `Bootloader.cs` | 27 |  | Pendente; n?o migrada |
| `Calendar.cs` | 31 | `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `HISTORYTableAdapter`, `HISTORY_REPORTTableAdapter`, `INDEX_TRANSPONDER_AGENDATableAdapter`, `LUBRICANTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `PERIODICITYTableAdapter`, `SCHEDULESTableAdapter`, `TRANSPONDERSTableAdapter`, `tRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `Calibration.cs` | 55 | `CONFIGTableAdapter`, `HISTORY_CALIBRATIONTableAdapter`, `MINTDataSetTableAdapter`, `MODULETableAdapter` | Pendente; n?o migrada |
| `ChangeNippleGroup.cs` | 7 | `COMPONENTSTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `ChoixActionModule.cs` | 45 | `LUBRICATORTableAdapter`, `MINTDataSetTableAdapter`, `USER_RIGHTTableAdapter` | Pendente; n?o migrada |
| `Components.cs` | 40 | `COMPONENTSTableAdapter`, `DATE_MODIFTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter`, `USER_RIGHTTableAdapter`, `cOMPONENTSTableAdapter`, `mACHINERYTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `Configurations.cs` | 139 | `BLOCKTableAdapter`, `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `CONFIG_PLANNINGTableAdapter`, `DATE_MODIFTableAdapter`, `ERROR_MSGTableAdapter`, `GROUPESTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `HISTORYTableAdapter`, `HISTORY_CALIBRATIONTableAdapter`, `HISTORY_LUBRICATORTableAdapter`, `HISTORY_REPORTTableAdapter`, `HISTORY_SEARCHTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `LUBRICANTSTableAdapter`, `LUBRICATORTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `MODULETableAdapter`, `NIPPLESTableAdapter`, `PERIODICITYTableAdapter`, `SCHEDULESTableAdapter`, `TRANSPONDERSTableAdapter`, `USERSTableAdapter`, `USER_RIGHTTableAdapter`, `lANGUAGESTableAdapter`, `lUBRICANTSTableAdapter`, `nIPPLESTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `DataRead.cs` | 116 | `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `ERROR_MSGTableAdapter`, `HISTORYTableAdapter`, `HISTORY_CALIBRATIONTableAdapter`, `HISTORY_LUBRICATORTableAdapter`, `HISTORY_REPORTTableAdapter`, `HISTORY_REPORT_COMMENTTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `LUBRICATORTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `MODULETableAdapter`, `SCHEDULESTableAdapter`, `TRANSPONDERSTableAdapter`, `eRROR_MSGTableAdapter` | Pendente; n?o migrada |
| `DataReadExcel.cs` | 10 | `COMPONENTSTableAdapter`, `ERROR_MSGTableAdapter`, `HISTORYTableAdapter`, `HISTORY_LUBRICATORTableAdapter`, `HISTORY_REPORTTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `REPORT_MANU_HISTORYTableAdapter`, `TRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `Debug.cs` | 7 |  | Pendente; n?o migrada |
| `DetailGraph.cs` | 4 | `HISTORYTableAdapter`, `MINTDataSetTableAdapter` | Pendente; n?o migrada |
| `Details.cs` | 0 |  | Pendente; n?o migrada |
| `FenPrincipal.cs` | 189 | `BLOCKTableAdapter`, `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `DATE_MODIFTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `HISTORYTableAdapter`, `HISTORY_CALIBRATIONTableAdapter`, `HISTORY_LUBRICATORTableAdapter`, `HISTORY_REPORTTableAdapter`, `HISTORY_REPORT_COMMENTTableAdapter`, `HISTORY_SEARCHTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `INDEX_TRANSPONDER_AGENDATableAdapter`, `LUBRICANTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `NIPPLESTableAdapter`, `PERIODICITYTableAdapter`, `QueriesTableAdapter`, `RFIDTableAdapter`, `SCHEDULESTableAdapter`, `TRANSPONDERSTableAdapter`, `USER_RIGHTTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `FormLoading.cs` | 0 |  | Pendente; n?o migrada |
| `GenerateKey.cs` | 9 | `CONFIGTableAdapter`, `MINTDataSetTableAdapter` | Pendente; n?o migrada |
| `GroupTransponder.cs` | 33 | `COMPONENTSTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `LUBRICANTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter`, `USER_RIGHTTableAdapter`, `gROUP_TRANSPONDERSTableAdapter`, `lUBRICANTSTableAdapter`, `mACHINERYTableAdapter`, `nIPPLESTableAdapter` | Pendente; n?o migrada |
| `Info.cs` | 1 |  | Pendente; n?o migrada |
| `Login.cs` | 12 | `CONFIGTableAdapter`, `DATE_MODIFTableAdapter`, `MINTDataSetTableAdapter`, `lANGUESTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `Machinery.cs` | 34 | `COMPONENTSTableAdapter`, `DATE_MODIFTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter`, `USER_RIGHTTableAdapter`, `mACHINERYTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `PDM_Visu.cs` | 2 | `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `LUBRICANTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `NIPPLESTableAdapter`, `TRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `Planification.cs` | 55 | `CONFIG_PLANNINGTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `INDEX_TRANSPONDER_AGENDATableAdapter`, `MINTDataSetTableAdapter`, `PERIODICITYTableAdapter`, `SCHEDULESTableAdapter`, `TRANSPONDERSTableAdapter`, `USER_RIGHTTableAdapter`, `gROUP_TRANSPONDERSTableAdapter`, `sCHEDULESTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `RapportConsommations.cs` | 7 | `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `HISTORYTableAdapter`, `LUBRICANTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `mACHINERYTableAdapter` | Pendente; n?o migrada |
| `RapportMensuel.cs` | 10 | `HISTORYTableAdapter`, `MINTDataSetTableAdapter`, `tRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `RapportNbrAnomalies.cs` | 10 | `HISTORYTableAdapter`, `MINTDataSetTableAdapter`, `mACHINERYTableAdapter` | Pendente; n?o migrada |
| `RapportNipple.cs` | 9 | `COMPONENTSTableAdapter`, `HISTORYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter`, `cOMPONENTSTableAdapter`, `mACHINERYTableAdapter`, `tRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `ReportCalibration.cs` | 6 | `HISTORY_CALIBRATIONTableAdapter`, `MINTDataSetTableAdapter`, `hISTORY_CALIBRATIONTableAdapter` | Pendente; n?o migrada |
| `ReportIndex.cs` | 8 |  | Pendente; n?o migrada |
| `ReportingTournee.cs` | 3 | `HISTORYTableAdapter`, `HISTORY_REPORTTableAdapter`, `MINTDataSetTableAdapter`, `RapportGraphAnomalieTableAdapter`, `RapportGraphEffTableAdapter`, `RapportTabAnomalieTableAdapter`, `RapportTabEffTableAdapter`, `RapportTabGraisseurTableAdapter`, `RapportTabNonEffTableAdapter`, `RapportTabTagProgTableAdapter`, `ReportViewTableAdapter`, `TRANSPONDERSTableAdapter`, `hISTORYTableAdapter`, `hISTORY_REPORTTableAdapter`, `rapportGraphAnomalieTableAdapter`, `rapportGraphEffTableAdapter`, `rapportTabAnomalieTableAdapter`, `rapportTabEffTableAdapter`, `rapportTabGraisseurTableAdapter`, `rapportTabNonEffTableAdapter`, `rapportTabTagProgTableAdapter`, `tRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `ReportingView.cs` | 1 | `ReportViewTableAdapter` | Pendente; n?o migrada |
| `ReportingViewAction.cs` | 1 | `ReportViewTableAdapter` | Pendente; n?o migrada |
| `ReportManuAssociation.cs` | 9 | `COMPONENTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `REPORT_MANU_HISTORYTableAdapter`, `TRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `ReportTournee.cs` | 26 | `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `ERROR_MSGTableAdapter`, `HISTORYTableAdapter`, `HISTORY_LUBRICATORTableAdapter`, `HISTORY_REPORTTableAdapter`, `HISTORY_REPORT_COMMENTTableAdapter`, `LUBRICANTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `RapportGraphAnomalieTableAdapter`, `RapportGraphEffTableAdapter`, `RapportTabAnomalieTableAdapter`, `RapportTabEffTableAdapter`, `RapportTabGraisseurTableAdapter`, `RapportTabNonEffTableAdapter`, `RapportTabTagProgTableAdapter`, `TRANSPONDERSTableAdapter`, `eRROR_MSGTableAdapter` | Pendente; n?o migrada |
| `Search.cs` | 6 | `HISTORY_SEARCHTableAdapter`, `MINTDataSetTableAdapter`, `hISTORY_SEARCHTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `SendMail.cs` | 0 |  | Pendente; n?o migrada |
| `Statistic.cs` | 9 | `COMPONENTSTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `TRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `TransfertData.cs` | 154 | `BLOCKTableAdapter`, `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `DATE_MODIFTableAdapter`, `DEBUGTableAdapter`, `ERROR_MSGTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `HISTORYTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `INDEX_TRANSPONDER_AGENDATableAdapter`, `LUBRICANTSTableAdapter`, `LUBRICATORTableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `MODULETableAdapter`, `REPORT_MANU_HISTORYTableAdapter`, `ReportViewTableAdapter`, `SCHEDULESTableAdapter`, `TRANSPONDERSTableAdapter`, `lUBRICATORTableAdapter`, `mODULETableAdapter`, `tRANSPONDERSTableAdapter` | Pendente; n?o migrada |
| `Transponders.cs` | 56 | `BLOCKTableAdapter`, `COMPONENTSTableAdapter`, `CONFIGTableAdapter`, `DATE_MODIFTableAdapter`, `ERROR_MSGTableAdapter`, `GROUP_TRANSPONDERSTableAdapter`, `HISTORYTableAdapter`, `HISTORY_SEND_DATATableAdapter`, `MACHINERYTableAdapter`, `MINTDataSetTableAdapter`, `RFIDTableAdapter`, `TRANSPONDERSTableAdapter`, `USER_RIGHTTableAdapter`, `bLOCKTableAdapter`, `cOMPONENTSTableAdapter`, `gROUP_TRANSPONDERSTableAdapter`, `lUBRICANTSTableAdapter`, `mACHINERYTableAdapter`, `nIPPLESTableAdapter`, `tRANSPONDERSTableAdapter` | Subconjunto demonstrativo; sem paridade |
| `Waiting.cs` | 2 |  | Pendente; n?o migrada |
| `Warning.cs` | 4 |  | Pendente; n?o migrada |

## Relat?rios RDLC inventariados

- `Reporting\ReportTournee.rdlc` ? pendente
- `Reporting\ReportTourneeAction.rdlc` ? pendente
- `Reporting\ReportTourneeAction_en.rdlc` ? pendente
- `Reporting\ReportTourneeAction_fr.rdlc` ? pendente
- `Reporting\ReportTourneeAction_pt.rdlc` ? pendente
- `Reporting\ReportTourneeImport.rdlc` ? pendente
- `Reporting\ReportTourneeImport_en.rdlc` ? pendente
- `Reporting\ReportTourneeImport_fr.rdlc` ? pendente
- `Reporting\ReportTourneeImport_pt.rdlc` ? pendente
- `Reporting\ReportTournee_en.rdlc` ? pendente
- `Reporting\ReportTournee_fr.rdlc` ? pendente
- `Reporting\ReportTournee_pt.rdlc` ? pendente
