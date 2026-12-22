# 🗺️ Roadmap

Desenvolvimento **linear e progressivo**: cada fase só começa quando a anterior cumpre a sua _Definição de Pronto_ (DoD). Nada de uma fase posterior entra antes da hora; ideias novas vão para o **Backlog** no fim deste arquivo.

Legenda: ⬜ a fazer · 🟨 em andamento · ✅ concluído

```mermaid
gantt
    title Fases do projeto
    dateFormat  YYYY-MM-DD
    axisFormat  %d/%m
    section Fundação
    F0 Documentação              :active, f0, 2026-12-04, 5d
    F1 Setup e exe único         :f1, after f0, 3d
    section v1.0
    F2 Motor de cálculo (Core)   :f2, after f1, 5d
    F3 Janela WPF (km manual)    :f3, after f2, 7d
    F4 Google Maps               :f4, after f3, 5d
    F5 Resumo e exportação       :f5, after f4, 4d
    F6 Homologação e v1.0        :f6, after f5, 5d
    section Evolução
    F7 Histórico e realizado     :f7, after f6, 10d
    F8 Multiusuário              :f8, after f7, 15d
```

> As datas são estimativas para mostrar a sequência; o que manda é a DoD de cada fase.

---

## ✅ Fase 0 — Documentação · `v0.0.x`

**Objetivo:** todo o sistema descrito antes de qualquer código.

- [x] README, ROADMAP, CONTRIBUTING, CHANGELOG
- [x] Visão e escopo · Requisitos · Casos de uso
- [x] Fluxogramas e diagramas de estado
- [x] Regras de cálculo com exemplos numéricos
- [x] Arquitetura (C4, camadas, sequência, pastas, build)
- [x] Modelo de dados · Integração Google Maps · Interface · Plano de testes
- [x] ADRs iniciais
- [x] Decisões de produto documentadas ([visão e escopo](docs/01-visao-e-escopo.md))
- [x] Instalador offline do .NET Framework 4.8 em `dependencias/`
- [x] **Aprovação final** das regras de cálculo e dos 4 exemplos ([05](docs/05-regras-de-calculo.md)) pelo usuário

**DoD:** regras de cálculo e exemplos aprovados por quem vai usar.

## ✅ Fase 1 — Setup e executável único · `v0.1.0`

- [x] Repositório Git + `.gitignore` + `.gitattributes`
- [ ] Proteger a branch `main` no GitHub (ou exigir PR)
- [x] Solução `CalculadoraViagem.sln` com os projetos `Core`, `App` e `Core.Tests`
- [x] WPF .NET Framework 4.8, projetos no formato SDK, `LangVersion 7.3`, `Nullable` desativado (`Directory.Build.props`)
- [x] Costura.Fody configurado → **um único `.exe`** (≈ 45 KB, sem DLLs ao lado)
- [x] Ícone, nome, versão e informações do arquivo; manifesto (sem administrador, DPI por monitor, Windows 7–11)
- [x] Inicialização: cultura pt-BR, TLS 1.2, aviso se faltar o .NET 4.8, log de erros em `%AppData%`
- [x] CI (GitHub Actions `windows-latest`): build Release + testes + conferência de DLLs; não publica binários.
- [x] Verificação local equivalente ao CI: `ferramentas/verificar.ps1` (build sem avisos, testes, executável único, abertura da janela)
- [x] **Prova de execução no Windows 11**: `.exe` copiado sozinho abre a janela compacta
- [ ] ~~Prova de execução no Windows 7 SP1~~ → **adiada para a Fase 6** (teste manual do usuário; não há PC nem VM com Windows 7 agora)
- [x] Skill do projeto em `.claude/skills/calculadora-viagem-dev`

**DoD:** `.exe` único gerado e aberto com sucesso no Windows 10/11, com `ferramentas/verificar.ps1` aprovado. (Windows 7 e CI no GitHub ficam pendentes, por decisão do usuário em 04/12/2026.)

## ✅ Fase 2 — Motor de cálculo (Core) · `v0.2.0`

Regras puras em `CalculadoraViagem.Core`, sem WPF e sem internet, 100% testadas.

- [x] Modelos `ParametrosViagem`, `Veiculo`, `ResultadoCalculo` (+ `DetalheVeiculo` por veículo)
- [x] Validação das entradas com mensagens em português (`ValidadorParametros`)
- [x] Cálculo por categoria: combustível (com carga, RN-19), pedágio (multiplicador), hospedagem, alimentação, horas extras, desgaste, extras, contingência
- [x] Noites e quartos (RN-03, RN-04) · Alertas e bloqueios (RN-13, RN-17)
- [x] Preço ao cliente e lucro (RN-16) · Sugestões por categoria (RN-18) · Carga padrão por tipo de viagem
- [x] Indicadores: por km, por funcionário, por dia
- [x] `decimal` e arredondamento oficial (RN-10)
- [x] Testes com os exemplos de [docs/05-regras-de-calculo.md](docs/05-regras-de-calculo.md): 83 testes; mutações no arredondamento e nos km são detectadas

**DoD:** cobertura ≥ 95% no Core; os exemplos oficiais batem ao centavo. ✅ 95,5% de linhas (100% das executáveis), 98,5% de ramos; Exemplos 1–4 ao centavo.

## ✅ Fase 3 — Janela WPF com km manual · `v0.3.0`

- [x] Janela compacta (≈ 880×620) conforme [docs/09-interface.md](docs/09-interface.md)
- [x] MVVM: `MainViewModel` ligado ao Core; resultado atualiza ao digitar
- [x] Validação visual nos campos; formatação R$ e km em pt-BR
- [x] Cadastro de veículos (categoria com sugestões) e Configurações (valores padrão)
- [x] Frota de exemplo pré-cadastrada na primeira execução, marcada "a conferir"
- [x] Persistência em `%AppData%\Oliveira\CalculadoraViagem\config.json`
- [x] Navegação por teclado (Tab/Enter/Esc) e atalhos (Ctrl+N, Alt+N/V/C)

**DoD:** estimativa completa digitando a distância; testes dos ViewModels passando. ✅ Exemplo 1 digitado na tela dá R$ 1.236,28; 69 testes do App (ViewModels, leitura de números, config.json) e 89 do Core; janelas conferidas por captura de tela no Windows 11.

## 🟨 Fase 4 — Integração Google Maps · `v0.4.0`

- [x] Tela de configuração da chave da API (guardada criptografada com DPAPI)
- [x] Sugestões de endereço (Places Autocomplete, Brasil) ao digitar origem/destino
- [x] Rota (Routes API): distância, duração e pedágio estimado
- [x] TLS 1.2 forçado (necessário no Windows 7)
- [x] Botão "Ver rota no Google Maps" (abre o navegador)
- [x] Erros, tempo limite e queda automática para km manual (RN-09)
- [ ] Teste com chave real: validar rota e pedágio no Brasil. O teste aguarda uma conta de faturamento ativa; sem chave, o programa segue no modo manual.
- [ ] Teste no Windows 7 (usuário, Fase 6)

**DoD:** rota entre duas cidades reais calculada no Windows 7 e no 10/11; sem internet o app continua no modo manual.

## ✅ Fase 5 — Resumo e exportação · `v0.5.0`

Tarefas preparadas para o GitHub Copilot (modo agente no VS Code) nas issues do repositório; regras em `.github/copilot-instructions.md`.

- [x] Exportar PDF do resumo e imprimir
- [x] Copiar resumo em texto · Enviar por WhatsApp (abre `wa.me` no navegador)
- [x] Comparar dois cenários lado a lado

**DoD:** PDF com todos os campos e totais idênticos à tela. ✅ O teste lê o texto desenhado na página do PDF do Exemplo 1 (R$ 1.236,28 e R$ 1.359,91). Implementado pelo GitHub Copilot (issues #1–#3) e revisado pelo Claude.

## 🟨 Fase 6 — Homologação e publicação · `v1.0.0`

- [x] Preparar o repositório para portfólio: generalizar dados de exemplo, reservar direitos autorais e ignorar artefatos locais.
- [ ] Teste com o usuário real e 5 viagens já realizadas — dados fictícios registrados em `docs/12-homologacao.md`; aguardam viagens reais
- [x] Ajustes de usabilidade: janela lembra posição e tamanho; F1/botão Ajuda abre o manual embutido no .exe; versão exibida `v1.0.0-rc.1`
- [x] Testes de `PosicaoJanelaWpf.Valida` e do F1
- [x] Roteiro `docs/12-homologacao.md` com a tabela das 5 viagens (estimado × real, critério ≤ 10%)
- [x] Script `ferramentas/empacotar.ps1` (zip com .exe + manual + LEIA-ME + instalador do .NET)
- [x] Nota de versão `docs/nota-de-versao-v1.0.0-rc.1.md`
- [ ] Teste final em Windows 10 e 11 (DPI 100%, 125%, 150%); Windows 7 excluído desta execução
- [x] Manual do usuário (1 página): `docs/manual/Manual-do-usuario.html` · [ ] nota de versão
- [x] Distribuição do `.exe` (pasta da rede ou pendrive) · [ ] entrega física pendente

**DoD:** estimativas das 5 viagens reais com diferença ≤ 10% do custo real; usuário aprova.

## 🟨 Trilha paralela — Versão Android · `android 0.1.0`

Pedida pelo usuário em 22/12/2026; não altera as fases do programa de Windows. Detalhes em [android/README.md](android/README.md) e no [ADR-0008](docs/adr/0008-versao-android-kotlin.md).

- [x] Regras de cálculo em Kotlin, com os Exemplos 1–4 ao centavo
- [x] Telas: estimativa, resultado, comparação, veículos e configurações
- [x] Rota do Google, WhatsApp, PDF, impressão e backup em `config.json` (código pronto)
- [x] Testes das telas na JVM, sem emulador
- [ ] Teste em um aparelho (lista no `android/README.md`)
- [ ] APK definitivo, com chave de assinatura própria

**DoD:** Exemplo 1 feito em um celular dá R$ 1.236,28, com o PDF compartilhado; usuário aprova.

## ⬜ Fase 7 — Histórico e custo realizado · `v1.1.0`

- [ ] Salvar estimativas (tipo, cliente, data) em banco local SQLite
- [ ] Registrar o custo **realizado** e comparar com o estimado
- [ ] Destinos e funcionários frequentes
- [ ] Exportar histórico para Excel (CSV)

## ⬜ Fase 8 — Multiusuário · `v2.0.0`

- [ ] Banco compartilhado (pasta de rede ou servidor)
- [ ] Usuários e perfis (solicitante, aprovador, administrador)
- [ ] Fluxo de aprovação de viagem
- [ ] Painel de custos por mês, veículo e tipo de viagem
- [ ] Atualização automática do `.exe`

---

## 📥 Backlog (ideias, sem fase definida)

- Lembrar posição e tamanho da janela (docs/09, seção 1)
- Preço médio do combustível automático por região (ANP)
- Rotas com várias entregas (roteirização)
- Integração com abastecimento e manutenção da frota
- Alerta de manutenção preventiva por km
