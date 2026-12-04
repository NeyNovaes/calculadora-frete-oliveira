using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class EnderecoViewModelTests
    {
        private readonly RotasFalsas _rotas = new RotasFalsas
        {
            AoSugerir = t => new List<SugestaoEndereco> { new SugestaoEndereco("id-" + t, t + " - SP, Brasil") }
        };

        private readonly List<TaskCompletionSource<bool>> _esperas = new List<TaskCompletionSource<bool>>();

        public EnderecoViewModelTests()
        {
            // Continuações na mesma thread: o teste controla quando a espera termina
            SynchronizationContext.SetSynchronizationContext(null);
        }

        private Task EsperaControlada(TimeSpan t, CancellationToken ct)
        {
            Assert.Equal(EnderecoViewModel.Espera, t);
            var tcs = new TaskCompletionSource<bool>();
            ct.Register(() => tcs.TrySetCanceled());
            _esperas.Add(tcs);
            return tcs.Task;
        }

        [Fact] // CT-24
        public void Digitacao_rapida_faz_uma_unica_chamada()
        {
            var vm = new EnderecoViewModel(_rotas, EsperaControlada);

            vm.Texto = "C";
            vm.Texto = "Ca";
            vm.Texto = "Cam";
            vm.Texto = "Camp";
            foreach (var e in _esperas) e.TrySetResult(true);

            Assert.Equal(new[] { "Camp" }, _rotas.TextosSugeridos);
            Assert.True(vm.ListaAberta);
            Assert.Equal("Camp - SP, Brasil", vm.Sugestoes[0].Texto);
        }

        [Fact]
        public void Menos_de_3_letras_nao_sugere()
        {
            var vm = new EnderecoViewModel(_rotas, Fabrica.SemEspera);

            vm.Texto = "Ca ";

            Assert.Empty(_rotas.TextosSugeridos);
            Assert.False(vm.ListaAberta);
        }

        [Fact]
        public void Sem_chave_nao_sugere()
        {
            _rotas.Disponivel = false;
            var vm = new EnderecoViewModel(_rotas, Fabrica.SemEspera);

            vm.Texto = "Campinas";

            Assert.Empty(_rotas.TextosSugeridos);
        }

        [Fact]
        public void Escolher_preenche_o_texto_fecha_a_lista_e_troca_o_token()
        {
            var vm = new EnderecoViewModel(_rotas, Fabrica.SemEspera);
            var avisos = 0;
            vm.EscolhaMudou += (s, e) => avisos++;
            vm.Texto = "Campinas";

            vm.Escolhido = vm.Sugestoes[0];

            Assert.Equal("Campinas - SP, Brasil", vm.Texto);
            Assert.False(vm.ListaAberta);
            Assert.Empty(vm.Sugestoes);
            Assert.Equal(1, avisos);
            Assert.Single(_rotas.TextosSugeridos); // escolher não pede sugestões de novo

            vm.Texto = "Santos";
            Assert.Null(vm.Escolhido); // editar desfaz a escolha
            Assert.Equal(2, avisos);
            Assert.NotEqual(_rotas.Tokens[0], _rotas.Tokens[1]);
        }

        [Fact]
        public void Escolha_nula_da_lista_e_ignorada()
        {
            var vm = new EnderecoViewModel(_rotas, Fabrica.SemEspera);
            vm.Texto = "Campinas";
            vm.Escolhido = vm.Sugestoes[0];

            vm.Escolhido = null;

            Assert.NotNull(vm.Escolhido);
        }

        [Fact]
        public void Falha_do_Google_e_avisada()
        {
            _rotas.AoSugerir = t => { throw new FalhaRotaException(TipoFalhaRota.CotaExcedida); };
            var vm = new EnderecoViewModel(_rotas, Fabrica.SemEspera);
            FalhaRotaException recebida = null;
            vm.Falhou += (s, e) => recebida = e;

            vm.Texto = "Campinas";

            Assert.Equal(TipoFalhaRota.CotaExcedida, recebida.Tipo);
            Assert.False(vm.ListaAberta);
        }

        [Fact]
        public void Definir_nao_sugere_e_Esc_fecha()
        {
            var vm = new EnderecoViewModel(_rotas, Fabrica.SemEspera);

            vm.Definir("Sede, SP");
            Assert.Empty(_rotas.TextosSugeridos);
            Assert.Equal("Sede, SP", vm.Texto);

            vm.Texto = "Campinas";
            Assert.True(vm.ListaAberta);
            vm.FecharLista();
            Assert.False(vm.ListaAberta);
        }
    }
}
