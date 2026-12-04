# Login web compatível com os usuários legados

## Implementado
- Com SQL configurado, exige `username` e `password`, consultando `dbo.USERS` com parâmetro.
- A senha é comparada exatamente, sem remover espaços nem impor mínimo novo. Não modifica o formato existente no banco.
- Exige `Status.Trim() == "ACTIVATED"`, como `Login.BOk_Click`.
- Login duplicado é rejeitado. Usuário inexistente, bloqueado ou senha errada recebem a mesma resposta.
- Grupo e direitos são lidos de `GROUPES` e `USER_RIGHT`. Direitos ausentes são negados; linhas de direitos duplicadas não concedem acesso.
- Sessão opaca, cookie HttpOnly/SameSite, duração máxima de quatro horas. Reiniciar o servidor invalida as sessões legadas.
- Revalida usuário, senha, estado, grupo e direitos em cada chamada autenticada, antes da autorização. Banco indisponível não permite usar direitos antigos nem senha local.
- Cookie anterior de demonstração não é aceito. `MINT_WEB_PASSWORD` só autentica quando não existe configuração SQL.
- SQL continua somente leitura. A autorização também protege cadastros locais, evitando contornar permissões trocando a fonte.
- O iniciador com `-Banco` não solicita mais uma senha web separada.

## Matriz nesta etapa
Máquinas: `Mach*`; componentes: `Comp*`; pontos: `Nipple*`; grupos: `Groupe*`; planejamento: `Plan*`.
Consulta usa `Consult`, inclusão `Ajout`, alteração `Modif`, mudança de situação `Suppr`.
Lubrificantes, lubrificadores e módulos usam `ConfigSite`, conservadoramente.
CSV exige `Import`/`Export` e direitos do cadastro; importação exige inclusão e alteração. Backup exige `Backup` e consulta de todos os cadastros.
Visões consolidadas exigem todas as consultas abrangidas; agenda exige adicionalmente `PlanConsult`, relatórios `RappConsult`.
Menus legados continuam preservados, com opções desabilitadas conforme o perfil, incluindo herança da restrição do menu pai. A matriz de menus vem do backend, espelhando `FenPrincipal.DetectUserRights`, sem duplicar códigos de direitos no JavaScript. Chamadas sem direito recebem 403 no servidor. O catálogo lateral só lista cadastros autorizados; criar/editar/importar/exportar também respeitam os direitos na interface. O painel filtra contagens por consulta autorizada, sem exigir acesso administrativo a todos os cadastros.

### Evidências do controle de perfil legado
- `Data/Users.cs`: lê `USERS.GroupesID` para `Users.Groupe`.
- `Configurations.cs`, `RefreshInfoGroup` / `SetCbbRight` / `button3_Click`: consulta `GROUPES`, carrega e altera os direitos booleanos de `USER_RIGHT` por grupo, com opções YES/NO. `AdminPassword` é gravado junto de `ConfigSite`; não existe bypass web por nome “admin”.
- `FenPrincipal.cs`, `DetectUserRights`: desabilita menus conforme os direitos do grupo.
- `Machinery.cs`, `Components.cs`, `GroupTransponder.cs`, `Planification.cs`, `DetectUserRights`: separam inclusão, alteração e exclusão.
- `ChoixActionModule.cs`, `DetectUserRights`: separa carga, transferência, sincronização, exclusão de tags e bootloader. A checagem de calibração está comentada no legado; nenhuma dessas operações físicas é executada pelo web nesta etapa.
- `GROUPES` são perfis de acesso. `GROUP_TRANSPONDERS` são grupos/rotas de pontos; são conceitos distintos.

## Limites explícitos
Esta etapa migra autenticação e autorização das funções web existentes, não administração de usuários/senhas/grupos.
A licença desktop e a seleção multilíngue da janela antiga ainda não foram portadas. A interface web permanece em português.
O logout por inatividade já estava desativado no construtor de `FenPrincipal`; a sessão web mantém limite próprio de quatro horas.
Não há gravação de idioma, log de login ou qualquer atualização no SQL.

## Conferência
`dotnet build web/Mint.Web.csproj -o web/build-validation`

`powershell -NoProfile -ExecutionPolicy Bypass -File web/tests/legacy_login.ps1`

Com `-UsarCredencialExistente`, o teste reutiliza uma conta ativa exclusivamente em memória para conferir login, revalidação, catálogo por direitos e logout; nunca imprime ou persiste credenciais e não modifica o banco.
Os testes locais existentes continuam usando o modo de demonstração isolado. Não substituem testes de revogação concorrente, de contas bloqueadas ou QA visual.
