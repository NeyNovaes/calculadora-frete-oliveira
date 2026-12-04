using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.Views
{
    /// <summary>
    /// Só navegação de teclado e mouse da lista de sugestões (comportamento visual).
    /// A escolha em si fica no <see cref="EnderecoViewModel"/>: ↓ entra na lista, Enter ou clique escolhe, Esc fecha.
    /// </summary>
    public partial class CampoEndereco : UserControl
    {
        public CampoEndereco()
        {
            InitializeComponent();
        }

        private EnderecoViewModel Modelo => DataContext as EnderecoViewModel;

        private void AoTeclarNaCaixa(object sender, KeyEventArgs e)
        {
            if (Modelo == null || !Modelo.ListaAberta) return;
            if (e.Key == Key.Down && Lista.Items.Count > 0)
            {
                Lista.SelectedIndex = 0;
                var item = (ListBoxItem)Lista.ItemContainerGenerator.ContainerFromIndex(0);
                item?.Focus();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter && Lista.Items.Count > 0)
            {
                Escolher((SugestaoEndereco)Lista.Items[0]);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                Modelo.FecharLista();
                e.Handled = true;
            }
        }

        private void AoTeclarNaLista(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Lista.SelectedItem != null)
            {
                Escolher((SugestaoEndereco)Lista.SelectedItem);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                Modelo?.FecharLista();
                Caixa.Focus();
                e.Handled = true;
            }
        }

        private void AoClicarNaLista(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(Lista, (DependencyObject)e.OriginalSource) as ListBoxItem;
            if (item != null) Escolher((SugestaoEndereco)item.DataContext);
        }

        private void Escolher(SugestaoEndereco sugestao)
        {
            if (Modelo == null) return;
            Modelo.Escolhido = sugestao;
            Caixa.Focus();
            Caixa.CaretIndex = Caixa.Text.Length;
        }
    }
}
