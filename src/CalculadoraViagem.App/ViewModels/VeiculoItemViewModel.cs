using System;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>Veículo na lista de seleção da janela principal.</summary>
    public sealed class VeiculoItemViewModel : ObservableObject
    {
        private readonly Action _aoMudarSelecao;
        private bool _selecionado;

        public VeiculoItemViewModel(Veiculo veiculo, bool selecionado, Action aoMudarSelecao)
        {
            Modelo = veiculo;
            _selecionado = selecionado;
            _aoMudarSelecao = aoMudarSelecao;
        }

        public Veiculo Modelo { get; }

        public bool Selecionado
        {
            get { return _selecionado; }
            set
            {
                if (Set(ref _selecionado, value)) _aoMudarSelecao?.Invoke();
            }
        }

        public string Nome => Modelo.Nome;

        /// <summary>Ex.: "gasolina · 12 km/L · 650 kg · pedágio 2×".</summary>
        public string Detalhes
        {
            get
            {
                var texto = Modelo.Combustivel.Nome() + " · " + Numeros.ParaEdicao(Modelo.KmPorLitroVazio) + " km/L · " +
                            Modelo.CapacidadeCargaKg.ToString("N0", Numeros.PtBr) + " kg";
                if (Modelo.MultiplicadorPedagio != 1m) texto += " · pedágio " + Numeros.ParaEdicao(Modelo.MultiplicadorPedagio) + "×";
                return texto;
            }
        }

        public bool AConferir => Modelo.AConferir;
    }
}
