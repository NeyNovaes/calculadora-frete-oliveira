// Regras de negócio puras: sem Android, rede, disco ou relógio (docs/06, seção 4; ADR-0008).
plugins {
    alias(libs.plugins.kotlin.jvm)
}

java {
    sourceCompatibility = JavaVersion.VERSION_17
    targetCompatibility = JavaVersion.VERSION_17
}

kotlin {
    compilerOptions {
        jvmTarget.set(org.jetbrains.kotlin.gradle.dsl.JvmTarget.JVM_17)
        allWarningsAsErrors.set(true)
    }
}

dependencies {
    // O Android já traz org.json; o pacote só entra na compilação e nos testes
    compileOnly(libs.json)
    testImplementation(libs.json)
    testImplementation(libs.junit)
}
