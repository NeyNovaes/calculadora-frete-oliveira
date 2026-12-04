using System;
using System.IO;
using System.Text;
using CalculadoraViagem.App.Infraestrutura;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public sealed class SegredoDpapiTests : IDisposable
    {
        private readonly string _pasta = Path.Combine(Path.GetTempPath(), "calcviagem-segredo-" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        [Fact] // CT-28
        public void Chave_volta_igual_e_o_arquivo_nao_tem_o_texto_puro()
        {
            const string chave = "AIzaChaveDeTeste123456789";
            new SegredoDpapi(_pasta).SalvarChaveGoogle(" " + chave + " ");

            var lida = new SegredoDpapi(_pasta).LerChaveGoogle();

            Assert.Equal(chave, lida);
            var bytes = File.ReadAllBytes(Path.Combine(_pasta, "segredo.bin"));
            Assert.DoesNotContain(chave, Encoding.UTF8.GetString(bytes));
            Assert.DoesNotContain(chave, Encoding.Unicode.GetString(bytes));
        }

        [Fact]
        public void Sem_arquivo_nao_ha_chave()
        {
            Assert.Null(new SegredoDpapi(_pasta).LerChaveGoogle());
        }

        [Fact]
        public void Salvar_vazio_apaga_a_chave()
        {
            var segredo = new SegredoDpapi(_pasta);
            segredo.SalvarChaveGoogle("abc");
            Assert.Equal("abc", segredo.LerChaveGoogle());

            segredo.SalvarChaveGoogle(null);

            Assert.Null(segredo.LerChaveGoogle());
            Assert.False(File.Exists(segredo.Caminho));
        }

        [Fact]
        public void Arquivo_ilegivel_vira_sem_chave_e_registra_no_log()
        {
            Directory.CreateDirectory(_pasta);
            File.WriteAllBytes(Path.Combine(_pasta, "segredo.bin"), new byte[] { 1, 2, 3 });
            string registrado = null;

            var lida = new SegredoDpapi(_pasta, (m, e) => registrado = m).LerChaveGoogle();

            Assert.Null(lida);
            Assert.NotNull(registrado);
        }
    }
}
