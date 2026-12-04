# SLI Web — Sistema de Lubrificação Inteligente

**Atualização: as ações da árvore podem gravar no SQL real.** O iniciador com `-Banco` habilita essa função, respeitando o perfil. Use `-Banco -SomenteLeitura` para bloqueá-la. Edição, inclusão, cópia, desativação/reativação e vínculos da planta usam transação, versão e antes-imagem. As demais APIs SQL continuam em consulta. Detalhes e limites: [MIGRACAO_WEB_SQL_ESCRITA.md](../Documentation/MIGRACAO_WEB_SQL_ESCRITA.md). Esta atualização substitui as observações de “SQL somente leitura” das etapas anteriores abaixo.

Aplicação web local funcional, **ainda não substitui o desktop**. Dados da demonstração ficam separados do SQL Server e dos equipamentos. O desktop não foi alterado.

## Iniciar

Requisito: .NET SDK 10. No PowerShell, na raiz do projeto:

```powershell
.\web\iniciar-web.ps1
# Consulta ao banco configurado no desktop:
.\web\iniciar-web.ps1 -Banco
```

Sem banco, o script pede uma senha local de pelo menos 12 caracteres, sem exibi-la ou salvá-la. Com `-Banco`, use **o mesmo usuário e senha do legado**, sem definir senha web separada. Abra **http://127.0.0.1:5080**. `Ctrl+C` encerra. Para outra porta: `-Porta 5082`. O iniciador não muda a política de execução do Windows.

Alternativa, se preferir configurar a variável de ambiente por conta própria:

```powershell
# Defina MINT_WEB_PASSWORD na sessão antes de executar, sem gravar no código.
dotnet run --project web/Mint.Web.csproj
```

Sem senha válida, o servidor sobe com login desabilitado. Não há credencial padrão.

## Disponível

- Login legado com SQL configurado: usuário ativo, senha existente e permissões do grupo, revalidados no servidor em cada chamada. Sem SQL, login de operador local. Cookie HttpOnly/SameSite Strict, expiração de quatro horas, limite de tentativas e verificação de origem nas alterações.
- Painel e pesquisa local nos cadastros.
- Criação, consulta, edição e desativação/reativação reversível de linhas/seções, máquinas/equipamentos, lubrificantes, pontos, lubrificadores, módulos, agendamentos e grupos de pontos. Não apaga nem desativa descendentes automaticamente.
- Tolerâncias de pressão, quantidade e intervalo conforme regras lidas em `Transponders.CheckToleranceValue`.
- Grupos com máquinas, lubrificante e estado; atribuição de pontos livres compatíveis, sem roubar vínculos existentes. Em sobreposição, prioridade estável pelo menor ID de grupo.
- Planejamento finito diário/dias úteis, semanal, mensal/anual por passo calendário e a cada N dias. Prévia e chave de idempotência persistida evitam duplicações inclusive após reiniciar.
- Agenda mensal, relatório imprimível de rota **planejada** com totais separados por lubrificante/unidade e indicadores dos cadastros locais.
- Modelos, importação transacional e exportação CSV UTF-8; backup JSON consistente com metadados de idempotência, sem senha/configuração de acesso.
- Validação de tipos, obrigatoriedade, limites, relacionamentos, duplicatas e conflitos de edição.
- Interface responsiva em português; tabelas e formulários usam um catálogo compartilhado.
- Menus originais: Sair, Configuração, Banco, Relatórios, Estatísticas, Planejamento, Agenda, Módulo, Pesquisa e Ajuda. Submenus de importação/exportação, abas de configuração, opções de relatórios/módulo e contextos da estrutura preservados. Opções ainda não migradas abrem explicação, não operações simuladas.
- Atalhos originais F1, F2 e F4–F10 (quando não há formulário de edição aberto); Escape fecha menus. Pesquisa F9 cobre os oito cadastros web. Rótulos da hierarquia seguem a tradução original: linhas/seções, máquinas/equipamentos, componentes/pontos.
- Persistência JSON inicialmente vazia em `web/App_Data/demo-data.json`, sem pacotes externos.

## Não disponível ainda

Gravações SQL, administração de usuários/permissões, relatórios RDLC/consumo/anomalias/calibrações, histórico, importação Excel legada, licenciamento, e-mail, calibração, tags, firmware e transferência para módulo. Módulo é somente cadastro. Blocos/cascatas e configuração mensal por posição de semana ainda pendentes. Sem exclusões físicas, restauração de backup ou migração automática do banco. Consultas SQL e autenticação/permissões legadas já estão integradas.

Planejamento mensal/anual usa avanço sequencial como os métodos `CreatePlanningAutre`/`CreatePlanningAnnuel`: 31/01 → 28/02 → 28/03; 29/02 → 28/02 dos anos seguintes. Isso aparece antes da geração. Não equivale ao modo legado “primeira/última semana”. Até 366 ocorrências por série; diária/semanal têm horizonte máximo de 20 anos. Término é inclusivo e pode reduzir o total. O relatório reflete cadastros/vínculos/status atuais, não snapshot de execução.

CSV é separado por ponto e vírgula, cabeçalhos técnicos, decimais com ponto; até 1 MB na interface e 2.000 registros. Cria novos registros sem ID; ignora duplicatas idênticas; IDs existentes só são aceitos com conteúdo equivalente. Erro cancela o lote inteiro. Dependências devem existir; não remapeia IDs de outro banco. Fórmulas são neutralizadas na exportação; backup JSON é o formato que preserva os dados sem conversão de planilha.

O servidor é voltado a **loopback local**. Não foi publicado. Hospedagem/rede corporativa exige etapa própria: HTTPS, identidade/autorizações, armazenamento transacional, gestão de segredos e integração com rede do equipamento.

## Configuração

| Variável | Padrão / função |
|---|---|
| `MINT_WEB_PASSWORD` | Apenas para modo local sem SQL; mínimo 12 caracteres; não autentica no modo legado |
| `MINT_WEB_URL` | `http://127.0.0.1:5080`; use loopback |
| `MINT_WEB_DATA_DIR` | `App_Data` sob a raiz de conteúdo; diretório privado, nunca dentro de `wwwroot` |

Só uma instância pode usar o diretório de dados. O lock permanece como arquivo, mas a exclusividade é o handle aberto; não é preciso apagá-lo. JSON inválido impede inicialização sem substituir os dados. Gravações são serializadas no processo e trocam o arquivo temporário; isso não oferece as garantias de um banco transacional/backup contra perda de energia.

## Validação

```powershell
dotnet build web/Mint.Web.csproj
node --check web/wwwroot/app.js
node web/tests/menus_web.test.cjs
python web/tests/smoke_web.py
python web/tests/workflows_web.py
```

O teste HTTP cria uma pasta temporária exclusiva e senha aleatória em memória; inicia/encerra apenas seus processos. Dados/logs são preservados e o caminho aparece na saída. Não conecta ao SQL nem ao equipamento. Testa os sete cadastros, persistência após reinício, login, duplicações, tipos, referências, proteção de origem, edição concorrente e lock.

O teste de menus verifica 100 entradas únicas, renderiza 99 rotas e confere atalhos em DOM simulado; não é navegador real. O catálogo `wwwroot/legacy-menus.json` é regenerável por `python web/tools/generate_legacy_menus.py`, extraindo apenas menus/resources dos arquivos legados. A opção Sair é tratada separadamente como encerramento de sessão, não fechamento do navegador.

`workflows_web.py` cobre tolerâncias, atribuição de grupos, recorrências/limites, reenvios e concorrência, agenda, relatório planejado, desativação reversível, CSV com aspas/multilinha e rollback, proteção contra fórmulas, backup e reinício.

Build e teste HTTP não substituem validação visual, comparação com o legado ou homologação em produção.

## Contrato de API

- Público: `GET /api/session`; `POST /api/session/login` com `{ "username": "...", "password": "..." }` no modo legado, ou somente `password` no modo local.
- Autenticado: `POST /api/session/logout`; `GET /api/catalog`; `GET /api/summary`.
- `GET /api/{ENTIDADE}?skip=0&take=500`: `{items,total,versions}`; `take` de 1 a 1000.
- `POST /api/{ENTIDADE}`: corpo com campos do catálogo, sem ID. Retorna registro e HTTP 201.
- `PUT /api/{ENTIDADE}/{id}`: substituição completa dos campos; cabeçalho `If-Match` com `versions[id]` da consulta. Retorna 428 sem versão ou 412 se outra edição já mudou o registro. Não repetir automaticamente sobre conflito.
- Mutações: `Content-Type: application/json`, `Origin` exato da aplicação e `X-Mint-Request: 1`.
- Erros: `{error}`; 400 validação, 401 sem autenticação, 403 origem, 404 ausente, 409 duplicação, 429 limite, 503 persistência/login indisponível.

Não há `DELETE` nem chamada de equipamento.

### APIs funcionais autenticadas

- `POST /api/workflows/recurrence[?preview=true]`: `{name,start,frequency,every,count,groups,weekdays,until,comment}`; `Idempotency-Key` de 8–100 caracteres alfanuméricos/`-`/`_`; `frequency`: `daily`, `weekly`, `monthly`, `yearly`, `days`; dias ISO 1–7. Até 5.000 séries por armazenamento local.
- `GET /api/workflows/calendar?month=AAAA-MM`.
- `GET /api/workflows/route/{planningId}` e `/api/workflows/statistics`.
- `POST /api/workflows/status/{entity}/{id}` com `{active:true|false}` e `If-Match`.
- `GET /api/files/{entity}/csv[?template=true]`; `POST` na mesma rota com `{csv:"..."}`.
- `GET /api/files/backup`: JSON formato `mint-web`, versão 1, tabelas e metadados `__requests`.

Nenhuma dessas operações consulta ou altera SQL Server ou equipamento. Registros antigos continuam legíveis; regras novas de domínio são exigidas ao gravar. Corrigir dados antigos inconsistentes antes de incluí-los em novos fluxos.

## Mapeamento e revisão

Veja `../Documentation/MIGRACAO_WEB_MAPA.md`, `MIGRACAO_WEB_INVENTARIO.json` e `MIGRACAO_WEB_REVISAO.md`.

Estado atual e matriz por função: `../Documentation/MIGRACAO_WEB_FUNCOES.md`. Os documentos das primeiras etapas são registros históricos, não o limite atual da implementação.

Referências verificadas: [autenticação por cookie no ASP.NET Core 10](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-10.0) e [arquivos estáticos](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files?view=aspnetcore-10.0).

## Conex?o SQL Server ? atualiza??o

Com `-Banco`, a conex?o do desktop ? reutilizada apenas no backend. Ap?s login, selecione a fonte **SQL Server ? somente leitura** ou **Dados locais isolados**. Quando conectado, o SQL ? a fonte inicial; consultas, painel, pesquisa, agenda, CSV e rota planejada mostram dados reais. Nenhuma grava??o SQL est? implementada.

`GET /api/database/status` ? autenticado e n?o retorna credenciais. A interface envia `X-Mint-Source: sqlserver` ou `local`; muta??es SQL s?o recusadas no servidor (403). Backup local na fonte SQL ? recusado (409). N?o ocorre fallback silencioso durante uma consulta SQL.

Configura??o, transporte local, vari?veis, testes e limites: `../Documentation/MIGRACAO_WEB_BANCO.md`. Esse documento atualiza as limita??es das etapas anteriores.

Teste real opt-in, somente leitura: `python web/tests/sql_live_readonly.py --live`, com `MINT_TEST_LEGACY_USERNAME` e `MINT_TEST_LEGACY_PASSWORD` em memória (conta com consulta completa).

## Login legado

## F2 — Configuração (atualização)

Complementos posteriores: [CONFIGURACAO_F2_COMPLEMENTOS.md](../Documentation/CONFIGURACAO_F2_COMPLEMENTOS.md). Inclui painel HTTP/OTA de módulos, traduções web, log, aviso de inatividade e planejamento SQL. Firmware/reinício exigem confirmação explícita. Calibração física continua dependente do transporte ausente no código legado; não é simulada.

As nove abas agora possuem formulários próprios e gravação SQL: Geral, Planejado, Usuários, Grupos, Lubrificadores, Lubrificantes, Tipos de componente/ponto, Módulos e Anomalias. As seis entradas de direitos abrem a configuração completa do perfil. Escrita segue `MINT_SQL_TREE_WRITES=true`; `-SomenteLeitura` bloqueia. Usuários/perfis exigem também `AdminPassword`.

Levantamento de campos, handlers, regras, testes e diferenças: [CONFIGURACAO_F2_LEVANTAMENTO.md](../Documentation/CONFIGURACAO_F2_LEVANTAMENTO.md). Operações de hardware (IP, leitura de série, transmissão de calibração/firmware) continuam pendentes e não são simuladas. Nenhuma senha ou configuração real foi alterada nos testes SQL com rollback.

### Autenticação existente

Contrato, matriz de autorização e limites: [MIGRACAO_WEB_LOGIN.md](../Documentation/MIGRACAO_WEB_LOGIN.md).
Conferência sem imprimir credenciais: `powershell -NoProfile -ExecutionPolicy Bypass -File web/tests/legacy_login.ps1 -UsarCredencialExistente`.
O catálogo é filtrado por grupo; opções originais dos menus continuam preservadas, com autorização no backend. Não há fallback para senha local quando SQL está configurado.

## Árvore da planta

Disponível dentro de **Visão geral**: planta → linhas/seções → equipamentos → pontos/blocos → pontos do bloco, com pesquisa, expandir/recolher, atualizar e detalhes. O nome da planta e os vínculos `BLOCK` vêm do legado quando a fonte é SQL. Respeita as permissões do perfil e não grava no banco.
Referência e limites: [MIGRACAO_WEB_PLANTA.md](../Documentation/MIGRACAO_WEB_PLANTA.md). Teste local: `python web/tests/plant_web.py`.

Selecione a raiz ou um nó (também pelo clique direito) para acessar as ações. Em **Dados locais**, é possível adicionar/editar, desativar/reativar ramos em cascata, adicionar filhos de blocos, copiar equipamentos/pontos/blocos e associar/retirar linhas de grupos. Arraste abre confirmação de cópia, como os INSERTs do legado; não move nem apaga o original. SQL real continua em leitura.
Levantamento: [MIGRACAO_WEB_ARVORE_ACOES.md](../Documentation/MIGRACAO_WEB_ARVORE_ACOES.md). Testes adicionais: `python web/tests/plant_actions.py` e `dotnet run --project tests/TreeAuthorization/TreeAuthorization.csproj` (a partir da raiz do repositório).
