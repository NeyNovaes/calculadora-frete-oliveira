using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CalculadoraViagem.App.Infraestrutura.Mvvm
{
    /// <summary>Base de ViewModels com notificação de propriedade (ADR-0007).</summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Atribui e notifica. Retorna true se o valor mudou.</summary>
        protected bool Set<T>(ref T campo, T valor, [CallerMemberName] string nome = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
            campo = valor;
            OnPropertyChanged(nome);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string nome = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
        }
    }
}
