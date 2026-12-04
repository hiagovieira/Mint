# SLI — edição da planta no SQL Server

Esta etapa substitui a limitação anterior de somente leitura **nas ações da árvore**. As demais APIs de cadastros, CSV, recorrências e backup SQL continuam em consulta/bloqueadas; não são redirecionadas para os dados locais quando a fonte escolhida é SQL.

## Uso
`web/iniciar-web.ps1 -Banco` habilita as gravações da árvore. `-Banco -SomenteLeitura` volta ao modo de consulta. Em execução direta, configure `MINT_SQL_TREE_WRITES=true`; sem essa variável a API de escrita permanece bloqueada.

Selecione a raiz ou um nó na árvore. Conforme o perfil, ficam disponíveis adicionar, editar, remover/desativar em cascata, reativar, copiar, vincular/retirar ponto de bloco e associar/retirar linha de grupo. Remover **não apaga cadastros**: altera situação para DISABLED e mantém vínculos para reativação. “Retirar do bloco” remove somente a associação BLOCK e transforma o filho em individual.

## Mecanismo
- `GET /api/plant-tree` fornece snapshot consistente e versão quando a escrita está habilitada.
- `POST /api/plant-tree/action` exige usuário legado, direitos específicos e `If-Match`.
- Transação SQL SERIALIZABLE, leitura com UPDLOCK/HOLDLOCK, XACT_ABORT/ANSI_WARNINGS/ARITHABORT ativos na sessão, validação compartilhada com as operações locais e um único COMMIT. Conflito de versão: 412; ausência de versão: 428. A opção de rollback automático segue a [documentação oficial de SET XACT_ABORT](https://learn.microsoft.com/pt-br/sql/t-sql/statements/set-xact-abort-transact-sql).
- INSERT/UPDATE com tabelas/colunas de lista compilada e valores parametrizados. IDs SQL são obtidos com OUTPUT INSERTED e os vínculos de novos equipamentos/pontos/blocos são remapeados.
- Preserva colunas desconhecidas do cadastro: só atualiza campos efetivamente alterados. Atualiza os indicadores `ProgrammedRFID=255` dos itens/ancestrais afetados e `DATE_MODIF` na mesma transação. Não programa hardware nem incrementa a tabela RFID; cópias não reutilizam tags físicas.
- Não há DELETE de MACHINERY, COMPONENTS ou TRANSPONDERS. DELETE em BLOCK é limitado à associação explicitamente retirada.
- Antes dos comandos de gravação, salva imagem dos campos anteriores, vínculos, indicadores e timestamps em `web/App_Data/SqlChanges`, fora de wwwroot. Falha ao preparar essa cópia impede a transação. `MINT_SQL_CHANGE_DIR` permite um diretório privado alternativo. Isso não substitui backup completo do SQL Server e não há restauração automática nesta etapa. Arquivos “before-transaction” não são comprovantes de COMMIT.
- Consultas auxiliares do editor expõem apenas ID/nome para resolver referências necessárias a pontos/equipamentos; não concedem acesso administrativo às tabelas de configuração.

## Conferência
Metadados locais foram conferidos: tabelas-alvo possuem os IDs identity e campos esperados; nenhum trigger ativo foi encontrado nelas na validação. Não foi alterado o esquema do banco.

`powershell -NoProfile -ExecutionPolicy Bypass -File web/tests/legacy_login.ps1 -UsarCredencialExistente -TestarEscritaComRollback`

O teste autentica uma conta existente em memória, executa edição e desativação em cascata no SQL real com `?preview=true`, e compara a versão antes/depois. Ambos os UPDATEs e alterações auxiliares são revertidos por ROLLBACK. A preparação dos arquivos de antes-imagem também é exercitada em diretório temporário. Nenhuma alteração cadastral foi confirmada por esse teste. O modo preview exige os mesmos direitos que a gravação real; não é um bypass.

Inclusões e cópias têm testes de regras e remapeamento no motor local e compilação do adaptador SQL, mas não foram executadas no banco real nesta conferência. Preview de INSERT pode consumir valores identity mesmo com rollback; por isso o teste real não cria registros. Operação física com módulo e QA visual permanecem fora desta validação.
