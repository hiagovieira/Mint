# Conexão USB serial no F8

O F8 permite selecionar Wi-Fi ou USB para carregar dados no módulo e descarregar registros no computador. Na opção USB, selecione a porta do dispositivo (COM4 neste computador), configure o baud rate e clique em Testar conexão.

## Protocolo

O transporte envia a mesma string de caminho e parâmetros usada nas APIs HTTP, sem URL base, sem cabeçalhos HTTP e sem barra inicial, em UTF-8, seguida de CRLF (\r\n). Exemplo: getdatas.api?route\r\n. Os parâmetros continuam usando o escape de URL do fluxo Wi-Fi.

As respostas são os mesmos objetos JSON das APIs. A leitura suporta fragmentação, objetos/arrays aninhados e caracteres escapados, e termina quando o JSON está completo, sem exigir uma quebra de linha na resposta. Há limite de 16 MB e timeout total. Cada requisição abre e fecha a porta; DTR/RTS permanecem desativados. As requisições são serializadas para não misturar respostas.

A velocidade inicial é 115200, 8 bits, sem paridade, 1 stop bit, sem controle de fluxo. 115200 foi validado com consultas no dispositivo COM4 em 14/10/2026. A seleção fica em memória durante a sessão. O modo inicial continua sendo Wi-Fi; com várias portas disponíveis, a porta deve ser escolhida pelo operador.

## Escopo e limitações

As APIs GET de carga (planta, lubrificante, máquina, componente, ponto, usuário e rota), consulta de pontos/rotas, limpeza de rotas necessária à carga e descarga por getdatas.api?registers utilizam o transporte selecionado.

O formato serial para POST rpc.api não foi especificado. Essas chamadas exigem Wi-Fi e não são enviadas automaticamente pela rede quando USB está selecionado. A leitura do número de série ainda mantém o fallback preexistente 2606282 quando NS_IOT não pode ser consultado; falta definir um comando serial de identificação. Sincronização e atualização de firmware permanecem fora do escopo USB.

## Validação

- Compilação do projeto concluída sem erros; existem avisos anteriores do projeto.
- Consultas reais na COM4: getdatas.api?route, getdatas.api e getdatas.api?registers, seguidas de nova consulta de rotas.
- O módulo respondeu com Route, LubrificationPoint e RegisterQtd/Registers; havia zero registros no dispositivo durante a verificação.
- Layout verificado em larguras de 1306, 900 e 600 pixels.
- Não foram executadas operações de escrita, exclusão ou atualização de firmware no dispositivo. A carga completa e a descarga com registros reais ainda precisam de teste operacional.

Build de verificação: build_tmp/usb/bin/Licorne.exe.

## Limpeza de usuários

Atualização de 15/10/2026: a limpeza completa usa JSON-RPC ClearUsers por Wi-Fi. A exclusão individual deleteuser.api apresentou lista vazia sem exclusão persistente nos testes; por isso deixou de ser usada na ação Limpar usuários. Se USB estiver selecionado, o sistema solicita selecionar Wi-Fi, pois o formato serial de ClearUsers não foi especificado.

O comando ClearUsers foi validado com lista vazia também após desligar e ligar o módulo. Consulte EXCLUSAO_USUARIOS_F8.md para o protocolo e a verificação atualizados. As validações anteriores descritas acima correspondem às etapas iniciais da implementação.
