package br.com.oliveira.calculadoraviagem.core

import br.com.oliveira.calculadoraviagem.core.Numeros.Leitura
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test

class FormulariosTest {
    private val config = Configuracao.padrao()

    private fun exemplo1Digitado(): Pair<Formulario, List<Veiculo>> {
        val frota = Exemplos.um.veiculos
        val f = Formulario.novo(config).comTipo(TipoViagem.Vendas, config).copy(veiculos = setOf(frota[0].id))
            .com(Campo.DistanciaIda, "300").com(Campo.CargaIda, "0").com(Campo.PrecoGasolina, "6,29")
            .com(Campo.Funcionarios, "2").com(Campo.Dias, "2").com(Campo.DiariaHotel, "R$ 180,00")
            .com(Campo.Alimentacao, "80").com(Campo.Pedagio, "25.40").com(Campo.Estacionamento, "20")
        return f to frota
    }

    @Test
    fun `le numeros em pt-BR e tolera ponto decimal`() {
        fun valor(t: String) = (Numeros.ler(t) as Leitura.Valor).valor
        igual("6.29", valor("6,29"))
        igual("6.29", valor("6.29"))
        igual("1234", valor("1.234"))
        igual("1234.56", valor("R$ 1.234,56"))
        igual("0.35", valor("0.350"))
        igual("0.5", valor(",5"))
        igual("10", valor("10%"))
        igual("-1", valor("-1"))
        assertEquals(Leitura.Vazio, Numeros.ler("  "))
        listOf("abc", "1,2,3", "12.34.5", "1234.567", ",", ".", "-", "1e5").forEach {
            assertEquals(it, Leitura.Invalido, Numeros.ler(it))
        }
    }

    @Test
    fun `formata em pt-BR`() {
        assertEquals("R$ 1.234,56", Numeros.reais("1234.56".d))
        assertEquals("54,5", Numeros.texto("54.5454".d, 1))
        assertEquals("6.650", Numeros.texto("6650".d, 0))
        assertEquals("6,29", Numeros.paraEdicao("6.290".d))
        assertEquals("1234,5", Numeros.paraEdicao("1234.5".d))
    }

    @Test
    fun `exemplo 1 digitado na tela da o valor oficial`() {
        val (f, frota) = exemplo1Digitado()
        val a = avaliar(f, frota)
        assertEquals(emptyMap<Campo, String>(), a.erros)
        igual("1236.28", a.resultado!!.total)
        igual("1359.91", a.resultado.precoSugeridoCliente)
    }

    @Test
    fun `formulario novo lista o que falta preencher`() {
        val a = avaliar(Formulario.novo(config), config.veiculos)
        assertNull(a.resultado)
        assertEquals(setOf(Campo.DistanciaIda, Campo.Veiculos, Campo.Alimentacao), a.erros.keys)
        assertEquals("Informe a distância em km (maior que zero).", a.pendencias.first())
    }

    @Test
    fun `texto invalido tem prioridade e ganha o nome do campo`() {
        val (f, frota) = exemplo1Digitado()
        val a = avaliar(f.com(Campo.HorasExtras, "x").com(Campo.Dias, "1,5"), frota)
        assertEquals(Numeros.USE_INTEIRO, a.erros[Campo.Dias])
        assertTrue("Horas extras: número inválido." in a.pendencias)
    }

    @Test
    fun `campo escondido com texto invalido nao bloqueia`() {
        val (f, frota) = exemplo1Digitado()
        val a = avaliar(f.com(Campo.PrecoDiesel, "x").com(Campo.PessoasPorQuarto, "x").copy(quartoCompartilhado = false), frota)
        assertNotNull(a.resultado)
        assertEquals(2, a.resultado!!.quartos)
    }

    @Test
    fun `tipo de viagem muda a carga da ida ate o usuario editar`() {
        val novo = Formulario.novo(config)
        assertEquals("70", novo[Campo.CargaIda])
        assertEquals("40", novo.comTipo(TipoViagem.Vendas, config)[Campo.CargaIda])
        assertEquals("55", novo.com(Campo.CargaIda, "55").comTipo(TipoViagem.Vendas, config)[Campo.CargaIda])
    }

    @Test
    fun `lembra so precos validos`() {
        val f = Formulario().com(Campo.PrecoGasolina, "6,29").com(Campo.PrecoDiesel, "x").com(Campo.PrecoEtanol, "0")
        val nova = Configuracao(precoLitroPadrao = mapOf(Combustivel.Diesel to "6.05".d)).lembrarPrecos(f)
        assertEquals(mapOf(Combustivel.Diesel to "6.05".d, Combustivel.Gasolina to "6.29".d), nova.precoLitroPadrao)
    }

    @Test
    fun `cadastro de veiculo sugere pela categoria sem apagar o que foi editado`() {
        val f = FormularioVeiculo().com(CampoVeiculo.Desgaste, "0,99").comCategoria(CategoriaVeiculo.Caminhao3Eixos)
        assertEquals("0,99", f[CampoVeiculo.Desgaste])
        assertEquals("30", f[CampoVeiculo.Perda])
        assertEquals("3", f[CampoVeiculo.Multiplicador])
    }

    @Test
    fun `cadastro de veiculo valida e recusa nome repetido`() {
        val f = FormularioVeiculo(nome = " van (EXEMPLO) ").com(CampoVeiculo.KmPorLitro, "9")
        val (v, erros) = f.ler(config.veiculos)
        assertNull(v)
        assertEquals(setOf(CampoVeiculo.Nome, CampoVeiculo.Capacidade), erros.keys)
    }

    @Test
    fun `editar veiculo mantem o id e tira a marca a conferir`() {
        val original = config.veiculos[1]
        val (v, erros) = FormularioVeiculo.de(original).ler(config.veiculos)
        assertTrue(erros.isEmpty())
        assertEquals(original.id, v!!.id)
        assertEquals(false, v.aConferir)
        igual("9", v.kmPorLitroVazio)
    }

    @Test
    fun `configuracoes validam faixas e guardam os padroes`() {
        val f = FormularioConfig.de(config)
        val (nova, erros) = f.com(CampoConfig.PrecoDiesel, "6,05").com(CampoConfig.MargemLucro, "15").aplicar(config)
        assertTrue(erros.isEmpty())
        igual("15", nova!!.margemLucroPadrao)
        assertEquals(setOf(Combustivel.Diesel), nova.precoLitroPadrao.keys)
        assertEquals(config.veiculos, nova.veiculos)

        val (nenhuma, falhas) = f.com(CampoConfig.Contingencia, "51").com(CampoConfig.PessoasPorQuarto, "1,5").aplicar(config)
        assertNull(nenhuma)
        assertEquals(setOf(CampoConfig.Contingencia, CampoConfig.PessoasPorQuarto), falhas.keys)
    }

    @Test
    fun `config json vai e volta sem perder dados`() {
        val c = config.copy(cidadeSede = "Campinas, SP", precoLitroPadrao = mapOf(Combustivel.Gasolina to "6.29".d))
        val lida = ConfiguracaoJson.ler(ConfiguracaoJson.escrever(c))
        assertEquals("Campinas, SP", lida.cidadeSede)
        igual("6.29", lida.precoLitroPadrao.getValue(Combustivel.Gasolina))
        assertEquals(c.veiculos.map { it.id to it.nome }, lida.veiculos.map { it.id to it.nome })
        igual("4.5", lida.veiculos[0].kmPorLitroVazio)
        assertTrue(lida.veiculos[0].aConferir)
    }

    @Test
    fun `le o config json gravado pelo programa de Windows`() {
        val lida = ConfiguracaoJson.ler(
            "\uFEFF" + """{ "VersaoEsquema": 1, "CidadeSede": "Sede", "PrecoLitroPadrao": { "Diesel": 6.05 },
              "ValorHoraExtraPadrao": 0.0, "PessoasPorQuartoPadrao": 3, "ContingenciaPadrao": 5.0, "MargemLucroPadrao": 12.5,
              "CargaIdaPadrao": 70.0, "CargaIdaPadraoVendas": 40.0, "CargaVoltaPadrao": 0.0,
              "Veiculos": [ { "Id": "6f1c0f7e-0000-4000-8000-000000000001", "Nome": "Caminhão", "Placa": "", "Categoria": "Caminhao2Eixos",
                "Combustivel": "Diesel", "KmPorLitroVazio": 4.0, "CapacidadeCargaKg": 3500.0, "PerdaRendimentoCargaMaxima": 30.0,
                "DesgastePorKm": 0.95, "MultiplicadorPedagio": 2.0, "Lugares": 3, "AConferir": false, "Ativo": true } ],
              "Janela": null }""",
        )
        assertEquals(3, lida.pessoasPorQuartoPadrao)
        igual("12.5", lida.margemLucroPadrao)
        assertEquals(CategoriaVeiculo.Caminhao2Eixos, lida.veiculos.single().categoria)
        assertTrue(Validador.validarVeiculo(lida.veiculos.single()).isEmpty())
    }

    @Test
    fun `config json invalido e recusado`() {
        listOf("", "não é json", "{}", """{"VersaoEsquema": 99}""", """{"Veiculos":[{"Categoria":"Navio"}]}""").forEach {
            assertThrows(it, IllegalArgumentException::class.java) { ConfiguracaoJson.ler(it) }
        }
    }

    @Test
    fun `rascunho da tela vai e volta`() {
        val f = exemplo1Digitado().first.copy(origem = Endereco("Campinas", "abc"), destino = Endereco("Jundiaí"))
        assertEquals(f, FormularioJson.ler(FormularioJson.escrever(f)))
        assertNull(FormularioJson.ler("{}"))
    }

    @Test
    fun `comparacao mostra a diferenca e o mais barato`() {
        val a = Cenario(Exemplos.um, CalculadoraCustos.calcular(Exemplos.um))
        val p2 = Exemplos.um.copy(contingenciaPercentual = "0".d)
        val b = Cenario(p2, CalculadoraCustos.calcular(p2))
        val linhas = comparar(a, b).associateBy { it.rotulo }
        igual("-112.39", linhas.getValue("Contingência").valor)
        assertEquals("Cenário B é mais barato: R$ 112,39 a menos.", maisBarato(a, b))
        assertEquals("Os dois cenários têm o mesmo custo.", maisBarato(a, a))
    }
}
