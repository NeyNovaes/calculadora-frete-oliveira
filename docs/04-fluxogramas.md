# 04 — Fluxogramas e Diagramas de Estado

## 1. Fluxo geral do usuário

```mermaid
flowchart TD
    A([Dois cliques no CalculadoraViagem.exe]) --> B{Primeira execução?}
    B -- Sim --> C[Assistente inicial:<br/>cidade-sede, preços padrão,<br/>chave Google opcional]
    C --> D[Frota atual pré-cadastrada<br/>marcada a conferir]
    B -- Não --> E[Carregar config.json]
    D --> F
    E --> F[Tela principal com valores padrão]
    F --> G[Informar origem e destino]
    G --> H{Rota automática<br/>disponível?}
    H -- Sim --> I[Google: distância, tempo, pedágio]
    H -- Não --> J[Digitar km manualmente]
    I --> K
    J --> K[Selecionar veículo]
    K --> K1{Veículo cadastrado?}
    K1 -- Não --> K2[+ Cadastrar veículo:<br/>nome, combustível, km por litro]
    K2 --> K
    K1 -- Sim --> L[Funcionários, dias, hotel,<br/>alimentação, horas extras, extras]
    L --> M[Cálculo automático<br/>a cada alteração]
    M --> N{Há alertas?}
    N -- Sim --> O[Mostrar alerta amarelo<br/>lotação ou veículo a conferir]
    N -- Não --> P
    O --> P[Resultado por categoria, total<br/>e preço sugerido ao cliente]
    P --> Q{O que fazer?}
    Q -- Exportar --> R[PDF / Imprimir / Copiar / WhatsApp]
    Q -- Comparar --> S[Duplicar como cenário B]
    Q -- Nova --> F
    S --> L
    R --> T([Fim])
```

## 2. Fluxo do cálculo (motor do Core)

```mermaid
flowchart TD
    A[/ParametrosViagem/] --> B{Entradas válidas?}
    B -- Não --> X[/Lista de erros por campo/]
    B -- Sim --> C["DistanciaTotal = 2 × km ida + km extras (RN-01)"]
    C --> D["Para cada veículo:<br/>km/L ida = vazio × (1 − perda × carga ida 70%) (RN-19)<br/>km/L volta = vazio × (1 − perda × carga volta 0%)<br/>litros = (ida + extras) ÷ km/L ida + volta ÷ km/L volta<br/>combustível += litros × preço (RN-02)<br/>desgaste += DistanciaTotal × R$/km (RN-08)"]
    D --> E["Pedágio = pedágio ida × fator × soma dos multiplicadores (RN-07)"]
    E --> F["Noites = informado ou dias − 1 (RN-03)<br/>Quartos = individual ou ⌈pessoas ÷ por quarto⌉ (RN-04)"]
    F --> G["Hospedagem = noites × quartos × diária (RN-05)"]
    G --> H["Alimentação = pessoas × dias × valor (RN-06)<br/>Horas extras = pessoas × horas × valor/h (RN-12)"]
    H --> I["Extras = estacionamento + outros"]
    I --> J["Arredondar cada categoria a 2 casas (RN-10)"]
    J --> K["Subtotal = soma das categorias"]
    K --> L["Contingência = subtotal × % (RN-11)"]
    L --> M["Total = subtotal + contingência (RN-15)"]
    M --> M2["Preço ao cliente = total × (1 + lucro %) (RN-16)"]
    M2 --> N["Indicadores: R$/km, R$/funcionário, R$/dia"]
    N --> O["Alertas: lotação (RN-13), veículo a conferir"]
    O --> P[/ResultadoCalculo/]
```

## 3. Fluxo da rota automática

```mermaid
flowchart TD
    A[Usuário digita na Origem] --> B{3 ou mais letras<br/>e pausa de 300 ms?}
    B -- Não --> A
    B -- Sim --> C{Chave Google<br/>configurada?}
    C -- Não --> M[Aviso: configure a chave<br/>ou use km manual]
    C -- Sim --> D[Places Autocomplete<br/>país = BR]
    D --> E[Lista de sugestões]
    E --> F[Usuário escolhe origem e destino]
    F --> G[Routes API computeRoutes<br/>DRIVE + pedágios]
    G --> H{Resposta OK<br/>em até 10 s?}
    H -- Sim --> I[Preenche km, tempo e pedágio<br/>libera Ver no Google Maps]
    H -- Sem rota --> J[Não há rota de carro]
    H -- Erro/timeout/sem internet --> K[Não foi possível calcular a rota]
    J --> L[Ativar modo km manual]
    K --> L
    M --> L
```

## 4. Estados da estimativa

```mermaid
stateDiagram-v2
    [*] --> Vazia: abrir / Nova (Ctrl+N)
    Vazia --> Incompleta: usuário começa a preencher
    Incompleta --> Incompleta: campo inválido ou faltando
    Incompleta --> BuscandoRota: origem e destino escolhidos
    BuscandoRota --> Incompleta: rota recebida
    BuscandoRota --> ModoManual: erro ou sem internet
    ModoManual --> Incompleta: km digitado
    Incompleta --> Calculada: todos os obrigatórios válidos
    Calculada --> Calculada: alteração recalcula na hora
    Calculada --> Incompleta: campo apagado ou inválido
    Calculada --> Exportada: PDF / copiar / WhatsApp
    Exportada --> Calculada: continuar editando
    Calculada --> Vazia: Nova
    Exportada --> Vazia: Nova
```

## 5. Ciclo de vida do aplicativo

```mermaid
stateDiagram-v2
    [*] --> Iniciando
    Iniciando --> VerificandoRuntime: .NET 4.8 presente?
    VerificandoRuntime --> ErroRuntime: ausente (Windows inicia aviso padrão)
    VerificandoRuntime --> CarregandoConfig
    CarregandoConfig --> ConfigPadrao: arquivo ausente ou corrompido (faz backup do corrompido)
    CarregandoConfig --> Pronto
    ConfigPadrao --> Pronto
    Pronto --> Salvando: alteração de veículo ou configuração
    Salvando --> Pronto
    Pronto --> Encerrando: fechar janela
    Encerrando --> [*]: salva posição/tamanho da janela
```
