using System;
using System.Collections.Generic;
using System.Linq;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>Par valor/texto para ComboBox de enumerações.</summary>
    public sealed class OpcaoLista<T>
    {
        public OpcaoLista(T valor, string texto)
        {
            Valor = valor;
            Texto = texto;
        }

        public T Valor { get; }

        public string Texto { get; }
    }

    public static class OpcoesListas
    {
        public static readonly IList<OpcaoLista<TipoViagem>> TiposViagem = Criar<TipoViagem>(t => t.Nome());
        public static readonly IList<OpcaoLista<Combustivel>> Combustiveis = Criar<Combustivel>(c => Primeira(c.Nome()));
        public static readonly IList<OpcaoLista<CategoriaVeiculo>> Categorias = Criar<CategoriaVeiculo>(c => c.Nome());

        private static IList<OpcaoLista<T>> Criar<T>(Func<T, string> texto)
        {
            return Enum.GetValues(typeof(T)).Cast<T>().Select(v => new OpcaoLista<T>(v, texto(v))).ToList();
        }

        private static string Primeira(string s)
        {
            return string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        }
    }
}
