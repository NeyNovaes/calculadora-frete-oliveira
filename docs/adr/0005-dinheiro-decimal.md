# ADR-0005 — Valores monetários em `decimal`

- **Status:** Aceito
- **Data:** 2026-12-04

## Contexto
`double` gera erros de arredondamento (ex.: 0,1 + 0,2 ≠ 0,3), que somados aparecem como centavos errados no total.

## Decisão
- Todo valor em R$, km, litros e km/L é `decimal`.
- Nenhuma etapa intermediária é arredondada; cada **categoria** é arredondada **uma vez** a 2 casas com `MidpointRounding.AwayFromZero` (RN-10).
- O arredondamento fica num único lugar (`Arredondamento.Moeda(decimal)`).

## Consequências
- ✅ Totais exatos e reproduzíveis nos testes, ao centavo.
- ⚠️ É preciso converter quando a API retorna números `double` (ex.: metros do Google).
