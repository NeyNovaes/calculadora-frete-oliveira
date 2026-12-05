using System;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Google;
using CalculadoraViagem.App.Infraestrutura.Persistencia;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.App.Views;
using CalculadoraViagem.Core;

namespace CalculadoraViagem.App
{
    /// <summary>
    /// Inicialização do aplicativo: cultura pt-BR, TLS 1.2, verificação do .NET 4.8
    /// e tratamento global de erros (docs/06-arquitetura.md, seção 9).
    /// </summary>
    public partial class App : Application
    {
        private readonly ArquivoLogger _logger = new ArquivoLogger(PastasAplicativo.Logs);

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ConfigurarCultura();
            ConfigurarTratamentoDeErros();

            // Necessário para o Google no Windows 7 (docs/08, seção 6)
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            var ambiente = AmbienteWindows.Detectar();
            if (!InformacoesProduto.NetFramework48Instalado(ambiente.ReleaseNetFramework))
            {
                MessageBox.Show(
                    "Este computador não tem o .NET Framework 4.8.\n\n" +
                    "Instale o arquivo NDP48-x86-x64-AllOS-ENU.exe da pasta \"dependencias\" " +
                    "e abra a calculadora novamente.",
                    InformacoesProduto.Nome, MessageBoxButton.OK, MessageBoxImage.Warning);
                Shutdown(1);
                return;
            }

            SelecionarTextoAoFocar();

            var repositorio = new JsonConfigRepository(PastasAplicativo.Raiz);
            var versao = Assembly.GetExecutingAssembly().GetName().Version;
            var textoVersao = "v" + versao.Major + "." + versao.Minor + "." + versao.Build;
            var textoAmbiente = ambiente.SistemaOperacional + (ambiente.Sistema64Bits ? " · 64 bits" : " · 32 bits");
            var segredo = new SegredoDpapi(PastasAplicativo.Raiz, _logger.Erro);
            var rotas = new GoogleRotaService(segredo.LerChaveGoogle, _logger.Erro);
            var dialogos = new DialogosWpf(PastasAplicativo.Raiz, textoVersao, textoAmbiente, segredo, rotas);
            var viewModel = new MainViewModel(repositorio, dialogos, rotas);

            var janela = new MainWindow { DataContext = viewModel };
            PosicaoJanelaWpf.Aplicar(janela, viewModel.Configuracao.Janela);
            janela.Closing += (s, args) =>
            {
                viewModel.LembrarPrecos();
                viewModel.Configuracao.Janela = PosicaoJanelaWpf.Capturar(janela);
                try { repositorio.Salvar(viewModel.Configuracao); }
                catch (Exception erro) when (erro is System.IO.IOException || erro is UnauthorizedAccessException)
                {
                    _logger.Erro("Não foi possível salvar a posição da janela", erro); // não impede fechar
                }
            };
            MainWindow = janela;
            janela.Show();

            if (!string.IsNullOrEmpty(repositorio.AvisoUltimaCarga))
            {
                _logger.Erro(repositorio.AvisoUltimaCarga, null);
                dialogos.Avisar(repositorio.AvisoUltimaCarga);
            }
        }

        /// <summary>Campos de texto selecionam todo o conteúdo ao receber foco (docs/09, seção 5).</summary>
        private static void SelecionarTextoAoFocar()
        {
            EventManager.RegisterClassHandler(typeof(TextBox), UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler((s, e) => ((TextBox)s).SelectAll()));
            EventManager.RegisterClassHandler(typeof(TextBox), UIElement.PreviewMouseLeftButtonDownEvent,
                new MouseButtonEventHandler((s, e) =>
                {
                    var caixa = (TextBox)s;
                    if (caixa.IsKeyboardFocusWithin) return;
                    caixa.Focus();
                    e.Handled = true; // sem isso o clique desfaz a seleção
                }));
        }

        private static void ConfigurarCultura()
        {
            var ptBr = new CultureInfo("pt-BR");
            Thread.CurrentThread.CurrentCulture = ptBr;
            Thread.CurrentThread.CurrentUICulture = ptBr;
            CultureInfo.DefaultThreadCurrentCulture = ptBr;
            CultureInfo.DefaultThreadCurrentUICulture = ptBr;

            // Faz os bindings do WPF formatarem números e datas em pt-BR
            var idioma = XmlLanguage.GetLanguage(ptBr.IetfLanguageTag);
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement), new FrameworkPropertyMetadata(idioma));
            // Run (texto dentro de TextBlock) não é FrameworkElement e não herdava o pt-BR
            FrameworkContentElement.LanguageProperty.OverrideMetadata(
                typeof(System.Windows.Documents.TextElement), new FrameworkPropertyMetadata(idioma));
        }

        private void ConfigurarTratamentoDeErros()
        {
            DispatcherUnhandledException += AoOcorrerErroNaInterface;
            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
                _logger.Erro("Erro fatal", args.ExceptionObject as Exception);
        }

        private void AoOcorrerErroNaInterface(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            _logger.Erro("Erro não tratado na interface", e.Exception);
            MessageBox.Show(
                "Ocorreu um erro inesperado. A operação foi cancelada, mas a calculadora continua aberta.\n\n" +
                "Detalhes foram gravados em:\n" + PastasAplicativo.Logs,
                InformacoesProduto.Nome, MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
