# Correção de comunicação do SLI — 08/12/2026

## Implementado no software

- **Fallback de escrita:** HTTP 404/405 ou resposta explícita `NotSupported` sem código de erro podem permitir o fallback legado Wi-Fi. `Fail`, `Error`, código -2, erro JSON-RPC, timeout, transporte, resposta malformada e HTTP 5xx não autorizam outra escrita. Não há RPC sobre USB nem mudança silenciosa de transporte.
- **Correlação RPC:** respostas que informem `id` precisam corresponder ao identificador enviado. ID divergente ou nulo é recusado, sem repetição. A omissão de ID permanece compatível com respostas legadas.
- **Planta:** listas com UUID inválido/duplicado são recusadas. Todos os pontos esperados precisam estar presentes. A planta é conferida também depois da montagem da rota; erro nessa fase informa que a rota já pode ter sido alterada.
- **Rota:** a confirmação usa o UUID ou o caminho completo único retornado na leitura da planta para aquele UUID. Não aceita apenas nome de ponto ou sufixo de caminho. Dois pontos com o mesmo caminho só podem ser distinguidos quando a resposta informa seus UUIDs.
- **Conclusão:** retorno inclui `routeVerification=api-uuid-or-full-path` e `screenVerified=false`. Mensagem e progresso distinguem confirmação por API de navegação no visor do firmware.
- **Limpezas:** mantidas as conferências de listas vazias implementadas na auditoria anterior. Não foi acrescentada limpeza da planta, de usuários ou de registros ao envio.
- **Operação:** prévia manual segue opcional, com preparação automática antes da confirmação e barra baseada em etapas reais.

## Validação física somente leitura

Diretório: `output/communication-validation/20261208-131637/`.

- USB COM6/115200: seis consultas responderam; 8 pontos no catálogo e 2 na rota. Histórico SQL do cadastro associado contém pontos 5 e 6 do planejamento TESTE.
- Os dois caminhos reais da rota passaram na nova verificação contra os UUIDs do catálogo e os pontos do histórico de envio. Não foi transmitida nova carga.
- Série não é informada pelo firmware no retorno USB. `associatedSerial=2606284` identifica o cadastro consultado no SQL, não uma nova leitura física da série.
- Wi-Fi no IP salvo `192.168.25.71` expirou; essa conectividade não foi declarada corrigida e nenhuma configuração de rede foi alterada.

Reprodução da comparação com leituras já salvas:

```powershell
dotnet run --project tests/ModuleSqlTests -- --inventory-readonly --planning=1 --serial=2606284 --verify-readback-dir=output/communication-validation/20261208-131637
```

## Limite do ajuste

O defeito de montagem das referências de componente/máquina da rota no firmware 1.34, documentado em `DIAGNOSTICO_ROTA_FIRMWARE_V134.md`, **não é corrigido por estas mudanças no SLI**. A API pode listar uma rota que o visor não consegue navegar. O OTA original e o firmware do equipamento não foram modificados nem atualizados.

## Testes

- Testes novos: recusas Fail/Error sem segundo comando RPC; ID de resposta RPC divergente/nulo sem repetição; nomes iguais em caminhos diferentes; nome isolado; caminho ambíguo; UUID explícito com caminho ambíguo; confirmação da API sem afirmar validação do visor.
- A suíte `web/tests/module_communication_suite.ps1 -SqlIsolated` cobre transportes simulados, permissões/licença, UI e SQL em schemas temporários, sem escrita no equipamento.
