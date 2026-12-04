using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace CalculadoraViagem.App.Infraestrutura.Mvvm
{
    /// <summary>
    /// ViewModel que expõe erros por campo ao WPF (borda vermelha + mensagem).
    /// </summary>
    public abstract class ViewModelComErros : ObservableObject, INotifyDataErrorInfo
    {
        private Dictionary<string, List<string>> _erros = new Dictionary<string, List<string>>();

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public bool HasErrors => _erros.Count > 0;

        public IEnumerable GetErrors(string propertyName)
        {
            List<string> lista;
            if (propertyName != null && _erros.TryGetValue(propertyName, out lista)) return lista;
            return Enumerable.Empty<string>();
        }

        /// <summary>Primeira mensagem de erro do campo, ou null.</summary>
        public string ErroDe(string propriedade)
        {
            List<string> lista;
            return _erros.TryGetValue(propriedade, out lista) ? lista.FirstOrDefault() : null;
        }

        /// <summary>Substitui todos os erros e avisa a tela só dos campos que mudaram.</summary>
        protected void DefinirErros(Dictionary<string, List<string>> novos)
        {
            var antigos = _erros;
            _erros = novos;
            var afetados = antigos.Keys.Union(novos.Keys)
                .Where(k => !antigos.ContainsKey(k) || !novos.ContainsKey(k) || !antigos[k].SequenceEqual(novos[k]))
                .ToList();
            foreach (var campo in afetados)
            {
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(campo));
            }
            if (afetados.Count > 0) OnPropertyChanged(nameof(HasErrors));
        }

        protected static void Adicionar(Dictionary<string, List<string>> erros, string campo, string mensagem)
        {
            List<string> lista;
            if (!erros.TryGetValue(campo, out lista))
            {
                lista = new List<string>();
                erros[campo] = lista;
            }
            if (!lista.Contains(mensagem)) lista.Add(mensagem);
        }
    }
}
