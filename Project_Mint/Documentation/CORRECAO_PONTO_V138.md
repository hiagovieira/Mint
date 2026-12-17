# Correção física da origem do ponto — V.1.38

## Falha da V.1.37

Ao reconhecer a tag, o equipamento informou usuário Lucas, aplicação armada, fluxo inativo e UUID `40000000-0000-4000-8000-000000000003`. Esse UUID identifica lubrificante. O esperado para MACACO MEC/JACK DS EN é `50000000-0000-4000-8000-000000000005`.

A comparação que antecede a liberação da aplicação verifica o **lubrificante**, não o ponto. A interpretação semântica da V.1.37 estava errada. Os testes anteriores reproduziram a mesma hipótese ao preencher o cache com um UUID de ponto; portanto, não identificaram esse erro.

## Origem corrigida

- `app+0x304`: ponteiro para o UUID do ponto. Usado na comparação da tag em A001BB14..A001BB52 e na cópia dos quatro words para a escrita da tag em A0014786..A00147AA.
- Salvamento nativo: A00113DE..A00113F6 fornece `app+0x304` como ponto e `app+0x308` como lubrificante.
- `app+0x308`: ponteiro do lubrificante; `app+0x30C..0x318`: cache da identidade do lubrificante.

A extensão V.1.38 copia os 16 bytes do UUID do ponto sob a captura com interrupções suspensas, apenas quando a aplicação está armada e o ponteiro não é nulo e está alinhado. O firmware nativo usa esse mesmo ponteiro; não há descoberta de endereços nem leitura arbitrária solicitada pela rede. A captura é limitada, mas a validade do ponteiro e o comportamento sob limpeza/carga concorrentes continuam dependendo do ciclo de vida nativo e precisam de teste físico. Não executar manutenção de dados enquanto aplica.

## Contrato e compatibilidade

`ModuleStatus.version=4`, `source=direct-point-v134`. Mantidos nome e flags de aplicação/fluxo; campo `activePointUuid` usa a origem corrigida. Sem aplicação armada, fica null. Não existe modo inventado nem conclusão baseada somente em fluxo parado.

O SLI ignora a identidade da V.1.37/V3, inclusive se ela coincidir com algum UUID da rota. Feedback de usuário/fluxo V2/V3 continua válido. Também não aceita identidades V3 antigas persistidas como ponto atual.

## Artefato e testes

`output/firmware-audit/telemetry-v138/08388001_FW_V1_38_PONTO_CORRIGIDO_EXPERIMENTAL.ota`

SHA-256: `1184149464f180ad15b612885e3e06267851b00cdd608adecf3af15fc5211dca`.

504 combinações no callback HTTP e 16 verificações adicionais de ponto. As novas fixtures mantêm **ponto e lubrificante diferentes**: ponto na memória apontada por app+0x304; lubrificante tanto em app+0x308 quanto em app+0x30C. Casos sem ponteiro também mantêm o lubrificante presente. Assim, copiar novamente o lubrificante falha no teste. Máximo observado de cabeçalho: 481 bytes, no buffer nativo de 1024 bytes. ABI e estado preservados; wrapper com 400 bytes de stack.

**Experimental instalada com autorização em 09/12/2026 no módulo 2606284.** Um envio, um reinício; retorno físico confirmou V.1.38 e telemetria V4 de origem `direct-point-v134`. Planta, rota, usuários, lubrificantes e registros conferidos iguais às cópias anteriores. Nenhuma limpeza ou carga executada.

Evidência: `output/hardware-backups/install-v138-20261209-122744Z/validation-summary.json` e `output/firmware-audit/telemetry-v138/hardware-validation.json`.

Após reiniciar, aplicação desarmada, usuário não identificado e UUID null são esperados. Pendente reconhecer novamente a tag e validar fisicamente o UUID MACACO, fluxo e registro final no painel. Não declarar o vínculo físico corrigido apenas pela versão ou pela presença do campo.

## UUID físico confirmado

Após nova identificação da tag, a leitura direta e o leitor real do SLI retornaram usuário Lucas, aplicação armada e UUID `50000000-0000-4000-8000-000000000005`. Esse UUID coincide com exatamente um ponto congelado no acompanhamento: ponto 5, MACACO MEC/JACK DS EN, área DESEMPENAD/ROL PUXA 2. Sem fluxo na amostra; não foi declarada aplicação em andamento nem conclusão.

Evidência: `output/communication-validation/wifi-bridge-20261209-123059Z/reading.json`. A coleta vinculada ao telefone ainda tinha como último contato 11:53:41 UTC; a leitura de diagnóstico não foi inserida como se tivesse sido coletada pelo telefone. Pendentes retomar o coletor, observar fluxo real e receber o registro final para validar avanço no painel.
