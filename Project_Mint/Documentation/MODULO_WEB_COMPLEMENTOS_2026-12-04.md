# Complementos operacionais — 04/12/2026

Implementação das cinco pendências da reauditoria anterior, sem reativar protocolos antigos.

## Carga vinculada ao planejamento

- F8 exige planejamento e lubrificador ativo; valida se cada ponto pertence aos grupos/RoadsID do planejamento.
- Prévia guarda contexto e versão no servidor. Alterações da seleção invalidam a prévia.
- Depois da confirmação física, substitui HISTORY_SEND_DATA da série pelos pontos realmente enviados, com IdPlanning, NomGraisseur e NomPlanification, junto da atualização de DateLastTransfert.
- Na USB, o operador seleciona um módulo ativo e confirma a associação à série; essa associação é identificada como manual. No Wi-Fi, série selecionada é comparada com a leitura real antes da escrita.
- Falha SQL posterior à carga é apresentada como aviso de metadados; não causa nova transmissão física.

## Revisão da descarga

- Anomalia, ação corretiva e comentário individual editáveis por registro.
- Backend aceita somente índice, motivo, ação e comentário; não permite alterar ponto, quantidade, pressão ou duração recebidos do equipamento.
- Índices repetidos, motivos inexistentes, textos inválidos e cadastro de motivos alterado desde a prévia são rejeitados.
- Persistência em IdError, CommentError e Comment, na mesma transação do relatório.
- Repetição do lote confirmado com anotações diferentes é recusada, sem alegar que alterou um relatório já gravado.

## Relatório de execução

- Consulta paginada dos relatórios efetivamente gravados em HISTORY_REPORT/HISTORY.
- Detalhes com pontos, componentes, máquinas, lubrificantes, lubrificadores, quantidades, pressão, motivos e comentários.
- Acesso no F8 e em F4 → Relatórios de execução, exclusivo de RappConsult.
- Impressão HTML com estilo próprio que oculta menus e formulários pendentes. É uma apresentação web, não reprodução binária do RDLC.

## Fallbacks RPC

- Cadastros GET sem Done ou com HTTP 404/405 usam RPC insert, com o tipo, valores e identificador do legado.
- Limpeza de rotas segue a mesma regra.
- Timeout, falha de transporte e HTTP 500 não causam reenvio de escrita indeterminada.
- USB não muda automaticamente para Wi-Fi quando um endpoint não existe.

## Perfis e interface

- ModBootLoader permite firmware/reinício no próprio F8 sem exigir ConfigSite. Os endpoints F2 antigos continuam protegidos por ConfigSite.
- ModTranfert controla carga e consulta operacional dos pontos; ModLoadData controla descarga e revisão. Não exigem direitos genéricos de cadastro que o fluxo original não exigia.
- RappConsult controla somente relatórios; não habilita comunicação física.
- Negação de rota invalida/oculta a tela anterior, evitando disparo de ações de uma seção antiga.
- Seleção limitada a 256 pontos também na interface, além da validação do servidor.
- Manutenção verifica destino e versão da conexão sob o mesmo bloqueio exclusivo das outras operações.

## Validação

- Build sem erros/avisos.
- 73 testes de comunicação simulada, 48 testes SQL isolados e 112 verificações de autorização.
- Testes DOM cobrem planejamento/lubrificador, revisão por linha, relatórios, perfil exclusivo de relatórios e bootloader sem ConfigSite, além das regressões anteriores.
- Login legado e consultas dos novos endpoints no SQL real aprovados; escritas de teste foram isoladas ou revertidas.
- Nenhum comando foi enviado ao módulo físico e nenhuma porta COM foi aberta nos testes.

## Limites mantidos

### Validação posterior com o equipamento conectado

**Carga física autorizada e concluída em 04/12/2026:** mantido SLI ID 1 ativo; duplicados IDs 1003/1004 desativados sem exclusão. Planejamento TESTE, lubrificador Hiago Henrique, pontos 5/6/7/8 enviados uma única vez pela USB COM6. O módulo confirmou os quatro pontos e a consulta posterior retornou as quatro rotas.

A gravação inicial dos metadados foi revertida porque a validação contava também módulos inativos com a mesma série. Corrigidos a consulta de unicidade e o UPDATE para considerar somente módulos ativos; adicionada regressão SQL com duplicado inativo (49 testes SQL aprovados). O histórico de envio foi reconciliado separadamente, usando a evidência da carga confirmada e cópia de segurança dos vínculos antigos: quatro linhas para a série 2606282/planejamento 1/Hiago Henrique e data atualizada somente no módulo ativo. Nenhuma retransmissão física foi realizada para essa correção.

Evidências privadas: `module-authorized-transfer-20261204-082752.json` e `module-confirmed-metadata-repair.json`, em `web/App_Data/Validation`. A primeira preserva também o aviso inicial, e a segunda comprova sua resolução. Firmware, reinício, apagamento de tag e limpeza independente não foram executados nesta validação.

Em 04/12/2026, o módulo real respondeu na USB COM6, 115200 baud. A conexão compartilhada foi salva no F8 após uma consulta bem-sucedida. Teste pela conexão salva, consulta de rotas e leitura de registros responderam HTTP 200; a descarga informou zero registros. A tentativa no Wi-Fi anteriormente configurado expirou. Não foi inventada série por USB.

Esta validação acessou o equipamento somente para consultas. Não houve envio de carga, apagamento de tag/rotas/usuários, reinício, atualização de firmware nem commit de descarga no banco. Essas operações físicas permanecem sem teste ponta a ponta e exigem confirmação específica. Evidência resumida, sem credenciais ou conteúdo dos registros: `web/App_Data/Validation/module-readonly-20261204-082402.json`.

Reverificação posterior à aplicação: build e os 73 testes de comunicação, 48 SQL e 112 de autorização passaram novamente, assim como DOM F8/configuração e inventário de menus. Não foi identificada nova omissão nas cinco pendências tratadas nesta entrega. Esta conclusão é limitada ao escopo F2/F8 revisado e não certifica toda a migração nem o equipamento físico.

- Validação com equipamento conectado e revisão visual de impressão no navegador ainda necessárias.
- Deduplicação continua por lote completo: sem ID/timestamp individual do firmware, lotes crescentes ou ciclos físicos idênticos não podem ser diferenciados perfeitamente. O diário agora valida a assinatura do relatório existente e não depende de credenciais para identificar o banco.
- Tags desconhecidas continuam bloqueando o lote até associação no cadastro e nova leitura; não se inventam pontos nem se descarta registro.
- Relatórios acima de 10.000 linhas e catálogos acima de 50.000 registros retornam limite explícito.
