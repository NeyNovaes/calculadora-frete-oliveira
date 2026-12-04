using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>
    /// Campo de origem ou destino com sugestões do Google (UC-02). Sugere a partir de 3 letras,
    /// 300 ms depois da última tecla (docs/08, seção 4), com token de sessão.
    /// </summary>
    public sealed class EnderecoViewModel : ObservableObject
    {
        public const int MinimoLetras = 3;
        public static readonly TimeSpan Espera = TimeSpan.FromMilliseconds(300);

        private readonly IRotaService _rotas;
        private readonly Func<TimeSpan, CancellationToken, Task> _esperar;
        private CancellationTokenSource _pendente;
        private string _texto;
        private SugestaoEndereco _escolhido;
        private bool _listaAberta;
        private bool _aplicandoEscolha;
        private string _tokenSessao = NovoToken();

        /// <param name="esperar">Para testes; padrão Task.Delay.</param>
        public EnderecoViewModel(IRotaService rotas, Func<TimeSpan, CancellationToken, Task> esperar = null)
        {
            _rotas = rotas;
            _esperar = esperar ?? Task.Delay;
            Sugestoes = new ObservableCollection<SugestaoEndereco>();
        }

        /// <summary>Endereço escolhido mudou (ou foi desfeito ao editar o texto).</summary>
        public event EventHandler EscolhaMudou;

        /// <summary>Falha do Google ao sugerir (mensagem para o usuário).</summary>
        public event EventHandler<FalhaRotaException> Falhou;

        public ObservableCollection<SugestaoEndereco> Sugestoes { get; }

        public string Texto
        {
            get { return _texto; }
            set
            {
                if (!Set(ref _texto, value) || _aplicandoEscolha) return;
                if (_escolhido != null)
                {
                    _escolhido = null;
                    OnPropertyChanged(nameof(Escolhido));
                    EscolhaMudou?.Invoke(this, EventArgs.Empty);
                }
                var tarefa = AgendarSugestoesAsync(value);
            }
        }

        /// <summary>Sugestão escolhida na lista; null enquanto o usuário só digitou.</summary>
        public SugestaoEndereco Escolhido
        {
            get { return _escolhido; }
            set
            {
                if (value == null) return; // a ListBox limpa a seleção ao recarregar
                Cancelar();
                _escolhido = value;
                _aplicandoEscolha = true;
                try { Texto = value.Texto; }
                finally { _aplicandoEscolha = false; }
                _tokenSessao = NovoToken(); // a sessão termina na escolha
                Sugestoes.Clear();
                ListaAberta = false;
                OnPropertyChanged();
                EscolhaMudou?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool ListaAberta { get { return _listaAberta; } set { Set(ref _listaAberta, value); } }

        /// <summary>Define texto sem sugestões (ex.: cidade-sede vinda das configurações).</summary>
        public void Definir(string texto)
        {
            Cancelar();
            _aplicandoEscolha = true;
            try { Texto = texto; }
            finally { _aplicandoEscolha = false; }
            _escolhido = null;
            Sugestoes.Clear();
            ListaAberta = false;
            OnPropertyChanged(nameof(Escolhido));
        }

        /// <summary>Usado pela tela: Esc fecha a lista.</summary>
        public void FecharLista()
        {
            Cancelar();
            ListaAberta = false;
        }

        private async Task AgendarSugestoesAsync(string texto)
        {
            Cancelar();
            if (!_rotas.Disponivel || texto == null || texto.Trim().Length < MinimoLetras)
            {
                Sugestoes.Clear();
                ListaAberta = false;
                return;
            }

            var cts = new CancellationTokenSource();
            _pendente = cts;
            try
            {
                await _esperar(Espera, cts.Token);
                var lista = await _rotas.SugerirAsync(texto.Trim(), _tokenSessao, cts.Token);
                if (cts.IsCancellationRequested) return;
                Sugestoes.Clear();
                foreach (var s in lista) Sugestoes.Add(s);
                ListaAberta = Sugestoes.Count > 0;
            }
            catch (OperationCanceledException)
            {
                // o usuário continuou digitando
            }
            catch (FalhaRotaException e)
            {
                if (cts.IsCancellationRequested) return;
                Sugestoes.Clear();
                ListaAberta = false;
                Falhou?.Invoke(this, e);
            }
        }

        private void Cancelar()
        {
            if (_pendente == null) return;
            _pendente.Cancel();
            _pendente = null;
        }

        private static string NovoToken() => Guid.NewGuid().ToString();
    }
}
