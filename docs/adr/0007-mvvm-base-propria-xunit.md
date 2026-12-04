# ADR-0007 — MVVM com base própria e testes só com xUnit

- **Status:** Aceito
- **Data:** 2026-12-04

## Contexto
O [ADR-0002](0002-plataforma-wpf-net48.md) fixou C# 7.3 (.NET Framework 4.8). A arquitetura previa CommunityToolkit.Mvvm e FluentAssertions. Na Fase 1 vimos que:
- os geradores de código do CommunityToolkit (`[ObservableProperty]`, `[RelayCommand]`) não funcionam com C# 7.3, e sem eles o pacote traz pouco ganho;
- o FluentAssertions 8 passou a ter licença comercial para uso em empresas;
- o outro projeto WPF do usuário (Alinhador3D) usa uma base MVVM própria, simples e conhecida.

## Decisão
- MVVM com classes próprias em `App/Infraestrutura/Mvvm`: `ObservableObject` (`Set(ref campo, valor)`, `OnPropertyChanged`) e `RelayCommand`.
- Testes com **xUnit** e `Assert` padrão, sem biblioteca de asserções extra.

## Consequências
- ✅ Menos dependências no `.exe` único; nenhum risco de licença.
- ✅ Mesmo padrão do Alinhador3D: quem conhece um projeto entende o outro.
- ⚠️ Um pouco mais de código repetitivo nas propriedades dos ViewModels.
