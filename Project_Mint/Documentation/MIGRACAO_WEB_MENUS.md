# Preservação de menus e opções

## Fonte e cobertura

`web/tools/generate_legacy_menus.py` extrai hierarquia e traduções de `FenPrincipal.Designer.cs`, `FenPrincipal.cs`, `FenPrincipal.pt.resx`, e abas/opções de `Configurations`, `ReportIndex` e `ChoixActionModule`. Trata corretamente designer Windows-1252 e recursos UTF-8; não modifica arquivos originais nem lê banco ou credenciais.

Resultado público em `web/wwwroot/legacy-menus.json`: 10 entradas principais, 8 grupos de contexto e **100 entradas navegáveis únicas**, contando os agrupadores e extensões extraídas das telas relacionadas. Separadores não entram na contagem.

Ordem principal preservada:

1. F1 — Sair
2. F2 — Config.
3. Banco
4. F4 — Relatórios
5. F5 — Estatísticas
6. F6 — Planejamento
7. F7 — Agenda
8. F8 — Módulo
9. F9 — Pesquisa
10. F10 — Ajuda

## Opções preservadas

- Banco: importação por entidade (modelo + importação), importação simplificada por árvore Excel, exportação por entidade/árvore, backup e restauração.
- Configuração: Geral, Planejado, Usuários, Grupos de usuários (informações e direitos por área), Lubrificadores, Lubrificantes, Tipo de componente/ponto, Módulo e Lista das anomalias.
- Relatórios: mensal, consumos, anomalias, rota, calibrações e análise KPI.
- Módulo: carregamento, descarregamento, sincronização, apagamento de tag, atualização, relatório manual e limpeza. Não executam equipamento.
- Contextos de planta, linha/seção, máquina/equipamento, componente/ponto, bloco, grupos e máquina no grupo: todos os itens originais, incluindo mostrar detalhes, adicionar/remover e expandir/ocultar. Visíveis em **Menus da estrutura**; ainda não são um menu de botão direito sobre uma árvore funcional.

Repetições de texto entre contextos são intencionais e vêm do desktop; cada item tem identificador/rota únicos. Menus são renderizados por uma única função recursiva, sem duplicar CRUD ou comandos.

## Destinos funcionais e diferenças

- Configuração → Lubrificadores, Lubrificantes e Módulo abrem os respectivos cadastros web existentes.
- Agenda abre agendamentos simples, com aviso de ausência de calendário/recorrência.
- Adicionar linha/seção, máquina/equipamento e componente/ponto abrem o cadastro correspondente; referências obrigatórias precisam estar cadastradas.
- Pesquisa oferece busca transversal nos sete cadastros isolados. Não consulta o histórico ou SQL legado.
- Ajuda explica o estado de migração e atalhos.
- Sair encerra a sessão local; não fecha o navegador nem o servidor.
- Demais opções abrem tela explicativa de migração pendente. Exclusões, backup/restore e comandos de equipamento **não foram implementados nem executados**.
- F1, F2 e F4–F10 preservados fora de edição; F3 não foi inventado. F5 passa a Estatísticas como no desktop. Ctrl+F5 continua disponível para recarregar o navegador.

## Validação

- `node --check web/wwwroot/app.js`: aprovado.
- `node web/tests/menus_web.test.cjs`: 100 entradas únicas, 99 rotas renderizadas em DOM simulado; atalhos conferidos. A centésima é Sair e não é navegada no laço para não encerrar a sessão de teste.
- Manifesto e CSS novos servidos pelo processo existente em `http://127.0.0.1:5080`, HTTP 200.
- Teste HTTP de regressão permanece independente, com armazenamento temporário.
- Não houve inspeção visual real nesta etapa; teste simulado não garante layout de dropdowns em todos os tamanhos de tela.
