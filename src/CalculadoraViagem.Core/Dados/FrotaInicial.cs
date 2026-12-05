using System.Collections.Generic;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Dados
{
    /// <summary>
    /// Veículos ilustrativos com valores estimados (docs/05, seção 5).
    /// Todos começam "a conferir" até o usuário revisar.
    /// </summary>
    public static class FrotaInicial
    {
        public static IList<Veiculo> Criar()
        {
            return new List<Veiculo>
            {
                Novo("Caminhão 3 eixos (exemplo)", CategoriaVeiculo.Caminhao3Eixos, Combustivel.Diesel, 4.5m, 9500m, 3),
                Novo("Van (exemplo)", CategoriaVeiculo.Van, Combustivel.Diesel, 9.0m, 1500m, 3),
                Novo("Picape A (exemplo)", CategoriaVeiculo.Picape, Combustivel.Gasolina, 12.0m, 650m, 2),
                Novo("Picape B (exemplo)", CategoriaVeiculo.Picape, Combustivel.Gasolina, 11.0m, 700m, 2),
                Novo("Veículo leve A (exemplo)", CategoriaVeiculo.Leve, Combustivel.Gasolina, 12.5m, 400m, 5),
                Novo("Veículo leve B (exemplo)", CategoriaVeiculo.Leve, Combustivel.Gasolina, 13.0m, 400m, 5)
            };
        }

        private static Veiculo Novo(string nome, CategoriaVeiculo categoria, Combustivel combustivel,
            decimal kmPorLitro, decimal capacidadeKg, int lugares)
        {
            var v = new Veiculo
            {
                Nome = nome,
                Categoria = categoria,
                Combustivel = combustivel,
                KmPorLitroVazio = kmPorLitro,
                CapacidadeCargaKg = capacidadeKg,
                Lugares = lugares,
                AConferir = true
            };
            SugestaoCategoria.Para(categoria).AplicarEm(v);
            return v;
        }
    }
}
