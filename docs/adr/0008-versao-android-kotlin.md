# ADR-0008 — Versão Android nativa em Kotlin, com regras portadas

- **Status:** Aceito
- **Data:** 2026-12-22

## Contexto
O usuário pediu uma versão Android da calculadora. O programa de Windows precisa continuar em .NET Framework 4.8 com C# 7.3 ([ADR-0002](0002-plataforma-wpf-net48.md)), e WPF não roda no Android.

## Decisão
- Projeto Gradle separado em `android/`, fora da `CalculadoraViagem.sln`. O programa de Windows não muda.
- **Kotlin + Jetpack Compose**, Android 8.0 (API 26) ou mais novo.
- Módulo `core` puro (sem Android, rede, disco ou relógio) com as regras de [05-regras-de-calculo.md](../05-regras-de-calculo.md) em `BigDecimal`, e módulo `app` com telas, armazenamento, Google e PDF.
- Os Exemplos 1 a 4 do `docs/05` são testes obrigatórios **nos dois** projetos.
- `config.json` no mesmo formato do Windows, para trocar veículos e padrões entre PC e celular (RF-41).
- Chave do Google criptografada com o Android Keystore, no lugar do DPAPI (RNF-08).
- Telas testadas na JVM com Robolectric, sem emulador.

## Alternativas consideradas
- **.NET MAUI / .NET para Android reaproveitando o Core:** evitaria portar as regras, mas o Core teria de virar multi-alvo e seria preciso instalar as cargas de trabalho do MAUI. O SDK do Android e o Gradle já estavam na máquina.
- **Página web/PWA:** sem instalação, mas exigiria hospedagem e não guardaria a chave do Google com a mesma segurança.

## Consequências
- ✅ App pequeno, com tela pensada para celular e sem risco para o programa de Windows.
- ⚠️ As regras existem em dois lugares. Toda mudança no `docs/05` precisa ser feita em C# e em Kotlin, com os dois conjuntos de testes atualizados.
