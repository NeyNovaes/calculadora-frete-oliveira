using System.Globalization;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Leitura e escrita de números digitados pelo usuário, em pt-BR.
    /// Aceita vírgula decimal ("6,29") e, por tolerância, ponto decimal ("6.29").
    /// "1.234" (ponto seguido de 3 dígitos) é lido como milhar, como no padrão brasileiro.
    /// </summary>
    public static class Numeros
    {
        public static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        public const string MensagemInvalido = "Número inválido.";
        public const string MensagemInteiro = "Use um número inteiro.";

        /// <summary>Texto vazio → null. Texto inválido → false.</summary>
        public static bool TentarLerDecimal(string texto, out decimal? valor)
        {
            valor = null;
            if (string.IsNullOrWhiteSpace(texto)) return true;

            var t = texto.Trim().Replace("R$", string.Empty).Replace("%", string.Empty).Replace(" ", string.Empty);
            if (t.IndexOf(',') < 0)
            {
                var ponto = t.IndexOf('.');
                var umPonto = ponto >= 0 && ponto == t.LastIndexOf('.');
                if (umPonto && t.Length - ponto - 1 != 3)
                {
                    t = t.Replace('.', ',');
                }
            }

            decimal lido;
            if (!decimal.TryParse(t, NumberStyles.Number, PtBr, out lido)) return false;
            valor = lido;
            return true;
        }

        /// <summary>Texto vazio → null. Texto inválido ou com casas decimais → false.</summary>
        public static bool TentarLerInteiro(string texto, out int? valor)
        {
            valor = null;
            decimal? lido;
            if (!TentarLerDecimal(texto, out lido)) return false;
            if (!lido.HasValue) return true;
            if (lido.Value != decimal.Truncate(lido.Value) || lido.Value > int.MaxValue || lido.Value < int.MinValue) return false;
            valor = (int)lido.Value;
            return true;
        }

        /// <summary>Formata para edição: sem separador de milhar, só as casas necessárias (6,29 / 70 / 4,5).</summary>
        public static string ParaEdicao(decimal valor)
        {
            return valor.ToString("0.##########", PtBr);
        }

        public static string ParaEdicao(decimal? valor)
        {
            return valor.HasValue ? ParaEdicao(valor.Value) : string.Empty;
        }
    }
}
