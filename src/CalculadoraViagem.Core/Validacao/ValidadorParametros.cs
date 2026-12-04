using System.Collections.Generic;
using System.Linq;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Validacao
{
    /// <summary>
    /// Regras de validação das entradas (docs/05 seção 1; docs/09 seção 5; RN-17).
    /// Mensagens em pt-BR, prontas para exibir ao lado do campo.
    /// </summary>
    public static class ValidadorParametros
    {
        public const decimal DistanciaMaximaKm = 10000m;
        public const decimal ConsumoMaximoKmPorLitro = 50m;
        public const decimal PerdaRendimentoMaxima = 60m;
        public const decimal MultiplicadorPedagioMaximo = 9m;
        public const int FuncionariosMaximo = 20;
        public const int DiasMaximo = 60;
        public const int PessoasPorQuartoMaximo = 4;
        public const decimal HorasExtrasMaximo = 200m;
        public const decimal ContingenciaMaxima = 50m;
        public const decimal MargemLucroMaxima = 200m;

        public static IList<ErroValidacao> Validar(ParametrosViagem p)
        {
            var erros = new List<ErroValidacao>();
            void Erro(string campo, string mensagem) => erros.Add(new ErroValidacao(campo, mensagem));

            // Rota e carga
            if (p.DistanciaIdaKm <= 0 || p.DistanciaIdaKm > DistanciaMaximaKm)
                Erro(nameof(p.DistanciaIdaKm), "Informe a distância em km (maior que zero).");
            if (p.KmExtras < 0)
                Erro(nameof(p.KmExtras), "O valor não pode ser negativo.");
            if (p.CargaIdaPercentual < 0 || p.CargaIdaPercentual > 100)
                Erro(nameof(p.CargaIdaPercentual), "Entre 0% e 100% da capacidade.");
            if (p.CargaVoltaPercentual < 0 || p.CargaVoltaPercentual > 100)
                Erro(nameof(p.CargaVoltaPercentual), "Entre 0% e 100% da capacidade.");

            // Veículos e combustível
            var veiculos = p.Veiculos ?? new List<Veiculo>();
            if (veiculos.Count == 0)
                Erro(nameof(p.Veiculos), "Selecione pelo menos um veículo.");
            for (var i = 0; i < veiculos.Count; i++)
            {
                ValidarVeiculo(veiculos[i], "Veiculos[" + i + "].", erros);
            }

            foreach (var combustivel in veiculos.Select(v => v.Combustivel).Distinct())
            {
                decimal preco;
                if (p.PrecoLitro == null || !p.PrecoLitro.TryGetValue(combustivel, out preco) || preco <= 0)
                    Erro("PrecoLitro[" + combustivel + "]", "Informe o preço do litro de " + combustivel.Nome() + ".");
            }

            // Equipe e estadia
            if (p.Funcionarios < 1 || p.Funcionarios > FuncionariosMaximo)
                Erro(nameof(p.Funcionarios), "Entre 1 e " + FuncionariosMaximo + " funcionários.");
            var diasValidos = p.Dias >= 1 && p.Dias <= DiasMaximo;
            if (!diasValidos)
                Erro(nameof(p.Dias), "Entre 1 e " + DiasMaximo + " dias.");
            if (p.NoitesInformadas.HasValue && (p.NoitesInformadas.Value < 0 || (diasValidos && p.NoitesInformadas.Value > p.Dias)))
                Erro(nameof(p.NoitesInformadas), "Noites não podem passar do número de dias.");
            if (p.TipoQuarto == TipoQuarto.Compartilhado && (p.PessoasPorQuarto < 1 || p.PessoasPorQuarto > PessoasPorQuartoMaximo))
                Erro(nameof(p.PessoasPorQuarto), "Entre 1 e " + PessoasPorQuartoMaximo + " pessoas por quarto.");

            if (CalculadoraCustos.Noites(p) > 0 && !p.DiariaHotel.HasValue)
                Erro(nameof(p.DiariaHotel), "Informe a diária do hotel.");
            if (p.DiariaHotel.HasValue && p.DiariaHotel.Value < 0)
                Erro(nameof(p.DiariaHotel), "O valor não pode ser negativo.");

            if (!p.AlimentacaoPessoaDia.HasValue)
                Erro(nameof(p.AlimentacaoPessoaDia), "Informe a alimentação por pessoa/dia (pode ser 0).");
            else if (p.AlimentacaoPessoaDia.Value < 0)
                Erro(nameof(p.AlimentacaoPessoaDia), "O valor não pode ser negativo.");

            if (p.HorasExtrasPorFuncionario < 0 || p.HorasExtrasPorFuncionario > HorasExtrasMaximo)
                Erro(nameof(p.HorasExtrasPorFuncionario), "Entre 0 e " + HorasExtrasMaximo + " horas.");

            // Valores em R$
            NaoNegativo(p.ValorHoraExtra, nameof(p.ValorHoraExtra), erros);
            NaoNegativo(p.PedagioIdaCarro, nameof(p.PedagioIdaCarro), erros);
            NaoNegativo(p.Estacionamento, nameof(p.Estacionamento), erros);
            NaoNegativo(p.OutrosCustos, nameof(p.OutrosCustos), erros);

            // Percentuais
            if (p.ContingenciaPercentual < 0 || p.ContingenciaPercentual > ContingenciaMaxima)
                Erro(nameof(p.ContingenciaPercentual), "Entre 0% e " + ContingenciaMaxima + "%.");
            if (p.MargemLucroPercentual < 0 || p.MargemLucroPercentual > MargemLucroMaxima)
                Erro(nameof(p.MargemLucroPercentual), "Entre 0% e " + MargemLucroMaxima + "%.");

            return erros;
        }

        /// <summary>Valida um veículo isolado (também usado na janela de cadastro).</summary>
        public static IList<ErroValidacao> ValidarVeiculo(Veiculo v)
        {
            var erros = new List<ErroValidacao>();
            ValidarVeiculo(v, string.Empty, erros);
            return erros;
        }

        private static void ValidarVeiculo(Veiculo v, string prefixo, List<ErroValidacao> erros)
        {
            void Erro(string campo, string mensagem) => erros.Add(new ErroValidacao(prefixo + campo, mensagem));

            if (string.IsNullOrWhiteSpace(v.Nome))
                Erro(nameof(v.Nome), "Informe o nome ou modelo do veículo.");
            if (v.KmPorLitroVazio <= 0 || v.KmPorLitroVazio > ConsumoMaximoKmPorLitro)
                Erro(nameof(v.KmPorLitroVazio), "Informe quantos km o veículo faz com 1 litro, vazio (maior que zero).");
            if (v.CapacidadeCargaKg <= 0)
                Erro(nameof(v.CapacidadeCargaKg), "Informe a carga máxima do fabricante em kg.");
            if (v.PerdaRendimentoCargaMaxima < 0 || v.PerdaRendimentoCargaMaxima > PerdaRendimentoMaxima)
                Erro(nameof(v.PerdaRendimentoCargaMaxima), "Entre 0% e " + PerdaRendimentoMaxima + "%.");
            if (v.DesgastePorKm < 0)
                Erro(nameof(v.DesgastePorKm), "O valor não pode ser negativo.");
            if (v.MultiplicadorPedagio < 1 || v.MultiplicadorPedagio > MultiplicadorPedagioMaximo)
                Erro(nameof(v.MultiplicadorPedagio), "Use 1 para carro, 2 para caminhão de 2 eixos, 3 para caminhão de 3 eixos.");
            if (v.Lugares < 1)
                Erro(nameof(v.Lugares), "O veículo precisa de pelo menos 1 lugar.");
        }

        private static void NaoNegativo(decimal valor, string campo, List<ErroValidacao> erros)
        {
            if (valor < 0)
                erros.Add(new ErroValidacao(campo, "O valor não pode ser negativo."));
        }
    }
}
