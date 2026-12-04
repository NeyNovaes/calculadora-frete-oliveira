# 08 — Integração com o Google Maps Platform

## 1. APIs usadas

| API | Uso | Chamada |
|---|---|---|
| **Places API (New) — Autocomplete** | Sugestões ao digitar origem/destino | `POST https://places.googleapis.com/v1/places:autocomplete` |
| **Routes API — Compute Routes** | Distância, duração e pedágio da melhor rota de carro | `POST https://routes.googleapis.com/directions/v2:computeRoutes` |
| **Google Maps URLs** (gratuito, sem chave) | Botão "Ver rota no Google Maps" no navegador | `https://www.google.com/maps/dir/?api=1&origin=…&destination=…&travelmode=driving` |

As chamadas são **REST com JSON**, feitas pelo `HttpClient` do .NET. Não há mapa embutido na janela: o componente moderno para isso (WebView2) não roda no Windows 7 ([ADR-0004](adr/0004-google-maps-rest.md)).

## 2. Exemplos de requisição

### Autocomplete

```http
POST https://places.googleapis.com/v1/places:autocomplete
Content-Type: application/json
X-Goog-Api-Key: <CHAVE>

{
  "input": "Campinas",
  "includedRegionCodes": ["br"],
  "languageCode": "pt-BR",
  "sessionToken": "<guid-da-sessao>"
}
```

Usa-se `suggestions[].placePrediction.placeId` e `.text.text`.

### Rota

```http
POST https://routes.googleapis.com/directions/v2:computeRoutes
Content-Type: application/json
X-Goog-Api-Key: <CHAVE>
X-Goog-FieldMask: routes.distanceMeters,routes.duration,routes.travelAdvisory.tollInfo

{
  "origin":      { "placeId": "<id-origem>" },
  "destination": { "placeId": "<id-destino>" },
  "travelMode": "DRIVE",
  "routingPreference": "TRAFFIC_UNAWARE",
  "extraComputations": ["TOLLS"],
  "languageCode": "pt-BR",
  "units": "METRIC"
}
```

- `distanceMeters ÷ 1000` → `DistanciaIdaKm`
- `duration` (ex.: `"20400s"`) → `DuracaoIda`
- `travelAdvisory.tollInfo.estimatedPrice[]` (moeda BRL, somando as praças) → `PedagioIdaEstimado`
  - sem `tollInfo`: o Google não espera pedágio → R$ 0,00;
  - `tollInfo` sem preço: há pedágio, mas o valor é desconhecido → o campo fica como o usuário digitou.

> ⚠️ **Pedágio:** a estimativa de pedágio do Google depende de cobertura por país/região e vale para **veículo de passeio** (o próprio Google avisa que pode diferir para veículos comerciais). Por isso cada veículo tem um multiplicador de pedágio (RN-07). **Validar na Fase 4** se as rotas brasileiras da empresa retornam o valor. Se não, o campo continua manual. Para caminhões, sempre conferir à mão.

> 💡 **Economia:** se o pedágio não vier para o Brasil, retirar `extraComputations` e o `tollInfo` do FieldMask. Isso mantém a chamada no nível de preço mais barato.

## 3. Chave da API: criação e proteção

1. Criar um projeto no [Google Cloud Console](https://console.cloud.google.com/) com faturamento ativo.
2. Ativar **Places API (New)** e **Routes API**.
3. Criar uma chave de API e **restringi-la**:
   - **Restrição de API:** somente Places API (New) e Routes API;
   - **Cotas diárias:** 30 rotas e 300 sugestões por dia (mantém o uso dentro da cota gratuita; ver seção 4);
   - **Alerta de orçamento** no faturamento (R$ 10/mês).
4. No programa: **Configurações → Chave do Google** → colar → Testar → Salvar.

| Regra | Detalhe |
|---|---|
| Nunca no código | A chave não vai para o repositório nem para dentro do `.exe` |
| Armazenamento | `segredo.bin` criptografado com DPAPI (escopo do usuário do Windows) |
| Exportação de configurações | Não inclui a chave |
| Limitação | Num app desktop a chave não tem restrição por site/IP. A proteção vem da restrição de API, das cotas e de cada PC ter a chave configurada localmente. Na Fase 8 as chamadas podem passar por um servidor da empresa |

## 4. Custos

Desde março de 2025 o Google cobra por **SKU** (tipo de chamada), e cada SKU tem uma **cota gratuita mensal**. O antigo crédito de US$ 200/mês acabou. Valores da tabela oficial consultada em 04/12/2026, em dólar:

| Chamada do programa | SKU cobrado | Grátis por mês | Depois da cota (por 1.000 chamadas) |
|---|---|---|---|
| Rota **com pedágio** (`extraComputations: TOLLS`) | Compute Routes **Enterprise** | **1.000** | US$ 15,00 |
| Rota **sem pedágio** | Compute Routes Essentials | 10.000 | US$ 5,00 |
| Sugestões de endereço | Places Autocomplete Requests | cota própria (conferir) | cobrado por chamada |
| Botão "Ver no Google Maps" | Maps URLs | ilimitado | grátis |

> Pedir o pedágio coloca a chamada no SKU mais caro (Enterprise). O Google cobra **um único SKU por chamada**, o do recurso mais caro pedido.

### Quanto a Oliveira vai gastar

| Cenário | Rotas/mês | Sugestões/mês | Custo |
|---|---|---|---|
| Uso esperado (~10 estimativas por dia útil) | ~220 | ~2.000 | **R$ 0,00** (dentro da cota) |
| Uso intenso | 1.000 | ~9.000 | **R$ 0,00** (no limite da cota de rotas com pedágio) |
| Acima da cota (ex.: 1.500 rotas com pedágio) | 1.500 | — | 500 × US$ 0,015 = **US$ 7,50** (~R$ 40) |

### Travas para nunca pagar (configurar no Google Cloud)

1. **Cota diária da Routes API: 30 rotas/dia** (≈ 900/mês, abaixo das 1.000 grátis). Ao passar disso, o Google recusa a chamada e o programa cai no **modo manual**, sem cobrança.
2. **Cota diária da Places API: 300 sugestões/dia.**
3. **Alerta de orçamento** de R$ 10/mês no faturamento, para avisar por e-mail se algo escapar.

> ⚠️ O Google exige um **cartão de crédito** no faturamento mesmo para uso gratuito. Com as cotas acima, a cobrança fica em R$ 0,00.
>
> Conferir a tabela vigente antes da Fase 4: <https://developers.google.com/maps/billing-and-pricing/pricing>. Os preços não ficam fixos no código.

**Boas práticas de economia (já previstas no código):**

- Sugestões só com 3 ou mais letras e após 300 ms sem digitar (debounce);
- `sessionToken` nas sugestões;
- Cache das rotas da sessão (mesma origem e destino não geram nova chamada);
- FieldMask mínimo;
- Se o Google **não** retornar pedágio para as rotas brasileiras da empresa (validar na Fase 4), remover `TOLLS` da chamada. Ela cai para o SKU Essentials (10.000 grátis/mês) e o pedágio passa a ser digitado.

## 5. Erros e queda para o modo manual

| Situação | Detecção | Mensagem ao usuário | Ação |
|---|---|---|---|
| Sem chave | chave vazia | "Rota automática desativada. Configure a chave do Google ou digite a distância." | Modo manual |
| Sem internet | `HttpRequestException` | "Sem conexão. Digite a distância manualmente." | Modo manual |
| Tempo esgotado | > 10 s | "O Google demorou para responder." | Modo manual + botão Tentar de novo |
| Chave inválida/negada | HTTP 400/403 | "Chave do Google inválida ou sem permissão." | Link para Configurações |
| Cota excedida | HTTP 429 | "Limite diário de consultas atingido." | Modo manual |
| Sem rota | `routes` vazio | "Não há rota de carro entre estes locais." | Modo manual |

Em todos os casos o programa **nunca trava nem fecha**, e o erro técnico vai para o log.

## 6. Windows 7

- Forçar TLS 1.2 na inicialização: `ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;`
- O Windows 7 precisa estar atualizado (SP1 + atualizações de certificados raiz) para confiar nos certificados do Google. Se a conexão falhar por certificado, o programa mostra uma mensagem específica e segue no modo manual.
