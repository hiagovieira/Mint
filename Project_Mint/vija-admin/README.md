# Painel VIJA — Central de licenças SLI

Aplicação administrativa **independente do SLI instalado nos clientes**, em ASP.NET Core / .NET 10. A primeira versão roda somente no computador local, em `http://127.0.0.1:5081`.

## Iniciar

Na raiz do projeto:

Para iniciar com dois cliques, abra `vija-admin/Abrir-Painel-VIJA.cmd` e mantenha a janela aberta. Ou use:

```powershell
.\vija-admin\iniciar-vija.ps1
```

Ou:

```powershell
dotnet run --project vija-admin/Vija.Admin.csproj
```

Em instalação nova, entre com o login inicial **`admin`** e a **senha temporária aleatória mostrada no terminal**. Não existe senha fixa compartilhada entre instalações. Esse acesso só abre a configuração inicial: não pode consultar clientes ou emitir licenças. Substitua-o pelo nome, e-mail e senha do administrador responsável. Depois da conclusão, o login temporário deixa de funcionar. A senha temporária fica protegida no servidor, não é retornada por API e não é impressa em saída redirecionada para logs.

**Instalações que já têm administrador mantêm sua conta e sua senha. Não é criado um acesso padrão paralelo para contornar contas existentes.** Essas contas não têm relação com usuários, grupos ou administradores dos bancos dos clientes.

## Usuários com aprovação por e-mail

O administrador responsável acessa **Usuários e aprovações**. O e-mail aprovador inicial é **hiago.vieira@vija.com.br**, pré-preenchido no formulário. É necessário salvar a configuração da conta de envio para habilitar novas solicitações.

1. Informe o e-mail aprovador, a conta Google de envio e sua senha de app, diretamente na tela local. A conta de envio pode ser diferente da caixa aprovadora.
2. A conexão usa `smtp.gmail.com`, porta 587 e STARTTLS obrigatório, com validação normal do certificado. O segredo é protegido por Data Protection e não volta para a interface.
3. O botão **Enviar e-mail de teste** envia uma mensagem real ao aprovador salvo. Salvar a configuração, sozinho, não envia e-mail.
4. Na tela de acesso, **Solicitar novo usuário** cria uma conta pendente e envia a solicitação ao aprovador. Não há acesso ao painel antes da decisão.
5. O link recebido permite revisar nome/e-mail e escolher **Aprovar** ou **Rejeitar**, com confirmação explícita. Abrir o link por GET ou por um scanner de e-mail não aprova automaticamente.
6. Links têm validade de 24 horas, são de uso único e só possuem hashes persistidos no registro. Reenvio invalida o link anterior; mudança da caixa aprovadora invalida solicitações vinculadas à caixa antiga.
7. Falha de envio mantém o usuário pendente/bloqueado e aparece na lista. O responsável pode reenviar, sem precisar refazer o cadastro.

**Nesta versão local, abra o link no computador onde o painel está executando.** O endereço loopback não abre o servidor a partir de outro celular/computador. Aprovação remota exige a implantação HTTPS da central, ainda não realizada.

Contas aprovadas têm acesso administrativo às operações comerciais do painel; somente o administrador responsável pode alterar o e-mail/segredo de envio, consultar a lista de usuários e reenviar solicitações. O cadastro inicial do responsável é a única exceção de bootstrap à aprovação por e-mail e exige a senha temporária local.

O envio foi implementado com MailKit 5.0.0. O Google exige verificação em duas etapas para senhas de app; contas Workspace podem ter restrições organizacionais. Esta etapa usa senha de app, não OAuth Google. Se a organização não permitir esse mecanismo, o envio não ficará operacional apenas com a senha comum da conta. [Orientação oficial do Google](https://support.google.com/accounts/answer/185833?hl=pt-BR), [conexão SMTP segura no MailKit](https://github.com/jstedfast/MailKit).

Nenhuma senha de e-mail deve ser enviada pelo chat. Nenhum e-mail real foi enviado nos testes: o fluxo de transporte foi validado com remetente em memória e as telas de aprovação com solicitações sintéticas isoladas.

## Funcionalidades entregues

- Visão geral: clientes, módulos, licenças vigentes, vencimentos em 30 dias e últimas atividades.
- Clientes: cadastro e edição de razão social/nome, documento, contato, e-mail e observações.
- Módulos: série única global, cliente, unidade/planta, modelo e observações. Edição de metadados não altera série ou cliente.
- Transferência entre clientes: confirmação explícita, verificação do vínculo anterior e bloqueio enquanto houver licença vigente. A operação fica registrada no histórico.
- Licenças: cliente, identificador estável da instalação, séries autorizadas, validade e prazo offline; emissão com assinatura RSA-PSS-SHA256 e download JSON.
- Renovação: nova assinatura e revisão, ampliação da validade e proteção contra alterações concorrentes.
- Revogação: confirmação explícita, histórico e bloqueio de novos downloads. A revogação não apaga registros.
- Histórico: data/hora, responsável, ação, referência e resumo da alteração.
- Exportação da chave pública. A chave privada nunca é entregue ao navegador ou ao cliente.

## Estado da integração com o SLI

**O SLI web possui validação de licenças no backend.** A chave pública VIJA precisa ser instalada no servidor do cliente e o arquivo assinado importado por um administrador. Consulte [a configuração e as regras do consumidor SLI](../web/Documentation/LICENCAS_VIJA.md). O executável desktop antigo não foi modificado.

A revogação registrada no painel não invalida por si só um arquivo já entregue. O SLI limita novas operações ao menor prazo entre validade comercial e emissão + dias offline. **Revalidar** emite nova revisão sem ampliar o vencimento comercial; o cliente precisa importar o novo arquivo. O painel ainda não possui ativação pública, heartbeat, serviço de cobrança, emissão fiscal ou bloqueio remoto imediato. Copie o identificador apresentado na tela de licenças do SLI ao emitir o arquivo.

### Formato do arquivo de licença

```json
{
  "algorithm": "RSA-PSS-SHA256",
  "keyId": "identificador-da-chave",
  "payload": "base64-dos-bytes-JSON",
  "signature": "assinatura-base64"
}
```

A assinatura cobre os bytes UTF-8 da **string base64 de `payload`**, exatamente como entregue. RSA 3072 bits, SHA-256, PSS com salt de 32 bytes. O consumidor verifica primeiro a assinatura com uma chave pública previamente confiável e só depois decodifica o conteúdo. Não aceite uma chave pública fornecida dentro da própria licença.

O payload inclui `schema`, `issuer`, `keyId`, `licenseId`, `customerId`, `installationId`, `serials`, `issuedAt`, `notBefore`, `expiresAt`, `offlineDays`, `revision` e `features`. O fim da validade é o início do dia UTC seguinte a `expiresOn`, exclusivo. Esse formato tem versão para permitir evolução explícita.

## Armazenamento e segurança

- Dados em `vija-admin/App_Data`, fora da pasta pública. Pode-se definir `VIJA_ADMIN_DATA_DIR` para um diretório privado diferente.
- Persistência JSON atômica, escrita serializada e trava exclusiva contra duas instâncias no mesmo diretório. Não usa o SQL Server do SLI.
- Senha armazenada com `PasswordHasher` do ASP.NET Core Identity; autenticação com cookie HttpOnly, SameSite Strict, limite de tentativas e sessão de até quatro horas.
- Logout revoga a sessão no servidor. Reiniciar exige novo login.
- Verificação de origem e cabeçalho nas alterações; todas as operações de cadastro/licença requerem o papel interno `VijaAdmin`.
- A chave RSA privada é protegida por ASP.NET Core Data Protection. No Windows, o chaveiro também é protegido por DPAPI do usuário Windows que executa o painel.
- Faça backup completo de `App_Data` e do ambiente/identidade Windows responsáveis pela proteção das chaves. **Copiar somente `registry.json` não preserva a capacidade de emissão.** Não substitua ou apague a chave de assinatura; os clientes precisam reconhecer o emissor original. Migração de chave entre contas/máquinas precisa ser planejada antes da implantação comercial.
- Não há dados fictícios na base inicial. Os testes usam diretórios temporários exclusivos.

## Limites da primeira versão

Execução somente local/loopback, sem publicação externa e sem instalação como serviço Windows. Não exponha esta versão diretamente à internet. Uma central hospedada requer implantação HTTPS, gestão de segredos e backup recuperável, proteção operacional, segundo fator de autenticação e administração de contas/equipe. A API recusa hosts externos e requisições encaminhadas por `X-Forwarded-For`.

A versão possui um responsável inicial e cadastro de outros usuários condicionado à aprovação por e-mail. Ainda não inclui recuperação automática de senha ou autenticação multifator para o login do painel. Não cria bancos, não altera módulos físicos e não envia licenças automaticamente para clientes.

## Testes

```powershell
dotnet build vija-admin/Vija.Admin.csproj -o vija-admin/build
node vija-admin/tests/panel.test.cjs
dotnet run --project vija-admin/tests/Vija.Identity.Tests.csproj
```

Com Playwright disponível no ambiente e Chrome instalado:

```powershell
node vija-admin/tests/panel.test.cjs --visual
```

Validados: autenticação, sessão/logout, origem, primeiro acesso único, cadastros, séries duplicadas, vínculo por cliente, impedimento de sobreposição, assinatura e adulteração, renovação/revisão, revogação, transferência, histórico e persistência após reinício. QA visual em Chrome desktop e celular, com criação/edição de cliente, cadastro de módulo, emissão e download de licença pela interface. Nenhum banco de cliente foi acessado.

Adicionalmente: login temporário sem acesso comercial, configuração restrita ao responsável, segredo de SMTP protegido, bloqueio de pendentes/rejeitados, aprovação com confirmação, expiração/reuso do link, reenvio, invalidação por troca de aprovador, falha de transporte e persistência dos usuários aprovados. Foram executadas 53 verificações HTTP/Chrome e 33 de identidade/transporte simulado. Na versão atualmente aberta no computador é necessário encerrar o processo antigo e iniciar novamente para carregar o backend atualizado; a compilação de validação em `build` não encerra nem substitui o processo em execução.

Referências: [PasswordHasher para novos aplicativos](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/consumer-apis/password-hashing?view=aspnetcore-10.0), [assinaturas digitais](https://learn.microsoft.com/en-us/windows/apps/develop/security/macs-hashes-signatures).
