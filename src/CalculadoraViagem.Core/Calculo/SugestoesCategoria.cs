using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core
{
    /// <summary>
    /// Valores sugeridos por categoria de veículo (RN-18; docs/05, seção 4).
    /// </summary>
    public sealed class SugestaoCategoria
    {
        public SugestaoCategoria(decimal desgastePorKm, decimal perdaRendimentoCargaMaxima, decimal multiplicadorPedagio)
        {
            DesgastePorKm = desgastePorKm;
            PerdaRendimentoCargaMaxima = perdaRendimentoCargaMaxima;
            MultiplicadorPedagio = multiplicadorPedagio;
        }

        public decimal DesgastePorKm { get; }

        public decimal PerdaRendimentoCargaMaxima { get; }

        public decimal MultiplicadorPedagio { get; }

        public static SugestaoCategoria Para(CategoriaVeiculo categoria)
        {
            switch (categoria)
            {
                case CategoriaVeiculo.Leve: return new SugestaoCategoria(0.25m, 10m, 1m);
                case CategoriaVeiculo.Picape: return new SugestaoCategoria(0.30m, 15m, 1m);
                case CategoriaVeiculo.Van: return new SugestaoCategoria(0.55m, 20m, 1m);
                default: return new SugestaoCategoria(0.95m, 30m, 2m);
            }
        }

        /// <summary>Preenche desgaste, perda com carga e multiplicador do veículo com a sugestão.</summary>
        public void AplicarEm(Veiculo veiculo)
        {
            veiculo.DesgastePorKm = DesgastePorKm;
            veiculo.PerdaRendimentoCargaMaxima = PerdaRendimentoCargaMaxima;
            veiculo.MultiplicadorPedagio = MultiplicadorPedagio;
        }
    }
}
