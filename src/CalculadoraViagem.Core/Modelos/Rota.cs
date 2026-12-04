using System;

namespace CalculadoraViagem.Core.Modelos
{
    /// <summary>Melhor rota de carro entre origem e destino (só a ida; o cálculo dobra, RN-01).</summary>
    public sealed class Rota
    {
        public string Origem { get; set; }

        public string Destino { get; set; }

        public decimal DistanciaIdaKm { get; set; }

        public TimeSpan? DuracaoIda { get; set; }

        /// <summary>
        /// Pedágio da ida para carro, em R$. 0 = o Google não espera pedágio na rota;
        /// null = há pedágio, mas o Google não informou o valor.
        /// </summary>
        public decimal? PedagioIdaEstimado { get; set; }

        /// <summary>true quando a distância foi digitada pelo usuário (RN-09).</summary>
        public bool Manual { get; set; }
    }

    /// <summary>Sugestão de endereço/cidade do autocompletar.</summary>
    public sealed class SugestaoEndereco
    {
        public SugestaoEndereco(string placeId, string texto)
        {
            PlaceId = placeId;
            Texto = texto;
        }

        public string PlaceId { get; }

        public string Texto { get; }

        public override string ToString() => Texto;
    }
}
