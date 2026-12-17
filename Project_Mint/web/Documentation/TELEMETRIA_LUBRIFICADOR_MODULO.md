# Identificação do lubrificador na Rota em campo

## Implementado no SLI

- Usuário atual separado do usuário do último registro de lubrificação.
- “Lubrificando agora” somente com estado explícito e recente do módulo, nunca por GPS, telefone conectado, usuário do SLI ou simples atualização da coleta.
- Operador e estado apresentados no acompanhamento selecionado e nos cartões da frota.
- Sem amostra nova por 15 segundos: “Sem feedback atual”, mantendo a identificação anterior apenas como última conhecida. A tela selecionada expira o destaque mesmo sem nova resposta do servidor.
- Firmware sem a extensão abaixo: “Usuário atual não informado pelo firmware”; nome histórico apresentado como “Último registro”.
- Coletor Wi-Fi do navegador e coletor do servidor repassam a extensão da resposta existente. Nenhuma consulta extra, limpeza, gravação ou atualização de firmware foi adicionada.
- Replay da fila offline não reativa amostras antigas; sequência repetida/regressiva na mesma inicialização não renova a validade. Série do status deve corresponder à série consultada e à rota vinculada.

## Estado do firmware — candidato experimental produzido

Não foi comprovada uma API de status atual no firmware 1.34. As strings `User logged` da console não demonstram telemetria do operador; a imagem também contém identificação de usuário de lubrificação, mas isso não comprova exposição pela API. O campo `Usuario` dos registros é histórico, não usuário conectado agora.

O OTA `08388001_FW_V1_34_ROTA_FIX_EXPERIMENTAL.ota` altera apenas as duas instruções de vínculo da rota e o hash do pacote. **Ele não implementa esta nova telemetria**. Nenhuma atualização foi executada durante esta implementação.

Foi desenvolvida separadamente uma alteração binária para o manipulador HTTP da imagem exata auditada. O código-fonte original continua indisponível; não houve recompilação do projeto do fabricante. O novo candidato e seu contrato efetivamente implementado estão na seção abaixo. A conclusão física depende de homologação em bancada e autorização para instalar.

## OTA com correção de rota e telemetria HTTP — versão 2

Arquivo: `output/firmware-audit/telemetry-v134/08388001_FW_V1_34_ROTA_TELEMETRIA_EXPERIMENTAL.ota`.

- SHA-256: `db5df219c87d8294427a19e78760a6ffbdd570e41f7612d3b94a9435a899ed04`.
- Gerador: `tools/gerar_ota_telemetria_v134.py`.
- Emulação do hook RV32: `tools/testar_telemetria_binaria_v134.py`, 168 cenários; relatório `emulation-tests.json`. Apenas o formatador `sprintf` externo é modelado; não é emulação completa do firmware.
- O candidato inclui as duas correções da rota. Acrescenta 848 bytes ao arquivo e altera o início da resposta HTTP de registros, mantendo o restante da transmissão original. Não altera a saída USB.
- Nome público em `aplicação+0x264`: a função de leitura de usuário `0xA0022478` copia até 32 bytes para esse buffer, com terminação no byte 31, e a interface usa esse mesmo endereço. **Não é UUID.** O buffer distinto em `+0x284` não é lido nem exportado.
- Identificado: bit 26 em `+0x204`, setado na identificação e limpo nos caminhos de saída de usuário identificados.
- Armado: bit 0 em `+0x204`. Esse bit sozinho não comprova aplicação.
- Fluxo: amostra float em `+0x358`, comparada com o limiar 1.0 já usado pelo firmware. Negativos, NaN e infinito são recusados pelo novo trecho. `lubricating` requer aplicação armada **e** fluxo detectado; validação física dessa classificação ainda é obrigatória.
- Snapshot breve com interrupções mascaradas e estado de interrupção restaurado antes da formatação. Emulação verifica MSTATUS, registradores preservados, ausência de escrita no estado da aplicação e ausência de leitura do buffer privado.
- Buffer HTTP existente: 512 bytes; maior cabeçalho observado: 425 bytes, limite conservador calculado: 440. O hook usa mais 320 bytes de pilha. Margem real da tarefa, limite de partição e boot ainda precisam de teste no equipamento.
- Tamanho do payload/imagem, CRC de boot e SHA-256 OTA recalculados. Configuração da placa e flags originais de boot preservadas. Leitor independente validou integridade; isso não comprova inicialização física nem autenticidade do fabricante.

Formato efetivamente implementado, acrescido ao `result` de **HTTP** `getdatas.api?registers`:

```json
"ModuleStatus": {
  "version": 2,
  "source": "direct-snapshot-v134",
  "userName": "Carlos",
  "userIdentified": true,
  "applicationActive": true,
  "flowDetected": true,
  "lubricating": true,
  "mode": "unknown"
}
```

Exemplo de emulação, não leitura física. No logout `userName` é `null`. Não há UUID, modo de navegação, uptime, bootId ou sequência inventados: esses campos não foram comprovados para essa extensão. O SLI identifica o módulo pela consulta física `NS_IOT` já existente no coletor Wi-Fi, exige a mesma série da rota e aceita a origem explícita `direct-snapshot-v134`. Pacotes sem série física são recusados.

A validade da versão 2 depende do snapshot executado em cada resposta HTTP e do horário de aquisição do coletor, sem reaproveitar respostas em cache. O SLI descarta amostras fora da janela de 15 segundos e não aceita reordenação temporal para substituir amostra mais recente. Isso difere do mecanismo de sequência da proposta versão 1 abaixo.

**Não instalado nem homologado no módulo.** Não concluir que está em produção. Antes da gravação: confirmar imagem instalada, capacidade da partição, método de recuperação e margem de pilha; obter autorização específica. Depois: validar boot, troca/logout de operador, fluxo ligado/parado, perda de comunicação, acentos e persistência da rota após reinício. Os defeitos de limpeza não são corrigidos por esse candidato.

## Contrato versão 1 — proposta para projeto-fonte do fabricante

Acrescentar `ModuleStatus` ao objeto `result` de `getdatas.api?registers`, preservando `RegisterQtd`/`Registers` e a compatibilidade com os clientes antigos:

```json
{
  "jsonrpc": "2.0.0",
  "result": {
    "RegisterQtd": 0,
    "Registers": [],
    "ModuleStatus": {
      "version": 1,
      "serial": "2606284",
      "bootId": "boot0001",
      "sequence": 42,
      "uptimeMs": 125000,
      "userId": "6000000001",
      "userName": "Carlos",
      "lubricating": true,
      "mode": "route"
    }
  }
}
```

Valores são ilustrativos, não uma leitura física. Requisitos:

1. Obter uma amostra coerente do estado real do módulo, sem simular atividade ou deduzi-la da existência da rota. `lubricating` deve refletir aplicação efetiva segundo o sensor/estado operacional validado pelo fabricante.
2. `serial`: texto com a série física. A consulta de identidade existente também precisa funcionar no transporte utilizado; não copiar a série de outro cadastro. Pela USB, incluir também `NS_IOT` no `result` da mesma resposta de registros para identificação independente do bloco `ModuleStatus`. Se a USB não informar essa identidade, o adaptador descarta o bloco de status, sem inventar uma série.
3. `userId`: UUID ou RFID hexadecimal de 10 caracteres do usuário efetivamente identificado. Sem usuário: `null`; `userName` também `null`. O SLI prioriza o nome do cadastro correspondente de forma unívoca, não o login do administrador.
4. `bootId`: identificador diferente em cada inicialização, 8–64 caracteres alfanuméricos, hífen ou sublinhado. `boot0001` é apenas exemplo, não constante de produção.
5. `sequence`: inteiro não negativo e crescente para cada nova amostra servida; não é o contador de aplicações. Se a coleta estiver saudável, deve avançar mesmo quando o operador estiver parado.
6. `uptimeMs`: inteiro não negativo, monotônico na mesma inicialização. Contadores até `9007199254740991` para precisão no navegador.
7. `mode`: `route`, `plant` ou `idle`. `lubricating`: booleano JSON, não texto `"true"`.
8. Logout/troca de operador/fim de aplicação devem aparecer na próxima amostra. O firmware não deve reapresentar um snapshot antigo como amostra nova.
9. Preservar a resposta mesmo quando não houver registros. Não limpar registros após leitura.

O coletor acrescenta ao pacote enviado ao SLI `moduleStatusCollectedAt` em UTC/ISO-8601. O backend aceita amostras de até 15 segundos atrás e até 5 segundos no futuro. Relógios de telefone e servidor devem estar sincronizados. Esse carimbo é do coletor, não horário gerado pelo equipamento.

## Validação executada sem hardware

- Testes C#: estado explícito ligado/parado, troca de usuário, logout, associação por cadastro, série divergente, tipo inválido, sequência regressiva, fila offline, expiração e frota.
- Testes JavaScript: repasse pelo coletor sem novas requisições, legado sem status, validade local, atribuição histórica, fila e isolamento de mensagens.
- Teste HTTP com arquivos e módulos fictícios: recepção do contrato e recusa de status de outra série sem mutar o acompanhamento.

Ainda falta homologar o firmware real em bancada e verificar a tela do SLI com sensor, identificação/troca de usuário, perda de rede e reconexão reais.

## Levantamento binário adicional

`tools/diagnosticar_telemetria_firmware_v134.py` verifica 11 locais de instrução na imagem original conhecida. Evidência em `output/firmware-audit/telemetry-v134/verified-sites.json`.

- A rotina de depuração lê a palavra da aplicação em `+0x204` e mascara o bit 0 ao imprimir `Lubrificating`. O rastreamento posterior identificou o bit como aplicação armada; por isso o novo trecho também exige a comparação do sensor.
- A identificação de usuário seta o bit 26 nessa palavra. O rastreamento posterior confirmou o nome público de 32 bytes em `aplicação+0x264` e dois caminhos que limpam o bit de identificação. O buffer distinto `+0x284` não é exportado. A captura do novo trecho foi testada com restauração do estado de interrupções; falta homologação física.
- As respostas de registros serial e HTTP chamam o mesmo formatador em `0xA00458E6`, respectivamente de `0xA001264A` e `0xA0012A08`. O buffer HTTP foi verificado no caminho alterado; o caminho serial foi preservado por não haver capacidade comprovada para o cabeçalho maior.
- O acesso físico somente leitura por Wi-Fi em `192.168.25.71/getdatas.api?registers` expirou na conexão, sem resposta e sem comando de escrita.

Esse levantamento inicial foi aprofundado para o candidato versão 2 acima. O relatório de locais candidatos não substitui a emulação nem a homologação física. O OTA anterior de correção de rota continua sem telemetria; o novo arquivo tem nome e hash diferentes.
