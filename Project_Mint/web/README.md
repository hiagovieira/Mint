# SLI Web

Aplicação atual do Sistema de Lubrificação Inteligente, sem dependência do desktop.

Na raiz do projeto:
```powershell
.\web\iniciar-web.ps1 -Banco
dotnet build SLI.slnx
```

A conexão vem de configuração protegida (`App_Data/database-connection.protected`),
`MINT_SQL_CONNECTION_STRING` ou do instalador. Nunca colocar credenciais no frontend.
Traduções: `Localization/catalog.json`. Navegação: `wwwroot/navigation.json`.

O banco SQL, usuários, permissões, licenças e protocolos dos módulos são preservados.
Sem licença, o sistema abre normalmente; cadastrar um módulo exige uma licença
válida para sua série. Consulte `Documentation/LICENCAS_VIJA.md`.

Para publicação em novos clientes, consulte `../installer/LEIA-ME.txt` e `STATUS.txt`.
Documentos históricos de migração não descrevem necessariamente o estado atual.
