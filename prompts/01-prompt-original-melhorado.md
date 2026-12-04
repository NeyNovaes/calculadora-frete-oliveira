# Prompt original (melhorado): Calculadora de Custos de Viagem

> Versão consolidada do pedido inicial, já com as informações dadas durante a conversa (plataforma, janela, cadastro de veículo). Use-a para recomeçar ou explicar o projeto do zero.

---

## Papel
Atue como **analista de sistemas e engenheiro de software sênior**. Primeiro documente o projeto em padrão profissional; só depois desenvolva, fase por fase.

## Contexto
Trabalho numa empresa (Oliveira) que tem **vários veículos** e nenhuma logística sistematizada para **envio de produtos, manutenção em clientes e viagens de vendedores**. O financeiro/administrativo não sabe quanto uma viagem vai custar antes dela acontecer.

## Objetivo
Criar uma **calculadora de custos de viagem** em que o responsável (financeiro/administrativo) preenche poucos campos e descobre quanto a empresa vai gastar para deslocar **1, 2, 3 ou mais funcionários** até um local.

## Plataforma (obrigatório)
- **Windows**, **executável único**: dois cliques e já abre, sem instalação.
- Compatível a partir do **Windows 7** se possível; senão, a partir do Windows 10.
- **Janela compacta**, não precisa ser tela cheia.

## Funcionalidades mínimas
1. **Distância em km**: de preferência pela **API do Google Maps**, digitando as cidades com autocompletar e usando a melhor rota; também deve aceitar a distância digitada à mão.
2. **Cadastro de veículo**: nome e **quantos km o veículo faz com 1 litro** de combustível. Frota atual: 1 caminhão VW 15.180 (3 eixos: 1 dianteiro e 2 traseiros), 1 Sprinter 315, 1 Strada 2025, 1 Saveiro 2022, 1 Ford Ka 2017, 1 Mobi 2017.
3. **Sempre ida e volta.** Carga estimada: **ida com 70% da carga permitida pelo fabricante, volta vazia** (afeta o consumo).
4. Campo para o **valor do combustível**.
5. Campo para a **diária do hotel** e a **estimativa de alimentação** (sem valor padrão; o usuário digita).
6. A empresa não paga ajuda de custo; paga **horas extras** quando a viagem passa do expediente.
7. Desgaste do veículo por km, estimado por categoria.
8. Pedágio pelo Google Maps (caminhão paga a tarifa de carro × nº de eixos: o 15.180, de 3 eixos, paga 3×).
9. Funcionários dividem quarto (2 por quarto).
10. **Preço ao cliente** com 10% de lucro sobre o custo.
11. Aceito sugestões suas de outros custos e recursos (ex.: margem de imprevistos, exportar PDF/WhatsApp, comparar cenários).

## Entregáveis da fase de documentação
Antes de qualquer código, crie na pasta do projeto, em **português do Brasil** e com diagramas **Mermaid**:
- `README.md`, `ROADMAP.md` (fases com Definição de Pronto), `CHANGELOG.md`, `CONTRIBUTING.md`, `CLAUDE.md`
- `docs/`: visão e escopo (com perguntas em aberto), requisitos (RF/RNF/RN com rastreabilidade), casos de uso (diagrama + especificação), fluxogramas e estados, **regras de cálculo com exemplos numéricos**, arquitetura (C4, sequência, pastas, build), modelo de dados, integração com APIs externas, interface (wireframes e validações), plano de testes, glossário
- `docs/adr/`: decisões de arquitetura com alternativas descartadas

## Regras de trabalho
- Desenvolvimento **linear e progressivo**: uma fase por vez, sem fugir do escopo; ideias novas vão para o backlog.
- Recomende a stack e justifique; aponte riscos e perguntas que eu preciso responder.
- Informe os custos de APIs pagas (ex.: Google Maps) e como ficar na faixa gratuita.
- Baixe e deixe na pasta as dependências de instalação necessárias (ex.: instalador offline do runtime para Windows antigo).
- Depois da documentação, aguarde minha validação para começar o desenvolvimento.
- Salve uma cópia melhorada deste prompt em `prompts/` para reutilizar em projetos futuros.
