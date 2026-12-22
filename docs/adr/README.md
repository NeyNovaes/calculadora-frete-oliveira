# Registro de Decisões de Arquitetura (ADR)

Cada decisão técnica importante vira um arquivo curto e numerado. Uma decisão aceita não é apagada: se mudar, cria-se um novo ADR que **substitui** o anterior.

| ADR | Título | Status |
|---|---|---|
| [0001](0001-registrar-decisoes.md) | Registrar decisões de arquitetura | Aceito |
| [0002](0002-plataforma-wpf-net48.md) | Plataforma: WPF com .NET Framework 4.8 | Aceito |
| [0003](0003-executavel-unico-costura.md) | Executável único com Costura.Fody | Aceito |
| [0004](0004-google-maps-rest.md) | Google Maps via REST, sem mapa embutido | Aceito |
| [0005](0005-dinheiro-decimal.md) | Valores monetários em `decimal` | Aceito |
| [0006](0006-persistencia-json-appdata.md) | Persistência em JSON no `%AppData%` | Aceito |
| [0007](0007-mvvm-base-propria-xunit.md) | MVVM com base própria e testes só com xUnit | Aceito |
| [0008](0008-versao-android-kotlin.md) | Versão Android nativa em Kotlin, com regras portadas | Aceito |

## Modelo

```markdown
# ADR-NNNN — Título

- **Status:** Proposto | Aceito | Substituído por ADR-XXXX
- **Data:** AAAA-MM-DD

## Contexto
O problema e as forças envolvidas.

## Decisão
O que foi decidido.

## Alternativas consideradas
Opções e por que foram descartadas.

## Consequências
Ganhos, custos e riscos.
```
