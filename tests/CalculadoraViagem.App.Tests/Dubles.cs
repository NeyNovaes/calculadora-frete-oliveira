using System;
using System.Collections.Generic;
using System.Linq;
using CalculadoraViagem.App.Infraestrutura;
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
    }

    internal static class Fabrica
    {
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
