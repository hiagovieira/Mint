# Auditoria das APIs de limpeza — firmware 1.34

Data: 08/12/2026. Escopo: comunicação com o módulo, firmware disponível e chamadas do SLI web. **Nenhuma limpeza ou escrita física foi executada nesta auditoria.**

Imagem analisada: `Downloads/08388001_FW_v_1_34.ota`, SHA-256 `32f528f7f7675da5475c06405a4cc743c0ad2dd0466bdfb23bd6d86a52315333`. O usuário confirmou versão 1.34 no equipamento; não foi extraída a flash para comparar hash com a imagem.

## Inventário

| Operação | Interface do firmware / transporte usado pelo SLI | Efeito | Situação no SLI |
|---|---|---|---|
| Limpar rota | `clearroute.api`, GET HTTP ou comando serial USB; alternativa `POST rpc.api`, método `command`, `ClearRoutes`, por Wi-Fi | Remove rota, não a planta | Confirmação explícita ou dentro da carga confirmada; agora confere `Route=[]` depois de Done |
| Limpar planta | `clearplant.api`, GET HTTP ou serial USB; comando `ClearPlant` também aparece no registro de comandos do firmware | Limpa Plant, Machine, Component, Lubrificant, Point e chama limpeza da rota | Ação separada; agora confere pontos, lubrificantes e rota vazios; orienta reinício antes da próxima carga |
| Limpar usuários | `POST rpc.api`, método `command`, `params:["ClearUsers"]`, Wi-Fi | Limpa cadastro de lubrificadores do equipamento | Exige Done e duas leituras vazias de `users.api`; não há endpoint serial equivalente no transporte implementado |
| Excluir um usuário | `deleteuser.api?uuid=...`, HTTP ou serial USB | Exclui um identificador | Não é usado para simular limpeza completa. Persistência pós-reinício não testada nesta auditoria |
| Apagar tag | `erasetag.api`, HTTP ou serial USB | Apaga a tag apresentada à antena, não a base do módulo | Exige leitura prévia da mesma tag. Started permanece `confirmed=false`; não é tratado como conclusão |
| Limpar registros de execução | Comando `ClearRegister` (singular) no registro de comandos da imagem, associado à rotina interna `fClearRegisters`; há também nome `ClearRegisters` no console de teste | Apaga registros de lubrificação do módulo | Não exposto nas ações web; a descarga atual não executa esse apagamento. Interface destrutiva não testada nesta auditoria |

Os nomes `ClearRegister`, `ClearRegisters` e `fClearRegisters` não são intercambiáveis: o primeiro aparece no registro de comandos da interface, o segundo no console e o terceiro identifica a função interna. Não foi inventado um endpoint `clearregisters.api` ou `clearusers.api`.

`clearpartition` e rotinas de erase da OTA/flash também existem no binário, mas são operações de console/manutenção, não APIs de limpeza operacional do SLI. Não foram chamadas nem liberadas pela interface web.

## Defeitos identificados por análise estática

### 1. Posições de gravação não reinicializadas

As funções zeram quantidades/índices e os vetores em memória, mas deixam fora da limpeza os campos de posição de gravação utilizados posteriormente nas inclusões:

| Área | Função de limpeza | Campos zerados | Posição não zerada |
|---|---|---|---|
| Rota | `fClearRoutes`, 0xA002208C | DB+0xF24 e DB+0xF28, em 0xA00220E8/0xA00220EC | DB+0xF2C; usada por `fInsertRoute` em 0xA002387A, 0xA00239A0 e 0xA0023B40 |
| Planta | `fClearPlant`, 0xA00220FC | DB+0xA18 e DB+0xA1C, em 0xA00221F8/0xA00221FC | DB+0xA20; usada por `fInsertPlant` em 0xA002364A/0xA0023652 |
| Usuários | `fClearUsers`, 0xA0020BF8 | DB+0 e DB+4; vetor começa em DB+0xC | DB+8, posição no arquivo de usuários |

A limpeza da planta apresenta o mesmo padrão em seus outros cadastros: ficam fora das regiões zeradas as posições DB+0x514 (lubrificantes), DB+0x5738 (máquinas), DB+0xA744 (componentes) e DB+0x14750 (pontos).

Consequência demonstrada pelo modelo: quantidade zero pode coexistir com posição antiga no limite; a próxima inclusão continua recusada ou grava a partir da posição antiga. Isso é compatível com Plant -2 após limpeza e recuperação após reconstrução/reinício. Não comprova que todo erro -2 tenha exatamente essa causa.

### 2. Retorno de truncamento de arquivo ignorado

A função auxiliar em **0xA002204C**, usada por planta/rota, chama a operação de arquivo em 0xA0022078 e segue para retorno zero sem conferir o resultado. `fClearUsers` e `fClearRegisters` têm padrão semelhante, em 0xA0020C4A–0xA0020C6E e 0xA0020CDE–0xA0020CF2.

Assim, o caminho pode informar sucesso de limpeza e esvaziar a RAM sem demonstrar que a operação no arquivo foi bem-sucedida. Duas consultas vazias ainda não provam persistência após desligar/ligar.

### 3. ClearPlant ignora o retorno final de ClearRoutes

Em **0xA0022226**, `fClearPlant` chama `fClearRoutes`. Em seguida retorna o valor anterior de s0, sem propagar o resultado da limpeza da rota. Portanto, Done de ClearPlant isoladamente não prova que a rota foi limpa.

### 4. Registros de execução

`fClearRegisters` zera a quantidade em DB+0x3C754. Os demais estados e a persistência precisam de homologação específica após reinício; não foram apagados registros reais para testar essa API. Não se deve aplicar automaticamente esse comando depois da importação SQL.

## Correções aplicadas no SLI nesta auditoria

- `ClearRoutes`: exige Done e depois `getdatas.api?route` com array vazio. Uma leitura não vazia, malformada ou com erro interrompe a carga antes de enviar novos pontos. Falha de conferência não aciona fallback RPC nem repete a limpeza.
- `ClearPlant`: exige Done e três verificações: `LubrificationPoint=[]`, `Lubrificant=[]` e `Route=[]`.
- Planta, rota e usuários passam a informar `verifiedEmpty=true` e `persistenceVerified=false`: separa conferência imediata de persistência pós-reinício.
- Usuários mantêm as duas leituras vazias. Tag mantém Started separado de Done.
- Confirmações, permissões, licença e proteção de concorrência preservadas. A associação manual USB permitida na carga continua não liberando apagamentos independentes sem identificação física exigida pela política atual.
- Nenhuma limpeza nova foi adicionada à carga: somente ClearRoutes já existente. ClearPlant, ClearUsers e EraseTag continuam ações separadas. Não há troca silenciosa de USB para Wi-Fi.

**Limite:** a conferência adicionada ao SLI detecta listas que não ficaram vazias, mas não corrige as posições de gravação nem o truncamento ignorado dentro do firmware. O defeito de hierarquia da rota descrito em `DIAGNOSTICO_ROTA_FIRMWARE_V134.md` é outra falha, independente.

## Evidências e reprodução

```powershell
python tools/auditar_limpeza_firmware_v134.py 'C:/Users/Theo/Downloads/08388001_FW_v_1_34.ota'
dotnet build web/Mint.Web.csproj -o web/build-validation --no-restore
dotnet run --project tests/ModuleOperations
dotnet run --project tests/ModuleLicensing
```

- Script: sete instruções de zeragem verificadas e quatro verificações do modelo de contadores/posições. Não é emulação completa do firmware.
- Relatório: `output/communication-validation/cleanup-v134-evidence.json`.
- Disassembly: `output/communication-validation/cleanup-v134-xrefs.txt`.
- Há evidência física histórica da limpeza de planta **explicitamente autorizada**, em `output/hardware-backups/clearplant-authorized-20261208-154754Z`: planta/rota ficaram vazias e dois usuários foram preservados. Ela não foi repetida nesta auditoria.
- As demais confirmações de limpeza desta auditoria usam transportes simulados. Não apresentar o conjunto como testes destrutivos de todas as APIs no equipamento.
