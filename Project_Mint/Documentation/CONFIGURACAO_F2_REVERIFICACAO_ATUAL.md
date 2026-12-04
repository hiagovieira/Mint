# Reverificação do legado atual — 03/12/2026

**Implementação posterior:** [Módulo web — legado atual](MODULO_WEB_IMPLEMENTACAO_ATUAL.md) registra o fechamento dos fluxos operacionais abaixo e seus limites de validação. Este documento preserva o levantamento anterior à implementação.

## Conclusão

**Ainda não há paridade funcional completa.** As nove abas do F2 têm cobertura de cadastro/persistência, mas a comunicação atual do módulo na web continua parcial. Classificar todos os botões do Designer não comprova o funcionamento completo de seus fluxos e dependências.

A referência é o código atual de `Configurations.cs`, `ChoixActionModule.cs`, `NewModuleConnection.cs`, `TransfertData.cs` e `DataRead.cs`. O WinUSB antigo do histórico Git não é requisito. `ChoixActionModule.bCalibration_Click` declara explicitamente a remoção da calibração antiga para o módulo novo; não deve ser reativada.

## Lacunas confirmadas

| Item | Evidência no legado atual | Situação na web |
|---|---|---|
| Conexão compartilhada Wi-Fi/USB | `CreateConnectionControls` seleciona `UseUsb`, `PortName` e `BaudRate`, usados por `NewModuleConnection.Get` | Existem painéis e teste USB, mas não há modo de conexão compartilhado que governe as operações. Porta/baud são enviados apenas no teste e não preservados ao reabrir o formulário. |
| Carga de dados e rotas | `TransfertData.TransfertNewModule`, envio de usuários/cadastros/rotas, conferência e atualização de transferência | Sem fluxo de transferência física equivalente. `ModuleSerialGateway` implementa somente o teste de leitura `getdatas.api?route`. |
| Descarga e validação de registros | `DataRead` lê `getdatas.api?registers`, converte registros, resolve pontos/lubrificadores e valida para gravação | Não há descarga física equivalente integrada ao histórico/relatório SQL. |
| Limpeza e tags do módulo | `ChoixActionModule` e `NewModuleClearUsers` têm limpeza por API, leitura/apagamento de tag e restrições de transporte | Sem endpoints/fluxos equivalentes na web. Não executar estas operações durante auditoria. |
| Leitura real da série | `DataRead.ReadNewModuleSerial` usa RPC `get`, `params=[NS_IOT]`, `id=2` | `ModuleGateway.Probe` procura somente campos de série em `getdatas.api`; não chama o RPC `NS_IOT`. Pode oferecer a constante legada mesmo com série disponível pelo RPC. |
| Entrada F8 | Tela atual oferece ações do módulo e conexão Wi-Fi/USB | `app.js:renderLegacy` ainda mostra cadastro simples com texto “sem comunicação com equipamento”. O painel de conexão existente está no editor F2/MODULE; F8 não reúne o fluxo operacional atual. |

## Adaptações e diferenças que não são funções concluídas idênticas

- Idiomas: texto sem tradução cai no original; tradução integral da interface não foi validada.
- Depuração: exportação CSV/JSON e importação JSON substituem Excel/RESX. Não há importação do XLS legado.
- Pasta de log é do servidor web, não do navegador do operador.
- Planejamento: séries finitas, até 366 ocorrências e horizonte de 20 anos; sem reprodução da geração ilimitada.
- OTA/reinício têm implementação HTTP, mas ainda não foram validados em equipamento físico.
- Valores de configuração armazenados no banco não comprovam efeito em um fluxo de transferência ainda não migrado. Não transportar pacotes binários obsoletos apenas porque existem no fonte.

## Validação executada nesta revisão

- Build: zero erros e zero avisos.
- 132 verificações de regras F2.
- 146 verificações SQL em esquema isolado, sem alterar cadastros reais; esquema temporário removido pelo teste.
- 26 verificações de runtime, parser USB, gateway HTTP simulado, confirmações, log, idiomas e planejamento.
- 86 verificações de autorização da árvore.
- DOM simulado: nove abas, seis subabas de perfis, envio tipado, confirmação, descarte de resposta obsoleta e inatividade.
- Inventário: 39 botões F2 classificados sem duplicação; menus: 100 entradas únicas/99 rotas.

**390 verificações de regras/SQL/runtime/autorização aprovadas, além dos testes de interface e menus.** Nenhum equipamento acessado, nenhuma porta COM aberta pelos testes, nenhum firmware enviado e nenhuma limpeza física executada. Não houve QA visual em navegador nesta revisão.

## Ordem sugerida para fechar a paridade

1. Unificar F8 com a seleção de conexão e estado Wi-Fi/USB.
2. Completar a leitura de série pelo RPC existente.
3. Migrar carga e descarga, incluindo validação, permissões e histórico SQL.
4. Migrar ações de tags e limpeza com confirmações explícitas e restrições de transporte do legado atual.
5. Validar ponta a ponta com equipamento e revisar traduções/compatibilidade de importação.
