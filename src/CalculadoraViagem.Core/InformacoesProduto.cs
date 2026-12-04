namespace CalculadoraViagem.Core
{
    /// <summary>
    /// Dados fixos do produto, compartilhados entre a interface e os relatórios.
    /// </summary>
    public static class InformacoesProduto
    {
        /// <summary>Nome exibido na barra de título e nos relatórios.</summary>
        public const string Nome = "Calculadora de Custos de Viagem — Oliveira";

        /// <summary>
        /// Menor valor da chave "Release" do registro que indica .NET Framework 4.8.
        /// Ver https://learn.microsoft.com/dotnet/framework/migration-guide/how-to-determine-which-versions-are-installed
        /// </summary>
        public const int ReleaseMinimoNetFramework48 = 528040;

        /// <summary>
        /// Indica se o valor "Release" do registro corresponde ao .NET Framework 4.8 ou mais novo.
        /// </summary>
        /// <param name="release">Valor lido do registro; null se a chave não existir.</param>
        public static bool NetFramework48Instalado(int? release)
        {
            return release.HasValue && release.Value >= ReleaseMinimoNetFramework48;
        }
    }
}
