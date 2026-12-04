# Auditoria de integração da modernização visual — SLI WEB

Data: 04/12/2026. Inspeção estática somente leitura do código; nenhuma operação física, SQL ou de autenticação executada. O único arquivo produzido por esta auditoria é este relatório. As referências de linha são da versão examinada antes da modernização.

## Arquitetura e contratos que o visual deve preservar

- Frontend sem framework: `wwwroot/index.html` contém shell, login, árvore, sete destinos de conteúdo e diálogo de cadastro; scripts deferidos usam IDs globais. `app.js:33-45` centraliza JSON, cookies e headers `X-Mint-Source`/`X-Mint-Request`. Não substituir por fetch avulso sem esses contratos.
- Backend ASP.NET Core: `Program.cs:13-25` configura cookie HttpOnly/SameSite Strict, expiração de quatro horas e erros HTTP 401/403; `Program.cs:52-79` limita host a loopback, aplica CSP self-only e exige origem/nonce de requisição em POST/PUT. Usar assets locais e scripts/CSS externos locais, não CDN, handlers inline ou estilos inline.
- Fonte SQL e demonstração são independentes: `app.js:350-367` determina fonte pela conexão real, carrega catálogo permitido, menus e árvore. `Program.cs:169-183` impede gravação SQL genérica, permitindo somente os fluxos especializados habilitados. A aparência não deve converter controles de consulta em gravações genéricas.
- Backend revalida usuário, senha, grupo e direitos SQL em cada chamada protegida (`Program.cs:112-129`). UI não substitui autorização.

## Mapa das telas e rotas

| Área | Destino / integração | Implementação |
|---|---|---|
| Acesso e sessão | `/api/session`, `/session/login`, `/session/logout` | `Program.cs:130-196`; `app.js:52-64,336-398` |
| Visão geral / planta | `#overview`, `/api/plant-tree`, `/plant-tree/lookups`, `/plant-tree/action` | `Program.cs:233-281`; `plant-tree.js:23-264` |
| Cadastros | `#MACHINERY`, `#COMPONENTS`, `#TRANSPONDERS`, `#LUBRICANTS`, `#LUBRICATOR`, `#MODULE`, `#SCHEDULES`, `#GROUP_TRANSPONDERS` | `Schema.cs:11-50`; `app.js:259-335` |
| Configuração | `#legacy/configToolStripMenuItem`, `#legacy/config-{aba}` e direitos por grupo | `configuration.js:113-129`; `/api/configuration` e `/configuration/action`, `Program.cs:217-232` |
| Planejamento | menu F6 ou `#workflow/planning`; prévia e geração com chave idempotente | `workflows.js:78-115`; `Program.cs:299-308`; `SqlPlanning.cs:10-49` |
| Agenda | menu F7 ou `#workflow/calendar`, mês AAAA-MM | `workflows.js:116-134`; `StoreWorkflows.cs:134-143` |
| Estatísticas | menu F5 ou `#workflow/statistics` | `workflows.js:135-143`; `Program.cs:291-298` |
| Relatório de rota planejada | `#workflow/route/{id}`, impressão | `workflows.js:144-162`; `StoreWorkflows.cs:111-133` |
| Relatórios físicos já persistidos | `#module-reports`, `/api/module/reports`, `/module/reports/{id}` | `ModuleApi.cs:43-47`; `SqlModuleReports.cs:30-46` |
| Comunicação e módulo | menu F8; conexão, leitura, transferência, descarga, manutenção | `module.js`; `ModuleApi.cs:32-125`; `hardware.js` |
| Pesquisa | menu F9, catálogo permitido, até 100 resultados renderizados | `app.js:239-244,400-410` |
| Importação/exportação/modelos/backup | `#workflow/{import,export,template}/{entidade}`, `#workflow/backup` | `workflows.js:3-77`; `Program.cs:315-327` |
| Ajuda e opções ainda pendentes | menus legados preservados, cartões e aviso explícito de função não migrada | `app.js:167-188`; `legacy-menus.json` |

Menus primários existentes: F1 Sair, F2 Config. (9 abas), Banco (6 opções), F4 Relatórios (6), F5 Estatísticas, F6 Planejamento, F7 Agenda, F8 Módulo (7), F9 Pesquisa, F10 Ajuda. O mock reorganiza visualmente os grupos, mas não autoriza retirar Banco, Sair, submenus ou abas.

## Integrações exatas do shell

1. Preservar os IDs referenciados por `$()` em `app.js`, especialmente `workspace`, `login-screen`, `navigation`, `desktop-menu`, `session-user`, `page-title`, todas as seções e IDs do diálogo. `[hidden]` precisa continuar funcional com precedência sobre display do novo CSS.
2. `renderNavigation()` move o próprio elemento `plant-sidebar` para dentro de `navigation` (`app.js:121-140`). Não duplicar a árvore em dois contêineres nem deixar IDs duplicados. Botão Expandir cadastros é gerado e controla `sidebar-shortcuts` por aria-expanded.
3. `renderDesktopMenu()` reconstrói menus de `legacy-menus.json`, aplica direitos herdados por rota, utiliza details/summary e escuta cliques fora (`app.js:142-166,355-364`). Novos links devem usar as rotas reais e `menuAllowed`/`protectMenuLink`; menus precisam de z-index e overflow que não cortem popovers.
4. `navigate()` possui precedência módulo → configuração → workflows → entidade/legado/pesquisa (`app.js:189-258`), com request token anti-resposta obsoleta. Alterar só apresentação não deve mudar essa ordem ou limpar seções indevidas.
5. F1/F2/F4–F10 e Escape são tratados em `app.js:418-424`, respeitando login, modificadores e diálogo. F1 é logout, não ajuda. O rótulo visual pode ser moderno sem alterar os atalhos.
6. `runtime.js:5-27` traduz nós inseridos, atualiza configuração a cada 30 segundos e gerencia inatividade. Preservar start/stop e os eventos reais de atividade; não criar polling que simule ação do usuário.
7. Impressões de relatórios dependem de estilos print e `window.print()`. Shell/rail/banner novos precisam desaparecer na impressão sem ocultar os relatórios.

## Dashboard: dados reais e limites

- `/api/summary` fornece counts por tabela e remove entidades não autorizadas (`Program.cs:282-288`). Não preencher uma chave ausente com zero: significa possivelmente sem permissão, não ausência de cadastro.
- Equivalência de nomes: no legado migrado MACHINERY = linhas/seções; COMPONENTS = máquinas/equipamentos; TRANSPONDERS = pontos de lubrificação (`app.js:15`). Assim o KPI Equipamentos deve contar COMPONENTS, não MACHINERY. Modelo de exemplo não é dado real.
- `/api/workflows/statistics` entrega totais/ativos, pontos sem grupo e ocorrências planejadas por mês, não gráfico diário planejado versus executado (`Program.cs:291-298`). As antigas legendas dizem histórico não integrado, mas agora existe consulta separada de HISTORY/HISTORY_REPORT; isso não torna o endpoint de estatísticas automaticamente operacional.
- Agenda retorna SCHEDULES com PlannedDate, PerformedDate, Status e nome. É possível derivar pendência e atraso com regra explícita: registro ativo, sem PerformedDate, comparando PlannedDate à data local da planta. Isso representa planejamento, não diagnóstico de ponto vencido ou falha física comprovada. Usar dia local America/Sao_Paulo e não UTC para fronteira de datas.
- SCHEDULES possui PlannedDate e PerformedDate (`Schema.cs:40-44`). Um gráfico por dia pode agrupar planejadas pela primeira e concluídas pela segunda, desde que o texto declare a origem. Não criar séries de execução aleatórias/fixas para imitar as barras do mock.
- Relatórios físicos persistidos são separados: HISTORY_REPORT + HISTORY, com categorias Type 0 normal, 1 anomalia, 2 desconhecido e 3 esquecido (`SqlModuleReports.cs:9,30-46`). Eles não definem o mesmo conceito de atraso de planejamento.
- Leitura de agregados workflows exige `ReadAll` além de PlanConsult (agenda) ou RappConsult (estatísticas/rotas), não apenas acesso à planta (`LegacyPermissions.cs:47-48,91-95`). Tratar 403 por widget, mostrar indisponibilidade honesta e não tornar a página inteira inutilizável. Não buscar dados restritos para desenhar cartões.
- Limites: 1.000 linhas por página de cadastro, 50.000 por agregado/tabela (`app.js:65-78`; `SqlReadStore.cs:90-108`), relatório físico detalhado até 10.000 (`SqlModuleReports.cs:42`). Não usar dashboard para contornar esses limites ou carregar toda a base repetidamente.
- Status de rodapé SQL deve vir de `state.databaseStatus`, não do fato de a página ter carregado. Horário de última atualização deve corresponder à consulta bem-sucedida; “Ambiente operacional” não equivale a módulo conectado/testado. Não inventar versão v2.6.0.

## Árvore e painel de detalhe: atenção de implementação

`plant-tree.js:51-53` força `#overview` ao selecionar nó. O método de detalhe substitui o conteúdo de `#plant-detail`; `load():243-254` também o limpa e chama `welcome():256-260` quando não há seleção. Um dashboard dentro desse mesmo nó desaparece nas seleções/atualizações. Alternativas seguras: dashboard irmão do detalhe, exibido só quando não há seleção; ou integrar explicitamente o dashboard ao welcome. Não sobrepor dois detalhes nem renderizar dashboard e detalhe ativo juntos sem hierarquia visual clara.

Manter seleção, expansão, busca, blocos, drag/drop que prepara cópia (não move silenciosamente), menus de contexto, ações de desativação com prévia e confirmação. Escritas usam `If-Match`, fonte capturada e versão; `plant-tree.js:132-209` e `Program.cs:270-281`.

Configuração usa versões de snapshot, confirmação explícita, proteção contra formulário obsoleto e permissões por aba (`configuration.js:43-107`). Nenhum CSS deve esticar checkbox como input de texto, esconder feedback ou cortar dropdown/diálogo. Tipos de ponto têm imagens carregadas por endpoint autenticado; manter onerror e acessibilidade.

## Escopo recomendado e verificação

Modernizar shell, tokens, ícones locais, responsividade e dashboard de leitura sem modificar SQL, protocolo USB/Wi-Fi ou regras do domínio. Não disparar probe, transferência, reboot ou hardware automaticamente para preencher status visual. Preservar confirmações e direitos individuais de módulo (`LegacyPermissions.cs:38-45,73-83`).

Verificações mínimas: testes Node de menus/configuração/runtime/módulo; sintaxe JS; IDs únicos; rota direta para cada área; perfil restrito; fonte local e SQL indisponível; teclado, focus, zoom e impressão. QA visual deve verificar desktop e viewport estreito, sem reportar como executada se o acesso ao navegador estiver bloqueado.
