# CLAUDE.md — Contexto do projeto para o assistente de IA

## O que é
Calculadora de Custos de Viagem da empresa Oliveira: app **Windows desktop, executável único** (`CalculadoraViagem.exe`), **janela compacta**, que estima o custo de deslocar veículo(s) e funcionário(s): combustível (ajustado pela carga), pedágio, hotel, alimentação, horas extras, desgaste e extras, mais o preço sugerido ao cliente (custo + lucro).

## Fontes da verdade (ler antes de codar)
- Escopo e fase atual: `ROADMAP.md`. **Trabalhar só na fase atual.** Ideia nova vai para o Backlog.
- Fórmulas: `docs/05-regras-de-calculo.md` (os exemplos 1–4 são testes obrigatórios).
- Requisitos e regras: `docs/02-requisitos.md` (RF-xx, RNF-xx, RN-xx).
- Arquitetura e pastas: `docs/06-arquitetura.md`. Decisões: `docs/adr/`.
- Padrões: `CONTRIBUTING.md`.

## Restrições que não podem ser quebradas
- **.NET Framework 4.8, C# 7.3, WPF**: precisa rodar no **Windows 7 SP1** até o 11. Nada de .NET 5+, WebView2, APIs exclusivas do Windows 10, `record`, `init` ou `switch` de expressão.
- **Um único `.exe`** (Costura.Fody). Nada de dependências com DLL nativa.
- **Core puro**: `CalculadoraViagem.Core` sem WPF, rede, disco ou `DateTime.Now`.
- **Dinheiro em `decimal`**, arredondamento só por categoria (RN-10).
- **Chave do Google nunca no código**; DPAPI.
- O programa nunca fecha por falha de rede; sempre há o modo de km manual.
- Interface e mensagens em **português do Brasil**.
- Cálculo **sempre ida e volta**; carga padrão ida 70% (vendas 40%) / volta 0% ajusta o consumo (RN-19).
- **Android** (`android/`, Kotlin; ADR-0008): projeto separado, as restrições de .NET acima não valem lá. Mudou fórmula no `docs/05`? Atualizar C# **e** Kotlin, com os testes dos dois. Não abrir emulador sem confirmar com o usuário.
- `dependencias/*.exe` não vai para o Git (arquivo grande).

## Comandos
- Build: `dotnet build CalculadoraViagem.sln -c Release`
- Testes: `dotnet test CalculadoraViagem.sln -c Release --no-build`
- Saída: `src/CalculadoraViagem.App/bin/Release/net48/CalculadoraViagem.exe`
- Regras detalhadas e critério de entrega: skill `.claude/skills/calculadora-viagem-dev`

## Ao terminar uma tarefa
Testes passando, documentação afetada atualizada, `CHANGELOG.md` (*Não lançado*) e item marcado no `ROADMAP.md`.
