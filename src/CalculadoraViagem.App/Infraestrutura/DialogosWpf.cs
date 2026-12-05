using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.Win32;
using CalculadoraViagem.Core.Exportacao;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.App.Views;
using CalculadoraViagem.Core;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>Implementação real de <see cref="IDialogos"/>: abre janelas modais do WPF.</summary>
    public sealed class DialogosWpf : IDialogos
    {
        private readonly string _pastaDados;
        private readonly string _versao;
        private readonly string _ambiente;
        private readonly ISegredoService _segredo;
        private readonly IRotaService _rotas;

        public DialogosWpf(string pastaDados, string versao, string ambiente, ISegredoService segredo, IRotaService rotas)
        {
            _segredo = segredo;
            _rotas = rotas;
            _pastaDados = pastaDados;
            _versao = versao;
            _ambiente = ambiente;
        }

        public Veiculo EditarVeiculo(Veiculo existente, IEnumerable<string> nomesEmUso)
        {
            var vm = new VeiculoEditorViewModel(existente, nomesEmUso);
            var janela = new VeiculoEditorWindow { DataContext = vm, Owner = Dono() };
            vm.FecharSolicitado += (s, salvo) => janela.DialogResult = salvo;
            return janela.ShowDialog() == true ? vm.Resultado : null;
        }

        public void GerenciarVeiculos(IList<Veiculo> veiculos)
        {
            var vm = new VeiculosViewModel(veiculos, this);
            var janela = new VeiculosWindow { DataContext = vm, Owner = Dono() };
            janela.ShowDialog();
        }

        public bool EditarConfiguracoes(Configuracao configuracao)
        {
            var vm = new ConfiguracoesViewModel(configuracao, _pastaDados, _versao, _ambiente, _segredo, _rotas, AbrirUrl);
            var janela = new ConfiguracoesWindow { DataContext = vm, Owner = Dono() };
            vm.FecharSolicitado += (s, salvo) => janela.DialogResult = salvo;
            return janela.ShowDialog() == true;
        }

        public bool Confirmar(string mensagem)
        {
            return Mensagem(mensagem, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
        }

        public void Avisar(string mensagem)
        {
            Mensagem(mensagem, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
        }

        public void AbrirManual()
        {
            // O manual vai embutido no .exe; é copiado para a pasta temporária e aberto no navegador
            var recurso = Application.GetResourceStream(new Uri("Recursos/Manual.html", UriKind.Relative));
            if (recurso == null) return;
            var caminho = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CalculadoraViagem-Manual.html");
            try
            {
                using (var origem = recurso.Stream)
                using (var destino = System.IO.File.Create(caminho))
                {
                    origem.CopyTo(destino);
                }
            }
            catch (Exception e) when (e is System.IO.IOException || e is UnauthorizedAccessException)
            {
                Avisar("Não foi possível abrir o manual.");
                return;
            }
            AbrirUrl(caminho);
        }

        public void AbrirUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception e) when (e is Win32Exception || e is InvalidOperationException)
            {
                Avisar("Não foi possível abrir o navegador. Endereço:\n" + url);
            }
        }

        public void CopiarTexto(string texto)
        {
            try
            {
                Clipboard.SetText(texto ?? string.Empty);
            }
            catch (Exception e) when (e is Win32Exception || e is InvalidOperationException)
            {
                Avisar("Não foi possível copiar o texto para a área de transferência.");
            }
        }

        public string EscolherArquivoPdf(string nomeSugerido)
        {
            var pasta = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Estimativas de Viagem");
            if (!System.IO.Directory.Exists(pasta))
            {
                try { System.IO.Directory.CreateDirectory(pasta); }
                catch (System.IO.IOException) { }
                catch (UnauthorizedAccessException) { }
            }

            var dialogo = new SaveFileDialog
            {
                Title = "Exportar estimativa em PDF",
                Filter = "Arquivo PDF (*.pdf)|*.pdf",
                DefaultExt = ".pdf",
                AddExtension = true,
                InitialDirectory = System.IO.Directory.Exists(pasta) ? pasta : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                FileName = nomeSugerido
            };
            return dialogo.ShowDialog() == true ? dialogo.FileName : null;
        }

        public bool PerguntarAbrirArquivo(string caminho)
        {
            return Confirmar("PDF salvo em:\n" + caminho + "\n\nDeseja abrir o arquivo?");
        }

        public void ImprimirResumo(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
            string origem, string destino)
        {
            var dialogo = new PrintDialog();
            if (dialogo.ShowDialog() != true) return;

            var texto = new ResumoTexto().Gerar(parametros, resultado, data, origem, destino, false);
            var documento = new FlowDocument
            {
                PagePadding = new Thickness(50),
                FontFamily = new System.Windows.Media.FontFamily("Consolas"), // monoespaçada: alinha os pontilhados
                FontSize = 11
            };
            foreach (var linha in texto.Split(new[] { Environment.NewLine }, StringSplitOptions.None))
                documento.Blocks.Add(new Paragraph(new Run(linha)));

            var paginator = ((IDocumentPaginatorSource)documento).DocumentPaginator;
            dialogo.PrintDocument(paginator, "Estimativa de custo de viagem");
        }

        public void CompararCenarios(ComparacaoViewModel comparacao)
        {
            var janela = new ComparacaoWindow { DataContext = comparacao, Owner = Dono() };
            janela.ShowDialog();
        }

        private static MessageBoxResult Mensagem(string texto, MessageBoxButton botoes, MessageBoxImage icone, MessageBoxResult padrao)
        {
            var dono = Dono();
            return dono == null
                ? MessageBox.Show(texto, InformacoesProduto.Nome, botoes, icone, padrao)
                : MessageBox.Show(dono, texto, InformacoesProduto.Nome, botoes, icone, padrao);
        }

        // Janela ativa (a de Veículos, quando o cadastro é aberto a partir dela)
        private static Window Dono()
        {
            var app = Application.Current;
            if (app == null) return null;
            return app.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? app.MainWindow;
        }
    }
}
