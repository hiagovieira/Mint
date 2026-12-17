# Status da rota sem conexão

## Causa confirmada

O resumo em `tracking.js` usava somente a existência de `baseline` ou eventos históricos para exibir “Rota em andamento”. Uma leitura antiga mantinha esse rótulo sem telefone/coletor conectado.

Na inspeção somente leitura, duas sessões salvas tinham baseline e última leitura de 07/12/2026, sem `liveModuleStatus`. A resposta USB física salva após o teste de limpeza também não contém `ModuleStatus`.

## Correção

- Baseline/histórico não comprovam execução atual.
- Sem amostra recente: “Sem comunicação atual com o módulo”.
- Coleta explicitamente pausada: “Coleta pausada”.
- Leitura recente sem telemetria: “Coleta ativa · lubrificação não confirmada”.
- “Lubrificação em andamento” exige telemetria válida, recente e estado explícito de aplicação.
- Os dois indicadores da rota expiram localmente após 15 segundos, mesmo se o polling parar. Histórico e conclusão permanecem preservados.
- Mensagem de recepção do coletor deixou de afirmar “Rota em andamento” só porque chegou uma leitura.
- O nome atual continua separado do nome no último registro. Não há nome de administrador, nome antigo ou nome cadastrado usado como substituto de feedback atual.

## Validação

Testes JavaScript de execução, duração/expiração, DOM, UI, coletor, fila, geolocalização e mapa aprovados. Testes .NET de duração e telemetria V1/V2 aprovados. Servidor confirmou entrega do script atualizado e do novo identificador de cache.

Não foi instalado firmware nem alterado o histórico. O firmware USB original não fornece usuário atual; o OTA experimental com telemetria HTTP não foi instalado nesta correção. Esses testes não confirmam a identificação física do lubrificador no equipamento.
