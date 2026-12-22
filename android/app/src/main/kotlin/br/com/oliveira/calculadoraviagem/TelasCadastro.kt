package br.com.oliveira.calculadoraviagem

import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.Button
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.SnackbarHostState
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.input.KeyboardCapitalization
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import br.com.oliveira.calculadoraviagem.core.CampoConfig
import br.com.oliveira.calculadoraviagem.core.CampoVeiculo
import br.com.oliveira.calculadoraviagem.core.CategoriaVeiculo
import br.com.oliveira.calculadoraviagem.core.Combustivel
import br.com.oliveira.calculadoraviagem.core.Configuracao
import br.com.oliveira.calculadoraviagem.core.Numeros
import br.com.oliveira.calculadoraviagem.core.Veiculo

private const val URL_CHAVE = "https://console.cloud.google.com/google/maps-apis/credentials"

@Composable
fun TelaVeiculos(vm: ViagemViewModel, avisos: SnackbarHostState) {
    var excluir by remember { mutableStateOf<Veiculo?>(null) }
    Pagina(
        "Veículos", avisos, aoVoltar = vm::voltar,
        acoes = { TextButton(onClick = { vm.editarVeiculo(null) }) { Text("+ Novo") } },
    ) {
        if (vm.config.veiculos.isEmpty()) Text("Nenhum veículo cadastrado.")
        vm.config.veiculos.sortedBy { it.nome.lowercase() }.forEach { v ->
            Secao(v.nome) {
                Nota(v.descricaoCurta())
                Nota("Carga máxima: ${Numeros.texto(v.capacidadeCargaKg, 0)} kg · ${Numeros.plural(v.lugares, "lugar", "lugares")}")
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    OutlinedButton(onClick = { vm.editarVeiculo(v) }) { Text("Editar") }
                    TextButton(onClick = { excluir = v }) { Text("Excluir") }
                }
            }
        }
    }
    excluir?.let { v ->
        Confirmacao("Excluir veículo?", "${v.nome} será removido do cadastro.", "Excluir", { vm.excluirVeiculo(v) }) { excluir = null }
    }
}

@Composable
fun TelaEditarVeiculo(vm: ViagemViewModel, avisos: SnackbarHostState) {
    val f = vm.formVeiculo

    @Composable
    fun numero(campo: CampoVeiculo, rotulo: String, unidade: String, ajuda: String? = null, inteiro: Boolean = false) = CampoNumero(
        rotulo, f[campo], { vm.mudarVeiculo(vm.formVeiculo.com(campo, it)) },
        unidade = unidade, erro = vm.errosVeiculo[campo], ajuda = ajuda, inteiro = inteiro,
    )

    Pagina(
        if (f.id == null) "Cadastrar veículo" else "Editar veículo", avisos, aoVoltar = vm::voltar,
        acoes = { TextButton(onClick = vm::salvarVeiculo) { Text("Salvar") } },
    ) {
        if (f.aConferir) Alerta("Valores estimados. Confira os dados e salve para tirar este aviso.")
        Secao("Identificação") {
            CampoTexto("Nome ou modelo *", f.nome, { vm.mudarVeiculo(vm.formVeiculo.copy(nome = it)) }, erro = vm.errosVeiculo[CampoVeiculo.Nome])
            CampoTexto("Placa", f.placa, { vm.mudarVeiculo(vm.formVeiculo.copy(placa = it)) }, maiusculas = KeyboardCapitalization.Characters)
            Opcoes(CategoriaVeiculo.entries, f.categoria, { it.nome }) { vm.mudarVeiculo(vm.formVeiculo.comCategoria(it)) }
            Opcoes(Combustivel.entries, f.combustivel, { it.nome.replaceFirstChar(Char::uppercase) }) {
                vm.mudarVeiculo(vm.formVeiculo.copy(combustivel = it))
            }
        }
        Secao("Consumo e carga") {
            numero(CampoVeiculo.KmPorLitro, "Consumo vazio *", "km/L", "Quantos km faz com 1 litro, sem carga, em estrada")
            numero(CampoVeiculo.Capacidade, "Carga máxima do fabricante *", "kg")
            numero(CampoVeiculo.Lugares, "Lugares *", "", inteiro = true)
        }
        Secao("Sugeridos pela categoria") {
            numero(CampoVeiculo.Perda, "Perda com carga máxima", "%", "Quanto o km/L cai com o veículo cheio")
            numero(CampoVeiculo.Desgaste, "Desgaste", "R$/km", "Pneus, óleo, manutenção e depreciação")
            numero(CampoVeiculo.Multiplicador, "Multiplicador de pedágio", "×", "Carro 1, caminhão de 2 eixos 2, de 3 eixos 3")
        }
        Button(onClick = vm::salvarVeiculo, Modifier.fillMaxWidth()) { Text("Salvar") }
    }
}

@Composable
fun TelaConfiguracoes(vm: ViagemViewModel, avisos: SnackbarHostState) {
    val contexto = LocalContext.current
    var importar by remember { mutableStateOf<Configuracao?>(null) }
    var removerChave by remember { mutableStateOf(false) }
    val abrirBackup = rememberLauncherForActivityResult(ActivityResultContracts.OpenDocument()) { uri ->
        if (uri != null) vm.lerBackup(uri) { importar = it }
    }
    val salvarBackup = rememberLauncherForActivityResult(ActivityResultContracts.CreateDocument("application/json")) { uri ->
        if (uri != null) vm.exportarBackup(uri)
    }

    @Composable
    fun numero(campo: CampoConfig) = CampoNumero(
        campo.rotulo, vm.formConfig[campo], { vm.mudarConfig(vm.formConfig.com(campo, it)) },
        unidade = campo.unidade, erro = vm.errosConfig[campo], inteiro = campo == CampoConfig.PessoasPorQuarto,
    )

    Pagina(
        "Configurações", avisos, aoVoltar = vm::voltar,
        acoes = { TextButton(onClick = vm::salvarConfiguracoes) { Text("Salvar") } },
    ) {
        Secao("Valores padrão") {
            CampoTexto("Cidade-sede (origem padrão)", vm.formConfig.cidadeSede,
                { vm.mudarConfig(vm.formConfig.copy(cidadeSede = it)) }, maiusculas = KeyboardCapitalization.Words)
            CampoConfig.entries.forEach { numero(it) }
            Nota("Valem a partir da próxima estimativa. Hotel e alimentação não têm padrão.")
        }
        Secao("Rota automática (Google)") {
            Text(vm.situacaoChave)
            OutlinedTextField(
                value = vm.novaChave,
                onValueChange = vm::mudarNovaChave,
                modifier = Modifier.fillMaxWidth(),
                label = { Text("Colar chave nova") },
                singleLine = true,
                visualTransformation = PasswordVisualTransformation(),
                keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Password),
            )
            vm.mensagemChave?.let { Nota(it) }
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedButton(onClick = vm::testarChave, enabled = vm.novaChave.isNotEmpty() && !vm.testandoChave) { Text("Testar") }
                if (vm.rotaAutomatica) TextButton(onClick = { removerChave = true }) { Text("Remover chave") }
            }
            TextButton(onClick = { contexto.abrirLink(URL_CHAVE) }) { Text("Como obter uma chave") }
        }
        Secao("Backup") {
            Nota("Use o config.json do programa de Windows para trazer os veículos e os padrões para o celular, ou o contrário. A chave do Google não vai no arquivo.")
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedButton(onClick = { abrirBackup.launch(arrayOf("application/json", "text/plain", "application/octet-stream")) }) { Text("Importar") }
                OutlinedButton(onClick = { salvarBackup.launch("config.json") }) { Text("Exportar") }
            }
            Nota("No PC, o arquivo fica em %AppData%\\Oliveira\\CalculadoraViagem.")
        }
        Button(onClick = vm::salvarConfiguracoes, Modifier.fillMaxWidth()) { Text("Salvar") }
        Nota("Calculadora de Custos de Viagem — Oliveira · v${BuildConfig.VERSION_NAME}")
    }

    importar?.let { nova ->
        Confirmacao(
            "Importar backup?",
            "Os veículos e os valores padrão deste aparelho serão substituídos (${Numeros.plural(nova.veiculos.size, "veículo", "veículos")} no arquivo).",
            "Importar", { vm.restaurarBackup(nova) },
        ) { importar = null }
    }
    if (removerChave) {
        Confirmacao("Remover a chave?", "A distância passará a ser digitada à mão.", "Remover", vm::removerChave) { removerChave = false }
    }
}
