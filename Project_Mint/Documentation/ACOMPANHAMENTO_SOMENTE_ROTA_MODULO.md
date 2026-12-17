# Rota em campo: somente pontos do modo rota do equipamento

O planejamento é o catálogo congelado de referência, não prova do que foi carregado no módulo. O acompanhamento SQL agora exibe a interseção dos UUIDs da rota física com esse catálogo, na ordem retornada pelo equipamento. Não inclui os demais pontos do planejamento nem todos os pontos do modo planta.

## Leitura e filtragem

- Consulta `getdatas.api?route`. Quando a API retorna caminhos, consulta o catálogo `getdatas.api` somente para resolver cada caminho completo único ao UUID correspondente.
- UUID e caminho completo são aceitos; sufixo, nome isolado ou caminho duplicado não identificam o ponto.
- Reconferência da rota antes/depois e da série física evita usar uma carga alterada durante a leitura ou outro equipamento.
- Cache de catálogo de até 5 segundos durante a coleta. A rota é atualizada também na abertura/consulta do painel pelo responsável ou telefone vinculado, sem iniciar coleta, compartilhar GPS ou fabricar atividade.
- O servidor usa o IP salvo na vinculação, não um alvo informado no pedido. Exige permissões, responsável/vínculo e fonte SQL. Telefone não pode consultar outro módulo usando o login compartilhado.
- O coletor direto do navegador faz a mesma resolução e reconfere a série. Os pacotes de coleta preservam `moduleRoute` na fila.
- Rotas vazias permanecem vazias. Antes da primeira leitura física, acompanhamentos SQL mostram espera, não presumem que todo o planejamento foi enviado.
- Se houver pontos físicos que não pertencem ao planejamento congelado, informa a quantidade não conciliada. Deve ser aberto o acompanhamento correspondente; não inventa vínculo de ponto/área.
- Em falhas de comunicação, conserva a última rota confirmada e seu horário; não volta automaticamente à lista inteira do planejamento. Isso não significa que a telemetria operacional esteja atualizada.

## Preservação

Planejamento e histórico originais ficam armazenados integralmente. O filtro é aplicado à visão, progresso, áreas, tempos e identificação do ponto atual. Registros fora da rota não concluem pontos visíveis. Nenhum comando de limpeza, carga ou alteração de firmware faz parte da conferência.

## Conferência física em 09/12/2026

Módulo 2606284 em 192.168.25.71:

- 4 pontos no planejamento congelado.
- **2 pontos na rota física**, ambos conciliados: **MACACO MEC/JACK DS EN (5)** e **MACACO MEC/JACK WS EN (6)**.
- DS SA e WS SA não são exibidos porque não estão nessa carga da rota do módulo.

Evidências: `output/communication-validation/loaded-route-20261209-124936Z/module-route.json`, cópia anterior do acompanhamento no mesmo diretório e resumo da validação. A conferência não corresponde a injeção física de graxa nem a novos registros de execução.

## Testes

232 verificações de operações de módulo, incluindo resolução de subconjunto, ordem, vazio, UUID repetido e caminho ambíguo; regressões do backend de acompanhamento incluindo preservação do histórico e troca de escopo; coletores de navegador, DOM, execução e simulação; 148 verificações HTTP isoladas. Testes de interface são DOM, não validação visual do navegador do operador.
