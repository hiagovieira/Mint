# Registros fictícios para validar descarga e relatório

## Estado em 09/12/2026

**BLOQUEADO: usuário relatou tela totalmente branca após o reinício da V.1.39.**
O arquivo foi colocado em quarentena com extensão `.ota.DO_NOT_INSTALL`;
o gerador CLI foi bloqueado. A V.1.39 não é considerada utilizável.
Prioridade: recuperação da V.1.38. Cópia de recuperação e hash conferido em
`output/firmware-audit/recovery-v138/`. Não usar o contêiner OTA como imagem
bruta em endereço de flash presumido, nem executar mass erase. Procedimento
de recuperação da placa e mapa de partições ainda precisam ser confirmados.

**OTA enviada uma vez e aceita (HTTP 200, “Update complete”); um reinício foi
aceito (“Rebooting! WAIT”). Boot e versão posterior ainda não confirmados.**
Após o reinício, o IP não respondeu e a porta COM6 deixou de estar presente.
Nenhum comando de criação de registros TESTE ou limpeza foi enviado.
A versão anterior confirmada era V.1.38; não afirmar V.1.39 em execução sem
nova leitura física. Backup completo anterior e resumo da tentativa na pasta
indicada por `tmp/current-v139-install-directory.txt`; também ver
`output/firmware-audit/report-test-v139/hardware-validation.json`.

Candidato experimental:
`output/firmware-audit/report-test-v139/08388001_FW_V1_39_REGISTROS_TESTE_EXPERIMENTAL.ota`

SHA-256:
`fd4ace129dfd5e4f480205526102c1239f6f8a80bc6522439a43e5a94a5d4aca`

Fonte exata preservada: OTA original V.1.34 de SHA-256
`32f528f7f7675da5475c06405a4cc743c0ad2dd0466bdfb23bd6d86a52315333`.
Mantidas correções de rota e telemetria de ponto/usuário da V.1.38.

## Casos preparados

| Ponto | Quantidade fictícia | Duração fictícia | Resultado esperado no cadastro usado no teste |
|---|---:|---:|---|
| MACACO MEC/JACK DS EN, UUID final 005 | 60 g | 20 s | Concluído |
| MACACO MEC/JACK WS EN, UUID final 006 | 20 g | 10 s | Ocorrência: quantidade abaixo da referência |

Referência do catálogo de teste: 60 g, tolerância absoluta de 35 g.
O resultado no equipamento/SLI depende do cadastro realmente carregado.
Pressão máxima fictícia 30 bar; média fictícia 25 bar.
Data fixa e fictícia: 09/12/2026 12:00 UTC e 12:01 UTC, não horário de execução.
Lubrificante: UUID `40000000-0000-4000-8000-000000000003`.

Usuário sintético exclusivo:
`60000000-0000-4000-8000-FFFFFFFFFFFE`; Flags `2147483649` após a rotina nativa.
Não usa nome/tag de um lubrificador real.

## Firmware — comportamento limitado

- Novo comando explícito `TestReportRecords`, registrado junto à lista RPC
  `insert`. A variável original `RegisterQtd` continua intacta.
- Exige operação insert e valor string exatamente
  `CRIAR_2_REGISTROS_TESTE`; não executa ao iniciar o equipamento.
- Exige contador e posição de escrita zerados. Não limpa registros existentes
  nem dá a volta no buffer circular para sobrescrevê-los.
- Confere banco nativo, existência dos dois pontos e lubrificante, ausência
  de ponto armado e sensor exatamente zerado antes de gravar cada registro.
- Usa a rotina nativa `A0021CC8`, que grava registros básicos em `Register.data`.
  Não usa `A0021A70`, que também altera o estado de `Route.data`.
- Confere contador e posição depois de cada gravação. Interrompe no primeiro
  erro e nunca repete automaticamente nem limpa após falha.
- Falha na segunda escrita pode deixar somente um registro. Falha de I/O
  físico pode ter resultado indeterminado; verificar a memória, não repetir
  cegamente. O código não afirma recuperação transacional do firmware legado.
- Não aciona sensor, válvula, bomba, tag ou qualquer injeção real de graxa.

## SLI — isolamento de produção

- Identidade sintética reconhecida como **TESTE — sem lubrificação real**.
  Continua bloqueada se algum leitor antigo omitir Flags; o bit alto sozinho
  não transforma um lubrificador real em sintético.
- Prévia usa o mesmo resolvedor de UUID, quantidade, tolerância e duração da
  descarga normal. Expõe relatório HTML identificado como TESTE e imprimível.
- Botão **Baixar relatório TESTE** só aparece para uma prévia contendo testes.
  O download usa a prévia já recebida, sem nova comunicação com o módulo.
- Lotes de teste, inclusive mistos, são recusados no commit SQL e na ingestão
  do acompanhamento da rota. Não atualizam última lubrificação, indicadores,
  lubrificador real ou conclusão de pontos.
- Este relatório de prévia não é um relatório histórico de produção. Não
  valida sozinho o fluxo normal completo de gravação de HISTORY.

## Evidências offline

Pasta `output/firmware-audit/report-test-v139/`:

- `emulation-validation.json`: 20 cenários RV32, com callback de despacho RPC
  nativo, rotina de append nativa e wrapper de registro; inclui duplicação,
  buffer ocupado, operação inválida, catálogo ausente, aplicação ativa e falha
  parcial de escrita.
- `Register.data.EMULATED-ONLY.bin`: 256 bytes gerados pelo código emulado;
  **não é arquivo para enviar ao equipamento**. Checksums nativos conferidos.
- `registers-TESTE-emulated.json`: equivalente JSON dos dados emulados.
- `http-telemetry-regression.json`: 504 cenários do header HTTP, 17 cenários
  de identidade do ponto e três consultas de regressão.
- `relatorio-TESTE-emulado.html`: amostra produzida pelo resolvedor do SLI
  a partir dos registros emulados. Não foi baixada do equipamento.
- `report-preview-TESTE-emulated.json`: dois casos, tipos 0 e 1.

Também executados: build web sem avisos/erros; 232 testes de comunicação com
transportes falsos; suíte RouteDurations com bloqueio de execução sintética;
54 testes SQL em schema temporário isolado; teste DOM de download TESTE e
recusa de commit. Nenhum cadastro/histórico dbo foi alterado por esses testes.

## O que ainda NÃO foi validado

Boot, margem de pilha das tarefas, flash e sistema de arquivos físicos,
inserção RPC completa pela rede/USB, leitura física não vazia e estabilidade
do equipamento após esse novo comando. Emulação modela libc, UUID, log e I/O
de arquivos; não é emulação integral do firmware/RTOS.

Instalação/reinício e criação dos dois registros dependem de aprovação
específica posterior. Antes: aplicação física parada, backup de planta,
rota, usuários, lubrificantes e registros; série/IP confirmados, contador
zerado e pontos corretos; aplicar SLI atualizado antes de criar testes.
Depois: uma única chamada explícita, conferir dois registros e preservação
dos demais cadastros, ler pela descarga normal, baixar relatório TESTE.
Não executar limpeza ou reenvio de carga como parte desse procedimento.
