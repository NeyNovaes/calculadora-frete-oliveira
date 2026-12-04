using System;
using System.Globalization;
using System.Net;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using CalculadoraViagem.App.Infraestrutura;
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

            var janela = new MainWindow { DataContext = new MainViewModel(ambiente) };
            MainWindow = janela;
            janela.Show();
        }

        private static void ConfigurarCultura()
        {
            var ptBr = new CultureInfo("pt-BR");
            Thread.CurrentThread.CurrentCulture = ptBr;
            Thread.CurrentThread.CurrentUICulture = ptBr;
            CultureInfo.DefaultThreadCurrentCulture = ptBr;
            CultureInfo.DefaultThreadCurrentUICulture = ptBr;

            // Faz os bindings do WPF formatarem números e datas em pt-BR
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(ptBr.IetfLanguageTag)));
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
