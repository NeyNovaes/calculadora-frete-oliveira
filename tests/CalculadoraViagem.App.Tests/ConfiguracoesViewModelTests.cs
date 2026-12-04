using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class ConfiguracoesViewModelTests
    {
        private readonly Configuracao _config = Configuracao.Padrao();

        private readonly SegredoFalso _segredo = new SegredoFalso();
        private readonly RotasFalsas _rotas = new RotasFalsas();
        private readonly DialogosFalsos _dialogos = new DialogosFalsos();

        private ConfiguracoesViewModel Criar() =>
            new ConfiguracoesViewModel(_config, @"C:\dados", "v0.3.0", "Windows", _segredo, _rotas, _dialogos.AbrirUrl);

        [Fact]
        public void Mostra_os_valores_atuais()
        {
            _config.PrecoLitroPadrao[Combustivel.Diesel] = 6.05m;
            var vm = Criar();

            Assert.Equal("6,05", vm.PrecoDiesel);
            Assert.Equal(string.Empty, vm.PrecoGasolina);
            Assert.Equal("70", vm.CargaIda);
            Assert.Equal("40", vm.CargaIdaVendas);
            Assert.Equal("0", vm.CargaVolta);
            Assert.Equal("2", vm.PessoasPorQuarto);
            Assert.Equal(@"C:\dados", vm.PastaDados);
        }

        [Fact]
        public void Salvar_grava_na_configuracao_e_fecha()
        {
            var vm = Criar();
            bool? fechou = null;
            vm.FecharSolicitado += (s, salvo) => fechou = salvo;
            vm.CidadeSede = "  Sede, UF ";
            vm.PrecoGasolina = "6,29";
            vm.ValorHoraExtra = "35";
            vm.CargaIdaVendas = "45";
            vm.MargemLucro = "15";

            vm.SalvarCommand.Execute(null);

            Assert.True(fechou);
            Assert.Equal("Sede, UF", _config.CidadeSede);
            Assert.Equal(6.29m, _config.PrecoLitroPadrao[Combustivel.Gasolina]);
            Assert.Equal(35m, _config.ValorHoraExtraPadrao);
            Assert.Equal(45m, _config.CargaIdaPadraoVendas);
            Assert.Equal(15m, _config.MargemLucroPadrao);
        }

        [Fact]
        public void Preco_apagado_remove_o_padrao()
        {
            _config.PrecoLitroPadrao[Combustivel.Etanol] = 4m;
            var vm = Criar();
            vm.PrecoEtanol = "";

            vm.Salvar();

            Assert.False(_config.PrecoLitroPadrao.ContainsKey(Combustivel.Etanol));
        }

        [Theory]
        [InlineData(nameof(ConfiguracoesViewModel.Contingencia), "51", "Entre 0 e 50.")]
        [InlineData(nameof(ConfiguracoesViewModel.CargaIda), "101", "Entre 0 e 100.")]
        [InlineData(nameof(ConfiguracoesViewModel.PessoasPorQuarto), "0", "Entre 1 e 4.")]
        [InlineData(nameof(ConfiguracoesViewModel.PessoasPorQuarto), "1,5", "Use um número inteiro.")]
        [InlineData(nameof(ConfiguracoesViewModel.PrecoDiesel), "x", "Número inválido.")]
        public void Valor_fora_da_faixa_impede_salvar(string campo, string texto, string mensagem)
        {
            var vm = Criar();
            typeof(ConfiguracoesViewModel).GetProperty(campo).SetValue(vm, texto);
            var fechou = false;
            vm.FecharSolicitado += (s, salvo) => fechou = true;
            var margemAntes = _config.MargemLucroPadrao;
            vm.MargemLucro = "99";

            vm.Salvar();

            Assert.False(fechou);
            Assert.Equal(mensagem, vm.ErroDe(campo));
            Assert.Equal(margemAntes, _config.MargemLucroPadrao); // nada gravado pela metade
        }

        [Fact]
        public void Situacao_da_chave_mostra_so_o_final()
        {
            Assert.Equal("Nenhuma chave configurada: a distância é digitada à mão.", Criar().SituacaoChave);

            _segredo.Chave = "AIzaSecreta1234x9Qa";
            var vm = Criar();

            Assert.Equal("Chave configurada (termina em …x9Qa).", vm.SituacaoChave);
            Assert.DoesNotContain("Secreta", vm.SituacaoChave);
        }

        [Fact]
        public async System.Threading.Tasks.Task Testar_chave_mostra_o_resultado()
        {
            string testada = null;
            _rotas.AoTestar = c => testada = c;
            var vm = Criar();
            Assert.False(vm.TestarChaveCommand.CanExecute(null));
            vm.NovaChave = "nova";

            await vm.TestarChaveAsync();

            Assert.Equal("nova", testada);
            Assert.Equal("Chave OK: sugestões e rotas funcionando. Clique em Salvar.", vm.MensagemChave);
            Assert.False(vm.Testando);

            _rotas.AoTestar = c => { throw new CalculadoraViagem.Core.Abstracoes.FalhaRotaException(CalculadoraViagem.Core.Abstracoes.TipoFalhaRota.ChaveInvalida); };
            await vm.TestarChaveAsync();
            Assert.Equal("Chave do Google inválida ou sem permissão. Confira em Configurações.", vm.MensagemChave);
            Assert.Equal(0, _segredo.Gravacoes); // testar não grava
        }

        [Fact]
        public void Salvar_grava_a_chave_nova()
        {
            var vm = Criar();
            vm.NovaChave = "  AIzaNova  ";

            vm.Salvar();

            Assert.Equal("AIzaNova", _segredo.Chave);
        }

        [Fact]
        public void Chave_com_espaco_no_meio_e_recusada()
        {
            var vm = Criar();
            vm.NovaChave = "AIza Nova";

            vm.Salvar();

            Assert.NotNull(vm.ErroDe(nameof(vm.NovaChave)));
            Assert.Equal(0, _segredo.Gravacoes);
        }

        [Fact]
        public void Salvar_sem_chave_nova_mantem_a_atual()
        {
            _segredo.Chave = "atual";
            var vm = Criar();

            vm.Salvar();

            Assert.Equal("atual", _segredo.Chave);
            Assert.Equal(0, _segredo.Gravacoes);
        }

        [Fact]
        public void Remover_chave_apaga_ao_salvar()
        {
            _segredo.Chave = "atual";
            var vm = Criar();

            vm.RemoverChaveCommand.Execute(null);
            Assert.Equal("A chave será removida ao salvar.", vm.SituacaoChave);
            Assert.Equal("atual", _segredo.Chave);

            vm.Salvar();
            Assert.Null(_segredo.Chave);
        }

        [Fact]
        public void Ajuda_abre_o_console_do_Google()
        {
            Criar().AjudaChaveCommand.Execute(null);

            Assert.Equal(ConfiguracoesViewModel.UrlAjudaChave, Assert.Single(_dialogos.UrlsAbertas));
        }
    }
}
