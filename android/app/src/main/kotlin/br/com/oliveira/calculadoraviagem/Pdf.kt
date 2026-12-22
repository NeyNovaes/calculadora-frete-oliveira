package br.com.oliveira.calculadoraviagem

import android.app.Activity
import android.graphics.Canvas
import android.graphics.Color
import android.graphics.Paint
import android.graphics.Typeface
import android.graphics.pdf.PdfDocument
import android.os.Bundle
import android.os.CancellationSignal
import android.os.ParcelFileDescriptor
import android.print.PageRange
import android.print.PrintAttributes
import android.print.PrintDocumentAdapter
import android.print.PrintDocumentInfo
import android.print.PrintManager
import android.text.Layout
import android.text.StaticLayout
import android.text.TextPaint
import androidx.core.graphics.withTranslation
import br.com.oliveira.calculadoraviagem.core.Cenario
import br.com.oliveira.calculadoraviagem.core.Numeros
import br.com.oliveira.calculadoraviagem.core.ResumoTexto
import br.com.oliveira.calculadoraviagem.core.linhasResultado
import java.io.ByteArrayOutputStream
import java.io.IOException

/** PDF em A4 com os mesmos dados do programa de Windows (RF-35). */
fun gerarPdf(cenario: Cenario, resumo: ResumoTexto, versaoCliente: Boolean): ByteArray {
    val documento = PdfDocument()
    try {
        var pagina: PdfDocument.Page? = null
        desenharEstimativa(cenario, resumo, versaoCliente) { numero ->
            pagina?.let(documento::finishPage)
            documento.startPage(PdfDocument.PageInfo.Builder(LARGURA.toInt(), ALTURA.toInt(), numero).create())
                .also { pagina = it }.canvas
        }
        pagina?.let(documento::finishPage)
        return ByteArrayOutputStream().also(documento::writeTo).toByteArray()
    } finally {
        documento.close()
    }
}

/** Desenha as páginas; [abrirPagina] recebe o número da página (a partir de 1) e devolve onde desenhar. */
fun desenharEstimativa(cenario: Cenario, resumo: ResumoTexto, versaoCliente: Boolean, abrirPagina: (Int) -> Canvas) {
    val folha = Folha(abrirPagina)
    folha.texto("Estimativa de custo de viagem — Oliveira", tamanho = 16f, negrito = true)
    folha.espaco(8f)
    folha.texto("Data: ${resumo.data}    Tipo: ${cenario.parametros.tipo.nome}")
    if (cenario.parametros.descricao.isNotBlank()) folha.texto("Descrição: ${cenario.parametros.descricao.trim()}")
    folha.texto(resumo.rota)

    if (versaoCliente) {
        folha.espaco(12f)
        folha.linha("PREÇO AO CLIENTE", Numeros.reais(cenario.resultado.precoSugeridoCliente), negrito = true)
    } else {
        folha.texto(resumo.veiculos)
        folha.texto(resumo.carga)
        folha.texto(resumo.equipe)
        folha.espaco(12f)
        linhasResultado(cenario.parametros, cenario.resultado).forEach {
            folha.linha(it.rotulo, Numeros.reais(it.valor), it.destaque)
        }
        folha.espaco(12f)
        folha.texto(resumo.indicadores)
        if (cenario.resultado.alertas.isNotEmpty()) {
            folha.espaco(8f)
            folha.texto("Alertas:", negrito = true)
            cenario.resultado.alertas.forEach { folha.texto("• $it") }
        }
    }
    folha.espaco(12f)
    folha.texto(ResumoTexto.RODAPE, tamanho = 9f)
}

// A4 em pontos (1/72 pol.)
const val LARGURA = 595f
const val ALTURA = 842f
private const val MARGEM = 43f
private const val ALTURA_LINHA = 20f

/** Escreve de cima para baixo e abre outra página quando a atual acaba. */
private class Folha(private val abrirPagina: (Int) -> Canvas) {
    private var numero = 1
    private var tela = abrirPagina(numero)
    private var y = MARGEM
    private val borda = Paint().apply {
        color = Color.LTGRAY
        strokeWidth = 0.5f
    }

    fun texto(texto: String, tamanho: Float = 11f, negrito: Boolean = false) {
        val bloco = StaticLayout.Builder
            .obtain(texto, 0, texto.length, pincel(tamanho, negrito), (LARGURA - 2 * MARGEM).toInt())
            .setAlignment(Layout.Alignment.ALIGN_NORMAL)
            .build()
        garantir(bloco.height + 3f)
        tela.withTranslation(MARGEM, y) { bloco.draw(this) }
        y += bloco.height + 3f
    }

    fun linha(rotulo: String, valor: String, negrito: Boolean) {
        garantir(ALTURA_LINHA)
        val pincel = pincel(11f, negrito)
        val base = y + 14f
        tela.drawText(rotulo, MARGEM + 6f, base, pincel)
        tela.drawText(valor, LARGURA - MARGEM - 6f - pincel.measureText(valor), base, pincel)
        y += ALTURA_LINHA
        tela.drawLine(MARGEM, y, LARGURA - MARGEM, y, borda)
    }

    fun espaco(altura: Float) {
        y += altura
    }

    private fun garantir(altura: Float) {
        if (y + altura <= ALTURA - MARGEM) return
        tela = abrirPagina(++numero)
        y = MARGEM
    }

    private fun pincel(tamanho: Float, negrito: Boolean) = TextPaint(Paint.ANTI_ALIAS_FLAG).apply {
        color = Color.BLACK
        textSize = tamanho
        typeface = if (negrito) Typeface.DEFAULT_BOLD else Typeface.DEFAULT
    }
}

/** Abre a impressão do Android com um PDF pronto (RF-42). */
fun imprimirPdf(activity: Activity, nome: String, pdf: ByteArray) {
    val adaptador = object : PrintDocumentAdapter() {
        override fun onLayout(
            antigos: PrintAttributes?, novos: PrintAttributes?, cancelamento: CancellationSignal?,
            retorno: LayoutResultCallback, extras: Bundle?,
        ) {
            if (cancelamento?.isCanceled == true) return retorno.onLayoutCancelled()
            val info = PrintDocumentInfo.Builder(nome).setContentType(PrintDocumentInfo.CONTENT_TYPE_DOCUMENT).build()
            retorno.onLayoutFinished(info, false)
        }

        override fun onWrite(
            paginas: Array<out PageRange>?, destino: ParcelFileDescriptor, cancelamento: CancellationSignal?,
            retorno: WriteResultCallback,
        ) {
            try {
                ParcelFileDescriptor.AutoCloseOutputStream(destino).use { it.write(pdf) }
                retorno.onWriteFinished(arrayOf(PageRange.ALL_PAGES))
            } catch (e: IOException) {
                retorno.onWriteFailed(e.message)
            }
        }
    }
    activity.getSystemService(PrintManager::class.java)
        .print(nome, adaptador, PrintAttributes.Builder().setMediaSize(PrintAttributes.MediaSize.ISO_A4).build())
}
