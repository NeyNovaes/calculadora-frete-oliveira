# Guia de Contribuição

Regras para manter o desenvolvimento linear, previsível e dentro do escopo.

## 1. Princípios

1. **Documentação primeiro.** Mudou uma regra? Atualize `docs/` antes (ou junto) do código.
2. **Uma fase por vez.** Só se trabalha em itens da fase atual do [ROADMAP.md](ROADMAP.md). Ideias novas vão para o Backlog.
3. **Core puro.** Toda regra de cálculo fica em `CalculadoraViagem.Core`: sem WPF, sem rede, sem disco, sem `DateTime.Now` escondido.
4. **Testar antes de dizer que está pronto.** Toda regra de negócio tem teste. Bug corrigido ganha um teste que o reproduz.
5. **Dinheiro em `decimal`.** Nunca `double`/`float` para valores em reais.
6. **Compatível com Windows 7.** Nada de APIs ou pacotes que exijam Windows 10 ou .NET Core/.NET 5+.

## 2. Branches

| Branch | Uso |
|---|---|
| `main` | Sempre estável; cada tag gera um `.exe` |
| `feat/f<fase>-<descricao>` | Nova funcionalidade. Ex.: `feat/f2-calculo-combustivel` |
| `fix/<descricao>` | Correção |
| `docs/<descricao>` | Só documentação |

Toda mudança entra na `main` por Pull Request com o CI verde.

## 3. Commits (Conventional Commits, em português)

```
<tipo>(<escopo>): <resumo no imperativo>

feat(calculo): adiciona custo de desgaste por km
fix(rota): trata destino sem rota no Google
docs(regras): corrige exemplo de hospedagem
test(calculo): cobre arredondamento de combustível
```

Tipos: `feat`, `fix`, `docs`, `test`, `refactor`, `style`, `chore`, `ci`, `build`.

## 4. Padrões de código (C#)

- Limite de linguagem **C# 7.3** (padrão do .NET Framework 4.8): nada de `record`, `init` ou `switch` de expressão.
- Nomes de domínio em **português** (`CustoCombustivel`, `ParametrosViagem`); termos do framework em inglês (`INotifyPropertyChanged`, `Command`).
- Convenções .NET: `PascalCase` para tipos, métodos e propriedades; `_camelCase` para campos privados; `camelCase` para variáveis locais.
- Uma classe por arquivo; o nome do arquivo é igual ao da classe.
- **MVVM:** nada de lógica no code-behind (`.xaml.cs`), só o que for puramente visual.
- Métodos do Core documentados com `/// <summary>` citando a regra (`RN-xx`).
- `async`/`await` em chamadas de rede, com `CancellationToken` e tempo limite.
- Analisadores do .NET ativos; build Release sem avisos.

## 5. Definição de Pronto (cada tarefa)

- [ ] Build Release sem erros nem avisos
- [ ] Testes escritos e passando (`dotnet test`)
- [ ] Documentação afetada atualizada
- [ ] `CHANGELOG.md` atualizado em *Não lançado*
- [ ] Item marcado no `ROADMAP.md`
- [ ] Testado manualmente no Windows 10/11 (e no Windows 7 ao fechar a fase)

## 6. Versionamento

SemVer `MAIOR.MENOR.CORREÇÃO`, gravado em `AssemblyVersion`/`FileVersion`. Cada fase fecha com uma tag (`v0.2.0`…). `v1.0.0` = primeira versão em uso real.
