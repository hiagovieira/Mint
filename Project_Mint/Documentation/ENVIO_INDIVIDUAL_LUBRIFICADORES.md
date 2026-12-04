# Envio individual de lubrificadores

O carregamento da rota consulta users.api e envia somente os lubrificadores ativos que ainda não estão no módulo.

Para cada novo lubrificador, envia uma única user.api, exige User=Done e consulta users.api até confirmar a presença do identificador. Todos os identificadores presentes inicialmente ou já confirmados também devem permanecer na lista. Somente então o próximo usuário é enviado. Cada confirmação tem limite de 60 segundos e 30 consultas, sem reenvio automático.

A tela mostra o usuário atual e a quantidade confirmada. Uma falha informa nome, identificador e quantidade confirmada, interrompendo os próximos envios e a transferência da rota. Ao final, uma nova consulta verifica todos os identificadores, inclusive quando nenhum envio era necessário.

Validação: dez testes simulados passaram, incluindo confirmação atrasada, primeiro usuário não confirmado, substituição de um usuário anterior, usuários já cadastrados, identificador duplicado, resposta Fail e perda de usuário na consulta final. O projeto compilou sem erros. Não foram feitas novas inclusões no dispositivo durante esta alteração.

Executável: build_tmp/user_send_sequential/bin/Licorne.exe.

## Correção validada em 15/10/2026

Após a limpeza completa por ClearUsers e reinício do módulo, os envios individuais por user.api com nome escapado, RFID original de 10 caracteres e password vazio retornaram Done. A lista apresentou exatamente Hiago Henrique (6000000001) e Lucas (6000000002). Não é necessário converter esses IDs para hexadecimal ou UUID de 36 caracteres.

O software preserva o envio sequencial e não faz limpeza automática ao transferir uma rota. Identificadores já presentes não são reenviados. Listas com identificadores vazios ou duplicados interrompem a carga e orientam a limpeza completa por Wi-Fi. Em respostas Fail, a mensagem inclui o resultado e o código fornecidos pelo módulo.

Build atualizado: build_tmp/users_final_fix/bin/Licorne.exe. Doze testes de envio passaram; a integração real confirmou os dois usuários existentes com duas consultas e nenhuma gravação.
