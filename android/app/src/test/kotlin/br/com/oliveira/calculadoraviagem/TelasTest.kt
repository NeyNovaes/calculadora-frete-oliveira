package br.com.oliveira.calculadoraviagem

import android.content.Intent
import android.graphics.Bitmap
import android.graphics.Canvas
import android.graphics.Color
import androidx.compose.ui.graphics.asAndroidBitmap
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.captureToImage
import androidx.compose.ui.test.hasAnyAncestor
import androidx.compose.ui.test.hasScrollAction
import androidx.compose.ui.test.hasSetTextAction
import androidx.compose.ui.test.hasText
import androidx.compose.ui.test.junit4.v2.createAndroidComposeRule
import androidx.compose.ui.test.onAllNodesWithText
import androidx.compose.ui.test.onNodeWithContentDescription
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.onRoot
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performScrollTo
import androidx.compose.ui.test.performTextReplacement
import androidx.core.graphics.createBitmap
import androidx.lifecycle.ViewModelProvider
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.Shadows.shadowOf
import org.robolectric.annotation.Config
import org.robolectric.annotation.GraphicsMode
import java.io.File

/** Abre o app de verdade na JVM (Robolectric), sem emulador. As imagens vão para build/telas. */
@RunWith(RobolectricTestRunner::class)
@GraphicsMode(GraphicsMode.Mode.NATIVE)
@Config(sdk = [35], qualifiers = "pt-rBR-w411dp-h891dp-xhdpi")
class TelasTest {
    @get:Rule
    val tela = createAndroidComposeRule<MainActivity>()

    private fun foto(nome: String) {
        tela.waitForIdle()
        val arquivo = File("build/telas/$nome.png").apply { parentFile!!.mkdirs() }
        arquivo.outputStream().use { tela.onRoot().captureToImage().asAndroidBitmap().compress(Bitmap.CompressFormat.PNG, 100, it) }
    }

    private fun digitar(rotulo: String, texto: String) =
        tela.onNode(hasText(rotulo) and hasSetTextAction()).performScrollTo().performTextReplacement(texto)

    private fun tocar(texto: String) = tela.onNodeWithText(texto).performScrollTo().performClick()

    /** Há um Salvar no topo e outro no fim da página: usa o do fim. */
    private fun salvar() = tela.onNode(hasText("Salvar") and hasAnyAncestor(hasScrollAction())).performScrollTo().performClick()

    /** Exemplo 1 de docs/05, com a picape cadastrada pela própria tela. */
    private fun preencherExemplo1() {
        tocar("+ Cadastrar veículo")
        digitar("Nome ou modelo *", "Picape de teste")
        digitar("Consumo vazio *", "11")
        digitar("Carga máxima do fabricante *", "650")
        digitar("Desgaste", "0,35")
        salvar()

        tocar("Vendas")
        digitar("Origem", "Sede")
        digitar("Destino", "Campinas, SP")
        digitar("Distância de ida *", "300")
        digitar("Preço: gasolina *", "6,29")
        digitar("Carga na ida", "0")
        digitar("Funcionários *", "2")
        digitar("Dias *", "2")
        digitar("Diária do hotel", "180")
        digitar("Alimentação *", "80")
        digitar("Pedágio na ida", "25,40")
        digitar("Estacionamento", "20")
    }

    @Test
    fun `exemplo 1 pela tela da o valor oficial e envia so o preco ao cliente`() {
        foto("1-inicio")
        preencherExemplo1()
        tela.onNodeWithText("R$ 1.236,28").assertIsDisplayed()
        tela.onNodeWithText("R$ 1.359,91").assertIsDisplayed()
        foto("2-preenchida")

        tela.onNodeWithText("Detalhes").performClick()
        tela.onNodeWithText("R$ 343,09").assertExists()
        foto("3-resultado")

        tocar("WhatsApp")
        val envio = shadowOf(tela.activity).nextStartedActivity
        assertEquals(Intent.ACTION_VIEW, envio.action)
        val texto = envio.data!!.getQueryParameter("text")!!
        assertTrue("1.359,91" in texto)
        assertFalse("1.236,28" in texto)

        tocar("Guardar como A")
        tela.onNodeWithContentDescription("Voltar").performClick()
        digitar("Contingência", "0")
        tela.onNodeWithText("Detalhes").performClick()
        tocar("Comparar com A")
        foto("4-comparacao")
        tela.onNodeWithText("Cenário B é mais barato: R$ 112,39 a menos.").assertExists()
        foto("4-comparacao")
    }

    /** Só o desenho: o Robolectric não gera o arquivo PDF, e o FileProvider não funciona com caminhos do Windows. */
    @Test
    fun `estimativa do pdf cabe em uma pagina`() {
        preencherExemplo1()
        val vm = ViewModelProvider(tela.activity)[ViagemViewModel::class.java]
        val cenario = vm.cenarioAtual()!!
        listOf(true, false).forEach { cliente ->
            val paginas = mutableListOf<Bitmap>()
            desenharEstimativa(cenario, vm.resumo(cenario), cliente) {
                val pagina = createBitmap(LARGURA.toInt(), ALTURA.toInt()).also(paginas::add)
                Canvas(pagina).apply { drawColor(Color.WHITE) }
            }
            assertEquals(1, paginas.size)
            File("build/telas/pdf-${if (cliente) "cliente" else "completo"}.png").apply { parentFile!!.mkdirs() }
                .outputStream().use { paginas[0].compress(Bitmap.CompressFormat.PNG, 100, it) }
        }
    }

    @Test
    fun `sem preencher mostra o que falta`() {
        tela.onNodeWithText("Ver quais").performClick()
        tela.onNodeWithText("• Selecione pelo menos um veículo.").assertExists()
        foto("5-pendencias")
        tocar("Voltar à estimativa")
        tela.onNodeWithText("Informe a distância em km (maior que zero).").assertExists()
    }

    @Test
    fun `veiculos e configuracoes abrem e salvam`() {
        tela.onNodeWithContentDescription("Mais opções").performClick()
        tela.onNodeWithText("Veículos").performClick()
        foto("6-veiculos")
        tela.onAllNodesWithText("Editar")[0].performClick()
        foto("7-editar")
        tela.onNodeWithContentDescription("Voltar").performClick()
        tela.onNodeWithContentDescription("Voltar").performClick()

        tela.onNodeWithContentDescription("Mais opções").performClick()
        tela.onNodeWithText("Configurações").performClick()
        digitar("Contingência", "99")
        salvar()
        tela.onNodeWithText("Entre 0 e 50.").assertExists()
        digitar("Contingência", "12")
        tela.onNodeWithText("Entre 0 e 50.").assertDoesNotExist()
        foto("8-configuracoes")
        salvar()
        assertTrue("\"ContingenciaPadrao\": 12" in File(tela.activity.filesDir, "config.json").readText())
    }

    @Test
    fun `girar a tela nao apaga o que foi digitado`() {
        digitar("Distância de ida *", "321")
        tela.activityRule.scenario.recreate()
        tela.onNode(hasText("321") and hasSetTextAction()).assertExists()
    }

    @Test
    @Config(qualifiers = "pt-rBR-w360dp-h640dp-night-xhdpi", fontScale = 1.3f)
    fun `tela pequena com letra grande e modo escuro`() {
        preencherExemplo1()
        tela.onNodeWithText("R$ 1.236,28").assertIsDisplayed()
        foto("9-pequena-escura")
        tela.onNodeWithText("R$ 1.236,28").performClick()
        foto("10-pequena-resultado")
    }
}
