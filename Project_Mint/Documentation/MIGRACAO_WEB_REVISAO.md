# Revisão da migração web

## Parecer do agente de conferência

**Demonstração web aprovada nos testes automatizados relatados. Migração integral ainda não comprovada.**

A conferência definiu critérios e forneceu o script de testes. Não executou ferramentas nem inspecionou diretamente os arquivos: os resultados foram executados e informados pelo coordenador. A revisão textual do backend pelo agente de migração também gerou correções aplicadas pelo coordenador.

## Evidências executadas

- `dotnet build web/Mint.Web.csproj`: zero erros e zero avisos, .NET 10.
- `node --check web/wwwroot/app.js`: aprovado.
- `python web/tests/smoke_web.py`: **100 verificações HTTP aprovadas**.
- Dados/logs da execução final: `C:/Users/Theo/AppData/Local/Temp/mint-web-smoke-8ps0x2l8`.
- O teste cria armazenamento temporário e senha aleatória em memória; encerra seus processos sem apagar evidências.
- Prévia temporária em loopback iniciou; processo foi encerrado após tentativa de QA. Não houve publicação.

| Cobertura | Resultado |
|---|---|
| Criar, consultar, editar sete entidades | Aprovado |
| Persistência após reiniciar | Aprovado nas sete entidades |
| Catálogo e dados protegidos / logout | 401 esperado |
| Cookie HttpOnly / SameSite Strict | Verificados |
| Limite de login | 429 esperado |
| Obrigatórios, tipos, negativos, datas e paginação | 400 esperado |
| Chaves estrangeiras inexistentes | 400 esperado |
| IDs fornecidos e propriedades JSON repetidas | 400 esperado |
| Duplicação de número, RFID, lubrificante e série | 409 esperado |
| Unicidade textual com caixa/Unicode acentuado | 409 esperado |
| Mutação sem origem correta, origem externa ou porta diferente | 403 esperado |
| Travessia de caminho e acesso ao arquivo privado | 404 esperado |
| PUT sem versão ou com versão desatualizada | 428 / 412 esperados |
| Segunda instância no mesmo armazenamento | Recusada por lock exclusivo |

## Correções realizadas na revisão

1. Lock `FileShare.None` durante a vida do processo evita duas cópias independentes sobrescrevendo o mesmo JSON.
2. `If-Match` baseado em hash do registro detecta edição concorrente e evita sobrescrita silenciosa.
3. Validação de listas/registros nulos no JSON carregado; inicialização inválida falha sem substituir dados.
4. Tratamento de falha de permissão como indisponibilidade da persistência.
5. Comparação de texto real com normalização Unicode Form C; comparar JSON serializado não bastava para caixa de letras acentuadas.
6. Campos `MachineNumber` e `Interval` mantidos como inteiros conforme XSD.

## Controle de repetição

Coordenador confirmou um catálogo, uma persistência e um fluxo de edição/formulário/tabela para os sete cadastros. Regras específicas são declaradas no catálogo; não há sete implementações copiadas. Isso reduz duplicação estrutural; não comprova equivalência de regras do legado.

Análise textual do legado identificou nomes de métodos repetidos em arquivos distintos (candidatos à centralização, não prova de código idêntico):

- `IsNewModuleRfid`: Configurations.cs / TransfertData.cs.
- `NewModuleCommand`, `NewModuleCommandDone`, `NewModuleGetApi`: ChoixActionModule.cs / TransfertData.cs.
- `NewModuleConnected`: Bootloader.cs / ChoixActionModule.cs / Configurations.cs / TransfertData.cs.
- `NewModuleUuid`, `NormalizeModuleId`: DataRead.cs / TransfertData.cs.
- `NormalizeLanguage`: GenerateKey.cs / Login.cs.

Há cópias de backup legadas (`FenPrincipal.cs.backup`, `.backup2`, `Configurations.cs.backup_substring`). Foram preservadas, não importadas para a web. A integração futura deve centralizar cliente de módulo e normalizações em vez de copiar estes trechos.

## Limitações

- Conferência visual não concluída: host de acesso ao navegador indisponível; tentativa nativa no Chrome encontrou janela minimizada e não retornou estado utilizável. Layout e interações de frontend ainda precisam de inspeção visual real; o teste HTTP não os valida.
- SQL Server, dados reais, usuários/permissões legados, equipamentos e relatórios não implementados nesta etapa.
- Exclusão não disponível; paridade de telas/cálculos/workflows não comprovada.
- Agendamentos são cadastros simples, não planejamento recorrente; módulos são cadastros sem comunicação; pontos têm campos parciais.
- Corrupção/interrupção de gravação, falha de energia, carga e recuperação não foram testadas.
- HTTPS, cookie Secure e configuração de hospedagem corporativa ainda requerem validação. Esta aplicação é local e demonstrativa.

## Aceite

Aceitar como **primeira base web funcional com dados isolados**, não como substituição do sistema existente. Avançar com SQL/identidade, regras operacionais, integrações e comparação dos relatórios antes da homologação de produção.
