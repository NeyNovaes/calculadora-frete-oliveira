package br.com.oliveira.calculadoraviagem

import android.security.keystore.KeyGenParameterSpec
import android.security.keystore.KeyProperties
import android.util.Log
import br.com.oliveira.calculadoraviagem.core.Configuracao
import br.com.oliveira.calculadoraviagem.core.ConfiguracaoJson
import br.com.oliveira.calculadoraviagem.core.FalhaRotaException
import br.com.oliveira.calculadoraviagem.core.GoogleRotas
import br.com.oliveira.calculadoraviagem.core.Rota
import br.com.oliveira.calculadoraviagem.core.SugestaoEndereco
import br.com.oliveira.calculadoraviagem.core.TipoFalhaRota
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import java.io.File
import java.io.IOException
import java.net.HttpURLConnection
import java.net.SocketTimeoutException
import java.net.URL
import java.nio.file.Files
import java.nio.file.StandardCopyOption
import java.security.KeyStore
import javax.crypto.Cipher
import javax.crypto.KeyGenerator
import javax.crypto.SecretKey
import javax.crypto.spec.GCMParameterSpec
import javax.net.ssl.SSLException

const val TAG = "CalculadoraViagem"

private fun gravarAtomico(destino: File, conteudo: ByteArray) {
    val temporario = File(destino.path + ".tmp")
    temporario.writeBytes(conteudo)
    Files.move(temporario.toPath(), destino.toPath(), StandardCopyOption.REPLACE_EXISTING)
}

/** config.json na pasta privada do app (ADR-0006). Arquivo danificado é guardado à parte. */
class ConfigRepositorio(private val pasta: File) {
    private val arquivo = File(pasta, "config.json")

    /** Mensagem sobre a última carga; null se tudo correu bem. */
    var aviso: String? = null
        private set

    fun carregar(): Configuracao {
        if (!arquivo.exists()) return novaPadrao()
        return try {
            ConfiguracaoJson.ler(arquivo.readText())
        } catch (e: IllegalArgumentException) {
            Log.w(TAG, "config.json danificado", e)
            arquivo.renameTo(File(pasta, "config.corrompido-${System.currentTimeMillis()}.json"))
            aviso = "O arquivo de configuração estava danificado e foi substituído pelos valores padrão."
            novaPadrao()
        } catch (e: IOException) {
            Log.e(TAG, "config.json ilegível", e)
            aviso = "Não foi possível ler as configurações. Usando os valores padrão."
            Configuracao.padrao()
        }
    }

    /** Sem espaço para gravar, o app ainda abre; a gravação é tentada de novo na próxima alteração. */
    private fun novaPadrao(): Configuracao {
        val nova = Configuracao.padrao()
        try {
            salvar(nova)
        } catch (e: IOException) {
            Log.e(TAG, "Falha ao gravar config.json", e)
        }
        return nova
    }

    fun salvar(c: Configuracao) = gravarAtomico(arquivo, ConfiguracaoJson.escrever(c).toByteArray())
}

/**
 * Chave do Google criptografada (AES-GCM) com uma chave do Android Keystore,
 * que não sai do aparelho. Equivale ao DPAPI do programa de Windows (RNF-08).
 */
class SegredoGoogle(pasta: File) {
    private val arquivo = File(pasta, "segredo.bin")

    /** null se não houver chave ou se ela não puder mais ser lida. */
    fun ler(): String? {
        if (!arquivo.exists()) return null
        return try {
            val dados = arquivo.readBytes()
            val cifra = Cipher.getInstance(TRANSFORMACAO)
            cifra.init(Cipher.DECRYPT_MODE, chaveDoAparelho(), GCMParameterSpec(128, dados, 0, TAMANHO_IV))
            String(cifra.doFinal(dados, TAMANHO_IV, dados.size - TAMANHO_IV))
        } catch (e: Exception) {
            // O Keystore falha com vários tipos de exceção conforme o fabricante; sem a chave,
            // o app segue no modo de km manual (RN-09)
            Log.w(TAG, "Chave do Google ilegível", e)
            null
        }
    }

    /** false se o aparelho não conseguir guardar a chave. */
    fun salvar(chave: String): Boolean = try {
        val cifra = Cipher.getInstance(TRANSFORMACAO)
        cifra.init(Cipher.ENCRYPT_MODE, chaveDoAparelho())
        gravarAtomico(arquivo, cifra.iv + cifra.doFinal(chave.toByteArray()))
        true
    } catch (e: Exception) {
        Log.e(TAG, "Falha ao guardar a chave do Google", e)
        false
    }

    fun apagar() {
        arquivo.delete()
    }

    private fun chaveDoAparelho(): SecretKey {
        val cofre = KeyStore.getInstance(COFRE).apply { load(null) }
        (cofre.getKey(APELIDO, null) as? SecretKey)?.let { return it }
        val parametros = KeyGenParameterSpec.Builder(APELIDO, KeyProperties.PURPOSE_ENCRYPT or KeyProperties.PURPOSE_DECRYPT)
            .setBlockModes(KeyProperties.BLOCK_MODE_GCM)
            .setEncryptionPaddings(KeyProperties.ENCRYPTION_PADDING_NONE)
            .build()
        return KeyGenerator.getInstance(KeyProperties.KEY_ALGORITHM_AES, COFRE).apply { init(parametros) }.generateKey()
    }

    private companion object {
        const val COFRE = "AndroidKeyStore"
        const val APELIDO = "chave-google"
        const val TRANSFORMACAO = "AES/GCM/NoPadding"
        const val TAMANHO_IV = 12
    }
}

/** Chamadas ao Google. Toda falha vira [FalhaRotaException] com mensagem para o usuário. */
class GoogleServico {
    private val rotas = mutableMapOf<Pair<String, String>, Rota>()

    suspend fun sugerir(chave: String, texto: String, tokenSessao: String?): List<SugestaoEndereco> =
        GoogleRotas.lerSugestoes(enviar(GoogleRotas.URL_SUGESTOES, GoogleRotas.CAMPOS_SUGESTOES, GoogleRotas.corpoSugestoes(texto, tokenSessao), chave))

    /** As rotas ficam em memória durante a sessão, para não gastar cota à toa. */
    suspend fun rota(chave: String, origemId: String, destinoId: String): Rota =
        rotas[origemId to destinoId] ?: GoogleRotas.lerRota(
            enviar(GoogleRotas.URL_ROTAS, GoogleRotas.CAMPOS_ROTA, GoogleRotas.corpoRota(origemId, destinoId), chave),
        ).also { rotas[origemId to destinoId] = it }

    /** Confere uma chave nova sem gravá-la. */
    suspend fun testar(chave: String) {
        sugerir(chave, "Campinas", null)
        GoogleRotas.lerRota(
            enviar(GoogleRotas.URL_ROTAS, GoogleRotas.CAMPOS_ROTA, GoogleRotas.corpoRotaPorEndereco("Campinas, SP", "Jundiaí, SP"), chave),
        )
    }

    private suspend fun enviar(url: String, campos: String, corpo: String, chave: String): String = withContext(Dispatchers.IO) {
        val conexao = URL(url).openConnection() as HttpURLConnection
        try {
            conexao.connectTimeout = TEMPO_LIMITE_MS
            conexao.readTimeout = TEMPO_LIMITE_MS
            conexao.requestMethod = "POST"
            conexao.doOutput = true
            conexao.setRequestProperty("Content-Type", "application/json; charset=utf-8")
            conexao.setRequestProperty("X-Goog-Api-Key", chave)
            conexao.setRequestProperty("X-Goog-FieldMask", campos)
            conexao.outputStream.use { it.write(corpo.toByteArray()) }

            val status = conexao.responseCode
            if (status !in 200..299) {
                val erro = conexao.errorStream?.use { it.readBytes().decodeToString() }.orEmpty()
                Log.w(TAG, "Google: HTTP $status em $url")
                throw FalhaRotaException(GoogleRotas.classificarErro(status, erro))
            }
            conexao.inputStream.use { it.readBytes().decodeToString() }
        } catch (e: SocketTimeoutException) {
            throw FalhaRotaException(TipoFalhaRota.TempoEsgotado, e)
        } catch (e: SSLException) {
            throw FalhaRotaException(TipoFalhaRota.Certificado, e)
        } catch (e: IOException) {
            throw FalhaRotaException(TipoFalhaRota.SemConexao, e)
        } catch (e: IllegalArgumentException) {
            // Chave com caracteres que não cabem em um cabeçalho HTTP
            throw FalhaRotaException(TipoFalhaRota.ChaveInvalida, e)
        } finally {
            conexao.disconnect()
        }
    }

    private companion object {
        const val TEMPO_LIMITE_MS = 10_000
    }
}
