using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using CalculadoraViagem.App.Infraestrutura;
using CalculadoraViagem.App.Infraestrutura.Mvvm;
using CalculadoraViagem.Core;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.Core.Validacao;

namespace CalculadoraViagem.App.ViewModels
{
    /// <summary>
    /// Janela "Cadastrar veículo" (UC-04; docs/09, seção 3). Trocar a categoria preenche
    /// desgaste, perda com carga e multiplicador de pedágio, se o usuário ainda não os alterou.
    /// </summary>
    public sealed class VeiculoEditorViewModel : ViewModelComErros
    {
        private readonly Veiculo _original;
        private readonly HashSet<string> _nomesEmUso;
        private bool _aplicandoSugestao, _desgasteEditado, _perdaEditada, _multiplicadorEditado;

        private string _nome, _placa, _kmPorLitro, _capacidade, _perda, _desgaste, _multiplicador, _lugares;
        private CategoriaVeiculo _categoria;
        private Combustivel _combustivel;

        public VeiculoEditorViewModel(Veiculo existente, IEnumerable<string> nomesEmUso)
        {
            _original = existente;
            _nomesEmUso = new HashSet<string>(
                (nomesEmUso ?? Enumerable.Empty<string>())
                    .Where(n => existente == null || !string.Equals(n, existente.Nome, StringComparison.OrdinalIgnoreCase))
                    .Select(Normalizar));

            SalvarCommand = new RelayCommand(Salvar);
            CancelarCommand = new RelayCommand(() => FecharSolicitado?.Invoke(this, false));

            if (existente == null)
            {
                Titulo = "Cadastrar veículo";
                _categoria = CategoriaVeiculo.Picape;
                _combustivel = Combustivel.Gasolina;
                _lugares = "2";
                AplicarSugestao();
            }
            else
            {
                Titulo = "Editar veículo";
                _nome = existente.Nome;
                _placa = existente.Placa;
                _categoria = existente.Categoria;
                _combustivel = existente.Combustivel;
                _kmPorLitro = Numeros.ParaEdicao(existente.KmPorLitroVazio);
                _capacidade = Numeros.ParaEdicao(existente.CapacidadeCargaKg);
                _perda = Numeros.ParaEdicao(existente.PerdaRendimentoCargaMaxima);
                _desgaste = Numeros.ParaEdicao(existente.DesgastePorKm);
                _multiplicador = Numeros.ParaEdicao(existente.MultiplicadorPedagio);
                _lugares = existente.Lugares.ToString(Numeros.PtBr);
                AConferir = existente.AConferir;
            }
        }

        /// <summary>Pedido para fechar a janela: true = salvo, false = cancelado.</summary>
        public event EventHandler<bool> FecharSolicitado;

        public string Titulo { get; }

        /// <summary>Veículo pré-cadastrado ainda não revisado (mostra o aviso na janela).</summary>
        public bool AConferir { get; }

        /// <summary>Veículo salvo; null até o usuário salvar.</summary>
        public Veiculo Resultado { get; private set; }

        public ICommand SalvarCommand { get; }

        public ICommand CancelarCommand { get; }

        public IList<OpcaoLista<CategoriaVeiculo>> Categorias => OpcoesListas.Categorias;

        public IList<OpcaoLista<Combustivel>> Combustiveis => OpcoesListas.Combustiveis;

        public string Nome { get { return _nome; } set { Set(ref _nome, value); } }

        public string Placa { get { return _placa; } set { Set(ref _placa, value); } }

        public CategoriaVeiculo Categoria
        {
            get { return _categoria; }
            set { if (Set(ref _categoria, value)) AplicarSugestao(); }
        }

        public Combustivel Combustivel { get { return _combustivel; } set { Set(ref _combustivel, value); } }

        public string KmPorLitro { get { return _kmPorLitro; } set { Set(ref _kmPorLitro, value); } }

        public string Capacidade { get { return _capacidade; } set { Set(ref _capacidade, value); } }

        public string Perda
        {
            get { return _perda; }
            set { if (Set(ref _perda, value) && !_aplicandoSugestao) _perdaEditada = true; }
        }

        public string Desgaste
        {
            get { return _desgaste; }
            set { if (Set(ref _desgaste, value) && !_aplicandoSugestao) _desgasteEditado = true; }
        }

        public string Multiplicador
        {
            get { return _multiplicador; }
            set { if (Set(ref _multiplicador, value) && !_aplicandoSugestao) _multiplicadorEditado = true; }
        }

        public string Lugares { get { return _lugares; } set { Set(ref _lugares, value); } }

        public void Salvar()
        {
            var erros = new Dictionary<string, List<string>>();
            var v = new Veiculo
            {
                Id = _original?.Id ?? Guid.NewGuid(),
                Nome = (_nome ?? string.Empty).Trim(),
                Placa = (_placa ?? string.Empty).Trim().ToUpperInvariant(),
                Categoria = _categoria,
                Combustivel = _combustivel,
                KmPorLitroVazio = Ler(_kmPorLitro, nameof(KmPorLitro), erros),
                CapacidadeCargaKg = Ler(_capacidade, nameof(Capacidade), erros),
                PerdaRendimentoCargaMaxima = Ler(_perda, nameof(Perda), erros),
                DesgastePorKm = Ler(_desgaste, nameof(Desgaste), erros),
                MultiplicadorPedagio = Ler(_multiplicador, nameof(Multiplicador), erros),
                AConferir = false,
                Ativo = true
            };

            int? lugares;
            if (!Numeros.TentarLerInteiro(_lugares, out lugares)) Adicionar(erros, nameof(Lugares), Numeros.MensagemInteiro);
            v.Lugares = lugares ?? 0;

            foreach (var erro in ValidadorParametros.ValidarVeiculo(v))
            {
                var campo = MapearCampo(erro.Campo);
                if (!erros.ContainsKey(campo)) Adicionar(erros, campo, erro.Mensagem);
            }

            if (!string.IsNullOrEmpty(v.Nome) && _nomesEmUso.Contains(Normalizar(v.Nome)))
                Adicionar(erros, nameof(Nome), "Já existe um veículo com este nome.");

            DefinirErros(erros);
            if (erros.Count > 0) return;

            Resultado = v;
            FecharSolicitado?.Invoke(this, true);
        }

        private void AplicarSugestao()
        {
            var s = SugestaoCategoria.Para(_categoria);
            _aplicandoSugestao = true;
            try
            {
                if (!_desgasteEditado) Desgaste = Numeros.ParaEdicao(s.DesgastePorKm);
                if (!_perdaEditada) Perda = Numeros.ParaEdicao(s.PerdaRendimentoCargaMaxima);
                if (!_multiplicadorEditado) Multiplicador = Numeros.ParaEdicao(s.MultiplicadorPedagio);
            }
            finally
            {
                _aplicandoSugestao = false;
            }
        }

        private static decimal Ler(string texto, string campo, Dictionary<string, List<string>> erros)
        {
            decimal? valor;
            if (!Numeros.TentarLerDecimal(texto, out valor))
            {
                Adicionar(erros, campo, Numeros.MensagemInvalido);
                return 0m;
            }
            return valor ?? 0m;
        }

        private static string MapearCampo(string campoCore)
        {
            switch (campoCore)
            {
                case nameof(Veiculo.KmPorLitroVazio): return nameof(KmPorLitro);
                case nameof(Veiculo.CapacidadeCargaKg): return nameof(Capacidade);
                case nameof(Veiculo.PerdaRendimentoCargaMaxima): return nameof(Perda);
                case nameof(Veiculo.DesgastePorKm): return nameof(Desgaste);
                case nameof(Veiculo.MultiplicadorPedagio): return nameof(Multiplicador);
                default: return campoCore; // Nome, Lugares
            }
        }

        private static string Normalizar(string nome)
        {
            return (nome ?? string.Empty).Trim().ToUpperInvariant();
        }
    }
}
