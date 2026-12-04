# 07 — Modelo de Dados

## 1. Diagrama de classes (Core)

```mermaid
classDiagram
    direction LR

    class Combustivel {
        <<enumeration>>
        Gasolina
        Etanol
        Diesel
    }
    class TipoViagem {
        <<enumeration>>
        Entrega
        Manutencao
        Vendas
        Outro
    }
    class CategoriaVeiculo {
        <<enumeration>>
        Leve
        Picape
        Van
        Caminhao2Eixos
        Caminhao3Eixos
    }
    class TipoQuarto {
        <<enumeration>>
        Individual
        Compartilhado
    }

    class Veiculo {
        +Guid Id
        +string Nome
        +string Placa
        +CategoriaVeiculo Categoria
        +Combustivel Combustivel
        +decimal KmPorLitroVazio
        +decimal CapacidadeCargaKg
        +decimal PerdaRendimentoCargaMaxima
        +decimal DesgastePorKm
        +decimal MultiplicadorPedagio
        +int Lugares
        +bool AConferir
        +bool Ativo
    }

    class Rota {
        +string Origem
        +string Destino
        +decimal DistanciaIdaKm
        +TimeSpan? DuracaoIda
        +decimal? PedagioIdaEstimado
        +bool Manual
    }

    class ParametrosViagem {
        +TipoViagem Tipo
        +string Descricao
        +decimal DistanciaIdaKm
        +decimal CargaIdaPercentual
        +decimal CargaVoltaPercentual
        +decimal KmExtras
        +List~Veiculo~ Veiculos
        +PrecosCombustivel PrecoLitro
        +int Funcionarios
        +int Dias
        +int? NoitesInformadas
        +TipoQuarto TipoQuarto
        +int PessoasPorQuarto
        +decimal? DiariaHotel
        +decimal? AlimentacaoPessoaDia
        +decimal HorasExtrasPorFuncionario
        +decimal ValorHoraExtra
        +decimal PedagioIdaCarro
        +decimal Estacionamento
        +decimal OutrosCustos
        +decimal ContingenciaPercentual
        +decimal MargemLucroPercentual
    }

    class ResultadoCalculo {
        +decimal DistanciaTotalKm
        +decimal Litros
        +decimal CargaIdaKg
        +int Noites
        +int Quartos
        +decimal Combustivel
        +decimal Pedagio
        +decimal Hospedagem
        +decimal Alimentacao
        +decimal HorasExtras
        +decimal Desgaste
        +decimal Extras
        +decimal Subtotal
        +decimal Contingencia
        +decimal Total
        +decimal PrecoSugeridoCliente
        +decimal Lucro
        +decimal CustoPorKm
        +decimal CustoPorFuncionario
        +decimal CustoPorDia
        +List~DetalheVeiculo~ Veiculos
        +List~string~ Alertas
    }

    class DetalheVeiculo {
        +string Nome
        +decimal KmPorLitroIda
        +decimal KmPorLitroVolta
        +decimal Litros
        +decimal CargaIdaKg
        +decimal CustoCombustivel
    }
    ResultadoCalculo "1" --> "1..*" DetalheVeiculo

    class Configuracao {
        +int VersaoEsquema
        +string CidadeSede
        +PrecosCombustivel PrecoLitroPadrao
        +decimal ValorHoraExtraPadrao
        +int PessoasPorQuartoPadrao
        +decimal ContingenciaPadrao
        +decimal MargemLucroPadrao
        +decimal CargaIdaPadrao
        +decimal CargaIdaPadraoVendas
        +decimal CargaVoltaPadrao
        +List~Veiculo~ Veiculos
        +PosicaoJanela Janela
    }

    class CalculadoraCustos {
        <<static>>
        +ResultadoCalculo Calcular(ParametrosViagem p)
        +decimal ConsumoComCarga(Veiculo v, decimal carga)
        +int Noites(ParametrosViagem p)
        +int Quartos(ParametrosViagem p)
    }
    class ValidadorParametros {
        +IList~ErroValidacao~ Validar(ParametrosViagem p)
    }
    class ErroValidacao {
        +string Campo
        +string Mensagem
    }

    Rota ..> ParametrosViagem : preenche DistanciaIdaKm (Fase 4)
    ParametrosViagem "1" --> "1..*" Veiculo
    ParametrosViagem --> TipoViagem
    ParametrosViagem --> TipoQuarto
    Veiculo --> Combustivel
    Veiculo --> CategoriaVeiculo
    Configuracao "1" --> "0..*" Veiculo
    CalculadoraCustos ..> ParametrosViagem : usa
    CalculadoraCustos ..> ResultadoCalculo : cria
    ValidadorParametros ..> ErroValidacao : cria
```

## 2. Interfaces (portas do Core)

```csharp
public interface IRotaService
{
    Task<IList<SugestaoEndereco>> SugerirAsync(string texto, string tokenSessao, CancellationToken ct);
    Task<Rota> CalcularRotaAsync(string origemPlaceId, string destinoPlaceId, CancellationToken ct);
}

public interface IConfigRepository
{
    Configuracao Carregar();
    void Salvar(Configuracao config);
}

public interface ISegredoService
{
    string LerChaveGoogle();          // null se não houver
    void SalvarChaveGoogle(string chave);
}

public interface IExportService
{
    string Gerar(ParametrosViagem p, ResultadoCalculo r, DateTime data,
        string origem, string destino, bool versaoCliente);
    void ExportarPdf(ParametrosViagem p, ResultadoCalculo r, DateTime data,
        string origem, string destino, bool versaoCliente, string caminho);
}
```

## 3. Arquivo `config.json` (exemplo)

```json
{
  "versaoEsquema": 1,
  "cidadeSede": "Cidade da sede, UF",
  "precoLitroPadrao": { "Gasolina": 6.29, "Etanol": 4.19, "Diesel": 6.05 },
  "valorHoraExtraPadrao": 0.00,
  "pessoasPorQuartoPadrao": 2,
  "contingenciaPadrao": 10,
  "margemLucroPadrao": 10,
  "cargaIdaPadrao": 70,
  "cargaIdaPadraoVendas": 40,
  "cargaVoltaPadrao": 0,
  "veiculos": [
    {
      "id": "6f1c…",
      "nome": "Fiat Strada 2025",
      "placa": "",
      "categoria": "Picape",
      "combustivel": "Gasolina",
      "kmPorLitroVazio": 12.0,
      "capacidadeCargaKg": 650,
      "perdaRendimentoCargaMaxima": 15,
      "desgastePorKm": 0.30,
      "multiplicadorPedagio": 1,
      "lugares": 2,
      "aConferir": true,
      "ativo": true
    }
  ],
  "janela": { "left": 200, "top": 120, "width": 880, "height": 620 }
}
```

- Hotel e alimentação **não** têm valor padrão (resposta P6): começam vazios a cada estimativa.
- `aConferir = true` nos veículos pré-cadastrados até o usuário revisá-los.
- `versaoEsquema` permite migrar o arquivo quando novos campos forem criados.
- Gravação segura: escreve em `config.tmp` e depois substitui `config.json` (não corrompe se faltar energia).
- A chave do Google **não** fica neste arquivo (fica em `segredo.bin`, criptografada).

## 4. Futuro — histórico (Fase 7, SQLite)

```mermaid
erDiagram
    VEICULO ||--o{ ESTIMATIVA_VEICULO : "usado em"
    ESTIMATIVA ||--|{ ESTIMATIVA_VEICULO : "tem"
    ESTIMATIVA ||--o| CUSTO_REALIZADO : "comparada com"

    VEICULO {
        text id PK
        text nome
        text placa
        text combustivel
        real km_por_litro_vazio
        real capacidade_carga_kg
        real perda_rendimento_carga
        real desgaste_por_km
        int lugares
    }
    ESTIMATIVA {
        text id PK
        text criada_em
        text tipo
        text descricao
        text origem
        text destino
        real distancia_total_km
        real carga_ida_pct
        real carga_volta_pct
        int funcionarios
        int dias
        text parametros_json
        real total
    }
    ESTIMATIVA_VEICULO {
        text estimativa_id FK
        text veiculo_id FK
        real km_por_litro_na_data
        real preco_litro_na_data
    }
    CUSTO_REALIZADO {
        text estimativa_id FK
        real combustivel
        real pedagio
        real hospedagem
        real alimentacao
        real outros
        real total
        text observacao
    }
```
