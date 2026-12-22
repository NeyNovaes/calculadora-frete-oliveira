package br.com.oliveira.calculadoraviagem.core

import org.junit.Assert.assertEquals
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test

/** Regras isoladas e validações (docs/05; docs/10, seção 2). */
class RegrasTest {
    @Test
    fun `km extras somam uma vez e rodam com a carga da ida`() {
        val r = CalculadoraCustos.calcular(Exemplos.dois.copy(kmExtras = "15".d))
        igual("255", r.distanciaTotalKm)
        // 135 ÷ 3,16 + 120 ÷ 4 = 72,72151898…
        assertTrue(r.litros.toPlainString().startsWith("72.72151898"))
    }

    @Test
    fun `noites informadas substituem o padrao`() {
        val r = CalculadoraCustos.calcular(Exemplos.tres.copy(noitesInformadas = 3))
        assertEquals(3, r.noites)
        igual("900", r.hospedagem)
    }

    @Test
    fun `quartos conforme tipo e pessoas por quarto`() {
        fun quartos(compartilhado: Boolean, porQuarto: Int, pessoas: Int) = CalculadoraCustos.quartos(
            Exemplos.um.copy(quartoCompartilhado = compartilhado, pessoasPorQuarto = porQuarto, funcionarios = pessoas))
        assertEquals(2, quartos(true, 2, 3))
        assertEquals(2, quartos(true, 2, 4))
        assertEquals(2, quartos(true, 3, 4))
        assertEquals(3, quartos(true, 1, 3))
        assertEquals(3, quartos(false, 2, 3))
    }

    @Test
    fun `pedagio soma os multiplicadores de todos os veiculos`() {
        val (a, b) = Exemplos.tres.veiculos
        val r = CalculadoraCustos.calcular(Exemplos.tres.copy(veiculos = listOf(a, b.copy(multiplicadorPedagio = "2".d))))
        igual("108", r.pedagio)
    }

    @Test
    fun `arredonda meio centavo para cima`() {
        igual("0.01", "0.005".d.moeda())
        igual("131.85", "131.845".d.moeda())
        igual("2.67", "2.665".d.moeda())
    }

    @Test
    fun `volta carregada reduz o consumo`() {
        igual("3.4", CalculadoraCustos.calcular(Exemplos.dois.copy(cargaVoltaPercentual = "50".d)).veiculos[0].kmPorLitroVolta)
    }

    @Test
    fun `alertas de lotacao e veiculo a conferir`() {
        val p = Exemplos.um.copy(funcionarios = 4, veiculos = Exemplos.um.veiculos.map { it.copy(aConferir = true) })
        assertEquals(
            listOf(
                "Há mais funcionários (4) do que lugares nos veículos (2).",
                "Os dados do veículo Picape de exemplo são estimativas. Confira em Veículos.",
            ),
            CalculadoraCustos.calcular(p).alertas,
        )
    }

    @Test
    fun `cada campo fora do limite gera erro so nele`() {
        val e = Exemplos.um
        fun veiculo(alterar: (Veiculo) -> Veiculo) = e.copy(veiculos = e.veiculos.map(alterar))
        listOf(
            e.copy(distanciaIdaKm = "0".d) to Campo.DistanciaIda,
            e.copy(distanciaIdaKm = "10001".d) to Campo.DistanciaIda,
            e.copy(kmExtras = "-1".d) to Campo.KmExtras,
            e.copy(cargaIdaPercentual = "101".d) to Campo.CargaIda,
            e.copy(cargaVoltaPercentual = "-1".d) to Campo.CargaVolta,
            e.copy(veiculos = emptyList()) to Campo.Veiculos,
            e.copy(precoLitro = emptyMap()) to Campo.PrecoGasolina,
            e.copy(funcionarios = 0) to Campo.Funcionarios,
            e.copy(funcionarios = 21) to Campo.Funcionarios,
            e.copy(dias = 0) to Campo.Dias,
            e.copy(dias = 61) to Campo.Dias,
            e.copy(noitesInformadas = 3) to Campo.Noites,
            e.copy(pessoasPorQuarto = 5) to Campo.PessoasPorQuarto,
            e.copy(diariaHotel = null) to Campo.DiariaHotel,
            e.copy(diariaHotel = "-1".d) to Campo.DiariaHotel,
            e.copy(alimentacaoPessoaDia = null) to Campo.Alimentacao,
            e.copy(alimentacaoPessoaDia = "-1".d) to Campo.Alimentacao,
            e.copy(horasExtrasPorFuncionario = "201".d) to Campo.HorasExtras,
            e.copy(valorHoraExtra = "-1".d) to Campo.ValorHoraExtra,
            e.copy(pedagioIdaCarro = "-1".d) to Campo.Pedagio,
            e.copy(estacionamento = "-1".d) to Campo.Estacionamento,
            e.copy(outrosCustos = "-1".d) to Campo.Outros,
            e.copy(contingenciaPercentual = "51".d) to Campo.Contingencia,
            e.copy(margemLucroPercentual = "201".d) to Campo.MargemLucro,
            veiculo { it.copy(kmPorLitroVazio = "0".d) } to Campo.Veiculos,
            veiculo { it.copy(capacidadeCargaKg = "0".d) } to Campo.Veiculos,
            veiculo { it.copy(perdaRendimentoCargaMaxima = "61".d) } to Campo.Veiculos,
            veiculo { it.copy(desgastePorKm = "-0.01".d) } to Campo.Veiculos,
            veiculo { it.copy(multiplicadorPedagio = "0".d) } to Campo.Veiculos,
            veiculo { it.copy(lugares = 0) } to Campo.Veiculos,
        ).forEach { (p, campo) ->
            assertEquals(listOf(campo), Validador.validar(p).map { it.campo })
            assertThrows(ParametrosInvalidosException::class.java) { CalculadoraCustos.calcular(p) }
        }
    }

    @Test
    fun `alimentacao zero e aceita e bate-volta nao exige hotel`() {
        assertTrue(Validador.validar(Exemplos.um.copy(alimentacaoPessoaDia = "0".d)).isEmpty())
        assertTrue(Validador.validar(Exemplos.dois).isEmpty())
    }
}
