namespace CalculadoraViagem.Core.Modelos
{
    /// <summary>Combustível usado pelo veículo.</summary>
    public enum Combustivel
    {
        Gasolina,
        Etanol,
        Diesel
    }

    /// <summary>Tipo da viagem. Define a carga padrão na ida (RN-19).</summary>
    public enum TipoViagem
    {
        Entrega,
        Manutencao,
        Vendas,
        Outro
    }

    /// <summary>Forma de hospedagem da equipe (RN-04).</summary>
    public enum TipoQuarto
    {
        Compartilhado,
        Individual
    }

    /// <summary>Categoria do veículo. Define as sugestões de desgaste, perda com carga e pedágio (RN-18).</summary>
    public enum CategoriaVeiculo
    {
        Leve,
        Picape,
        Van,
        Caminhao2Eixos,
        Caminhao3Eixos
    }

    /// <summary>Textos de exibição das enumerações, em pt-BR.</summary>
    public static class TextosEnumeracoes
    {
        public static string Nome(this Combustivel combustivel)
        {
            switch (combustivel)
            {
                case Combustivel.Gasolina: return "gasolina";
                case Combustivel.Etanol: return "etanol";
                case Combustivel.Diesel: return "diesel";
                default: return combustivel.ToString().ToLowerInvariant();
            }
        }

        public static string Nome(this TipoViagem tipo)
        {
            switch (tipo)
            {
                case TipoViagem.Entrega: return "Entrega";
                case TipoViagem.Manutencao: return "Manutenção";
                case TipoViagem.Vendas: return "Vendas";
                default: return "Outro";
            }
        }

        public static string Nome(this CategoriaVeiculo categoria)
        {
            switch (categoria)
            {
                case CategoriaVeiculo.Leve: return "Leve";
                case CategoriaVeiculo.Picape: return "Picape";
                case CategoriaVeiculo.Van: return "Van / utilitário";
                case CategoriaVeiculo.Caminhao2Eixos: return "Caminhão 2 eixos";
                default: return "Caminhão 3 eixos";
            }
        }
    }
}
