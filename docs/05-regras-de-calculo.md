# 05 — Regras de Cálculo

> **Fonte oficial** das fórmulas. O código do `CalculadoraViagem.Core` e os testes seguem este documento. Se o código e o documento divergirem, vale o documento e o código é corrigido (ou o documento é revisado e aprovado antes).
>
> Versão 1.2: inclui as respostas  de [01-visao-e-escopo.md](01-visao-e-escopo.md#9-respostas-e-decisões) e as regras de **ida e volta obrigatória** e **carga (ida 70%, volta vazia)**.

## 1. Entradas

| Símbolo | Campo | Unidade | Validação | Padrão |
|---|---|---|---|---|
| `D` | Distância de ida (rota) | km | > 0, ≤ 10.000 | — |
| — | Ida e volta | — | **sempre** (não há opção "só ida") | — |
| `Kx` | Km extras no destino (rodados com a carga da ida) | km | ≥ 0 | 0 |
| `CI` | Carga na ida, % da capacidade do fabricante | % | 0 a 100 | **70** (entrega, manutenção, outro) · **40** (vendas) |
| `CV` | Carga na volta, % da capacidade do fabricante | % | 0 a 100 | **0** (vazio) |
| `V[]` | Veículos selecionados | lista | ≥ 1 | — |
| `V.cat` | Categoria do veículo | leve/picape/van/caminhão | — | — |
| `V.c` | Consumo **vazio** (km com 1 litro, sem carga) | km/L | > 0, ≤ 50 | — |
| `V.cap` | Capacidade de carga do fabricante (carga útil) | kg | > 0 | — |
| `V.r` | Perda de rendimento com carga máxima | % | 0 a 60 | pela categoria (seção 4) |
| `V.comb` | Combustível do veículo | gasolina/etanol/diesel | — | — |
| `V.d` | Desgaste do veículo | R$/km | ≥ 0 | pela categoria (seção 4) |
| `V.mp` | Multiplicador de pedágio | × | 1 a 9 | pela categoria (seção 4) |
| `V.l` | Lugares | pessoas | ≥ 1 | — |
| `P[comb]` | Preço do litro por combustível | R$/L | > 0 (combustíveis em uso) | config. |
| `F` | Funcionários | pessoas | 1 a 20 | 1 |
| `Dias` | Dias de viagem | dias | 1 a 60 | 1 |
| `N` | Noites de hospedagem | noites | 0 ≤ N ≤ Dias | Dias − 1 |
| `Q` | Tipo de quarto | individual/compartilhado | — | compartilhado |
| `PQ` | Pessoas por quarto | pessoas | 1 a 4 | 2 |
| `H` | Diária do hotel (por quarto) | R$ | ≥ 0; **obrigatória se N > 0** | **vazio** () |
| `A` | Alimentação por pessoa/dia | R$ | ≥ 0; **obrigatória** | **vazio** () |
| `HE` | Horas extras estimadas por funcionário (viagem toda) | h | 0 a 200 | 0 |
| `VHE` | Valor da hora extra | R$/h | ≥ 0 | config. |
| `Pd` | Pedágio da ida, valor de carro | R$ | ≥ 0 | Google ou 0,00 |
| `Est` | Estacionamento (total) | R$ | ≥ 0 | 0,00 |
| `Out` | Outros custos (total) | R$ | ≥ 0 | 0,00 |
| `Ct` | Contingência | % | 0 a 50 | **10** () |
| `ML` | Margem de lucro | % | 0 a 200 | **10** () |

## 2. Fórmulas

| Regra | Fórmula |
|---|---|
| **RN-01** Distância total (sempre ida e volta) | `DT = 2 × D + Kx` |
| **RN-19** Consumo com carga | `c(carga) = V.c × (1 − V.r × carga%)` → `cIda = c(CI)`, `cVolta = c(CV)` |
| **RN-02** Combustível | `Litros(V) = (D + Kx) ÷ cIda + D ÷ cVolta` · `Comb = Σ Litros(V) × P[V.comb]` |
| Carga estimada (informativo) | `CargaKg = V.cap × CI` (ex.: 70% de 650 kg = 455 kg) |
| **RN-03** Noites | `N = Dias − 1` se o usuário não alterou; senão o valor informado (0 ≤ N ≤ Dias) |
| **RN-04** Quartos | `Quartos = F` (individual) · `Quartos = ⌈F ÷ PQ⌉` (compartilhado) |
| **RN-05** Hospedagem | `Hosp = N × Quartos × H` |
| **RN-06** Alimentação | `Alim = F × Dias × A` |
| **RN-12** Horas extras | `HExt = F × HE × VHE` |
| **RN-07** Pedágio | `Ped = Pd × 2 × Σ V.mp` |
| **RN-08** Desgaste | `Desg = Σ (DT × V.d)` para cada veículo |
| Extras | `Ext = Est + Out` |
| **RN-10** Arredondamento | Cada categoria (`Comb`, `Ped`, `Hosp`, `Alim`, `HExt`, `Desg`, `Ext`) é calculada em `decimal` sem arredondar etapas intermediárias e arredondada **uma vez** a 2 casas, meio para cima |
| Subtotal | `Sub = Comb + Ped + Hosp + Alim + HExt + Desg + Ext` |
| **RN-11** Contingência | `Cont = arred(Sub × Ct ÷ 100)` |
| **RN-15** Total (custo) | `Total = Sub + Cont` |
| **RN-16** Preço ao cliente | `Preco = arred(Total × (1 + ML ÷ 100))` · `Lucro = Preco − Total` |
| Indicadores | `R$/km = arred(Total ÷ DT)` · `R$/funcionário = arred(Total ÷ F)` · `R$/dia = arred(Total ÷ Dias)` |
| Litros (informativo) | `Σ Litros(V)`, exibido com 1 casa decimal |

### Alertas e bloqueios

| Regra | Condição | Tipo | Mensagem |
|---|---|---|---|
| **RN-13** Lotação | `F > Σ V.l` | Alerta | "Há mais funcionários (F) do que lugares nos veículos (L)." |
| **RN-17** Hotel | `N > 0` e `H` vazio | Bloqueia | "Informe a diária do hotel." |
| **RN-17** Alimentação | `A` vazio | Bloqueia | "Informe a alimentação por pessoa/dia (pode ser 0)." |
| Noites | `N > Dias` | Bloqueia | "Noites não podem ser maiores que os dias de viagem." |
| Veículo a conferir | veículo pré-cadastrado ainda não revisado | Alerta | "Os dados do veículo X são estimativas. Confira em Veículos." |

### Observações

- **Pedágio:** o Google estima o pedágio de **veículo de passeio**. Para caminhão e vans de rodagem dupla, o multiplicador do veículo ajusta o valor (no Brasil, o veículo comercial paga a tarifa de carro multiplicada pelo número de eixos: 2 eixos = 2×, 3 eixos = 3×). O usuário pode corrigir o valor à mão.
- **Horas extras:** o usuário estima as horas que passam do expediente na viagem inteira, por funcionário. O tempo de direção do Google aparece ao lado do campo como referência.
- **Preço ao cliente:** aplica-se a entregas e manutenções cobradas do cliente. Em viagens de vendas é só informativo.
- **Consumo e carga:** cadastre o consumo **vazio** de estrada. O sistema aplica a perda de rendimento proporcional à carga: ida com 70% da capacidade do fabricante, volta vazia. A perda com carga máxima (`V.r`) é sugerida pela categoria e deve ser ajustada com a experiência dos motoristas.
- **Carga por viagem:** o padrão da ida depende do tipo de viagem: **70%** em entrega, manutenção e outro; **40%** em vendas (padrão demonstrativo). A volta é 0%. Os valores podem ser alterados em cada estimativa (ex.: vendedor sem equipamento → ida 0%).

## 3. Exemplos oficiais (viram testes automatizados)

> Todos os exemplos são de ida e volta. Em todos, a volta é vazia (CV = 0%).

### Exemplo 1 — Viagem de vendas sem equipamento (ida alterada para 0%)

| Entrada | Valor |
|---|---|
| Distância ida | 300 km, 0 km extras |
| Carga | ida **0%** (o padrão de vendas é 40%; aqui o usuário alterou porque o vendedor foi sem equipamento), volta 0% |
| Veículo | Picape (picape), gasolina, 11 km/L vazio, perda 15%, desgaste R$ 0,35/km, mult. pedágio 1, 2 lugares |
| Gasolina | R$ 6,29/L |
| Funcionários / dias / noites | 2 / 2 / 1 (padrão) |
| Quarto | compartilhado, 2 por quarto → 1 quarto |
| Hotel / alimentação | R$ 180,00 / R$ 80,00 |
| Horas extras | 0 h |
| Pedágio ida / estacionamento / outros | R$ 25,40 / R$ 20,00 / R$ 0,00 |
| Contingência / margem de lucro | 10% / 10% |

| Cálculo | Valor |
|---|---|
| DT = 2 × 300 | 600 km |
| cIda = cVolta = 11 × (1 − 0,15 × 0) | 11 km/L |
| Litros = 300 ÷ 11 + 300 ÷ 11 | 54,5 L |
| Combustível = 54,5454… × 6,29 = 343,0909… | **R$ 343,09** |
| Pedágio = 25,40 × 2 × 1 | **R$ 50,80** |
| Hospedagem = 1 × 1 × 180 | **R$ 180,00** |
| Alimentação = 2 × 2 × 80 | **R$ 320,00** |
| Horas extras | **R$ 0,00** |
| Desgaste = 600 × 0,35 | **R$ 210,00** |
| Extras = 20 + 0 | **R$ 20,00** |
| **Subtotal** | **R$ 1.123,89** |
| Contingência = 1.123,89 × 10% = 112,389 | **R$ 112,39** |
| **Total (custo)** | **R$ 1.236,28** |
| Preço ao cliente = 1.236,28 × 1,10 = 1.359,908 | **R$ 1.359,91** (lucro R$ 123,63) |
| R$/km = 1.236,28 ÷ 600 | R$ 2,06 |
| R$/funcionário = R$/dia = 1.236,28 ÷ 2 | R$ 618,14 |

### Exemplo 2 — Entrega bate-volta de caminhão, sem pedágio

| Entrada | Valor |
|---|---|
| Distância ida | 120 km |
| Carga | ida 70% (padrão), volta 0% |
| Veículo | Caminhão 3/4, diesel, 4 km/L vazio, perda 30%, desgaste R$ 0,90/km, mult. pedágio 2, 3 lugares |
| Diesel | R$ 6,05/L |
| Funcionários / dias / noites | 1 / 1 / 0 (hotel não exigido) |
| Alimentação | R$ 60,00 |
| Horas extras, pedágio, extras | 0 |
| Contingência / margem de lucro | 5% / 10% |

| Cálculo | Valor |
|---|---|
| DT = 2 × 120 | 240 km |
| cIda = 4 × (1 − 0,30 × 0,70) | 3,16 km/L |
| cVolta | 4 km/L |
| Litros = 120 ÷ 3,16 + 120 ÷ 4 = 37,9747… + 30 | 68,0 L |
| Combustível = 67,9747… × 6,05 = 411,2468… | **R$ 411,25** |
| Hospedagem (0 noites) | **R$ 0,00** |
| Alimentação = 1 × 1 × 60 | **R$ 60,00** |
| Desgaste = 240 × 0,90 | **R$ 216,00** |
| **Subtotal** | **R$ 687,25** |
| Contingência 5% = 34,3625 | **R$ 34,36** |
| **Total (custo)** | **R$ 721,61** |
| Preço ao cliente = 721,61 × 1,10 = 793,771 | **R$ 793,77** (lucro R$ 72,16) |
| R$/km = 721,61 ÷ 240 = 3,0067… | R$ 3,01 |

### Exemplo 3 — Manutenção com 3 técnicos e 2 veículos

| Entrada | Valor |
|---|---|
| Distância ida | 450 km, 30 km extras no destino |
| Carga | ida 70%, volta 0% |
| Veículo A | Picape (picape), gasolina, 10 km/L vazio, perda 15%, desgaste R$ 0,30/km, mult. 1, 2 lugares |
| Veículo B | Veículo leve de exemplo (leve), etanol, 8 km/L vazio, perda 10%, desgaste R$ 0,25/km, mult. 1, 5 lugares |
| Gasolina / etanol | R$ 6,29 / R$ 4,19 |
| Funcionários / dias / noites | 3 / 3 / 2 |
| Quarto | compartilhado, 2 por quarto → ⌈3 ÷ 2⌉ = 2 quartos |
| Hotel / alimentação | R$ 150,00 / R$ 70,00 |
| Horas extras | 2 h por funcionário × R$ 45,00/h |
| Pedágio ida / estacionamento / outros | R$ 18,00 / R$ 0,00 / R$ 45,00 |
| Contingência / margem de lucro | 10% / 10% |

| Cálculo | Valor |
|---|---|
| DT = 2 × 450 + 30 | 930 km |
| A: cIda = 10 × (1 − 0,15 × 0,70) = 8,95 · cVolta = 10 | |
| A: Litros = 480 ÷ 8,95 + 450 ÷ 10 = 53,6313… + 45 = 98,6313… → × 6,29 | 620,3908… |
| B: cIda = 8 × (1 − 0,10 × 0,70) = 7,44 · cVolta = 8 | |
| B: Litros = 480 ÷ 7,44 + 450 ÷ 8 = 64,5161… + 56,25 = 120,7661… → × 4,19 | 506,0101… |
| Combustível = 620,3908… + 506,0101… = 1.126,4009… | **R$ 1.126,40** |
| Pedágio = 18 × 2 × (1 + 1) | **R$ 72,00** |
| Hospedagem = 2 × 2 × 150 | **R$ 600,00** |
| Alimentação = 3 × 3 × 70 | **R$ 630,00** |
| Horas extras = 3 × 2 × 45 | **R$ 270,00** |
| Desgaste = 930 × 0,30 + 930 × 0,25 = 279 + 232,50 | **R$ 511,50** |
| Extras | **R$ 45,00** |
| **Subtotal** | **R$ 3.254,90** |
| Contingência 10% = 325,49 | **R$ 325,49** |
| **Total (custo)** | **R$ 3.580,39** |
| Preço ao cliente = 3.580,39 × 1,10 = 3.938,429 | **R$ 3.938,43** (lucro R$ 358,04) |
| R$/km = 3.580,39 ÷ 930 = 3,8499… | R$ 3,85 |
| R$/funcionário = R$/dia = 3.580,39 ÷ 3 = 1.193,463… | R$ 1.193,46 |
| Litros = 98,6313… + 120,7661… | 219,4 L |
| Lugares = 7 ≥ 3 funcionários | sem alerta |

### Exemplo 4 — Entrega com o caminhão de exemplo (3 eixos) e pedágio (multiplicador 3)

| Entrada | Valor |
|---|---|
| Distância ida | 200 km |
| Carga | ida 70%, volta 0% |
| Veículo | caminhão de exemplo (caminhão 3 eixos), diesel, 4,5 km/L vazio, perda 30%, desgaste R$ 1,15/km, mult. pedágio 3, 3 lugares |
| Diesel | R$ 6,05/L |
| Funcionários / dias / noites | 2 / 1 / 0 |
| Alimentação | R$ 50,00 |
| Horas extras | 3 h por funcionário × R$ 30,00/h |
| Pedágio ida (Google, carro) | R$ 12,30 |
| Contingência / margem de lucro | 10% / 10% |

| Cálculo | Valor |
|---|---|
| DT = 2 × 200 | 400 km |
| cIda = 4,5 × (1 − 0,30 × 0,70) = 3,555 · cVolta = 4,5 | |
| Litros = 200 ÷ 3,555 + 200 ÷ 4,5 = 56,2588… + 44,4444… = 100,7032… | 100,7 L |
| Combustível = 100,7032… × 6,05 = 609,2546… | **R$ 609,25** |
| Pedágio = 12,30 × 2 × 3 | **R$ 73,80** |
| Hospedagem (0 noites) | **R$ 0,00** |
| Alimentação = 2 × 1 × 50 | **R$ 100,00** |
| Horas extras = 2 × 3 × 30 | **R$ 180,00** |
| Desgaste = 400 × 1,15 | **R$ 460,00** |
| **Subtotal** | **R$ 1.423,05** |
| Contingência 10% = 142,305 | **R$ 142,31** |
| **Total (custo)** | **R$ 1.565,36** |
| Preço ao cliente = 1.565,36 × 1,10 = 1.721,896 | **R$ 1.721,90** (lucro R$ 156,54) |
| R$/km = 1.565,36 ÷ 400 = 3,9134 | R$ 3,91 |
| R$/funcionário = 1.565,36 ÷ 2 | R$ 782,68 |
| Carga estimada na ida | 70% da capacidade do caminhão de exemplo |

## 4. Valores sugeridos por categoria (, )

Ao escolher a categoria no cadastro, o sistema **sugere** desgaste, perda de rendimento com carga e multiplicador de pedágio. O usuário pode alterar.

| Categoria | Desgaste (R$/km) | Perda de rendimento com carga máxima | Mult. pedágio | Base da estimativa |
|---|---|---|---|---|
| Leve (hatch/sedã) | 0,25 | 10% | 1 | Pneus, óleo, revisões e depreciação de carro popular |
| Picape leve | 0,30 | 15% | 1 | Idem, com uso de carga |
| Van / utilitário | 0,55 | 20% | 1 (2 se rodagem traseira dupla) | Pneus e revisões mais caros, depreciação maior |
| Caminhão 2 eixos | 0,95 | 30% | 2 | Pneus de carga, óleo diesel em volume, manutenção pesada |
| Caminhão 3 eixos | 1,15 | 30% | 3 | Como o de 2 eixos, com 4 pneus a mais e o eixo extra para manter |

> **Desgaste real de um veículo:** (gasto do último ano com pneus + óleo/filtros + revisões/manutenção + depreciação do ano) ÷ km rodados no ano.
>
> **Perda de rendimento real:** compare o km/L de uma viagem vazia com o de uma viagem com carga máxima. Ex.: vazio 4,5 km/L e cheio 3,2 km/L → perda = 1 − 3,2 ÷ 4,5 ≈ 29%.

## 5. Frota inicial pré-cadastrada

Na primeira execução, o programa cadastra a frota informada () com os valores abaixo, todos marcados **"a conferir"** até o usuário revisar e salvar cada um. São **estimativas**: consumo vazio de estrada e capacidade de carga útil típica do modelo. Devem ser trocados pelo consumo medido e pela carga útil do documento/manual de cada veículo.

| Veículo | Categoria | Combustível | km/L vazio (estim.) | Capacidade de carga (estim.) | Carga na ida (70%) | Perda c/ carga máx. | Desgaste R$/km | Mult. pedágio | Lugares |
|---|---|---|---|---|---|---|---|---|---|
| Caminhão de exemplo | Caminhão 3 eixos | Diesel | 4,5 | 9.500 kg | 6.650 kg | 30% | 1,15 | 3 | 3 |
| Van de exemplo | Van | Diesel | 9,0 | 1.500 kg | 1.050 kg | 20% | 0,55 | 1 (rodagem simples) | 3 |
| Picape de exemplo | Picape | Gasolina | 12,0 | 650 kg | 455 kg | 15% | 0,30 | 1 | 2 |
| Picape de exemplo | Picape | Gasolina | 11,0 | 700 kg | 490 kg | 15% | 0,30 | 1 | 2 |
| Veículo leve de exemplo | Leve | Gasolina | 12,5 | 400 kg | 280 kg | 10% | 0,25 | 1 | 5 |
| Veículo leve de exemplo | Leve | Gasolina | 13,0 | 400 kg | 280 kg | 10% | 0,25 | 1 | 5 |

> Veículos flex: cadastre com o combustível que normalmente é usado. Se abastecer com etanol, troque o combustível e o consumo (o etanol rende cerca de 70% da gasolina).
>
> Em carros leves, a "capacidade de carga" do fabricante inclui os passageiros.

## 6. Formatação

- Moeda: `R$ 1.234,56` (cultura `pt-BR`).
- Distância: `1.234,5 km` (1 casa decimal); litros: `54,5 L`.
- Duração: `5 h 40 min`.
- Campos numéricos usam vírgula como separador decimal.
