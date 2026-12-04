using System;
using System.IO;
using System.Linq;
using CalculadoraViagem.App.Infraestrutura.Persistencia;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public sealed class JsonConfigRepositoryTests : IDisposable
    {
        private readonly string _pasta = Path.Combine(Path.GetTempPath(), "calcviagem-testes-" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        [Fact]
        public void Primeira_execucao_cria_arquivo_com_a_frota_pre_cadastrada()
        {
            var repo = new JsonConfigRepository(_pasta);

            var config = repo.Carregar();

            Assert.True(File.Exists(repo.Caminho));
            Assert.Equal(6, config.Veiculos.Count);
            Assert.All(config.Veiculos, v => Assert.True(v.AConferir));
            Assert.Null(repo.AvisoUltimaCarga);
        }

        [Fact]
        public void Salvar_e_carregar_preserva_os_valores()
        {
            var repo = new JsonConfigRepository(_pasta);
            var config = repo.Carregar();
            config.CidadeSede = "Sede - Cidade, UF";
            config.PrecoLitroPadrao[Combustivel.Gasolina] = 6.29m;
            config.MargemLucroPadrao = 12.5m;
            config.Veiculos[0].KmPorLitroVazio = 4.75m;
            config.Veiculos[0].AConferir = false;

            repo.Salvar(config);
            var lida = new JsonConfigRepository(_pasta).Carregar();

            Assert.Equal("Sede - Cidade, UF", lida.CidadeSede);
            Assert.Equal(6.29m, lida.PrecoLitroPadrao[Combustivel.Gasolina]);
            Assert.Equal(12.5m, lida.MargemLucroPadrao);
            Assert.Equal(config.Veiculos[0].Id, lida.Veiculos[0].Id);
            Assert.Equal(4.75m, lida.Veiculos[0].KmPorLitroVazio);
            Assert.False(lida.Veiculos[0].AConferir);
            Assert.Equal(6, lida.Veiculos.Count); // sem duplicar a frota ao ler (ObjectCreationHandling.Replace)
            Assert.False(File.Exists(repo.Caminho + ".tmp"));
        }

        [Fact]
        public void Arquivo_usa_nomes_legiveis_para_enumeracoes()
        {
            var repo = new JsonConfigRepository(_pasta);
            repo.Carregar();

            var texto = File.ReadAllText(repo.Caminho);

            Assert.Contains("\"Diesel\"", texto);
            Assert.Contains("\"Caminhao3Eixos\"", texto);
        }

        [Fact]
        public void Arquivo_danificado_vira_copia_e_volta_ao_padrao()
        {
            Directory.CreateDirectory(_pasta);
            var repo = new JsonConfigRepository(_pasta, () => new DateTime(2026, 12, 4, 14, 32, 5));
            File.WriteAllText(repo.Caminho, "{ isto não é json");

            var config = repo.Carregar();

            var copia = Path.Combine(_pasta, "config.corrompido-20261204-143205.json");
            Assert.True(File.Exists(copia));
            Assert.Equal("{ isto não é json", File.ReadAllText(copia));
            Assert.Contains(copia, repo.AvisoUltimaCarga);
            Assert.Equal(6, config.Veiculos.Count);
            Assert.True(File.Exists(repo.Caminho));
        }

        [Fact]
        public void Listas_nulas_no_arquivo_viram_listas_vazias()
        {
            Directory.CreateDirectory(_pasta);
            var repo = new JsonConfigRepository(_pasta);
            File.WriteAllText(repo.Caminho, "{ \"Veiculos\": null, \"PrecoLitroPadrao\": null, \"MargemLucroPadrao\": 15 }");

            var config = repo.Carregar();

            Assert.Empty(config.Veiculos);
            Assert.Empty(config.PrecoLitroPadrao);
            Assert.Equal(15m, config.MargemLucroPadrao);
            Assert.Equal(10m, config.ContingenciaPadrao); // campo ausente mantém o padrão
            Assert.Null(repo.AvisoUltimaCarga);
        }

        [Fact]
        public void Arquivo_vazio_e_tratado_como_danificado()
        {
            Directory.CreateDirectory(_pasta);
            var repo = new JsonConfigRepository(_pasta);
            File.WriteAllText(repo.Caminho, "");

            var config = repo.Carregar();

            Assert.NotNull(repo.AvisoUltimaCarga);
            Assert.Equal(6, config.Veiculos.Count);
            Assert.Single(Directory.GetFiles(_pasta, "config.corrompido-*.json"));
        }
    }
}
