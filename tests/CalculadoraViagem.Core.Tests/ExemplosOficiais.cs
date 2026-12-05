using System.Collections.Generic;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Tests
{
    /// <summary>
    /// Entradas dos Exemplos 1 a 4 de docs/05-regras-de-calculo.md, seção 3.
    /// Se este arquivo e o documento divergirem, vale o documento.
    /// </summary>
    internal static class ExemplosOficiais
    {
        public static Veiculo Veiculo(string nome, CategoriaVeiculo categoria, Combustivel combustivel,
            decimal kmPorLitro, decimal perda, decimal desgaste, decimal multiplicador, int lugares, decimal capacidadeKg = 1000m)
        {
            return new Veiculo
            {
                Nome = nome,
                Categoria = categoria,
                Combustivel = combustivel,
                KmPorLitroVazio = kmPorLitro,
                PerdaRendimentoCargaMaxima = perda,
                DesgastePorKm = desgaste,
                MultiplicadorPedagio = multiplicador,
                Lugares = lugares,
                CapacidadeCargaKg = capacidadeKg
            };
        }

        /// <summary>Exemplo 1: vendas sem carga adicional (ida 0%), picape, 2 pessoas, 2 dias.</summary>
        public static ParametrosViagem Exemplo1()
        {
            return new ParametrosViagem
            {
                Tipo = TipoViagem.Vendas,
                DistanciaIdaKm = 300m,
                CargaIdaPercentual = 0m,
                CargaVoltaPercentual = 0m,
                Veiculos = { Veiculo("Picape de exemplo", CategoriaVeiculo.Picape, Combustivel.Gasolina, 11m, 15m, 0.35m, 1m, 2, 650m) },
                PrecoLitro = new Dictionary<Combustivel, decimal> { { Combustivel.Gasolina, 6.29m } },
                Funcionarios = 2,
                Dias = 2,
                TipoQuarto = TipoQuarto.Compartilhado,
                PessoasPorQuarto = 2,
                DiariaHotel = 180m,
                AlimentacaoPessoaDia = 80m,
                PedagioIdaCarro = 25.40m,
                Estacionamento = 20m,
                ContingenciaPercentual = 10m,
                MargemLucroPercentual = 10m
            };
        }

        /// <summary>Exemplo 2: entrega bate-volta de caminhão 3/4, sem pedágio.</summary>
        public static ParametrosViagem Exemplo2()
        {
            return new ParametrosViagem
            {
                Tipo = TipoViagem.Entrega,
                DistanciaIdaKm = 120m,
                CargaIdaPercentual = 70m,
                CargaVoltaPercentual = 0m,
                Veiculos = { Veiculo("Caminhão 3/4", CategoriaVeiculo.Caminhao2Eixos, Combustivel.Diesel, 4m, 30m, 0.90m, 2m, 3) },
                PrecoLitro = new Dictionary<Combustivel, decimal> { { Combustivel.Diesel, 6.05m } },
                Funcionarios = 1,
                Dias = 1,
                DiariaHotel = null, // 0 noites: hotel não exigido
                AlimentacaoPessoaDia = 60m,
                ContingenciaPercentual = 5m,
                MargemLucroPercentual = 10m
            };
        }

        /// <summary>Exemplo 3: manutenção, 3 técnicos, picape + veículo leve, 3 dias.</summary>
        public static ParametrosViagem Exemplo3()
        {
            return new ParametrosViagem
            {
                Tipo = TipoViagem.Manutencao,
                DistanciaIdaKm = 450m,
                KmExtras = 30m,
                CargaIdaPercentual = 70m,
                CargaVoltaPercentual = 0m,
                Veiculos =
                {
                    Veiculo("Picape de exemplo", CategoriaVeiculo.Picape, Combustivel.Gasolina, 10m, 15m, 0.30m, 1m, 2),
                    Veiculo("Veículo leve de exemplo", CategoriaVeiculo.Leve, Combustivel.Etanol, 8m, 10m, 0.25m, 1m, 5)
                },
                PrecoLitro = new Dictionary<Combustivel, decimal>
                {
                    { Combustivel.Gasolina, 6.29m },
                    { Combustivel.Etanol, 4.19m }
                },
                Funcionarios = 3,
                Dias = 3,
                TipoQuarto = TipoQuarto.Compartilhado,
                PessoasPorQuarto = 2,
                DiariaHotel = 150m,
                AlimentacaoPessoaDia = 70m,
                HorasExtrasPorFuncionario = 2m,
                ValorHoraExtra = 45m,
                PedagioIdaCarro = 18m,
                OutrosCustos = 45m,
                ContingenciaPercentual = 10m,
                MargemLucroPercentual = 10m
            };
        }

        /// <summary>Exemplo 4: entrega com caminhão de 3 eixos e pedágio (multiplicador 3).</summary>
        public static ParametrosViagem Exemplo4()
        {
            return new ParametrosViagem
            {
                Tipo = TipoViagem.Entrega,
                DistanciaIdaKm = 200m,
                CargaIdaPercentual = 70m,
                CargaVoltaPercentual = 0m,
                Veiculos = { Veiculo("Caminhão de exemplo", CategoriaVeiculo.Caminhao3Eixos, Combustivel.Diesel, 4.5m, 30m, 1.15m, 3m, 3, 9500m) },
                PrecoLitro = new Dictionary<Combustivel, decimal> { { Combustivel.Diesel, 6.05m } },
                Funcionarios = 2,
                Dias = 1,
                AlimentacaoPessoaDia = 50m,
                HorasExtrasPorFuncionario = 3m,
                ValorHoraExtra = 30m,
                PedagioIdaCarro = 12.30m,
                ContingenciaPercentual = 10m,
                MargemLucroPercentual = 10m
            };
        }
    }
}
