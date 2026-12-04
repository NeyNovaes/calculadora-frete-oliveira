using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    public class InformacoesProdutoTests
    {
        [Theory]
        [InlineData(528040, true)]   // 4.8 (Windows 10 1903+)
        [InlineData(528049, true)]   // 4.8 (Windows 7/8.1 e demais)
        [InlineData(533320, true)]   // 4.8.1
        [InlineData(461814, false)]  // 4.7.2
        [InlineData(394802, false)]  // 4.6.2
        public void Identifica_o_NET_Framework_48_pelo_release(int release, bool esperado)
        {
            Assert.Equal(esperado, InformacoesProduto.NetFramework48Instalado(release));
        }

        [Fact]
        public void Sem_registro_do_NET_considera_nao_instalado()
        {
            Assert.False(InformacoesProduto.NetFramework48Instalado(null));
        }
    }
}
