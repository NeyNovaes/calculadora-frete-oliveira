package br.com.oliveira.calculadoraviagem.core

import java.math.BigDecimal
import java.util.UUID

// Os nomes das enumerações e propriedades são os mesmos do CalculadoraViagem.Core (C#):
// eles vão para o config.json, que pode ser trocado entre o PC e o celular (RF-41).

enum class Combustivel(val nome: String) {
    Gasolina("gasolina"),
    Etanol("etanol"),
    Diesel("diesel"),
}

/** Tipo da viagem. Define a carga padrão na ida (RN-19). */
enum class TipoViagem(val nome: String) {
    Entrega("Entrega"),
    Manutencao("Manutenção"),
    Vendas("Vendas"),
    Outro("Outro"),
}

/** Categoria do veículo e os valores sugeridos por ela (RN-18; docs/05, seção 4). */
enum class CategoriaVeiculo(
    val nome: String,
    val desgastePorKm: BigDecimal,
    val perdaRendimentoCargaMaxima: BigDecimal,
    val multiplicadorPedagio: BigDecimal,
) {
    Leve("Leve", "0.25", "10", "1"),
    Picape("Picape", "0.30", "15", "1"),
    Van("Van / utilitário", "0.55", "20", "1"),
    Caminhao2Eixos("Caminhão 2 eixos", "0.95", "30", "2"),
    Caminhao3Eixos("Caminhão 3 eixos", "1.15", "30", "3");

    constructor(nome: String, desgaste: String, perda: String, multiplicador: String) :
        this(nome, BigDecimal(desgaste), BigDecimal(perda), BigDecimal(multiplicador))
}

/** Veículo da frota (RF-10). Percentuais em pontos percentuais: 15 = 15%. */
data class Veiculo(
    val id: String = UUID.randomUUID().toString(),
    val nome: String,
    val placa: String = "",
    val categoria: CategoriaVeiculo,
    val combustivel: Combustivel,
    /** Quantos km faz com 1 litro, vazio, em estrada. */
    val kmPorLitroVazio: BigDecimal,
    /** Carga útil máxima do fabricante. */
    val capacidadeCargaKg: BigDecimal,
    /** Quanto o km/L cai com a carga máxima, em % (RN-19). */
    val perdaRendimentoCargaMaxima: BigDecimal = categoria.perdaRendimentoCargaMaxima,
    /** Pneus, óleo, manutenção e depreciação por km (RN-08). */
    val desgastePorKm: BigDecimal = categoria.desgastePorKm,
    /** Quantas vezes a tarifa de carro o veículo paga (RN-07). */
    val multiplicadorPedagio: BigDecimal = categoria.multiplicadorPedagio,
    val lugares: Int = 2,
    /** Pré-cadastrado com valores estimados, ainda não revisado. */
    val aConferir: Boolean = false,
    val ativo: Boolean = true,
)

/**
 * Entradas de uma estimativa (docs/05, seção 1). Percentuais em pontos percentuais.
 * A viagem é sempre de ida e volta (RN-01).
 */
data class ParametrosViagem(
    val tipo: TipoViagem = TipoViagem.Entrega,
    val descricao: String = "",
    val distanciaIdaKm: BigDecimal,
    /** Km rodados no destino, com a carga da ida. */
    val kmExtras: BigDecimal = BigDecimal.ZERO,
    val cargaIdaPercentual: BigDecimal = ValoresPadrao.CARGA_IDA,
    val cargaVoltaPercentual: BigDecimal = ValoresPadrao.CARGA_VOLTA,
    val veiculos: List<Veiculo>,
    val precoLitro: Map<Combustivel, BigDecimal>,
    val funcionarios: Int = 1,
    val dias: Int = 1,
    /** null usa o padrão dias − 1 (RN-03). */
    val noitesInformadas: Int? = null,
    val quartoCompartilhado: Boolean = true,
    val pessoasPorQuarto: Int = ValoresPadrao.PESSOAS_POR_QUARTO,
    /** Diária por quarto; obrigatória quando há noites (RN-17). */
    val diariaHotel: BigDecimal? = null,
    /** Obrigatória, aceita 0 (RN-17). */
    val alimentacaoPessoaDia: BigDecimal? = null,
    val horasExtrasPorFuncionario: BigDecimal = BigDecimal.ZERO,
    val valorHoraExtra: BigDecimal = BigDecimal.ZERO,
    /** Pedágio da ida para carro de passeio. */
    val pedagioIdaCarro: BigDecimal = BigDecimal.ZERO,
    val estacionamento: BigDecimal = BigDecimal.ZERO,
    val outrosCustos: BigDecimal = BigDecimal.ZERO,
    val contingenciaPercentual: BigDecimal = ValoresPadrao.CONTINGENCIA,
    val margemLucroPercentual: BigDecimal = ValoresPadrao.MARGEM_LUCRO,
)

/** Consumo e custo de um veículo da estimativa, sem arredondar. */
data class DetalheVeiculo(
    val nome: String,
    val kmPorLitroIda: BigDecimal,
    val kmPorLitroVolta: BigDecimal,
    val litros: BigDecimal,
    val cargaIdaKg: BigDecimal,
    val custoCombustivel: BigDecimal,
)

/** Valores em R$ já arredondados por categoria (RN-10); litros e km/L sem arredondamento. */
data class ResultadoCalculo(
    val distanciaTotalKm: BigDecimal,
    val litros: BigDecimal,
    val cargaIdaKg: BigDecimal,
    val noites: Int,
    val quartos: Int,
    val combustivel: BigDecimal,
    val pedagio: BigDecimal,
    val hospedagem: BigDecimal,
    val alimentacao: BigDecimal,
    val horasExtras: BigDecimal,
    val desgaste: BigDecimal,
    val extras: BigDecimal,
    val subtotal: BigDecimal,
    val contingencia: BigDecimal,
    /** Custo total para a empresa (RN-15). */
    val total: BigDecimal,
    /** Total + margem de lucro (RN-16). */
    val precoSugeridoCliente: BigDecimal,
    val lucro: BigDecimal,
    val custoPorKm: BigDecimal,
    val custoPorFuncionario: BigDecimal,
    val custoPorDia: BigDecimal,
    val veiculos: List<DetalheVeiculo>,
    /** Avisos que não impedem o cálculo (RN-13, veículo a conferir). */
    val alertas: List<String>,
)

/** Valores demonstrativos padrão (docs/01, seção 9). Hotel e alimentação não têm padrão. */
object ValoresPadrao {
    const val PESSOAS_POR_QUARTO = 2
    val CONTINGENCIA = BigDecimal("10")
    val MARGEM_LUCRO = BigDecimal("10")
    val CARGA_VOLTA: BigDecimal = BigDecimal.ZERO
    val CARGA_IDA = BigDecimal("70")
    val CARGA_IDA_VENDAS = BigDecimal("40")
}

/** Veículos e valores padrão salvos no aparelho (docs/07, seção 3). */
data class Configuracao(
    val cidadeSede: String = "",
    val precoLitroPadrao: Map<Combustivel, BigDecimal> = emptyMap(),
    val valorHoraExtraPadrao: BigDecimal = BigDecimal.ZERO,
    val pessoasPorQuartoPadrao: Int = ValoresPadrao.PESSOAS_POR_QUARTO,
    val contingenciaPadrao: BigDecimal = ValoresPadrao.CONTINGENCIA,
    val margemLucroPadrao: BigDecimal = ValoresPadrao.MARGEM_LUCRO,
    val cargaIdaPadrao: BigDecimal = ValoresPadrao.CARGA_IDA,
    val cargaIdaPadraoVendas: BigDecimal = ValoresPadrao.CARGA_IDA_VENDAS,
    val cargaVoltaPadrao: BigDecimal = ValoresPadrao.CARGA_VOLTA,
    val veiculos: List<Veiculo> = emptyList(),
) {
    fun cargaIda(tipo: TipoViagem): BigDecimal =
        if (tipo == TipoViagem.Vendas) cargaIdaPadraoVendas else cargaIdaPadrao

    companion object {
        const val VERSAO_ESQUEMA = 1

        /** Primeira execução: padrões e veículos de exemplo "a conferir" (docs/05, seção 5). */
        fun padrao() = Configuracao(
            veiculos = listOf(
                exemplo("Caminhão 3 eixos (exemplo)", CategoriaVeiculo.Caminhao3Eixos, Combustivel.Diesel, "4.5", "9500", 3),
                exemplo("Van (exemplo)", CategoriaVeiculo.Van, Combustivel.Diesel, "9", "1500", 3),
                exemplo("Picape A (exemplo)", CategoriaVeiculo.Picape, Combustivel.Gasolina, "12", "650", 2),
                exemplo("Picape B (exemplo)", CategoriaVeiculo.Picape, Combustivel.Gasolina, "11", "700", 2),
                exemplo("Veículo leve A (exemplo)", CategoriaVeiculo.Leve, Combustivel.Gasolina, "12.5", "400", 5),
                exemplo("Veículo leve B (exemplo)", CategoriaVeiculo.Leve, Combustivel.Gasolina, "13", "400", 5),
            ),
        )

        private fun exemplo(
            nome: String, categoria: CategoriaVeiculo, combustivel: Combustivel,
            kmPorLitro: String, capacidadeKg: String, lugares: Int,
        ) = Veiculo(
            nome = nome, categoria = categoria, combustivel = combustivel,
            kmPorLitroVazio = BigDecimal(kmPorLitro), capacidadeCargaKg = BigDecimal(capacidadeKg),
            lugares = lugares, aConferir = true,
        )
    }
}
