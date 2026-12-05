using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.App.Infraestrutura.Exportacao;
using CalculadoraViagem.Core;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Exportacao;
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
        private readonly IRotaService _rotas;
        private readonly Func<DateTime> _agora;
        private string _descricao;
        private CancellationTokenSource _rotaPendente;
        private Rota _rota;
        private bool _aplicandoRota, _calculandoRota;
        private string _infoRota, _mensagemRota;
        private string _distanciaIda, _kmExtras, _cargaIda, _cargaVolta;
        private string _precoGasolina, _precoEtanol, _precoDiesel;
        private string _funcionarios, _dias, _noites, _pessoasPorQuarto;
        private bool _quartoCompartilhado;
        private string _diariaHotel, _alimentacao, _horasExtras, _valorHoraExtra;
        private string _pedagio, _estacionamento, _outros, _contingencia, _margemLucro;
        private bool _cargaIdaEditada;
        private bool _carregando;
        private ResultadoCalculo _resultado;
        private ParametrosViagem _parametros;
        private readonly IExportService _exportador;
        private CenarioEstimativa _cenarioA;
        private ComparacaoViewModel _comparacao;
        private string _status;

        /// <param name="rotas">Google Maps (Fase 4); sem chave, o programa fica no modo manual (RN-09).</param>
        /// <param name="agora">Relógio, para a hora da rota na barra de status.</param>
        public MainViewModel(IConfigRepository repositorio, IDialogos dialogos, IRotaService rotas, Func<DateTime> agora = null,
            Func<TimeSpan, CancellationToken, Task> esperar = null, IExportService exportador = null)
        {
            _repositorio = repositorio;
            _dialogos = dialogos;
            _rotas = rotas;
            _exportador = exportador ?? new PdfExportService();
            _agora = agora ?? (() => DateTime.Now);
            _config = repositorio.Carregar();

            Origem = new EnderecoViewModel(rotas, esperar);
            Destino = new EnderecoViewModel(rotas, esperar);
            Origem.EscolhaMudou += (s, e) => AoMudarEndereco();
            Destino.EscolhaMudou += (s, e) => AoMudarEndereco();
            Origem.Falhou += (s, e) => MostrarFalhaRota(e);
            Destino.Falhou += (s, e) => MostrarFalhaRota(e);
            VerRotaCommand = new RelayCommand(VerRota, () => !string.IsNullOrWhiteSpace(Origem.Texto) && !string.IsNullOrWhiteSpace(Destino.Texto));
            TentarRotaCommand = new RelayCommand(() => { var t = CalcularRotaAsync(); }, () => Origem.Escolhido != null && Destino.Escolhido != null && !_calculandoRota);
            CopiarResumoCommand = new RelayCommand(CopiarResumo, () => TemResultado);
            AbrirWhatsAppCommand = new RelayCommand(AbrirWhatsApp, () => TemResultado);
            ExportarPdfCommand = new RelayCommand(ExportarPdf, () => TemResultado);
            ImprimirCommand = new RelayCommand(Imprimir, () => TemResultado);
            CompararCommand = new RelayCommand(Comparar, () => TemResultado);

            Veiculos = new ObservableCollection<VeiculoItemViewModel>();
            NovaCommand = new RelayCommand(Nova);
            LimparCommand = new RelayCommand(Limpar);
            CadastrarVeiculoCommand = new RelayCommand(CadastrarVeiculo);
            GerenciarVeiculosCommand = new RelayCommand(GerenciarVeiculos);
            ConfiguracoesCommand = new RelayCommand(AbrirConfiguracoes);

            Versao = VersaoDoPrograma();
            AjudaCommand = new RelayCommand(() => _dialogos.AbrirManual());

            Nova();
        }

        public string Titulo => InformacoesProduto.Nome;

        public string Versao { get; }

        /// <summary>F1: manual do usuário (embutido no .exe).</summary>
        public ICommand AjudaCommand { get; }

        /// <summary>Ex.: "v1.0.0-rc.1" (versão informativa, sem o hash do commit).</summary>
        public static string VersaoDoPrograma()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var info = (AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(assembly, typeof(AssemblyInformationalVersionAttribute));
            var texto = info?.InformationalVersion;
            if (string.IsNullOrEmpty(texto))
            {
                var v = assembly.GetName().Version;
                texto = v.Major + "." + v.Minor + "." + v.Build;
            }
            var mais = texto.IndexOf('+');
            return "v" + (mais >= 0 ? texto.Substring(0, mais) : texto);
        }

        public Configuracao Configuracao => _config;

        public IList<OpcaoLista<TipoViagem>> TiposViagem => OpcoesListas.TiposViagem;

        public ObservableCollection<VeiculoItemViewModel> Veiculos { get; }

        public ICommand NovaCommand { get; }

        public ICommand LimparCommand { get; }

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

        public EnderecoViewModel Origem { get; }

        public EnderecoViewModel Destino { get; }

        public ICommand VerRotaCommand { get; }

        public ICommand TentarRotaCommand { get; }

        public ICommand CopiarResumoCommand { get; }

        public ICommand AbrirWhatsAppCommand { get; }

        public ICommand ExportarPdfCommand { get; }

        public ICommand ImprimirCommand { get; }

        public ICommand CompararCommand { get; }

        public string TextoComparar => _cenarioA == null ? "Guardar como A" : "Comparar";

        /// <summary>Há chave do Google configurada.</summary>
        public bool RotaAutomatica => _rotas.Disponivel;

        public bool CalculandoRota { get { return _calculandoRota; } private set { Set(ref _calculandoRota, value); } }

        /// <summary>Ex.: "Google: 300 km · 4 h 10 min · pedágio R$ 25,40 (carro)".</summary>
        public string InfoRota { get { return _infoRota; } private set { Set(ref _infoRota, value); } }

        /// <summary>Falha ou aviso da rota automática.</summary>
        public string MensagemRota { get { return _mensagemRota; } private set { Set(ref _mensagemRota, value); } }

        /// <summary>Tempo de direção na ida, como referência para as horas extras.</summary>
        public string DuracaoIdaTexto => _rota?.DuracaoIda == null ? string.Empty : "direção na ida: " + FormatarDuracao(_rota.DuracaoIda.Value);

        public string DistanciaIda
        {
            get { return _distanciaIda; }
            set
            {
                Campo(ref _distanciaIda, value);
                if (!_aplicandoRota && !_carregando && _rota != null && !_rota.Manual)
                {
                    InfoRota = "Distância alterada à mão (o Google indicou " + Numeros.ParaEdicao(_rota.DistanciaIdaKm) + " km).";
                }
            }
        }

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
                Origem.Definir(_config.CidadeSede);
                Destino.Definir(string.Empty);
                CancelarRota();
                _rota = null;
                _infoRota = null;
                _mensagemRota = RotaAutomatica ? null : FalhaRotaException.MensagemPara(TipoFalhaRota.SemChave);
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

        private void Limpar()
        {
            LimparComparacao();
            Nova();
            Status = "Campos limpos.";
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
            OnPropertyChanged(nameof(RotaAutomatica));
            MensagemRota = RotaAutomatica ? null : FalhaRotaException.MensagemPara(TipoFalhaRota.SemChave);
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

        // ---------------- Rota (Fase 4) ----------------

        private void AoMudarEndereco()
        {
            if (Origem.Escolhido != null && Destino.Escolhido != null)
            {
                var t = CalcularRotaAsync();
            }
            else
            {
                CancelarRota();
            }
        }

        /// <summary>Calcula a rota entre os endereços escolhidos e preenche distância e pedágio (UC-02).</summary>
        public async Task CalcularRotaAsync()
        {
            var origem = Origem.Escolhido;
            var destino = Destino.Escolhido;
            if (origem == null || destino == null) return;

            CancelarRota();
            var cts = new CancellationTokenSource();
            _rotaPendente = cts;
            CalculandoRota = true;
            MensagemRota = null;
            InfoRota = "Calculando a rota…";
            try
            {
                var rota = await _rotas.CalcularRotaAsync(origem, destino, cts.Token);
                if (cts.IsCancellationRequested) return;
                AplicarRota(rota);
            }
            catch (OperationCanceledException)
            {
                // outra rota foi pedida
            }
            catch (FalhaRotaException e)
            {
                if (cts.IsCancellationRequested) return;
                InfoRota = null;
                MostrarFalhaRota(e);
            }
            finally
            {
                if (_rotaPendente == cts)
                {
                    _rotaPendente = null;
                    CalculandoRota = false;
                }
            }
        }

        private void AplicarRota(Rota rota)
        {
            _rota = rota;
            _aplicandoRota = true;
            try
            {
                DistanciaIda = Numeros.ParaEdicao(rota.DistanciaIdaKm);
                if (rota.PedagioIdaEstimado.HasValue) Pedagio = Numeros.ParaEdicao(rota.PedagioIdaEstimado.Value);
            }
            finally
            {
                _aplicandoRota = false;
            }

            var info = "Google: " + rota.DistanciaIdaKm.ToString("N1", Numeros.PtBr) + " km na ida";
            if (rota.DuracaoIda.HasValue) info += " · " + FormatarDuracao(rota.DuracaoIda.Value);
            if (!rota.PedagioIdaEstimado.HasValue) info += " · há pedágio, mas o Google não informou o valor: digite";
            else if (rota.PedagioIdaEstimado.Value == 0m) info += " · sem pedágio previsto";
            else info += " · pedágio " + rota.PedagioIdaEstimado.Value.ToString("C", Numeros.PtBr) + " (carro)";
            InfoRota = info;
            MensagemRota = null;
            OnPropertyChanged(nameof(DuracaoIdaTexto));
            Status = "Rota calculada pelo Google · " + _agora().ToString("dd/MM/yyyy HH:mm", Numeros.PtBr);
        }

        private void MostrarFalhaRota(FalhaRotaException e)
        {
            MensagemRota = e.Message;
            Status = e.Message;
        }

        private void CancelarRota()
        {
            if (_rotaPendente == null) return;
            _rotaPendente.Cancel();
            _rotaPendente = null;
            CalculandoRota = false;
        }

        /// <summary>Abre a rota no navegador (Google Maps URLs, sem chave e sem custo).</summary>
        private void VerRota()
        {
            _dialogos.AbrirUrl(UrlGoogleMaps(Origem, Destino));
        }

        private void CopiarResumo()
        {
            if (_parametros == null || _resultado == null) return;
            var texto = _exportador.Gerar(_parametros, _resultado, _agora(), Origem.Texto, Destino.Texto, false);
            _dialogos.CopiarTexto(texto);
            Status = "Resumo copiado.";
        }

        private void AbrirWhatsApp()
        {
            if (_parametros == null || _resultado == null) return;
            var texto = _exportador.Gerar(_parametros, _resultado, _agora(), Origem.Texto, Destino.Texto, true);
            _dialogos.AbrirUrl("https://wa.me/?text=" + Uri.EscapeDataString(texto));
            Status = "WhatsApp aberto no navegador.";
        }

        private void ExportarPdf()
        {
            if (_parametros == null || _resultado == null) return;

            var data = _agora();
            var destino = (Destino.Texto ?? string.Empty).Trim();
            var nomeDestino = string.Concat(destino.Split(Path.GetInvalidFileNameChars()))
                .Replace(" ", "-");
            if (string.IsNullOrWhiteSpace(nomeDestino)) nomeDestino = "Destino";
            var nomeSugerido = "Estimativa-" + data.ToString("yyyyMMdd-HHmm", Numeros.PtBr) +
                "-" + nomeDestino + ".pdf";

            var caminho = _dialogos.EscolherArquivoPdf(nomeSugerido);
            if (string.IsNullOrWhiteSpace(caminho)) return;

            var versaoCliente = _dialogos.Confirmar("Deseja gerar a versão para o cliente (sem custos internos e lucro)?");
            _exportador.ExportarPdf(_parametros, _resultado, data, Origem.Texto, Destino.Texto,
                versaoCliente, caminho);
            Status = "PDF salvo em: " + caminho;

            if (_dialogos.PerguntarAbrirArquivo(caminho))
                _dialogos.AbrirUrl(caminho);
        }

        private void Imprimir()
        {
            if (_parametros == null || _resultado == null) return;
            _dialogos.ImprimirResumo(_parametros, _resultado, _agora(), Origem.Texto, Destino.Texto);
            Status = "Resumo enviado para impressão.";
        }

        private void Comparar()
        {
            if (_parametros == null || _resultado == null) return;

            if (_cenarioA == null)
            {
                // Primeiro clique só guarda A; comparar A com ele mesmo não informa nada
                _cenarioA = CriarCenario("Cenário A", _parametros, _resultado);
                OnPropertyChanged(nameof(TextoComparar));
                Status = "Cenário A guardado. Altere a estimativa e clique em Comparar.";
                return;
            }

            var atual = CriarCenario("Cenário B", _parametros, _resultado);

            _comparacao = new ComparacaoViewModel(_cenarioA, atual,
                () => CriarCenario("Cenário atual", _parametros, _resultado),
                LimparComparacao,
                TrocarAComAtual);
            _dialogos.CompararCenarios(_comparacao);
        }

        private void LimparComparacao()
        {
            _cenarioA = null;
            _comparacao = null;
            OnPropertyChanged(nameof(TextoComparar));
        }

        private void TrocarAComAtual()
        {
            if (_parametros == null || _resultado == null) return;
            _cenarioA = CriarCenario("Cenário A", _parametros, _resultado);
            OnPropertyChanged(nameof(TextoComparar));
        }

        private static CenarioEstimativa CriarCenario(string rotulo, ParametrosViagem parametros, ResultadoCalculo resultado)
        {
            return new CenarioEstimativa(rotulo, Clonar(parametros), Clonar(resultado));
        }

        private static ParametrosViagem Clonar(ParametrosViagem origem)
        {
            var copia = new ParametrosViagem
            {
                Tipo = origem.Tipo,
                Descricao = origem.Descricao,
                DistanciaIdaKm = origem.DistanciaIdaKm,
                KmExtras = origem.KmExtras,
                CargaIdaPercentual = origem.CargaIdaPercentual,
                CargaVoltaPercentual = origem.CargaVoltaPercentual,
                Funcionarios = origem.Funcionarios,
                Dias = origem.Dias,
                NoitesInformadas = origem.NoitesInformadas,
                TipoQuarto = origem.TipoQuarto,
                PessoasPorQuarto = origem.PessoasPorQuarto,
                DiariaHotel = origem.DiariaHotel,
                AlimentacaoPessoaDia = origem.AlimentacaoPessoaDia,
                HorasExtrasPorFuncionario = origem.HorasExtrasPorFuncionario,
                ValorHoraExtra = origem.ValorHoraExtra,
                PedagioIdaCarro = origem.PedagioIdaCarro,
                Estacionamento = origem.Estacionamento,
                OutrosCustos = origem.OutrosCustos,
                ContingenciaPercentual = origem.ContingenciaPercentual,
                MargemLucroPercentual = origem.MargemLucroPercentual
            };
            foreach (var veiculo in origem.Veiculos)
            {
                var novo = new Veiculo
                {
                    Id = veiculo.Id,
                    Nome = veiculo.Nome,
                    Placa = veiculo.Placa,
                    Categoria = veiculo.Categoria,
                    Combustivel = veiculo.Combustivel,
                    KmPorLitroVazio = veiculo.KmPorLitroVazio,
                    CapacidadeCargaKg = veiculo.CapacidadeCargaKg,
                    PerdaRendimentoCargaMaxima = veiculo.PerdaRendimentoCargaMaxima,
                    DesgastePorKm = veiculo.DesgastePorKm,
                    MultiplicadorPedagio = veiculo.MultiplicadorPedagio,
                    Lugares = veiculo.Lugares,
                    AConferir = veiculo.AConferir,
                    Ativo = veiculo.Ativo
                };
                copia.Veiculos.Add(novo);
            }
            foreach (var preco in origem.PrecoLitro)
                copia.PrecoLitro[preco.Key] = preco.Value;
            return copia;
        }

        private static ResultadoCalculo Clonar(ResultadoCalculo origem)
        {
            var copia = new ResultadoCalculo
            {
                DistanciaTotalKm = origem.DistanciaTotalKm,
                Litros = origem.Litros,
                CargaIdaKg = origem.CargaIdaKg,
                Noites = origem.Noites,
                Quartos = origem.Quartos,
                Combustivel = origem.Combustivel,
                Pedagio = origem.Pedagio,
                Hospedagem = origem.Hospedagem,
                Alimentacao = origem.Alimentacao,
                HorasExtras = origem.HorasExtras,
                Desgaste = origem.Desgaste,
                Extras = origem.Extras,
                Subtotal = origem.Subtotal,
                Contingencia = origem.Contingencia,
                Total = origem.Total,
                PrecoSugeridoCliente = origem.PrecoSugeridoCliente,
                Lucro = origem.Lucro,
                CustoPorKm = origem.CustoPorKm,
                CustoPorFuncionario = origem.CustoPorFuncionario,
                CustoPorDia = origem.CustoPorDia
            };
            foreach (var detalhe in origem.Veiculos)
                copia.Veiculos.Add(new DetalheVeiculo
                {
                    Nome = detalhe.Nome,
                    KmPorLitroIda = detalhe.KmPorLitroIda,
                    KmPorLitroVolta = detalhe.KmPorLitroVolta,
                    Litros = detalhe.Litros,
                    CargaIdaKg = detalhe.CargaIdaKg,
                    CustoCombustivel = detalhe.CustoCombustivel
                });
            foreach (var alerta in origem.Alertas)
                copia.Alertas.Add(alerta);
            return copia;
        }

        public static string UrlGoogleMaps(EnderecoViewModel origem, EnderecoViewModel destino)
        {
            var url = "https://www.google.com/maps/dir/?api=1&travelmode=driving" +
                      "&origin=" + Uri.EscapeDataString((origem.Texto ?? string.Empty).Trim()) +
                      "&destination=" + Uri.EscapeDataString((destino.Texto ?? string.Empty).Trim());
            if (origem.Escolhido != null) url += "&origin_place_id=" + Uri.EscapeDataString(origem.Escolhido.PlaceId);
            if (destino.Escolhido != null) url += "&destination_place_id=" + Uri.EscapeDataString(destino.Escolhido.PlaceId);
            return url;
        }

        public static string FormatarDuracao(TimeSpan duracao)
        {
            var minutos = (int)Math.Round(duracao.TotalMinutes, MidpointRounding.AwayFromZero);
            var horas = minutos / 60;
            minutos %= 60;
            if (horas == 0) return minutos + " min";
            return minutos == 0 ? horas + " h" : horas + " h " + minutos + " min";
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
            _parametros = p;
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
