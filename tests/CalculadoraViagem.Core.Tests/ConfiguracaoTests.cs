using System.Linq;
using CalculadoraViagem.Core.Dados;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;
using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    public class ConfiguracaoTests
    {
        [Fact] // CT-35
        public void Primeira_execucao_traz_a_frota_atual_a_conferir()
        {
            var c = Configuracao.Padrao();

            Assert.Equal(6, c.Veiculos.Count);
            Assert.All(c.Veiculos, v => Assert.True(v.AConferir));
            Assert.All(c.Veiculos, v => Assert.Empty(ValidadorParametros.ValidarVeiculo(v)));
            Assert.Equal(6, c.Veiculos.Select(v => v.Id).Distinct().Count());
        }

        [Fact]
        public void Frota_inicial_segue_a_tabela_do_docs_05()
        {
            var vw = FrotaInicial.Criar().Single(v => v.Nome == "Caminhão VW 15.180");
            var sprinter = FrotaInicial.Criar().Single(v => v.Nome == "Mercedes Sprinter 315");

            Assert.Equal(4.5m, vw.KmPorLitroVazio);
            Assert.Equal(9500m, vw.CapacidadeCargaKg);
            Assert.Equal(CategoriaVeiculo.Caminhao3Eixos, vw.Categoria); // 1 eixo dianteiro + 2 traseiros
            Assert.Equal(3m, vw.MultiplicadorPedagio);
            Assert.Equal(1.15m, vw.DesgastePorKm);
            Assert.Equal(30m, vw.PerdaRendimentoCargaMaxima);
            Assert.Equal(1m, sprinter.MultiplicadorPedagio); // P13: rodagem simples
        }

        [Fact]
        public void Padroes_combinados_com_o_usuario()
        {
            var c = new Configuracao();

            Assert.Equal(70m, c.CargaIda(TipoViagem.Entrega));
            Assert.Equal(40m, c.CargaIda(TipoViagem.Vendas));
            Assert.Equal(0m, c.CargaVoltaPadrao);
            Assert.Equal(10m, c.ContingenciaPadrao);
            Assert.Equal(10m, c.MargemLucroPadrao);
            Assert.Equal(2, c.PessoasPorQuartoPadrao);
            Assert.Equal(Configuracao.VersaoEsquemaAtual, c.VersaoEsquema);
        }

        [Fact]
        public void Carga_padrao_usa_os_valores_da_configuracao()
        {
            var c = new Configuracao { CargaIdaPadrao = 60m, CargaIdaPadraoVendas = 30m };

            Assert.Equal(60m, c.CargaIda(TipoViagem.Manutencao));
            Assert.Equal(30m, c.CargaIda(TipoViagem.Vendas));
        }
    }
}
