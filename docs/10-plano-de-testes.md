# 10 — Plano de Testes

## 1. Estratégia

```mermaid
flowchart TB
    A["Manuais / homologação<br/>Windows 7, 10, 11 · usuário real"] --- B
    B["Integração<br/>Google (contrato JSON), persistência, PDF"] --- C
    C["ViewModels<br/>com dublês dos serviços"] --- D
    D["Unitários do Core<br/>regras de cálculo e validação (base da pirâmide)"]
```

| Nível | Ferramenta | Onde | Meta |
|---|---|---|---|
| Unitário (Core) | xUnit | `tests/CalculadoraViagem.Core.Tests` | Cobertura ≥ 95% |
| ViewModel | xUnit + dublês (fakes) de `IRotaService`, `IConfigRepository` | `tests/CalculadoraViagem.App.Tests` | Fluxos principais |
| Integração | xUnit com JSONs gravados do Google | idem | Leitura das respostas sem chamar a internet |
| Manual | Roteiro abaixo | VMs Windows 7 SP1, 10, 11 | 100% do roteiro ao fechar cada fase |

O CI roda unitários e integração a cada push. Os testes **não** chamam o Google de verdade.

**Cobertura** (coverlet):

```powershell
dotnet test tests/CalculadoraViagem.Core.Tests -c Release --collect:"XPlat Code Coverage"
```

> As declarações `const decimal` aparecem como não cobertas no relatório. É um artefato: o compilador copia o valor para quem usa a constante. Fase 2: 95,5% das linhas no relatório bruto, 100% das linhas executáveis, 98,5% dos ramos.

## 2. Casos de teste do cálculo

| ID | Regra | Cenário | Resultado esperado |
|---|---|---|---|
| CT-01 | RN-01 | 300 km, 0 extra | DT = 600 (sempre ida e volta) |
| CT-02 | RN-01 | 300 km, 15 extras | DT = 615 |
| CT-03 | RN-02 | Exemplo 1 (carga 0%) | Combustível R$ 343,09 |
| CT-04 | RN-02/19 | Exemplo 3 (2 veículos, 2 combustíveis, carga 70%) | Combustível R$ 1.126,40 |
| CT-05 | RN-03 | 1 dia, noites não informadas | 0 noites, hospedagem R$ 0,00, hotel não exigido |
| CT-06 | RN-03 | 3 dias, noites informadas = 3 | 3 noites aceitas |
| CT-07 | RN-04 | 3 pessoas, compartilhado, 2/quarto | 2 quartos |
| CT-08 | RN-04 | 3 pessoas, individual | 3 quartos |
| CT-09 | RN-06/12 | Exemplo 3 | Alimentação R$ 630,00; Horas extras R$ 270,00 |
| CT-10 | RN-07 | Pedágio 18, 2 veículos de mult. 1 | R$ 72,00 |
| CT-11 | RN-08 | Exemplo 3 | Desgaste R$ 511,50 |
| CT-12 | RN-10/11 | Exemplo 1 | Contingência R$ 112,39; Total R$ 1.236,28 |
| CT-13 | RN-15/19 | Exemplo 2 | Combustível R$ 411,25; Total R$ 721,61; R$/km 3,01 |
| CT-14 | RN-10 | Valor terminado em 0,005 | Arredonda para cima (meio para cima) |
| CT-15 | RN-13 | 4 funcionários, 1 veículo de 2 lugares | Alerta de lotação |
| CT-16 | RN-16 | Exemplos 1 a 4 | Preço ao cliente R$ 1.359,91 / 793,77 / 3.938,43 / 1.595,33 |
| CT-17 | Validação | Consumo = 0 | Erro no campo consumo; sem divisão por zero |
| CT-18 | Validação | Noites > dias | Erro no campo noites |
| CT-19 | Validação | Nenhum veículo | Erro "Selecione pelo menos um veículo." |

## 3. Casos de teste de integração e ViewModel

| ID | Cenário | Esperado |
|---|---|---|
| CT-20 | `IRotaService` lança erro de rede | Modo manual ativo, aviso exibido, app segue |
| CT-21 | JSON real do Routes com `distanceMeters=300000` | DistanciaIdaKm = 300,0 |
| CT-22 | JSON sem `tollInfo` | PedagioIdaEstimado = null, campo manual |
| CT-23 | HTTP 403 | Mensagem de chave inválida |
| CT-24 | Digitação rápida "C", "Ca", "Cam", "Camp" | Uma única chamada de sugestão (debounce) |
| CT-25 | `config.json` ausente | Configuração padrão criada |
| CT-26 | `config.json` corrompido | Backup do arquivo + padrões + aviso |
| CT-27 | Salvar e recarregar configuração | Dados idênticos |
| CT-28 | Chave salva com DPAPI e lida de volta | Mesma chave; arquivo não contém o texto puro |
| CT-29 | Gerar texto do Exemplo 1 | Texto igual ao modelo de [09-interface.md](09-interface.md#7-modelo-do-resumo-pdf--texto) |
| CT-38 | Comparar Exemplo 3 com uma picape apenas | Diferenças por categoria em R$ e percentual conferidas ao centavo |
| CT-30 | Cadastrar veículo com consumo 11,5 e usar na estimativa | Aparece na lista, selecionado, cálculo usa 11,5 |
| CT-31 | Excluir veículo selecionado | Sai da seleção; recalcula |
| CT-32 | Noites > 0 e diária do hotel vazia; alimentação vazia | Erros "Informe a diária do hotel" e "Informe a alimentação" |
| CT-33 | Exemplo 4 (caminhão 3 eixos, mult. 3) | Pedágio R$ 73,80; Total R$ 1.565,36 |
| CT-34 | Carga ida 70% e volta 0% em caminhão de exemplo (4,5 km/L, perda 30%) | km/L ida 3,555; volta 4,5; carga estimada = 70% da capacidade em kg |
| CT-35 | Primeira execução | Frota de 6 veículos pré-cadastrada, todos "a conferir" |
| CT-37 | Nova estimativa: trocar tipo para Vendas e depois para Entrega | Carga da ida muda de 40% para 70% (se o usuário não alterou) |
| CT-36 | Trocar categoria no cadastro | Desgaste, perda com carga e multiplicador sugeridos são preenchidos |

## 4. Roteiro manual (homologação)

| # | Passo | OK |
|---|---|---|
| M-01 | Copiar o `.exe` para a área de trabalho e abrir com dois cliques, sem instalar | ☐ |
| M-02 | Primeira execução: assistente inicial aparece | ☐ |
| M-03 | Cadastrar veículo pelo botão "+ Cadastrar" | ☐ |
| M-04 | Calcular rota entre duas cidades reais | ☐ |
| M-05 | Desligar a internet e calcular com km manual | ☐ |
| M-06 | Reproduzir os Exemplos 1 a 4 e conferir os totais | ☐ |
| M-07 | Exportar PDF e conferir com a tela | ☐ |
| M-08 | Copiar texto e colar no WhatsApp | ☐ |
| M-09 | Fechar e reabrir: veículos e padrões continuam | ☐ |
| M-10 | Janela cabe em 1366×768 com escala 100%, 125% e 150% | ☐ |
| M-11 | Navegar o formulário inteiro só com o teclado | ☐ |
| M-12 | Repetir M-01 a M-09 no Windows 7 SP1, 10 e 11 | ☐ |
| M-13 | Comparar 5 viagens reais: diferença ≤ 10% | ☐ |
