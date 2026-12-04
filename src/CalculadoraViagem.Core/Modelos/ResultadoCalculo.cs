using System.Collections.Generic;

namespace CalculadoraViagem.Core.Modelos
{
    /// <summary>
    /// Resultado de uma estimativa. Valores em R$ já arredondados por categoria (RN-10);
    /// litros e km/L sem arredondamento (a interface formata).
    /// </summary>
    public sealed class ResultadoCalculo
    {
        public ResultadoCalculo()
        {
            Veiculos = new List<DetalheVeiculo>();
            Alertas = new List<string>();
        }

        public decimal DistanciaTotalKm { get; set; }

        public decimal Litros { get; set; }

        public decimal CargaIdaKg { get; set; }

        public int Noites { get; set; }

        public int Quartos { get; set; }

        public decimal Combustivel { get; set; }

        public decimal Pedagio { get; set; }

        public decimal Hospedagem { get; set; }

        public decimal Alimentacao { get; set; }

        public decimal HorasExtras { get; set; }

        public decimal Desgaste { get; set; }

        public decimal Extras { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Contingencia { get; set; }

        /// <summary>Custo total para a empresa (RN-15).</summary>
        public decimal Total { get; set; }

        /// <summary>Total + margem de lucro (RN-16).</summary>
        public decimal PrecoSugeridoCliente { get; set; }

        public decimal Lucro { get; set; }

        public decimal CustoPorKm { get; set; }

        public decimal CustoPorFuncionario { get; set; }

        public decimal CustoPorDia { get; set; }

        public IList<DetalheVeiculo> Veiculos { get; private set; }

        /// <summary>Avisos que não impedem o cálculo (RN-13, veículo a conferir).</summary>
        public IList<string> Alertas { get; private set; }
    }

    /// <summary>Consumo e custos de um veículo da estimativa.</summary>
    public sealed class DetalheVeiculo
    {
        public string Nome { get; set; }

        public decimal KmPorLitroIda { get; set; }

        public decimal KmPorLitroVolta { get; set; }

        public decimal Litros { get; set; }

        public decimal CargaIdaKg { get; set; }

        /// <summary>Custo do combustível sem arredondar (o arredondamento é da categoria inteira).</summary>
        public decimal CustoCombustivel { get; set; }
    }
}
