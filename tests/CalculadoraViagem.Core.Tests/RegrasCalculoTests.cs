using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    /// <summary>Regras isoladas (RN-01 a RN-19) e casos de teste de docs/10, seção 2.</summary>
    public class RegrasCalculoTests
    {
        [Fact] // CT-01
        public void Distancia_e_sempre_ida_e_volta()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.KmExtras = 0m;
            Assert.Equal(600m, CalculadoraCustos.Calcular(p).DistanciaTotalKm);
        }

        [Fact] // CT-02
        public void Km_extras_somam_uma_vez_e_rodam_com_a_carga_da_ida()
        {
            var p = ExemplosOficiais.Exemplo2();
            p.KmExtras = 15m;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Equal(255m, r.DistanciaTotalKm);
            // (120 + 15) ÷ 3,16 + 120 ÷ 4
            Assert.Equal(135m / 3.16m + 30m, r.Litros);
        }

        [Fact] // CT-05
        public void Bate_volta_nao_tem_noite_nem_exige_hotel()
        {
            var p = ExemplosOficiais.Exemplo2();
            p.DiariaHotel = null;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Equal(0, r.Noites);
            Assert.Equal(0m, r.Hospedagem);
        }

        [Fact] // CT-06
        public void Noites_informadas_substituem_o_padrao()
        {
            var p = ExemplosOficiais.Exemplo3();
            p.NoitesInformadas = 3;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Equal(3, r.Noites);
            Assert.Equal(900m, r.Hospedagem); // 3 noites × 2 quartos × 150
        }

        [Theory] // CT-07, CT-08
        [InlineData(TipoQuarto.Compartilhado, 2, 3, 2)]
        [InlineData(TipoQuarto.Compartilhado, 2, 4, 2)]
        [InlineData(TipoQuarto.Compartilhado, 3, 4, 2)]
        [InlineData(TipoQuarto.Compartilhado, 1, 3, 3)]
        [InlineData(TipoQuarto.Individual, 2, 3, 3)]
        public void Quartos_conforme_tipo_e_pessoas_por_quarto(TipoQuarto tipo, int porQuarto, int pessoas, int esperado)
        {
            var p = new ParametrosViagem { TipoQuarto = tipo, PessoasPorQuarto = porQuarto, Funcionarios = pessoas };
            Assert.Equal(esperado, CalculadoraCustos.Quartos(p));
        }

        [Fact] // CT-10
        public void Pedagio_soma_os_multiplicadores_de_todos_os_veiculos()
        {
            var p = ExemplosOficiais.Exemplo3();
            p.Veiculos[1].MultiplicadorPedagio = 2m;
            Assert.Equal(108m, CalculadoraCustos.Calcular(p).Pedagio); // 18 × 2 × (1 + 2)
        }

        [Fact] // CT-14
        public void Arredonda_meio_centavo_para_cima()
        {
            Assert.Equal(0.01m, Arredondamento.Moeda(0.005m));
            Assert.Equal(112.39m, Arredondamento.Moeda(112.389m));
            Assert.Equal(131.85m, Arredondamento.Moeda(131.845m));
            Assert.Equal(2.67m, Arredondamento.Moeda(2.665m)); // banqueiro daria 2,66
        }

        [Fact] // CT-15
        public void Alerta_quando_ha_mais_funcionarios_que_lugares()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.Funcionarios = 4;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Contains("Há mais funcionários (4) do que lugares nos veículos (2).", r.Alertas);
        }

        [Fact]
        public void Alerta_quando_o_veiculo_ainda_esta_a_conferir()
        {
            var p = ExemplosOficiais.Exemplo4();
            p.Veiculos[0].AConferir = true;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Contains("Os dados do veículo caminhão de exemplo são estimativas. Confira em Veículos.", r.Alertas);
        }

        [Fact] // CT-34
        public void Consumo_cai_proporcionalmente_a_carga()
        {
            var vw = ExemplosOficiais.Exemplo4().Veiculos[0];

            Assert.Equal(4.5m, CalculadoraCustos.ConsumoComCarga(vw, 0m));
            Assert.Equal(3.555m, CalculadoraCustos.ConsumoComCarga(vw, 70m));
            Assert.Equal(3.15m, CalculadoraCustos.ConsumoComCarga(vw, 100m));
        }

        [Fact]
        public void Volta_carregada_tambem_reduz_o_consumo()
        {
            var p = ExemplosOficiais.Exemplo2();
            p.CargaVoltaPercentual = 50m;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Equal(3.4m, r.Veiculos[0].KmPorLitroVolta); // 4 × (1 − 0,30 × 0,50)
        }

        [Fact]
        public void Margem_de_lucro_zero_mantem_o_preco_igual_ao_custo()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.MargemLucroPercentual = 0m;
            var r = CalculadoraCustos.Calcular(p);

            Assert.Equal(r.Total, r.PrecoSugeridoCliente);
            Assert.Equal(0m, r.Lucro);
        }

        [Theory] // RN-19, 
        [InlineData(TipoViagem.Entrega, 70)]
        [InlineData(TipoViagem.Manutencao, 70)]
        [InlineData(TipoViagem.Outro, 70)]
        [InlineData(TipoViagem.Vendas, 40)]
        public void Carga_padrao_da_ida_depende_do_tipo_de_viagem(TipoViagem tipo, int esperado)
        {
            Assert.Equal(esperado, ValoresPadrao.CargaIda(tipo));
        }

        [Theory] // RN-18
        [InlineData(CategoriaVeiculo.Leve, "0.25", "10", "1")]
        [InlineData(CategoriaVeiculo.Picape, "0.30", "15", "1")]
        [InlineData(CategoriaVeiculo.Van, "0.55", "20", "1")]
        [InlineData(CategoriaVeiculo.Caminhao2Eixos, "0.95", "30", "2")]
        [InlineData(CategoriaVeiculo.Caminhao3Eixos, "1.15", "30", "3")]
        public void Sugestoes_por_categoria(CategoriaVeiculo categoria, string desgaste, string perda, string multiplicador)
        {
            var v = new Veiculo { Categoria = categoria };
            SugestaoCategoria.Para(categoria).AplicarEm(v);

            Assert.Equal(decimal.Parse(desgaste, System.Globalization.CultureInfo.InvariantCulture), v.DesgastePorKm);
            Assert.Equal(decimal.Parse(perda, System.Globalization.CultureInfo.InvariantCulture), v.PerdaRendimentoCargaMaxima);
            Assert.Equal(decimal.Parse(multiplicador, System.Globalization.CultureInfo.InvariantCulture), v.MultiplicadorPedagio);
        }

        [Fact]
        public void Parametros_novos_comecam_com_os_padroes_combinados()
        {
            var p = new ParametrosViagem();

            Assert.Equal(70m, p.CargaIdaPercentual);
            Assert.Equal(0m, p.CargaVoltaPercentual);
            Assert.Equal(10m, p.ContingenciaPercentual);
            Assert.Equal(10m, p.MargemLucroPercentual);
            Assert.Equal(2, p.PessoasPorQuarto);
            Assert.Null(p.DiariaHotel);            // : sem padrão
            Assert.Null(p.AlimentacaoPessoaDia);   // : sem padrão
        }
    }
}
