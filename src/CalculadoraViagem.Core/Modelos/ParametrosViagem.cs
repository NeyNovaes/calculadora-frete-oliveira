using System.Collections.Generic;

namespace CalculadoraViagem.Core.Modelos
{
    /// <summary>
    /// Entradas de uma estimativa (docs/05-regras-de-calculo.md, seção 1).
    /// Percentuais em pontos percentuais: 70 = 70%. A viagem é sempre de ida e volta (RN-01).
    /// </summary>
    public sealed class ParametrosViagem
    {
        public ParametrosViagem()
        {
            Descricao = string.Empty;
            Veiculos = new List<Veiculo>();
            PrecoLitro = new Dictionary<Combustivel, decimal>();
            Funcionarios = 1;
            Dias = 1;
            TipoQuarto = TipoQuarto.Compartilhado;
            PessoasPorQuarto = ValoresPadrao.PessoasPorQuarto;
            CargaIdaPercentual = ValoresPadrao.CargaIda(TipoViagem.Entrega);
            CargaVoltaPercentual = ValoresPadrao.CargaVolta;
            ContingenciaPercentual = ValoresPadrao.Contingencia;
            MargemLucroPercentual = ValoresPadrao.MargemLucro;
        }

        public TipoViagem Tipo { get; set; }

        public string Descricao { get; set; }

        /// <summary>Distância de ida da rota, em km. A volta é igual.</summary>
        public decimal DistanciaIdaKm { get; set; }

        /// <summary>Km rodados no destino, com a carga da ida.</summary>
        public decimal KmExtras { get; set; }

        public decimal CargaIdaPercentual { get; set; }

        public decimal CargaVoltaPercentual { get; set; }

        public IList<Veiculo> Veiculos { get; set; }

        /// <summary>Preço do litro por combustível, em R$.</summary>
        public IDictionary<Combustivel, decimal> PrecoLitro { get; set; }

        public int Funcionarios { get; set; }

        public int Dias { get; set; }

        /// <summary>Noites informadas pelo usuário; null usa o padrão dias − 1 (RN-03).</summary>
        public int? NoitesInformadas { get; set; }

        public TipoQuarto TipoQuarto { get; set; }

        public int PessoasPorQuarto { get; set; }

        /// <summary>Diária por quarto. Sem valor padrão; obrigatória quando há noites (RN-17).</summary>
        public decimal? DiariaHotel { get; set; }

        /// <summary>Alimentação por pessoa por dia. Sem valor padrão; obrigatória, aceita 0 (RN-17).</summary>
        public decimal? AlimentacaoPessoaDia { get; set; }

        /// <summary>Horas extras estimadas por funcionário na viagem toda (RN-12).</summary>
        public decimal HorasExtrasPorFuncionario { get; set; }

        public decimal ValorHoraExtra { get; set; }

        /// <summary>Pedágio da ida para carro de passeio (valor do Google ou digitado).</summary>
        public decimal PedagioIdaCarro { get; set; }

        public decimal Estacionamento { get; set; }

        public decimal OutrosCustos { get; set; }

        public decimal ContingenciaPercentual { get; set; }

        public decimal MargemLucroPercentual { get; set; }
    }
}
