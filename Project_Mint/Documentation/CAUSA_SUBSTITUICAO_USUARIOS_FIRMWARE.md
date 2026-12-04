# Diagnóstico da substituição de lubricadores

Análise de 14/10/2026 do arquivo 08388001_FW_V_1_32 (1).ota fornecido pelo usuário.

## Conclusão

A rotina fInsertUser do firmware usa a quantidade de pontos de lubrificação como índice para incluir um usuário que ainda não existe. O contador correto de usuários é outro campo. Com zero pontos, cada inclusão seleciona a posição zero da tabela de usuários, substituindo a referência ao cadastro anterior. A rotina retorna sucesso mesmo assim.

O achado explica os testes em que Hiago e Lucas, enviados individualmente e com IDs diferentes, recebem Done, mas users.api apresenta apenas o último. A análise é do OTA fornecido; a identidade entre esse arquivo e o firmware atualmente instalado não foi verificada nesta etapa.

## Evidência no binário

Imagem RISC-V: início do payload no arquivo 0x1200; endereço base 0xA0000000. Os endereços abaixo são endereços da imagem, não offsets do arquivo.

- A função identificada pela string fInsertUser inicia em 0xA002CC14.
- A quantidade de usuários está em DB + 0x00000. A impressão de diagnóstico em 0xA002DDDE–0xA002DDE2 associa esse campo à string Users: %u (%08X).
- A quantidade de pontos de lubrificação está em DB + 0x12748. Em 0xA002DE42–0xA002DE54, esse campo é impresso com a string LubrificationPoints: %u (%08X).
- Depois de procurar o UUID na lista de usuários, o caminho de usuário novo em 0xA002CC9C–0xA002CCA0 carrega o índice de DB + 0x12748.
- A escrita da referência ao registro e do UUID em 0xA002CE34–0xA002CE5E utiliza esse índice e entradas de 40 bytes.
- Em 0xA002CE62–0xA002CE6E, a quantidade de usuários só aumenta se o índice escolhido for igual à quantidade atual de usuários. No segundo envio, índice 0 e quantidade 1 não são iguais; a quantidade permanece 1.

Trecho decisivo da inclusão:

~~~asm
a002cc9c c.lui a5, 0x12
a002cc9e c.add s0, a5
a002cca0 lw s1, 0x748(s0)  ; índice = campo DB + 0x12748
~~~

## Lógica reconstruída

Este pseudocódigo é uma reconstrução do binário, não o código-fonte do fabricante:

~~~c
index = procurar_usuario(uuid);
if (usuario_nao_encontrado)
    index = quantidade_pontos_lubrificacao; // campo incorreto
usuarios[index] = novo_usuario;
if (index == quantidade_usuarios)
    quantidade_usuarios++;
return Done;
~~~

Com zero pontos: Hiago ocupa índice 0 e quantidade passa a 1; Lucas também ocupa índice 0 e quantidade fica em 1. A referência de Hiago deixa de aparecer na lista. Isso não demonstra que todos os bytes do registro antigo tenham sido apagados da memória persistente.

## Verificação local

O script build_tmp/firmware_investigation/reproduce_user_index.cjs reproduz apenas a seleção do índice e o incremento do contador. Não emula o firmware completo nem acessa o dispositivo.

Usando IDs A100000001 e B200000002, a reconstrução original termina com quantidade 1 e apenas B200000002. Trocando a escolha do índice para quantidade_usuarios, termina com quantidade 2 e ambos os IDs. As asserções passaram; saída em reproduction_result.json.

O parser do firmware exige 10 caracteres para o formato curto de RFID (ou o formato UUID de 36 caracteres). A tentativa de 8 caracteres é rejeitada antes da inclusão. A rotina de comparação verifica os 16 bytes da representação interna; o erro de índice independe de os dois IDs serem iguais.

## Correção proposta ao fabricante

Revisar fInsertUser: ao incluir um UUID novo, usar a quantidade de usuários ou um slot livre válido da tabela de usuários, em vez da quantidade de pontos de lubrificação. Rever também a checagem de capacidade nesse caminho e o carregamento da tabela após reinicialização.

Validar dois e vários usuários distintos, atualização de UUID existente, persistência após reiniciar, exclusão individual e inclusão com diferentes quantidades de pontos. Executar pelos caminhos USB user.api e Wi-Fi usados pelo sistema.

O relato de funcionamento via Wi-Fi exige comparar a chamada e a ordem das operações do fluxo que funciona: pode haver diferença de caminho ou estado da base. Ele não invalida a leitura do campo incorreto no OTA analisado, mas esta análise não comprova que todo fluxo Wi-Fi tenha o mesmo resultado.

Nenhuma alteração foi feita no OTA, nos RFIDs do banco ou no módulo durante esta investigação. Para entregar firmware corrigido, é necessário o código-fonte e o ambiente de compilação do fabricante.

SHA-256 do OTA analisado: 1b02aa1b40341491f73f53df5cdf96742a1188ee5048253abb8d622799da1598
Tamanho: 1.572.336 bytes.
