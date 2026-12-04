using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class ConfiguracoesViewModelTests
    {
        private readonly Configuracao _config = Configuracao.Padrao();

        private ConfiguracoesViewModel Criar() => new ConfiguracoesViewModel(_config, @"C:\dados", "v0.3.0", "Windows");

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
    }
}
