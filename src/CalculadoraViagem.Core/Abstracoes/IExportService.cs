using System;
using CalculadoraViagem.Core.Modelos;

namespace CalculadoraViagem.Core.Abstracoes
{
    /// <summary>Gera formatos exportáveis sem depender de WPF, arquivos ou rede.</summary>
    public interface IExportService
    {
        string Gerar(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
            string origem, string destino, bool versaoCliente);
    
            void ExportarPdf(ParametrosViagem parametros, ResultadoCalculo resultado, DateTime data,
                string origem, string destino, bool versaoCliente, string caminho);
    }
}
