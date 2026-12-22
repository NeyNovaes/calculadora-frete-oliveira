# Changelog

Todas as mudanças relevantes deste projeto ficam registradas aqui.

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e versionamento [SemVer](https://semver.org/lang/pt-BR/).

## [Não lançado]

### Alterado
- Dados de frota e homologação substituídos por exemplos genéricos para apresentação pública do portfólio.
- README esclarece que o repositório não concede licença de uso; artefatos locais de distribuição são ignorados pelo Git e o CI não publica binários.
- O pacote distribuível inclui os avisos MIT do Newtonsoft.Json, PDFsharp e MigraDoc Foundation.

### Adicionado (versão Android 0.1.0)
- App Android em `android/` (Kotlin e Jetpack Compose, Android 8.0+), com as mesmas regras de cálculo, cadastro de veículos, configurações, rota do Google, comparação, texto, WhatsApp, PDF e impressão. O programa de Windows não mudou.
- Importar e exportar o `config.json` no celular, no mesmo formato do Windows.
- Testes das regras (Exemplos 1–4 ao centavo) e das telas, sem emulador. Falta conferir em um aparelho.

### Adicionado (Fase 6, em andamento)
- Botão Limpar na barra da janela para zerar os campos da estimativa atual e limpar a comparação.
- Janela principal lembra posição e tamanho (volta ao centro se o monitor não existir mais).
- Manual do usuário de 1 página (`docs/manual/Manual-do-usuario.html`), embutido no .exe e aberto pelo F1 ou pelo botão Ajuda.
- Versão `1.0.0-rc.1` exibida na janela.
- Testes automatizados da posição da janela e da abertura do manual pelo F1.
- Roteiro de homologação em `docs/12-homologacao.md`, nota de versão e pacote distribuível gerado por `ferramentas/empacotar.ps1`.
- Roteiro preenchido com cinco exemplos fictícios de viagens; não substitui a homologação real nem a aprovação do usuário.

## [0.5.0] — 2026-12-04
Fase 5 (resumo e exportação) e código da Fase 4 (Google Maps), que ainda aguarda a chave com faturamento ativo para o teste real.

### Corrigido (revisão do código do Copilot)
- PDF: o teste encontrava os totais só nos metadados do arquivo; agora lê o texto desenhado na página. O teste da versão para o cliente passava sem verificar nada (texto Unicode codificado); com fonte WinAnsi o conteúdo fica legível e o teste confere de fato.
- Resumo: consumo com casas decimais ("12,5 km/L", antes arredondado para "13").
- Comparar: o primeiro clique só guarda o cenário A, em vez de abrir uma comparação de A com ele mesmo.
- Botões do painel de resultado quebram linha e cabem na janela compacta; impressão com fonte monoespaçada (pontilhados alinhados); abrir o PDF salvo direto pelo caminho do arquivo.

### Adicionado
- Fase 5.3: comparação A × B em janela modal, com categorias lado a lado, diferença em reais e percentual, indicação do cenário mais barato e ações Limpar comparação/Trocar A pelo atual.
- Fase 5.2: exportação PDF com PDFsharp-MigraDoc, SaveFileDialog em Documentos/Estimativas de Viagem, opção de abrir o arquivo e impressão pelo PrintDialog/FlowDocument no Windows 7+. Testes do PDF incluem os totais R$ 1.236,28 e R$ 1.359,91 do Exemplo 1.
- Fase 5.1: resumo textual completo da estimativa, versão para o cliente, botão Copiar (Ctrl+Shift+C) e envio pelo WhatsApp Web/Desktop. `IExportService` e `ResumoTexto` ficam no Core puro, testados pelo CT-29.
- Rota automática pelo Google (Fase 4): sugestões de endereço ao digitar origem e destino (a partir de 3 letras, 300 ms após a última tecla), distância, tempo de direção e pedágio da ida preenchidos sozinhos, cache das rotas na sessão.
- Botão "Ver rota no Google Maps" (abre o navegador, sem custo) e botão "Tentar de novo".
- Aba "Google" nas Configurações: colar, testar, salvar e remover a chave. A chave fica em `segredo.bin`, criptografada com DPAPI, e a tela mostra só os 4 últimos caracteres.
- Sem chave, sem internet, chave inválida, cota esgotada, tempo esgotado ou sem rota: mensagem clara e o programa segue no modo manual.
- 55 testes novos (serviço do Google com respostas simuladas, chave criptografada, autocompletar, rota na tela).

## [0.3.0] — 2026-12-04
Fase 3: janela com km manual.

### Adicionado
- Janela principal completa: formulário à esquerda e resultado ao vivo à direita, com custo total, preço ao cliente, indicadores, alertas e lista do que falta preencher.
- Campos com borda vermelha e dica quando inválidos; aceitam vírgula ou ponto decimal e selecionam o texto ao receber foco.
- Janelas Veículos (Novo, Editar, Excluir; situação "OK" ou "a conferir"), Cadastrar/Editar veículo (sugestões pela categoria) e Configurações (valores padrão e Sobre).
- Configuração em `config.json` (gravação atômica; arquivo danificado vira cópia e o programa volta aos padrões com aviso).
- Frota atual pré-cadastrada na primeira execução, marcada "a conferir".
- Os preços de combustível digitados viram o novo padrão.
- Projeto de testes `CalculadoraViagem.App.Tests` (69 testes).
- Categoria "Caminhão 3 eixos" (desgaste R$ 1,15/km, perda 30%, pedágio 3×).

### Alterado
- Exemplo de caminhão atualizado para a categoria de 3 eixos e pedágio 3×. O Exemplo 4 foi recalculado.
- `ferramentas/verificar.ps1` abre o `.exe` em modo portátil (não mexe no `%AppData%`) e confere a criação do `config.json`.

### Corrigido
- Build incremental voltava a copiar as DLLs para o lado do `.exe` (Fody não rodava sem recompilação). Agora o Fody roda em todo build.

## [0.2.0] — 2026-12-04
Fases 0, 1 e 2: documentação, executável único e motor de cálculo.

### Adicionado
- Documentação inicial do projeto (Fase 0): README, ROADMAP, CONTRIBUTING, visão e escopo, requisitos, casos de uso, fluxogramas, regras de cálculo, arquitetura, modelo de dados, integração Google Maps, interface, plano de testes, glossário e ADRs 0001–0006.
- Definida a plataforma: aplicativo Windows de executável único (WPF, .NET Framework 4.8), Windows 7 SP1 a 11, janela compacta.
- Regras de horas extras, categorias de veículo, pedágio, hospedagem, alimentação e preço ao cliente documentadas; exemplos de veículos são genéricos.
- Cálculo sempre de ida e volta; carga na ida de 70% da capacidade do fabricante (40% em viagens de vendas) e volta vazia, com consumo ajustado pela carga (RN-19).
- Exemplos oficiais de cálculo recalculados e Exemplo 4 (caminhão com pedágio) adicionado.
- Custos do Google Maps documentados, com cotas diárias para ficar na faixa gratuita.
- Instalador offline do .NET Framework 4.8 em `dependencias/`.
- Modelo de prompt reutilizável para novos projetos em `prompts/`.

### Adicionado (Fase 1)
- Solução `CalculadoraViagem.sln`: projetos Core, App (WPF) e Core.Tests (xUnit), .NET Framework 4.8 / C# 7.3.
- Executável único com Costura.Fody, ícone, manifesto (Windows 7–11, DPI por monitor, sem administrador).
- Inicialização com cultura pt-BR, TLS 1.2, verificação do .NET 4.8 e log de erros.
- Janela compacta inicial (880×620) com informações do ambiente.
- CI no GitHub Actions gerando o `.exe` como artefato.
- ADR-0007: MVVM com base própria e testes só com xUnit.
- Skill do projeto `calculadora-viagem-dev`.
- Script `ferramentas/verificar.ps1`: verificação local equivalente ao CI.

### Adicionado (Fase 2)
- Motor de cálculo no Core: `CalculadoraCustos`, `ValidadorParametros`, `Arredondamento`, `SugestaoCategoria`, `ValoresPadrao`.
- Modelos `ParametrosViagem`, `Veiculo`, `ResultadoCalculo` e `DetalheVeiculo`.
- 83 testes (Exemplos 1–4 ao centavo, regras, validações, textos); cobertura de 95,5% das linhas e 98,5% dos ramos.

### Removido
- Alerta de limite de horas de direção (RN-14).
- Opção "só ida".
