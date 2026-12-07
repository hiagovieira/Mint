# Login institucional SLI

Implementação aplicada à tela real, com gradiente azul, card central, marca SLI existente, formulário integrado e bloco “Empresas do grupo” com John Cockerill/Vija. Não há alteração de backend, permissões, cookies, autenticação SQL, sessões ou estilos do workspace.

## Arquivos desta entrega

- `wwwroot/index.html`: estrutura acessível do login, `login-submit`, bloco institucional e link do CSS exclusivo.
- `wwwroot/login.css`: layout, responsividade, contraste, foco, erro, carregamento e movimento reduzido; seletores limitados a `#login-screen`.
- `wwwroot/app.js`: somente apresentação/controle do login (submissão única, loading, foco e login desabilitado); mantém os mesmos endpoints e campos de credenciais/vinculação.
- `wwwroot/assets/john-cockerill.jpeg`: cópia original de `Resources/JohnCocrerill.jpeg`.
- `wwwroot/assets/vija.jpeg`: cópia original de `Resources/Vija01.jpeg`.
- `tests/login_visual.cjs`: QA no navegador/aplicação isolada.
- `tests/menus_web.test.cjs`: mock DOM atualizado para `removeAttribute` e o botão real do login.

## Componentes

- Card/header/formulário existentes reorganizados, sem framework ou autenticação paralela.
- `.login-institutional`: título com linhas separadoras.
- `.login-institutional-logos` / `.login-partner`: duas marcas proporcionais, divisor vertical e nomes acessíveis.

As imagens institucionais são as já presentes no projeto, sem redesenho. John Cockerill usa viewport SVG para retirar visualmente a margem branca excessiva, mantendo o arquivo original intacto. A marca SLI mantém o mesmo recurso e recorte do sistema. Não há carregamento externo de imagens/fontes.

## Comportamento preservado

- Login legado com usuário/senha e login local apenas com senha.
- Senha mínima local, mensagens reais do backend e limpeza da senha após login.
- Número vinculador no celular, reconhecimento de vínculo e informações de sessão.
- Entrada por Enter, cookie persistido, retorno após reload e logout.
- Nenhuma gravação ou mudança de credenciais foi realizada na base real.

## Validação

- Build: `dotnet build web/Mint.Web.csproj -o "$env:TEMP/mint-login-build"`: aprovado, zero erros/avisos.
- `node web/tests/login_visual.cjs`: aprovado (Playwright/Chrome; instância temporária sem SQL).
- `node web/tests/menus_web.test.cjs`: aprovado.
- `node web/tests/phone_login.test.cjs`: aprovado.
- `node web/tests/configuration_web.test.cjs`: aprovado.
- `node web/tests/module_web.test.cjs`: aprovado.

Navegador: 1366×768, 1920×1080, 2560×1440, 3840×2160 e celular 390×844; ausência de overflow horizontal, card visível/centralizado, logos, erro, loading, prevenção de envios simultâneos, autenticação local real e cookie/reload/logout. Estado legado/celular validado com fixture de apresentação; autenticação contra SQL real **não executada**. As regras do backend legado não foram modificadas.

Screenshots e métricas: `Documentation/evidence/login-institutional/`. As credenciais usadas nos testes são aleatórias/temporárias ou fictícias, nunca de usuários reais. Recursos novos foram verificados no servidor atual (HTTP 200); não é necessário reiniciar backend para estas alterações estáticas. Atualize com Ctrl+F5 e encerre a sessão pelo próprio sistema para visualizar a tela, se já estiver conectado.
