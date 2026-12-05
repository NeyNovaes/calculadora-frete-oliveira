using System;

namespace CalculadoraViagem.App.ViewModels
{
    public sealed class DiferencaCenario
    {
        public string Categoria { get; set; }
        public decimal ValorA { get; set; }
        public decimal ValorB { get; set; }
        public decimal Diferenca { get; set; }
        public decimal Percentual { get; set; }
    }
}
