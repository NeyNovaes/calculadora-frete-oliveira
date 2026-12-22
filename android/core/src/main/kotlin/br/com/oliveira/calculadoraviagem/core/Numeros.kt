package br.com.oliveira.calculadoraviagem.core

import java.math.BigDecimal
import java.math.RoundingMode
import java.text.DecimalFormat
import java.text.DecimalFormatSymbols
import java.util.Locale

/**
 * Leitura e escrita de números em pt-BR. Aceita vírgula decimal ("6,29") e, por tolerância,
 * ponto decimal ("6.29"), porque alguns teclados Android só oferecem o ponto.
 * "1.234" (ponto seguido de 3 dígitos) é milhar; "0.350" é decimal.
 */
object Numeros {
    const val INVALIDO = "Número inválido."
    const val USE_INTEIRO = "Use um número inteiro."

    sealed interface Leitura {
        data object Vazio : Leitura
        data object Invalido : Leitura
        data class Valor(val valor: BigDecimal) : Leitura
    }

    // Símbolos fixos: o resultado não depende do idioma nem da versão do Android
    private val simbolos = DecimalFormatSymbols(Locale.ROOT).apply {
        decimalSeparator = ','
        groupingSeparator = '.'
        minusSign = '-'
    }

    private val comVirgula = Regex("""[+-]?(\d+|\d{1,3}(\.\d{3})+)?(,\d*)?""")
    private val pontoDecimal = Regex("""[+-]?(\d*\.(\d{0,2}|\d{4,})|0*\.\d{3})""")

    fun ler(texto: String): Leitura {
        val t = texto.replace("R$", "").replace("%", "").filterNot { it.isWhitespace() || it == '\u00A0' }
        if (t.isEmpty()) return Leitura.Vazio
        if (t.length > 20 || t.none { it in '0'..'9' }) return Leitura.Invalido
        val normal = when {
            pontoDecimal.matches(t) -> t
            comVirgula.matches(t) -> t.replace(".", "").replace(',', '.')
            else -> return Leitura.Invalido
        }
        return normal.toBigDecimalOrNull()?.let { Leitura.Valor(it) } ?: Leitura.Invalido
    }

    /** Para edição: sem milhar, só as casas necessárias (6,29 / 70 / 4,5). */
    fun paraEdicao(valor: BigDecimal): String = formatar(valor, "0.##########")

    /** Ex.: 1.234,56. */
    fun texto(valor: BigDecimal, casas: Int): String =
        formatar(valor, if (casas == 0) "#,##0" else "#,##0." + "0".repeat(casas))

    fun reais(valor: BigDecimal): String = "R$ " + texto(valor, 2)

    fun plural(n: Int, singular: String, plural: String) = "$n ${if (n == 1) singular else plural}"

    private fun formatar(valor: BigDecimal, padrao: String): String =
        DecimalFormat(padrao, simbolos).apply { roundingMode = RoundingMode.HALF_UP }.format(valor)
}
