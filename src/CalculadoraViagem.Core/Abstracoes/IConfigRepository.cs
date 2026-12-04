using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Abstracoes
{
    /// <summary>Leitura e gravação da configuração (implementada em App/Infraestrutura).</summary>
    public interface IConfigRepository
    {
        /// <summary>
        /// Carrega a configuração. Sem arquivo, cria a padrão com a frota inicial.
        /// Com arquivo corrompido, guarda uma cópia, usa a padrão e preenche <see cref="AvisoUltimaCarga"/>.
        /// </summary>
        Configuracao Carregar();

        void Salvar(Configuracao configuracao);

        /// <summary>Mensagem para o usuário sobre a última carga; null se tudo correu bem.</summary>
        string AvisoUltimaCarga { get; }
    }
}
