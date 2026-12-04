# Instruções para o GitHub Copilot — Calculadora de Custos de Viagem (Oliveira)

Leia antes de qualquer tarefa: `CLAUDE.md`, `ROADMAP.md` (trabalhe só na fase atual), `CONTRIBUTING.md` e o documento de `docs/` do assunto. Fórmulas oficiais: `docs/05-regras-de-calculo.md`. Telas e modelo do resumo: `docs/09-interface.md`.

## Restrições que não podem ser quebradas
- **.NET Framework 4.8 + C# 7.3 + WPF** (roda no Windows 7 SP1 ao 11). Proibido: `record`, `init`, `switch` de expressão, `using` de declaração, tipos de referência anuláveis, source generators, WebView2, APIs só do Windows 10, pacotes sem alvo `net4x`.
- **Executável único** com Costura.Fody: nenhuma dependência com DLL nativa. A pasta `src/CalculadoraViagem.App/bin/Release/net48/` não pode ter `.dll`. Não remova `FodyAfterTargets` nem o target `PreservarCacheDoFody` do `.csproj` do App.
- **Core puro**: `CalculadoraViagem.Core` sem WPF, rede, disco ou `DateTime.Now` (há teste que confere).
- **Dinheiro em `decimal`**, arredondamento por categoria com `MidpointRounding.AwayFromZero` (RN-10).
- **MVVM com base própria** (`ObservableObject`, `RelayCommand`, `ViewModelComErros`). Nada de lógica no code-behind; janelas e navegador só pela interface `IDialogos` (dublê nos testes).
- Interface, mensagens, nomes de domínio e commits em **português do Brasil**. Formate números sempre com `Numeros.PtBr`.
- Nunca coloque a chave do Google no código.

## Como verificar (obrigatório antes de concluir)
```
powershell -ExecutionPolicy Bypass -File ferramentas\verificar.ps1
```
Tem de terminar em `APROVADO` (build com 0 avisos, todos os testes, `.exe` sem DLLs ao lado e abrindo sozinho).
- Testes: xUnit só com `Assert` (sem FluentAssertions). Regra nova = teste novo, com valores ao centavo.
- Abra cada janela nova pelo menos uma vez: erro de XAML só aparece em execução.
- WPF: use `Mode=OneWay` em `Run.Text`; não crie estilo implícito global de `TextBlock`.

## Ao terminar
Atualize `CHANGELOG.md` (seção *Não lançado*), marque o item no `ROADMAP.md` e ajuste os `docs/` afetados. Commit em Conventional Commits, em português, numa branch `feat/f5-<descricao>`.
