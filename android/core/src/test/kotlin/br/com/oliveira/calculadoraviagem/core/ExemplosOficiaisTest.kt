package br.com.oliveira.calculadoraviagem.core

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import java.math.BigDecimal
import java.math.RoundingMode
import java.time.LocalDateTime

internal val String.d get() = BigDecimal(this)

internal fun igual(esperado: String, obtido: BigDecimal) =
    assertTrue("esperado $esperado, obtido $obtido", esperado.d.compareTo(obtido) == 0)

/** Exemplos 1 a 4 de docs/05, seção 3. Se divergirem do documento, vale o documento. */
internal object Exemplos {
    fun veiculo(
        nome: String, categoria: CategoriaVeiculo, combustivel: Combustivel, kmPorLitro: String,
        perda: String, desgaste: String, multiplicador: String, lugares: Int, capacidade: String = "1000",
    ) = Veiculo(
        nome = nome, categoria = categoria, combustivel = combustivel, kmPorLitroVazio = kmPorLitro.d,
        capacidadeCargaKg = capacidade.d, perdaRendimentoCargaMaxima = perda.d, desgastePorKm = desgaste.d,
        multiplicadorPedagio = multiplicador.d, lugares = lugares,
    )

    val um = ParametrosViagem(
        tipo = TipoViagem.Vendas, distanciaIdaKm = "300".d, cargaIdaPercentual = "0".d,
        veiculos = listOf(veiculo("Picape de exemplo", CategoriaVeiculo.Picape, Combustivel.Gasolina, "11", "15", "0.35", "1", 2, "650")),
        precoLitro = mapOf(Combustivel.Gasolina to "6.29".d),
        funcionarios = 2, dias = 2, diariaHotel = "180".d, alimentacaoPessoaDia = "80".d,
        pedagioIdaCarro = "25.40".d, estacionamento = "20".d,
    )

    val dois = ParametrosViagem(
        distanciaIdaKm = "120".d,
        veiculos = listOf(veiculo("Caminhão 3/4", CategoriaVeiculo.Caminhao2Eixos, Combustivel.Diesel, "4", "30", "0.90", "2", 3)),
        precoLitro = mapOf(Combustivel.Diesel to "6.05".d),
        alimentacaoPessoaDia = "60".d, contingenciaPercentual = "5".d,
    )

    val tres = ParametrosViagem(
        tipo = TipoViagem.Manutencao, distanciaIdaKm = "450".d, kmExtras = "30".d,
        veiculos = listOf(
            veiculo("Picape de exemplo", CategoriaVeiculo.Picape, Combustivel.Gasolina, "10", "15", "0.30", "1", 2),
            veiculo("Veículo leve de exemplo", CategoriaVeiculo.Leve, Combustivel.Etanol, "8", "10", "0.25", "1", 5),
        ),
        precoLitro = mapOf(Combustivel.Gasolina to "6.29".d, Combustivel.Etanol to "4.19".d),
        funcionarios = 3, dias = 3, diariaHotel = "150".d, alimentacaoPessoaDia = "70".d,
        horasExtrasPorFuncionario = "2".d, valorHoraExtra = "45".d, pedagioIdaCarro = "18".d, outrosCustos = "45".d,
    )

    val quatro = ParametrosViagem(
        distanciaIdaKm = "200".d,
        veiculos = listOf(veiculo("Caminhão de exemplo", CategoriaVeiculo.Caminhao3Eixos, Combustivel.Diesel, "4.5", "30", "1.15", "3", 3, "9500")),
        precoLitro = mapOf(Combustivel.Diesel to "6.05".d),
        funcionarios = 2, alimentacaoPessoaDia = "50".d, horasExtrasPorFuncionario = "3".d, valorHoraExtra = "30".d,
        pedagioIdaCarro = "12.30".d,
    )
}

class ExemplosOficiaisTest {
    private fun umaCasa(v: BigDecimal) = v.setScale(1, RoundingMode.HALF_UP)

    @Test
    fun `exemplo 1 - vendas sem carga`() {
        val r = CalculadoraCustos.calcular(Exemplos.um)
        igual("600", r.distanciaTotalKm)
        igual("54.5", umaCasa(r.litros))
        assertEquals(1, r.noites)
        assertEquals(1, r.quartos)
        igual("343.09", r.combustivel)
        igual("50.80", r.pedagio)
        igual("180", r.hospedagem)
        igual("320", r.alimentacao)
        igual("0", r.horasExtras)
        igual("210", r.desgaste)
        igual("20", r.extras)
        igual("1123.89", r.subtotal)
        igual("112.39", r.contingencia)
        igual("1236.28", r.total)
        igual("1359.91", r.precoSugeridoCliente)
        igual("123.63", r.lucro)
        igual("2.06", r.custoPorKm)
        igual("618.14", r.custoPorFuncionario)
        igual("618.14", r.custoPorDia)
        assertTrue(r.alertas.isEmpty())
    }

    @Test
    fun `exemplo 2 - bate-volta de caminhao`() {
        val r = CalculadoraCustos.calcular(Exemplos.dois)
        igual("240", r.distanciaTotalKm)
        igual("3.16", r.veiculos[0].kmPorLitroIda)
        igual("4", r.veiculos[0].kmPorLitroVolta)
        igual("68.0", umaCasa(r.litros))
        assertEquals(0, r.noites)
        igual("411.25", r.combustivel)
        igual("0", r.hospedagem)
        igual("60", r.alimentacao)
        igual("216", r.desgaste)
        igual("687.25", r.subtotal)
        igual("34.36", r.contingencia)
        igual("721.61", r.total)
        igual("793.77", r.precoSugeridoCliente)
        igual("72.16", r.lucro)
        igual("3.01", r.custoPorKm)
    }

    @Test
    fun `exemplo 3 - dois veiculos e dois combustiveis`() {
        val r = CalculadoraCustos.calcular(Exemplos.tres)
        igual("930", r.distanciaTotalKm)
        igual("8.95", r.veiculos[0].kmPorLitroIda)
        igual("7.44", r.veiculos[1].kmPorLitroIda)
        igual("219.4", umaCasa(r.litros))
        assertEquals(2, r.noites)
        assertEquals(2, r.quartos)
        igual("1126.40", r.combustivel)
        igual("72", r.pedagio)
        igual("600", r.hospedagem)
        igual("630", r.alimentacao)
        igual("270", r.horasExtras)
        igual("511.50", r.desgaste)
        igual("45", r.extras)
        igual("3254.90", r.subtotal)
        igual("325.49", r.contingencia)
        igual("3580.39", r.total)
        igual("3938.43", r.precoSugeridoCliente)
        igual("358.04", r.lucro)
        igual("3.85", r.custoPorKm)
        igual("1193.46", r.custoPorFuncionario)
        igual("1193.46", r.custoPorDia)
        assertTrue(r.alertas.isEmpty())
    }

    @Test
    fun `exemplo 4 - caminhao de 3 eixos paga pedagio triplo`() {
        val r = CalculadoraCustos.calcular(Exemplos.quatro)
        igual("400", r.distanciaTotalKm)
        igual("3.555", r.veiculos[0].kmPorLitroIda)
        igual("100.7", umaCasa(r.litros))
        igual("6650", r.cargaIdaKg)
        igual("609.25", r.combustivel)
        igual("73.80", r.pedagio)
        igual("100", r.alimentacao)
        igual("180", r.horasExtras)
        igual("460", r.desgaste)
        igual("1423.05", r.subtotal)
        igual("142.31", r.contingencia)
        igual("1565.36", r.total)
        igual("1721.90", r.precoSugeridoCliente)
        igual("156.54", r.lucro)
        igual("3.91", r.custoPorKm)
        igual("782.68", r.custoPorFuncionario)
    }

    @Test
    fun `resumo completo e versao do cliente`() {
        val p = Exemplos.um.copy(descricao = "Visita a clientes da região")
        val resumo = ResumoTexto(p, CalculadoraCustos.calcular(p), LocalDateTime.of(2026, 12, 4, 14, 32), "Sede", "Destino")
        val completo = resumo.completo()
        assertTrue("Data: 04/12/2026 14:32    Tipo: Vendas" in completo)
        assertTrue("Rota: Sede → Destino (ida e volta) · 600,0 km" in completo)
        assertTrue("Equipe: 2 funcionários · 2 dias · 1 noite · 1 quarto" in completo)
        assertTrue("Combustível ......... R$    343,09" in completo)
        assertTrue("CUSTO TOTAL ......... R$  1.236,28" in completo)
        assertTrue("PREÇO AO CLIENTE .... R$  1.359,91" in completo)

        val cliente = resumo.cliente()
        assertTrue("PREÇO AO CLIENTE .... R$  1.359,91" in cliente)
        listOf("Lucro", "Combustível", "CUSTO TOTAL", "1.236,28").forEach { assertFalse(it, it in cliente) }
    }
}
