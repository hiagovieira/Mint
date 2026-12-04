# Árvore da planta em Visão geral

**Atualização:** as ações da árvore também gravam no SQL quando habilitadas. Configuração, testes e limites atuais estão em `MIGRACAO_WEB_SQL_ESCRITA.md`.

Referência: `FenPrincipal.CreateTreeview`, `AddMachineNodesToTreeView`, `AddSubMachineNodesToTreeView`, `AddSubComponentNodesToTreeView`, `AddBlockChildNodesToTreeView` e consultas `BLOCK` no `MINTDataSet.xsd`.

Hierarquia: `CONFIG.Company` → `MACHINERY` → `COMPONENTS` → `TRANSPONDERS`.
Pontos individuais têm `PointType=1`; blocos têm `PointType=2`. O vínculo `BLOCK.IdParentNipple=-1` identifica o ponto pai do bloco; os outros vínculos associam `IdNipple` ao pai. A consulta web não expõe outras configurações da empresa. Todos os estados permanecem visíveis, como na montagem legada.

Localização: menu lateral, imediatamente abaixo de **Visão geral**. A árvore permanece disponível durante a navegação pelos cadastros. Selecionar um item abre os detalhes e ações na área principal de Visão geral. Inclui ordenação por nome, pesquisa com preservação dos ancestrais, expandir/recolher e atualizar. Links levam ao cadastro do nível. Menus originais continuam disponíveis na barra; a cópia por arraste e edição estrutural operam nos dados locais isolados.

`GET /api/plant-tree` exige autenticação e `MachConsult` no modo legado. Níveis inferiores são retornados somente com `CompConsult` e `NippleConsult`; as restrições são sinalizadas na interface. SQL e dados locais permanecem separados. A raiz SQL usa o nome da empresa; a raiz local usa “Planta local”, sem inventar ou copiar os dados da empresa. Vínculos locais de blocos são persistidos em `__plant`, sem criar tabelas no SQL.

As ações de adicionar, editar, desativar/reativar em cascata, copiar por formulário/arraste e associar linhas a grupos foram implementadas em dados locais. Levantamento completo e diferenças: `MIGRACAO_WEB_ARVORE_ACOES.md` e inventário de 30 opções em `MIGRACAO_WEB_ARVORE_ACOES.json`.

SQL exclusivamente SELECT. Limite: 50.000 registros por nível e vínculos de blocos. Registros com vínculos ausentes não são reparentados arbitrariamente; inconsistências identificadas são sinalizadas. A árvore limpa dados no logout e na troca de fonte, descartando respostas antigas. Esta é uma visão de consultas paginadas, não um snapshot transacional contra alterações concorrentes feitas no desktop.

Testes: `web/tests/plant_web.py` (API local); `web/tests/menus_web.test.cjs` (hierarquia, blocos, busca, detalhes, expansão e limpeza em DOM simulado); `web/tests/legacy_login.ps1 -UsarCredencialExistente` (consulta real SQL, sem escrita). Não houve QA visual em navegador.
