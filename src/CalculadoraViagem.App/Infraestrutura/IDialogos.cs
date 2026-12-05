using System.Collections.Generic;
using System;
using CalculadoraViagem.Core.Modelos;
using CalculadoraViagem.App.ViewModels;

namespace CalculadoraViagem.App.Infraestrutura
{
    /// <summary>
    /// Janelas e mensagens abertas pelos ViewModels. Separado em interface para que
    /// os ViewModels sejam testados sem abrir janelas.
    /// </summary>
    public interface IDialogos
    {
        /// <summary>Abre o cadastro de veículo. Retorna o veículo salvo ou null se cancelado.</summary>
        /// <param name="existente">Veículo a editar; null para um novo.</param>
        /// <param name="nomesEmUso">Nomes dos outros veículos (para evitar repetição).</param>
        Veiculo EditarVeiculo(Veiculo existente, IEnumerable<string> nomesEmUso);

        /// <summary>Abre a lista de veículos (novo/editar/excluir) sobre a lista recebida.</summary>
        void GerenciarVeiculos(IList<Veiculo> veiculos);

        /// <summary>Abre as configurações. Retorna true se o usuário salvou.</summary>
        bool EditarConfiguracoes(Configuracao configuracao);

        bool Confirmar(string mensagem);

        void Avisar(string mensagem);

        /// <summary>Abre o endereço no navegador padrão.</summary>
        void AbrirUrl(string url);

        /// <summary>Abre o manual do usuário (F1).</summary>
        void AbrirManual();

        /// <summary>Copia o texto para a área de transferência do Windows.</summary>
        void CopiarTexto(string texto);

        /// <summary>Abre o diálogo para salvar PDF e retorna o caminho escolhido; null cancela.</summary>
        string EscolherArquivoPdf(string nomeSugerido);

        /// <summary>Pergunta se o arquivo recém-gerado deve ser aberto.</summary>
        bool PerguntarAbrirArquivo(string caminho);

        /// <summary>Imprime o resumo pela impressora escolhida pelo usuário.</summary>
        void ImprimirResumo(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
            string origem, string destino);

        /// <summary>Abre a janela modal com a comparação dos cenários A × B.</summary>
        void CompararCenarios(ComparacaoViewModel comparacao);
    }
}
