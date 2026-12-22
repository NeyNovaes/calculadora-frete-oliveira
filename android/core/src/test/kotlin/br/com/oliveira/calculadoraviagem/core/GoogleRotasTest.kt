package br.com.oliveira.calculadoraviagem.core

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test

class GoogleRotasTest {
    @Test
    fun `le distancia duracao e pedagio`() {
        val r = GoogleRotas.lerRota(
            """{"routes":[{"distanceMeters":300049,"duration":"15000s","travelAdvisory":{"tollInfo":
              {"estimatedPrice":[{"currencyCode":"BRL","units":"25","nanos":400000000}]}}}]}""",
        )
        igual("300.0", r.distanciaIdaKm)
        igual("25.4", r.pedagioIda!!)
        assertEquals("Google: 300,0 km na ida · 4 h 10 min · pedágio R$ 25,40 (carro)", GoogleRotas.descrever(r))
    }

    @Test
    fun `sem tollInfo nao ha pedagio e tollInfo sem preco e desconhecido`() {
        igual("0", GoogleRotas.lerRota("""{"routes":[{"distanceMeters":1000}]}""").pedagioIda!!)
        assertNull(GoogleRotas.lerRota("""{"routes":[{"distanceMeters":1000,"travelAdvisory":{"tollInfo":{}}}]}""").pedagioIda)
    }

    @Test
    fun `sem rota e resposta invalida viram falha com mensagem`() {
        fun falha(json: String) = assertThrows(FalhaRotaException::class.java) { GoogleRotas.lerRota(json) }.tipo
        assertEquals(TipoFalhaRota.SemRota, falha("{}"))
        assertEquals(TipoFalhaRota.SemRota, falha(""))
        assertEquals(TipoFalhaRota.Outro, falha("<html>"))
    }

    @Test
    fun `le sugestoes e ignora itens incompletos`() {
        val lista = GoogleRotas.lerSugestoes(
            """{"suggestions":[{"placePrediction":{"placeId":"a","text":{"text":"Campinas, SP"}}},{"queryPrediction":{}}]}""",
        )
        assertEquals(listOf(SugestaoEndereco("a", "Campinas, SP")), lista)
    }

    @Test
    fun `classifica os erros do Google`() {
        assertEquals(TipoFalhaRota.CotaExcedida, GoogleRotas.classificarErro(429, ""))
        assertEquals(TipoFalhaRota.ChaveInvalida, GoogleRotas.classificarErro(403, ""))
        assertEquals(TipoFalhaRota.ChaveInvalida, GoogleRotas.classificarErro(400, "API key not valid"))
        assertEquals(TipoFalhaRota.SemRota, GoogleRotas.classificarErro(400, "no route"))
        assertEquals(TipoFalhaRota.Outro, GoogleRotas.classificarErro(500, ""))
    }

    @Test
    fun `links do Maps e do WhatsApp sao codificados`() {
        val url = GoogleRotas.urlMaps(Endereco("São Paulo, SP", "id1"), Endereco("Jundiaí"))
        assertTrue("&origin=S%C3%A3o%20Paulo%2C%20SP&destination=Jundia%C3%AD&origin_place_id=id1" in url)
        assertEquals("https://wa.me/?text=R%24%201%0A2", GoogleRotas.urlWhatsApp("R$ 1\n2"))
    }
}
