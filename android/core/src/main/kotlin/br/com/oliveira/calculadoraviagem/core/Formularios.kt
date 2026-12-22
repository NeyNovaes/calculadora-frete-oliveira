package br.com.oliveira.calculadoraviagem.core

import br.com.oliveira.calculadoraviagem.core.Numeros.Leitura
import java.math.BigDecimal
import java.util.UUID

/** Texto digitado e, se veio da lista do Google, o identificador do lugar. */
data class Endereco(val texto: String = "", val placeId: String? = null)

/**
 * O que está digitado na tela da estimativa. Os números ficam como texto para aceitar
 * o que o usuário digita; [avaliar] lê, valida e calcula (RF-34).
 */
data class Formulario(
    val tipo: TipoViagem = TipoViagem.Entrega,
    val descricao: String = "",
    val origem: Endereco = Endereco(),
    val destino: Endereco = Endereco(),
    val valores: Map<Campo, String> = emptyMap(),
    val quartoCompartilhado: Boolean = true,
    val veiculos: Set<String> = emptySet(),
    val cargaIdaEditada: Boolean = false,
) {
    operator fun get(campo: Campo): String = valores[campo].orEmpty()

    fun com(campo: Campo, texto: String) = copy(
        valores = valores + (campo to texto),
        cargaIdaEditada = cargaIdaEditada || campo == Campo.CargaIda,
    )

    /** Troca o tipo e, se o usuário não mexeu na carga da ida, aplica o padrão do tipo (RN-19). */
    fun comTipo(novo: TipoViagem, config: Configuracao) = copy(
        tipo = novo,
        valores = if (cargaIdaEditada) valores
        else valores + (Campo.CargaIda to Numeros.paraEdicao(config.cargaIda(novo))),
    )

    fun alternarVeiculo(id: String) = copy(veiculos = if (id in veiculos) veiculos - id else veiculos + id)

    companion object {
        /** Nova estimativa com os valores padrão. Hotel e alimentação começam vazios. */
        fun novo(config: Configuracao) = Formulario(
            origem = Endereco(config.cidadeSede),
            valores = buildMap {
                put(Campo.CargaIda, Numeros.paraEdicao(config.cargaIda(TipoViagem.Entrega)))
                put(Campo.CargaVolta, Numeros.paraEdicao(config.cargaVoltaPadrao))
                config.precoLitroPadrao.forEach { (c, preco) -> put(Campo.preco(c), Numeros.paraEdicao(preco)) }
                put(Campo.Funcionarios, "1")
                put(Campo.Dias, "1")
                put(Campo.PessoasPorQuarto, config.pessoasPorQuartoPadrao.toString())
                put(Campo.ValorHoraExtra, Numeros.paraEdicao(config.valorHoraExtraPadrao))
                put(Campo.Contingencia, Numeros.paraEdicao(config.contingenciaPadrao))
                put(Campo.MargemLucro, Numeros.paraEdicao(config.margemLucroPadrao))
            },
        )
    }
}

/** Resultado de ler o formulário: [resultado] só existe quando não há erros. */
data class Avaliacao(
    val parametros: ParametrosViagem,
    val resultado: ResultadoCalculo?,
    val erros: Map<Campo, String>,
) {
    /** Mensagens para o painel; as genéricas ganham o nome do campo. */
    val pendencias: List<String>
        get() = erros.toSortedMap().map { (campo, mensagem) ->
            if (mensagem == Numeros.INVALIDO || mensagem == Numeros.USE_INTEIRO)
                "${campo.rotulo}: ${mensagem.replaceFirstChar { it.lowercase() }}"
            else mensagem
        }
}

/** Lê textos numéricos acumulando os erros por campo. */
private class Leitor<C>(private val erros: MutableMap<C, String>) {
    fun decimal(texto: String, campo: C): BigDecimal? = when (val l = Numeros.ler(texto)) {
        is Leitura.Valor -> l.valor
        Leitura.Vazio -> null
        Leitura.Invalido -> {
            erros[campo] = Numeros.INVALIDO
            null
        }
    }

    fun inteiro(texto: String, campo: C): Int? {
        val valor = decimal(texto, campo) ?: return null
        return try {
            valor.intValueExact()
        } catch (_: ArithmeticException) {
            erros[campo] = Numeros.USE_INTEIRO
            null
        }
    }
}

fun avaliar(f: Formulario, frota: List<Veiculo>): Avaliacao {
    val erros = mutableMapOf<Campo, String>()
    val leitor = Leitor(erros)
    fun decimal(campo: Campo) = leitor.decimal(f[campo], campo)
    fun valor(campo: Campo) = decimal(campo) ?: BigDecimal.ZERO
    fun inteiro(campo: Campo) = leitor.inteiro(f[campo], campo)

    val veiculos = frota.filter { it.ativo && it.id in f.veiculos }
    val p = ParametrosViagem(
        tipo = f.tipo,
        descricao = f.descricao,
        distanciaIdaKm = valor(Campo.DistanciaIda),
        kmExtras = valor(Campo.KmExtras),
        cargaIdaPercentual = valor(Campo.CargaIda),
        cargaVoltaPercentual = valor(Campo.CargaVolta),
        veiculos = veiculos,
        // Só os combustíveis em uso: os outros campos nem aparecem na tela
        precoLitro = buildMap {
            veiculos.map { it.combustivel }.distinct().forEach { c -> decimal(Campo.preco(c))?.let { put(c, it) } }
        },
        funcionarios = inteiro(Campo.Funcionarios) ?: 0,
        dias = inteiro(Campo.Dias) ?: 0,
        noitesInformadas = inteiro(Campo.Noites),
        quartoCompartilhado = f.quartoCompartilhado,
        pessoasPorQuarto = if (f.quartoCompartilhado) inteiro(Campo.PessoasPorQuarto) ?: 0 else 1,
        diariaHotel = decimal(Campo.DiariaHotel),
        alimentacaoPessoaDia = decimal(Campo.Alimentacao),
        horasExtrasPorFuncionario = valor(Campo.HorasExtras),
        valorHoraExtra = valor(Campo.ValorHoraExtra),
        pedagioIdaCarro = valor(Campo.Pedagio),
        estacionamento = valor(Campo.Estacionamento),
        outrosCustos = valor(Campo.Outros),
        contingenciaPercentual = valor(Campo.Contingencia),
        margemLucroPercentual = valor(Campo.MargemLucro),
    )
    // Erro de leitura (texto inválido) tem prioridade sobre o de validação
    Validador.validar(p).forEach { erros.putIfAbsent(it.campo, it.mensagem) }
    return Avaliacao(p, if (erros.isEmpty()) CalculadoraCustos.calcular(p) else null, erros)
}

/** Guarda os preços válidos digitados como novos padrões (o último preço usado). */
fun Configuracao.lembrarPrecos(f: Formulario): Configuracao {
    val digitados = Combustivel.entries.mapNotNull { c ->
        val preco = (Numeros.ler(f[Campo.preco(c)]) as? Leitura.Valor)?.valor
        if (preco != null && preco.signum() > 0) c to preco else null
    }
    return copy(precoLitroPadrao = precoLitroPadrao + digitados)
}

/**
 * Cadastro de veículo (UC-04). Trocar a categoria preenche desgaste, perda com carga e
 * multiplicador, se o usuário ainda não os alterou.
 */
data class FormularioVeiculo(
    val id: String? = null,
    val nome: String = "",
    val placa: String = "",
    val categoria: CategoriaVeiculo = CategoriaVeiculo.Picape,
    val combustivel: Combustivel = Combustivel.Gasolina,
    val valores: Map<CampoVeiculo, String> = sugestoes(CategoriaVeiculo.Picape) + (CampoVeiculo.Lugares to "2"),
    val editados: Set<CampoVeiculo> = emptySet(),
    val aConferir: Boolean = false,
) {
    operator fun get(campo: CampoVeiculo): String = valores[campo].orEmpty()

    fun com(campo: CampoVeiculo, texto: String) = copy(valores = valores + (campo to texto), editados = editados + campo)

    fun comCategoria(nova: CategoriaVeiculo) =
        copy(categoria = nova, valores = valores + sugestoes(nova).filterKeys { it !in editados })

    /** Devolve o veículo pronto ou os erros por campo. */
    fun ler(frota: List<Veiculo>): Pair<Veiculo?, Map<CampoVeiculo, String>> {
        val erros = mutableMapOf<CampoVeiculo, String>()
        val leitor = Leitor(erros)
        fun valor(campo: CampoVeiculo) = leitor.decimal(get(campo), campo) ?: BigDecimal.ZERO
        val v = Veiculo(
            id = id ?: UUID.randomUUID().toString(),
            nome = nome.trim(),
            placa = placa.trim().uppercase(),
            categoria = categoria,
            combustivel = combustivel,
            kmPorLitroVazio = valor(CampoVeiculo.KmPorLitro),
            capacidadeCargaKg = valor(CampoVeiculo.Capacidade),
            perdaRendimentoCargaMaxima = valor(CampoVeiculo.Perda),
            desgastePorKm = valor(CampoVeiculo.Desgaste),
            multiplicadorPedagio = valor(CampoVeiculo.Multiplicador),
            lugares = leitor.inteiro(get(CampoVeiculo.Lugares), CampoVeiculo.Lugares) ?: 0,
        )
        Validador.validarVeiculo(v).forEach { (campo, mensagem) -> erros.putIfAbsent(campo, mensagem) }
        if (v.nome.isNotEmpty() && frota.any { it.id != id && it.nome.trim().equals(v.nome, ignoreCase = true) }) {
            erros[CampoVeiculo.Nome] = "Já existe um veículo com este nome."
        }
        return (if (erros.isEmpty()) v else null) to erros
    }

    companion object {
        fun de(v: Veiculo) = FormularioVeiculo(
            id = v.id,
            nome = v.nome,
            placa = v.placa,
            categoria = v.categoria,
            combustivel = v.combustivel,
            valores = mapOf(
                CampoVeiculo.KmPorLitro to Numeros.paraEdicao(v.kmPorLitroVazio),
                CampoVeiculo.Capacidade to Numeros.paraEdicao(v.capacidadeCargaKg),
                CampoVeiculo.Perda to Numeros.paraEdicao(v.perdaRendimentoCargaMaxima),
                CampoVeiculo.Desgaste to Numeros.paraEdicao(v.desgastePorKm),
                CampoVeiculo.Multiplicador to Numeros.paraEdicao(v.multiplicadorPedagio),
                CampoVeiculo.Lugares to v.lugares.toString(),
            ),
            aConferir = v.aConferir,
        )

        private fun sugestoes(c: CategoriaVeiculo) = mapOf(
            CampoVeiculo.Desgaste to Numeros.paraEdicao(c.desgastePorKm),
            CampoVeiculo.Perda to Numeros.paraEdicao(c.perdaRendimentoCargaMaxima),
            CampoVeiculo.Multiplicador to Numeros.paraEdicao(c.multiplicadorPedagio),
        )
    }
}

enum class CampoConfig(val rotulo: String, val unidade: String, val minimo: Int, val maximo: Int) {
    PrecoGasolina("Gasolina", "R$/L", 0, 100),
    PrecoEtanol("Etanol", "R$/L", 0, 100),
    PrecoDiesel("Diesel", "R$/L", 0, 100),
    ValorHoraExtra("Hora extra", "R$/h", 0, 10000),
    PessoasPorQuarto("Pessoas por quarto", "", 1, 4),
    Contingencia("Contingência", "%", 0, 50),
    MargemLucro("Lucro", "%", 0, 200),
    CargaIda("Carga na ida", "%", 0, 100),
    CargaIdaVendas("Carga na ida (vendas)", "%", 0, 100),
    CargaVolta("Carga na volta", "%", 0, 100),
}

/** Valores padrão das estimativas (UC-05). */
data class FormularioConfig(val cidadeSede: String, val valores: Map<CampoConfig, String>) {
    operator fun get(campo: CampoConfig): String = valores[campo].orEmpty()

    fun com(campo: CampoConfig, texto: String) = copy(valores = valores + (campo to texto))

    /** Devolve a configuração alterada ou os erros por campo. */
    fun aplicar(atual: Configuracao): Pair<Configuracao?, Map<CampoConfig, String>> {
        val erros = mutableMapOf<CampoConfig, String>()
        val leitor = Leitor(erros)
        val lidos = CampoConfig.entries.associateWith { campo ->
            val valor = leitor.decimal(get(campo), campo)
            if (valor != null && valor !in campo.minimo.toBigDecimal()..campo.maximo.toBigDecimal()) {
                erros[campo] = "Entre ${campo.minimo} e ${campo.maximo}."
            }
            valor
        }
        val pessoas = leitor.inteiro(get(CampoConfig.PessoasPorQuarto), CampoConfig.PessoasPorQuarto)
        if (erros.isNotEmpty()) return null to erros

        fun valor(campo: CampoConfig) = lidos[campo] ?: BigDecimal.ZERO
        val nova = atual.copy(
            cidadeSede = cidadeSede.trim(),
            precoLitroPadrao = mapOf(
                Combustivel.Gasolina to valor(CampoConfig.PrecoGasolina),
                Combustivel.Etanol to valor(CampoConfig.PrecoEtanol),
                Combustivel.Diesel to valor(CampoConfig.PrecoDiesel),
            ).filterValues { it.signum() > 0 },
            valorHoraExtraPadrao = valor(CampoConfig.ValorHoraExtra),
            pessoasPorQuartoPadrao = pessoas ?: ValoresPadrao.PESSOAS_POR_QUARTO,
            contingenciaPadrao = valor(CampoConfig.Contingencia),
            margemLucroPadrao = valor(CampoConfig.MargemLucro),
            cargaIdaPadrao = valor(CampoConfig.CargaIda),
            cargaIdaPadraoVendas = valor(CampoConfig.CargaIdaVendas),
            cargaVoltaPadrao = valor(CampoConfig.CargaVolta),
        )
        return nova to erros
    }

    companion object {
        fun de(c: Configuracao): FormularioConfig {
            fun preco(comb: Combustivel) = c.precoLitroPadrao[comb]?.let(Numeros::paraEdicao).orEmpty()
            return FormularioConfig(
                c.cidadeSede,
                mapOf(
                    CampoConfig.PrecoGasolina to preco(Combustivel.Gasolina),
                    CampoConfig.PrecoEtanol to preco(Combustivel.Etanol),
                    CampoConfig.PrecoDiesel to preco(Combustivel.Diesel),
                    CampoConfig.ValorHoraExtra to Numeros.paraEdicao(c.valorHoraExtraPadrao),
                    CampoConfig.PessoasPorQuarto to c.pessoasPorQuartoPadrao.toString(),
                    CampoConfig.Contingencia to Numeros.paraEdicao(c.contingenciaPadrao),
                    CampoConfig.MargemLucro to Numeros.paraEdicao(c.margemLucroPadrao),
                    CampoConfig.CargaIda to Numeros.paraEdicao(c.cargaIdaPadrao),
                    CampoConfig.CargaIdaVendas to Numeros.paraEdicao(c.cargaIdaPadraoVendas),
                    CampoConfig.CargaVolta to Numeros.paraEdicao(c.cargaVoltaPadrao),
                ),
            )
        }
    }
}
