package br.com.oliveira.calculadoraviagem.core

import java.math.BigDecimal

/** Campos da estimativa, na ordem da tela. */
enum class Campo(val rotulo: String, val inteiro: Boolean = false) {
    DistanciaIda("Distância de ida"),
    KmExtras("Km extras"),
    Veiculos("Veículos"),
    CargaIda("Carga na ida"),
    CargaVolta("Carga na volta"),
    PrecoGasolina("Gasolina R$/L"),
    PrecoEtanol("Etanol R$/L"),
    PrecoDiesel("Diesel R$/L"),
    Funcionarios("Funcionários", inteiro = true),
    Dias("Dias", inteiro = true),
    Noites("Noites", inteiro = true),
    PessoasPorQuarto("Pessoas por quarto", inteiro = true),
    DiariaHotel("Diária do hotel"),
    Alimentacao("Alimentação"),
    HorasExtras("Horas extras"),
    ValorHoraExtra("Valor da hora extra"),
    Pedagio("Pedágio"),
    Estacionamento("Estacionamento"),
    Outros("Outros"),
    Contingencia("Contingência"),
    MargemLucro("Lucro");

    companion object {
        fun preco(c: Combustivel) = when (c) {
            Combustivel.Gasolina -> PrecoGasolina
            Combustivel.Etanol -> PrecoEtanol
            Combustivel.Diesel -> PrecoDiesel
        }
    }
}

enum class CampoVeiculo { Nome, KmPorLitro, Capacidade, Perda, Desgaste, Multiplicador, Lugares }

data class ErroValidacao(val campo: Campo, val mensagem: String)

/** Regras de validação das entradas (docs/05, seção 1; docs/09, seção 5; RN-17). */
object Validador {
    val DISTANCIA_MAXIMA_KM = BigDecimal("10000")
    val CONSUMO_MAXIMO = BigDecimal("50")
    val PERDA_MAXIMA = BigDecimal("60")
    val MULTIPLICADOR_MAXIMO = BigDecimal("9")
    const val FUNCIONARIOS_MAXIMO = 20
    const val DIAS_MAXIMO = 60
    const val PESSOAS_POR_QUARTO_MAXIMO = 4
    val HORAS_EXTRAS_MAXIMO = BigDecimal("200")
    val CONTINGENCIA_MAXIMA = BigDecimal("50")
    val MARGEM_LUCRO_MAXIMA = BigDecimal("200")
    val CEM = BigDecimal("100")

    private val ZERO = BigDecimal.ZERO
    private const val NEGATIVO = "O valor não pode ser negativo."

    fun validar(p: ParametrosViagem): List<ErroValidacao> = buildList {
        fun exigir(valido: Boolean, campo: Campo, mensagem: String) {
            if (!valido) add(ErroValidacao(campo, mensagem))
        }

        // Rota e carga
        exigir(p.distanciaIdaKm > ZERO && p.distanciaIdaKm <= DISTANCIA_MAXIMA_KM, Campo.DistanciaIda,
            if (p.distanciaIdaKm > DISTANCIA_MAXIMA_KM) "A distância de ida vai até 10.000 km."
            else "Informe a distância em km (maior que zero).")
        exigir(p.kmExtras >= ZERO, Campo.KmExtras, NEGATIVO)
        exigir(p.cargaIdaPercentual in ZERO..CEM, Campo.CargaIda, "Entre 0% e 100% da capacidade.")
        exigir(p.cargaVoltaPercentual in ZERO..CEM, Campo.CargaVolta, "Entre 0% e 100% da capacidade.")

        // Veículos e combustível
        exigir(p.veiculos.isNotEmpty(), Campo.Veiculos, "Selecione pelo menos um veículo.")
        p.veiculos.forEach { v ->
            validarVeiculo(v).values.forEach {
                add(ErroValidacao(Campo.Veiculos, "Veículo ${v.nome}: $it Corrija em Veículos."))
            }
        }
        p.veiculos.map { it.combustivel }.distinct().forEach { c ->
            exigir((p.precoLitro[c] ?: ZERO) > ZERO, Campo.preco(c), "Informe o preço do litro de ${c.nome}.")
        }

        // Equipe e estadia
        exigir(p.funcionarios in 1..FUNCIONARIOS_MAXIMO, Campo.Funcionarios, "Entre 1 e $FUNCIONARIOS_MAXIMO funcionários.")
        val diasValidos = p.dias in 1..DIAS_MAXIMO
        exigir(diasValidos, Campo.Dias, "Entre 1 e $DIAS_MAXIMO dias.")
        p.noitesInformadas?.let {
            exigir(it >= 0 && (!diasValidos || it <= p.dias), Campo.Noites, "Noites não podem passar do número de dias.")
        }
        exigir(!p.quartoCompartilhado || p.pessoasPorQuarto in 1..PESSOAS_POR_QUARTO_MAXIMO, Campo.PessoasPorQuarto,
            "Entre 1 e $PESSOAS_POR_QUARTO_MAXIMO pessoas por quarto.")
        exigir(CalculadoraCustos.noites(p) <= 0 || p.diariaHotel != null, Campo.DiariaHotel, "Informe a diária do hotel.")
        exigir((p.diariaHotel ?: ZERO) >= ZERO, Campo.DiariaHotel, NEGATIVO)
        exigir(p.alimentacaoPessoaDia != null, Campo.Alimentacao, "Informe a alimentação por pessoa/dia (pode ser 0).")
        exigir((p.alimentacaoPessoaDia ?: ZERO) >= ZERO, Campo.Alimentacao, NEGATIVO)
        exigir(p.horasExtrasPorFuncionario in ZERO..HORAS_EXTRAS_MAXIMO, Campo.HorasExtras, "Entre 0 e $HORAS_EXTRAS_MAXIMO horas.")

        // Valores em R$ e percentuais
        exigir(p.valorHoraExtra >= ZERO, Campo.ValorHoraExtra, NEGATIVO)
        exigir(p.pedagioIdaCarro >= ZERO, Campo.Pedagio, NEGATIVO)
        exigir(p.estacionamento >= ZERO, Campo.Estacionamento, NEGATIVO)
        exigir(p.outrosCustos >= ZERO, Campo.Outros, NEGATIVO)
        exigir(p.contingenciaPercentual in ZERO..CONTINGENCIA_MAXIMA, Campo.Contingencia, "Entre 0% e $CONTINGENCIA_MAXIMA%.")
        exigir(p.margemLucroPercentual in ZERO..MARGEM_LUCRO_MAXIMA, Campo.MargemLucro, "Entre 0% e $MARGEM_LUCRO_MAXIMA%.")
    }

    /** Valida um veículo isolado (também usado no cadastro). */
    fun validarVeiculo(v: Veiculo): Map<CampoVeiculo, String> = buildMap {
        if (v.nome.isBlank()) put(CampoVeiculo.Nome, "Informe o nome ou modelo do veículo.")
        if (v.kmPorLitroVazio <= ZERO || v.kmPorLitroVazio > CONSUMO_MAXIMO)
            put(CampoVeiculo.KmPorLitro, "Informe quantos km o veículo faz com 1 litro, vazio (até $CONSUMO_MAXIMO).")
        if (v.capacidadeCargaKg <= ZERO) put(CampoVeiculo.Capacidade, "Informe a carga máxima do fabricante em kg.")
        if (v.perdaRendimentoCargaMaxima !in ZERO..PERDA_MAXIMA) put(CampoVeiculo.Perda, "Entre 0% e $PERDA_MAXIMA%.")
        if (v.desgastePorKm < ZERO) put(CampoVeiculo.Desgaste, NEGATIVO)
        if (v.multiplicadorPedagio !in BigDecimal.ONE..MULTIPLICADOR_MAXIMO)
            put(CampoVeiculo.Multiplicador, "Use 1 para carro, 2 para caminhão de 2 eixos, 3 para caminhão de 3 eixos.")
        if (v.lugares < 1) put(CampoVeiculo.Lugares, "O veículo precisa de pelo menos 1 lugar.")
    }
}
