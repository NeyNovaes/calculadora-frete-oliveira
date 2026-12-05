using System;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class VeiculoEditorViewModelTests
    {
        private static VeiculoEditorViewModel Novo(params string[] nomes) => new VeiculoEditorViewModel(null, nomes);

        private static void Preencher(VeiculoEditorViewModel vm)
        {
            vm.Nome = "  Picape de exemplo ";
            vm.Placa = "abc1d23";
            vm.KmPorLitro = "12,5";
            vm.Capacidade = "650";
            vm.Lugares = "2";
        }

        [Fact]
        public void Novo_comeca_com_as_sugestoes_da_categoria_picape()
        {
            var vm = Novo();

            Assert.Equal("Cadastrar veículo", vm.Titulo);
            Assert.Equal(CategoriaVeiculo.Picape, vm.Categoria);
            Assert.Equal("15", vm.Perda);
            Assert.Equal("0,3", vm.Desgaste);
            Assert.Equal("1", vm.Multiplicador);
        }

        [Fact]
        public void CT36_trocar_categoria_preenche_sugestoes()
        {
            var vm = Novo();

            vm.Categoria = CategoriaVeiculo.Caminhao2Eixos;

            Assert.Equal("30", vm.Perda);
            Assert.Equal("0,95", vm.Desgaste);
            Assert.Equal("2", vm.Multiplicador);
        }

        [Fact]
        public void CT36_valor_alterado_pelo_usuario_nao_e_sobrescrito()
        {
            var vm = Novo();
            vm.Desgaste = "0,42";

            vm.Categoria = CategoriaVeiculo.Van;

            Assert.Equal("0,42", vm.Desgaste);
            Assert.Equal("20", vm.Perda);
        }

        [Fact]
        public void Salvar_devolve_o_veiculo_conferido_e_fecha()
        {
            var vm = Novo();
            Preencher(vm);
            bool? fechou = null;
            vm.FecharSolicitado += (s, salvo) => fechou = salvo;

            vm.SalvarCommand.Execute(null);

            Assert.True(fechou);
            var v = vm.Resultado;
            Assert.Equal("Picape de exemplo", v.Nome);
            Assert.Equal("ABC1D23", v.Placa);
            Assert.Equal(12.5m, v.KmPorLitroVazio);
            Assert.Equal(650m, v.CapacidadeCargaKg);
            Assert.Equal(15m, v.PerdaRendimentoCargaMaxima);
            Assert.Equal(0.30m, v.DesgastePorKm);
            Assert.Equal(2, v.Lugares);
            Assert.False(v.AConferir);
            Assert.True(v.Ativo);
            Assert.NotEqual(Guid.Empty, v.Id);
        }

        [Fact]
        public void Campos_obrigatorios_vazios_impedem_salvar()
        {
            var vm = Novo();
            var fechou = false;
            vm.FecharSolicitado += (s, salvo) => fechou = true;

            vm.Salvar();

            Assert.False(fechou);
            Assert.Null(vm.Resultado);
            Assert.NotNull(vm.ErroDe(nameof(vm.Nome)));
            Assert.NotNull(vm.ErroDe(nameof(vm.KmPorLitro)));
            Assert.NotNull(vm.ErroDe(nameof(vm.Capacidade)));
        }

        [Fact]
        public void Texto_invalido_tem_prioridade_sobre_a_regra()
        {
            var vm = Novo();
            Preencher(vm);
            vm.KmPorLitro = "doze";
            vm.Lugares = "2,5";

            vm.Salvar();

            Assert.Equal("Número inválido.", vm.ErroDe(nameof(vm.KmPorLitro)));
            Assert.Equal("Use um número inteiro.", vm.ErroDe(nameof(vm.Lugares)));
        }

        [Fact]
        public void Erro_do_validador_vai_para_o_campo_certo()
        {
            var vm = Novo();
            Preencher(vm);
            vm.Multiplicador = "0";

            vm.Salvar();

            Assert.Equal("Use 1 para carro, 2 para caminhão de 2 eixos, 3 para caminhão de 3 eixos.", vm.ErroDe(nameof(vm.Multiplicador)));
        }

        [Fact]
        public void Nome_repetido_e_recusado_sem_diferenciar_maiusculas()
        {
            var vm = Novo("Picape de exemplo");
            Preencher(vm);
            vm.Nome = "picape de exemplo";

            vm.Salvar();

            Assert.Equal("Já existe um veículo com este nome.", vm.ErroDe(nameof(vm.Nome)));
        }

        [Fact]
        public void Editar_mantem_o_id_aceita_o_proprio_nome_e_marca_como_conferido()
        {
            var existente = Fabrica.Caminhao();
            existente.AConferir = true;
            var vm = new VeiculoEditorViewModel(existente, new[] { "Caminhão", "Picape de exemplo" });

            Assert.Equal("Editar veículo", vm.Titulo);
            Assert.True(vm.AConferir);
            Assert.Equal("4,5", vm.KmPorLitro);
            Assert.Equal(CategoriaVeiculo.Caminhao2Eixos, vm.Categoria);

            vm.KmPorLitro = "4,2";
            vm.Salvar();

            Assert.Equal(existente.Id, vm.Resultado.Id);
            Assert.Equal(4.2m, vm.Resultado.KmPorLitroVazio);
            Assert.False(vm.Resultado.AConferir);
            Assert.Equal(4.5m, existente.KmPorLitroVazio); // o original só muda se o chamador trocar
        }

        [Fact]
        public void Cancelar_fecha_sem_resultado()
        {
            var vm = Novo();
            bool? fechou = null;
            vm.FecharSolicitado += (s, salvo) => fechou = salvo;

            vm.CancelarCommand.Execute(null);

            Assert.False(fechou);
            Assert.Null(vm.Resultado);
        }
    }
}
