using System.Reflection;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.Core;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>
    /// ViewModel da janela principal. Na Fase 1 mostra apenas a identificação do
    /// aplicativo e do ambiente; o formulário de cálculo entra na Fase 3.
    /// </summary>
    public sealed class MainViewModel
    {
        public MainViewModel(AmbienteWindows ambiente)
        {
            var versao = Assembly.GetExecutingAssembly().GetName().Version;
            Titulo = InformacoesProduto.Nome;
            Versao = "v" + versao.Major + "." + versao.Minor + "." + versao.Build;
            SistemaOperacional = ambiente.SistemaOperacional + (ambiente.Sistema64Bits ? " · 64 bits" : " · 32 bits");
            NetFramework = InformacoesProduto.NetFramework48Instalado(ambiente.ReleaseNetFramework)
                ? ".NET Framework 4.8 ou mais novo (release " + ambiente.ReleaseNetFramework + ")"
                : ".NET Framework 4.8 não encontrado";
            PastaDados = PastasAplicativo.Raiz;
        }

        public string Titulo { get; }

        public string Versao { get; }

        public string SistemaOperacional { get; }

        public string NetFramework { get; }

        public string PastaDados { get; }
    }
}
