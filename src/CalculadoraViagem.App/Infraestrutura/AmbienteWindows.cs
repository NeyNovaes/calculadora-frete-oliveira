using System;
using Microsoft.Win32;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Informações do computador: versão do Windows e do .NET Framework instalado.
    /// </summary>
    public sealed class AmbienteWindows
    {
        public AmbienteWindows(string sistemaOperacional, bool sistema64Bits, int? releaseNetFramework)
        {
            SistemaOperacional = sistemaOperacional;
            Sistema64Bits = sistema64Bits;
            ReleaseNetFramework = releaseNetFramework;
        }

        public string SistemaOperacional { get; }

        public bool Sistema64Bits { get; }

        /// <summary>Valor "Release" do .NET Framework 4.x no registro; null se não encontrado.</summary>
        public int? ReleaseNetFramework { get; }

        public static AmbienteWindows Detectar()
        {
            return new AmbienteWindows(
                LerNomeWindows(),
                Environment.Is64BitOperatingSystem,
                LerReleaseNetFramework());
        }

        private static string LerNomeWindows()
        {
            try
            {
                using (var chave = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    var nome = chave?.GetValue("ProductName") as string;
                    var build = chave?.GetValue("CurrentBuild") as string;

                    // O registro do Windows 11 ainda diz "Windows 10"; o build 22000+ identifica o 11.
                    int numeroBuild;
                    if (nome != null && int.TryParse(build, out numeroBuild) && numeroBuild >= 22000)
                    {
                        nome = nome.Replace("Windows 10", "Windows 11");
                    }

                    return nome == null ? Environment.OSVersion.VersionString : nome + " (build " + build + ")";
                }
            }
            catch (Exception)
            {
                return Environment.OSVersion.VersionString;
            }
        }

        private static int? LerReleaseNetFramework()
        {
            try
            {
                using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
                using (var chave = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"))
                {
                    var valor = chave?.GetValue("Release");
                    return valor is int ? (int?)(int)valor : null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
