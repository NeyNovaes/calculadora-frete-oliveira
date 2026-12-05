using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura.Mvvm;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>Comparação A × B e ações sobre os cenários.</summary>
    public sealed class ComparacaoViewModel : ObservableObject
    {
        private CenarioEstimativa _cenarioA;
        private CenarioEstimativa _cenarioB;
        private readonly Func<CenarioEstimativa> _obterAtual;
        private readonly Action _limpar;
        private readonly Action _trocarAComAtual;

        public ComparacaoViewModel(CenarioEstimativa a, CenarioEstimativa b,
            Func<CenarioEstimativa> obterAtual, Action limpar, Action trocarAComAtual)
        {
            _cenarioA = a;
            _cenarioB = b;
            _obterAtual = obterAtual;
            _limpar = limpar;
            _trocarAComAtual = trocarAComAtual;
            LimparCommand = new RelayCommand(Limpar);
            TrocarAComAtualCommand = new RelayCommand(TrocarAComAtual);
            AtualizarLinhas();
        }

        public ICommand LimparCommand { get; private set; }
        public ICommand TrocarAComAtualCommand { get; private set; }

        public bool TemComparacao { get { return _cenarioA != null && _cenarioB != null; } }
        public string RotuloA { get { return _cenarioA == null ? "Cenário A" : _cenarioA.Rotulo; } }
        public string RotuloB { get { return _cenarioB == null ? "Cenário B" : _cenarioB.Rotulo; } }
        public ObservableCollection<DiferencaCenario> Linhas { get; private set; } = new ObservableCollection<DiferencaCenario>();
        public string ResumoMaisBarato
        {
            get
            {
                if (!TemComparacao) return "Nenhum cenário salvo.";
                if (_cenarioA.Resultado.Total == _cenarioB.Resultado.Total) return "Os dois cenários têm o mesmo custo.";
                return _cenarioA.Resultado.Total < _cenarioB.Resultado.Total
                    ? "Cenário A é mais barato"
                    : "Cenário B é mais barato";
            }
        }

        public void AtualizarAtual(CenarioEstimativa atual)
        {
            _cenarioB = atual;
            OnPropertyChanged(string.Empty);
            AtualizarLinhas();
        }

        private void TrocarAComAtual()
        {
            _trocarAComAtual();
            var atual = _obterAtual();
            if (atual != null)
            {
                _cenarioA = atual;
                _cenarioB = atual;
            }
            OnPropertyChanged(string.Empty);
            AtualizarLinhas();
        }

        private void Limpar()
        {
            _limpar();
            _cenarioA = null;
            _cenarioB = null;
            OnPropertyChanged(string.Empty);
            AtualizarLinhas();
        }

        private void AtualizarLinhas()
        {
            Linhas.Clear();
            if (!TemComparacao) return;

            var ra = _cenarioA.Resultado;
            var rb = _cenarioB.Resultado;
            Adicionar("Combustível", ra.Combustivel, rb.Combustivel);
            Adicionar("Pedágio", ra.Pedagio, rb.Pedagio);
            Adicionar("Hospedagem", ra.Hospedagem, rb.Hospedagem);
            Adicionar("Alimentação", ra.Alimentacao, rb.Alimentacao);
            Adicionar("Horas extras", ra.HorasExtras, rb.HorasExtras);
            Adicionar("Desgaste", ra.Desgaste, rb.Desgaste);
            Adicionar("Extras", ra.Extras, rb.Extras);
            Adicionar("Subtotal", ra.Subtotal, rb.Subtotal);
            Adicionar("Contingência", ra.Contingencia, rb.Contingencia);
            Adicionar("CUSTO TOTAL", ra.Total, rb.Total);
            Adicionar("Lucro", ra.Lucro, rb.Lucro);
            Adicionar("PREÇO AO CLIENTE", ra.PrecoSugeridoCliente, rb.PrecoSugeridoCliente);
        }

        private void Adicionar(string categoria, decimal a, decimal b)
        {
            var diferenca = b - a;
            decimal percentual = 0m;
            if (a != 0m) percentual = diferenca / a * 100m;
            Linhas.Add(new DiferencaCenario
            {
                Categoria = categoria,
                ValorA = a,
                ValorB = b,
                Diferenca = diferenca,
                Percentual = percentual
            });
        }
    }
}
