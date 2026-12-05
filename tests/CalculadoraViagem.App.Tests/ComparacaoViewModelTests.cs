using System;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core;
using CalculadoraViagem.Core.Modelos;
using System.Collections.Generic;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class ComparacaoViewModelTests
    {
        [Fact]
        public void Exemplo3_contra_so_picape_mostra_diferencas()
        {
            var parametrosComVeiculoLeve = Exemplo3();
            var comVeiculoLeve = CalculadoraCustos.Calcular(parametrosComVeiculoLeve);
            var parametrosPicape = Exemplo3();
            parametrosPicape.Veiculos.RemoveAt(1);
            var soPicape = CalculadoraCustos.Calcular(parametrosPicape);

            var vm = new ComparacaoViewModel(
                new CenarioEstimativa("Picape + veículo leve", parametrosComVeiculoLeve, comVeiculoLeve),
                new CenarioEstimativa("Só picape", parametrosPicape, soPicape),
                () => null, () => { }, () => { });

            Assert.True(vm.TemComparacao);
            Assert.Equal("Picape + veículo leve", vm.RotuloA);
            Assert.Equal("Só picape", vm.RotuloB);
            Assert.Contains(vm.Linhas, l => l.Categoria == "CUSTO TOTAL");
            Assert.Contains(vm.Linhas, l => l.Categoria == "PREÇO AO CLIENTE");

            var total = vm.Linhas[9];
            var preco = vm.Linhas[11];
            Assert.Equal(soPicape.Total - comVeiculoLeve.Total, total.Diferenca);
            Assert.Equal(soPicape.PrecoSugeridoCliente - comVeiculoLeve.PrecoSugeridoCliente, preco.Diferenca);
        }

        private static ParametrosViagem Exemplo3()
        {
            var p = new ParametrosViagem
            {
                Tipo = TipoViagem.Manutencao,
                DistanciaIdaKm = 450m,
                KmExtras = 30m,
                CargaIdaPercentual = 70m,
                CargaVoltaPercentual = 0m,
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
            p.Veiculos.Add(new Veiculo
            {
                Nome = "Picape de exemplo", Categoria = CategoriaVeiculo.Picape, Combustivel = Combustivel.Gasolina,
                KmPorLitroVazio = 10m, CapacidadeCargaKg = 1000m, PerdaRendimentoCargaMaxima = 15m,
                DesgastePorKm = 0.30m, MultiplicadorPedagio = 1m, Lugares = 2
            });
            p.Veiculos.Add(new Veiculo
            {
                Nome = "Veículo leve de exemplo", Categoria = CategoriaVeiculo.Leve, Combustivel = Combustivel.Etanol,
                KmPorLitroVazio = 8m, CapacidadeCargaKg = 1000m, PerdaRendimentoCargaMaxima = 10m,
                DesgastePorKm = 0.25m, MultiplicadorPedagio = 1m, Lugares = 5
            });
            p.PrecoLitro[Combustivel.Gasolina] = 6.29m;
            p.PrecoLitro[Combustivel.Etanol] = 4.19m;
            return p;
        }
    }
}
