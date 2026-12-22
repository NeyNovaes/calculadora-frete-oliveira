package br.com.oliveira.calculadoraviagem

import android.app.Application
import android.net.Uri
import android.util.Log
import androidx.compose.runtime.derivedStateOf
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.lifecycle.AndroidViewModel
import androidx.lifecycle.SavedStateHandle
import androidx.lifecycle.viewModelScope
import br.com.oliveira.calculadoraviagem.core.Campo
import br.com.oliveira.calculadoraviagem.core.CampoConfig
import br.com.oliveira.calculadoraviagem.core.CampoVeiculo
import br.com.oliveira.calculadoraviagem.core.Cenario
import br.com.oliveira.calculadoraviagem.core.Configuracao
import br.com.oliveira.calculadoraviagem.core.ConfiguracaoJson
import br.com.oliveira.calculadoraviagem.core.Endereco
import br.com.oliveira.calculadoraviagem.core.FalhaRotaException
import br.com.oliveira.calculadoraviagem.core.Formulario
import br.com.oliveira.calculadoraviagem.core.FormularioConfig
import br.com.oliveira.calculadoraviagem.core.FormularioJson
import br.com.oliveira.calculadoraviagem.core.FormularioVeiculo
import br.com.oliveira.calculadoraviagem.core.GoogleRotas
import br.com.oliveira.calculadoraviagem.core.Numeros
import br.com.oliveira.calculadoraviagem.core.ResumoTexto
import br.com.oliveira.calculadoraviagem.core.SugestaoEndereco
import br.com.oliveira.calculadoraviagem.core.TipoFalhaRota
import br.com.oliveira.calculadoraviagem.core.TipoViagem
import br.com.oliveira.calculadoraviagem.core.Veiculo
import br.com.oliveira.calculadoraviagem.core.avaliar
import br.com.oliveira.calculadoraviagem.core.lembrarPrecos
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.Job
import kotlinx.coroutines.channels.Channel
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.receiveAsFlow
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.io.IOException
import java.time.LocalDateTime
import java.util.UUID

enum class Tela { Viagem, Resultado, Comparacao, Veiculos, EditarVeiculo, Configuracoes }

enum class Ponta(val rotulo: String) { Origem("Origem"), Destino("Destino") }

class ViagemViewModel(app: Application, private val salvo: SavedStateHandle) : AndroidViewModel(app) {
    private val repositorio = ConfigRepositorio(app.filesDir)
    private val segredo = SegredoGoogle(app.filesDir)
    private val google = GoogleServico()
    private val canalMensagens = Channel<String>(Channel.BUFFERED)

    /** Avisos curtos para a tela mostrar uma vez. */
    val mensagens = canalMensagens.receiveAsFlow()

    var config by mutableStateOf(repositorio.carregar())
        private set
    var form by mutableStateOf(salvo.get<String>(RASCUNHO)?.let(FormularioJson::ler) ?: Formulario.novo(config))
        private set

    /** Recalculada a cada tecla (RF-34). */
    val avaliacao by derivedStateOf { avaliar(form, config.veiculos) }

    /** Campos vazios só ficam vermelhos depois que o usuário pede o resultado. */
    var mostrarFaltantes by mutableStateOf(false)
        private set
    var tela by mutableStateOf(Tela.Viagem)
        private set
    var cenarioA by mutableStateOf<Cenario?>(null)
        private set

    init {
        repositorio.aviso?.let(::avisar)
    }

    // ---------------- Navegação ----------------

    fun abrir(destino: Tela) {
        when (destino) {
            Tela.Resultado -> mostrarFaltantes = true
            Tela.Configuracoes -> {
                guardarPrecos()
                formConfig = FormularioConfig.de(config)
                errosConfig = emptyMap()
                novaChave = ""
                mensagemChave = null
            }
            else -> Unit
        }
        tela = destino
    }

    fun voltar() {
        tela = when (tela) {
            Tela.EditarVeiculo -> origemDoEditor
            Tela.Comparacao -> Tela.Resultado
            else -> Tela.Viagem
        }
    }

    private fun avisar(mensagem: String) {
        canalMensagens.trySend(mensagem)
    }

    // ---------------- Estimativa ----------------

    private fun mudar(novo: Formulario) {
        form = novo
        salvo[RASCUNHO] = FormularioJson.escrever(novo)
    }

    fun mudarCampo(campo: Campo, texto: String) {
        mudar(form.com(campo, texto))
        if (campo == Campo.DistanciaIda && rotaAplicada) {
            rotaAplicada = false
            infoRota = "Distância alterada à mão."
        }
    }

    fun mudarTipo(tipo: TipoViagem) = mudar(form.comTipo(tipo, config))

    fun mudarDescricao(texto: String) = mudar(form.copy(descricao = texto))

    fun mudarQuarto(compartilhado: Boolean) = mudar(form.copy(quartoCompartilhado = compartilhado))

    fun alternarVeiculo(id: String) = mudar(form.alternarVeiculo(id))

    fun nova() {
        guardarPrecos()
        cancelarRota()
        sugestoes = emptyMap()
        infoRota = null
        falhaRota = null
        rotaAplicada = false
        mostrarFaltantes = false
        mudar(Formulario.novo(config))
        avisar("Nova estimativa.")
    }

    /** O último preço de combustível usado vira o padrão. */
    fun guardarPrecos() {
        val nova = config.lembrarPrecos(form)
        if (nova != config) salvarConfig(nova)
    }

    private fun salvarConfig(nova: Configuracao): Boolean {
        config = nova
        return try {
            repositorio.salvar(nova)
            true
        } catch (e: IOException) {
            Log.e(TAG, "Falha ao gravar config.json", e)
            avisar("Não foi possível gravar. Confira o espaço livre do aparelho.")
            false
        }
    }

    // ---------------- Rota do Google (UC-02) ----------------

    private var chave by mutableStateOf(segredo.ler())
    val rotaAutomatica: Boolean get() = chave != null

    var sugestoes by mutableStateOf<Map<Ponta, List<SugestaoEndereco>>>(emptyMap())
        private set
    var calculandoRota by mutableStateOf(false)
        private set
    var infoRota by mutableStateOf<String?>(null)
        private set
    var falhaRota by mutableStateOf<String?>(null)
        private set
    private var rotaAplicada = false
    private var tarefaRota: Job? = null
    private val tarefasSugestao = mutableMapOf<Ponta, Job>()
    private val tokens = mutableMapOf<Ponta, String>()

    fun endereco(ponta: Ponta): Endereco = if (ponta == Ponta.Origem) form.origem else form.destino

    private fun definirEndereco(ponta: Ponta, e: Endereco) =
        mudar(if (ponta == Ponta.Origem) form.copy(origem = e) else form.copy(destino = e))

    fun mudarEndereco(ponta: Ponta, texto: String) {
        if (texto == endereco(ponta).texto) return
        definirEndereco(ponta, Endereco(texto))
        cancelarRota()
        if (rotaAplicada) {
            rotaAplicada = false
            infoRota = "Endereço alterado: confira a distância e o pedágio."
        }
        sugerir(ponta, texto.trim())
    }

    /** Sugere a partir de 3 letras, 300 ms depois da última tecla (docs/08, seção 4). */
    private fun sugerir(ponta: Ponta, texto: String) {
        tarefasSugestao.remove(ponta)?.cancel()
        sugestoes = sugestoes - ponta
        val chaveAtual = chave ?: return
        if (texto.length < 3) return
        tarefasSugestao[ponta] = viewModelScope.launch {
            delay(300)
            try {
                val token = tokens.getOrPut(ponta) { UUID.randomUUID().toString() }
                sugestoes = sugestoes + (ponta to google.sugerir(chaveAtual, texto, token))
                falhaRota = null
            } catch (e: FalhaRotaException) {
                falhaRota = e.message
            }
        }
    }

    fun escolherSugestao(ponta: Ponta, s: SugestaoEndereco) {
        tarefasSugestao.remove(ponta)?.cancel()
        tokens.remove(ponta) // a sessão termina na escolha
        sugestoes = sugestoes - ponta
        definirEndereco(ponta, Endereco(s.texto, s.placeId))
        calcularRota()
    }

    fun calcularRota() {
        val origem = form.origem.placeId ?: return
        val destino = form.destino.placeId ?: return
        cancelarRota()
        val chaveAtual = chave
        if (chaveAtual == null) {
            falhaRota = TipoFalhaRota.SemChave.mensagem
            return
        }
        calculandoRota = true
        falhaRota = null
        infoRota = null
        tarefaRota = viewModelScope.launch {
            try {
                val rota = google.rota(chaveAtual, origem, destino)
                var novo = form.com(Campo.DistanciaIda, Numeros.paraEdicao(rota.distanciaIdaKm))
                // Pedágio sem valor informado: apaga o da rota anterior, para não somar o valor errado
                novo = novo.com(Campo.Pedagio, rota.pedagioIda?.let(Numeros::paraEdicao).orEmpty())
                mudar(novo)
                infoRota = GoogleRotas.descrever(rota)
                rotaAplicada = true
            } catch (e: FalhaRotaException) {
                falhaRota = e.message
            }
            calculandoRota = false
        }
    }

    private fun cancelarRota() {
        tarefaRota?.cancel()
        tarefaRota = null
        calculandoRota = false
    }

    // ---------------- Resultado ----------------

    /** Estimativa atual; null enquanto houver pendências. */
    fun cenarioAtual(): Cenario? = avaliacao.resultado?.let { Cenario(avaliacao.parametros, it) }

    fun resumo(c: Cenario) = ResumoTexto(c.parametros, c.resultado, LocalDateTime.now(), form.origem.texto, form.destino.texto)

    fun guardarCenarioA() {
        cenarioA = cenarioAtual() ?: return
    }

    fun limparComparacao() {
        cenarioA = null
        tela = Tela.Resultado
    }

    // ---------------- Veículos (UC-04) ----------------

    var formVeiculo by mutableStateOf(FormularioVeiculo())
        private set
    var errosVeiculo by mutableStateOf<Map<CampoVeiculo, String>>(emptyMap())
        private set
    private var origemDoEditor = Tela.Veiculos

    fun editarVeiculo(v: Veiculo?) {
        formVeiculo = v?.let(FormularioVeiculo::de) ?: FormularioVeiculo()
        errosVeiculo = emptyMap()
        origemDoEditor = tela
        tela = Tela.EditarVeiculo
    }

    fun mudarVeiculo(novo: FormularioVeiculo) {
        // O erro some assim que o campo é alterado
        errosVeiculo = errosVeiculo.filterKeys { novo[it] == formVeiculo[it] && (it != CampoVeiculo.Nome || novo.nome == formVeiculo.nome) }
        formVeiculo = novo
    }

    fun salvarVeiculo() {
        val (veiculo, erros) = formVeiculo.ler(config.veiculos)
        errosVeiculo = erros
        if (veiculo == null) return
        val existe = config.veiculos.any { it.id == veiculo.id }
        val lista = if (existe) config.veiculos.map { if (it.id == veiculo.id) veiculo else it } else config.veiculos + veiculo
        val gravou = salvarConfig(config.copy(veiculos = lista))
        // Cadastrado a partir da estimativa: já entra selecionado
        if (!existe && origemDoEditor == Tela.Viagem) alternarVeiculo(veiculo.id)
        if (gravou) avisar("Veículo ${veiculo.nome} salvo.")
        tela = origemDoEditor
    }

    fun excluirVeiculo(v: Veiculo) {
        if (v.id in form.veiculos) alternarVeiculo(v.id)
        salvarConfig(config.copy(veiculos = config.veiculos.filter { it.id != v.id }))
    }

    // ---------------- Configurações (UC-05) ----------------

    var formConfig by mutableStateOf(FormularioConfig.de(config))
        private set
    var errosConfig by mutableStateOf<Map<CampoConfig, String>>(emptyMap())
        private set
    var novaChave by mutableStateOf("")
        private set
    var mensagemChave by mutableStateOf<String?>(null)
        private set
    var testandoChave by mutableStateOf(false)
        private set

    /** Nunca mostra a chave inteira. */
    val situacaoChave: String
        get() = chave?.let { "Chave configurada (termina em …${if (it.length > 4) it.takeLast(4) else ""})." }
            ?: "Nenhuma chave configurada: a distância é digitada à mão."

    fun mudarConfig(novo: FormularioConfig) {
        errosConfig = errosConfig.filterKeys { novo[it] == formConfig[it] }
        formConfig = novo
    }

    fun mudarNovaChave(texto: String) {
        novaChave = texto.filterNot { it.isWhitespace() }
        mensagemChave = null
    }

    fun testarChave() {
        val candidata = novaChave
        testandoChave = true
        mensagemChave = "Testando…"
        viewModelScope.launch {
            val mensagem = try {
                google.testar(candidata)
                "Chave OK: sugestões e rotas funcionando. Toque em Salvar."
            } catch (e: FalhaRotaException) {
                e.message
            }
            if (novaChave == candidata) mensagemChave = mensagem
            testandoChave = false
        }
    }

    fun removerChave() {
        segredo.apagar()
        chave = null
        novaChave = ""
        mensagemChave = null
        avisar("Chave removida.")
    }

    fun salvarConfiguracoes() {
        val (nova, erros) = formConfig.aplicar(config)
        errosConfig = erros
        if (nova == null) return
        if (novaChave.isNotEmpty()) {
            if (!segredo.salvar(novaChave)) {
                mensagemChave = "Não foi possível guardar a chave neste aparelho."
                return
            }
            chave = novaChave
            falhaRota = null
        }
        if (salvarConfig(nova)) avisar("Configurações salvas. Os novos padrões valem a partir da próxima estimativa.")
        tela = Tela.Viagem
    }

    // ---------------- Backup (RF-41) ----------------

    /** Lê o arquivo escolhido e entrega a configuração para o usuário confirmar. */
    fun lerBackup(uri: Uri, aoLer: (Configuracao) -> Unit) {
        viewModelScope.launch {
            try {
                val lida = withContext(Dispatchers.IO) {
                    val fluxo = getApplication<Application>().contentResolver.openInputStream(uri)
                        ?: throw IOException("arquivo indisponível")
                    ConfiguracaoJson.ler(fluxo.use { it.readBytes().decodeToString() })
                }
                aoLer(lida)
            } catch (e: IOException) {
                Log.w(TAG, "Falha ao importar", e)
                avisar("Não foi possível abrir o arquivo.")
            } catch (e: SecurityException) {
                Log.w(TAG, "Falha ao importar", e)
                avisar("Sem permissão para abrir o arquivo.")
            } catch (e: IllegalArgumentException) {
                Log.w(TAG, "Backup inválido", e)
                avisar("Este arquivo não é um backup válido da calculadora.")
            }
        }
    }

    fun restaurarBackup(nova: Configuracao) {
        if (!salvarConfig(nova)) return
        formConfig = FormularioConfig.de(nova)
        errosConfig = emptyMap()
        mudar(form.copy(veiculos = form.veiculos.intersect(nova.veiculos.map { it.id }.toSet())))
        avisar("Backup importado: ${Numeros.plural(nova.veiculos.size, "veículo", "veículos")}.")
    }

    fun exportarBackup(uri: Uri) = gravarEm(uri, ConfiguracaoJson.escrever(config).toByteArray(), "Backup salvo (sem a chave do Google).")

    /** Grava em um arquivo escolhido pelo usuário (PDF ou backup). */
    fun gravarEm(uri: Uri, conteudo: ByteArray, sucesso: String) {
        viewModelScope.launch {
            try {
                withContext(Dispatchers.IO) {
                    val fluxo = getApplication<Application>().contentResolver.openOutputStream(uri, "wt")
                        ?: throw IOException("destino indisponível")
                    fluxo.use { it.write(conteudo) }
                }
                avisar(sucesso)
            } catch (e: IOException) {
                Log.w(TAG, "Falha ao gravar", e)
                avisar("Não foi possível gravar o arquivo.")
            } catch (e: SecurityException) {
                Log.w(TAG, "Falha ao gravar", e)
                avisar("Sem permissão para gravar o arquivo.")
            }
        }
    }

    private companion object {
        const val RASCUNHO = "rascunho"
    }
}
