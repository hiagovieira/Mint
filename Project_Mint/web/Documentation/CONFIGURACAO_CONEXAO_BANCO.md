# Conexão do banco pela configuração

No ícone de engrenagem do cabeçalho: tela independente **Banco de dados** (`#database-settings`), com servidor/instância (ou IP,porta), nome do banco, autenticação Windows ou usuário/senha SQL Server. O formulário não depende do F2 nem da leitura das configurações gerais. A aba e o botão de banco foram removidos do F2. O atalho F2 e a opção Configurações no menu continuam abrindo somente as configurações do legado.

- GET /api/database/connection retorna somente metadados, nunca a senha.
- POST /api/database/connection/test abre a conexão e verifica as tabelas USERS e USER_RIGHT. Não altera registros.
- POST /api/database/connection testa antes de salvar; a aplicação exige reiniciar o servidor web. Não muda a conexão de sessões/rotas em andamento.
- Exige perfil administrativo com ConfigSite e AdminPassword, inclusive para leitura e teste. O operador local sem perfil administrativo também é bloqueado; não há exceção pelo modo de demonstração. Todas as rotas exigem autenticação; POST exige a proteção de origem existente.
- A senha em branco é reaproveitada somente quando servidor, banco, usuário e autenticação são os mesmos.
- Novos destinos usam TLS obrigatório com validação de certificado. O mesmo destino mantém a política já configurada.
- O arquivo database-connection.protected fica no diretório de dados do servidor (fora de wwwroot), protegido por DPAPI para o usuário Windows do serviço. Não copie esse arquivo para outra conta esperando que possa ser descriptografado.
- Prioridade ao iniciar: MINT_SQL_CONNECTION_STRING → conexão salva pela tela → app.config legado. Com variável de ambiente explícita, a gravação pela tela é bloqueada e o formulário explica o motivo.
- Na primeira aplicação, o servidor precisa ser reiniciado com os binários novos. Depois disso, alterações da conexão também exigem reinício e usam os usuários/perfis do banco selecionado. Não existe migração automática ou criação de banco.

Validação: build sem avisos/erros; 14 verificações isoladas de validação, permissões, persistência protegida e carregamento; testes DOM do formulário e HTTP autenticado/CSRF. Nenhuma conexão SQL real ou credencial de produção foi alterada nos testes.

Referências de implementação: [SqlConnectionStringBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlconnectionstringbuilder?view=sqlclient-dotnet-core-6.1), [DPAPI no Windows](https://learn.microsoft.com/en-us/dotnet/standard/security/how-to-use-data-protection).
