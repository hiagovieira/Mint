# Início da coleta com módulo online

- Criar/atribuir rota e compartilhar GPS não iniciam coleta nem cronômetros.
- Ao iniciar, o coletor consulta registros do módulo. Falta de resposta, protocolo inválido ou série diferente bloqueiam o início. O navegador usa o coletor local com verificação de origem; o servidor usa a conexão do F8. USB sem série continua sendo uma associação manual, não uma identidade verificada.
- Após leitura válida, vincula o coletor e sincroniza imediatamente a leitura inicial com `beginCollection: true`. Só após confirmação anuncia coleta iniciada e agenda consultas a cada 5 segundos. Falha nessa sincronização não cria início pendente offline.
- O servidor persiste `collectionStartedAt` uma única vez. Sincronizações, reconexões e recarregamentos não zeram o relógio. Reenvio comum da fila offline não cria esse marco.
- Rota, primeira área operacional e primeiro ponto iniciam juntos. Ao receber conclusão válida, congela o ponto e inicia o seguinte; fecha a área e a rota quando seus pontos terminam.
- Esses relógios medem **tempo operacional da coleta**, incluindo espera, comunicação e pausas. Não comprovam duração física de lubrificação. A duração física enviada pelo equipamento fica preservada em `moduleDuration`; médias e somas medidas pelo módulo continuam separadas dos relógios operacionais.
- A primeira leitura permanece baseline: registros antigos não concluem pontos. Não envia carga, limpa rota, altera firmware ou apaga registros do módulo.

Testes: `tests/RouteDurations`, `tracking_dom.test.cjs`, `tracking_duration.test.cjs`, `tracking_collector.test.cjs`, `tracking_start_visual.cjs`. Transportes simulados e dados isolados; sem início de coleta real durante os testes.

## Entrada no celular

Depois da autenticação/vinculação, o celular mostra somente **Iniciar rota**. Antes do toque não solicita GPS, busca a rota nem consulta o módulo. O toque solicita a autorização de localização, abre a rota atribuída e verifica o módulo; somente a leitura válida sincronizada inicia os tempos. Falhas continuam sendo exibidas, sem anunciar coleta iniciada.

No celular não inicializa Leaflet nem MapLibre, não busca tiles e não exibe mapa, coordenadas ou comandos 2D/3D. O GPS autorizado continua sendo compartilhado com o desktop, que mantém seu mapa e controles. É possível interromper o compartilhamento. Reautorizações de GPS não retomam coleta sem ação explícita.

Validação visual móvel: `tracking_start_visual.cjs` verifica a tela com um único botão, nenhuma chamada antes do toque, coleta após autorização e ausência de mapa/rolagem horizontal. Dados e GPS simulados.
