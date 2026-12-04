# Modelo de prompt: novo projeto com documentação profissional

> Copie, preencha os `[colchetes]`, apague o que não se aplica e envie como primeira mensagem numa pasta vazia.

---

## 1. Papel
Atue como **analista de sistemas e engenheiro de software sênior**. Trabalharemos em duas etapas: **(1) documentação completa em padrão profissional** e **(2) desenvolvimento linear por fases**, só depois que eu aprovar a documentação.

## 2. Contexto do negócio
- Empresa / área: [ramo, tamanho, setor que vai usar]
- Situação atual: [como é feito hoje, planilha, papel, nada]
- Problema / dor: [o que dá errado hoje e qual o impacto]

## 3. Objetivo
[Em 1–3 frases: o que o sistema faz e para quem.]

## 4. Usuários
- Principal: [cargo, nível de familiaridade com computador]
- Secundários: [outros]

## 5. Plataforma e restrições (obrigatório)
- Tipo: [executável Windows único / site / app de celular / sistema web com login / planilha]
- Sistema(s) e versão mínima: [ex.: Windows 7+, Android 10+, navegadores atuais]
- Instalação: [sem instalação, dois cliques / instalador / acesso por link]
- Janela/tela: [compacta / tela cheia / responsiva]
- Internet: [sempre / às vezes / offline]
- Orçamento de operação: [zero / até R$ X por mês]
- Idioma, moeda e formato: [pt-BR, R$]

## 6. Funcionalidades
Obrigatórias:
1. [...]
2. [...]

Desejáveis:
- [...]

Integrações externas: [ex.: Google Maps, WhatsApp, ERP, e-mail]

> Aceito sugestões suas: proponha funcionalidades úteis, mas marque-as como sugestão para eu aprovar.

## 7. Entregáveis da documentação (etapa 1)
Na pasta do projeto, em **português do Brasil**, diagramas em **Mermaid**:

| Arquivo | Conteúdo |
|---|---|
| `README.md` | Problema, solução, funcionalidades, requisitos para usar, índice da documentação, stack, status |
| `ROADMAP.md` | Fases numeradas com checklist e **Definição de Pronto**; Gantt; backlog |
| `CHANGELOG.md` | Keep a Changelog + SemVer |
| `CONTRIBUTING.md` | Princípios, branches, Conventional Commits, padrões de código, DoD |
| `CLAUDE.md` | Contexto curto e restrições invioláveis para o assistente de IA |
| `docs/01-visao-e-escopo.md` | Visão, objetivos com métricas, partes interessadas, escopo dentro/fora, premissas, restrições, **perguntas em aberto** com valor assumido |
| `docs/02-requisitos.md` | RF (MoSCoW + fase), RNF, regras de negócio (RN) e **matriz de rastreabilidade** |
| `docs/03-casos-de-uso.md` | Atores, diagrama, especificação (fluxo principal, alternativo, exceção), histórias de usuário |
| `docs/04-fluxogramas.md` | Fluxo do usuário, fluxos dos processos centrais, diagramas de estado |
| `docs/05-regras-de-*.md` | Fórmulas e regras oficiais com **exemplos numéricos** que viram testes |
| `docs/06-arquitetura.md` | Stack justificada, C4, sequência, pastas, build/distribuição, erros, riscos |
| `docs/07-modelo-de-dados.md` | Diagrama de classes/ER, interfaces, formato dos arquivos/banco |
| `docs/08-integracao-*.md` | APIs externas: chamadas, chave, segurança, custos, erros e fallback |
| `docs/09-interface.md` | Wireframes, validações e mensagens, atalhos, modelos de relatório |
| `docs/10-plano-de-testes.md` | Pirâmide, casos de teste ligados às regras, roteiro manual |
| `docs/11-glossario.md` | Termos do negócio e técnicos |
| `docs/adr/` | Decisões de arquitetura com alternativas descartadas |

## 8. Regras de trabalho
- Desenvolvimento **linear e progressivo**: uma fase por vez; nada de fases futuras antes da hora; ideias novas vão para o backlog.
- Regras de negócio isoladas e testadas antes da interface.
- Recomende a stack adequada às restrições e justifique; aponte riscos.
- Liste as **perguntas em aberto** que eu preciso responder e assuma valores padrão até lá.
- Informe o **custo real** de APIs e serviços pagos e como ficar na faixa gratuita (cotas, alertas).
- Baixe e deixe na pasta as **dependências de instalação** que o usuário final possa precisar (com hash e assinatura conferidos).
- Quando eu responder as perguntas no próprio arquivo, aplique as respostas em **todos** os documentos afetados e recalcule os exemplos.
- Ao terminar a documentação, resuma as decisões e **aguarde minha aprovação** para começar a Fase 1.
- Salve uma cópia melhorada deste prompt em `prompts/`.
