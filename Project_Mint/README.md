# SLI - Sistema de Lubrificação Inteligente

Este repositório contém somente a aplicação migrada e seus componentes atuais.

## Componentes
- `web/`: sistema SLI, rotas, planta, relatórios, configurações, módulos e licenças.
- `vija-admin/`: painel de administração e emissão de licenças VIJA.
- `installer/`: instalador para novos clientes, banco local ou conexão remota.
- `tests/` e `web/tests/`: testes automatizados e validações opcionais.
- `marketing/` e `output/pdf/`: materiais de divulgação e geradores dos panfletos.
- `Documentation/`: documentação técnica da migração e dos protocolos.

## Executar
```powershell
dotnet build SLI.slnx
.\web\iniciar-web.ps1 -Banco
```

A conexão SQL é fornecida por `MINT_SQL_CONNECTION_STRING`, pela configuração
protegida em `web/App_Data/database-connection.protected` ou pelo instalador.
Nenhuma credencial deve ser colocada no frontend ou versionada.

Para operação sem SQL, execute `iniciar-web.ps1` e informe a senha local.
Os dados locais isolados não substituem o SQL operacional.

As traduções pertencem a `web/Localization/catalog.json`; os menus, a
`web/wwwroot/navigation.json`. Nenhuma função lê arquivos do antigo desktop.

## Dados que devem ser preservados
Nunca apagar `web/App_Data`, os dados do Painel VIJA ou o banco SQL para
reinstalar o sistema. A identidade da instalação, as licenças e as chaves de
proteção fazem parte do backup. O esquema SQL existente é preservado.

## Instalação de novos clientes
Veja `installer/LEIA-ME.txt` e `installer/STATUS.txt`. O pacote continua em
homologação; não foi certificado em uma máquina Windows limpa.
