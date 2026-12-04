using System;
using System.IO;
using System.Linq;
using System.Text;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Grava erros em arquivos diários (AAAA-MM-DD.log) e apaga os com mais de 30 dias.
    /// Nunca lança exceção: falhar ao registrar um erro não pode derrubar o aplicativo.
    /// </summary>
    public sealed class ArquivoLogger
    {
        private const int DiasRetencao = 30;
        private static readonly object _trava = new object();
        private readonly string _pasta;

        public ArquivoLogger(string pasta)
        {
            _pasta = pasta;
        }

        public void Erro(string mensagem, Exception excecao)
        {
            try
            {
                lock (_trava)
                {
                    Directory.CreateDirectory(_pasta);
                    var agora = DateTime.Now;
                    var arquivo = Path.Combine(_pasta, agora.ToString("yyyy-MM-dd") + ".log");
                    var texto = new StringBuilder()
                        .AppendLine(agora.ToString("yyyy-MM-dd HH:mm:ss") + " ERRO " + mensagem)
                        .AppendLine(excecao == null ? "(sem detalhes)" : excecao.ToString())
                        .AppendLine();
                    File.AppendAllText(arquivo, texto.ToString(), Encoding.UTF8);
                    ApagarAntigos(agora);
                }
            }
            catch (Exception)
            {
                // Intencional: sem disco ou sem permissão, o erro original continua sendo mostrado ao usuário.
            }
        }

        private void ApagarAntigos(DateTime agora)
        {
            var limite = agora.AddDays(-DiasRetencao);
            foreach (var antigo in new DirectoryInfo(_pasta).GetFiles("*.log").Where(f => f.LastWriteTime < limite))
            {
                antigo.Delete();
            }
        }
    }
}
