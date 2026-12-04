# ADR-0006 — Persistência em JSON no `%AppData%`

- **Status:** Aceito
- **Data:** 2026-12-04

## Contexto
O v1.0 precisa guardar veículos e valores padrão. Não há histórico nem vários usuários. O `.exe` pode estar numa pasta sem permissão de escrita (ex.: rede, `Arquivos de Programas`).

## Decisão
- Arquivo `config.json` em `%AppData%\Oliveira\CalculadoraViagem\`, com `versaoEsquema` para migrações.
- Gravação atômica (arquivo temporário + troca).
- Chave do Google separada em `segredo.bin` (DPAPI).
- Modo portátil opcional: `portable.flag` ao lado do `.exe` → dados numa pasta `dados\` ao lado dele.

## Alternativas consideradas
- **SQLite:** exagero para poucos registros no v1.0; previsto para o histórico na Fase 7.
- **Registro do Windows:** difícil de copiar e de fazer backup.
- **Ao lado do `.exe`:** falha sem permissão de escrita; vira apenas o modo portátil opcional.

## Consequências
- ✅ Simples, legível, fácil de fazer backup e copiar para outro PC.
- ⚠️ Cada usuário do Windows tem a sua própria configuração (aceitável no v1.0).
