using System;
using System.Collections.Generic;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>
    /// Janela "Configurações" (UC-05; docs/09, seção 4), aba de valores padrão e aba "Sobre".
    /// A aba Google entra na Fase 4.
    /// </summary>
    public sealed class ConfiguracoesViewModel : ViewModelComErros
    {
        private readonly Configuracao _config;

        public ConfiguracoesViewModel(Configuracao config, string pastaDados, string versao, string ambiente)
        {
            _config = config;
            PastaDados = pastaDados;
            Versao = versao;
            Ambiente = ambiente;

            CidadeSede = config.CidadeSede;
            PrecoGasolina = Preco(Combustivel.Gasolina);
            PrecoEtanol = Preco(Combustivel.Etanol);
            PrecoDiesel = Preco(Combustivel.Diesel);
            ValorHoraExtra = Numeros.ParaEdicao(config.ValorHoraExtraPadrao);
            PessoasPorQuarto = config.PessoasPorQuartoPadrao.ToString(Numeros.PtBr);
            Contingencia = Numeros.ParaEdicao(config.ContingenciaPadrao);
            MargemLucro = Numeros.ParaEdicao(config.MargemLucroPadrao);
            CargaIda = Numeros.ParaEdicao(config.CargaIdaPadrao);
            CargaIdaVendas = Numeros.ParaEdicao(config.CargaIdaPadraoVendas);
            CargaVolta = Numeros.ParaEdicao(config.CargaVoltaPadrao);

            SalvarCommand = new RelayCommand(Salvar);
            CancelarCommand = new RelayCommand(() => FecharSolicitado?.Invoke(this, false));
        }

        public event EventHandler<bool> FecharSolicitado;

        public ICommand SalvarCommand { get; }

        public ICommand CancelarCommand { get; }

        public string PastaDados { get; }

        public string Versao { get; }

        public string Ambiente { get; }

        public string CidadeSede { get; set; }

        public string PrecoGasolina { get; set; }

        public string PrecoEtanol { get; set; }

        public string PrecoDiesel { get; set; }

        public string ValorHoraExtra { get; set; }

        public string PessoasPorQuarto { get; set; }

        public string Contingencia { get; set; }

        public string MargemLucro { get; set; }

        public string CargaIda { get; set; }

        public string CargaIdaVendas { get; set; }

        public string CargaVolta { get; set; }

        public void Salvar()
        {
            var erros = new Dictionary<string, List<string>>();
            var gasolina = Faixa(PrecoGasolina, nameof(PrecoGasolina), 0m, 100m, erros);
            var etanol = Faixa(PrecoEtanol, nameof(PrecoEtanol), 0m, 100m, erros);
            var diesel = Faixa(PrecoDiesel, nameof(PrecoDiesel), 0m, 100m, erros);
            var horaExtra = Faixa(ValorHoraExtra, nameof(ValorHoraExtra), 0m, 10000m, erros);
            var pessoas = Faixa(PessoasPorQuarto, nameof(PessoasPorQuarto), 1m, ValidadorParametros.PessoasPorQuartoMaximo, erros);
            var contingencia = Faixa(Contingencia, nameof(Contingencia), 0m, ValidadorParametros.ContingenciaMaxima, erros);
            var lucro = Faixa(MargemLucro, nameof(MargemLucro), 0m, ValidadorParametros.MargemLucroMaxima, erros);
            var cargaIda = Faixa(CargaIda, nameof(CargaIda), 0m, 100m, erros);
            var cargaVendas = Faixa(CargaIdaVendas, nameof(CargaIdaVendas), 0m, 100m, erros);
            var cargaVolta = Faixa(CargaVolta, nameof(CargaVolta), 0m, 100m, erros);
            if (pessoas.HasValue && pessoas.Value != decimal.Truncate(pessoas.Value))
                Adicionar(erros, nameof(PessoasPorQuarto), Numeros.MensagemInteiro);

            DefinirErros(erros);
            if (erros.Count > 0) return;

            _config.CidadeSede = (CidadeSede ?? string.Empty).Trim();
            DefinirPreco(Combustivel.Gasolina, gasolina);
            DefinirPreco(Combustivel.Etanol, etanol);
            DefinirPreco(Combustivel.Diesel, diesel);
            _config.ValorHoraExtraPadrao = horaExtra ?? 0m;
            _config.PessoasPorQuartoPadrao = (int)(pessoas ?? 2m);
            _config.ContingenciaPadrao = contingencia ?? 0m;
            _config.MargemLucroPadrao = lucro ?? 0m;
            _config.CargaIdaPadrao = cargaIda ?? 0m;
            _config.CargaIdaPadraoVendas = cargaVendas ?? 0m;
            _config.CargaVoltaPadrao = cargaVolta ?? 0m;
            FecharSolicitado?.Invoke(this, true);
        }

        private string Preco(Combustivel c)
        {
            decimal valor;
            return _config.PrecoLitroPadrao.TryGetValue(c, out valor) ? Numeros.ParaEdicao(valor) : string.Empty;
        }

        private void DefinirPreco(Combustivel c, decimal? valor)
        {
            if (valor.HasValue && valor.Value > 0) _config.PrecoLitroPadrao[c] = valor.Value;
            else _config.PrecoLitroPadrao.Remove(c);
        }

        private static decimal? Faixa(string texto, string campo, decimal minimo, decimal maximo, Dictionary<string, List<string>> erros)
        {
            decimal? valor;
            if (!Numeros.TentarLerDecimal(texto, out valor))
            {
                Adicionar(erros, campo, Numeros.MensagemInvalido);
                return null;
            }
            if (valor.HasValue && (valor.Value < minimo || valor.Value > maximo))
            {
                Adicionar(erros, campo, "Entre " + Numeros.ParaEdicao(minimo) + " e " + Numeros.ParaEdicao(maximo) + ".");
                return null;
            }
            return valor;
        }
    }
}
