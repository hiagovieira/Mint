# Licenças VIJA no SLI web

## Preparar o emissor confiável (uma vez por instalação)

1. No Painel VIJA autenticado, use **Baixar chave pública**. Confirme a origem do painel e o identificador do emissor com a VIJA.
2. Coloque somente esse PEM público em `web/App_Data/vija-public-key.pem`, fora de `wwwroot`. Alternativamente, defina `MINT_VIJA_PUBLIC_KEY_FILE` com o caminho absoluto do PEM no servidor. O arquivo não é instalado pela própria licença nem por upload HTTP. Nunca copie a chave privada do painel.
3. Restrinja a escrita desse arquivo, dos binários e do diretório `Licensing` aos responsáveis pelo servidor. A conta de execução precisa ler o PEM e escrever os dados de licenciamento.
4. Inicie os binários novos do SLI. No cabeçalho, **engrenagem → Licenças dos módulos VIJA**. A tela exige `ConfigSite` e `AdminPassword`, inclusive na API. O operador local não recebe exceção administrativa.

## Ativar e revalidar

1. Copie o **identificador desta instalação** exibido na tela do SLI. Ele é o mesmo identificador estável do acompanhamento, em `RouteTracking/system.json`, independente do SQL selecionado.
2. No Painel VIJA, cadastre cliente e séries reais dos módulos; emita uma licença com esse identificador.
3. Baixe o JSON assinado e importe na tela de licenças do SLI. Confira séries, cliente, revisão, validade comercial e limite offline. A primeira importação fixa o cliente desta instalação.
4. Antes do limite offline, use **Revalidar** no Painel VIJA e entregue/importe o novo JSON no SLI. Revalidar aumenta a revisão e reinicia a janela offline, sem ampliar a validade comercial. **Renovar** amplia a validade comercial e também emite novo JSON.

O limite operacional é o menor entre `expiresAt` e `issuedAt + offlineDays`; o instante final é exclusivo. Reimportar o mesmo arquivo não reinicia o prazo. Uma revisão anterior ou divergente da já recebida é recusada. O fim comercial corresponde ao início do dia UTC seguinte à data escolhida; a tela mostra o instante no fuso do navegador.

## Aplicação das restrições

- Nova rota de acompanhamento: exige licença vigente para a série cadastrada do módulo selecionado.
- Transferência, apagamento de tag, limpezas, firmware e reinício: leem a série do equipamento e validam a licença antes da primeira alteração, dentro da trava de operação. Os caminhos F2 e F8 de manutenção possuem a mesma verificação. As confirmações existentes continuam obrigatórias.
- Cadastro de módulos (SQL, local ou CSV) e alterações físicas exigem licença para a série correspondente. Identificação da conexão e diagnósticos de leitura não exigem licença nem abrem aviso modal automático. O aviso modal aparece na tentativa de cadastrar/salvar módulo sem licença.
- Exceção explícita para carga USB: quando a resposta válida não contém identidade, a API pode usar o cadastro ativo e único selecionado, com licença vigente e confirmação de associação manual. Isso não prova a identidade física. Série inválida, conflitante ou diferente continua bloqueando; não há fallback para Wi-Fi. Essa associação não libera limpezas independentes, OTA ou reinício.
- **Abertura normal do SLI web:** login, navegação, consultas, relatórios, histórico e exportações não exigem licença. O cadastro de módulos exige licença vigente para a série. A falta de licença não bloqueia todo o sistema nem redireciona para licenças. As permissões normais continuam obrigatórias.
- A assinatura RSA-PSS-SHA256 cobre os bytes UTF-8 da string base64 `payload`, exatamente no formato do emissor. São conferidos emissor, esquema, chave, instalação, cliente, séries, funcionalidade, datas e revisão.
- O estado é protegido por ASP.NET Data Protection; no Windows, as chaves de proteção usam DPAPI da conta de execução. Referência: [documentação Microsoft sobre proteção das chaves em repouso](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/implementation/key-encryption-at-rest?view=aspnetcore-10.0).
- O maior horário observado fica persistido, inclusive após recusa por expiração. Retrocesso maior que cinco minutos é bloqueado; dentro da tolerância o horário efetivo nunca recua. Não adiante artificialmente o relógio: o sistema aguardará a data persistida. Segunda instância sobre o mesmo diretório é recusada para evitar perda de revisões.

## Limites e backup

Esta integração é **offline por arquivo**, sem heartbeat ou serviço público de ativação. Revogar no painel impede novas exportações/revalidações, mas não retira imediatamente uma autorização já entregue. Ela deixa de autorizar novas operações ao fim da sua janela offline ou comercial. Cobrança automática não está implementada.

O sistema abre normalmente mesmo sem licença ou chave pública configurada. Para inserir um módulo, configure a chave pública e importe uma licença válida para sua série.

As restrições são do backend SLI web. Não modificam o executável desktop antigo ou o firmware e não bloqueiam acesso direto ao equipamento por outro programa. Série reportada pelo firmware não equivale a atestação criptográfica do hardware. Administrador com acesso irrestrito ao servidor pode substituir programas ou restaurar backups; não há proteção TPM contra clonagem/replay integral do estado.

Faça backup consistente do diretório de dados (`MINT_WEB_DATA_DIR`, ou `web/App_Data`), incluindo `RouteTracking/system.json` e `Licensing`, e preserve a identidade/conta Windows e as chaves DPAPI. Não apague o estado para trocar cliente ou retroceder revisões. Migração para outro servidor exige planejamento e nova emissão se o identificador mudar. A chave pública pode ser distribuída; a chave privada permanece exclusivamente no Painel VIJA.

## Validação isolada

```powershell
dotnet build web/Mint.Web.csproj -o web/build-validation --no-restore
dotnet build vija-admin/Vija.Admin.csproj -o vija-admin/build --no-restore
dotnet run --project tests/ModuleLicensing/MintLicensingTests.csproj
dotnet run --project tests/ModuleOperations/ModuleOperationsTests.csproj --no-restore
node web/tests/database_connection_http.test.cjs
node web/tests/licensing_visual.test.cjs
node web/tests/system_license_http.test.cjs
node web/tests/system_license_ui.test.cjs
```

O último teste requer Playwright/Chrome. Todos usam dados temporários e transportes simulados; nenhum comando é enviado a módulos físicos ou banco de cliente.
