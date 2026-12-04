using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using CalculadoraViagem.Core.Abstracoes;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Chave do Google em "segredo.bin", criptografada com DPAPI no escopo do usuário do Windows
    /// (docs/08, seção 3). Outro usuário ou outro PC não consegue ler o arquivo.
    /// </summary>
    public sealed class SegredoDpapi : ISegredoService
    {
        // Entropia fixa: impede que outro programa do mesmo usuário leia o arquivo só com DPAPI
        private static readonly byte[] Entropia = Encoding.UTF8.GetBytes("Oliveira.CalculadoraViagem.ChaveGoogle.v1");
        private readonly string _pasta;
        private readonly Action<string, Exception> _registrarErro;
        private bool _lida;
        private string _chave; // em memória: evita abrir o arquivo a cada tecla

        public SegredoDpapi(string pasta, Action<string, Exception> registrarErro = null)
        {
            _pasta = pasta;
            _registrarErro = registrarErro ?? ((m, e) => { });
        }

        public string Caminho => Path.Combine(_pasta, "segredo.bin");

        public string LerChaveGoogle()
        {
            if (!_lida)
            {
                _chave = LerDoArquivo();
                _lida = true;
            }
            return _chave;
        }

        private string LerDoArquivo()
        {
            if (!File.Exists(Caminho)) return null;
            try
            {
                var bytes = ProtectedData.Unprotect(File.ReadAllBytes(Caminho), Entropia, DataProtectionScope.CurrentUser);
                var chave = Encoding.UTF8.GetString(bytes);
                return string.IsNullOrWhiteSpace(chave) ? null : chave;
            }
            catch (Exception e) when (e is CryptographicException || e is IOException || e is UnauthorizedAccessException)
            {
                // Ex.: arquivo copiado de outro usuário/PC. Segue sem chave (modo manual).
                _registrarErro("Não foi possível ler a chave do Google", e);
                return null;
            }
        }

        public void SalvarChaveGoogle(string chave)
        {
            _lida = false;
            if (string.IsNullOrWhiteSpace(chave))
            {
                if (File.Exists(Caminho)) File.Delete(Caminho);
                return;
            }
            Directory.CreateDirectory(_pasta);
            var protegido = ProtectedData.Protect(Encoding.UTF8.GetBytes(chave.Trim()), Entropia, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(Caminho, protegido);
        }
    }
}
