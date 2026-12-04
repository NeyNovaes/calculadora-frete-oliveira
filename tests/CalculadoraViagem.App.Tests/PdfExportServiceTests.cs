using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using CalculadoraViagem.App.Infraestrutura.Exportacao;
using CalculadoraViagem.Core;
using CalculadoraViagem.Core.Modelos;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;
using PdfSharp.Pdf.IO;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class PdfExportServiceTests
    {
        [Fact]
        public void Exemplo1_gera_pdf_com_totais_da_tela()
        {
            var pasta = Path.Combine(Path.GetTempPath(), "CalculadoraViagemPdf_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(pasta);
            var caminho = Path.Combine(pasta, "exemplo1.pdf");

            try
            {
                var parametros = Exemplo1();
                parametros.Descricao = "Visita a clientes da região";
                var resultado = CalculadoraCustos.Calcular(parametros);
                new PdfExportService().ExportarPdf(parametros, resultado,
                    new DateTime(2026, 12, 4, 14, 32, 0),
                    "Sede", "Destino", false, caminho);

                var bytes = File.ReadAllBytes(caminho);
                Assert.True(bytes.Length > 1000);
                Assert.StartsWith("%PDF", Encoding.ASCII.GetString(bytes, 0, Math.Min(bytes.Length, 8)));

                var texto = Encoding.GetEncoding("Windows-1252").GetString(File.ReadAllBytes(caminho));
                Assert.Contains("1.236,28", texto);
                Assert.Contains("1.359,91", texto);
            }
            finally
            {
                if (Directory.Exists(pasta))
                    Directory.Delete(pasta, true);
            }
        }

        [Fact]
        public void Versao_cliente_nao_tem_custos_internos()
        {
            var pasta = Path.Combine(Path.GetTempPath(), "CalculadoraViagemPdf_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(pasta);
            var caminho = Path.Combine(pasta, "cliente.pdf");

            try
            {
                var parametros = Exemplo1();
                var resultado = CalculadoraCustos.Calcular(parametros);
                new PdfExportService().ExportarPdf(parametros, resultado,
                    new DateTime(2026, 12, 4, 14, 32, 0),
                    "Sede", "Destino", true, caminho);

                var texto = Encoding.GetEncoding("Windows-1252").GetString(File.ReadAllBytes(caminho));
                Assert.Contains("1.359,91", texto);
                Assert.DoesNotContain("Lucro", texto);
                Assert.DoesNotContain("Combustível", texto);
                Assert.DoesNotContain("CUSTO TOTAL", texto);
            }
            finally
            {
                if (Directory.Exists(pasta))
                    Directory.Delete(pasta, true);
            }
        }

        private static string ExtrairTexto(string caminho)
        {
            var documento = PdfReader.Open(caminho, PdfDocumentOpenMode.ReadOnly);
            var texto = new StringBuilder();
            foreach (PdfPage pagina in documento.Pages)
            {
                var conteudo = ContentReader.ReadContent(pagina);
                var partes = new List<CObject>();
                Coletar(pagina, conteudo, texto);
            }
            return texto.ToString();
        }

        private static void Coletar(PdfPage pagina, CObject objeto, StringBuilder texto)
        {
            var sequencia = objeto as CSequence;
            if (sequencia != null)
            {
                foreach (var item in sequencia)
                    Coletar(pagina, item, texto);
                return;
            }

            var literal = objeto as CString;
            if (literal != null)
            {
                texto.Append(literal.Value);
                texto.Append(" ");
            }
        }

        private static ParametrosViagem Exemplo1()
        {
            var parametros = new ParametrosViagem
            {
                Tipo = TipoViagem.Vendas,
                DistanciaIdaKm = 300m,
                CargaIdaPercentual = 0m,
                CargaVoltaPercentual = 0m,
                Funcionarios = 2,
                Dias = 2,
                TipoQuarto = TipoQuarto.Compartilhado,
                PessoasPorQuarto = 2,
                DiariaHotel = 180m,
                AlimentacaoPessoaDia = 80m,
                PedagioIdaCarro = 25.40m,
                Estacionamento = 20m,
                ContingenciaPercentual = 10m,
                MargemLucroPercentual = 10m
            };
            parametros.Veiculos.Add(Fabrica.Strada());
            parametros.PrecoLitro[Combustivel.Gasolina] = 6.29m;
            return parametros;
        }
    }
}
