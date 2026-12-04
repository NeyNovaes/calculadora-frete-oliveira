using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>
    /// Janela "Configurações" (UC-05; docs/09, seção 4): valores padrão, chave do Google e "Sobre".
    /// </summary>
    public sealed class ConfiguracoesViewModel : ViewModelComErros
    {
        public const string UrlAjudaChave = "https://console.cloud.google.com/google/maps-apis/credentials";

        private readonly Configuracao _config;
        private readonly ISegredoService _segredo;
        private readonly IRotaService _rotas;
        private string _novaChave, _mensagemChave, _chaveAtual;
        private bool _removerChave, _testando;

        public ConfiguracoesViewModel(Configuracao config, string pastaDados, string versao, string ambiente,
            ISegredoService segredo, IRotaService rotas, Action<string> abrirUrl)
        {
            _config = config;
            _segredo = segredo;
            _rotas = rotas;
            _chaveAtual = segredo.LerChaveGoogle();
            TestarChaveCommand = new RelayCommand(() => { var t = TestarChaveAsync(); }, () => !_testando && !string.IsNullOrWhiteSpace(_novaChave));
            RemoverChaveCommand = new RelayCommand(RemoverChave, () => _chaveAtual != null && !_removerChave);
            AjudaChaveCommand = new RelayCommand(() => abrirUrl(UrlAjudaChave));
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

        public ICommand TestarChaveCommand { get; }

        public ICommand RemoverChaveCommand { get; }

        public ICommand AjudaChaveCommand { get; }

        /// <summary>Chave nova colada pelo usuário (gravada só ao Salvar).</summary>
        public string NovaChave
        {
            get { return _novaChave; }
            set
            {
                if (Set(ref _novaChave, value)) MensagemChave = null;
            }
        }

        /// <summary>Ex.: "Chave configurada (termina em …x9Qa)". Nunca mostra a chave inteira.</summary>
        public string SituacaoChave
        {
            get
            {
                if (_removerChave) return "A chave será removida ao salvar.";
                if (_chaveAtual == null) return "Nenhuma chave configurada: a distância é digitada à mão.";
                var fim = _chaveAtual.Length > 4 ? _chaveAtual.Substring(_chaveAtual.Length - 4) : string.Empty;
                return "Chave configurada (termina em …" + fim + ").";
            }
        }

        public string MensagemChave { get { return _mensagemChave; } private set { Set(ref _mensagemChave, value); } }

        public bool Testando { get { return _testando; } private set { Set(ref _testando, value); } }

        public async Task TestarChaveAsync()
        {
            Testando = true;
            MensagemChave = "Testando…";
            try
            {
                await _rotas.TestarChaveAsync(_novaChave, CancellationToken.None);
                MensagemChave = "Chave OK: sugestões e rotas funcionando. Clique em Salvar.";
            }
            catch (FalhaRotaException e)
            {
                MensagemChave = e.Message;
            }
            finally
            {
                Testando = false;
            }
        }

        private void RemoverChave()
        {
            _removerChave = true;
            NovaChave = string.Empty;
            OnPropertyChanged(nameof(SituacaoChave));
        }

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

            var chave = (_novaChave ?? string.Empty).Trim();
            if (chave.Length > 0 && chave.IndexOfAny(new[] { ' ', '\t', '\r', '\n' }) >= 0)
                Adicionar(erros, nameof(NovaChave), "A chave não tem espaços. Copie de novo do Google Cloud.");

            DefinirErros(erros);
            if (erros.Count > 0) return;

            // Chave nova é gravada mesmo sem teste (o teste é recomendado, não obrigatório)
            if (chave.Length > 0) _segredo.SalvarChaveGoogle(chave);
            else if (_removerChave) _segredo.SalvarChaveGoogle(null);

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
