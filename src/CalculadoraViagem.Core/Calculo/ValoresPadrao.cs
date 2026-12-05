using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core
{
    /// <summary>
    /// Valores demonstrativos padrão do produto (docs/01, seção 9).
    /// Hotel e alimentação não têm padrão.
    /// </summary>
    public static class ValoresPadrao
    {
        public const int PessoasPorQuarto = 2;
        public const decimal Contingencia = 10m;
        public const decimal MargemLucro = 10m;
        public const decimal CargaVolta = 0m;            // volta vazia
        public const decimal CargaIdaGeral = 70m;        // entrega, manutenção, outro
        public const decimal CargaIdaVendas = 40m;

        /// <summary>Carga padrão na ida, em %, conforme o tipo de viagem (RN-19).</summary>
        public static decimal CargaIda(TipoViagem tipo)
        {
            return tipo == TipoViagem.Vendas ? CargaIdaVendas : CargaIdaGeral;
        }
    }
}
