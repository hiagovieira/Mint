# Mapa 2D / 3D da execução de rota

O botão **3D** na barra do mapa ativa o MapLibre GL JS 6.21.0; **2D** volta ao Leaflet. O centro e o zoom são transferidos entre as duas visualizações. Arraste com o botão direito para girar/inclinar; no celular, use dois dedos. A bússola permite ajustar a orientação.

- Fundo em 2D e 3D: **Esri World Imagery (satélite/aerofotografia)**, com créditos Esri, Vantor, Earthstar Geographics e GIS User Community; prédios vetoriais: OpenFreeMap/OpenMapTiles; relevo real: Mapterhorn, sem exagero vertical. Imagens não são ao vivo, e a resolução/data variam conforme a região.
- Modo híbrido: camadas transparentes `Reference/World_Transportation` (ruas e nomes) e `Reference/World_Boundaries_and_Places` (lugares e limites), preservando os marcadores/percurso acima das referências. A cobertura e os nomes dependem do provedor; não equivalem ao catálogo de estabelecimentos do Google Maps. Serviços legados ainda disponíveis: a Esri anuncia encerramento de Transportation em março de 2028 e Boundaries and Places em dezembro de 2029; migrar as referências antes dessas datas ([cronograma oficial](https://www.esri.com/arcgis-blog/products/arcgis-living-atlas/announcements/sunsetting-legacy-basemaps)).
- Prédios dependem da cobertura e das alturas informadas na fonte. Não são imagens fotográficas nem um levantamento dos equipamentos.
- Mantém posição atual/última conhecida, margem de precisão, percurso recebido, seleção de outros telefones, centralização e enquadramento da frota.
- Só inicia o motor e as requisições 3D após o clique e a autorização exigida pela tela. Não solicita GPS no computador nem altera consentimento, coleta ou conclusão de pontos.
- MapLibre, CSS, licença e worker estão em `wwwroot/vendor/maplibre-gl-6.21.0`. O módulo é importado apenas ao ativar o 3D. Não precisa de chave de API.
- A CSP permite conexões apenas aos três provedores utilizados; scripts e workers continuam restritos à própria aplicação. Os provedores recebem pedidos da região exibida.
- Falha de importação/WebGL, perda de contexto ou timeout inicial restaura o mapa 2D. Erros de tiles são informados sem interromper o GPS. Voltar ao 2D, revogar acesso ou sair da tela libera mapa, workers e marcadores 3D.

**Após atualizar o código, reinicie o servidor** para aplicar a CSP e use Ctrl+F5 no navegador.

## Validação

```powershell
node web/tests/tracking_map3d.test.cjs
node web/tests/tracking_geo.test.cjs
node web/tests/tracking_execution.test.cjs
dotnet build web/Mint.Web.csproj -o "$env:TEMP/mint-map3d-build"
# Com playwright instalado/resolvido pelo Node:
node web/tests/tracking_map3d_visual.cjs
```

O teste visual inicia uma instância ASP.NET isolada em porta aleatória, com dados temporários e sem SQL. Usa posições sintéticas, a CSP real e tiles públicos; não compartilha localização física. Verifica desktop, celular, atualização durante 3D, retorno ao 2D e falha de importação. Imagens e log ficam no diretório temporário informado na saída.

Referências: [MapLibre — prédios](https://maplibre.org/maplibre-gl-js/docs/examples/display-buildings-in-3d/), [MapLibre — relevo](https://maplibre.org/maplibre-gl-js/docs/examples/3d-terrain/).
