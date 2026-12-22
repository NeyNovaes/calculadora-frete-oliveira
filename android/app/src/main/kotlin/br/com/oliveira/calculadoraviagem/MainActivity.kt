package br.com.oliveira.calculadoraviagem

import android.content.ActivityNotFoundException
import android.content.ClipData
import android.content.ClipboardManager
import android.content.Context
import android.content.Intent
import android.os.Build
import android.os.Bundle
import android.widget.Toast
import androidx.activity.ComponentActivity
import androidx.activity.compose.BackHandler
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.activity.viewModels
import androidx.compose.material3.SnackbarHostState
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.remember
import androidx.compose.runtime.saveable.rememberSaveableStateHolder
import androidx.core.content.FileProvider
import androidx.core.net.toUri
import java.io.File

class MainActivity : ComponentActivity() {
    private val vm: ViagemViewModel by viewModels()

    override fun onCreate(savedInstanceState: Bundle?) {
        enableEdgeToEdge()
        super.onCreate(savedInstanceState)
        setContent {
            Tema {
                val avisos = remember { SnackbarHostState() }
                LaunchedEffect(vm) { vm.mensagens.collect { avisos.showSnackbar(it) } }
                BackHandler(enabled = vm.tela != Tela.Viagem) { vm.voltar() }
                // Guarda a rolagem de cada tela ao ir e voltar
                rememberSaveableStateHolder().SaveableStateProvider(vm.tela) {
                    when (vm.tela) {
                        Tela.Viagem -> TelaViagem(vm, avisos)
                        Tela.Resultado -> TelaResultado(vm, avisos)
                        Tela.Comparacao -> TelaComparacao(vm, avisos)
                        Tela.Veiculos -> TelaVeiculos(vm, avisos)
                        Tela.EditarVeiculo -> TelaEditarVeiculo(vm, avisos)
                        Tela.Configuracoes -> TelaConfiguracoes(vm, avisos)
                    }
                }
            }
        }
    }

    override fun onStop() {
        super.onStop()
        vm.guardarPrecos()
    }
}

fun Context.avisoRapido(texto: String) = Toast.makeText(this, texto, Toast.LENGTH_LONG).show()

/** Abre o Maps, o WhatsApp ou o navegador, conforme o que houver no aparelho. */
fun Context.abrirLink(url: String) = try {
    startActivity(Intent(Intent.ACTION_VIEW, url.toUri()))
} catch (_: ActivityNotFoundException) {
    avisoRapido("Nenhum aplicativo encontrado para abrir o link.")
}

fun Context.copiar(texto: String) {
    getSystemService(ClipboardManager::class.java).setPrimaryClip(ClipData.newPlainText("Estimativa de viagem", texto))
    // A partir do Android 13 o próprio sistema avisa
    if (Build.VERSION.SDK_INT < Build.VERSION_CODES.TIRAMISU) avisoRapido("Resumo copiado.")
}

fun Context.compartilharPdf(nome: String, conteudo: ByteArray) {
    val pasta = File(cacheDir, "pdf")
    pasta.deleteRecursively() // só o último PDF fica no cache
    pasta.mkdirs()
    val arquivo = File(pasta, nome).apply { writeBytes(conteudo) }
    val uri = FileProvider.getUriForFile(this, "$packageName.arquivos", arquivo)
    val envio = Intent(Intent.ACTION_SEND)
        .setType("application/pdf")
        .putExtra(Intent.EXTRA_STREAM, uri)
        .addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
    // O seletor só repassa a permissão de leitura se o arquivo estiver no ClipData
    envio.clipData = ClipData.newRawUri(nome, uri)
    startActivity(Intent.createChooser(envio, "Compartilhar PDF"))
}
