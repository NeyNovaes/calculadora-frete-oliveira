# Calculadora de Custos de Viagem — Android

Versão para celular da calculadora, com as mesmas fórmulas do programa de Windows ([docs/05](../docs/05-regras-de-calculo.md)). Decisões no [ADR-0008](../docs/adr/0008-versao-android-kotlin.md).

- Android 8.0 (API 26) ou mais novo.
- Funciona sem internet; só a rota automática do Google precisa de rede e de uma chave.

## Módulos

| Módulo | Papel |
|---|---|
| `core` | Cálculo, validação, leitura de números, formulários, `config.json`, resumo e respostas do Google. Kotlin puro |
| `app` | Telas em Compose, gravação, Android Keystore, rede, PDF e impressão |

## Compilar e testar

Precisa de JDK 17 ou mais novo e do Android SDK 37.0 (`ANDROID_HOME` configurado). Nesta pasta:

```powershell
.\gradlew.bat :core:test                                      # regras de cálculo
.\gradlew.bat :app:testDebugUnitTest :app:lintDebug           # telas (sem emulador) e análise
.\gradlew.bat :app:assembleDebug                              # APK
.\gradlew.bat --stop                                          # libera a memória do Gradle
```

- APK: `app/build/outputs/apk/debug/app-debug.apk`
- Imagens das telas geradas pelos testes: `app/build/telas/`

O `gradle.properties` limita memória, processos e prioridade de propósito, para compilar sem travar o PC.

## Instalar no celular

1. Copie o `app-debug.apk` para o aparelho e abra o arquivo.
2. Autorize a instalação de apps dessa origem quando o Android pedir.

O APK é assinado com a chave de depuração deste PC. Uma versão gerada em outro PC, ou assinada com a chave definitiva, só instala depois de remover esta, o que **apaga os dados do app**. Antes, exporte o backup em Configurações.

## Levar os veículos do PC

Copie `%AppData%\Oliveira\CalculadoraViagem\config.json` para o celular e use **Configurações → Backup → Importar**. A importação substitui os veículos e os padrões do aparelho. A chave do Google não vai no arquivo.

## Diferenças em relação ao Windows

- "Nova" e "Limpar" são um só botão, com confirmação; o cenário A da comparação é mantido.
- Os campos vazios só ficam vermelhos depois que se pede o resultado.
- Texto e PDF podem ser "Para o cliente" ou "Completo (interno)"; a opção inicial é a do cliente.
- Se o Google informar que há pedágio sem dizer o valor, o campo é limpo, para não ficar o valor da rota anterior.
- "1234.567" e "1.2.3" são recusados como número inválido; "0.350" é lido como 0,35.

## Falta conferir em um aparelho

- [ ] Instalação e abertura
- [ ] Gerar, compartilhar, salvar e imprimir o PDF
- [ ] WhatsApp e Google Maps abrindo pelos botões
- [ ] Guardar a chave do Google e calcular uma rota real
- [ ] Importar e exportar o `config.json`
