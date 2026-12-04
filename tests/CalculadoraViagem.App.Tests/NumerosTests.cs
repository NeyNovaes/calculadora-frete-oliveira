using CalculadoraViagem.App.Infraestrutura;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class NumerosTests
    {
        [Theory]
        [InlineData("6,29", 6.29)]
        [InlineData("6.29", 6.29)]
        [InlineData(" 300 ", 300)]
        [InlineData("1.234", 1234)]
        [InlineData("1.234,5", 1234.5)]
        [InlineData("R$ 25,40", 25.40)]
        [InlineData("70%", 70)]
        [InlineData("-5", -5)]
        public void Le_numeros_digitados_em_pt_BR(string texto, double esperado)
        {
            decimal? valor;
            Assert.True(Numeros.TentarLerDecimal(texto, out valor));
            Assert.Equal((decimal)esperado, valor);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Texto_vazio_e_valido_e_vira_nulo(string texto)
        {
            decimal? valor;
            Assert.True(Numeros.TentarLerDecimal(texto, out valor));
            Assert.Null(valor);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("6,2,9")]
        [InlineData("1.2.3,4.5")]
        public void Texto_invalido_e_rejeitado(string texto)
        {
            decimal? valor;
            Assert.False(Numeros.TentarLerDecimal(texto, out valor));
        }

        [Theory]
        [InlineData("2", 2)]
        [InlineData("2,0", 2)]
        public void Le_inteiros(string texto, int esperado)
        {
            int? valor;
            Assert.True(Numeros.TentarLerInteiro(texto, out valor));
            Assert.Equal(esperado, valor);
        }

        [Theory]
        [InlineData("2,5")]
        [InlineData("x")]
        [InlineData("99999999999")]
        public void Rejeita_inteiro_com_casas_ou_invalido(string texto)
        {
            int? valor;
            Assert.False(Numeros.TentarLerInteiro(texto, out valor));
        }

        [Fact]
        public void Formata_para_edicao_sem_zeros_sobrando()
        {
            Assert.Equal("6,29", Numeros.ParaEdicao(6.290m));
            Assert.Equal("70", Numeros.ParaEdicao(70.00m));
            Assert.Equal("1234,5", Numeros.ParaEdicao(1234.5m));
            Assert.Equal(string.Empty, Numeros.ParaEdicao((decimal?)null));
        }
    }
}
