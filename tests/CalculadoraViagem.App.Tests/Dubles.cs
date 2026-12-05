using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    /// <summary>Repositório em memória que conta quantas vezes salvou.</summary>
    internal sealed class RepositorioFalso : IConfigRepository
    {
        public RepositorioFalso(Configuracao config)
        {
            Config = config;
        }

        public Configuracao Config { get; }

        public int Salvamentos { get; private set; }

        public string AvisoUltimaCarga => null;

        public Configuracao Carregar() => Config;

        public void Salvar(Configuracao configuracao)
        {
            Assert.Same(Config, configuracao);
            Salvamentos++;
        }
    }

    /// <summary>Diálogos programáveis: cada chamada devolve o que o teste definiu.</summary>
    internal sealed class DialogosFalsos : IDialogos
    {
        public Func<Veiculo, IEnumerable<string>, Veiculo> AoEditarVeiculo = (v, nomes) => null;
        public Action<IList<Veiculo>> AoGerenciarVeiculos = lista => { };
        public Func<Configuracao, bool> AoEditarConfiguracoes = c => false;
        public bool RespostaConfirmar = true;
        public List<string> Avisos = new List<string>();
        public List<string> Confirmacoes = new List<string>();
        public List<string> NomesRecebidos = new List<string>();

        public Veiculo EditarVeiculo(Veiculo existente, IEnumerable<string> nomesEmUso)
        {
            NomesRecebidos = nomesEmUso.ToList();
            return AoEditarVeiculo(existente, NomesRecebidos);
        }

        public void GerenciarVeiculos(IList<Veiculo> veiculos) => AoGerenciarVeiculos(veiculos);

        public bool EditarConfiguracoes(Configuracao configuracao) => AoEditarConfiguracoes(configuracao);

        public bool Confirmar(string mensagem)
        {
            Confirmacoes.Add(mensagem);
            return RespostaConfirmar;
        }

        public void Avisar(string mensagem) => Avisos.Add(mensagem);

        public List<string> UrlsAbertas = new List<string>();

        public void AbrirUrl(string url) => UrlsAbertas.Add(url);

        public int ManuaisAbertos;

        public void AbrirManual() => ManuaisAbertos++;

        public List<string> TextosCopiados = new List<string>();

        public void CopiarTexto(string texto) => TextosCopiados.Add(texto);

        public string CaminhoPdfEscolhido { get; set; }
        public bool RespostaAbrirPdf = false;
        public bool RespostaImprimir = false;
        public string NomeSugeridoPdf;
        public int ChamadasImprimir;

        public string EscolherArquivoPdf(string nomeSugerido)
        {
            NomeSugeridoPdf = nomeSugerido;
            return CaminhoPdfEscolhido;
        }

        public bool PerguntarAbrirArquivo(string caminho) => RespostaAbrirPdf;

        public void ImprimirResumo(CalculadoraViagem.Core.Modelos.ParametrosViagem parametros,
            ResultadoCalculo resultado, System.DateTime data, string origem, string destino)
        {
            ChamadasImprimir++;
        }

        public List<ComparacaoViewModel> Comparacoes = new List<ComparacaoViewModel>();

        public void CompararCenarios(ComparacaoViewModel comparacao) => Comparacoes.Add(comparacao);
    }

    internal sealed class ExportadorFalso : IExportService
    {
        public int ChamadasPdf;
        public bool VersaoCliente;
        public string Caminho;

        public string Gerar(ParametrosViagem parametros, ResultadoCalculo resultado, System.DateTime data,
            string origem, string destino, bool versaoCliente)
        {
            return "Resumo falso";
        }

        public void ExportarPdf(ParametrosViagem parametros, ResultadoCalculo resultado, System.DateTime data,
            string origem, string destino, bool versaoCliente, string caminho)
        {
            ChamadasPdf++;
            VersaoCliente = versaoCliente;
            Caminho = caminho;
        }
    }

    /// <summary>Serviço de rotas programável; responde na hora (tarefas já concluídas).</summary>
    internal sealed class RotasFalsas : IRotaService
    {
        public bool Disponivel { get; set; } = true;
        public Func<string, IList<SugestaoEndereco>> AoSugerir = t => new List<SugestaoEndereco>();
        public Func<SugestaoEndereco, SugestaoEndereco, Rota> AoCalcular = (o, d) => new Rota { DistanciaIdaKm = 300m };
        public Action<string> AoTestar = c => { };
        public List<string> TextosSugeridos = new List<string>();
        public List<string> Tokens = new List<string>();
        public int Rotas;

        public Task<IList<SugestaoEndereco>> SugerirAsync(string texto, string tokenSessao, CancellationToken ct)
        {
            TextosSugeridos.Add(texto);
            Tokens.Add(tokenSessao);
            return Task.FromResult(AoSugerir(texto));
        }

        public Task<Rota> CalcularRotaAsync(SugestaoEndereco origem, SugestaoEndereco destino, CancellationToken ct)
        {
            Rotas++;
            return Task.FromResult(AoCalcular(origem, destino));
        }

        public Task TestarChaveAsync(string chave, CancellationToken ct)
        {
            AoTestar(chave);
            return Task.FromResult(0);
        }
    }

    internal sealed class SegredoFalso : ISegredoService
    {
        public string Chave;
        public int Gravacoes;

        public string LerChaveGoogle() => Chave;

        public void SalvarChaveGoogle(string chave)
        {
            Chave = string.IsNullOrWhiteSpace(chave) ? null : chave;
            Gravacoes++;
        }
    }

    internal static class Fabrica
    {
        /// <summary>Espera do debounce que termina na hora.</summary>
        public static Task SemEspera(TimeSpan t, CancellationToken ct) => Task.FromResult(0);

        /// <summary>Picape do Exemplo 1 (docs/05): 11 km/L, 15% de perda, R$ 0,35/km, 650 kg.</summary>
        public static Veiculo Picape()
        {
            return new Veiculo
            {
                Id = Guid.NewGuid(),
                Nome = "Picape",
                Categoria = CategoriaVeiculo.Picape,
                Combustivel = Combustivel.Gasolina,
                KmPorLitroVazio = 11m,
                CapacidadeCargaKg = 650m,
                PerdaRendimentoCargaMaxima = 15m,
                DesgastePorKm = 0.35m,
                MultiplicadorPedagio = 1m,
                Lugares = 2,
                Ativo = true
            };
        }

        public static Veiculo Caminhao()
        {
            return new Veiculo
            {
                Id = Guid.NewGuid(),
                Nome = "Caminhão",
                Categoria = CategoriaVeiculo.Caminhao2Eixos,
                Combustivel = Combustivel.Diesel,
                KmPorLitroVazio = 4.5m,
                CapacidadeCargaKg = 9500m,
                PerdaRendimentoCargaMaxima = 30m,
                DesgastePorKm = 0.95m,
                MultiplicadorPedagio = 2m,
                Lugares = 3,
                Ativo = true
            };
        }

        /// <summary>Configuração padrão com a frota trocada pelos veículos informados.</summary>
        public static Configuracao Config(params Veiculo[] veiculos)
        {
            var c = Configuracao.Padrao();
            c.Veiculos = veiculos.ToList();
            return c;
        }
    }
}
