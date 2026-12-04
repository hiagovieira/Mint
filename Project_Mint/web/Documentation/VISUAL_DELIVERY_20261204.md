# SLI WEB — modernização industrial

## Resultado

**Implementação disponível para homologação em http://127.0.0.1:5080.** A referência aprovada substituiu o tema desktop anterior. Não se declara homologação completa em todas as resoluções: os itens pendentes estão discriminados abaixo.

| Item | Estado | Evidência |
|---|---|---|
| Auditoria prévia | PASS | `VISUAL_AUDIT_20261204.md` |
| Recuperação anterior às alterações | PASS | `.recovery/visual-20261204-090459`, na raiz do projeto |
| Design system azul industrial/turquesa | PASS | `wwwroot/workspace.css`, variáveis `--sli-*` |
| Seis regiões compartilhadas | PASS | `index.html`, `shell-ui.js`: rail, cabeçalho, menu, explorador, conteúdo e status |
| Identidade oficial | PASS | `assets/sli-legacy.png` idêntico a `Resources/BackGround.png`; viewport mostra somente o logotipo SLI |
| Dashboard funcional e dados reais | PASS | Navegador autenticado exibiu 1 equipamento e 8 pontos; zero ocorrências no período, sem barras demonstrativas |
| Filtros e gráfico | PASS | 54 testes de dados + 23 verificações DOM; datas, escopos, autorização e respostas obsoletas |
| Indicadores sem autorização/dados | PASS | Indisponibilidade explícita, sem converter falha em zero |
| Preservação de menus/atalhos/perfis | PASS | 100 entradas únicas; 99 rotas renderizadas, testes de configurações, módulo e runtime |
| Árvore: seleção, contexto, expansão, busca | PASS | Teste de menus ampliado com contexto real, seleção e expansão preservada após filtro |
| Formulários, tabelas, diálogos e login | PASS | Tema compartilhado, paginação/ordenação nos cadastros; login conferido visualmente |
| Compilação | PASS | `evidence/build.txt`: zero avisos, zero erros |
| Regressões HTTP isoladas | PASS | Smoke 94, workflows 73, árvore 13, ações da árvore 69 verificações |
| Arquivos servidos | PASS | Nove arquivos HTTP 200, bytes idênticos ao workspace; `evidence/asset-and-backend-validation.json` |
| Backend e regras de negócio | PASS | Os 26 arquivos C# do backend permanecem idênticos ao backup |
| Alterações no banco/schema/procedures | PASS | Nenhuma alteração; dashboard usa somente GET já existente |
| Operação do módulo físico | PASS | Nenhum comando físico enviado nesta modernização |
| Conferência visual do dashboard | PASS | Captura exibida nesta conversa: shell, árvore, quatro indicadores reais e estados vazios |
| Conferência visual do login | PASS | `evidence/login-after.png` |
| Fidelidade final do banner fotográfico | PENDENTE | Imagem adicionada após a captura do dashboard; integração e HTTP validados, falta nova captura visual |
| Homologação visual de todas as telas | PENDENTE | Configuração/módulo/relatórios passaram em testes DOM, mas não foram todos abertos manualmente na versão final |
| 1366×768, 1920×1080, 2560×1440 e 3840×2160 | PENDENTE | Layout responsivo implementado; não foram capturadas quatro sessões nessas resoluções |
| Screenshot anterior arquivado em PNG | PENDENTE | Há referências visuais nesta conversa e backup dos arquivos anteriores, mas não um PNG local anterior ao início desta rodada |

## Arquitetura identificada

- Frontend HTML, CSS e JavaScript nativos, sem troca de framework ou bibliotecas externas.
- Backend ASP.NET Core/.NET 10, autenticação por cookie, login legado e direitos revalidados no SQL Server.
- SQL Server via `Microsoft.Data.SqlClient`; demonstração JSON permanece isolada.
- Integração Wi-Fi/USB do módulo preservada, sem consultas físicas automáticas para preencher o dashboard.
- SPA por hash, menus legados e nove abas F2 preservados. Teclas F1, F2 e F4–F10 continuam com os destinos anteriores.
- CSP existente mantida: assets locais, sem handlers inline, CDN ou HTML de dados inserido por `innerHTML`.

## Arquivos

### Criados

- `wwwroot/shell-ui.js`: ícones SVG, atalhos autorizados, navegação compartilhada, perfil/logout, status, medição da altura do menu e redimensionamento do explorador.
- `wwwroot/dashboard.js`: leituras autorizadas, indicadores, filtros, gráfico SVG, tabela alternativa, prioridades e detalhes.
- `wwwroot/dashboard.css`: componentes operacionais e hero industrial.
- `wwwroot/assets/sli-legacy.png`: cópia integral do recurso oficial existente, sem modificação.
- `wwwroot/assets/industrial-hero.jpg`: imagem industrial decorativa gerada, otimizada para aproximadamente 263 KB; não é fotografia da planta do usuário.
- `tests/dashboard_web.test.cjs`, `tests/dashboard_dom.test.cjs`, `tests/visual_contract.test.cjs`.
- Esta documentação, auditoria e evidências em `Documentation/evidence`.

### Modificados

- `wwwroot/index.html`: shell reutilizável, logo oficial e assets versionados, evitando mistura de scripts antigos.
- `wwwroot/workspace.css`: substituição do tema anterior por tokens e estilos industriais centralizados.
- `wwwroot/app.js`: integração do shell/dashboard, atualização real do status, ordenação, seleção e paginação de 25/50/100 registros nos cadastros.
- `wwwroot/plant-tree.js`: dashboard sem nó selecionado, seleção visual, ícones por tipo, tooltip do nome completo, estado cadastral real, menu de contexto, debounce e preservação da expansão.
- `tests/menus_web.test.cjs`: DOM simulado melhorado e regressões de contexto, expansão, ordenação e paginação.
- `tests/smoke_web.py`: expectativa alinhada à restrição já existente de MODULE local. O primeiro teste encontrou HTTP 403 onde o roteiro antigo esperava CRUD local; o backend não foi alterado. Agora o teste confirma explicitamente GET/POST/PUT bloqueados na fonte local e continua os demais cadastros.

## Componentes e funções preservadas

AppHeader, QuickSidebar, MainNavigation, IndustrialTree, StatusBar, hero/breadcrumb, métricas, filtros, gráfico acessível, prioridades, listagens e formulários usam os contratos existentes. Mantidos Banco/submenus, cadastros, F2, F8, relatórios, agenda, planejamento, pesquisa, exportação/importação, validações e proteções por perfil. Ações da árvore continuam reutilizando editor, prévia/confirmação, fonte capturada e `If-Match`.

## Origem e semântica dos indicadores

Consultas paginadas existentes: `/api/MACHINERY`, `/api/COMPONENTS`, `/api/TRANSPONDERS` e `/api/SCHEDULES`, com cookie da sessão e `X-Mint-Source`. Não foi criado endpoint sem autorização.

- Equipamentos = registros de `COMPONENTS`; áreas/linhas = `MACHINERY`.
- Pontos = registros de `TRANSPONDERS`, incluindo blocos. Não são todos necessariamente sensores monitorados.
- Atividade = ocorrência ativa de planejamento em `SCHEDULES`.
- Programada = data `PlannedDate`; executada = data válida `PerformedDate`, não comprovação de medição física.
- Pendente = ocorrência ativa no período sem data de execução; atrasada = pendente com data planejada anterior ao dia corrente de São Paulo.
- Área/equipamento filtram vínculos reais de grupos/pontos, contando cada ocorrência uma vez. Planejamentos sem vínculo identificável não são atribuídos arbitrariamente.
- Base atual representa uma planta; o seletor apresenta a planta real, sem inventar outras.
- Falhas, restrições ou leitura incompleta deixam o indicador indisponível. Limite de 50 mil registros por entidade; não são exibidos totais parciais como completos.
- As quatro consultas não constituem um snapshot transacional. Datas inválidas são explicitadas e não se tornam execuções fictícias.
- Status SQL deriva de consultas reais. HTTP 503 prevalece sobre sucessos concorrentes do mesmo ciclo. HTTP 401/403 não é apresentado como queda de conexão. Horário corresponde à consulta, não à mudança de filtro.
- Não há badge de notificações nem versão 2.6.0 inventada.

## Testes e evidências

Saídas das oito suítes frontend/contratos e da compilação estão em `Documentation/evidence/*.txt`.

Testes HTTP executaram servidores temporários, com SQL legado desabilitado e dados isolados. Diretórios preservados:

- Smoke 94: `%LOCALAPPDATA%/Temp/mint-web-smoke-3zpnhzjh`.
- Workflows 73: `%LOCALAPPDATA%/Temp/mint-web-smoke-yjgkf__3`.
- Árvore 13: `%LOCALAPPDATA%/Temp/mint-web-smoke-mb6jj4qx`.
- Ações 69: `%LOCALAPPDATA%/Temp/mint-web-smoke-vqzus50i`.

O navegador foi observado em janela de 1280×720 e zoom de 80%, escolhido pelo usuário. Não equivale à homologação nas quatro resoluções solicitadas. A autenticação foi feita manualmente pelo usuário. Expiração por inatividade continua conforme o legado e não foi afrouxada para facilitar a inspeção. A imagem final do dashboard foi exibida nesta conversa; o arquivo local de evidência contém o login posterior.

## Imagem industrial

Geração pelo recurso integrado de imagens, sem API key ou CLI. Arquivo final no projeto: `wwwroot/assets/industrial-hero.jpg`. Original preservado em `%USERPROFILE%/.codex/generated_images/01a23beb-9158-7f93-87bc-98816f8c225e/exec-245e620b-a284-4ccc-9373-74a5bee7846d.png`.

Prompt utilizado: “Create a single photorealistic industrial facility banner asset for an internal industrial lubrication management dashboard. Wide panoramic composition, approximately 3:1 landscape. Show clean steel cylindrical processing tanks, yellow safety handrails, blue-gray piping, structural platforms and a few vertical stacks in crisp natural daylight with a pale blue sky. Equipment occupies the RIGHT two-thirds and lower edge. LEFT third mostly bright pale sky with soft low-detail atmosphere to allow dark UI title overlay. Professional industrial engineering photography, realistic scale, detailed metal surfaces but visually light, restrained blue/steel palette, no smoke, no pollution, no people, no logos, no signs, no letters, no text, no UI, no watermark. This is only decorative generic industrial imagery, not a factual photo of the user's facility.”

## Execução e rollback

Servidor existente mantido em `http://127.0.0.1:5080`; não requer reinício para os arquivos estáticos. Atualizar com Ctrl+F5 e autenticar com o usuário do legado, se solicitado.

Para iniciar novamente pelo procedimento existente, a partir da raiz:

```powershell
.\web\iniciar-web.ps1 -Banco
```

Rollback visual, somente se desejado: copiar os arquivos `wwwroot` do backup sobre os correspondentes em `web/wwwroot`, e atualizar o navegador. Os arquivos novos não referenciados podem permanecer; não é necessário apagar pastas nem tocar no banco. O backup fica fora de `web` para não entrar na compilação de C#.

```powershell
$backup = Join-Path (Get-Location) '.recovery\visual-20261204-090459\wwwroot'
Copy-Item -Path (Join-Path $backup '*') -Destination '.\web\wwwroot' -Recurse -Force
```

O comando de rollback é uma instrução para uso futuro; não foi executado. Para rollback dos testes, consultar o histórico local antes de substituir mudanças anteriores do projeto.
