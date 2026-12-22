package br.com.oliveira.calculadoraviagem.core

import java.math.BigDecimal
import java.time.LocalDateTime
import java.time.format.DateTimeFormatter

data class LinhaResumo(val rotulo: String, val valor: BigDecimal, val destaque: Boolean = false)

/** Categorias e totais na ordem oficial, usados na tela, no texto e no PDF. */
fun linhasResultado(p: ParametrosViagem, r: ResultadoCalculo) = listOf(
    LinhaResumo("Combustível", r.combustivel),
    LinhaResumo("Pedágio", r.pedagio),
    LinhaResumo("Hospedagem", r.hospedagem),
    LinhaResumo("Alimentação", r.alimentacao),
    LinhaResumo("Horas extras", r.horasExtras),
    LinhaResumo("Desgaste", r.desgaste),
    LinhaResumo("Extras", r.extras),
    LinhaResumo("Subtotal", r.subtotal),
    LinhaResumo("Contingência (${Numeros.paraEdicao(p.contingenciaPercentual)}%)", r.contingencia),
    LinhaResumo("CUSTO TOTAL", r.total, destaque = true),
    LinhaResumo("Lucro (${Numeros.paraEdicao(p.margemLucroPercentual)}%)", r.lucro),
    LinhaResumo("PREÇO AO CLIENTE", r.precoSugeridoCliente, destaque = true),
)

/** Resumo em texto (docs/09, seção 7), igual ao do programa de Windows. */
class ResumoTexto(
    private val p: ParametrosViagem,
    private val r: ResultadoCalculo,
    data: LocalDateTime,
    origem: String,
    destino: String,
) {
    val data: String = data.format(DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm"))

    val rota: String = "Rota: " + origem.trim().ifEmpty { "Origem não informada" } + " → " +
        destino.trim().ifEmpty { "Destino não informado" } +
        " (ida e volta) · " + Numeros.texto(r.distanciaTotalKm, 1) + " km"

    val veiculos: String = "Veículo(s): " + p.veiculos.joinToString("; ") {
        "${it.nome} (${Numeros.paraEdicao(it.kmPorLitroVazio)} km/L vazio, ${it.combustivel.nome} " +
            "${Numeros.reais(p.precoLitro[it.combustivel] ?: BigDecimal.ZERO)}/L)"
    }

    val carga: String = "Carga: ida ${Numeros.paraEdicao(p.cargaIdaPercentual)}% · volta ${Numeros.paraEdicao(p.cargaVoltaPercentual)}%"

    val equipe: String = "Equipe: " + listOf(
        Numeros.plural(p.funcionarios, "funcionário", "funcionários"),
        Numeros.plural(p.dias, "dia", "dias"),
        Numeros.plural(r.noites, "noite", "noites"),
        Numeros.plural(r.quartos, "quarto", "quartos"),
    ).joinToString(" · ")

    val indicadores: String = "R$/km: ${Numeros.texto(r.custoPorKm, 2)} · " +
        "R$/funcionário: ${Numeros.texto(r.custoPorFuncionario, 2)} · R$/dia: ${Numeros.texto(r.custoPorDia, 2)}"

    /** Sem custos internos nem lucro. */
    fun cliente(): String = """
        |$TITULO
        |Data: $data
        |
        |$rota
        |
        |PREÇO AO CLIENTE .... ${alinhado(r.precoSugeridoCliente)}
    """.trimMargin()

    fun completo(): String = buildList {
        add(TITULO)
        add("Data: $data    Tipo: ${p.tipo.nome}")
        if (p.descricao.isNotBlank()) add("Descrição: ${p.descricao.trim()}")
        add("")
        add(rota)
        add(veiculos)
        add(carga)
        add(equipe)
        add("")
        linhasResultado(p, r).forEach {
            add("${it.rotulo} ${".".repeat(maxOf(1, 20 - it.rotulo.length))} ${alinhado(it.valor)}")
        }
        add("")
        add(indicadores)
        add(RODAPE)
    }.joinToString("\n")

    private fun alinhado(valor: BigDecimal) = "R$ " + Numeros.texto(valor, 2).padStart(9)

    companion object {
        const val TITULO = "ESTIMATIVA DE CUSTO DE VIAGEM — OLIVEIRA"
        const val RODAPE = "Estimativa: valores reais podem variar."
    }
}

/** Estimativa guardada para comparar (RF-37). */
data class Cenario(val parametros: ParametrosViagem, val resultado: ResultadoCalculo)

data class Diferenca(val rotulo: String, val a: BigDecimal, val b: BigDecimal, val destaque: Boolean) {
    val valor: BigDecimal get() = b - a
}

fun comparar(a: Cenario, b: Cenario): List<Diferenca> =
    linhasResultado(a.parametros, a.resultado).zip(linhasResultado(b.parametros, b.resultado)) { la, lb ->
        // "Contingência (10%)" pode ter percentuais diferentes em cada cenário
        Diferenca(la.rotulo.substringBefore(" ("), la.valor, lb.valor, la.destaque)
    }

fun maisBarato(a: Cenario, b: Cenario): String {
    val c = a.resultado.total.compareTo(b.resultado.total)
    return when {
        c == 0 -> "Os dois cenários têm o mesmo custo."
        c < 0 -> "Cenário A é mais barato: ${Numeros.reais(b.resultado.total - a.resultado.total)} a menos."
        else -> "Cenário B é mais barato: ${Numeros.reais(a.resultado.total - b.resultado.total)} a menos."
    }
}
