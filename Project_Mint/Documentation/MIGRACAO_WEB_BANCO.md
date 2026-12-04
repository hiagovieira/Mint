# Conexão do MINT Web com SQL Server

## Conexão verificada

- Configuração existente em `app.config`, entrada `Project_Mint.Properties.Settings.MINTConnectionString`.
- Instância local `DESKTOP-FP2QLMK\SQLEXPRESS`, banco `MINT`, SQL Server `12.0.2000.8` (2014).
- Testado com o provedor do desktop e com `Microsoft.Data.SqlClient 6.1.7` no backend .NET 10.
- Transporte local Shared Memory explícito. Nenhuma porta, senha, configuração de serviço, certificado ou estrutura do banco foi alterada.
- Credenciais ficam no arquivo legado/ambiente do backend; não foram copiadas para código, arquivos novos, documentação ou navegador.

## Escopo

**Somente leitura:** MACHINERY, COMPONENTS, TRANSPONDERS, LUBRICANTS, LUBRICATOR, MODULE, SCHEDULES e GROUP_TRANSPONDERS.

O seletor **Fonte dos dados** separa SQL real de JSON local. Painel, pesquisa, agenda, estatísticas, exportação CSV e rota planejada consultam a fonte selecionada. Criar, editar, desativar, importar e gerar séries continuam disponíveis **somente no armazenamento local**.

O backend bloqueia mutações com `X-Mint-Source: sqlserver`. O repositório SQL só possui SELECT de tabelas permitidas, com paginação parametrizada. Não recebe SQL, procedures, caminhos ou nomes livres de tabela do navegador. A conta existente pode ter permissões amplas; não foi criada uma conta SQL restrita nesta etapa.

Não foi executado DML/DDL. Não há migração automática de JSON para SQL nem cópia dos registros reais para App_Data.

## Arquitetura e segurança

- `SqlReadStore.cs` implementa `IReadStore`, compartilhando as leituras com o armazenamento local sem copiar telas/regras.
- `Program.cs` autoriza acesso, seleciona fonte, bloqueia mutações e retorna erros SQL sem expor mensagens sensíveis/connection string.
- Frontend envia a fonte no cabeçalho e mostra aviso de modo. No SQL, editor/importação ficam indisponíveis. Respostas atrasadas são descartadas ao mudar de fonte.
- Login web continua separado das identidades e permissões legadas.

Para a configuração legada comprovadamente na mesma máquina Windows, utiliza-se `lpc:` (Shared Memory). Se o arquivo antigo não declara Encrypt, preserva-se a política opcional do provedor antigo, agora em IPC explícito sem TCP. Não se adiciona `TrustServerCertificate=true` nem se muda configuração do SQL.

Conexões por variável de ambiente preservam a política TLS do usuário/driver moderno; não recebem ajuste automático para servidor remoto. Implantação remota requer configuração própria e não foi feita.

## Iniciar

```powershell
.\web\iniciar-web.ps1 -Banco
```

Variáveis privadas do backend:

| Variável | Função |
|---|---|
| MINT_SQL_USE_LEGACY_CONFIG | `true` reutiliza app.config, ativado por `-Banco` |
| MINT_SQL_LEGACY_CONFIG | Caminho alternativo do arquivo legado |
| MINT_SQL_CONNECTION_STRING | Conexão alternativa por ambiente, tem prioridade |

Nunca inserir segredos no frontend. `GET /api/database/status` autenticado retorna conexão, banco, versão e modo, sem credenciais.

Cabeçalho ausente ou `local` usa JSON; `sqlserver` usa SQL; outro valor retorna 400. Consulta SQL com erro não muda para JSON. Backup JSON é recusado na fonte SQL; não é backup do banco.

## Verificação

- Build sem erros/avisos; auditoria NuGet sem vulnerabilidades conhecidas nas fontes consultadas. Pkcs foi atualizado para 10.0.15, sem suprimir alertas.
- **28 verificações SQL reais:** conexão, oito tabelas, autenticação, contagens, estatísticas, agenda, relatório planejado, paginação, lista permitida, bloqueio de gravações e separação local. Contagens comparadas antes/depois.
- **100 verificações de regressão + 73 de funções locais** aprovadas.
- **99 rotas em DOM simulado**, incluindo cabeçalho SQL, editor bloqueado e descarte de resposta antiga após mudança de fonte. Isso não comprova inspeção visual em navegador real.

```powershell
python web/tests/sql_live_readonly.py --live
```

Teste real opt-in: processo web em porta aleatória, senha web aleatória em memória e somente SELECT no banco. Não imprime registros/credenciais; dados/logs temporários são preservados no caminho da saída.

## Limites e próxima etapa

- Gravação SQL ainda não implementada: mapear defaults, campos adicionais, DATE_MODIF, auditoria, identidades/permissões, transações e concorrência com desktop antes de liberar.
- Datas são projetadas como `AAAA-MM-DD` nas telas; valores/horários originais no banco permanecem intactos.
- Agregados limitados a 50.000 linhas por tabela; listagem SQL paginada. Filtros/pesquisa no servidor pendentes.
- Agregados usam Read Committed, não snapshot histórico imutável em presença de gravações simultâneas do desktop. Não foi ativado isolamento Snapshot no banco.
- Backup/restore SQL, históricos operacionais, usuários/permissões legados e relatórios RDLC completos ainda não integrados.

Referências: [SqlClient 6.1.7](https://www.nuget.org/packages/Microsoft.Data.SqlClient/6.1.7), [opções de conexão](https://learn.microsoft.com/en-us/sql/connect/ado-net/connection-options?view=sql-server-ver17), [Pkcs 10.0.15](https://www.nuget.org/packages/System.Security.Cryptography.Pkcs/10.0.15).
