using System;
using System.Windows.Input;

namespace CalculadoraViagem.App.Infraestrutura.Mvvm
{
    /// <summary>Comando simples para ViewModels (ADR-0007).</summary>
    public sealed class RelayCommand : ICommand
    {
        private readonly Action<object> _executar;
        private readonly Func<object, bool> _podeExecutar;

        public RelayCommand(Action executar, Func<bool> podeExecutar = null)
            : this(_ => executar(), podeExecutar == null ? (Func<object, bool>)null : _ => podeExecutar())
        {
        }

        public RelayCommand(Action<object> executar, Func<object, bool> podeExecutar = null)
        {
            _executar = executar ?? throw new ArgumentNullException(nameof(executar));
            _podeExecutar = podeExecutar;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _podeExecutar == null || _podeExecutar(parameter);
        }

        public void Execute(object parameter)
        {
            _executar(parameter);
        }
    }
}
