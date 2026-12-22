package br.com.oliveira.calculadoraviagem.core

import org.json.JSONArray
import org.json.JSONException
import org.json.JSONObject
import java.math.BigDecimal
import java.math.RoundingMode
import java.net.URLEncoder

data class SugestaoEndereco(val placeId: String, val texto: String)

/** Melhor rota de carro, só a ida (o cálculo dobra, RN-01). */
data class Rota(
    val distanciaIdaKm: BigDecimal,
    val duracaoIdaSegundos: Long?,
    /** 0 = sem pedágio previsto; null = há pedágio, mas o Google não informou o valor. */
    val pedagioIda: BigDecimal?,
)

enum class TipoFalhaRota(val mensagem: String) {
    SemChave("Rota automática desativada. Configure a chave do Google ou digite a distância."),
    SemConexao("Sem conexão. Digite a distância manualmente."),
    TempoEsgotado("O Google demorou para responder. Tente de novo ou digite a distância."),
    ChaveInvalida("Chave do Google inválida ou sem permissão. Confira em Configurações."),
    CotaExcedida("Limite diário de consultas atingido. Digite a distância manualmente."),
    SemRota("Não há rota de carro entre estes locais. Digite a distância manualmente."),
    Certificado("Não foi possível conferir o certificado do Google. Confira a data e a hora do aparelho ou digite a distância."),
    Outro("O Google não respondeu como esperado. Digite a distância manualmente."),
}

class FalhaRotaException(val tipo: TipoFalhaRota, causa: Throwable? = null) : Exception(tipo.mensagem, causa)

/** Pedidos e respostas da Places API (New) e da Routes API (docs/08, ADR-0004). Sem rede. */
object GoogleRotas {
    const val URL_SUGESTOES = "https://places.googleapis.com/v1/places:autocomplete"
    const val URL_ROTAS = "https://routes.googleapis.com/directions/v2:computeRoutes"
    const val CAMPOS_SUGESTOES = "suggestions.placePrediction.placeId,suggestions.placePrediction.text.text"
    const val CAMPOS_ROTA = "routes.distanceMeters,routes.duration,routes.travelAdvisory.tollInfo"

    fun corpoSugestoes(texto: String, tokenSessao: String?): String = JSONObject()
        .put("input", texto)
        .put("includedRegionCodes", JSONArray(listOf("br")))
        .put("languageCode", "pt-BR")
        .put("sessionToken", tokenSessao)
        .toString()

    fun corpoRota(origemPlaceId: String, destinoPlaceId: String): String =
        corpoRota(JSONObject().put("placeId", origemPlaceId), JSONObject().put("placeId", destinoPlaceId))

    fun corpoRotaPorEndereco(origem: String, destino: String): String =
        corpoRota(JSONObject().put("address", origem), JSONObject().put("address", destino))

    private fun corpoRota(origem: JSONObject, destino: JSONObject) = JSONObject()
        .put("origin", origem)
        .put("destination", destino)
        .put("travelMode", "DRIVE")
        .put("routingPreference", "TRAFFIC_UNAWARE")
        .put("extraComputations", JSONArray(listOf("TOLLS")))
        .put("languageCode", "pt-BR")
        .put("units", "METRIC")
        .toString()

    fun lerSugestoes(resposta: String): List<SugestaoEndereco> = lerJson(resposta) { json ->
        json.optJSONArray("suggestions").objetos().mapNotNull {
            val previsao = it.optJSONObject("placePrediction") ?: return@mapNotNull null
            val id = previsao.optString("placeId")
            val texto = previsao.optJSONObject("text")?.optString("text").orEmpty()
            if (id.isEmpty() || texto.isEmpty()) null else SugestaoEndereco(id, texto)
        }
    }

    fun lerRota(resposta: String): Rota = lerJson(resposta) { json ->
        val r = json.optJSONArray("routes").objetos().firstOrNull() ?: throw FalhaRotaException(TipoFalhaRota.SemRota)
        val metros = r.decimal("distanceMeters")
        if (metros.signum() <= 0) throw FalhaRotaException(TipoFalhaRota.SemRota)

        // Sem tollInfo: não há pedágio previsto. tollInfo sem preço em reais: valor desconhecido.
        val pedagio = r.optJSONObject("travelAdvisory")?.optJSONObject("tollInfo")
        val precos = pedagio?.optJSONArray("estimatedPrice").objetos()
            .filter { it.optString("currencyCode").equals("BRL", ignoreCase = true) }
        Rota(
            distanciaIdaKm = metros.movePointLeft(3).setScale(1, RoundingMode.HALF_UP),
            duracaoIdaSegundos = r.optString("duration").removeSuffix("s").toBigDecimalOrNull()?.toLong(), // "20400s"
            pedagioIda = when {
                pedagio == null -> BigDecimal.ZERO
                precos.isEmpty() -> null
                else -> precos.fold(BigDecimal.ZERO) { soma, p -> soma + p.decimal("units") + p.decimal("nanos").movePointLeft(9) }
            },
        )
    }

    /** Traduz a resposta de erro do Google (docs/08, seção 5). */
    fun classificarErro(status: Int, corpo: String): TipoFalhaRota = when {
        status == 429 -> TipoFalhaRota.CotaExcedida
        status == 401 || status == 403 -> TipoFalhaRota.ChaveInvalida
        status == 400 && (corpo.contains("API_KEY", true) || corpo.contains("API key", true)) -> TipoFalhaRota.ChaveInvalida
        status == 404 || (status == 400 && corpo.contains("route", true)) -> TipoFalhaRota.SemRota
        else -> TipoFalhaRota.Outro
    }

    /** Link gratuito, sem chave, que abre a rota no Google Maps. */
    fun urlMaps(origem: Endereco, destino: Endereco): String = buildString {
        append("https://www.google.com/maps/dir/?api=1&travelmode=driving")
        append("&origin=").append(codificar(origem.texto.trim()))
        append("&destination=").append(codificar(destino.texto.trim()))
        origem.placeId?.let { append("&origin_place_id=").append(codificar(it)) }
        destino.placeId?.let { append("&destination_place_id=").append(codificar(it)) }
    }

    fun urlWhatsApp(texto: String) = "https://wa.me/?text=" + codificar(texto)

    /** Ex.: "Google: 300,0 km na ida · 4 h 10 min · pedágio R$ 25,40 (carro)". */
    fun descrever(rota: Rota): String = listOfNotNull(
        "Google: ${Numeros.texto(rota.distanciaIdaKm, 1)} km na ida",
        rota.duracaoIdaSegundos?.let(::duracao),
        when {
            rota.pedagioIda == null -> "há pedágio, mas o Google não informou o valor: digite"
            rota.pedagioIda.signum() == 0 -> "sem pedágio previsto"
            else -> "pedágio ${Numeros.reais(rota.pedagioIda)} (carro)"
        },
    ).joinToString(" · ")

    fun duracao(segundos: Long): String {
        val total = (segundos + 30) / 60
        val horas = total / 60
        val minutos = total % 60
        return when {
            horas == 0L -> "$minutos min"
            minutos == 0L -> "$horas h"
            else -> "$horas h $minutos min"
        }
    }

    private fun codificar(texto: String) = URLEncoder.encode(texto, "UTF-8").replace("+", "%20")

    private fun <T> lerJson(texto: String, ler: (JSONObject) -> T): T = try {
        ler(JSONObject(texto.ifBlank { "{}" }))
    } catch (e: JSONException) {
        throw FalhaRotaException(TipoFalhaRota.Outro, e)
    }

    private fun JSONArray?.objetos(): List<JSONObject> =
        if (this == null) emptyList() else (0 until length()).mapNotNull { optJSONObject(it) }

    private fun JSONObject.decimal(chave: String): BigDecimal =
        opt(chave)?.toString()?.toBigDecimalOrNull() ?: BigDecimal.ZERO
}
