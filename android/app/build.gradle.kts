plugins {
    alias(libs.plugins.android.application)
    alias(libs.plugins.kotlin.compose)
}

android {
    namespace = "br.com.oliveira.calculadoraviagem"
    compileSdk = 37

    defaultConfig {
        applicationId = "br.com.oliveira.calculadoraviagem"
        minSdk = 26 // Android 8.0
        targetSdk = 36
        versionCode = 1
        versionName = "0.1.0"
    }

    buildFeatures {
        compose = true
        buildConfig = true
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }

    androidResources {
        // Só português: não embute as traduções das bibliotecas
        localeFilters += "pt-rBR"
    }

    testOptions {
        unitTests {
            isIncludeAndroidResources = true // Robolectric: telas testadas na JVM, sem emulador
            all {
                it.maxHeapSize = "1g"
                it.jvmArgs("--enable-native-access=ALL-UNNAMED")
                repositorioSemEspacos()?.let { pasta -> it.systemProperty("maven.repo.local", pasta) }
            }
        }
    }
}

dependencies {
    implementation(project(":core"))
    implementation(platform(libs.compose.bom))
    implementation(libs.compose.material3)
    implementation(libs.activity.compose)
    implementation(libs.lifecycle.viewmodel)
    implementation(libs.core.ktx)
    implementation(libs.coroutines.android)

    testImplementation(platform(libs.compose.bom))
    testImplementation(libs.compose.ui.test)
    testImplementation(libs.robolectric)
    testImplementation(libs.junit)
}

/**
 * O Robolectric não abre arquivos em pastas com espaço no nome (ex.: C:\\Users\\Nome Sobrenome).
 * No Windows, devolve o caminho curto (8.3) do repositório local; null quando não é preciso.
 */
fun repositorioSemEspacos(): String? {
    val pasta = File(System.getProperty("user.home"), ".m2/repository")
    if (' ' !in pasta.path || !System.getProperty("os.name").startsWith("Windows")) return null
    pasta.mkdirs()
    return providers.exec {
        workingDir = pasta
        commandLine("cmd", "/c", "for %I in (.) do @echo %~sI")
    }.standardOutput.asText.get().trim()
}
