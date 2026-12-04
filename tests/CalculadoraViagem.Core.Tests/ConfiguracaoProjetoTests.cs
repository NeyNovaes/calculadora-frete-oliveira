using System.Linq;
using System.Runtime.Versioning;
using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    /// <summary>
    /// Garante as restrições de plataforma do ADR-0002 (Windows 7+ com .NET Framework 4.8).
    /// </summary>
    public class ConfiguracaoProjetoTests
    {
        [Fact]
        public void Core_tem_como_alvo_o_NET_Framework_48()
        {
            var alvo = typeof(InformacoesProduto).Assembly
                .GetCustomAttributes(typeof(TargetFrameworkAttribute), false)
                .Cast<TargetFrameworkAttribute>()
                .Single();

            Assert.Equal(".NETFramework,Version=v4.8", alvo.FrameworkName);
        }

        [Fact]
        public void Core_nao_depende_de_WPF_nem_de_rede()
        {
            var referencias = typeof(InformacoesProduto).Assembly
                .GetReferencedAssemblies()
                .Select(a => a.Name)
                .ToList();

            Assert.DoesNotContain("PresentationFramework", referencias);
            Assert.DoesNotContain("PresentationCore", referencias);
            Assert.DoesNotContain("WindowsBase", referencias);
            Assert.DoesNotContain("System.Net.Http", referencias);
        }
    }
}
