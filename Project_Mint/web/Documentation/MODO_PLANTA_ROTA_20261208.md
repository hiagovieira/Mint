# Separação entre modo planta e modo rota — 08/12/2026

## Levantamento

- A implementação anterior de `BuildModuleTransferPlan` percorria somente `pointIds`: os cadastros base e a rota recebiam exatamente o mesmo recorte do planejamento.
- O documento histórico `DOCUMENTACAO_COMUNICACAO_MODULO_NOVO.md` descreve esse comportamento em `SendNewModuleSelectedBaseData`, além de uma alternativa de base ampla. O arquivo-fonte atual do desktop não estava disponível neste workspace; a análise usa essa documentação local e a implementação web disponível.
- Leituras físicas, sem escrita: `getdatas.api` retornou 2 pontos no catálogo da planta; `getdatas.api?route` retornou os mesmos 2 na rota. USB COM6/115200 e Wi-Fi 192.168.25.71 responderam às seis consultas do diagnóstico. Evidências: `output/communication-validation/20261208-102903/`.
- Consulta SQL somente leitura: 8 pontos ativos na planta; planejamento 1 contém 4 pontos. Catálogo preparado: 1 Plant, 3 Lubrificant, 1 Machine, 8 Component e 8 LubrificationPoint. Nenhum cadastro real foi modificado.

## Regra corrigida

1. **Planta:** todos os pontos ativos do cadastro, independentemente do planejamento ou das caixas marcadas na grade; inclui suas dependências, os ramos ativos vazios e os lubrificantes ativos não utilizados. Referências necessárias a pontos ativos são preservadas mesmo quando o cadastro pai tem estado diferente.
2. **Rota:** somente os pontos selecionados dos grupos do planejamento escolhido, preservando sua ordem. O limite de 256 aplica-se à rota, não ao catálogo completo da planta.
3. Identificadores e referências continuam estáveis; duplicidade de UUID em qualquer ponto ativo, inclusive fora da rota, bloqueia a preparação antes de escrever no equipamento.
4. O envio confirma os usuários, inclui/atualiza o catálogo completo e consulta `getdatas.api`. Todos os UUIDs esperados de LubrificationPoint precisam constar na resposta antes de limpar/substituir a rota.
5. Após a planta confirmada, substitui somente a rota e confere sua quantidade e composição por `getdatas.api?route`. O histórico SQL de envio continua vinculado apenas aos pontos da rota e ao planejamento.
6. Prévia manual continua opcional. A preparação automática e a confirmação exibem totais separados de planta e rota. O progresso inclui a conferência da planta.

## Preservação e limites

- Não foi introduzido `clearplant.api`, reinício automático, limpeza de registros, troca de conexão ou reenvio automático.
- A carga faz inclusão/atualização da planta: registros antigos já presentes no equipamento não são excluídos automaticamente. Sincronização destrutiva de cadastros removidos/inativados é uma operação separada.
- O limite de segurança do servidor para os itens foi separado do cálculo antigo de 256 × 5. Isso não declara capacidade física do firmware; uma recusa do equipamento interrompe a carga e mantém a informação de etapas já gravadas.
- A carga física completa desta correção ainda não foi executada. Os 2 pontos encontrados no equipamento continuam preservados até o operador confirmar um envio.

## Validação

- Testes de transporte simulado: planta com 2 pontos e rota com 1, dois `point.api` e somente um `route.api`; ausência de ponto na leitura da planta impede `clearroute.api` e `route.api`.
- Testes de montagem: seleção não reduz a planta, ordem da rota preservada, inativos excluídos, ramos vazios incluídos, planta com mais de 256 pontos não truncada, UUID repetido fora da rota rejeitado.
- SQL isolado: ponto ativo fora do planejamento aparece na planta, mas não na rota; grade e histórico continuam restritos ao planejamento. Somente schema temporário é usado para esses testes.
- Teste DOM: confirmação diferencia os totais; envio direto, progresso, timeout e bloqueio de clique duplicado preservados.
- Diagnóstico reproduzível somente leitura do SQL: `dotnet run --project tests/ModuleSqlTests -- --inventory-readonly --planning=1`.
