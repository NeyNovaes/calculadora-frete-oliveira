using System;

namespace CalculadoraViagem.Core.Modelos
{
    /// <summary>
    /// Veículo da frota (RF-10). Percentuais em pontos percentuais: 15 = 15%.
    /// </summary>
    public sealed class Veiculo
    {
        public Veiculo()
        {
            Id = Guid.NewGuid();
            Placa = string.Empty;
            MultiplicadorPedagio = 1m;
            Lugares = 2;
            Ativo = true;
        }

        public Guid Id { get; set; }

        public string Nome { get; set; }

        public string Placa { get; set; }

        public CategoriaVeiculo Categoria { get; set; }

        public Combustivel Combustivel { get; set; }

        /// <summary>Quantos km o veículo faz com 1 litro, vazio, em estrada.</summary>
        public decimal KmPorLitroVazio { get; set; }

        /// <summary>Carga útil máxima permitida pelo fabricante, em kg.</summary>
        public decimal CapacidadeCargaKg { get; set; }

        /// <summary>Quanto o km/L cai com a carga máxima, em % (RN-19).</summary>
        public decimal PerdaRendimentoCargaMaxima { get; set; }

        /// <summary>Custo de pneus, óleo, manutenção e depreciação por km (RN-08).</summary>
        public decimal DesgastePorKm { get; set; }

        /// <summary>Quantas vezes a tarifa de carro o veículo paga no pedágio (RN-07).</summary>
        public decimal MultiplicadorPedagio { get; set; }

        public int Lugares { get; set; }

        /// <summary>Veículo pré-cadastrado com valores estimados ainda não revisados pelo usuário.</summary>
        public bool AConferir { get; set; }

        public bool Ativo { get; set; }
    }
}
