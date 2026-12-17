# Ponto em execução no módulo → Rota em campo

> **09/12/2026 — hipótese de identidade refutada no equipamento. Não instalar a V.1.37.** Com a tag reconhecida e a aplicação armada, o campo retornou `40000000-0000-4000-8000-000000000003`, identidade de lubrificante, em vez do ponto esperado `50000000-0000-4000-8000-000000000005`. `app+0x308` e o cache `app+0x30C` pertencem ao lubrificante. A V.1.38 corrige a origem para `app+0x304`, usada pelo salvamento nativo de registros e pela comparação da tag do ponto. O SLI passou a ignorar integralmente a identidade V3 e somente aceita identidade V4 da origem corrigida. O restante deste documento é o registro histórico da hipótese e dos testes sintéticos, não prova física do ponto.

## Comportamento

- O UUID emitido pelo módulo identifica exatamente o TRANSPONDER congelado na rota. Seu COMPONENTS é a área operacional; MACHINERY continua sendo a linha/seção. Nomes iguais não identificam pontos.
- Aplicação armada + UUID válido da rota: **Ponto identificado · aguardando fluxo**.
- Mesmo ponto com fluxo detectado: **Em lubrificação**, destacado em verde na árvore e nos detalhes.
- Parar o fluxo não conclui o ponto nem avança a rota.
- O registro novo do módulo determina conclusão/ocorrência segundo quantidade e tolerância existentes. Após a aplicação ser desarmada, o painel apresenta o próximo ponto pendente. Duplicatas não avançam outro ponto.
- Se o operador executar fora da sequência, o painel acompanha a área e o ponto efetivamente informados, sem presumir o primeiro pendente.
- UUID fora da rota ou duplicado gera diagnóstico explícito, sem atribuição por nome ou aproximação.
- Feedback expira após 15 segundos sem amostra atual, inclusive no navegador sem polling. Não se mantém um ponto ficticiamente em execução.
- Consulta do coletor e atualização do painel: intervalo de 2 segundos, sem sobreposição de leituras. É acompanhamento por consulta periódica, não push instantâneo. Latência inclui rede, resposta do módulo e sincronização; aplicações inteiras entre duas amostras podem aparecer somente na conclusão registrada. Coleta depende da tela/coletor ativo e das condições de GPS já exigidas.

## Firmware

A V.1.36 instalada publica operador e fluxo, mas não o ponto. O SLI continua compatível e informa essa limitação, sem atribuir seu fluxo ao próximo da lista.

**V.1.37 experimental**, instalada com autorização em 09/12/2026 no módulo 2606284:

`output/firmware-audit/telemetry-v137/08388001_FW_V1_37_PONTO_ATUAL_EXPERIMENTAL.ota`

SHA-256: `e93ba586192eced28fffc7cfbcfe65cdfa411c97268f3fe0167115b621e8c993`.

Extensão HTTP `ModuleStatus.version = 3`, mantendo os campos V2 e acrescentando `activePointUuid`. É null quando a aplicação não está armada ou não há ponteiro de ponto selecionado. Não muda o protocolo USB original; esta nova telemetria é HTTP/Wi-Fi.

### Base binária auditada

Mesma imagem original e hash registrados na documentação V.1.36. Mantidos o callback HTTP correto, correções de vínculo da rota e os campos de usuário já validados.

- `A001A098..A001A0C0` compara os quatro words do ponto selecionado (`app+0x308`) com o UUID em `app+0x30C..0x318` antes de armar a aplicação em `A001A0E2`.
- A V.1.37 copia esse UUID em uma captura junto de flags, nome e fluxo. Não desreferencia o ponteiro de banco de dados nem o exporta.
- O UUID nativo usa quatro uint32 little-endian, apresentados por ordem de words/halfwords como o formatador original `%08X-%04X-%04X-%04X-%04X%08X`. Não é `Guid.ToByteArray()`.
- A resposta segue usando heap de 1024 bytes. Wrapper utiliza 400 bytes adicionais de stack, incluindo o sétimo argumento variádico na pilha. Cabeçalho máximo observado nos testes: 484 bytes.

## Validação executada

- 504 combinações de nome/identificação/aplicação/fluxo/quantidade de registros no callback HTTP nativo; 168 respostas completas vazias e 336 cabeçalhos com registros positivos.
- 16 casos adicionais de identidade: UUID assimétrico, ponto diferente, aplicação armada/desarmada, ponteiro presente/ausente e fluxo ativo/parado. Ponteiro fictício não mapeado demonstra que não há desreferência.
- 3 regressões de outras consultas, preservação de ABI, estado, limites de heap e flags de interrupção.
- 12 cenários de vínculo de rota (24 execuções binárias).
- Leitura independente do OTA: versão, tamanho, hash e três CRCs válidos.
- Regressão da V.1.36: 504 casos continuam aprovados.
- Backend SLI: identidade exata, execução fora da sequência, área correta, pausa de fluxo, conclusão pelo registro, duplicatas, ponto desconhecido/ambíguo e expiração.
- Testes DOM/coletores/GPS e 148 verificações HTTP isoladas aprovados. Não são validação visual nem física de aplicação.

## Pendente no equipamento

Boot físico e resposta HTTP V3 confirmados após um envio e um reinício autorizados. O serviço de leitura do SLI também recebeu a telemetria V3. O estado inicial é aplicação desarmada, sem usuário identificado e `activePointUuid: null`.

**Planta e rota estavam vazias antes da instalação e continuaram vazias depois.** Os dois usuários, lubrificantes e registros permaneceram iguais. Nenhum comando de limpeza ou carga foi executado. O SLI foi reiniciado após a manutenção.

Evidências: `output/hardware-backups/install-v137-20261209-121218Z/validation-summary.json`, `output/firmware-audit/telemetry-v137/hardware-validation.json` e `output/communication-validation/wifi-bridge-20261209-121440Z/reading.json`.

Ainda pendentes: carregar a rota escolhida pelo operador, selecionar/identificar MACACO MEC/JACK DS EN, conferir o UUID real, aplicar com fluxo, salvar o registro, avançar para DS SA e comparar com o painel. Troca de ponto, perda de comunicação e margem de stack sob operação real devem ser conferidas. Boot e presença do campo não constituem validação física da aplicação completa.
