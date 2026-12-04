using System;
using System.IO;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Pastas de dados do aplicativo (ADR-0006). Com o arquivo "portable.flag"
    /// ao lado do .exe, os dados ficam numa pasta "dados" ao lado dele.
    /// </summary>
    public static class PastasAplicativo
    {
        private static readonly Lazy<string> _raiz = new Lazy<string>(DefinirRaiz);

        public static string Raiz => _raiz.Value;

        public static string Logs => Path.Combine(Raiz, "logs");

        private static string DefinirRaiz()
        {
            var pastaExe = AppDomain.CurrentDomain.BaseDirectory;
            if (File.Exists(Path.Combine(pastaExe, "portable.flag")))
            {
                return Path.Combine(pastaExe, "dados");
            }

            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Oliveira",
                "CalculadoraViagem");
        }
    }
}
