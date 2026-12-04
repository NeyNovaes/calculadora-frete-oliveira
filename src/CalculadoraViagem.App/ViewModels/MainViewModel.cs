using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>
    /// Janela principal (docs/09, seção 2). Os campos numéricos são texto para aceitar
    /// o que o usuário digita; a cada alteração o ViewModel lê, valida e recalcula (RF-34).
    /// </summary>
    public sealed class MainViewModel : ViewModelComErros
    {
        // Campo do Core (ErroValidacao.Campo) → propriedade desta tela
        private static readonly Dictionary<string, string> CamposCore = new Dictionary<string, string>
        {
            { nameof(ParametrosViagem.DistanciaIdaKm), nameof(DistanciaIda) },
            { nameof(ParametrosViagem.KmExtras), nameof(KmExtras) },
            { nameof(ParametrosViagem.CargaIdaPercentual), nameof(CargaIda) },
            { nameof(ParametrosViagem.CargaVoltaPercentual), nameof(CargaVolta) },
            { nameof(ParametrosViagem.Veiculos), nameof(Veiculos) },
            { "PrecoLitro[" + Combustivel.Gasolina + "]", nameof(PrecoGasolina) },
            { "PrecoLitro[" + Combustivel.Etanol + "]", nameof(PrecoEtanol) },
            { "PrecoLitro[" + Combustivel.Diesel + "]", nameof(PrecoDiesel) },
            { nameof(ParametrosViagem.Funcionarios), nameof(Funcionarios) },
            { nameof(ParametrosViagem.Dias), nameof(Dias) },
            { nameof(ParametrosViagem.NoitesInformadas), nameof(Noites) },
            { nameof(ParametrosViagem.PessoasPorQuarto), nameof(PessoasPorQuarto) },
            { nameof(ParametrosViagem.DiariaHotel), nameof(DiariaHotel) },
            { nameof(ParametrosViagem.AlimentacaoPessoaDia), nameof(Alimentacao) },
            { nameof(ParametrosViagem.HorasExtrasPorFuncionario), nameof(HorasExtras) },
            { nameof(ParametrosViagem.ValorHoraExtra), nameof(ValorHoraExtra) },
            { nameof(ParametrosViagem.PedagioIdaCarro), nameof(Pedagio) },
            { nameof(ParametrosViagem.Estacionamento), nameof(Estacionamento) },
            { nameof(ParametrosViagem.OutrosCustos), nameof(Outros) },
            { nameof(ParametrosViagem.ContingenciaPercentual), nameof(Contingencia) },
            { nameof(ParametrosViagem.MargemLucroPercentual), nameof(MargemLucro) }
        };

        // Nome do campo na tela, para as pendências genéricas ("Horas extras: número inválido.")
        private static readonly Dictionary<string, string> Rotulos = new Dictionary<string, string>
        {
            { nameof(DistanciaIda), "Distância de ida" },
            { nameof(KmExtras), "Km extras" },
            { nameof(CargaIda), "Carga na ida" },
            { nameof(CargaVolta), "Carga na volta" },
            { nameof(PrecoGasolina), "Gasolina R$/L" },
            { nameof(PrecoEtanol), "Etanol R$/L" },
            { nameof(PrecoDiesel), "Diesel R$/L" },
            { nameof(Funcionarios), "Funcionários" },
            { nameof(Dias), "Dias" },
            { nameof(Noites), "Noites" },
            { nameof(PessoasPorQuarto), "Pessoas por quarto" },
            { nameof(DiariaHotel), "Diária do hotel" },
            { nameof(Alimentacao), "Alimentação" },
            { nameof(HorasExtras), "Horas extras" },
            { nameof(ValorHoraExtra), "Valor da hora extra" },
            { nameof(Pedagio), "Pedágio" },
            { nameof(Estacionamento), "Estacionamento" },
            { nameof(Outros), "Outros" },
            { nameof(Contingencia), "Contingência" },
            { nameof(MargemLucro), "Lucro" }
        };

        private readonly IConfigRepository _repositorio;
        private readonly IDialogos _dialogos;
        private readonly Configuracao _config;

        private TipoViagem _tipo;
        private string _descricao, _origem, _destino;
        private string _distanciaIda, _kmExtras, _cargaIda, _cargaVolta;
        private string _precoGasolina, _precoEtanol, _precoDiesel;
        private string _funcionarios, _dias, _noites, _pessoasPorQuarto;
        private bool _quartoCompartilhado;
        private string _diariaHotel, _alimentacao, _horasExtras, _valorHoraExtra;
        private string _pedagio, _estacionamento, _outros, _contingencia, _margemLucro;
        private bool _cargaIdaEditada;
        private bool _carregando;
        private ResultadoCalculo _resultado;
        private string _status;

        public MainViewModel(IConfigRepository repositorio, IDialogos dialogos)
        {
            _repositorio = repositorio;
            _dialogos = dialogos;
            _config = repositorio.Carregar();

            Veiculos = new ObservableCollection<VeiculoItemViewModel>();
            NovaCommand = new RelayCommand(Nova);
            CadastrarVeiculoCommand = new RelayCommand(CadastrarVeiculo);
            GerenciarVeiculosCommand = new RelayCommand(GerenciarVeiculos);
            ConfiguracoesCommand = new RelayCommand(AbrirConfiguracoes);

            var versao = Assembly.GetExecutingAssembly().GetName().Version;
            Versao = "v" + versao.Major + "." + versao.Minor + "." + versao.Build;

            Nova();
        }

        public string Titulo => InformacoesProduto.Nome;

        public string Versao { get; }

        public Configuracao Configuracao => _config;

        public IList<OpcaoLista<TipoViagem>> TiposViagem => OpcoesListas.TiposViagem;

        public ObservableCollection<VeiculoItemViewModel> Veiculos { get; }

        public ICommand NovaCommand { get; }

        public ICommand CadastrarVeiculoCommand { get; }

        public ICommand GerenciarVeiculosCommand { get; }

        public ICommand ConfiguracoesCommand { get; }

        // ---------------- Campos da viagem ----------------

        public TipoViagem Tipo
        {
            get { return _tipo; }
            set
            {
                if (!Set(ref _tipo, value)) return;
                if (!_cargaIdaEditada) DefinirCargaIdaPadrao();
                Recalcular();
            }
        }

        public string Descricao { get { return _descricao; } set { Set(ref _descricao, value); } }

        public string Origem { get { return _origem; } set { Set(ref _origem, value); } }

        public string Destino { get { return _destino; } set { Set(ref _destino, value); } }

        public string DistanciaIda { get { return _distanciaIda; } set { Campo(ref _distanciaIda, value); } }

        public string KmExtras { get { return _kmExtras; } set { Campo(ref _kmExtras, value); } }

        public string CargaIda
        {
            get { return _cargaIda; }
            set
            {
                if (!_carregando) _cargaIdaEditada = true;
                Campo(ref _cargaIda, value);
            }
        }

        public string CargaVolta { get { return _cargaVolta; } set { Campo(ref _cargaVolta, value); } }

        public string PrecoGasolina { get { return _precoGasolina; } set { Campo(ref _precoGasolina, value); } }

        public string PrecoEtanol { get { return _precoEtanol; } set { Campo(ref _precoEtanol, value); } }

        public string PrecoDiesel { get { return _precoDiesel; } set { Campo(ref _precoDiesel, value); } }

        public bool UsaGasolina => VeiculosSelecionados.Any(v => v.Combustivel == Combustivel.Gasolina);

        public bool UsaEtanol => VeiculosSelecionados.Any(v => v.Combustivel == Combustivel.Etanol);

        public bool UsaDiesel => VeiculosSelecionados.Any(v => v.Combustivel == Combustivel.Diesel);

        public string Funcionarios { get { return _funcionarios; } set { Campo(ref _funcionarios, value); } }

        public string Dias { get { return _dias; } set { Campo(ref _dias, value); } }

        /// <summary>Vazio = automático (dias − 1).</summary>
        public string Noites { get { return _noites; } set { Campo(ref _noites, value); } }

        public bool QuartoCompartilhado
        {
            get { return _quartoCompartilhado; }
            set
            {
                if (!Set(ref _quartoCompartilhado, value)) return;
                OnPropertyChanged(nameof(QuartoIndividual));
                Recalcular();
            }
        }

        public bool QuartoIndividual
        {
            get { return !_quartoCompartilhado; }
            set { QuartoCompartilhado = !value; }
        }

        public string PessoasPorQuarto { get { return _pessoasPorQuarto; } set { Campo(ref _pessoasPorQuarto, value); } }

        public string DiariaHotel { get { return _diariaHotel; } set { Campo(ref _diariaHotel, value); } }

        public string Alimentacao { get { return _alimentacao; } set { Campo(ref _alimentacao, value); } }

        public string HorasExtras { get { return _horasExtras; } set { Campo(ref _horasExtras, value); } }

        public string ValorHoraExtra { get { return _valorHoraExtra; } set { Campo(ref _valorHoraExtra, value); } }

        public string Pedagio { get { return _pedagio; } set { Campo(ref _pedagio, value); } }

        public string Estacionamento { get { return _estacionamento; } set { Campo(ref _estacionamento, value); } }

        public string Outros { get { return _outros; } set { Campo(ref _outros, value); } }

        public string Contingencia { get { return _contingencia; } set { Campo(ref _contingencia, value); } }

        public string MargemLucro { get { return _margemLucro; } set { Campo(ref _margemLucro, value); } }

        // ---------------- Resultado ----------------

        public ResultadoCalculo Resultado
        {
            get { return _resultado; }
            private set
            {
                if (!Set(ref _resultado, value)) return;
                OnPropertyChanged(nameof(TemResultado));
                OnPropertyChanged(nameof(Alertas));
                OnPropertyChanged(nameof(ResumoEquipe));
                OnPropertyChanged(nameof(CargaIdaTexto));
            }
        }

        public bool TemResultado => _resultado != null;

        public IList<string> Alertas => _resultado?.Alertas ?? (IList<string>)new string[0];

        /// <summary>Ex.: "1 noite · 1 quarto".</summary>
        public string ResumoEquipe
        {
            get
            {
                if (_resultado == null) return string.Empty;
                return Plural(_resultado.Noites, "noite", "noites") + " · " + Plural(_resultado.Quartos, "quarto", "quartos");
            }
        }

        /// <summary>Ex.: "455 kg na ida".</summary>
        public string CargaIdaTexto => _resultado == null ? string.Empty : _resultado.CargaIdaKg.ToString("N0", Numeros.PtBr) + " kg na ida";

        /// <summary>Mensagem do painel quando não há resultado.</summary>
        public string MensagemResultado => "Preencha os campos destacados.";

        /// <summary>Mensagens dos campos com erro, mostradas no painel de resultado.</summary>
        public IList<string> Pendencias { get; private set; } = new string[0];

        /// <summary>Erro da seleção de veículos ou de um veículo selecionado.</summary>
        public string ErroVeiculos => ErroDe(nameof(Veiculos));

        public string Status { get { return _status; } private set { Set(ref _status, value); } }

        // ---------------- Comandos ----------------

        /// <summary>Nova estimativa com os valores padrão (Ctrl+N).</summary>
        public void Nova()
        {
            LembrarPrecos();
            _carregando = true;
            try
            {
                _tipo = TipoViagem.Entrega;
                _descricao = string.Empty;
                _origem = _config.CidadeSede;
                _destino = string.Empty;
                _distanciaIda = string.Empty;
                _kmExtras = string.Empty;
                _cargaIdaEditada = false;
                _cargaIda = Numeros.ParaEdicao(_config.CargaIda(_tipo));
                _cargaVolta = Numeros.ParaEdicao(_config.CargaVoltaPadrao);
                _precoGasolina = PrecoPadrao(Combustivel.Gasolina);
                _precoEtanol = PrecoPadrao(Combustivel.Etanol);
                _precoDiesel = PrecoPadrao(Combustivel.Diesel);
                _funcionarios = "1";
                _dias = "1";
                _noites = string.Empty;
                _quartoCompartilhado = true;
                _pessoasPorQuarto = _config.PessoasPorQuartoPadrao.ToString(Numeros.PtBr);
                _diariaHotel = string.Empty;   // P6: sem padrão
                _alimentacao = string.Empty;   // P6: sem padrão
                _horasExtras = string.Empty;
                _valorHoraExtra = Numeros.ParaEdicao(_config.ValorHoraExtraPadrao);
                _pedagio = string.Empty;
                _estacionamento = string.Empty;
                _outros = string.Empty;
                _contingencia = Numeros.ParaEdicao(_config.ContingenciaPadrao);
                _margemLucro = Numeros.ParaEdicao(_config.MargemLucroPadrao);
                RecarregarVeiculos(new HashSet<Guid>());
            }
            finally
            {
                _carregando = false;
            }

            OnPropertyChanged(string.Empty); // todas as propriedades
            Recalcular();
            Status = "Nova estimativa.";
        }

        private void CadastrarVeiculo()
        {
            var novo = _dialogos.EditarVeiculo(null, _config.Veiculos.Select(v => v.Nome));
            if (novo == null) return;

            _config.Veiculos.Add(novo);
            _repositorio.Salvar(_config);
            var selecionados = new HashSet<Guid>(VeiculosSelecionados.Select(v => v.Id)) { novo.Id };
            RecarregarVeiculos(selecionados);
            Recalcular();
            Status = "Veículo " + novo.Nome + " cadastrado.";
        }

        private void GerenciarVeiculos()
        {
            var selecionados = new HashSet<Guid>(VeiculosSelecionados.Select(v => v.Id));
            _dialogos.GerenciarVeiculos(_config.Veiculos);
            _repositorio.Salvar(_config);
            RecarregarVeiculos(selecionados);
            Recalcular();
        }

        private void AbrirConfiguracoes()
        {
            LembrarPrecos();
            if (!_dialogos.EditarConfiguracoes(_config)) return;
            _repositorio.Salvar(_config);
            Status = "Configurações salvas. Os novos padrões valem a partir da próxima estimativa (Nova).";
        }

        /// <summary>
        /// Guarda os preços de combustível digitados como novos padrões (o último preço usado).
        /// Chamado em Nova, ao abrir as configurações e ao fechar a janela.
        /// </summary>
        public void LembrarPrecos()
        {
            if (_config == null || _precoGasolina == null) return;
            var mudou = false;
            mudou |= LembrarPreco(Combustivel.Gasolina, _precoGasolina);
            mudou |= LembrarPreco(Combustivel.Etanol, _precoEtanol);
            mudou |= LembrarPreco(Combustivel.Diesel, _precoDiesel);
            if (mudou) _repositorio.Salvar(_config);
        }

        // ---------------- Cálculo ----------------

        private IEnumerable<Veiculo> VeiculosSelecionados => Veiculos.Where(v => v.Selecionado).Select(v => v.Modelo);

        private void Campo(ref string campo, string valor, [System.Runtime.CompilerServices.CallerMemberName] string nome = null)
        {
            if (Set(ref campo, valor, nome)) Recalcular();
        }

        private void Recalcular()
        {
            if (_carregando) return;

            var erros = new Dictionary<string, List<string>>();
            var p = new ParametrosViagem
            {
                Tipo = _tipo,
                Descricao = _descricao ?? string.Empty,
                DistanciaIdaKm = Decimal(_distanciaIda, nameof(DistanciaIda), erros) ?? 0m,
                KmExtras = Decimal(_kmExtras, nameof(KmExtras), erros) ?? 0m,
                CargaIdaPercentual = Decimal(_cargaIda, nameof(CargaIda), erros) ?? 0m,
                CargaVoltaPercentual = Decimal(_cargaVolta, nameof(CargaVolta), erros) ?? 0m,
                Veiculos = VeiculosSelecionados.ToList(),
                Funcionarios = Inteiro(_funcionarios, nameof(Funcionarios), erros) ?? 0,
                Dias = Inteiro(_dias, nameof(Dias), erros) ?? 0,
                NoitesInformadas = Inteiro(_noites, nameof(Noites), erros),
                TipoQuarto = _quartoCompartilhado ? TipoQuarto.Compartilhado : TipoQuarto.Individual,
                PessoasPorQuarto = Inteiro(_pessoasPorQuarto, nameof(PessoasPorQuarto), erros) ?? 0,
                DiariaHotel = Decimal(_diariaHotel, nameof(DiariaHotel), erros),
                AlimentacaoPessoaDia = Decimal(_alimentacao, nameof(Alimentacao), erros),
                HorasExtrasPorFuncionario = Decimal(_horasExtras, nameof(HorasExtras), erros) ?? 0m,
                ValorHoraExtra = Decimal(_valorHoraExtra, nameof(ValorHoraExtra), erros) ?? 0m,
                PedagioIdaCarro = Decimal(_pedagio, nameof(Pedagio), erros) ?? 0m,
                Estacionamento = Decimal(_estacionamento, nameof(Estacionamento), erros) ?? 0m,
                OutrosCustos = Decimal(_outros, nameof(Outros), erros) ?? 0m,
                ContingenciaPercentual = Decimal(_contingencia, nameof(Contingencia), erros) ?? 0m,
                MargemLucroPercentual = Decimal(_margemLucro, nameof(MargemLucro), erros) ?? 0m
            };
            AdicionarPreco(p, Combustivel.Gasolina, _precoGasolina, nameof(PrecoGasolina), erros);
            AdicionarPreco(p, Combustivel.Etanol, _precoEtanol, nameof(PrecoEtanol), erros);
            AdicionarPreco(p, Combustivel.Diesel, _precoDiesel, nameof(PrecoDiesel), erros);

            foreach (var erro in ValidadorParametros.Validar(p))
            {
                AdicionarErroDoCore(erro, p, erros);
            }

            DefinirErros(erros);
            Resultado = erros.Count == 0 ? CalculadoraCustos.Calcular(p) : null;
            Pendencias = erros.SelectMany(e => e.Value.Select(m => Pendencia(e.Key, m))).Distinct().ToList();
            OnPropertyChanged(nameof(Pendencias));

            OnPropertyChanged(nameof(ErroVeiculos));
            OnPropertyChanged(nameof(UsaGasolina));
            OnPropertyChanged(nameof(UsaEtanol));
            OnPropertyChanged(nameof(UsaDiesel));
        }

        private static void AdicionarErroDoCore(ErroValidacao erro, ParametrosViagem p, Dictionary<string, List<string>> erros)
        {
            string propriedade;
            if (CamposCore.TryGetValue(erro.Campo, out propriedade))
            {
                // Erro de leitura (texto inválido) tem prioridade sobre o do Core
                if (!erros.ContainsKey(propriedade)) Adicionar(erros, propriedade, erro.Mensagem);
                return;
            }

            if (erro.Campo.StartsWith("Veiculos[", StringComparison.Ordinal))
            {
                var fim = erro.Campo.IndexOf(']');
                int indice;
                var nome = int.TryParse(erro.Campo.Substring(9, fim - 9), out indice) && indice < p.Veiculos.Count
                    ? p.Veiculos[indice].Nome
                    : "selecionado";
                Adicionar(erros, nameof(Veiculos), "Veículo " + nome + ": " + erro.Mensagem + " Corrija em Veículos.");
            }
        }

        /// <summary>Mensagens genéricas de leitura ganham o nome do campo; as demais já dizem qual é.</summary>
        private static string Pendencia(string campo, string mensagem)
        {
            string rotulo;
            if ((mensagem == Numeros.MensagemInvalido || mensagem == Numeros.MensagemInteiro) && Rotulos.TryGetValue(campo, out rotulo))
            {
                return rotulo + ": " + char.ToLowerInvariant(mensagem[0]) + mensagem.Substring(1);
            }
            return mensagem;
        }

        private static decimal? Decimal(string texto, string campo, Dictionary<string, List<string>> erros)
        {
            decimal? valor;
            if (Numeros.TentarLerDecimal(texto, out valor)) return valor;
            Adicionar(erros, campo, Numeros.MensagemInvalido);
            return null;
        }

        private static int? Inteiro(string texto, string campo, Dictionary<string, List<string>> erros)
        {
            int? valor;
            if (Numeros.TentarLerInteiro(texto, out valor)) return valor;
            Adicionar(erros, campo, Numeros.MensagemInteiro);
            return null;
        }

        private static void AdicionarPreco(ParametrosViagem p, Combustivel combustivel, string texto, string campo,
            Dictionary<string, List<string>> erros)
        {
            var emUso = p.Veiculos.Any(v => v.Combustivel == combustivel);
            decimal? valor;
            if (!Numeros.TentarLerDecimal(texto, out valor))
            {
                if (emUso) Adicionar(erros, campo, Numeros.MensagemInvalido);
                return;
            }
            if (valor.HasValue) p.PrecoLitro[combustivel] = valor.Value;
        }

        private void DefinirCargaIdaPadrao()
        {
            _cargaIda = Numeros.ParaEdicao(_config.CargaIda(_tipo));
            OnPropertyChanged(nameof(CargaIda));
        }

        private void RecarregarVeiculos(ISet<Guid> selecionados)
        {
            Veiculos.Clear();
            foreach (var v in _config.Veiculos.Where(v => v.Ativo))
            {
                Veiculos.Add(new VeiculoItemViewModel(v, selecionados.Contains(v.Id), Recalcular));
            }
        }

        private string PrecoPadrao(Combustivel combustivel)
        {
            decimal preco;
            return _config.PrecoLitroPadrao.TryGetValue(combustivel, out preco) && preco > 0 ? Numeros.ParaEdicao(preco) : string.Empty;
        }

        private bool LembrarPreco(Combustivel combustivel, string texto)
        {
            decimal? valor;
            if (!Numeros.TentarLerDecimal(texto, out valor) || !valor.HasValue || valor.Value <= 0) return false;
            decimal atual;
            if (_config.PrecoLitroPadrao.TryGetValue(combustivel, out atual) && atual == valor.Value) return false;
            _config.PrecoLitroPadrao[combustivel] = valor.Value;
            return true;
        }

        private static string Plural(int n, string singular, string plural)
        {
            return n + " " + (n == 1 ? singular : plural);
        }
    }
}
