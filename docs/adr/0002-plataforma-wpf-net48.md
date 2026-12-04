# ADR-0002 — Plataforma: WPF com .NET Framework 4.8

- **Status:** Aceito
- **Data:** 2026-12-04

## Contexto
O usuário pediu um **executável único** para **Windows**, que abra com dois cliques, de preferência **a partir do Windows 7** (aceitável a partir do 10), em **janela compacta**. A empresa pode ter computadores antigos.

## Decisão
Aplicativo desktop **WPF** em **C#**, alvo **.NET Framework 4.8**, padrão MVVM.

## Alternativas consideradas

| Opção | Win 7 | Tamanho do .exe | Motivo da rejeição |
|---|---|---|---|
| **WPF .NET Framework 4.8** | ✅ SP1 | ~2–4 MB | **Escolhida** |
| WPF/WinForms .NET 8+ self-contained | ❌ (Win10+) | ~70–150 MB | Sem Windows 7; arquivo grande |
| Electron | ❌ (versões atuais) | ~80–150 MB | Pesado; sem Windows 7 |
| Tauri / WebView2 | ❌ (WebView2 saiu do Win7 em 2023) | ~5–10 MB | Sem Windows 7 |
| WinForms .NET Framework 4.8 | ✅ | ~2 MB | Funciona, mas o visual é mais pobre e o data binding mais fraco que no WPF |
| Página web | ✅ (navegador) | — | Não é executável; depende de hospedagem |

## Consequências
- ✅ Roda do Windows 7 SP1 ao 11, 32 e 64 bits; executável pequeno.
- ✅ O .NET 4.8 já vem no Windows 10 (1903+) e no 11.
- ⚠️ No Windows 7/8.1, o .NET Framework 4.8 precisa ser instalado uma vez.
- ⚠️ C# 7.3 e APIs mais antigas; bibliotecas escolhidas precisam suportar `net48`.
- ⚠️ Se o suporte ao Windows 7 for abandonado no futuro, migrar para .NET 8+ é direto, porque o Core é isolado.
