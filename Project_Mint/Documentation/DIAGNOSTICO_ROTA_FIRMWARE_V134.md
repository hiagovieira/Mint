# Firmware 1.34: rota contada, mas sem itens navegáveis

## Estado observado em 08/12/2026

- O operador confirmou firmware **1.34** e relatou contador de rota **1**, mas lista vazia.
- Consulta física USB: 8 pontos em `getdatas.api`; 1 ponto em `getdatas.api?route`, correspondente a MACACO MEC/JACK DS EN, UUID `50000000-0000-4000-8000-000000000005`; zero registros de execução.
- SQL `HISTORY_SEND_DATA`: somente ponto 5, planejamento 1, TESTE. A quantidade recebida corresponde à seleção efetivamente enviada, não aos quatro pontos disponíveis no planejamento.
- Evidências de leitura: `output/communication-validation/20261208-125129/`. Nenhum comando de limpeza, nova carga ou atualização foi enviado durante este diagnóstico.

## Defeito encontrado na imagem local

Imagem analisada: `C:/Users/Theo/Downloads/08388001_FW_v_1_34.ota`.

SHA-256: `32f528f7f7675da5475c06405a4cc743c0ad2dd0466bdfb23bd6d86a52315333`.

O operador confirmou a mesma versão; não foi extraída a imagem da flash instalada para comprovar identidade binária. A conclusão abaixo é baseada na análise estática deste arquivo, corroborada pelo sintoma físico.

Na função identificada pela string `fInsertRoute`, em **0xA0023826**, o registro de rota utiliza UUIDs de 16 bytes:

| Campo | Posição no registro |
|---|---:|
| Ponto | +0 |
| Componente | +16 |
| Máquina | +32 |
| Planta | +48 |

1. A rotina procura o ponto pelo UUID e copia o UUID de seu componente para rota +16, em **0xA0023A36–0xA0023A4C**.
2. Ao procurar o componente, em **0xA0023A6C–0xA0023A8C**, monta o endereço do início da rota, +0, em vez de +16. Compara portanto **UUID do ponto** com os UUIDs dos componentes.
3. Ao procurar a máquina, em **0xA0023AD0–0xA0023AF0**, repete o problema: usa +0 em vez de +32.
4. A comparação de UUIDs em **0xA002223C–0xA0022258** compara quatro palavras, totalizando 16 bytes, e retorna 1 quando iguais.
5. Se os pais não forem encontrados, as buscas terminam sem preencher os UUIDs seguintes. Mesmo assim o caminho de finalização incrementa a quantidade da rota, em **0xA0023B18–0xA0023B44**.

O modelo reproduz um registro contado com UUID do ponto e do componente, mas sem vínculo válido de máquina/planta. Isso explica como a leitura plana por API pode retornar o ponto sem que a hierarquia da rota esteja íntegra. A renderização completa da interface do firmware não foi emulada.

## Correção a implementar no código-fonte do firmware

Reconstrução da lógica esperada, não nomes/estruturas do projeto original:

```text
route.pointUuid = selectedPoint.uuid
route.componentUuid = selectedPoint.componentUuid
component = findComponent(route.componentUuid)   // não route.pointUuid
route.machineUuid = component.machineUuid
machine = findMachine(route.machineUuid)         // não route.pointUuid
route.plantUuid = machine.plantUuid
validar todas as referências antes de gravar e confirmar Done
```

Na imagem analisada, os dois cálculos de ponteiro relevantes são:

| Endereço da imagem | Offset no OTA | Atual | Campo correto |
|---|---|---|---|
| 0xA0023A6C | 0x24C6C | `addi s4,s4,-0xD0` | imediato -0xC0: componente, +16 |
| 0xA0023AD0 | 0x24CD0 | `addi s4,s4,-0xD0` | imediato -0xB0: máquina, +32 |

Esses pontos documentam a correção de origem; **não constituem um OTA pronto para atualização**. Validação de empacotamento, integridade, compilação e testes no equipamento ainda é necessária. Nenhum byte do OTA foi modificado.

Não corrigir o software de envio fazendo todos os níveis compartilharem UUIDs: isso conflita com múltiplos equipamentos/componentes e esconderia a falha no firmware.

## Reprodução verificável sem equipamento

```powershell
python tools/diagnosticar_rota_firmware_v134.py 'C:/Users/Theo/Downloads/08388001_FW_v_1_34.ota'
```

O script verifica o cabeçalho e os campos das duas instruções ADDI; testa o modelo de busca/cópia de UUIDs com dois pontos e pais distintos. Cinco verificações passaram. Relatório: `output/communication-validation/route-v134-evidence.json`.

Disassembly adicional: `output/communication-validation/route-diagnostic-xrefs-v134.txt`. Instruções PULP customizadas devem ser tratadas como palavras de quatro bytes, não como duas instruções comprimidas; a comparação de UUIDs foi conferida preservando esse alinhamento.

## Pendente para conclusão

### Pacote OTA experimental finalizado

Arquivo: `output/firmware-audit/route-fix-v134/08388001_FW_V1_34_ROTA_FIX_EXPERIMENTAL.ota`.

- SHA-256: `5628873ed64c8982f0922b030380d3f6fd3a2d9c9f31e903db462ddad91bc3bc`.
- Gerador reproduzível: `tools/finalizar_ota_rota_v134.py`; testes: `tools/test_finalizar_ota_rota_v134.py`.
- Mudanças: dois bytes das instruções e 32 bytes do SHA-256 do payload no cabeçalho OTA. Tamanho, metadados de versão, cabeçalho de boot e configurações da placa preservados integralmente.
- O original já utiliza `hash_ignore=1`, `crc_ignore=1` e hash de boot com sentinela `DEADBEEF`. Nenhum desses campos foi alterado. O significado foi conferido nos arquivos oficiais `bflb_port_boot2.h/.c` do SDK Bouffalo Lab, commit `a1ff6ad1b90734e84bb6f9b2bf835bcf29e1acc5`; layout OTA em `components/fota/ota/ota.h`. Referências completas no manifesto.
- O leitor independente `tools/ler_ota.py` confirmou tamanhos, SHA-256 do payload e os três CRCs existentes. Relatório em `final-independent-validation/report.json`.
- Emulação Unicorn RV32 do trecho real `0xA0023A50–0xA0023B18`: 12 cenários, 24 execuções entre original/candidato, com posição de rota e posição de componente variadas. O original falha nos vínculos; o candidato preenche os pais esperados. Comparação de UUID e memcpy foram substituídas por hooks equivalentes, pois usam instruções customizadas. Não é emulação completa do firmware. Evidência: `instruction-emulation.json`.

**Finalizado como pacote experimental; não homologado no equipamento.** Nenhuma atualização, reinicialização ou limpeza foi executada. Faltam confirmação de identidade do binário instalado/método de recuperação, autorização específica para instalar, teste de boot, lista de rota no visor e persistência após reinício. O pacote não corrige os defeitos de limpeza descritos no relatório separado. A versão textual continua V.1.34; distinguir os arquivos pelo hash/nome, não pela tela Sobre.

### Experimento offline adicional

Foi criada uma cópia experimental em `output/firmware-audit/route-fix-v134/route-fix-code-only.bin.analysis` pelo script `tools/preparar_correcao_rota_v134.py`. O original foi preservado. Apenas dois bytes mudaram, dentro das duas instruções ADDI identificadas; o script verificou os deslocamentos de +16/+32 e um modelo com 144 pontos em plantas, máquinas e componentes distintos. Isso **não é emulação completa nem teste no equipamento**.

O arquivo não é um OTA instalável: seus checksums não foram atualizados e a integridade de boot/aceitação OTA permanece pendente. Não enviar esse espécime ao módulo. Nenhum acesso ao equipamento foi realizado. Relatório detalhado ao lado do arquivo, com extensão `.json`.

O rastreamento estático adicional não comprovou uma API alternativa que evite a rotina defeituosa; chamadas indiretas ainda precisam ser rastreadas. Não concluir que todas as APIs foram verificadas.

- Obter código-fonte/projeto do firmware e corrigir as duas buscas e a confirmação de referências ausentes.
- Compilar e validar um firmware corrigido; atualização física somente após autorização específica.
- Recriar a rota no firmware corrigido e conferir no visor **Modo Rota → A Realizar**, além da leitura API e da persistência após reinício.
- Até essa homologação, a confirmação da API no SLI não demonstra que a lista está navegável no visor.
