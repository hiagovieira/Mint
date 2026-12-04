# SLI — levantamento e implementação das ações da árvore

**Atualização posterior:** gravações da árvore no SQL foram implementadas e podem ser habilitadas. Consulte `MIGRACAO_WEB_SQL_ESCRITA.md`; os trechos de limitação SQL abaixo registram o estado da etapa original deste levantamento.

## Escopo examinado
`FenPrincipal.cs`, `FenPrincipal.Designer.cs`, catálogo extraído dos resources (`legacy-menus.json`), `Machinery.cs`, `Components.cs`, `Transponders.cs`, `Block.cs`, `GroupTransponder.cs`, `MINTDataSet.xsd` e controle de perfil `USER_RIGHT`.

Foram identificadas **30 opções contextuais em oito menus**, além de seleção, atualização, expansão global e arrastar/soltar. O inventário `MIGRACAO_WEB_ARVORE_ACOES.json` registra opção, nó, handler e linha. Quatro opções do menu de bloco existem no Designer, mas não têm evento Click conectado nesta cópia do legado: excluir bloco, detalhes, expandir e ocultar. No web essas ações são funcionais no painel do nó.

## Hierarquia e seleção
- `CreateTreeview`: empresa de `CONFIG.Company` → `MACHINERY` → `COMPONENTS` → pontos/blocos em `TRANSPONDERS`.
- `PointType=1`: individual. `PointType=2`: bloco/ponto de bloco. `BLOCK` com `IdParentNipple=-1` marca o pai; demais vínculos apontam ao pai.
- `treeView_AfterSelect`: abre o cadastro do item, verificando `MachConsult`, `CompConsult` ou `NippleConsult`. `treeView_NodeMouseClick` também seleciona no clique direito.
- `treeViewGroup_AfterSelect`: só abre o cadastro para o nó de grupo `P`; abertura dos demais tipos está comentada.
- No web, selecionar ou clicar com o botão direito mostra detalhes e ações na área principal. A árvore continua no menu lateral, em Visão geral.

## Ações verificadas e destino web
| Nó | Legado | Web |
|---|---|---|
| Planta | Adicionar linha, totais, expandir/ocultar | Botão da raiz, detalhes, controles globais e do ramo |
| Linha/seção | Adicionar equipamento, remover linha, totais, expandir/ocultar | Adição já vinculada à linha, edição, desativação/reativação em cascata, detalhes |
| Equipamento | Adicionar ponto/bloco, remover equipamento, totais, expandir/ocultar | Formulário compartilhado, tipo individual/bloco, edição, cascata, detalhes |
| Ponto | Consultar/editar pelo cadastro, remover | Detalhes, edição, desativação/reativação, cópia |
| Bloco | `ajouterNippleAuBloc...` abre `Block`; cadastro permite remoção do conjunto | Adicionar filho herdando equipamento/lubrificante/estado, edição, cascata, cópia, expandir/recolher |
| Filho de bloco | Consulta/edição, desativação | Mesmo cadastro, copiar; adicional reversível “Retirar do bloco” vira ponto individual |
| Grupos | Criar, editar, desativar, detalhar, expandir/ocultar | Cadastro de grupos já existente; associação/retirada da linha também no painel da árvore |
| Linha no grupo | `InsertMachineInGroupe` e `supprimerToolStripMenuItem_Click` alteram `ListeNumMachine` | Associação/retirada sem duplicar IDs, reconciliação dos pontos por regras do grupo |

O editor da árvore reutiliza o editor de cadastros: não existe uma segunda implementação dos campos. Ações de edição estrutural usam um único serviço atômico.

## Arrastar/soltar: é cópia, não movimento
Embora o desktop anuncie `DragDropEffects.Move`, os handlers executam INSERT e preservam a origem:
- `InsertNipple`: ponto → equipamento (novo individual) ou ponto → bloco, exigindo mesmo equipamento, lubrificante e estado em `GraisseurCompatibleWithGroup`.
- `InsertComponent`: equipamento → linha, copiando pontos e vínculos dos blocos.
- `InsertGroup`: bloco → equipamento, copiando pai e filhos.
- `InsertMachineInGroupe`: linha → grupo apenas associa a linha; não duplica a planta.

No web, arrastar equipamentos/pontos/blocos para destinos estruturais válidos abre confirmação de **cópia**, com destino pré-selecionado. Há também “Copiar para…” para teclado/toque. A associação a grupos fica no botão próprio da linha. Não foi inventada uma operação de movimento destrutivo que não existe nesses handlers.

Cópias recebem IDs novos, vínculos internos remapeados, RFID vazio e última lubrificação vazia. O cadastro copiado recebe indicação de cópia no nome. O web não incrementa/programa o RFID físico nem copia histórico de execução. O legado usa a tabela `RFID` e sinalizadores de reprogramação; `Block.cs` também reutiliza o RFID do pai nos filhos. Essa integração física permanece fora do ambiente web isolado.

## Remover: comportamento e diferenças deliberadas
- `Machinery.BokSupprimer_Click`: desativa linha, equipamentos/pontos e retira a linha dos grupos. O código inspecionado usa `MachineryID` onde deveria identificar o componente na chamada de atualização; esse erro não foi reproduzido.
- `Components.bokSupprimer_Click`: desativa equipamento e pontos.
- `Transponders.bokSupprimer_Click`: desativa ponto ou bloco/filhos; para bloco também apaga vínculos `BLOCK`.
- `GroupTransponder`: desativa o grupo e limpa sua associação dos pontos.

No web, **remover pela árvore é desativação reversível em cascata**, confirmada na interface. Registros, vínculos de blocos e associações de linhas a grupos são preservados para permitir reativação. Relatórios de rota já descartam pais/pontos desativados. A retirada explícita de uma linha de um grupo remove a associação e reconcilia os pontos. Grupo sem linhas é válido, como o resultado possível da operação legada de retirada. Nenhuma exclusão física é executada.

## API, concorrência e perfil
- `GET /api/plant-tree`: fonte local retorna snapshot sob lock e versão global da planta. SQL mantém consultas apenas SELECT.
- `POST /api/plant-tree/action`: ações `create`, `edit`, `copy`, `deactivate`, `reactivate`, `detach`, `group-add`, `group-remove`.
- Toda alteração exige `If-Match`. Versão ausente: 428; desatualizada: 412. Repetir o mesmo envio após gravar não duplica a operação.
- Operação inteira é validada e persistida uma vez. Falha restaura memória e mantém disco anterior. Limite de 5.000 cadastros afetados por operação.
- Vínculos locais de blocos ficam em `__plant` no mesmo JSON: pai/filho existentes, sem ciclos, sem filho em dois blocos e com equipamento/lubrificante/estado compatíveis. Edições/importações genéricas também verificam esses vínculos.
- Perfil é conferido no servidor em `LegacyPermissions.DemandPlant`, incluindo direitos dos descendentes copiados/desativados. O cliente não concede direitos.
- `Ajout`: inclusão/cópia; `Modif`: editar/reativar/desvincular; `Suppr`: desativar. Grupos exigem `GroupeConsult`, `GroupeModif`, `NippleModif`, além de `MachConsult`.

## Limites que permanecem
**As gravações são implementadas nos dados locais isolados. O SQL real continua em somente leitura**, inclusive para administradores. Não houve execução de DML/DDL no banco legado. Habilitar gravações SQL, atualização de `DATE_MODIF`, logs legados, RFID e sincronização com módulo exige uma etapa própria de integração transacional.

A segunda árvore completa de grupos/rotas do desktop não foi criada nesta etapa; o cadastro de grupos e as operações de associação da linha estão disponíveis. Importação/exportação da árvore completa em Excel, presentes em outras entradas do menu do desktop, não se confundem com o CSV de cadastros e continuam pendentes. O formulário em grade de `Block.cs` adiciona vários filhos de uma vez; no web cada filho é adicionado pelo editor compartilhado, com persistência atômica individual.

## Conferência executável
- `dotnet run --project tests/TreeAuthorization/TreeAuthorization.csproj`: 86 verificações de autorização, usando o mesmo arquivo de regras da produção e sem banco.
- `web/tests/plant_actions.py`: criação, cópia de equipamentos/blocos, novos IDs, vínculos remapeados, RFID não duplicado, conflitos, cascata, retirada do bloco, grupos vazios, atomicidade e reinício.
- `web/tests/menus_web.test.cjs`: DOM simulado, árvore/contexto, navegação e perfil.
- `web/tests/legacy_login.ps1 -UsarCredencialExistente`: autenticação e árvore SQL; confirma bloqueio das mutações SQL sem executar gravações.
- `smoke_web.py`, `workflows_web.py`, `plant_web.py`: regressões das funções existentes.

Não equivale a QA visual em navegador ou a validação de operação física com módulo.
