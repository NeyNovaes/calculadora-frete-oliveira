# ADR-0004 — Google Maps via REST, sem mapa embutido

- **Status:** Aceito
- **Data:** 2026-12-04

## Contexto
O usuário quer digitar as cidades e obter a distância da melhor rota automaticamente. O mapa visual é desejável, mas não essencial. O app deve rodar no Windows 7.

## Decisão
- Usar **Places API (New) Autocomplete** e **Routes API (computeRoutes)** por **REST/JSON** com `HttpClient`.
- **Não embutir mapa** na janela. Um botão abre a rota no Google Maps do navegador (Google Maps URLs, gratuito).
- **Modo manual** sempre disponível (RN-09).
- Chave informada pelo usuário e guardada com DPAPI, nunca no código.

## Alternativas consideradas
- **Maps JavaScript API num WebView2:** WebView2 não roda no Windows 7.
- **Controle WebBrowser (IE11):** o Google não suporta mais o Internet Explorer.
- **OpenStreetMap / OSRM:** gratuito, mas sem pedágios no Brasil e com servidores públicos sem garantia. Fica como alternativa se o custo do Google virar problema.
- **Directions/Distance Matrix (legado):** o Google recomenda a Routes API para projetos novos.

## Consequências
- ✅ Funciona em qualquer Windows suportado; poucas linhas de código.
- ✅ Uso esperado dentro da cota gratuita.
- ⚠️ Sem mapa dentro da janela (compensado pelo botão do navegador).
- ⚠️ Chave em app desktop não aceita restrição por site; protegida por restrição de API, cotas e DPAPI.
