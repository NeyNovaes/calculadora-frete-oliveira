package br.com.oliveira.calculadoraviagem

import androidx.annotation.DrawableRes
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.isSystemInDarkTheme
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.foundation.layout.ExperimentalLayoutApi
import androidx.compose.foundation.layout.FlowRow
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.RowScope
import androidx.compose.foundation.layout.consumeWindowInsets
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.imePadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.widthIn
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.FilterChip
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Scaffold
import androidx.compose.material3.SnackbarHost
import androidx.compose.material3.SnackbarHostState
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.material3.TopAppBar
import androidx.compose.material3.darkColorScheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalDensity
import androidx.compose.ui.platform.LocalWindowInfo
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.semantics.heading
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.ImeAction
import androidx.compose.ui.text.input.KeyboardCapitalization
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp

// Mesma paleta do programa de Windows (Recursos/Estilos.xaml)
private val Claro = lightColorScheme(
    primary = Color(0xFF1F5FAF), onPrimary = Color.White,
    primaryContainer = Color(0xFFE8F0FB), onPrimaryContainer = Color(0xFF123B70),
    secondaryContainer = Color(0xFFD5E3F7), onSecondaryContainer = Color(0xFF123B70),
    tertiaryContainer = Color(0xFFFFF4D6), onTertiaryContainer = Color(0xFF7A4F00),
    background = Color(0xFFF4F6F9), onBackground = Color(0xFF1E2430),
    surface = Color(0xFFF4F6F9), onSurface = Color(0xFF1E2430),
    surfaceContainerLowest = Color.White, onSurfaceVariant = Color(0xFF5A6474),
    outline = Color(0xFF7C8696), outlineVariant = Color(0xFFD6DBE3), error = Color(0xFFC62828),
)

private val Escuro = darkColorScheme(
    primary = Color(0xFF9CC3FA), onPrimary = Color(0xFF0B2F5C),
    primaryContainer = Color(0xFF1B3A63), onPrimaryContainer = Color(0xFFDCE9FC),
    secondaryContainer = Color(0xFF2A4468), onSecondaryContainer = Color(0xFFDCE9FC),
    tertiaryContainer = Color(0xFF4A3A10), onTertiaryContainer = Color(0xFFFFE3A3),
    background = Color(0xFF12161D), onBackground = Color(0xFFE4E8EF),
    surface = Color(0xFF12161D), onSurface = Color(0xFFE4E8EF),
    surfaceContainerLowest = Color(0xFF1B212B), onSurfaceVariant = Color(0xFFA9B3C3),
    outline = Color(0xFF7C8696), outlineVariant = Color(0xFF333C4A), error = Color(0xFFFFB4AB),
)

@Composable
fun Tema(conteudo: @Composable () -> Unit) =
    MaterialTheme(colorScheme = if (isSystemInDarkTheme()) Escuro else Claro, content = conteudo)

/** Estrutura comum das telas: barra no topo, conteúdo rolável e, se houver, barra fixa embaixo. */
@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun Pagina(
    titulo: String,
    avisos: SnackbarHostState,
    aoVoltar: (() -> Unit)? = null,
    acoes: @Composable RowScope.() -> Unit = {},
    barraInferior: @Composable () -> Unit = {},
    conteudo: @Composable ColumnScope.() -> Unit,
) {
    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text(titulo, fontWeight = FontWeight.SemiBold) },
                navigationIcon = { if (aoVoltar != null) BotaoIcone(R.drawable.ic_voltar, "Voltar", aoVoltar) },
                actions = acoes,
            )
        },
        bottomBar = barraInferior,
        snackbarHost = { SnackbarHost(avisos) },
    ) { margens ->
        Box(
            Modifier.fillMaxSize().padding(margens).consumeWindowInsets(margens).imePadding(),
            contentAlignment = Alignment.TopCenter,
        ) {
            Column(
                Modifier.widthIn(max = 640.dp).fillMaxWidth().verticalScroll(rememberScrollState())
                    .padding(PaddingValues(start = 16.dp, end = 16.dp, top = 4.dp, bottom = 24.dp)),
                verticalArrangement = Arrangement.spacedBy(12.dp),
                content = conteudo,
            )
        }
    }
}

@Composable
fun BotaoIcone(@DrawableRes icone: Int, descricao: String, aoTocar: () -> Unit) =
    IconButton(onClick = aoTocar) { Icon(painterResource(icone), contentDescription = descricao) }

@Composable
fun Secao(titulo: String, conteudo: @Composable ColumnScope.() -> Unit) {
    Card(
        Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surfaceContainerLowest),
        border = BorderStroke(1.dp, MaterialTheme.colorScheme.outlineVariant),
    ) {
        Column(Modifier.padding(16.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
            Text(
                titulo,
                Modifier.semantics { heading() },
                style = MaterialTheme.typography.titleMedium,
                color = MaterialTheme.colorScheme.primary,
            )
            conteudo()
        }
    }
}

@Composable
fun Nota(texto: String, modifier: Modifier = Modifier, cor: Color = MaterialTheme.colorScheme.onSurfaceVariant) =
    Text(texto, modifier, style = MaterialTheme.typography.bodySmall, color = cor)

/** Quadro amarelo de aviso, como no programa de Windows. */
@Composable
fun Alerta(texto: String) {
    Card(
        Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.tertiaryContainer,
            contentColor = MaterialTheme.colorScheme.onTertiaryContainer,
        ),
    ) { Text(texto, Modifier.padding(12.dp), style = MaterialTheme.typography.bodyMedium) }
}

/** Tela estreita para o tamanho de letra escolhido no aparelho. */
@Composable
fun telaEstreita(): Boolean {
    val largura = LocalWindowInfo.current.containerSize.width
    return with(LocalDensity.current) { largura.toDp().value / fontScale < 340 }
}

/** Dois campos lado a lado, ou um embaixo do outro quando não cabem. */
@OptIn(ExperimentalLayoutApi::class)
@Composable
fun Dupla(conteudo: @Composable RowScope.() -> Unit) = FlowRow(
    Modifier.fillMaxWidth(),
    horizontalArrangement = Arrangement.spacedBy(12.dp),
    verticalArrangement = Arrangement.spacedBy(10.dp),
    maxItemsInEachRow = if (telaEstreita()) 1 else 2,
    content = { conteudo() },
)

@Composable
fun CampoTexto(
    rotulo: String,
    valor: String,
    aoMudar: (String) -> Unit,
    modifier: Modifier = Modifier,
    erro: String? = null,
    ajuda: String? = null,
    maiusculas: KeyboardCapitalization = KeyboardCapitalization.Sentences,
) = OutlinedTextField(
    value = valor,
    onValueChange = aoMudar,
    modifier = modifier.fillMaxWidth(),
    label = { Text(rotulo) },
    supportingText = (erro ?: ajuda)?.let { { Text(it) } },
    isError = erro != null,
    singleLine = true,
    keyboardOptions = KeyboardOptions(capitalization = maiusculas, imeAction = ImeAction.Next),
)

@Composable
fun CampoNumero(
    rotulo: String,
    valor: String,
    aoMudar: (String) -> Unit,
    modifier: Modifier = Modifier,
    unidade: String = "",
    erro: String? = null,
    ajuda: String? = null,
    inteiro: Boolean = false,
) = OutlinedTextField(
    value = valor,
    onValueChange = aoMudar,
    modifier = modifier.fillMaxWidth(),
    label = { Text(rotulo, maxLines = 1) },
    suffix = if (unidade.isEmpty()) null else ({ Text(unidade) }),
    supportingText = (erro ?: ajuda)?.let { { Text(it) } },
    isError = erro != null,
    singleLine = true,
    keyboardOptions = KeyboardOptions(
        keyboardType = if (inteiro) KeyboardType.Number else KeyboardType.Decimal,
        imeAction = ImeAction.Next,
    ),
)

/** Escolha única em botões, no lugar das listas suspensas do Windows. */
@OptIn(ExperimentalLayoutApi::class)
@Composable
fun <T> Opcoes(itens: List<T>, escolhido: T, nome: (T) -> String, aoEscolher: (T) -> Unit) {
    FlowRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
        itens.forEach { item ->
            FilterChip(selected = item == escolhido, onClick = { aoEscolher(item) }, label = { Text(nome(item)) })
        }
    }
}

@Composable
fun Confirmacao(titulo: String, texto: String, confirmar: String, aoConfirmar: () -> Unit, aoFechar: () -> Unit) =
    AlertDialog(
        onDismissRequest = aoFechar,
        title = { Text(titulo) },
        text = { Text(texto) },
        confirmButton = {
            TextButton(onClick = {
                aoFechar()
                aoConfirmar()
            }) { Text(confirmar) }
        },
        dismissButton = { TextButton(onClick = aoFechar) { Text("Cancelar") } },
    )
