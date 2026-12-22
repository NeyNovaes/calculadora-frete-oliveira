package br.com.oliveira.calculadoraviagem.core

import org.json.JSONArray
import org.json.JSONException
import org.json.JSONObject
import java.math.BigDecimal

/**
 * config.json no mesmo formato do programa de Windows (chaves com inicial maiúscula),
 * para levar veículos e padrões de um aparelho para o outro (RF-41).
 */
object ConfiguracaoJson {
    fun escrever(c: Configuracao): String = JSONObject()
        .put("VersaoEsquema", Configuracao.VERSAO_ESQUEMA)
        .put("CidadeSede", c.cidadeSede)
        .put("PrecoLitroPadrao", JSONObject().apply { c.precoLitroPadrao.forEach { (k, v) -> put(k.name, v) } })
        .put("ValorHoraExtraPadrao", c.valorHoraExtraPadrao)
        .put("PessoasPorQuartoPadrao", c.pessoasPorQuartoPadrao)
        .put("ContingenciaPadrao", c.contingenciaPadrao)
        .put("MargemLucroPadrao", c.margemLucroPadrao)
        .put("CargaIdaPadrao", c.cargaIdaPadrao)
        .put("CargaIdaPadraoVendas", c.cargaIdaPadraoVendas)
        .put("CargaVoltaPadrao", c.cargaVoltaPadrao)
        .put("Veiculos", JSONArray().apply { c.veiculos.forEach { put(veiculo(it)) } })
        .toString(2)

    /** @throws IllegalArgumentException se o texto não for uma configuração válida. */
    fun ler(texto: String): Configuracao {
        try {
            val j = JSONObject(texto.removePrefix("\uFEFF"))
            require(j.achar("Veiculos") != null || j.achar("VersaoEsquema") != null) { "não é um arquivo de configuração" }
            val versao = j.decimal("VersaoEsquema")?.toInt() ?: Configuracao.VERSAO_ESQUEMA
            require(versao <= Configuracao.VERSAO_ESQUEMA) { "arquivo de uma versão mais nova do programa" }
            val padrao = Configuracao()
            val precos = j.achar("PrecoLitroPadrao") as? JSONObject ?: JSONObject()
            val veiculos = j.achar("Veiculos") as? JSONArray ?: JSONArray()
            return Configuracao(
                cidadeSede = j.texto("CidadeSede"),
                precoLitroPadrao = buildMap {
                    Combustivel.entries.forEach { c -> precos.decimal(c.name)?.let { put(c, it) } }
                },
                valorHoraExtraPadrao = j.decimal("ValorHoraExtraPadrao") ?: padrao.valorHoraExtraPadrao,
                pessoasPorQuartoPadrao = j.decimal("PessoasPorQuartoPadrao")?.toInt() ?: padrao.pessoasPorQuartoPadrao,
                contingenciaPadrao = j.decimal("ContingenciaPadrao") ?: padrao.contingenciaPadrao,
                margemLucroPadrao = j.decimal("MargemLucroPadrao") ?: padrao.margemLucroPadrao,
                cargaIdaPadrao = j.decimal("CargaIdaPadrao") ?: padrao.cargaIdaPadrao,
                cargaIdaPadraoVendas = j.decimal("CargaIdaPadraoVendas") ?: padrao.cargaIdaPadraoVendas,
                cargaVoltaPadrao = j.decimal("CargaVoltaPadrao") ?: padrao.cargaVoltaPadrao,
                // Ids repetidos quebrariam a seleção de veículos
                veiculos = (0 until veiculos.length()).mapNotNull { veiculos.optJSONObject(it) }.map(::veiculo).distinctBy { it.id },
            )
        } catch (e: JSONException) {
            throw IllegalArgumentException("o conteúdo não é um JSON válido", e)
        }
    }

    private fun veiculo(v: Veiculo) = JSONObject()
        .put("Id", v.id)
        .put("Nome", v.nome)
        .put("Placa", v.placa)
        .put("Categoria", v.categoria.name)
        .put("Combustivel", v.combustivel.name)
        .put("KmPorLitroVazio", v.kmPorLitroVazio)
        .put("CapacidadeCargaKg", v.capacidadeCargaKg)
        .put("PerdaRendimentoCargaMaxima", v.perdaRendimentoCargaMaxima)
        .put("DesgastePorKm", v.desgastePorKm)
        .put("MultiplicadorPedagio", v.multiplicadorPedagio)
        .put("Lugares", v.lugares)
        .put("AConferir", v.aConferir)
        .put("Ativo", v.ativo)

    private fun veiculo(j: JSONObject): Veiculo {
        val categoria = CategoriaVeiculo.valueOf(j.texto("Categoria").ifEmpty { CategoriaVeiculo.Leve.name })
        val base = Veiculo(
            nome = j.texto("Nome"),
            placa = j.texto("Placa"),
            categoria = categoria,
            combustivel = Combustivel.valueOf(j.texto("Combustivel").ifEmpty { Combustivel.Gasolina.name }),
            kmPorLitroVazio = j.decimal("KmPorLitroVazio") ?: BigDecimal.ZERO,
            capacidadeCargaKg = j.decimal("CapacidadeCargaKg") ?: BigDecimal.ZERO,
        )
        return base.copy(
            id = j.texto("Id").ifEmpty { base.id },
            perdaRendimentoCargaMaxima = j.decimal("PerdaRendimentoCargaMaxima") ?: base.perdaRendimentoCargaMaxima,
            desgastePorKm = j.decimal("DesgastePorKm") ?: base.desgastePorKm,
            multiplicadorPedagio = j.decimal("MultiplicadorPedagio") ?: base.multiplicadorPedagio,
            lugares = j.decimal("Lugares")?.toInt() ?: base.lugares,
            aConferir = j.achar("AConferir") as? Boolean ?: false,
            ativo = j.achar("Ativo") as? Boolean ?: true,
        )
    }

    /** Aceita "Veiculos" (como o Windows grava) e "veiculos" (como está em docs/07). */
    private fun JSONObject.achar(chave: String): Any? =
        (opt(chave) ?: opt(chave.replaceFirstChar { it.lowercase() })).takeIf { it != JSONObject.NULL }

    private fun JSONObject.texto(chave: String): String = achar(chave)?.toString().orEmpty()

    private fun JSONObject.decimal(chave: String): BigDecimal? = achar(chave)?.let {
        it.toString().toBigDecimalOrNull() ?: throw IllegalArgumentException("valor inválido em $chave")
    }
}

/** Rascunho da tela, para não perder o que foi digitado se o Android encerrar o app em segundo plano. */
object FormularioJson {
    fun escrever(f: Formulario): String = JSONObject()
        .put("tipo", f.tipo.name)
        .put("descricao", f.descricao)
        .put("origem", endereco(f.origem))
        .put("destino", endereco(f.destino))
        .put("valores", JSONObject().apply { f.valores.forEach { (k, v) -> put(k.name, v) } })
        .put("compartilhado", f.quartoCompartilhado)
        .put("veiculos", JSONArray(f.veiculos.toList()))
        .put("cargaIdaEditada", f.cargaIdaEditada)
        .toString()

    /** null se o rascunho não puder ser lido (ex.: versão antiga do app). */
    fun ler(texto: String): Formulario? = try {
        val j = JSONObject(texto)
        val valores = j.getJSONObject("valores")
        val veiculos = j.getJSONArray("veiculos")
        Formulario(
            tipo = TipoViagem.valueOf(j.getString("tipo")),
            descricao = j.getString("descricao"),
            origem = endereco(j.getJSONObject("origem")),
            destino = endereco(j.getJSONObject("destino")),
            valores = Campo.entries.filter { valores.has(it.name) }.associateWith { valores.getString(it.name) },
            quartoCompartilhado = j.getBoolean("compartilhado"),
            veiculos = (0 until veiculos.length()).map { veiculos.getString(it) }.toSet(),
            cargaIdaEditada = j.getBoolean("cargaIdaEditada"),
        )
    } catch (_: JSONException) {
        null
    } catch (_: IllegalArgumentException) {
        null
    }

    private fun endereco(e: Endereco) = JSONObject().put("texto", e.texto).put("placeId", e.placeId)

    private fun endereco(j: JSONObject) =
        Endereco(j.getString("texto"), if (j.has("placeId")) j.getString("placeId") else null)
}
