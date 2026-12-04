using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    /// <summary>Textos em pt-BR usados nas mensagens e no resumo.</summary>
    public class TextosEnumeracoesTests
    {
        [Theory]
        [InlineData(Combustivel.Gasolina, "gasolina")]
        [InlineData(Combustivel.Etanol, "etanol")]
        [InlineData(Combustivel.Diesel, "diesel")]
        [InlineData((Combustivel)99, "99")]
        public void Nome_do_combustivel(Combustivel combustivel, string esperado)
        {
            Assert.Equal(esperado, combustivel.Nome());
        }

        [Theory]
        [InlineData(TipoViagem.Entrega, "Entrega")]
        [InlineData(TipoViagem.Manutencao, "Manutenção")]
        [InlineData(TipoViagem.Vendas, "Vendas")]
        [InlineData(TipoViagem.Outro, "Outro")]
        public void Nome_do_tipo_de_viagem(TipoViagem tipo, string esperado)
        {
            Assert.Equal(esperado, tipo.Nome());
        }

        [Theory]
        [InlineData(CategoriaVeiculo.Leve, "Leve")]
        [InlineData(CategoriaVeiculo.Picape, "Picape")]
        [InlineData(CategoriaVeiculo.Van, "Van / utilitário")]
        [InlineData(CategoriaVeiculo.Caminhao2Eixos, "Caminhão 2 eixos")]
        [InlineData(CategoriaVeiculo.Caminhao3Eixos, "Caminhão 3 eixos")]
        public void Nome_da_categoria(CategoriaVeiculo categoria, string esperado)
        {
            Assert.Equal(esperado, categoria.Nome());
        }
    }
}
