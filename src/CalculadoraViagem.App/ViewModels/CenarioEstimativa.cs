using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>Cópia de uma estimativa usada como base ou cenário atual.</summary>
    public sealed class CenarioEstimativa
    {
        public CenarioEstimativa(string rotulo, ParametrosViagem parametros, ResultadoCalculo resultado)
        {
            Rotulo = rotulo;
            Parametros = parametros;
            Resultado = resultado;
        }

        public string Rotulo { get; private set; }

        public ParametrosViagem Parametros { get; private set; }

        public ResultadoCalculo Resultado { get; private set; }
    }
}
