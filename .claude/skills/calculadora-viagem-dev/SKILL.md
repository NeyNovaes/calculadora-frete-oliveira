---
name: calculadora-viagem-dev
description: Regras de desenvolvimento da Calculadora de Custos de Viagem da Oliveira (WPF, .NET Framework 4.8, C# 7.3, executável único para Windows 7+) e fluxo ROADMAP.md / docs/. Use ao alterar qualquer código em src/ ou tests/, ao executar um item do ROADMAP, ao mexer nas regras de cálculo ou ao gerar o .exe.
---

# Calculadora de Custos de Viagem: regras de desenvolvimento

## Antes de começar
1. Veja a fase atual no `ROADMAP.md`. Trabalhe **só** nos itens dela; ideia nova vai para o Backlog.
2. Leia o documento de `docs/` ligado ao assunto:
   - fórmulas: `05-regras-de-calculo.md`, a fonte oficial; os exemplos 1–4 são testes obrigatórios;
   - camadas e pastas: `06-arquitetura.md`;
   - tela: `09-interface.md`.
3. Use uma branch `feat/f<fase>-<descricao>` (ver `CONTRIBUTING.md`).

## Restrições invioláveis
- **.NET Framework 4.8 + C# 7.3** (configurados em `Directory.Build.props`), porque o app precisa rodar no Windows 7 SP1. Proibido:
  - `record`, `init`, `switch` de expressão, `using` de declaração, tipos de referência anuláveis;
  - geradores de código (source generators);
  - pacotes sem alvo `net4x`;
  - WebView2;
  - APIs exclusivas do Windows 10.
- **Executável único:** o Costura.Fody embute as DLLs. Não use dependências com DLL nativa. A saída de Release não pode ter `.dll`; o CI confere isso.
- **Core puro:** `CalculadoraViagem.Core` não referencia WPF, rede, disco nem `DateTime.Now`. Há um teste que garante isso (`ConfiguracaoProjetoTests`).
- **Dinheiro em `decimal`:** arredonde uma vez por categoria, meio para cima (`MidpointRounding.AwayFromZero`, RN-10).
- **Chave do Google:** nunca no código; guardada com DPAPI.
- **Rede:** o app nunca fecha por erro de rede; o modo de km manual está sempre disponível.

## Camadas
| Projeto | Papel | Pode depender de |
|---|---|---|
| `src/CalculadoraViagem.Core` | Modelos, cálculo, validação, interfaces (`IRotaService`, `IConfigRepository`…) | nada |
| `src/CalculadoraViagem.App` | WPF: `Views/`, `ViewModels/`, `Infraestrutura/` (Google, JSON, DPAPI, PDF, log) | Core |
| `tests/CalculadoraViagem.Core.Tests` | xUnit, só `Assert` (sem FluentAssertions, que tem licença comercial na v8) | Core |
| `tests/CalculadoraViagem.App.Tests` | ViewModels com dublês de `IConfigRepository` e `IDialogos`; `JsonConfigRepository` em pasta temporária | App, Core |

## MVVM
- Base própria e mínima (`ObservableObject` com `Set(ref campo, valor)` e `RelayCommand`), sem CommunityToolkit, Prism ou container de DI.
- Nada de lógica no code-behind. Os ViewModels recebem os serviços pelo construtor, para serem testáveis com dublês.
- Nomes de domínio em **português** (`ParametrosViagem`, `CustoCombustivel`). Textos para o usuário em pt-BR.

## Critério de entrega (obrigatório)
Atalho para os passos 1 a 4: `powershell -ExecutionPolicy Bypass -File ferramentas\verificar.ps1` (deve terminar em `APROVADO`). O CI do GitHub está parado por cobrança da conta, então este script é a verificação oficial.

1. `dotnet build CalculadoraViagem.sln -c Release`: **0 erros e 0 avisos**.
2. `dotnet test CalculadoraViagem.sln -c Release --no-build`: todos os testes passando.
3. `src/CalculadoraViagem.App/bin/Release/net48/` sem nenhum `.dll`.
4. Abrir o `.exe` **copiado sozinho** para uma pasta vazia: a janela abre e mostra o título correto.
5. Regra nova = teste novo, com os números dos exemplos de `docs/05` ao centavo.
6. Atualizar:
   - `CHANGELOG.md` (*Não lançado*);
   - o item no `ROADMAP.md`;
   - os `docs/` afetados.
7. Fazer commit em Conventional Commits em português e terminar a mensagem com a linha de coautoria.

## Testes: como provar que valem
- Os exemplos oficiais ficam em `tests/.../ExemplosOficiais.cs`. Se o `docs/05` mudar, atualize os dois juntos.
- Cobertura: `dotnet test tests/CalculadoraViagem.Core.Tests -c Release --collect:"XPlat Code Coverage"`. Meta ≥ 95% no Core. As linhas `const decimal` aparecem como não cobertas, o que é um artefato.
- Teste que passa de primeira: faça uma **mutação** rápida na regra (ex.: `AwayFromZero` → `ToEven`), veja falhar e restaure.
- Valores esperados vêm do documento, calculados à parte (Python `Decimal` com `ROUND_HALF_UP`), nunca copiados da saída do próprio código.

## Armadilhas já encontradas
- **WPF:**
  - `Run.Text` e `ProgressBar.Value` são TwoWay por padrão; com setter privado o app trava ao abrir. Use `Mode=OneWay`.
  - Não crie estilo global implícito de `TextBlock`, porque ele vaza para os templates.
  - `Run` não herda o idioma de `FrameworkElement`: sem o override de `FrameworkContentElement.LanguageProperty` (em `App.ConfigurarCultura`), `StringFormat=N1` num `Run` sai com ponto.
  - Erro de XAML só aparece ao abrir a janela: abra cada janela nova (UI Automation ou à mão) antes de dar por pronto.
- **Costura/Fody:** no MSBuild 17 o Fody só roda quando há recompilação, e as DLLs voltavam ao lado do `.exe` no segundo build. Por isso `FodyAfterTargets=AfterCompile` e o target `PreservarCacheDoFody` no `.csproj` do App; não remova.
- **Verificação:** o `verificar.ps1` roda o `.exe` com `portable.flag` para não criar dados de teste no `%AppData%` do usuário.
- **Fórmulas:** a cultura pt-BR é configurada em `App.OnStartup`. Nos testes, nunca formate números sem `CultureInfo`.
- **`dotnet sln add` com `--solution-folder`** (SDK 11) pode descartar projetos em silêncio. Use `--in-root` e confira com `dotnet sln list`.
- **API do GitHub por `curl` no Windows:** acentos na linha de comando corrompem o JSON. Grave o corpo num arquivo UTF-8 e envie com `--data-binary @arquivo`.
- **Windows 7:**
  - forçar TLS 1.2 (já está em `App.OnStartup`);
  - sem .NET 4.8, o app mostra um aviso apontando para `dependencias/`;
  - não há PC nem VM com Windows 7: o usuário testa manualmente na Fase 6. Não afirme compatibilidade sem esse teste.
- **Scripts `.ps1` com acento:** grave em UTF-8 **com BOM**, senão o PowerShell 5.1 mostra os acentos quebrados.

## Comunicação
- Português do Brasil.
- Distinga **fato verificado** (build, teste, execução) de **inferência**. Nunca diga "funciona no Windows 7" sem ter testado nele.
