# ADR-0003 — Executável único com Costura.Fody

- **Status:** Aceito
- **Data:** 2026-12-04

## Contexto
O programa precisa ser **um único arquivo** que abra com dois cliques, sem instalador. O projeto usa algumas bibliotecas (Newtonsoft.Json, CommunityToolkit.Mvvm, PDFsharp) e a biblioteca `Core`, que normalmente geram DLLs separadas.

## Decisão
Usar **Costura.Fody** para embutir todas as DLLs gerenciadas como recurso dentro do `CalculadoraViagem.exe`. Configurações e dados ficam fora do `.exe`, em `%AppData%` ([ADR-0006](0006-persistencia-json-appdata.md)).

## Alternativas consideradas
- **ILMerge / ILRepack:** funcionam, mas têm problemas conhecidos com WPF (recursos XAML).
- **Single-file publish do .NET 8:** exige .NET 8 e Windows 10+ ([ADR-0002](0002-plataforma-wpf-net48.md)).
- **Instalador (MSI/Inno Setup):** contraria o pedido de "dois cliques e abre".

## Consequências
- ✅ Um único arquivo para copiar em qualquer pasta, rede ou pendrive.
- ⚠️ Evitar bibliotecas com DLLs nativas (C/C++), que o Costura não embute de forma simples.
- ⚠️ Antivírus podem desconfiar de `.exe` sem assinatura; recomenda-se assinatura digital.
