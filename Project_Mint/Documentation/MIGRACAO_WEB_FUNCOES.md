# Migração funcional — estado atual

Esta etapa adiciona funções reais sobre **dados web isolados**, preservando o desktop, seu banco e os equipamentos. Não há dados de exemplo apresentados como dados de campo. Os documentos de inventário e primeiras revisões registram etapas anteriores; este arquivo descreve o escopo atual.

## Matriz de implementação

| Regra / origem legada | Implementação web | Evidência / limite |
|---|---|---|
| `Transponders.CheckToleranceValue` | Quantidade e pressão toleradas não excedem referências; intervalo positivo; tolerância em dias com fatores 1/7/31/365 | Testes no limite e acima, unidades, negativos/tipos; tolerância de quantidade inteira conforme XSD |
| Campos de `TRANSPONDERS` | Desenho, referência, tipo, tolerâncias, enchimento inicial, datas, anomalias, estado, grupo e comentário | Campos adicionais em Schema.cs e editor genérico; bloco não possui cascatas implementadas |
| `GroupTransponder.UpdateGroupNipples` | Grupo com lista de máquinas, lubrificante e estado; vincula pontos livres compatíveis | Não rouba vínculos; referência validada; duas passagens para liberar incompatíveis e atribuir; prioridade explícita por menor ID em sobreposição |
| `Planification.CheckCompatibleGroup` | Grupos da rota com mesmo lubrificante/estado | Cadastros de agendamento, CSV e geração validam referências e compatibilidade; novos agendamentos recusam grupos inativos |
| `CreatePlannigQuotidien`, `CreatePlanningHebdo` | Diária com filtro de dias e semanal com passo de semanas | Dias ISO 1–7; início só entra se atender seleção; isso difere do seed incondicional de alguns fluxos legados. Prévia explícita, não equivalência integral |
| `CreatePlanningAutre`, `CreatePlanningAnnuel` | A cada N dias/meses/anos, com avanço calendário sequencial | 31/01→28/02→28/03; 29/02→28/02 nos anos seguintes. Comportamento anunciado na interface, inclusive antes de gerar |
| Limites de período | Até 366 ocorrências, término inclusivo e quantidade máxima; diária/semanal com horizonte de 20 anos | Rejeita intervalo zero, datas extremas, seleção semanal vazia e filtros sem resultados |
| Evitar geração repetida | Chave de idempotência + hash normalizado e IDs em `__requests` | Chave/conteúdo persistem na mesma transação lógica; reenvio após reinício não duplica; conteúdo diferente retorna 409; série equivalente com outra chave é recusada |
| `Calendar`, filtro de planejamento | Agenda mensal real dos agendamentos persistidos | Consulta `[primeiro dia, primeiro dia do mês seguinte)`; vista em grade e lista para telas menores |
| Rota / relatório de planejamento | Lista pontos ativos, hierarquia, RFID, lubrificante, quantidades e pressões de referência | Imprimível; soma por lubrificante **e unidade**. Exclui grupo/ponto/ancestral inativo; não é relatório de consumo ou execução |
| Estatísticas | Totais e ativos por cadastro, pontos sem grupo e planejamentos por mês | Dados locais reais. Não inventa consumo, calibrações ou anomalias ausentes |
| Importação / criação de modelo | CSV UTF-8 com cabeçalhos técnicos, `;`, aspas e multilinha | Formato novo desta web; **não** lê XLS/XLSX legado. Até 2.000 linhas; erro cancela lote inteiro; não sobrescreve IDs divergentes |
| Exportação | CSV com nomes de campos e IDs | Proteção contra fórmulas `= + - @`; escape de aspas/newline; reimportação de exportação no mesmo banco é testada, inclusive proteção de fórmula com ID comprovado |
| Backup | Download JSON consistente, formato `mint-web` v1 | Inclui tabelas e `__requests`; exclui senha/cookies/chaves/configuração de acesso. Não é backup do SQL Server. Restauração pela interface ainda não existe |
| Remover / desativar | Desativação e reativação por status, com `If-Match` | Sem exclusão física ou cascata; tabelas guardam registros desativados. Contextos de remoção abrem gestão do cadastro com explicação |
| Menus | Mesma hierarquia, atalhos e 100 destinos únicos | Destinos disponíveis abrem funções; restantes continuam identificados como pendentes |

## Organização sem repetição

- `Schema.cs`: catálogo, modelos/validações declarativas de oito entidades, nomes de campos legados preservados.
- `DemoStore.cs`: autenticação não está aqui; persistência, integridade de campo, unicidade, versões, lock de processo e gravação atômica compartilhados.
- `WorkflowRules.cs`: regras de tolerância, listas, compatibilidade e atribuição de grupos.
- `Recurrence.cs`: único motor de datas, com prévia e criação utilizando o mesmo algoritmo.
- `StoreWorkflows.cs`: operações transacionais de séries/importação, snapshot, status, agenda e relatório planejado.
- `CsvFiles.cs`: único parser/exportador para todos os cadastros.
- `wwwroot/app.js`: formulário, tabela e CRUD compartilhados; `workflows.js`: fluxos funcionais sem copiar implementação por entidade.

O JSON local é o armazenamento desta etapa, não uma adaptação SQL simulada. Uma instância por diretório, sem garantia equivalente a banco transacional contra queda de energia. O servidor continua em loopback; nenhuma publicação foi realizada.

## Preservação e diferenças importantes

- Nenhum SQL ou endpoint físico foi executado. Nenhum arquivo legado foi alterado nesta etapa.
- Registros da primeira versão são validados estruturalmente ao carregar; novas regras de domínio são exigidas nas gravações e no novo planejamento. Corrigir inconsistências antigas antes de incluí-las nas novas rotas.
- Editar um ponto para ficar incompatível com seu grupo exige retirar o grupo no formulário; a edição não faz remoção silenciosa. Grupos/componentes alterados liberam vínculos incompatíveis atomicamente, conforme regras atuais.
- Desativar um grupo conserva vínculos anteriores; não recebe novos pontos. Novos agendamentos o recusam; replay idempotente devolve o resultado original. Reativação não cascata para descendentes.
- Relatório usa vínculos/status atuais, não um snapshot histórico de execução. Quantidades planejadas não podem ser tratadas como consumos medidos.
- Diário/semanal, limites finitos e mensal por passo são decisões explícitas do motor web; mensal por posição de semana e configuração global completa ainda pendentes.
- Dados CSV com referências precisam dos cadastros dependentes e seus IDs existentes. Não há remapeamento automático de outro banco. Para novos cadastros, utilize o modelo sem IDs.

## Validação executada

Comandos:

```powershell
dotnet build web/Mint.Web.csproj
node --check web/wwwroot/app.js
node --check web/wwwroot/workflows.js
node web/tests/menus_web.test.cjs
python web/tests/smoke_web.py
python web/tests/workflows_web.py
```

- Build: zero erros e avisos.
- Regressão: **100 verificações**.
- Novas funções: **73 verificações contabilizadas**, mais asserts de invariantes, incluindo duas chamadas simultâneas, idempotência após reinício/desativação, datas bissextas/extremas, compatibilidade, CSV atômico com comparação dos bytes do arquivo após falha, roundtrip de fórmula, backup e status reversível.
- Menus: 100 entradas únicas / 99 rotas renderizadas com `app.js` e `workflows.js` em **DOM simulado**, sem erros capturados. A saída não é evidência de navegador real.
- Servidor ativo: página, catálogo de oito entidades, estatísticas, agenda e script de funções responderam HTTP 200; validação de leitura autenticada sem criar cadastros reais.
- Evidências de execução de testes preservadas nas pastas temporárias indicadas pela saída, sem apagar dados.
- Tentativa de QA visual: host do navegador indisponível; janela Chrome MINT minimizada e sem estado acessível pela ferramenta. A inspeção visual continua pendente.

O agente de conferência forneceu critérios e revisou relatos; não recebeu ferramentas para inspecionar ou executar diretamente. Os comandos e gravações foram executados pelo coordenador. Parecer: adequado para uso demonstrativo isolado; paridade integral não comprovada.

## Próximas funções ainda não migradas

SQL Server e migração dos dados existentes; usuários/grupos/permissões legados; blocos/cascatas; mensal por posição de semana e configuração global; históricos de execução, consumos, anomalias e calibração; relatórios RDLC completos; importação de planilhas legadas e árvore Excel; restauração; licenciamento; e-mail; comunicação real com módulo, transferência, tags, limpeza, calibração e firmware.

Referências primárias consultadas: [operações DateOnly](https://learn.microsoft.com/en-us/dotnet/api/system.dateonly.addmonths?view=net-10.0), [respostas de arquivo no ASP.NET Core 10](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-10.0).
