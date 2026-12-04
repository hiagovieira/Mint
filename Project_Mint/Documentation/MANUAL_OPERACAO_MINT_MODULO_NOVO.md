# Manual de Operacao

## Sistema

MINT com comunicacao do modulo novo por rede IP/HTTP.

Data de referencia deste manual: 21/08/2026.

Este manual foi elaborado com base no comportamento atual do sistema no projeto `Project_Mint`, especialmente nos arquivos `NewModuleNetwork.cs`, `Configurations.cs`, `TransfertData.cs`, `DataRead.cs`, `ChoixActionModule.cs`, `Bootloader.cs` e nos documentos tecnicos internos do modulo novo.

## Objetivo

Orientar a operacao diaria do MINT para:

- configurar a comunicacao com o modulo novo;
- transferir usuarios, dados base e rota;
- ler os registros de lubrificacao do modulo;
- limpar dados do modulo;
- apagar tags pelo modulo;
- atualizar o firmware do modulo;
- diagnosticar falhas operacionais mais comuns.

## Perfil de uso

Este manual atende principalmente:

- operador do sistema MINT;
- tecnico de campo;
- suporte interno;
- manutencao de aplicacao.

## Visao geral de comunicacao

O modulo novo se comunica com o MINT por HTTP, normalmente na porta `80`.

Parametros atuais:

- IP padrao do modulo: `192.168.25.33`
- arquivo local do IP salvo pelo sistema: `%APPDATA%\Project_Mint\new-module-ip.txt`
- teste basico de comunicacao: `GET /getdatas.api`
- endpoint JSON-RPC: `POST /rpc.api`
- endpoint de atualizacao OTA: `POST /ota.api`

O sistema trabalha de forma conservadora:

- envia um cadastro por requisicao;
- valida a resposta antes de continuar;
- aplica pequenas pausas entre chamadas;
- registra log da ultima comunicacao de transferencia.

## Pre-requisitos operacionais

Antes de operar, confirme:

1. O computador e o modulo estao na mesma rede.
2. O modulo esta energizado e acessivel por IP.
3. O cadastro no MINT esta revisado:
   - usuarios/lubrificadores;
   - lubrificantes;
   - maquinas;
   - componentes;
   - pontos de lubrificacao;
   - planejamento/rota.
4. O operador tem permissao para executar transferencia, leitura e atualizacao.
5. O firmware do modulo suporta as rotas e comandos exigidos pelo sistema.

## Acesso ao sistema

Fluxo basico de entrada:

1. Iniciar o executavel do MINT.
2. Na tela de login, informar usuario e senha.
3. Selecionar o idioma, se necessario.
4. Confirmar o acesso.

Observacao:

- o sistema inicia pela tela `Login`;
- ha suporte a execucao com argumento de debug, mas isso nao faz parte da operacao normal.

## Fluxo operacional recomendado

Ordem sugerida para operacao de rotina:

1. Configurar e testar o IP do modulo.
2. Revisar os cadastros e o planejamento.
3. Transferir dados e rota ao modulo.
4. Executar a lubrificacao em campo.
5. Ler o modulo e descarregar os registros.
6. Validar classificacoes e gerar relatorios.
7. Limpar dados do modulo somente quando necessario.

## 1. Configuracao do IP do modulo

### Objetivo

Definir o IP que o MINT vai usar para acessar o modulo novo.

### Caminho operacional

`F2 - Config.` > configuracao do modulo/planta.

### Procedimento

1. Abrir a tela de configuracao.
2. Localizar o campo do IP do modulo novo.
3. Digitar o endereco IP do equipamento.
4. Sair do campo para aplicar a validacao.
5. Usar a opcao de detectar/testar conexao.
6. Confirmar que o modulo responde.

### Comportamento esperado

- o sistema valida se o IP tem formato correto;
- o IP aprovado e salvo em `%APPDATA%\Project_Mint\new-module-ip.txt`;
- o teste de conexao verifica se `GET /getdatas.api` responde com sucesso.

### Quando considerar sucesso

Considere a configuracao concluida quando:

- o IP for aceito sem erro de validacao;
- o modulo responder ao teste de conexao.

## 2. Preparacao dos cadastros

Antes da transferencia, revisar:

- planta;
- lubrificantes;
- maquinas;
- componentes;
- pontos de lubrificacao;
- usuarios/lubrificadores;
- planejamento do dia ou periodo.

### Regras importantes do sistema

- nomes de planta, lubrificante, maquina, componente, ponto e usuario sao tratados e limitados pelo sistema;
- IDs enviados ao modulo podem usar RFID valido ou UUID gerado pelo proprio MINT;
- a consistencia entre cadastro local e dado lido de volta depende desses identificadores.

### Atencao especial com usuarios

Para usuarios/lubrificadores:

- se houver RFID valido no cadastro, o sistema tenta usar esse valor como identificador principal;
- se nao houver RFID valido, o MINT gera um identificador automatico.

Isso impacta diretamente a identificacao do operador na leitura posterior do modulo.

## 3. Transferencia de dados e rota para o modulo

### Objetivo

Carregar no modulo:

- usuarios;
- dados base necessarios aos pontos selecionados;
- rota de lubrificacao.

### Caminho operacional

Tela de transferencia de dados/rota do modulo.

### Procedimento recomendado

1. Abrir a tela de transferencia.
2. Selecionar o planejamento desejado.
3. Selecionar os pontos que devem ser enviados.
4. Conferir o lubrificador vinculado, totais e observacoes, se aplicavel.
5. Acionar `Transferir a rota`.
6. Aguardar a conclusao sem interromper o processo.

### Sequencia executada pelo sistema

Na transferencia para o modulo novo, o MINT executa esta ordem logica:

1. verifica a conexao;
2. envia usuarios;
3. envia dados base selecionados;
4. limpa a rota anterior do modulo;
5. envia a nova rota ponto a ponto;
6. grava a data/status de transferencia.

### Ordem tecnica dos cadastros base

Os dados base seguem esta ordem:

1. `Plant`
2. `Lubrificant`
3. `Machine`
4. `Component`
5. `LubrificationPoint`
6. `Route`

Essa ordem nao deve ser quebrada na operacao, porque os registros dependem uns dos outros.

### Limites e cuidados operacionais

- rota com limite atual de `256` pontos;
- pausa aproximada de `400 ms` entre requisicoes normais;
- a cada `100` pontos de rota, o sistema faz pausa maior e novo teste de conexao;
- nao interromper a rede durante a transferencia;
- evitar executar outras acoes no modulo ao mesmo tempo.

### Confirmacao de sucesso

A transferencia deve ser considerada bem-sucedida quando:

- o processo termina sem mensagem de erro;
- a rota aparece no modulo no modo de execucao;
- o log nao registra falha na ultima etapa.

## 4. Uso em campo

Depois da transferencia:

1. Levar o modulo para a operacao.
2. Executar a rota de lubrificacao conforme o planejamento carregado.
3. Garantir que o operador utilize o identificador/tag correto.
4. Ao finalizar, retornar com o modulo para leitura no MINT.

## 5. Leitura do modulo e descarga dos registros

### Objetivo

Trazer do modulo os registros executados para validacao e relatorio.

### Caminho operacional

`F8 - Modulo` > `Descarregamento dos dados para o computador`.

### Procedimento

1. Abrir a tela de descarregamento.
2. Clicar em `Ler modulo novo`.
3. Aguardar a leitura completa.
4. Revisar as abas e grids de resultado.
5. Validar/gravar os dados conforme o fluxo interno da operacao.

### O que o sistema faz

Durante a leitura, o sistema:

1. tenta ler o numero de serie do modulo;
2. tenta descarregar todos os registros por `GET /getdatas.api?registers`;
3. se necessario, usa fallback por JSON-RPC;
4. converte cada registro para as grades do relatorio;
5. separa os resultados por classificacao.

### Campos importantes esperados do modulo

Para melhor compatibilidade, os registros devem conter:

- `Tag`
- `Quantidade`
- `Usuario`
- `Pressao Maxima`
- `Tempo`

O sistema tambem aceita aliases para duracao, mas o campo recomendado para o firmware e `Tempo`.

### Resultado esperado na tela

O operador deve revisar principalmente:

- realizados;
- nao realizados;
- anomalias;
- tags desconhecidas/programadas;
- usuarios/lubrificadores;
- observacoes.

## 6. Regra de classificacao dos registros

Quando um registro e lido:

1. o sistema localiza o ponto pelo `Tag`;
2. compara a quantidade aplicada com o cadastro do ponto;
3. calcula minimo e maximo aceitos com base na tolerancia;
4. classifica como realizado ou anomalia.

### Regras atuais

- se a quantidade estiver abaixo do minimo: `PEU GRAISSE`;
- se a quantidade estiver acima do maximo: `TROP GRAISSE`;
- se estiver dentro da faixa: realizado.

### Impacto operacional

Se o cadastro de quantidade nominal ou tolerancia estiver incorreto no MINT, a classificacao final tambem ficara incorreta, mesmo que o modulo tenha enviado os registros corretamente.

## 7. Limpeza de dados do modulo

### Objetivo

Apagar estruturas de operacao do modulo quando necessario.

### Caminho operacional

Tela principal do modulo, menu `Limpeza do modulo`.

### Opcoes disponiveis

- `Limpar modo planta`
- `Limpar modo rota`
- `Limpar usuarios`

### Quando usar

Use limpeza apenas quando houver necessidade real, por exemplo:

- antes de recarregar uma base diferente;
- quando a rota anterior precisa ser descartada;
- quando o cadastro de usuarios no modulo esta inconsistente.

### Cuidados

- nao limpar durante transferencia em andamento;
- nao limpar antes da descarga, se ainda houver registros que precisam ser lidos;
- confirmar com a operacao antes de apagar dados do equipamento.

### Observacao importante

Para limpeza de planta, o firmware precisa suportar `clearplant.api`. Se esse recurso nao estiver ativo, o sistema pode orientar atualizacao de firmware.

## 8. Apagamento de tags pelo modulo

### Objetivo

Apagar uma tag usando o proprio modulo.

### Caminho operacional

Tela principal de acoes do modulo > opcao de apagar tag.

### Procedimento

1. Abrir a tela/acao de apagamento.
2. Aproximar ou preparar a tag conforme o processo fisico utilizado.
3. Executar o comando de apagar.
4. Aguardar retorno do sistema.

### Comportamento esperado

O sistema considera aceitavel a resposta quando o modulo retorna indicacao equivalente a:

- `EraseTag = Started`
- `EraseTag = Done`

## 9. Atualizacao de firmware do modulo

### Objetivo

Atualizar o firmware do modulo por OTA.

### Pre-requisitos

- modulo acessivel por IP;
- arquivo de firmware no formato `.bin.ota`;
- ambiente estavel de rede e energia;
- confirmacao de que a atualizacao e realmente necessaria.

### Caminho operacional

Tela de bootloader/atualizacao do modulo.

### Procedimento

1. Confirmar que o modulo responde.
2. Abrir a tela de atualizacao.
3. Selecionar o arquivo `.bin.ota`.
4. Iniciar o upload.
5. Aguardar o termino sem interromper energia ou rede.
6. Reiniciar o modulo, se o fluxo solicitar.
7. Testar novamente a conexao apos a atualizacao.

### Cuidados criticos

- nao usar arquivo com extensao diferente de `.bin.ota`;
- nao desligar o modulo durante o envio;
- nao fechar o sistema durante a atualizacao;
- executar a atualizacao somente em ambiente controlado.

## 10. Checklist rapido de operacao

### Antes da transferencia

- IP configurado e testado
- modulo respondendo
- usuarios revisados
- planejamento selecionado
- pontos corretos marcados
- rede estavel

### Antes da leitura

- rota executada em campo
- modulo retornou da operacao
- sem limpeza anterior dos registros
- computador na mesma rede do modulo

### Antes da atualizacao

- firmware correto separado
- modulo respondendo
- janela de parada autorizada
- energia e rede estaveis

## 11. Diagnostico rapido de falhas

### Modulo nao conecta

Verificar:

- IP configurado no MINT;
- cabo/rede/Wi-Fi do ambiente;
- resposta de `GET /getdatas.api`;
- se o modulo esta energizado;
- se outro equipamento esta usando o mesmo IP.

### Transferencia para no meio

Verificar:

- estabilidade da rede;
- se o modulo reiniciou;
- se ha excesso de pontos na rota;
- se a resposta do modulo confirmou `Done`;
- o arquivo de log `new-module-last-request.log`.

### Rota nao aparece no modulo

Verificar:

- se a transferencia concluiu sem erro;
- se `ClearRoutes` foi confirmado;
- se cada `route.api?uuid=...` foi aceito;
- se os pontos selecionados eram os corretos.

### Usuario nao aparece ou nao casa na leitura

Verificar:

- RFID do lubrificador no cadastro;
- se o usuario foi enviado antes da rota;
- se o identificador usado pelo modulo bate com o usado no MINT.

### Leitura nao traz registros

Verificar:

- se a operacao em campo foi realmente executada;
- se o firmware suporta `GET /getdatas.api?registers`;
- se o fallback JSON-RPC esta disponivel;
- se os registros ainda nao foram apagados.

### Muitas tags desconhecidas

Verificar:

- se o `Tag` recebido pelo modulo corresponde ao RFID/UUID esperado;
- se os pontos transferidos pertencem ao mesmo cadastro local;
- se houve alteracao manual de identificadores.

### Limpeza falha

Verificar:

- suporte do firmware ao comando solicitado;
- tempo de resposta do modulo;
- se o modulo reinicia durante o processo.

## 12. Arquivos uteis para suporte

### Log da ultima transferencia

Arquivo:

`{pasta_do_executavel}\new-module-last-request.log`

Esse log registra linhas como:

- `SEND`
- `RECV`
- `ERR`

Use esse arquivo como primeira referencia para descobrir:

- qual requisicao foi enviada por ultimo;
- qual resposta o modulo devolveu;
- em que etapa a falha ocorreu.

### Arquivo local do IP

Arquivo:

`%APPDATA%\Project_Mint\new-module-ip.txt`

Use esse arquivo para confirmar qual IP foi salvo no computador.

## 13. Boas praticas operacionais

- sempre testar conexao antes de transferir;
- preferir enviar somente os dados necessarios aos pontos selecionados;
- evitar operacoes simultaneas no modulo durante transferencia ou leitura;
- nao limpar o modulo antes de confirmar que os dados ja foram descarregados;
- manter consistencia dos cadastros, especialmente usuarios, quantidades e tolerancias;
- registrar qualquer comportamento anormal do modulo junto com o log da ultima transferencia.

## 14. Limites conhecidos da versao atual

- o caminho principal de comunicacao do modulo novo e IP/HTTP; a antiga comunicacao HID/WinUSB nao faz parte do fluxo atual;
- o endpoint de rota precisa confirmar sucesso para cada ponto;
- a limpeza de planta depende de suporte do firmware;
- a leitura completa por `registers` depende do firmware disponibilizar essa rota;
- a classificacao final depende da qualidade do cadastro local no MINT.

## 15. Encerramento da operacao

Ao final do ciclo:

1. Confirmar que a descarga foi concluida.
2. Validar anomalias e tags desconhecidas.
3. Gerar ou salvar os relatorios necessarios.
4. Limpar o modulo somente se isso fizer parte do procedimento do cliente.
5. Registrar incidentes para suporte, quando houver.

## Referencias internas

Documentos usados como base:

- `ESTADO_ATUAL_MODULO_NOVO_2026-07-27.md`
- `DOCUMENTACAO_COMUNICACAO_MODULO_NOVO.md`

Codigo-fonte consultado:

- `NewModuleNetwork.cs`
- `Configurations.cs`
- `TransfertData.cs`
- `DataRead.cs`
- `ChoixActionModule.cs`
- `Bootloader.cs`
- `FenPrincipal.cs`
