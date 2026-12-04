using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Abstracoes
{
    /// <summary>Rotas e sugestões de endereço (Google Maps na Fase 4; docs/08).</summary>
    public interface IRotaService
    {
        /// <summary>true se há chave configurada.</summary>
        bool Disponivel { get; }

        /// <summary>Sugestões de endereço no Brasil. Lança <see cref="FalhaRotaException"/>.</summary>
        Task<IList<SugestaoEndereco>> SugerirAsync(string texto, string tokenSessao, CancellationToken ct);

        /// <summary>Melhor rota de carro. Lança <see cref="FalhaRotaException"/>.</summary>
        Task<Rota> CalcularRotaAsync(SugestaoEndereco origem, SugestaoEndereco destino, CancellationToken ct);

        /// <summary>Confere uma chave nova (sugestões e rota) sem gravá-la. Lança <see cref="FalhaRotaException"/>.</summary>
        Task TestarChaveAsync(string chave, CancellationToken ct);
    }

    /// <summary>Guarda a chave do Google fora do config.json, criptografada.</summary>
    public interface ISegredoService
    {
        /// <summary>null se não houver chave.</summary>
        string LerChaveGoogle();

        /// <summary>null ou vazio apaga a chave.</summary>
        void SalvarChaveGoogle(string chave);
    }

    public enum TipoFalhaRota
    {
        SemChave,
        SemConexao,
        TempoEsgotado,
        ChaveInvalida,
        CotaExcedida,
        SemRota,
        Certificado,
        Outro
    }

    /// <summary>Falha esperada do serviço de rotas, com mensagem pronta para o usuário (docs/08, seção 5).</summary>
    public sealed class FalhaRotaException : Exception
    {
        public FalhaRotaException(TipoFalhaRota tipo, Exception interna = null)
            : base(MensagemPara(tipo), interna)
        {
            Tipo = tipo;
        }

        public FalhaRotaException(TipoFalhaRota tipo, string mensagem, Exception interna = null)
            : base(mensagem, interna)
        {
            Tipo = tipo;
        }

        public TipoFalhaRota Tipo { get; }

        public static string MensagemPara(TipoFalhaRota tipo)
        {
            switch (tipo)
            {
                case TipoFalhaRota.SemChave: return "Rota automática desativada. Configure a chave do Google ou digite a distância.";
                case TipoFalhaRota.SemConexao: return "Sem conexão. Digite a distância manualmente.";
                case TipoFalhaRota.TempoEsgotado: return "O Google demorou para responder. Tente de novo ou digite a distância.";
                case TipoFalhaRota.ChaveInvalida: return "Chave do Google inválida ou sem permissão. Confira em Configurações.";
                case TipoFalhaRota.CotaExcedida: return "Limite diário de consultas atingido. Digite a distância manualmente.";
                case TipoFalhaRota.SemRota: return "Não há rota de carro entre estes locais. Digite a distância manualmente.";
                case TipoFalhaRota.Certificado: return "Não foi possível conferir o certificado do Google. Atualize o Windows ou digite a distância.";
                default: return "O Google não respondeu como esperado. Digite a distância manualmente.";
            }
        }
    }
}
