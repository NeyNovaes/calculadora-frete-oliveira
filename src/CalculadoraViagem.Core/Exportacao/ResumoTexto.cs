using System;
using System.Globalization;
using System.Text;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Exportacao
{
    /// <summary>Gera o resumo textual conforme docs/09-interface.md, seção 7.</summary>
    public sealed class ResumoTexto : IExportService
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        public string Gerar(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
            string origem, string destino, bool versaoCliente)
        {
            if (parametros == null) throw new ArgumentNullException("parametros");
            if (resultado == null) throw new ArgumentNullException("resultado");

            var sb = new StringBuilder();
            sb.AppendLine("ESTIMATIVA DE CUSTO DE VIAGEM — OLIVEIRA");

            if (versaoCliente)
            {
                sb.AppendLine("Data: " + data.ToString("dd/MM/yyyy HH:mm", PtBr));
                sb.AppendLine();
                sb.AppendLine(Rota(parametros, resultado, origem, destino));
                sb.AppendLine();
                sb.AppendLine("PREÇO AO CLIENTE .... R$ " + valorAlinhado(resultado.PrecoSugeridoCliente));
                return sb.ToString().TrimEnd();
            }

            sb.AppendLine("Data: " + data.ToString("dd/MM/yyyy HH:mm", PtBr) +
                          "    Tipo: " + parametros.Tipo.Nome());
            if (!string.IsNullOrWhiteSpace(parametros.Descricao))
                sb.AppendLine("Descrição: " + parametros.Descricao.Trim());
            sb.AppendLine();
            sb.AppendLine(Rota(parametros, resultado, origem, destino));
            sb.AppendLine(Veiculos(parametros));
            sb.AppendLine("Carga: ida " + valor(parametros.CargaIdaPercentual, 0) +
                          "% · volta " + valor(parametros.CargaVoltaPercentual, 0) + "%");
            sb.AppendLine("Equipe: " + parametros.Funcionarios + " " + plural(parametros.Funcionarios, "funcionário", "funcionários") +
                          " · " + parametros.Dias + " " + plural(parametros.Dias, "dia", "dias") +
                          " · " + resultado.Noites + " " + plural(resultado.Noites, "noite", "noites") +
                          " · " + resultado.Quartos + " " + plural(resultado.Quartos, "quarto", "quartos"));
            sb.AppendLine();

            sb.AppendLine(Linha("Combustível", resultado.Combustivel));
            sb.AppendLine(Linha("Pedágio", resultado.Pedagio));
            sb.AppendLine(Linha("Hospedagem", resultado.Hospedagem));
            sb.AppendLine(Linha("Alimentação", resultado.Alimentacao));
            sb.AppendLine(Linha("Horas extras", resultado.HorasExtras));
            sb.AppendLine(Linha("Desgaste", resultado.Desgaste));
            sb.AppendLine(Linha("Extras", resultado.Extras));
            sb.AppendLine(Linha("Subtotal", resultado.Subtotal));
            sb.AppendLine(Linha("Contingência (" + valor(parametros.ContingenciaPercentual, 0) + "%)", resultado.Contingencia));
            sb.AppendLine(Linha("CUSTO TOTAL", resultado.Total));
            sb.AppendLine(Linha("Lucro (" + valor(parametros.MargemLucroPercentual, 0) + "%)", resultado.Lucro));
            sb.AppendLine(Linha("PREÇO AO CLIENTE", resultado.PrecoSugeridoCliente));
            sb.AppendLine();
            sb.AppendLine("R$/km: " + valor(resultado.CustoPorKm, 2) +
                          " · R$/funcionário: " + valor(resultado.CustoPorFuncionario, 2) +
                          " · R$/dia: " + valor(resultado.CustoPorDia, 2));
            sb.AppendLine("Estimativa: valores reais podem variar.");

            return sb.ToString().TrimEnd();
        }

        private static string Rota(ParametrosViagem p, ResultadoCalculo r, string origem, string destino)
        {
            var textoOrigem = string.IsNullOrWhiteSpace(origem) ? "Origem não informada" : origem.Trim();
            var textoDestino = string.IsNullOrWhiteSpace(destino) ? "Destino não informado" : destino.Trim();
            return "Rota: " + textoOrigem + " → " + textoDestino +
                   " (ida e volta) · " + valor(r.DistanciaTotalKm, 1) + " km";
        }

        private static string Veiculos(ParametrosViagem p)
        {
            if (p.Veiculos == null || p.Veiculos.Count == 0)
                return "Veículo(s): Nenhum";

            var sb = new StringBuilder("Veículo(s): ");
            for (var i = 0; i < p.Veiculos.Count; i++)
            {
                var veiculo = p.Veiculos[i];
                decimal preco;
                p.PrecoLitro.TryGetValue(veiculo.Combustivel, out preco);
                if (i > 0) sb.Append("; ");
                sb.Append(veiculo.Nome)
                  .Append(" (").Append(valor(veiculo.KmPorLitroVazio, 0))
                  .Append(" km/L vazio, ").Append(veiculo.Combustivel.Nome())
                  .Append(" R$ ").Append(valor(preco, 2)).Append("/L)");
            }
            return sb.ToString();
        }

        private static string Linha(string rotulo, decimal valor)
        {
            var pontos = new string('.', Math.Max(1, 20 - rotulo.Length));
            return rotulo + " " + pontos + " R$ " + valorAlinhado(valor);
        }

        private static string valor(decimal numero, int casas)
        {
            return numero.ToString(casas == 0 ? "N0" : casas == 1 ? "N1" : "N2", PtBr);
        }

        private static string valorAlinhado(decimal numero)
        {
            return valor(numero, 2).PadLeft(9);
        }

        private static string plural(int numero, string singular, string plural)
        {
            return numero == 1 ? singular : plural;
        }
    }
}
