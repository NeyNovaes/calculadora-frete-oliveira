using System;
using System.Windows;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Lembra posição e tamanho da janela principal. Se o monitor onde ela estava não existe mais
    /// (ex.: notebook sem o segundo monitor), a janela volta a abrir centralizada.
    /// </summary>
    public static class PosicaoJanelaWpf
    {
        public const double LarguraMinima = 820;
        public const double AlturaMinima = 580;

        /// <summary>A posição é usável se tem tamanho válido e ao menos 100×50 visíveis na área de trabalho.</summary>
        public static bool Valida(PosicaoJanela p, double telaEsquerda, double telaTopo, double telaLargura, double telaAltura)
        {
            if (p == null) return false;
            if (double.IsNaN(p.Esquerda) || double.IsNaN(p.Topo) || double.IsNaN(p.Largura) || double.IsNaN(p.Altura)) return false;
            if (p.Largura < LarguraMinima || p.Altura < AlturaMinima) return false;
            var visivelX = Math.Min(p.Esquerda + p.Largura, telaEsquerda + telaLargura) - Math.Max(p.Esquerda, telaEsquerda);
            var visivelY = Math.Min(p.Topo + p.Altura, telaTopo + telaAltura) - Math.Max(p.Topo, telaTopo);
            return visivelX >= 100 && visivelY >= 50 && p.Topo >= telaTopo; // barra de título acessível
        }

        public static void Aplicar(Window janela, PosicaoJanela p)
        {
            if (!Valida(p, SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
                    SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight)) return;
            janela.WindowStartupLocation = WindowStartupLocation.Manual;
            janela.Left = p.Esquerda;
            janela.Top = p.Topo;
            janela.Width = p.Largura;
            janela.Height = p.Altura;
            if (p.Maximizada) janela.WindowState = WindowState.Maximized;
        }

        public static PosicaoJanela Capturar(Window janela)
        {
            var r = janela.WindowState == WindowState.Normal
                ? new Rect(janela.Left, janela.Top, janela.ActualWidth, janela.ActualHeight)
                : janela.RestoreBounds;
            return new PosicaoJanela
            {
                Esquerda = r.Left,
                Topo = r.Top,
                Largura = r.Width,
                Altura = r.Height,
                Maximizada = janela.WindowState == WindowState.Maximized
            };
        }
    }
}
