package br.com.oliveira.calculadoraviagem

import androidx.activity.compose.LocalActivity
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.ExperimentalLayoutApi
import androidx.compose.foundation.layout.FlowRow
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.Button
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.SnackbarHostState
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import br.com.oliveira.calculadoraviagem.core.Cenario
import br.com.oliveira.calculadoraviagem.core.GoogleRotas
import br.com.oliveira.calculadoraviagem.core.Numeros
import br.com.oliveira.calculadoraviagem.core.ResumoTexto
import br.com.oliveira.calculadoraviagem.core.comparar
import br.com.oliveira.calculadoraviagem.core.linhasResultado
import br.com.oliveira.calculadoraviagem.core.maisBarato
import java.time.LocalDateTime
import java.time.format.DateTimeFormatter

@Composable
fun TelaResultado(vm: ViagemViewModel, avisos: SnackbarHostState) = Pagina("Resultado", avisos, aoVoltar = vm::voltar) {
    val cenario = vm.cenarioAtual()
    if (cenario == null) {
        Secao("Falta preencher") {
            vm.avaliacao.pendencias.forEach { Text("• $it") }
            Button(onClick = vm::voltar) { Text("Voltar à estimativa") }
        }
        return@Pagina
    }

    val r = cenario.resultado
    r.alertas.forEach { Alerta(it) }
    Secao("Custos") {
        Nota(
            "${Numeros.texto(r.distanciaTotalKm, 1)} km ida e volta · ${Numeros.texto(r.litros, 1)} L · " +
                "${Numeros.plural(r.noites, "noite", "noites")} · ${Numeros.plural(r.quartos, "quarto", "quartos")}",
        )
        linhasResultado(cenario.parametros, r).forEach { LinhaValor(it.rotulo, Numeros.reais(it.valor), it.destaque) }
        HorizontalDivider(color = MaterialTheme.colorScheme.outlineVariant)
        LinhaValor("Por km", Numeros.reais(r.custoPorKm))
        LinhaValor("Por funcionário", Numeros.reais(r.custoPorFuncionario))
        LinhaValor("Por dia", Numeros.reais(r.custoPorDia))
        Nota(ResumoTexto.RODAPE)
    }
    SecaoEnviar(vm, cenario)
    Secao("Comparar cenários") {
        val a = vm.cenarioA
        if (a == null) {
            Nota("Guarde esta estimativa como A, altere os campos e compare as duas.")
            OutlinedButton(onClick = vm::guardarCenarioA) { Text("Guardar como A") }
        } else {
            Nota("A guardado: ${Numeros.reais(a.resultado.total)}. Volte, altere a estimativa e compare.")
            Button(onClick = { vm.abrir(Tela.Comparacao) }) { Text("Comparar com A") }
            TextButton(onClick = vm::guardarCenarioA) { Text("Trocar A pelo atual") }
        }
    }
}

@Composable
private fun LinhaValor(rotulo: String, valor: String, destaque: Boolean = false) {
    val estilo = if (destaque) MaterialTheme.typography.titleMedium else MaterialTheme.typography.bodyLarge
    val cor = if (destaque) MaterialTheme.colorScheme.primary else MaterialTheme.colorScheme.onSurface
    val peso = if (destaque) FontWeight.Bold else FontWeight.Normal
    Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween) {
        Text(rotulo, Modifier.weight(1f), style = estilo, color = cor, fontWeight = peso)
        Text(valor, style = estilo, color = cor, fontWeight = peso)
    }
}

@OptIn(ExperimentalLayoutApi::class)
@Composable
private fun SecaoEnviar(vm: ViagemViewModel, cenario: Cenario) = Secao("Enviar") {
    val contexto = LocalContext.current
    val activity = LocalActivity.current
    var paraCliente by rememberSaveable { mutableStateOf(true) }

    fun texto() = vm.resumo(cenario).let { if (paraCliente) it.cliente() else it.completo() }
    fun pdf() = gerarPdf(cenario, vm.resumo(cenario), paraCliente)
    val salvar = rememberLauncherForActivityResult(ActivityResultContracts.CreateDocument("application/pdf")) { uri ->
        if (uri != null) vm.gravarEm(uri, pdf(), "PDF salvo.")
    }

    Opcoes(listOf(true, false), paraCliente, { if (it) "Para o cliente" else "Completo (interno)" }) { paraCliente = it }
    Nota(
        if (paraCliente) "Só a rota e o preço ao cliente, sem custos internos nem lucro."
        else "Mostra todos os custos e o lucro. Não envie ao cliente.",
    )
    FlowRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
        Button(onClick = { contexto.abrirLink(GoogleRotas.urlWhatsApp(texto())) }) { Text("WhatsApp") }
        OutlinedButton(onClick = { contexto.compartilharPdf(nomePdf(vm), pdf()) }) { Text("Compartilhar PDF") }
        OutlinedButton(onClick = { salvar.launch(nomePdf(vm)) }) { Text("Salvar PDF") }
        OutlinedButton(onClick = { contexto.copiar(texto()) }) { Text("Copiar texto") }
        if (activity != null) {
            OutlinedButton(onClick = { imprimirPdf(activity, nomePdf(vm), pdf()) }) { Text("Imprimir") }
        }
    }
}

private fun nomePdf(vm: ViagemViewModel): String {
    val destino = vm.form.destino.texto.filter { it.isLetterOrDigit() || it == ' ' || it == '-' }
        .trim().replace(Regex(" +"), "-").take(60).ifEmpty { "Destino" }
    return "Estimativa-${LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd-HHmm"))}-$destino.pdf"
}

@Composable
fun TelaComparacao(vm: ViagemViewModel, avisos: SnackbarHostState) = Pagina("Comparação", avisos, aoVoltar = vm::voltar) {
    val a = vm.cenarioA
    val b = vm.cenarioAtual()
    if (a == null || b == null) {
        Text("Não há dois cenários para comparar.")
        return@Pagina
    }
    Secao(maisBarato(a, b)) {
        LinhaComparacao("", "A (guardado)", "B (atual)", "B − A", titulo = true)
        comparar(a, b).forEach {
            HorizontalDivider(color = MaterialTheme.colorScheme.outlineVariant)
            val sinal = if (it.valor.signum() > 0) "+" else ""
            LinhaComparacao(it.rotulo, Numeros.texto(it.a, 2), Numeros.texto(it.b, 2), sinal + Numeros.texto(it.valor, 2), it.destaque)
        }
        Nota("Valores em R$.")
    }
    OutlinedButton(onClick = vm::limparComparacao) { Text("Limpar comparação") }
}

/** Rótulo em cima e os três valores embaixo: cabe em telas estreitas e com letra grande. */
@Composable
private fun LinhaComparacao(rotulo: String, a: String, b: String, diferenca: String, titulo: Boolean = false) {
    val peso = if (titulo) FontWeight.Bold else FontWeight.Normal
    if (rotulo.isNotEmpty()) Text(rotulo, fontWeight = peso, style = MaterialTheme.typography.bodyMedium)
    Row(Modifier.fillMaxWidth().padding(bottom = 2.dp), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
        listOf(a, b, diferenca).forEach {
            Text(it, Modifier.weight(1f), textAlign = TextAlign.End, fontWeight = peso, style = MaterialTheme.typography.bodyMedium)
        }
    }
}
