using System.Collections.Generic;
using System.Linq;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class VeiculosViewModelTests
    {
        private readonly List<Veiculo> _lista = new List<Veiculo> { Fabrica.Picape(), Fabrica.Caminhao() };
        private readonly DialogosFalsos _dialogos = new DialogosFalsos();

        [Fact]
        public void Lista_em_ordem_alfabetica_com_situacao()
        {
            _lista[1].AConferir = true;
            var vm = new VeiculosViewModel(_lista, _dialogos);

            Assert.Equal(new[] { "Caminhão", "Picape de exemplo" }, vm.Linhas.Select(l => l.Nome));
            var caminhao = vm.Linhas[0];
            Assert.Equal("A conferir", caminhao.Situacao);
            Assert.Equal("OK", vm.Linhas[1].Situacao);
            Assert.Equal("4,5 km/L", caminhao.Consumo);
            Assert.Equal("9.500 kg", caminhao.Capacidade);
            Assert.Equal("diesel", caminhao.Combustivel);
            Assert.Null(vm.Selecionada);
            Assert.False(vm.EditarCommand.CanExecute(null));
        }

        [Fact]
        public void Novo_adiciona_e_seleciona()
        {
            var novo = Fabrica.Picape();
            novo.Nome = "Veículo leve de exemplo";
            _dialogos.AoEditarVeiculo = (e, n) => novo;
            var vm = new VeiculosViewModel(_lista, _dialogos);

            vm.NovoCommand.Execute(null);

            Assert.Contains(novo, _lista);
            Assert.Same(novo, vm.Selecionada.Modelo);
        }

        [Fact]
        public void Editar_substitui_no_mesmo_lugar()
        {
            var vm = new VeiculosViewModel(_lista, _dialogos);
            vm.Selecionada = vm.Linhas.Single(l => l.Nome == "Picape de exemplo");
            Veiculo recebido = null;
            var editado = Fabrica.Picape();
            editado.Id = _lista[0].Id;
            _dialogos.AoEditarVeiculo = (e, n) => { recebido = e; return editado; };
            var original = _lista[0];

            vm.EditarCommand.Execute(null);

            Assert.Same(original, recebido);
            Assert.Same(editado, _lista[0]);
            Assert.Equal(2, _lista.Count);
            Assert.Same(editado, vm.Selecionada.Modelo);
        }

        [Fact]
        public void Excluir_pede_confirmacao()
        {
            var vm = new VeiculosViewModel(_lista, _dialogos);
            vm.Selecionada = vm.Linhas.Single(l => l.Nome == "Picape de exemplo");
            _dialogos.RespostaConfirmar = false;

            vm.ExcluirCommand.Execute(null);

            Assert.Equal(2, _lista.Count);
            Assert.Equal("Excluir o veículo Picape de exemplo?", _dialogos.Confirmacoes.Single());

            _dialogos.RespostaConfirmar = true;
            vm.ExcluirCommand.Execute(null);

            Assert.Single(_lista);
            Assert.Null(vm.Selecionada);
            Assert.Single(vm.Linhas);
        }
    }
}
