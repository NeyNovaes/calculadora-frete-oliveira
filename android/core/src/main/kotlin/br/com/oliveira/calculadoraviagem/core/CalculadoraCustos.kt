package br.com.oliveira.calculadoraviagem.core

import java.math.BigDecimal
import java.math.MathContext
import java.math.RoundingMode

class ParametrosInvalidosException(val erros: List<ErroValidacao>) :
    IllegalArgumentException("Parâmetros inválidos: " + erros.joinToString("; ") { "${it.campo}: ${it.mensagem}" })

/** Arredonda a 2 casas, meio para cima (RN-10, ADR-0005). Único ponto de arredondamento monetário. */
fun BigDecimal.moeda(): BigDecimal = setScale(2, RoundingMode.HALF_UP)

/**
 * Motor de cálculo: fórmulas de docs/05-regras-de-calculo.md. Nenhuma etapa intermediária
 * é arredondada; cada categoria é arredondada uma vez (RN-10).
 *
 * Atenção: não use o operador `/` do Kotlin com BigDecimal; ele arredonda na escala do
 * dividendo (300 / 11 = 27). Use [dividir].
 */
object CalculadoraCustos {
    private val DOIS = BigDecimal(2)

    fun calcular(p: ParametrosViagem): ResultadoCalculo {
        val erros = Validador.validar(p)
        if (erros.isNotEmpty()) throw ParametrosInvalidosException(erros)

        // RN-01: sempre ida e volta; km extras rodam com a carga da ida
        val kmIda = p.distanciaIdaKm + p.kmExtras
        val kmVolta = p.distanciaIdaKm
        val distancia = kmIda + kmVolta

        // RN-19, RN-02
        val detalhes = p.veiculos.map { v ->
            val consumoIda = consumoComCarga(v, p.cargaIdaPercentual)
            val consumoVolta = consumoComCarga(v, p.cargaVoltaPercentual)
            val litros = kmIda.dividir(consumoIda) + kmVolta.dividir(consumoVolta)
            DetalheVeiculo(
                nome = v.nome,
                kmPorLitroIda = consumoIda,
                kmPorLitroVolta = consumoVolta,
                litros = litros,
                cargaIdaKg = v.capacidadeCargaKg * p.cargaIdaPercentual.porCento(),
                custoCombustivel = litros * p.precoLitro.getValue(v.combustivel),
            )
        }

        val noites = noites(p)
        val quartos = quartos(p)
        val pessoas = p.funcionarios.toBigDecimal()
        val dias = p.dias.toBigDecimal()

        // Categorias, cada uma arredondada uma vez (RN-10)
        val combustivel = detalhes.somar { it.custoCombustivel }.moeda()
        val pedagio = (p.pedagioIdaCarro * DOIS * p.veiculos.somar { it.multiplicadorPedagio }).moeda()       // RN-07
        val hospedagem = ((noites * quartos).toBigDecimal() * (p.diariaHotel ?: BigDecimal.ZERO)).moeda()     // RN-05
        val alimentacao = (pessoas * dias * p.alimentacaoPessoaDia!!).moeda()                                 // RN-06
        val horasExtras = (pessoas * p.horasExtrasPorFuncionario * p.valorHoraExtra).moeda()                  // RN-12
        val desgaste = p.veiculos.somar { distancia * it.desgastePorKm }.moeda()                              // RN-08
        val extras = (p.estacionamento + p.outrosCustos).moeda()

        val subtotal = combustivel + pedagio + hospedagem + alimentacao + horasExtras + desgaste + extras
        val contingencia = (subtotal * p.contingenciaPercentual.porCento()).moeda()                           // RN-11
        val total = subtotal + contingencia                                                                   // RN-15
        val preco = (total * (BigDecimal.ONE + p.margemLucroPercentual.porCento())).moeda()                   // RN-16

        return ResultadoCalculo(
            distanciaTotalKm = distancia,
            litros = detalhes.somar { it.litros },
            cargaIdaKg = detalhes.somar { it.cargaIdaKg },
            noites = noites,
            quartos = quartos,
            combustivel = combustivel,
            pedagio = pedagio,
            hospedagem = hospedagem,
            alimentacao = alimentacao,
            horasExtras = horasExtras,
            desgaste = desgaste,
            extras = extras,
            subtotal = subtotal,
            contingencia = contingencia,
            total = total,
            precoSugeridoCliente = preco,
            lucro = preco - total,
            custoPorKm = total.dividir(distancia).moeda(),
            custoPorFuncionario = total.dividir(pessoas).moeda(),
            custoPorDia = total.dividir(dias).moeda(),
            veiculos = detalhes,
            alertas = alertas(p),
        )
    }

    /** RN-19: km/L com a carga informada (% da capacidade do fabricante). */
    fun consumoComCarga(v: Veiculo, cargaPercentual: BigDecimal): BigDecimal =
        v.kmPorLitroVazio * (BigDecimal.ONE - v.perdaRendimentoCargaMaxima.porCento() * cargaPercentual.porCento())

    /** RN-03: noites informadas ou, por padrão, dias − 1. */
    fun noites(p: ParametrosViagem): Int = p.noitesInformadas ?: maxOf(0, p.dias - 1)

    /** RN-04: um quarto por pessoa (individual) ou ⌈pessoas ÷ pessoas por quarto⌉. */
    fun quartos(p: ParametrosViagem): Int =
        if (!p.quartoCompartilhado || p.pessoasPorQuarto < 1) p.funcionarios
        else (p.funcionarios + p.pessoasPorQuarto - 1) / p.pessoasPorQuarto

    private fun alertas(p: ParametrosViagem) = buildList {
        val lugares = p.veiculos.sumOf { it.lugares }
        if (p.funcionarios > lugares) { // RN-13
            add("Há mais funcionários (${p.funcionarios}) do que lugares nos veículos ($lugares).")
        }
        p.veiculos.filter { it.aConferir }.forEach {
            add("Os dados do veículo ${it.nome} são estimativas. Confira em Veículos.")
        }
    }

    private fun BigDecimal.dividir(divisor: BigDecimal): BigDecimal = divide(divisor, MathContext.DECIMAL128)

    private fun BigDecimal.porCento(): BigDecimal = movePointLeft(2)

    private inline fun <T> List<T>.somar(valor: (T) -> BigDecimal): BigDecimal =
        fold(BigDecimal.ZERO) { soma, item -> soma + valor(item) }
}
