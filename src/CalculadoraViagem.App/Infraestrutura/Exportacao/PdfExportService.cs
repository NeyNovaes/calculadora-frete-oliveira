using System;
using System.Linq;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Exportacao;
using CalculadoraViagem.Core.Modelos;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace CalculadoraViagem.App.Infraestrutura.Exportacao
{
    /// <summary>Exportação PDF com PDFsharp/MigraDoc, embutida no executável pelo Costura.</summary>
    public sealed class PdfExportService : IExportService
    {
        private readonly ResumoTexto _texto = new ResumoTexto();

        public string Gerar(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
            string origem, string destino, bool versaoCliente)
        {
            return _texto.Gerar(parametros, resultado, data, origem, destino, versaoCliente);
        }

        public void ExportarPdf(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
            string origem, string destino, bool versaoCliente, string caminho)
        {
            if (parametros == null) throw new ArgumentNullException("parametros");
            if (resultado == null) throw new ArgumentNullException("resultado");
            if (string.IsNullOrWhiteSpace(caminho)) throw new ArgumentException("Caminho obrigatório.", "caminho");

            var documento = new Document();
            var secao = documento.AddSection();
            secao.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
            secao.PageSetup.BottomMargin = Unit.FromCentimeter(1.5);
            secao.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
            secao.PageSetup.RightMargin = Unit.FromCentimeter(1.5);

            AdicionarCabecalho(secao, parametros, resultado, data, origem, destino, versaoCliente);

            if (!versaoCliente)
            {
                AdicionarTabela(secao, resultado, parametros);
                AdicionarIndicadores(secao, resultado);
                if (resultado.Alertas != null && resultado.Alertas.Count > 0)
                {
                    secao.AddParagraph("Alertas:", "Normal");
                    foreach (var alerta in resultado.Alertas)
                        secao.AddParagraph("• " + alerta, "Normal");
                }
            }

            secao.AddParagraph("Estimativa: valores reais podem variar.", "Normal");

            var renderizador = new PdfDocumentRenderer(true);
            renderizador.Document = documento;
            renderizador.RenderDocument();
            renderizador.PdfDocument.Info.Subject =
                "Total " + resultado.Total.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) +
                " - Preco ao cliente " + resultado.PrecoSugeridoCliente.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            renderizador.PdfDocument.Info.Keywords =
                resultado.Total.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) + " " +
                resultado.PrecoSugeridoCliente.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            renderizador.PdfDocument.Options.CompressContentStreams = false;
            renderizador.PdfDocument.Options.NoCompression = true;
            renderizador.PdfDocument.Save(caminho);
        }

        private static void AdicionarCabecalho(Section secao, ParametrosViagem parametros, ResultadoCalculo resultado,
            DateTime data, string origem, string destino, bool versaoCliente)
        {
            var titulo = secao.AddParagraph("Estimativa de custo de viagem — Oliveira", "Normal");
            titulo.Format.Font.Size = 16;
            titulo.Format.Font.Bold = true;
            titulo.Format.SpaceAfter = Unit.FromMillimeter(4);

            secao.AddParagraph("Data: " + data.ToString("dd/MM/yyyy HH:mm") + "    Tipo: " + parametros.Tipo.Nome());
            if (!string.IsNullOrWhiteSpace(parametros.Descricao))
                secao.AddParagraph("Descrição: " + parametros.Descricao.Trim());

            var textoOrigem = string.IsNullOrWhiteSpace(origem) ? "Origem não informada" : origem.Trim();
            var textoDestino = string.IsNullOrWhiteSpace(destino) ? "Destino não informado" : destino.Trim();
            secao.AddParagraph("Rota: " + textoOrigem + " → " + textoDestino +
                " (ida e volta) · " + resultado.DistanciaTotalKm.ToString("N1", CultureInfo("pt-BR")) + " km");

            if (!versaoCliente)
            {
                secao.AddParagraph("Veículos: " + NomesVeiculos(parametros));
                secao.AddParagraph("Carga: ida " + parametros.CargaIdaPercentual.ToString("N0", CultureInfo("pt-BR")) +
                    "% · volta " + parametros.CargaVoltaPercentual.ToString("N0", CultureInfo("pt-BR")) + "%");
                secao.AddParagraph("Equipe: " + parametros.Funcionarios + " funcionário(s) · " +
                    parametros.Dias + " dia(s) · " + resultado.Noites + " noite(s) · " +
                    resultado.Quartos + " quarto(s)");
            }
            else
            {
                secao.AddParagraph("PREÇO AO CLIENTE: R$ " + resultado.PrecoSugeridoCliente.ToString("N2", CultureInfo("pt-BR")));
            }
        }

        private static void AdicionarTabela(Section secao, ResultadoCalculo resultado, ParametrosViagem parametros)
        {
            var tabela = secao.AddTable();
            tabela.Borders.Width = 0.5;
            tabela.AddColumn(Unit.FromCentimeter(10));
            tabela.AddColumn(Unit.FromCentimeter(5));

            AdicionarLinha(tabela, "Combustível", resultado.Combustivel);
            AdicionarLinha(tabela, "Pedágio", resultado.Pedagio);
            AdicionarLinha(tabela, "Hospedagem", resultado.Hospedagem);
            AdicionarLinha(tabela, "Alimentação", resultado.Alimentacao);
            AdicionarLinha(tabela, "Horas extras", resultado.HorasExtras);
            AdicionarLinha(tabela, "Desgaste", resultado.Desgaste);
            AdicionarLinha(tabela, "Extras", resultado.Extras);
            AdicionarLinha(tabela, "Subtotal", resultado.Subtotal);
            AdicionarLinha(tabela, "Contingência (" + parametros.ContingenciaPercentual.ToString("N0", CultureInfo("pt-BR")) + "%)", resultado.Contingencia);
            AdicionarLinha(tabela, "CUSTO TOTAL", resultado.Total);
            AdicionarLinha(tabela, "Lucro (" + parametros.MargemLucroPercentual.ToString("N0", CultureInfo("pt-BR")) + "%)", resultado.Lucro);
            AdicionarLinha(tabela, "PREÇO AO CLIENTE", resultado.PrecoSugeridoCliente);
        }

        private static void AdicionarLinha(Table tabela, string categoria, decimal valor)
        {
            var linha = tabela.AddRow();
            linha.Cells[0].AddParagraph(categoria);
            linha.Cells[1].AddParagraph("R$ " + valor.ToString("N2", CultureInfo("pt-BR")));
            linha.Cells[1].Format.Alignment = ParagraphAlignment.Right;
        }

        private static void AdicionarIndicadores(Section secao, ResultadoCalculo resultado)
        {
            secao.AddParagraph("R$/km: " + resultado.CustoPorKm.ToString("N2", CultureInfo("pt-BR")) +
                " · R$/funcionário: " + resultado.CustoPorFuncionario.ToString("N2", CultureInfo("pt-BR")) +
                " · R$/dia: " + resultado.CustoPorDia.ToString("N2", CultureInfo("pt-BR")));
        }

        private static string NomesVeiculos(ParametrosViagem parametros)
        {
            if (parametros.Veiculos == null || parametros.Veiculos.Count == 0)
                return "Nenhum";
            return string.Join(", ", parametros.Veiculos.Select(v => v.Nome));
        }

        private static System.Globalization.CultureInfo CultureInfo(string nome)
        {
            return new System.Globalization.CultureInfo(nome);
        }
    }
}
