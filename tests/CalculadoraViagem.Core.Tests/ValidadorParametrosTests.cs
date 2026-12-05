using System.Collections.Generic;
using System.Linq;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;
using Xunit;

namespace CalculadoraViagem.Core.Tests
{
    /// <summary>Validações de docs/09-interface.md, seção 5 (CT-17 a CT-19, CT-32).</summary>
    public class ValidadorParametrosTests
    {
        private static string MensagemDe(ParametrosViagem p, string campo)
        {
            return ValidadorParametros.Validar(p).Where(e => e.Campo == campo).Select(e => e.Mensagem).SingleOrDefault();
        }

        [Fact]
        public void Exemplos_oficiais_sao_validos()
        {
            Assert.Empty(ValidadorParametros.Validar(ExemplosOficiais.Exemplo1()));
            Assert.Empty(ValidadorParametros.Validar(ExemplosOficiais.Exemplo2()));
            Assert.Empty(ValidadorParametros.Validar(ExemplosOficiais.Exemplo3()));
            Assert.Empty(ValidadorParametros.Validar(ExemplosOficiais.Exemplo4()));
        }

        [Fact] // CT-17
        public void Consumo_zero_e_erro_e_nao_divide_por_zero()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.Veiculos[0].KmPorLitroVazio = 0m;

            Assert.Equal("Informe quantos km o veículo faz com 1 litro, vazio (maior que zero).",
                MensagemDe(p, "Veiculos[0].KmPorLitroVazio"));
            var ex = Assert.Throws<ParametrosInvalidosException>(() => CalculadoraCustos.Calcular(p));
            Assert.Single(ex.Erros);
        }

        [Fact] // CT-18
        public void Noites_maiores_que_dias_e_erro()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.NoitesInformadas = 3;
            Assert.Equal("Noites não podem passar do número de dias.", MensagemDe(p, nameof(p.NoitesInformadas)));
        }

        [Fact] // CT-19
        public void Sem_veiculo_e_erro()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.Veiculos.Clear();
            Assert.Equal("Selecione pelo menos um veículo.", MensagemDe(p, nameof(p.Veiculos)));
        }

        [Fact] // CT-32
        public void Hotel_obrigatorio_com_noites_e_alimentacao_sempre_obrigatoria()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.DiariaHotel = null;
            p.AlimentacaoPessoaDia = null;

            Assert.Equal("Informe a diária do hotel.", MensagemDe(p, nameof(p.DiariaHotel)));
            Assert.Equal("Informe a alimentação por pessoa/dia (pode ser 0).", MensagemDe(p, nameof(p.AlimentacaoPessoaDia)));
        }

        [Fact]
        public void Alimentacao_zero_e_aceita()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.AlimentacaoPessoaDia = 0m;
            Assert.Empty(ValidadorParametros.Validar(p));
        }

        [Fact]
        public void Falta_preco_do_combustivel_em_uso()
        {
            var p = ExemplosOficiais.Exemplo3();
            p.PrecoLitro.Remove(Combustivel.Etanol);
            Assert.Equal("Informe o preço do litro de etanol.", MensagemDe(p, "PrecoLitro[Etanol]"));
        }

        [Fact]
        public void Preco_de_combustivel_que_nao_esta_em_uso_e_ignorado()
        {
            var p = ExemplosOficiais.Exemplo1();
            p.PrecoLitro[Combustivel.Diesel] = 0m;
            Assert.Empty(ValidadorParametros.Validar(p));
        }

        public static IEnumerable<object[]> CamposForaDosLimites()
        {
            yield return Caso(p => p.DistanciaIdaKm = 0m, nameof(ParametrosViagem.DistanciaIdaKm));
            yield return Caso(p => p.DistanciaIdaKm = 10001m, nameof(ParametrosViagem.DistanciaIdaKm));
            yield return Caso(p => p.KmExtras = -1m, nameof(ParametrosViagem.KmExtras));
            yield return Caso(p => p.CargaIdaPercentual = 101m, nameof(ParametrosViagem.CargaIdaPercentual));
            yield return Caso(p => p.CargaVoltaPercentual = -1m, nameof(ParametrosViagem.CargaVoltaPercentual));
            yield return Caso(p => p.Funcionarios = 0, nameof(ParametrosViagem.Funcionarios));
            yield return Caso(p => p.Funcionarios = 21, nameof(ParametrosViagem.Funcionarios));
            yield return Caso(p => p.Dias = 0, nameof(ParametrosViagem.Dias));
            yield return Caso(p => p.Dias = 61, nameof(ParametrosViagem.Dias));
            yield return Caso(p => p.PessoasPorQuarto = 5, nameof(ParametrosViagem.PessoasPorQuarto));
            yield return Caso(p => p.DiariaHotel = -1m, nameof(ParametrosViagem.DiariaHotel));
            yield return Caso(p => p.AlimentacaoPessoaDia = -1m, nameof(ParametrosViagem.AlimentacaoPessoaDia));
            yield return Caso(p => p.HorasExtrasPorFuncionario = 201m, nameof(ParametrosViagem.HorasExtrasPorFuncionario));
            yield return Caso(p => p.ValorHoraExtra = -1m, nameof(ParametrosViagem.ValorHoraExtra));
            yield return Caso(p => p.PedagioIdaCarro = -1m, nameof(ParametrosViagem.PedagioIdaCarro));
            yield return Caso(p => p.Estacionamento = -1m, nameof(ParametrosViagem.Estacionamento));
            yield return Caso(p => p.OutrosCustos = -1m, nameof(ParametrosViagem.OutrosCustos));
            yield return Caso(p => p.ContingenciaPercentual = 51m, nameof(ParametrosViagem.ContingenciaPercentual));
            yield return Caso(p => p.MargemLucroPercentual = 201m, nameof(ParametrosViagem.MargemLucroPercentual));
            yield return Caso(p => p.Veiculos[0].Nome = " ", "Veiculos[0].Nome");
            yield return Caso(p => p.Veiculos[0].CapacidadeCargaKg = 0m, "Veiculos[0].CapacidadeCargaKg");
            yield return Caso(p => p.Veiculos[0].PerdaRendimentoCargaMaxima = 61m, "Veiculos[0].PerdaRendimentoCargaMaxima");
            yield return Caso(p => p.Veiculos[0].DesgastePorKm = -0.01m, "Veiculos[0].DesgastePorKm");
            yield return Caso(p => p.Veiculos[0].MultiplicadorPedagio = 0m, "Veiculos[0].MultiplicadorPedagio");
            yield return Caso(p => p.Veiculos[0].Lugares = 0, "Veiculos[0].Lugares");
        }

        private static object[] Caso(System.Action<ParametrosViagem> alterar, string campo)
        {
            return new object[] { alterar, campo };
        }

        [Theory]
        [MemberData(nameof(CamposForaDosLimites))]
        public void Campo_fora_do_limite_gera_erro_so_naquele_campo(System.Action<ParametrosViagem> alterar, string campo)
        {
            var p = ExemplosOficiais.Exemplo1();
            alterar(p);

            var erros = ValidadorParametros.Validar(p);

            Assert.Single(erros);
            Assert.Equal(campo, erros[0].Campo);
            Assert.False(string.IsNullOrWhiteSpace(erros[0].Mensagem));
        }

        [Fact]
        public void Valida_veiculo_isolado_para_a_tela_de_cadastro()
        {
            var v = new Veiculo { Nome = "Veículo leve de exemplo", KmPorLitroVazio = 13m, CapacidadeCargaKg = 400m, PerdaRendimentoCargaMaxima = 10m };
            Assert.Empty(ValidadorParametros.ValidarVeiculo(v));

            v.KmPorLitroVazio = 0m;
            Assert.Equal("KmPorLitroVazio", ValidadorParametros.ValidarVeiculo(v).Single().Campo);
        }
    }
}
