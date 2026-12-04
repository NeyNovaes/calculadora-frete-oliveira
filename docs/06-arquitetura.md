# 06 — Arquitetura

## 1. Visão geral

Aplicativo **desktop Windows**, distribuído como **um único `CalculadoraViagem.exe`**, com:

- **Interface:** WPF (XAML) no padrão **MVVM**;
- **Regras de negócio:** biblioteca `Core`, pura e testável;
- **Infraestrutura:** cliente HTTP do Google, persistência em JSON, exportação PDF;
- **Empacotamento:** Costura.Fody embute todas as DLLs dentro do `.exe`.

## 2. Stack e motivos

| Camada | Tecnologia | Por quê |
|---|---|---|
| Runtime | **.NET Framework 4.8** | Única opção .NET moderna que roda do Windows 7 SP1 ao 11; já vem no Windows 10 (1903+) e no 11 ([ADR-0002](adr/0002-plataforma-wpf-net48.md)) |
| Linguagem | C# 7.3 | Padrão do .NET Framework 4.8 |
| Interface | WPF + MVVM | Nativa, leve, boa para formulários; separa tela e lógica |
| MVVM | Base própria (`ObservableObject`, `RelayCommand`) | Sem dependência extra; geradores de código não funcionam em C# 7.3 ([ADR-0007](adr/0007-mvvm-base-propria-xunit.md)) |
| JSON | Newtonsoft.Json | Estável no .NET Framework |
| HTTP | `HttpClient` + TLS 1.2 forçado | Necessário para o Google no Windows 7 |
| Segredo | DPAPI (`ProtectedData`) | Criptografa a chave do Google por usuário do Windows, sem senha extra |
| PDF | PDFsharp-MigraDoc (versão com suporte a .NET Framework) | Gera PDF sem depender da impressora "Microsoft Print to PDF", que não existe no Windows 7 |
| Executável único | Costura.Fody | Embute as DLLs no `.exe` ([ADR-0003](adr/0003-executavel-unico-costura.md)) |
| Testes | xUnit (`Assert` padrão) | Padrão de mercado, roda no CI, sem licença comercial ([ADR-0007](adr/0007-mvvm-base-propria-xunit.md)) |
| CI | GitHub Actions (`windows-latest`) | Build, testes e `.exe` como artefato |

## 3. Diagrama de contexto (C4 nível 1)

```mermaid
flowchart LR
    U(["👤 Responsável<br/>Financeiro/Adm."])
    S["🖥️ Calculadora de Custos de Viagem<br/>(CalculadoraViagem.exe)"]
    G[("🌐 Google Maps Platform<br/>Places API + Routes API")]
    B["🌍 Navegador padrão<br/>(ver rota / WhatsApp)"]
    FS[("💾 Disco local<br/>%AppData%")]

    U -- "preenche viagem, lê resultado" --> S
    S -- "HTTPS: sugestões e rota" --> G
    S -- "abre links" --> B
    S -- "config.json, logs, PDF" --> FS
```

## 4. Contêineres e componentes (C4 níveis 2 e 3)

```mermaid
flowchart TB
    subgraph EXE["CalculadoraViagem.exe (um arquivo)"]
        direction TB
        subgraph APP["CalculadoraViagem.App (WPF)"]
            V["Views (XAML)<br/>MainWindow, VeiculoWindow,<br/>ConfiguracoesWindow, ResumoView"]
            VM["ViewModels<br/>MainViewModel, VeiculoViewModel,<br/>ConfiguracoesViewModel"]
            subgraph INFRA["Infraestrutura"]
                GS["GoogleRotaService"]
                CR["JsonConfigRepository"]
                SEC["DpapiSegredoService"]
                PDF["PdfExportService"]
                LOG["ArquivoLogger"]
            end
        end
        subgraph CORE["CalculadoraViagem.Core (regras)"]
            M["Modelos<br/>ParametrosViagem, Veiculo,<br/>ResultadoCalculo, Configuracao"]
            CALC["CalculadoraCustos"]
            VAL["ValidadorParametros"]
            ABS["Interfaces<br/>IRotaService, IConfigRepository,<br/>ISegredoService, IExportService"]
        end
    end

    V <-- "data binding" --> VM
    VM --> CALC
    VM --> VAL
    VM --> ABS
    GS -. implementa .-> ABS
    CR -. implementa .-> ABS
    SEC -. implementa .-> ABS
    PDF -. implementa .-> ABS
    CALC --> M
```

**Regra de dependência:** `App → Core`. O `Core` não conhece WPF, HTTP, disco nem relógio. Isso permite testar 100% das regras sem tela e sem internet.

## 5. Sequência — calcular rota e custo

```mermaid
sequenceDiagram
    actor U as Usuário
    participant V as MainWindow
    participant VM as MainViewModel
    participant R as GoogleRotaService
    participant G as Google APIs
    participant C as CalculadoraCustos

    U->>V: digita "Campin"
    V->>VM: Origem.Texto = "Campin"
    VM->>VM: espera 300 ms (debounce)
    VM->>R: SugerirAsync("Campin", sessão)
    R->>G: POST places:autocomplete
    G-->>R: sugestões
    R-->>VM: lista de sugestões
    U->>V: escolhe origem e destino
    VM->>R: CalcularRotaAsync(origemId, destinoId)
    R->>G: POST directions/v2:computeRoutes
    alt sucesso
        G-->>R: distância, duração, pedágio
        R-->>VM: Rota
        VM->>VM: DistanciaIdaKm = rota.Km
    else erro / timeout / sem internet
        R-->>VM: falha
        VM->>V: aviso + ativa modo km manual
    end
    VM->>C: Calcular(parametros)
    C-->>VM: ResultadoCalculo
    VM-->>V: atualiza painel de resultado
```

## 6. Estrutura de pastas

```
Calculadora de frete Oliveira/
├─ README.md · ROADMAP.md · CHANGELOG.md · CONTRIBUTING.md · CLAUDE.md
├─ docs/                       ← esta documentação
│  └─ adr/
├─ prompts/                    ← prompts reutilizáveis
├─ .github/workflows/ci.yml    ← (Fase 1)
├─ CalculadoraViagem.sln       ← (Fase 1)
├─ src/
│  ├─ CalculadoraViagem.Core/
│  │  ├─ Modelos/              ParametrosViagem, Veiculo, ResultadoCalculo, Configuracao, Combustivel, TipoViagem
│  │  ├─ Calculo/              CalculadoraCustos, Arredondamento
│  │  ├─ Validacao/            ValidadorParametros, ErroValidacao
│  │  └─ Abstracoes/           IRotaService, IConfigRepository, ISegredoService, IExportService
│  └─ CalculadoraViagem.App/
│     ├─ App.xaml(.cs)         ← inicialização, tratamento global de erros
│     ├─ Views/                MainWindow, VeiculoWindow, ConfiguracoesWindow
│     ├─ ViewModels/
│     ├─ Infraestrutura/       Google/, Persistencia/, Seguranca/, Exportacao/, Log/
│     ├─ Conversores/          moeda, km, visibilidade
│     ├─ Recursos/             estilos, cores, ícone
│     └─ FodyWeavers.xml       ← Costura
└─ tests/
   ├─ CalculadoraViagem.Core.Tests/
   └─ CalculadoraViagem.App.Tests/   ← ViewModels e serviços com dublês
```

## 7. Arquivos em tempo de execução

| Caminho | Conteúdo |
|---|---|
| `CalculadoraViagem.exe` | Qualquer pasta (área de trabalho, rede, pendrive) |
| `%AppData%\Oliveira\CalculadoraViagem\config.json` | Veículos e valores padrão |
| `%AppData%\Oliveira\CalculadoraViagem\segredo.bin` | Chave do Google criptografada (DPAPI) |
| `%AppData%\Oliveira\CalculadoraViagem\logs\AAAA-MM-DD.log` | Erros (mantém 30 dias) |
| `Documentos\Estimativas de Viagem\*.pdf` | PDFs exportados (pasta sugerida) |

> **Modo portátil (opcional):** se existir um arquivo `portable.flag` ao lado do `.exe`, os dados ficam numa pasta `dados\` ao lado dele.

## 8. Build e distribuição

```mermaid
flowchart LR
    A[git push / tag vX.Y.Z] --> B[GitHub Actions<br/>windows-latest]
    B --> C[restore + build Release]
    C --> D[testes xUnit]
    D --> E[Costura embute DLLs]
    E --> F[CalculadoraViagem.exe<br/>artefato do CI]
    F --> G[Release no GitHub<br/>ou pasta da rede]
```

- Versão gravada em `AssemblyVersion`/`FileVersion` a partir da tag.
- Assinatura digital do `.exe` (opcional, recomendada) reduz alertas do SmartScreen/antivírus.
- Plataforma `AnyCPU` (roda em 32 e 64 bits).

## 9. Tratamento de erros

| Situação | Comportamento |
|---|---|
| Campo inválido | Borda vermelha + mensagem no campo; resultado mostra "Preencha os campos destacados" |
| Falha do Google | Aviso não bloqueante; modo km manual |
| `config.json` corrompido | Renomeia para `config.corrompido-<data>.json`, carrega padrões e avisa |
| Exceção não tratada | `DispatcherUnhandledException` → log + mensagem amigável; o app não fecha sem aviso |

## 10. Riscos técnicos

| Risco | Mitigação |
|---|---|
| Windows 7 sem atualizações (TLS 1.2 / certificados raiz) | Forçar TLS 1.2; documentar as atualizações necessárias; testar numa VM Win7 na Fase 1 e na Fase 4 |
| Antivírus marcar `.exe` desconhecido | Assinatura digital; distribuir por canal interno |
| Bibliotecas abandonarem o .NET Framework | Fixar versões; poucas dependências |
| Mudança de preço/API do Google | Isolado em `GoogleRotaService`; modo manual sempre disponível |
