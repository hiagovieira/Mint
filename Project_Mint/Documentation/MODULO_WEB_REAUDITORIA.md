# Reauditoria funcional do módulo — 03/12/2026

**Implementação posterior:** [complementos de 04/12/2026](MODULO_WEB_COMPLEMENTOS_2026-12-04.md) registra o fechamento das cinco pendências abaixo e os limites mantidos. Este documento preserva o diagnóstico anterior.

## Resultado

**Paridade ainda parcial.** Nova comparação realizada após a implementação operacional, usando somente os fluxos atuais do legado. Testes aprovados não substituem a comparação de comportamento nem a validação em equipamento.

Nenhuma alteração funcional ou operação de equipamento foi executada nesta revisão.

## Pendências confirmadas

### 1. Histórico de envio e contexto da carga — alta prioridade

`TransfertData.BTransfert_Click` chama `SaveHistory_Send_Data` após a carga do módulo novo (`TransfertData.cs`, aproximadamente 1111–1113). O método, aproximadamente 2026–2050, substitui HISTORY_SEND_DATA da série e registra cada ponto enviado com planejamento, lubrificador e nome do planejamento.

A web atualiza DateLastTransfert, mas não grava esse histórico de envio nem oferece a seleção equivalente de planejamento/lubrificador. A descarga web pode aproveitar um HISTORY_SEND_DATA criado pelo desktop, mas não cria o contexto ao carregar pela própria web. Isso limita o rastreamento carga → descarga → relatório.

### 2. Relatório operacional de execução na web — alta prioridade

O histórico da descarga é persistido, mas a interface de relatórios ainda oferece relatório de rota planejada baseado em SCHEDULES, não a consulta do novo HISTORY/HISTORY_REPORT por relatório de execução.

O legado possui ReportTournee/ReportingTournee para resultados, anomalias e renderização RDLC. Gravar o relatório no SQL e mostrar seu ID não equivale a oferecer sua consulta/impressão na web.

### 3. Fallbacks de comunicação incompletos

- `TransfertData.InsertNewModule` (aproximadamente 1649–1660) tenta a API GET e depois RPC `insert`. `ModuleOperations.Transfer` exige Done diretamente no GET, sem esse fallback.
- A limpeza de rotas web só tenta RPC quando recebe JSON sem Done. Se a API GET retornar HTTP 404/405, a operação termina antes do fallback que existe no legado.
- A ausência de reenvio após timeout é uma proteção intencional e deve permanecer. Ausência inequívoca de endpoint e resposta de operação indeterminada não devem receber o mesmo tratamento.

### 4. Perfis e disponibilidade de ações não estão totalmente alinhados

- O legado habilita bootloader por ModBootLoader. Na web, F8 apenas encaminha ao F2, que exige ConfigSite; um perfil com ModBootLoader sem ConfigSite fica sem acesso à manutenção.
- Botões F8 de carga são habilitados por ModTranfert, mas a API também exige consultas da estrutura. A descarga possui exigências adicionais no backend que nem todos os botões espelham. O resultado pode ser botão aparentemente autorizado seguido de HTTP 403.
- F8 não tem o mesmo filtro de visibilidade do ModuleAccess da API; perfil sem direitos pode abrir a tela e receber erro, em vez de ver a opção indisponível.

Essas diferenças não permitem bypass do backend, mas impedem equivalência de operação por perfil.

### 5. Revisão da descarga por registro incompleta

O legado permite atribuir anomalia/ação corretiva e comentário a registros selecionados (`DataRead.bAdd_Click`, `button1_Click_1`, `buttonValidComment_Click`). A web oferece somente classificação automática e comentário global; não oferece essas edições por linha.

Tags desconhecidas são exibidas, mas bloqueiam o lote até associação no cadastro e nova leitura. Não existe fluxo de associação diretamente na prévia.

## Compatibilidade e limites conhecidos

- A série NS_IOT é obrigatória antes da carga Wi-Fi web; o legado pode carregar com identificação fixa. Firmware sem esse RPC poderá precisar de um fluxo explícito de associação, sem apresentar uma constante como leitura real.
- USB não oferece RPC de série no protocolo atual; a descarga utiliza associação manual confirmada e a carga não atualiza automaticamente a data de um cadastro sem série real.
- Deduplicação é por lote completo, pois o firmware não fornece identidade inequívoca de cada evento.
- A seleção só é recusada por excesso de 256 pontos no servidor; a interface ainda permite marcar acima desse limite.
- Não foram validados layout em navegador nem comunicação com módulo físico.

## Itens antigos que não são requisitos esquecidos

- Não reativar WinUSB binário, calibração antiga ou sincronização removida.
- Não listar SCHEDULES.PerformedDate, registros de pontos esquecidos tipo 3 ou HISTORY_LUBRICATOR como lacuna comprovada do fluxo novo apenas por existirem no fonte. As chamadas encontradas dependem do ramo antigo de pacotes, não da leitura manual atual do módulo novo.
- ClearPlant sem fallback e RPC/limpeza persistente de usuários indisponíveis por USB correspondem às restrições atuais do legado.

## Testes repetidos

- Build: zero erros e avisos.
- 34 verificações de comunicação simulada.
- 28 verificações SQL em esquema isolado, removido após o teste.
- 101 verificações de autorização.
- Testes DOM de F8, configuração, menus e inatividade aprovados.

**163 verificações específicas aprovadas**, além dos testes de interface. Nenhum equipamento acessado, porta aberta ou dado real confirmado nesta revisão.
