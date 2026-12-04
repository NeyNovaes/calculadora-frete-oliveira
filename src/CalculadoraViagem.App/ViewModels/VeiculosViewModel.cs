using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>Janela "Veículos": lista com Novo, Editar e Excluir (UC-04).</summary>
    public sealed class VeiculosViewModel : ObservableObject
    {
        private readonly IList<Veiculo> _veiculos;
        private readonly IDialogos _dialogos;
        private LinhaVeiculo _selecionada;

        public VeiculosViewModel(IList<Veiculo> veiculos, IDialogos dialogos)
        {
            _veiculos = veiculos;
            _dialogos = dialogos;
            Linhas = new ObservableCollection<LinhaVeiculo>();
            NovoCommand = new RelayCommand(Novo);
            EditarCommand = new RelayCommand(Editar, () => Selecionada != null);
            ExcluirCommand = new RelayCommand(Excluir, () => Selecionada != null);
            Atualizar(null);
        }

        public ObservableCollection<LinhaVeiculo> Linhas { get; }

        public LinhaVeiculo Selecionada { get { return _selecionada; } set { Set(ref _selecionada, value); } }

        public ICommand NovoCommand { get; }

        public ICommand EditarCommand { get; }

        public ICommand ExcluirCommand { get; }

        public void Novo()
        {
            var novo = _dialogos.EditarVeiculo(null, _veiculos.Select(v => v.Nome));
            if (novo == null) return;
            _veiculos.Add(novo);
            Atualizar(novo);
        }

        public void Editar()
        {
            if (Selecionada == null) return;
            var original = Selecionada.Modelo;
            var editado = _dialogos.EditarVeiculo(original, _veiculos.Select(v => v.Nome));
            if (editado == null) return;
            _veiculos[_veiculos.IndexOf(original)] = editado;
            Atualizar(editado);
        }

        public void Excluir()
        {
            if (Selecionada == null) return;
            var alvo = Selecionada.Modelo;
            if (!_dialogos.Confirmar("Excluir o veículo " + alvo.Nome + "?")) return;
            _veiculos.Remove(alvo);
            Atualizar(null);
        }

        private void Atualizar(Veiculo selecionar)
        {
            Linhas.Clear();
            foreach (var v in _veiculos.OrderBy(v => v.Nome))
            {
                Linhas.Add(new LinhaVeiculo(v));
            }
            Selecionada = selecionar == null ? null : Linhas.FirstOrDefault(l => l.Modelo.Id == selecionar.Id);
        }
    }

    /// <summary>Linha da tabela de veículos.</summary>
    public sealed class LinhaVeiculo
    {
        public LinhaVeiculo(Veiculo v)
        {
            Modelo = v;
        }

        public Veiculo Modelo { get; }

        public string Nome => Modelo.Nome;

        public string Categoria => Modelo.Categoria.Nome();

        public string Combustivel => Modelo.Combustivel.Nome();

        public string Consumo => Numeros.ParaEdicao(Modelo.KmPorLitroVazio) + " km/L";

        public string Capacidade => Modelo.CapacidadeCargaKg.ToString("N0", Numeros.PtBr) + " kg";

        public string Situacao => Modelo.AConferir ? "A conferir" : "OK";
    }
}
