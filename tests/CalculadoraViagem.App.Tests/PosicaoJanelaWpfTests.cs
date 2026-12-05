using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class PosicaoJanelaWpfTests
    {
        [Fact]
        public void Posicao_normal_na_area_de_trabalho_e_valida()
        {
            var posicao = new PosicaoJanela
            {
                Esquerda = 100,
                Topo = 50,
                Largura = 880,
                Altura = 620
            };

            Assert.True(PosicaoJanelaWpf.Valida(posicao, 0, 0, 1366, 768));
        }

        [Fact]
        public void Posicao_pequena_e_invalida()
        {
            var posicao = new PosicaoJanela
            {
                Esquerda = 100,
                Topo = 50,
                Largura = 800,
                Altura = 580
            };

            Assert.False(PosicaoJanelaWpf.Valida(posicao, 0, 0, 1366, 768));
        }

        [Fact]
        public void Posicao_fora_do_monitor_e_invalida()
        {
            var posicao = new PosicaoJanela
            {
                Esquerda = 3000,
                Topo = 50,
                Largura = 880,
                Altura = 620
            };

            Assert.False(PosicaoJanelaWpf.Valida(posicao, 0, 0, 1366, 768));
        }

        [Fact]
        public void Posicao_nula_e_invalida()
        {
            Assert.False(PosicaoJanelaWpf.Valida(null, 0, 0, 1366, 768));
        }
    }
}
