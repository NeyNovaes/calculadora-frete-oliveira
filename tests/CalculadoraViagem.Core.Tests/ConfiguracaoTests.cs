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
        public void Primeira_execucao_traz_veiculos_de_exemplo_a_conferir()
        {
            var c = Configuracao.Padrao();

            Assert.Equal(6, c.Veiculos.Count);
            Assert.All(c.Veiculos, v => Assert.True(v.AConferir));
            Assert.All(c.Veiculos, v => Assert.Empty(ValidadorParametros.ValidarVeiculo(v)));
            Assert.Equal(6, c.Veiculos.Select(v => v.Id).Distinct().Count());
        }

        [Fact]
        public void Veiculos_iniciais_seguem_a_tabela_do_docs_05()
        {
            var caminhao = FrotaInicial.Criar().Single(v => v.Nome == "Caminhão 3 eixos (exemplo)");
            var van = FrotaInicial.Criar().Single(v => v.Nome == "Van (exemplo)");

            Assert.Equal(4.5m, caminhao.KmPorLitroVazio);
            Assert.Equal(9500m, caminhao.CapacidadeCargaKg);
            Assert.Equal(CategoriaVeiculo.Caminhao3Eixos, caminhao.Categoria);
            Assert.Equal(3m, caminhao.MultiplicadorPedagio);
            Assert.Equal(1.15m, caminhao.DesgastePorKm);
            Assert.Equal(30m, caminhao.PerdaRendimentoCargaMaxima);
            Assert.Equal(1m, van.MultiplicadorPedagio);
        }

        [Fact]
        public void Padroes_do_produto()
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
