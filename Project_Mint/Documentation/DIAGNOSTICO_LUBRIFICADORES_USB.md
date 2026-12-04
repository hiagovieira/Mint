# Comparação de lubrificadores: USB e Wi-Fi

Atualizado em 14/10/2026 após os testes autorizados.

O banco possui Hiago Henrique (6000000001) e Lucas (6000000002), ambos ativos. O módulo foi consultado pela COM4 a 115200 e por Wi-Fi em 192.168.25.71.

As consultas iniciais de users.api retornaram somente Lucas, embora os envios de ambos por user.api tenham recebido User=Done. Na comparação, o mesmo resultado ocorreu tanto em Wi-Fi quanto em USB. O teste POST rpc.api não respondeu dentro do timeout.

Depois dos reenvios autorizados, users.api passou a retornar os dois identificadores e 13 registros, incluindo duplicatas. Não é possível concluir que apenas a codificação do espaço causou a mudança: há registros de envios anteriores na resposta posterior. A atribuição anterior de defeito ao firmware não estava suficientemente demonstrada.

Correção no MINT: consultar users.api antes de enviar, enviar somente os identificadores ausentes e aguardar até 60 segundos pela inclusão, com no máximo 30 consultas. Nenhum usuário é reenviado automaticamente durante essa espera. A rota continua bloqueada se faltar algum lubrificador, com mensagem para aguardar o processamento em vez de atribuir a causa ao firmware.

Validação: cinco testes simulados passaram; compilação sem erros; checagem no módulo real confirmou Hiago e Lucas sem executar qualquer novo envio de usuário. A limpeza das 13 entradas e recadastro de somente Hiago e Lucas permanece pendente de autorização; a autorização dos testes excluiu limpeza.

Build atualizado: build_tmp/usb_compare/bin/Licorne.exe.
