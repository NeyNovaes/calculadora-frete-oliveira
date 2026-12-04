using System;
using System.Collections.Generic;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    /// <summary>Rota automática na janela principal (UC-02, UC-03, RN-09).</summary>
    public class MainViewModelRotaTests
    {
        private readonly RepositorioFalso _repo = new RepositorioFalso(Fabrica.Config(Fabrica.Picape()));
        private readonly DialogosFalsos _dialogos = new DialogosFalsos();
        private readonly RotasFalsas _rotas = new RotasFalsas
        {
            AoSugerir = t => new List<SugestaoEndereco> { new SugestaoEndereco("id-" + t, t + " - SP, Brasil") },
            AoCalcular = (o, d) => new Rota { DistanciaIdaKm = 300m, DuracaoIda = TimeSpan.FromMinutes(250), PedagioIdaEstimado = 25.40m }
        };

        private MainViewModel Criar() =>
            new MainViewModel(_repo, _dialogos, _rotas, () => new DateTime(2026, 12, 4, 14, 32, 0), Fabrica.SemEspera);

        private static void Escolher(EnderecoViewModel campo, string texto)
        {
            campo.Texto = texto;
            campo.Escolhido = campo.Sugestoes[0];
        }

        [Fact]
        public void Escolher_origem_e_destino_preenche_distancia_e_pedagio()
        {
            var vm = Criar();

            Escolher(vm.Origem, "Campinas");
            Assert.Equal(0, _rotas.Rotas); // só com os dois
            Escolher(vm.Destino, "Santos");

            Assert.Equal(1, _rotas.Rotas);
            Assert.Equal("300", vm.DistanciaIda);
            Assert.Equal("25,4", vm.Pedagio);
            Assert.Equal("Google: 300,0 km na ida · 4 h 10 min · pedágio R$ 25,40 (carro)", vm.InfoRota);
            Assert.Equal("direção na ida: 4 h 10 min", vm.DuracaoIdaTexto);
            Assert.Equal("Rota calculada pelo Google · 04/12/2026 14:32", vm.Status);
            Assert.Null(vm.MensagemRota);
            Assert.False(vm.CalculandoRota);
            Assert.Null(vm.ErroDe(nameof(vm.DistanciaIda)));
        }

        [Fact]
        public void Rota_sem_valor_de_pedagio_mantem_o_campo_manual()
        {
            _rotas.AoCalcular = (o, d) => new Rota { DistanciaIdaKm = 120m, PedagioIdaEstimado = null };
            var vm = Criar();
            vm.Pedagio = "9";

            Escolher(vm.Origem, "Campinas");
            Escolher(vm.Destino, "Santos");

            Assert.Equal("9", vm.Pedagio);
            Assert.Contains("o Google não informou o valor", vm.InfoRota);
        }

        [Fact]
        public void Rota_sem_pedagio_zera_o_campo()
        {
            _rotas.AoCalcular = (o, d) => new Rota { DistanciaIdaKm = 120m, PedagioIdaEstimado = 0m };
            var vm = Criar();
            vm.Pedagio = "9";

            Escolher(vm.Origem, "Campinas");
            Escolher(vm.Destino, "Santos");

            Assert.Equal("0", vm.Pedagio);
            Assert.EndsWith("sem pedágio previsto", vm.InfoRota);
        }

        [Fact] // CT-20, RN-09
        public void Falha_do_Google_mantem_o_modo_manual()
        {
            _rotas.AoCalcular = (o, d) => { throw new FalhaRotaException(TipoFalhaRota.SemConexao); };
            var vm = Criar();
            vm.DistanciaIda = "150";

            Escolher(vm.Origem, "Campinas");
            Escolher(vm.Destino, "Santos");

            Assert.Equal("150", vm.DistanciaIda);
            Assert.Equal("Sem conexão. Digite a distância manualmente.", vm.MensagemRota);
            Assert.Null(vm.InfoRota);
            Assert.True(vm.TentarRotaCommand.CanExecute(null));

            _rotas.AoCalcular = (o, d) => new Rota { DistanciaIdaKm = 300m, PedagioIdaEstimado = 0m };
            vm.TentarRotaCommand.Execute(null);

            Assert.Equal("300", vm.DistanciaIda);
            Assert.Null(vm.MensagemRota);
        }

        [Fact]
        public void Distancia_alterada_a_mao_depois_da_rota()
        {
            var vm = Criar();
            Escolher(vm.Origem, "Campinas");
            Escolher(vm.Destino, "Santos");

            vm.DistanciaIda = "320";

            Assert.Equal("Distância alterada à mão (o Google indicou 300 km).", vm.InfoRota);
        }

        [Fact]
        public void Sem_chave_avisa_e_nao_chama_o_Google()
        {
            _rotas.Disponivel = false;
            var vm = Criar();

            vm.Origem.Texto = "Campinas";

            Assert.False(vm.RotaAutomatica);
            Assert.Equal("Rota automática desativada. Configure a chave do Google ou digite a distância.", vm.MensagemRota);
            Assert.Empty(_rotas.TextosSugeridos);
        }

        [Fact]
        public void Configurar_a_chave_tira_o_aviso()
        {
            _rotas.Disponivel = false;
            var vm = Criar();
            _dialogos.AoEditarConfiguracoes = c => { _rotas.Disponivel = true; return true; };

            vm.ConfiguracoesCommand.Execute(null);

            Assert.True(vm.RotaAutomatica);
            Assert.Null(vm.MensagemRota);
        }

        [Fact] // RF-06
        public void Ver_rota_abre_o_Google_Maps_no_navegador()
        {
            var vm = Criar();
            Assert.False(vm.VerRotaCommand.CanExecute(null) && string.IsNullOrEmpty(vm.Destino.Texto));
            Escolher(vm.Origem, "Campinas");
            vm.Destino.Definir("São Paulo, SP");

            vm.VerRotaCommand.Execute(null);

            Assert.Equal(
                "https://www.google.com/maps/dir/?api=1&travelmode=driving&origin=Campinas%20-%20SP%2C%20Brasil" +
                "&destination=S%C3%A3o%20Paulo%2C%20SP&origin_place_id=id-Campinas",
                Assert.Single(_dialogos.UrlsAbertas));
        }

        [Fact]
        public void Ver_rota_exige_origem_e_destino()
        {
            var vm = Criar();
            vm.Origem.Definir("");

            Assert.False(vm.VerRotaCommand.CanExecute(null));
        }

        [Fact]
        public void Nova_limpa_a_rota_e_volta_a_cidade_sede()
        {
            _repo.Config.CidadeSede = "Sede, SP";
            var vm = Criar();
            Escolher(vm.Origem, "Campinas");
            Escolher(vm.Destino, "Santos");

            vm.Nova();

            Assert.Equal("Sede, SP", vm.Origem.Texto);
            Assert.Null(vm.Origem.Escolhido);
            Assert.Equal(string.Empty, vm.Destino.Texto);
            Assert.Null(vm.InfoRota);
            Assert.Equal(string.Empty, vm.DuracaoIdaTexto);
        }

        [Theory]
        [InlineData(250, "4 h 10 min")]
        [InlineData(45, "45 min")]
        [InlineData(120, "2 h")]
        [InlineData(0.6, "1 min")]
        public void Formata_duracao(double minutos, string esperado)
        {
            Assert.Equal(esperado, MainViewModel.FormatarDuracao(TimeSpan.FromMinutes(minutos)));
        }
    }
}
