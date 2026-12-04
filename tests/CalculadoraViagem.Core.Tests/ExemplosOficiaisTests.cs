using System;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Exportacao;
using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    /// <summary>
    /// Os quatro exemplos de docs/05-regras-de-calculo.md, conferidos ao centavo
    /// (CT-03, CT-04, CT-09 a CT-13, CT-16, CT-33).
    /// </summary>
    public class ExemplosOficiaisTests
    {
        [Fact]
        public void CT29_exemplo1_gera_resumo_com_total_e_preco_ao_cliente()
        {
            var parametros = ExemplosOficiais.Exemplo1();
            parametros.Descricao = "Visita a clientes da região";
            var resultado = CalculadoraCustos.Calcular(parametros);
            var resumo = new ResumoTexto().Gerar(parametros, resultado,
                new DateTime(2026, 12, 4, 14, 32, 0), "Sede", "Destino", false);

            Assert.Contains("Data: 04/12/2026 14:32    Tipo: Vendas", resumo);
            Assert.Contains("Rota: Sede → Destino (ida e volta) · 600,0 km", resumo);
            Assert.Contains("Combustível", resumo);
            Assert.Contains("343,09", resumo);
            Assert.Contains("CUSTO TOTAL", resumo);
            Assert.Contains("1.236,28", resumo);
            Assert.Contains("Lucro", resumo);
            Assert.Contains("123,63", resumo);
            Assert.Contains("PREÇO AO CLIENTE", resumo);
            Assert.Contains("1.359,91", resumo);

            var cliente = new ResumoTexto().Gerar(parametros, resultado,
                new DateTime(2026, 12, 4, 14, 32, 0), "Sede", "Destino", true);
            Assert.DoesNotContain("Lucro", cliente);
            Assert.DoesNotContain("Combustível", cliente);
            Assert.DoesNotContain("CUSTO TOTAL", cliente);
            Assert.Contains("1.359,91", cliente);
        }

        [Fact]
        public void Exemplo1_vendas_sem_carga()
        {
            var r = CalculadoraCustos.Calcular(ExemplosOficiais.Exemplo1());

            Assert.Equal(600m, r.DistanciaTotalKm);
            Assert.Equal(54.5m, Math.Round(r.Litros, 1));
            Assert.Equal(1, r.Noites);
            Assert.Equal(1, r.Quartos);
            Assert.Equal(343.09m, r.Combustivel);
            Assert.Equal(50.80m, r.Pedagio);
            Assert.Equal(180.00m, r.Hospedagem);
            Assert.Equal(320.00m, r.Alimentacao);
            Assert.Equal(0.00m, r.HorasExtras);
            Assert.Equal(210.00m, r.Desgaste);
            Assert.Equal(20.00m, r.Extras);
            Assert.Equal(1123.89m, r.Subtotal);
            Assert.Equal(112.39m, r.Contingencia);
            Assert.Equal(1236.28m, r.Total);
            Assert.Equal(1359.91m, r.PrecoSugeridoCliente);
            Assert.Equal(123.63m, r.Lucro);
            Assert.Equal(2.06m, r.CustoPorKm);
            Assert.Equal(618.14m, r.CustoPorFuncionario);
            Assert.Equal(618.14m, r.CustoPorDia);
            Assert.Empty(r.Alertas);
        }

        [Fact]
        public void Exemplo2_caminhao_bate_volta_com_carga_na_ida()
        {
            var r = CalculadoraCustos.Calcular(ExemplosOficiais.Exemplo2());

            Assert.Equal(240m, r.DistanciaTotalKm);
            Assert.Equal(3.16m, r.Veiculos[0].KmPorLitroIda);
            Assert.Equal(4m, r.Veiculos[0].KmPorLitroVolta);
            Assert.Equal(68.0m, Math.Round(r.Litros, 1));
            Assert.Equal(0, r.Noites);
            Assert.Equal(411.25m, r.Combustivel);
            Assert.Equal(0.00m, r.Pedagio);
            Assert.Equal(0.00m, r.Hospedagem);
            Assert.Equal(60.00m, r.Alimentacao);
            Assert.Equal(216.00m, r.Desgaste);
            Assert.Equal(687.25m, r.Subtotal);
            Assert.Equal(34.36m, r.Contingencia);
            Assert.Equal(721.61m, r.Total);
            Assert.Equal(793.77m, r.PrecoSugeridoCliente);
            Assert.Equal(72.16m, r.Lucro);
            Assert.Equal(3.01m, r.CustoPorKm);
        }

        [Fact]
        public void Exemplo3_manutencao_dois_veiculos_dois_combustiveis()
        {
            var r = CalculadoraCustos.Calcular(ExemplosOficiais.Exemplo3());

            Assert.Equal(930m, r.DistanciaTotalKm);
            Assert.Equal(8.95m, r.Veiculos[0].KmPorLitroIda);
            Assert.Equal(7.44m, r.Veiculos[1].KmPorLitroIda);
            Assert.Equal(219.4m, Math.Round(r.Litros, 1));
            Assert.Equal(2, r.Noites);
            Assert.Equal(2, r.Quartos);
            Assert.Equal(1126.40m, r.Combustivel);
            Assert.Equal(72.00m, r.Pedagio);
            Assert.Equal(600.00m, r.Hospedagem);
            Assert.Equal(630.00m, r.Alimentacao);
            Assert.Equal(270.00m, r.HorasExtras);
            Assert.Equal(511.50m, r.Desgaste);
            Assert.Equal(45.00m, r.Extras);
            Assert.Equal(3254.90m, r.Subtotal);
            Assert.Equal(325.49m, r.Contingencia);
            Assert.Equal(3580.39m, r.Total);
            Assert.Equal(3938.43m, r.PrecoSugeridoCliente);
            Assert.Equal(358.04m, r.Lucro);
            Assert.Equal(3.85m, r.CustoPorKm);
            Assert.Equal(1193.46m, r.CustoPorFuncionario);
            Assert.Equal(1193.46m, r.CustoPorDia);
            Assert.Empty(r.Alertas); // 7 lugares para 3 pessoas
        }

        [Fact]
        public void Exemplo4_caminhao_15180_de_3_eixos_paga_pedagio_triplo()
        {
            var r = CalculadoraCustos.Calcular(ExemplosOficiais.Exemplo4());

            Assert.Equal(400m, r.DistanciaTotalKm);
            Assert.Equal(3.555m, r.Veiculos[0].KmPorLitroIda);
            Assert.Equal(4.5m, r.Veiculos[0].KmPorLitroVolta);
            Assert.Equal(100.7m, Math.Round(r.Litros, 1));
            Assert.Equal(6650m, r.CargaIdaKg); // 70% de 9.500 kg
            Assert.Equal(609.25m, r.Combustivel);
            Assert.Equal(73.80m, r.Pedagio);
            Assert.Equal(0.00m, r.Hospedagem);
            Assert.Equal(100.00m, r.Alimentacao);
            Assert.Equal(180.00m, r.HorasExtras);
            Assert.Equal(460.00m, r.Desgaste);
            Assert.Equal(1423.05m, r.Subtotal);
            Assert.Equal(142.31m, r.Contingencia);
            Assert.Equal(1565.36m, r.Total);
            Assert.Equal(1721.90m, r.PrecoSugeridoCliente);
            Assert.Equal(156.54m, r.Lucro);
            Assert.Equal(3.91m, r.CustoPorKm);
            Assert.Equal(782.68m, r.CustoPorFuncionario);
            Assert.Equal(1565.36m, r.CustoPorDia);
        }
    }
}
