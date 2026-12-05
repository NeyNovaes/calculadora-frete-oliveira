using System.Collections.Generic;
using CalculadoraViagem.Core.Dados;

namespace CalculadoraViagem.Core.Modelos
{
    /// <summary>
    /// Veículos e valores padrão salvos no computador (docs/07, seção 3; ADR-0006).
    /// Hotel e alimentação não têm padrão (P6).
    /// </summary>
    /// <summary>Posição da janela principal, em unidades do WPF (1/96 pol.).</summary>
    public sealed class PosicaoJanela
    {
        public double Esquerda { get; set; }

        public double Topo { get; set; }

        public double Largura { get; set; }

        public double Altura { get; set; }

        public bool Maximizada { get; set; }
    }

    public sealed class Configuracao
    {
        public const int VersaoEsquemaAtual = 1;

        public Configuracao()
        {
            VersaoEsquema = VersaoEsquemaAtual;
            CidadeSede = string.Empty;
            PrecoLitroPadrao = new Dictionary<Combustivel, decimal>();
            PessoasPorQuartoPadrao = ValoresPadrao.PessoasPorQuarto;
            ContingenciaPadrao = ValoresPadrao.Contingencia;
            MargemLucroPadrao = ValoresPadrao.MargemLucro;
            CargaIdaPadrao = ValoresPadrao.CargaIdaGeral;
            CargaIdaPadraoVendas = ValoresPadrao.CargaIdaVendas;
            CargaVoltaPadrao = ValoresPadrao.CargaVolta;
            Veiculos = new List<Veiculo>();
        }

        public int VersaoEsquema { get; set; }

        /// <summary>Origem padrão das viagens (endereço da empresa).</summary>
        public string CidadeSede { get; set; }

        public Dictionary<Combustivel, decimal> PrecoLitroPadrao { get; set; }

        public decimal ValorHoraExtraPadrao { get; set; }

        public int PessoasPorQuartoPadrao { get; set; }

        public decimal ContingenciaPadrao { get; set; }

        public decimal MargemLucroPadrao { get; set; }

        public decimal CargaIdaPadrao { get; set; }

        public decimal CargaIdaPadraoVendas { get; set; }

        public decimal CargaVoltaPadrao { get; set; }

        public List<Veiculo> Veiculos { get; set; }

        /// <summary>Posição e tamanho da janela ao fechar (docs/09, seção 1). null = centralizada.</summary>
        public PosicaoJanela Janela { get; set; }

        /// <summary>Carga padrão na ida conforme o tipo de viagem, usando os valores desta configuração.</summary>
        public decimal CargaIda(TipoViagem tipo)
        {
            return tipo == TipoViagem.Vendas ? CargaIdaPadraoVendas : CargaIdaPadrao;
        }

        /// <summary>Configuração da primeira execução: padrões combinados e a frota atual "a conferir".</summary>
        public static Configuracao Padrao()
        {
            var c = new Configuracao();
            c.Veiculos.AddRange(FrotaInicial.Criar());
            return c;
        }
    }
}
