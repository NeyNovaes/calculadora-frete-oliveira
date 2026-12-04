using System;

namespace CalculadoraViagem.Core
{
    /// <summary>
    /// Único ponto de arredondamento monetário (RN-10, ADR-0005).
    /// </summary>
    public static class Arredondamento
    {
        /// <summary>Arredonda a 2 casas, meio para cima (0,005 → 0,01).</summary>
        public static decimal Moeda(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }
    }
}
