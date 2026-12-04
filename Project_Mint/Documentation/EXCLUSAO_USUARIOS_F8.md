# Limpeza completa de usuários no F8

Atualizado em 15/10/2026 após validação no módulo.

A ação F8 > Limpeza do módulo > Limpar usuários envia o comando JSON-RPC ClearUsers por Wi-Fi. A exclusão individual deleteuser.api não é mais usada nesta ação: durante os testes ela zerava a lista, mas cadastros reapareciam após desligar e ligar o equipamento.

## Protocolo validado

POST /rpc.api HTTP/1.0, Content-Type application/json, Content-Length em bytes UTF-8 e Connection: close. O envio é feito diretamente por socket, como no teste que recebeu resposta completa do módulo.

~~~json
{"jsonrpc":"2.0.0","method":"command","params":["ClearUsers"],"id":9000}
~~~

A resposta precisa conter result.ClearUsers = Done. O sistema envia esse comando uma única vez, inclusive se users.api já mostrar zero usuários, pois a lista vazia isoladamente não comprova a limpeza da memória permanente. Não há fallback para exclusões individuais, envio em lote de identificadores, limpeza de planta ou de rotas.

Após Done, consulta users.api até obter UserQtd=0 e Users=[] em duas leituras consecutivas. A confirmação tem limite de 60 segundos e 30 consultas. Falha, timeout ou resposta inválida interrompem o processo sem reenviar a limpeza. Mesmo após timeout, o comando pode ter sido executado; o estado deve ser conferido antes de nova tentativa.

## Interface e transporte

O processamento continua em segundo plano, mostra progresso e desabilita o F8 durante a operação. O IP é capturado no início, para que a limpeza e sua verificação usem o mesmo módulo. A confirmação da operação pelo usuário continua existente.

O formato serial de ClearUsers não foi definido nem validado. Com USB selecionado, a ação informa que é necessário selecionar Wi-Fi. Não altera o transporte automaticamente e não promete uma limpeza permanente pela exclusão individual USB.

## Evidência no equipamento

ClearUsers respondeu Done. A lista ficou vazia em duas consultas antes e em duas consultas depois do reinício físico realizado pelo usuário. Depois foram enviados, uma vez cada, user.api para Hiago Henrique (6000000001) e Lucas (6000000002), ambos com password vazio. Cada envio respondeu Done; a lista final apresentou exatamente dois usuários, sem substituição nem duplicatas. A persistência desses dois cadastros após um novo reinício ainda não foi testada.

Essa evidência corresponde ao firmware atualizado informado pelo usuário. O arquivo exato dessa versão não foi fornecido; o diagnóstico do OTA V1_32 anterior não deve ser tratado como diagnóstico definitivo do firmware instalado.

## Validação do software

- Dez testes de limpeza: ClearUsers obrigatório, confirmação em duas consultas, lista atrasada, retorno Fail, timeout, JSON inválido e ausência de reenvio.
- Doze testes de envio: confirmação sequencial, substituição de cadastro anterior, idempotência, duplicatas e exibição do código de falha.
- Seis testes do transporte: servidor HTTP local com resposta fragmentada, falhas HTTP/JSON, bloqueio USB e rejeição de comandos fora da limpeza.
- Projeto compilado sem erros, com avisos preexistentes.
- Executável atualizado consultou o módulo real e confirmou os dois cadastros sem enviar inclusões ou exclusões.

Executável: build_tmp/users_final_fix/bin/Licorne.exe. Os testes dessa implementação não repetiram a limpeza real, preservando os dois usuários recém-cadastrados.
