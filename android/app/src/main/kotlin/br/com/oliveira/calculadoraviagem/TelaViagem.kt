package br.com.oliveira.calculadoraviagem

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.navigationBarsPadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.selection.toggleable
import androidx.compose.material3.Checkbox
import androidx.compose.material3.DropdownMenu
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.LinearProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.SnackbarHostState
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.semantics.Role
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardCapitalization
import androidx.compose.ui.unit.dp
import br.com.oliveira.calculadoraviagem.core.Campo
import br.com.oliveira.calculadoraviagem.core.GoogleRotas
import br.com.oliveira.calculadoraviagem.core.Numeros
import br.com.oliveira.calculadoraviagem.core.TipoFalhaRota
import br.com.oliveira.calculadoraviagem.core.TipoViagem
import br.com.oliveira.calculadoraviagem.core.Veiculo

@Composable
fun TelaViagem(vm: ViagemViewModel, avisos: SnackbarHostState) {
    var menu by remember { mutableStateOf(false) }
    var confirmarNova by remember { mutableStateOf(false) }

    Pagina(
        titulo = "Custos de Viagem",
        avisos = avisos,
        acoes = {
            TextButton(onClick = { confirmarNova = true }) { Text("Nova") }
            Box {
                BotaoIcone(R.drawable.ic_menu, "Mais opções") { menu = true }
                DropdownMenu(expanded = menu, onDismissRequest = { menu = false }) {
                    DropdownMenuItem(text = { Text("Veículos") }, onClick = {
                        menu = false
                        vm.abrir(Tela.Veiculos)
                    })
                    DropdownMenuItem(text = { Text("Configurações") }, onClick = {
                        menu = false
                        vm.abrir(Tela.Configuracoes)
                    })
                }
            }
        },
        barraInferior = { BarraResultado(vm) },
    ) {
        SecaoRota(vm)
        SecaoVeiculos(vm)
        SecaoEquipe(vm)
        SecaoExtras(vm)
        Nota("* obrigatório")
    }

    if (confirmarNova) {
        Confirmacao("Nova estimativa?", "Os campos preenchidos serão apagados.", "Nova", vm::nova) { confirmarNova = false }
    }
}

/** Total sempre visível; toque para ver o detalhe ou o que falta. */
@Composable
private fun BarraResultado(vm: ViagemViewModel) {
    val resultado = vm.avaliacao.resultado
    Surface(
        Modifier.fillMaxWidth().clickable(onClickLabel = "Ver detalhes", role = Role.Button) { vm.abrir(Tela.Resultado) },
        color = MaterialTheme.colorScheme.primaryContainer,
        contentColor = MaterialTheme.colorScheme.onPrimaryContainer,
    ) {
        Row(
            Modifier.navigationBarsPadding().padding(horizontal = 16.dp, vertical = 12.dp),
            horizontalArrangement = Arrangement.spacedBy(12.dp),
            verticalAlignment = Alignment.CenterVertically,
        ) {
            if (resultado == null) {
                Text(
                    Numeros.plural(vm.avaliacao.erros.size, "campo a preencher", "campos a preencher"),
                    Modifier.weight(1f),
                    style = MaterialTheme.typography.titleMedium,
                )
                Text("Ver quais", fontWeight = FontWeight.SemiBold)
            } else {
                Total("Custo total", Numeros.reais(resultado.total), Modifier.weight(1f))
                Total("Preço ao cliente", Numeros.reais(resultado.precoSugeridoCliente), Modifier.weight(1f))
                if (!telaEstreita()) Text("Detalhes", fontWeight = FontWeight.SemiBold)
            }
        }
    }
}

@Composable
private fun Total(rotulo: String, valor: String, modifier: Modifier) = Column(modifier) {
    Text(rotulo, style = MaterialTheme.typography.labelMedium, maxLines = 1)
    Text(valor, style = MaterialTheme.typography.titleMedium, fontWeight = FontWeight.Bold, maxLines = 1)
}

/** Campo numérico da estimativa, ligado ao formulário e aos erros. */
@Composable
private fun Numero(
    vm: ViagemViewModel, campo: Campo, rotulo: String, unidade: String,
    modifier: Modifier = Modifier, ajuda: String? = null,
) {
    val texto = vm.form[campo]
    CampoNumero(
        rotulo = rotulo,
        valor = texto,
        aoMudar = { vm.mudarCampo(campo, it) },
        modifier = modifier,
        unidade = unidade,
        erro = vm.avaliacao.erros[campo]?.takeIf { texto.isNotBlank() || vm.mostrarFaltantes },
        ajuda = ajuda,
        inteiro = campo.inteiro,
    )
}

@Composable
private fun SecaoRota(vm: ViagemViewModel) = Secao("Viagem e rota") {
    Opcoes(TipoViagem.entries, vm.form.tipo, { it.nome }, vm::mudarTipo)
    CampoTexto("Descrição", vm.form.descricao, vm::mudarDescricao)
    CampoEndereco(vm, Ponta.Origem)
    CampoEndereco(vm, Ponta.Destino)

    if (vm.calculandoRota) {
        LinearProgressIndicator(Modifier.fillMaxWidth())
        Nota("Calculando a rota…")
    }
    vm.infoRota?.let { Nota(it) }
    val falha = vm.falhaRota ?: TipoFalhaRota.SemChave.mensagem.takeIf { !vm.rotaAutomatica }
    falha?.let { Nota(it, cor = if (vm.falhaRota != null) MaterialTheme.colorScheme.error else MaterialTheme.colorScheme.onSurfaceVariant) }

    val contexto = LocalContext.current
    val temEnderecos = vm.form.origem.texto.isNotBlank() && vm.form.destino.texto.isNotBlank()
    if (vm.falhaRota != null && vm.form.origem.placeId != null && vm.form.destino.placeId != null) {
        TextButton(onClick = vm::calcularRota) { Text("Tentar de novo") }
    }
    OutlinedButton(
        onClick = { contexto.abrirLink(GoogleRotas.urlMaps(vm.form.origem, vm.form.destino)) },
        enabled = temEnderecos,
    ) { Text("Ver rota no Google Maps") }

    Dupla {
        Numero(vm, Campo.DistanciaIda, "Distância de ida *", "km", Modifier.weight(1f))
        Numero(vm, Campo.KmExtras, "Km extras", "km", Modifier.weight(1f))
    }
    Nota("Sempre ida e volta (volta = ida).")
}

@Composable
private fun CampoEndereco(vm: ViagemViewModel, ponta: Ponta) {
    CampoTexto(
        ponta.rotulo, vm.endereco(ponta).texto, { vm.mudarEndereco(ponta, it) },
        maiusculas = KeyboardCapitalization.Words,
    )
    val lista = vm.sugestoes[ponta].orEmpty()
    if (lista.isNotEmpty()) {
        Surface(tonalElevation = 2.dp, shape = MaterialTheme.shapes.small, color = MaterialTheme.colorScheme.primaryContainer) {
            Column {
                lista.forEachIndexed { i, s ->
                    if (i > 0) HorizontalDivider()
                    Text(
                        s.texto,
                        Modifier.fillMaxWidth().clickable { vm.escolherSugestao(ponta, s) }.padding(horizontal = 16.dp, vertical = 14.dp),
                    )
                }
            }
        }
    }
}

@Composable
private fun SecaoVeiculos(vm: ViagemViewModel) = Secao("Veículos e carga") {
    val frota = vm.config.veiculos.filter { it.ativo }
    if (frota.isEmpty()) Nota("Nenhum veículo cadastrado.")
    frota.forEach { v -> LinhaVeiculo(v, v.id in vm.form.veiculos) { vm.alternarVeiculo(v.id) } }

    vm.avaliacao.erros[Campo.Veiculos]
        ?.takeIf { vm.form.veiculos.isNotEmpty() || vm.mostrarFaltantes }
        ?.let { Nota(it, cor = MaterialTheme.colorScheme.error) }
    TextButton(onClick = { vm.editarVeiculo(null) }) { Text("+ Cadastrar veículo") }

    vm.avaliacao.parametros.veiculos.map { it.combustivel }.distinct().sorted().forEach { c ->
        Numero(vm, Campo.preco(c), "Preço: ${c.nome} *", "R$/L")
    }
    Dupla {
        Numero(vm, Campo.CargaIda, "Carga na ida", "%", Modifier.weight(1f))
        Numero(vm, Campo.CargaVolta, "Carga na volta", "%", Modifier.weight(1f))
    }
    val carga = vm.avaliacao.resultado?.let { " Na ida: ${Numeros.texto(it.cargaIdaKg, 0)} kg." }.orEmpty()
    Nota("Em % da capacidade do fabricante.$carga")
}

@Composable
private fun LinhaVeiculo(v: Veiculo, marcado: Boolean, aoAlternar: () -> Unit) {
    Row(
        Modifier.fillMaxWidth().toggleable(value = marcado, role = Role.Checkbox, onValueChange = { aoAlternar() }).padding(vertical = 6.dp),
        horizontalArrangement = Arrangement.spacedBy(12.dp),
        verticalAlignment = Alignment.CenterVertically,
    ) {
        Checkbox(checked = marcado, onCheckedChange = null)
        Column {
            Text(v.nome)
            Nota(v.descricaoCurta())
        }
    }
}

fun Veiculo.descricaoCurta(): String = listOfNotNull(
    categoria.nome, combustivel.nome, "${Numeros.paraEdicao(kmPorLitroVazio)} km/L",
    placa.ifEmpty { null }, "a conferir".takeIf { aConferir },
).joinToString(" · ")

@Composable
private fun SecaoEquipe(vm: ViagemViewModel) = Secao("Equipe e estadia") {
    Dupla {
        Numero(vm, Campo.Funcionarios, "Funcionários *", "", Modifier.weight(1f))
        Numero(vm, Campo.Dias, "Dias *", "", Modifier.weight(1f))
    }
    Numero(vm, Campo.Noites, "Noites", "", ajuda = "Vazio = dias − 1")
    Opcoes(listOf(true, false), vm.form.quartoCompartilhado, { if (it) "Quarto compartilhado" else "Individual" }, vm::mudarQuarto)
    if (vm.form.quartoCompartilhado) Numero(vm, Campo.PessoasPorQuarto, "Pessoas por quarto", "")
    Numero(vm, Campo.DiariaHotel, "Diária do hotel", "R$/quarto", ajuda = "Obrigatória se houver noite")
    Numero(vm, Campo.Alimentacao, "Alimentação *", "R$/pessoa/dia", ajuda = "Pode ser 0")
    Dupla {
        Numero(vm, Campo.HorasExtras, "Horas extras", "h", Modifier.weight(1f), ajuda = "Por funcionário")
        Numero(vm, Campo.ValorHoraExtra, "Valor", "R$/h", Modifier.weight(1f))
    }
}

@Composable
private fun SecaoExtras(vm: ViagemViewModel) = Secao("Extras e margens") {
    Numero(vm, Campo.Pedagio, "Pedágio na ida", "R$",
        ajuda = "Tarifa de carro. A volta e o multiplicador do veículo entram no cálculo.")
    Dupla {
        Numero(vm, Campo.Estacionamento, "Estacionamento", "R$", Modifier.weight(1f))
        Numero(vm, Campo.Outros, "Outros", "R$", Modifier.weight(1f))
    }
    Dupla {
        Numero(vm, Campo.Contingencia, "Contingência", "%", Modifier.weight(1f))
        Numero(vm, Campo.MargemLucro, "Lucro", "%", Modifier.weight(1f))
    }
}
