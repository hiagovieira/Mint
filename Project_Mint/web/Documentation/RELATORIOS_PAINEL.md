# Painel de Relatórios

Acesso: **Relatórios / F4**, relatório mensal, de consumo ou de anomalias; também `#reports`. A rota planejada, calibrações e o leitor detalhado `#module-reports` permanecem separados.

## Dados e significado

- Endpoint autenticado: `GET /api/module/reports/dashboard?start=AAAA-MM-DD&end=AAAA-MM-DD`; exige o direito legado `RappConsult`.
- Fonte SQL: `HISTORY_REPORT` + `HISTORY`, com nomes de área/linha (`MACHINERY`), equipamento (`COMPONENTS`), ponto, lubrificante e erro. Somente SELECT, em transação consistente. Não consulta equipamento.
- Datas delimitam **data da descarga** (`HISTORY_REPORT.DateReport`), inclusive o dia final. Evolução e frequência usam a data de execução (`HISTORY.LubrifiantDate`), que pode diferir da descarga.
- Execuções: `Type=0` (normal) ou `Type=1` (anomalia); desconhecidos (`2`) e esquecidos/não realizados (`3`) não entram no consumo executado. Valores ausentes, negativos ou sem unidade não são tratados como zero.
- Total previsto: `NbrTotPoint` das descargas completas, não total da agenda nem quantidade de pontos únicos. Filtros por cadastro removem o denominador previsto, pois o histórico não registra o plano original desse recorte.
- Quantidades são separadas por unidade; as barras de consumo têm escala independente por unidade. **A unidade vem do cadastro atual do ponto**, pois o histórico legado não preserva essa informação. Não há conversão automática de volume em massa nem estimativa financeira.
- Gráficos: status, ranking de anomalias, distribuição por equipamento, frequência diária, consumo por lubrificante/unidade e comparação por mês/unidade.
- Limites: período de até 366 dias, 2.000 descargas e 20.000 registros. Excesso ou identificadores ambíguos retornam erro, sem gráficos parciais. Tabela mostra os primeiros 100 registros, Excel inclui todos do recorte.
- Fonte local não apresenta dados fictícios: informa indisponibilidade. A consulta real depende da conexão SQL configurada; a validação automatizada não substitui homologação com a base real.

## Exportação e impressão

**PDF / imprimir** abre a impressão do navegador; selecione Salvar como PDF. Layout próprio sem menus, com filtros e cabeçalhos. **Exportar Excel** gera `.xlsx` OOXML sem dependência externa, com filtros, observações e registros filtrados. Campos textuais são células de texto, nunca fórmulas. Alterar datas invalida indicadores/exportações até atualizar o painel.

## Validação

```powershell
node web/tests/reports_dashboard.test.cjs
node web/tests/menus_web.test.cjs
node web/tests/module_web.test.cjs
dotnet build web/Mint.Web.csproj -o "$env:TEMP/mint-reports-build"
# Com playwright resolvido no Node:
node web/tests/reports_visual.cjs
```

O teste visual usa aplicação autenticada isolada, posições de dados sintéticas interceptadas somente no teste, sem SQL nem escrita em produção. Verifica indisponibilidade local real, validação de datas e autenticação, navegação, filtros, Excel, impressão/PDF, desktop, celular e erros sem gráficos obsoletos. Evidências ficam no diretório temporário indicado na saída.

Reinicie a aplicação para carregar o endpoint novo e atualize o navegador com Ctrl+F5. Para dados reais, inicie com `./web/iniciar-web.ps1 -Banco` e selecione SQL Server.
