# 🚚 Calculadora de Custos de Viagem — Oliveira

> Aplicativo Windows (um único `.exe`, sem instalação) para estimar, **antes da saída**, quanto custará deslocar veículo(s) e funcionário(s) até um destino: entregas, atendimentos de manutenção e viagens comerciais.

![status](https://img.shields.io/badge/status-em%20desenvolvimento-blue) ![versão](https://img.shields.io/badge/versão-0.3.0-lightgrey) ![windows](https://img.shields.io/badge/Windows-7%20SP1%20a%2011-0078D6) ![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)

---

## 1. Problema

Organizações que realizam deslocamentos precisam de um processo padronizado para prever custos. Sem ele, o setor administrativo só descobre quanto custou uma viagem **depois** que ela aconteceu. Isso dificulta:

- dar preço de frete ou de visita técnica ao cliente;
- aprovar ou negar viagens com base em números;
- comparar opções (1 ou 2 funcionários, carro ou caminhão, bate-volta ou com pernoite).

## 2. Solução

Um programa de janela compacta: **dois cliques no `.exe` e já abre**. O responsável informa **origem, destino, veículo, número de funcionários, dias e preços** (combustível, hotel, alimentação etc.) e recebe na hora:

- a distância da melhor rota (via Google Maps), ou digitada à mão;
- o custo detalhado por categoria (combustível, pedágio, hospedagem, alimentação, horas extras, desgaste do veículo, extras);
- o custo total, o custo por km, por funcionário e por dia;
- o **preço sugerido ao cliente** (custo + 10% de lucro, ajustável);
- um resumo para exportar em PDF, copiar ou enviar por WhatsApp.

## 3. Principais funcionalidades (v1.0)

| # | Funcionalidade | Descrição |
|---|---|---|
| 1 | Rota automática | Origem/destino com sugestões do Google; distância, tempo e pedágio estimado |
| 2 | Distância manual | Alternativa sem internet/Google |
| 3 | Ida e volta | Sempre calculado ida e volta |
| 4 | Veículos | Cadastro com categoria, consumo vazio (km/L), capacidade de carga (kg), combustível, desgaste (R$/km) e lugares. Veículos de exemplo vêm pré-cadastrados |
| 4b | Carga | Ida com 70% da carga do fabricante e volta vazia, ajustando o consumo (editável) |
| 5 | Combustível | Preço por litro de gasolina, etanol e diesel (valor padrão salvo) |
| 6 | Equipe | 1 a 20 funcionários; quarto individual ou compartilhado |
| 7 | Hospedagem | Diária × noites × quartos |
| 8 | Alimentação | Valor por pessoa por dia |
| 9 | Horas extras | Horas estimadas por funcionário × valor da hora extra |
| 10 | Pedágio e extras | Pedágio do Google com multiplicador por veículo (caminhão 2×), estacionamento, outros |
| 11 | Margem de segurança | Contingência de 10% para imprevistos |
| 11b | Preço ao cliente | Custo total + margem de lucro (padrão 10%) |
| 12 | Resumo | Detalhado, exportável em PDF, texto ou WhatsApp |

Próximas versões: [ROADMAP.md](ROADMAP.md).

## 4. Requisitos para usar

| Item | Requisito |
|---|---|
| Sistema | Windows 7 SP1, 8.1, 10 ou 11 (32 ou 64 bits) |
| Runtime | .NET Framework 4.8: já vem no Windows 10 (1903+) e no 11. No Windows 7/8.1 é preciso instalar uma vez. O instalador offline está em [`dependencias/`](dependencias/) |
| Tela | Mínimo 1366×768 (a janela usa cerca de 880×620) |
| Internet | Só para a rota automática; o resto funciona offline |
| Instalação | Nenhuma: copie `CalculadoraViagem.exe` e dê dois cliques |

## 5. Documentação

| Documento | Conteúdo |
|---|---|
| [docs/01-visao-e-escopo.md](docs/01-visao-e-escopo.md) | Visão, objetivos, partes interessadas, escopo e decisões de produto |
| [docs/02-requisitos.md](docs/02-requisitos.md) | Requisitos funcionais, não funcionais e regras de negócio |
| [docs/03-casos-de-uso.md](docs/03-casos-de-uso.md) | Atores, diagrama e especificação dos casos de uso |
| [docs/04-fluxogramas.md](docs/04-fluxogramas.md) | Fluxo do usuário, do cálculo, da rota e estados |
| [docs/05-regras-de-calculo.md](docs/05-regras-de-calculo.md) | Fórmulas oficiais e exemplos numéricos |
| [docs/06-arquitetura.md](docs/06-arquitetura.md) | Stack, C4, camadas, sequência, pastas, build do executável único |
| [docs/07-modelo-de-dados.md](docs/07-modelo-de-dados.md) | Entidades, diagrama de classes e arquivo de configuração |
| [docs/08-integracao-google-maps.md](docs/08-integracao-google-maps.md) | APIs, chave, custos, segurança e fallback |
| [docs/09-interface.md](docs/09-interface.md) | Wireframe da janela compacta, campos e validações |
| [docs/10-plano-de-testes.md](docs/10-plano-de-testes.md) | Estratégia e casos de teste |
| [docs/11-glossario.md](docs/11-glossario.md) | Termos do projeto |
| [docs/adr/](docs/adr/) | Registro das decisões de arquitetura |
| [ROADMAP.md](ROADMAP.md) | Fases e marcos |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Padrões de código, commits e branches |
| [CHANGELOG.md](CHANGELOG.md) | Histórico de versões |
| [prompts/](prompts/) | Modelo de prompt reutilizável para novos projetos |
| [dependencias/](dependencias/) | Instalador offline do .NET Framework 4.8 (Windows 7/8.1) |

## 6. Stack

C# 7.3 · WPF · .NET Framework 4.8 · MVVM (base própria) · Newtonsoft.Json · PDFsharp-MigraDoc · Costura.Fody (embute as DLLs → um único `.exe`) · xUnit · Google Maps Platform (Places API + Routes API via REST).

Motivos em [docs/adr/](docs/adr/).

## 7. Como compilar

Pré-requisitos: .NET SDK 8 ou mais novo e o *.NET Framework 4.8 Developer Pack* (vem com o Visual Studio).

```powershell
dotnet build CalculadoraViagem.sln -c Release
dotnet test  CalculadoraViagem.sln -c Release --no-build

# ou tudo de uma vez (build, testes, executável único e abertura da janela):
powershell -ExecutionPolicy Bypass -File ferramentas\verificar.ps1
# saída: src\CalculadoraViagem.App\bin\Release\net48\CalculadoraViagem.exe
```

O build gera `CalculadoraViagem.exe` com as dependências gerenciadas incorporadas. Os arquivos `.exe.config` e `.pdb` gerados ao lado não são necessários para executar. O CI valida build, testes e executável único; não publica binários.

## 8. Status

As funcionalidades de cálculo, integração com o Google Maps e exportação estão implementadas. A Fase 6 (homologação e publicação) está em andamento. Veja o [ROADMAP.md](ROADMAP.md).

### Versão Android

A pasta [`android/`](android/) tem a versão para celular (Android 8.0 ou mais novo), com as mesmas regras de cálculo. Instalação e compilação em [android/README.md](android/README.md).

## 9. Licença

Este projeto é destinado à apresentação de portfólio. A publicação pública do repositório não concede licença de uso, reprodução ou distribuição; todos os direitos permanecem reservados. As dependências de terceiros mantêm seus próprios termos de licença.
