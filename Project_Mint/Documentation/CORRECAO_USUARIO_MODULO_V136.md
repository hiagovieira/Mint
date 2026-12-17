# Usuário do módulo → SLI: correção do caminho HTTP

## Causa confirmada

A falha das versões experimentais 1.34/1.35 foi a identificação incorreta do transporte. O endereço `A0012A08` pertence ao comando `getdatas.api` da tabela serial (`fgetdatasFunction`, entrada `A00126FE`). Não pertence à API HTTP.

O registro nativo de `/getdatas.api` em `A00202D2..A00202F0` fornece o callback **A00124E6** (`fGetDataBaseApi`). Esse callback configura a transmissão HTTP posterior com `fSendDataBaseApi` em **A0011A90**. Seu formatador do cabeçalho de registros fica em **A001264A**, usando buffer de heap de **1024 bytes** alocado em `A00125AE..A00125B6`.

Essa distinção explica por que o módulo informava V.1.35, mas a leitura HTTP continuava sem ModuleStatus. A documentação antiga que chama A001264A de caminho serial e A0012A08 de HTTP está incorreta. Este diagnóstico a substitui.

## Candidato V.1.36

Arquivo: `output/firmware-audit/telemetry-v136/08388001_FW_V1_36_ROTA_TELEMETRIA_EXPERIMENTAL.ota`.

SHA-256: `fc72429041314e48cfd1e1fe7df47b6111f01d7ea4f3c98b713731ed79b6b558`.

- Construído novamente a partir do OTA original conhecido, não sobre a V.1.35.
- Restaura integralmente a rotina serial original.
- Altera o cabeçalho HTTP no endereço correto, com continuação e ABI próprios desse chamador.
- Mantém o nome público da aplicação, o estado de identificação e os sinais separados de aplicação armada/fluxo.
- O nome é null quando não há usuário identificado. Não usa login do telefone ou histórico.
- Mantém as duas correções de vínculo da rota.
- Não altera boot flags, parâmetros da placa ou políticas de segurança.
- Não executa limpeza, carregamento ou instalação automaticamente.

## Validação offline

`tools/testar_http_telemetria_v136.py` executa o callback HTTP recuperado do registro real, desde a entrada até a saída. Não começa diretamente no trecho injetado como os testes anteriores.

- 504 casos: 168 respostas HTTP completas com zero registros; 336 casos de cabeçalho de resposta com quantidade positiva.
- Identificação, logout, nome UTF-8/escapado, estados armada/fluxo, NaN/Inf, stack, registradores preservados, limite de heap e continuação conferidos.
- Três regressões de consulta: planta, rota e lubrificantes.
- O mesmo teste rejeita a V.1.35 por ausência de ModuleStatus, reproduzindo a falha física anterior.
- 12 casos adicionais de referência de rota, 24 execuções binárias.
- Leitura independente do OTA confirma V.1.36, tamanho, SHA-256 e três CRCs.

O teste modela libc, alocação, I/O HTTP e uma extração unsigned THead limitada ao comprimento validado. Não é emulação completa do firmware e não verifica o envio de registros não vazios, boot, armazenamento ou RFID/sensor físicos.

## Estado

**V.1.36 experimental instalada com autorização em 09/12/2026 no módulo 2606284 (192.168.25.71).** Foi realizado um único envio e um reinício. A leitura física confirmou a versão e a presença de ModuleStatus; a leitura pelo serviço SLI também confirmou suporte à telemetria. Planta, rota, usuários, lubrificantes e registros permaneceram iguais às cópias anteriores. Nenhum comando de limpeza foi executado.

Após reiniciar, o equipamento retornou `userIdentified: false` e `userName: null`. Portanto, **a identificação, troca e saída de um usuário real ainda aguardam validação física**. Os nomes nos arquivos de resposta emulada são dados sintéticos de teste, não observações do módulo real.

Evidências: `output/hardware-backups/install-v136-20261209-114451Z/validation-summary.json`, `output/firmware-audit/telemetry-v136/hardware-validation.json` e `output/communication-validation/wifi-bridge-20261209-114800Z`.

## Identifica??o f?sica confirmada

Ap?s o usu?rio identificar o lubrificador no equipamento, a API retornou `userIdentified: true` e `userName: "Lucas"`. A leitura real pelo servi?o SLI confirmou a s?rie 2606284 e o mesmo nome ?s 11:50:35 UTC de 09/12/2026. O equipamento informou aplica??o e fluxo inativos; portanto, reconhecer o operador n?o foi confundido com lubrifica??o em andamento.

Evid?ncia: `output/communication-validation/wifi-bridge-20261209-115035Z/reading.json`. Ainda n?o foram observadas troca/sa?da de operador nem nova ingest?o pela coleta do telefone ap?s o rein?cio do servidor.
