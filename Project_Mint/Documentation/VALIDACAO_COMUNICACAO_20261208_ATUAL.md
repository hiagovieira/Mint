# Comunicação — revalidação de 08/12/2026

## Correções desta rodada

- Identificação USB sem série física exige catálogo `LubrificationPoint` válido; JSON genérico não comprova conexão.
- Diagnóstico USB direto exige `result.Route` como lista, sem erro do módulo.
- HTTP distingue timeout de consulta somente leitura de resultado indeterminado de escrita. Endereços aparecem nos erros de conectividade.
- Interrupção de I/O HTTP gera erro estruturado, mantendo resultado indeterminado quando houver escrita.
- Classificação de leitura usa endpoints explícitos e métodos RPC `get`/`read`, não o verbo HTTP: comandos destrutivos legados também usam GET.
- Orientação da tela acompanha o transporte selecionado.
- Não foi introduzida repetição automática, troca de transporte ou limpeza automática.

## Testes

- Build .NET: sem erros/avisos.
- 208 verificações simuladas de comunicação e 63 de licenciamento aprovadas.
- Testes JavaScript de F8, identificação, monitor USB, calendário, aviso de licença e coletor aprovados.
- Teste físico direto: seis consultas USB aprovadas. Wi-Fi expirou.
- Teste físico usando `ModuleOperations`, `ModuleGateway` e `ModuleSerialGateway`: seis ações USB aprovadas em COM6/115200, entre 35 e 169 ms. Wi-Fi: timeout 504 em `192.168.25.71`.
- Evidências: `output/communication-validation/gateway-20261208-142935/summary.json` e `output/communication-validation/20261208-142619/summary.json`.

O Windows informou adaptador Wi-Fi desconectado; o vizinho ARP do endereço salvo estava `Unreachable`. A listagem de redes foi bloqueada pelo Windows por falta de permissão de localização. Não foram alteradas permissões, IP, rotas ou perfis de rede. A validação física Wi-Fi continua pendente de conectar o servidor à rede correta e confirmar o IP do equipamento.

Nenhuma carga, limpeza, reinicialização do equipamento ou atualização de firmware foi executada. A série continua indisponível na USB original 1.34: conexão válida não equivale a série verificada. Validação de envio e limpeza no equipamento não foi executada nesta rodada.

Reprodução em bancada (COM6 e IP fixos no modo explícito; configurações temporárias, somente leituras físicas):

```powershell
dotnet build web/Mint.Web.csproj --no-restore -o web/build-validation
dotnet run --project tests/ModuleOperations --no-restore -- --physical-readonly
```
