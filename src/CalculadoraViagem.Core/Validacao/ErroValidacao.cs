using System;
using System.Collections.Generic;
using System.Linq;

namespace CalculadoraViagem.Core.Validacao
{
    /// <summary>Erro de um campo de entrada, com mensagem pronta para o usuário.</summary>
    public sealed class ErroValidacao
    {
        public ErroValidacao(string campo, string mensagem)
        {
            Campo = campo;
            Mensagem = mensagem;
        }

        /// <summary>Nome da propriedade de <see cref="Modelos.ParametrosViagem"/> ou "Veiculos[i].Propriedade".</summary>
        public string Campo { get; }

        public string Mensagem { get; }

        public override string ToString()
        {
            return Campo + ": " + Mensagem;
        }
    }

    /// <summary>Lançada ao calcular com parâmetros inválidos. Valide antes com <see cref="ValidadorParametros"/>.</summary>
    public sealed class ParametrosInvalidosException : Exception
    {
        public ParametrosInvalidosException(IList<ErroValidacao> erros)
            : base("Parâmetros inválidos: " + string.Join("; ", erros.Select(e => e.ToString())))
        {
            Erros = erros;
        }

        public IList<ErroValidacao> Erros { get; }
    }
}
