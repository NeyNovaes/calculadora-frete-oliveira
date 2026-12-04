using System;
using System.Linq;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;

namespace CalculadoraViagem.Core
{
    /// <summary>
    /// Motor de cálculo. Implementa as fórmulas de docs/05-regras-de-calculo.md.
    /// Nenhuma etapa intermediária é arredondada; cada categoria é arredondada uma vez (RN-10).
    /// </summary>
    public static class CalculadoraCustos
    {
        /// <summary>
        /// Calcula a estimativa completa.
        /// </summary>
        /// <exception cref="ParametrosInvalidosException">Se houver erro de validação.</exception>
        public static ResultadoCalculo Calcular(ParametrosViagem p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            var erros = ValidadorParametros.Validar(p);
            if (erros.Count > 0) throw new ParametrosInvalidosException(erros);

            var r = new ResultadoCalculo();

            // RN-01: sempre ida e volta; km extras rodam com a carga da ida
            var kmIda = p.DistanciaIdaKm + p.KmExtras;
            var kmVolta = p.DistanciaIdaKm;
            r.DistanciaTotalKm = kmIda + kmVolta;

            // RN-19, RN-02, RN-08 por veículo
            decimal combustivel = 0m, desgaste = 0m, somaMultiplicadores = 0m;
            foreach (var v in p.Veiculos)
            {
                var kmPorLitroIda = ConsumoComCarga(v, p.CargaIdaPercentual);
                var kmPorLitroVolta = ConsumoComCarga(v, p.CargaVoltaPercentual);
                var litros = kmIda / kmPorLitroIda + kmVolta / kmPorLitroVolta;
                var custo = litros * p.PrecoLitro[v.Combustivel];
                var cargaKg = v.CapacidadeCargaKg * p.CargaIdaPercentual / 100m;

                r.Veiculos.Add(new DetalheVeiculo
                {
                    Nome = v.Nome,
                    KmPorLitroIda = kmPorLitroIda,
                    KmPorLitroVolta = kmPorLitroVolta,
                    Litros = litros,
                    CargaIdaKg = cargaKg,
                    CustoCombustivel = custo
                });

                r.Litros += litros;
                r.CargaIdaKg += cargaKg;
                combustivel += custo;
                desgaste += r.DistanciaTotalKm * v.DesgastePorKm;
                somaMultiplicadores += v.MultiplicadorPedagio;
            }

            // RN-03, RN-04
            r.Noites = Noites(p);
            r.Quartos = Quartos(p);

            // Categorias, cada uma arredondada uma vez (RN-10)
            r.Combustivel = Arredondamento.Moeda(combustivel);
            r.Pedagio = Arredondamento.Moeda(p.PedagioIdaCarro * 2m * somaMultiplicadores);               // RN-07
            r.Hospedagem = Arredondamento.Moeda(r.Noites * r.Quartos * (p.DiariaHotel ?? 0m));             // RN-05
            r.Alimentacao = Arredondamento.Moeda(p.Funcionarios * p.Dias * p.AlimentacaoPessoaDia.Value);  // RN-06
            r.HorasExtras = Arredondamento.Moeda(p.Funcionarios * p.HorasExtrasPorFuncionario * p.ValorHoraExtra); // RN-12
            r.Desgaste = Arredondamento.Moeda(desgaste);                                                   // RN-08
            r.Extras = Arredondamento.Moeda(p.Estacionamento + p.OutrosCustos);

            r.Subtotal = r.Combustivel + r.Pedagio + r.Hospedagem + r.Alimentacao + r.HorasExtras + r.Desgaste + r.Extras;
            r.Contingencia = Arredondamento.Moeda(r.Subtotal * p.ContingenciaPercentual / 100m);           // RN-11
            r.Total = r.Subtotal + r.Contingencia;                                                         // RN-15
            r.PrecoSugeridoCliente = Arredondamento.Moeda(r.Total * (1m + p.MargemLucroPercentual / 100m)); // RN-16
            r.Lucro = r.PrecoSugeridoCliente - r.Total;

            r.CustoPorKm = Arredondamento.Moeda(r.Total / r.DistanciaTotalKm);
            r.CustoPorFuncionario = Arredondamento.Moeda(r.Total / p.Funcionarios);
            r.CustoPorDia = Arredondamento.Moeda(r.Total / p.Dias);

            AdicionarAlertas(p, r);
            return r;
        }

        /// <summary>RN-19: km/L com a carga informada (% da capacidade do fabricante).</summary>
        public static decimal ConsumoComCarga(Veiculo v, decimal cargaPercentual)
        {
            return v.KmPorLitroVazio * (1m - v.PerdaRendimentoCargaMaxima / 100m * cargaPercentual / 100m);
        }

        /// <summary>RN-03: noites informadas ou, por padrão, dias − 1.</summary>
        public static int Noites(ParametrosViagem p)
        {
            return p.NoitesInformadas ?? Math.Max(0, p.Dias - 1);
        }

        /// <summary>RN-04: um quarto por pessoa (individual) ou ⌈pessoas ÷ pessoas por quarto⌉.</summary>
        public static int Quartos(ParametrosViagem p)
        {
            if (p.TipoQuarto == TipoQuarto.Individual || p.PessoasPorQuarto < 1) return p.Funcionarios;
            return (p.Funcionarios + p.PessoasPorQuarto - 1) / p.PessoasPorQuarto;
        }

        private static void AdicionarAlertas(ParametrosViagem p, ResultadoCalculo r)
        {
            var lugares = p.Veiculos.Sum(v => v.Lugares);
            if (p.Funcionarios > lugares)                                                                   // RN-13
            {
                r.Alertas.Add("Há mais funcionários (" + p.Funcionarios + ") do que lugares nos veículos (" + lugares + ").");
            }

            foreach (var v in p.Veiculos.Where(v => v.AConferir))
            {
                r.Alertas.Add("Os dados do veículo " + v.Nome + " são estimativas. Confira em Veículos.");
            }
        }
    }
}
