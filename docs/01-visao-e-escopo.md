# 01 — Visão e Escopo

| Campo               | Valor                                      |
| ------------------- | ------------------------------------------ |
| Projeto             | Calculadora de Custos de Viagem — Oliveira |
| Versão do documento | 1.1                                        |
| Data                | 04/12/2026                                 |
| Status              | Validado com o usuário (respostas P1–P11)  |

## 1. Contexto

A empresa possui uma frota própria usada em três tipos de deslocamento:

1. **Entrega** de produtos a clientes;
2. **Manutenção / assistência técnica** em clientes;
3. **Viagens comerciais** de vendedores.

A frota atual (dez/2026): 1 caminhão VW 15.180 (3 eixos: 1 dianteiro e 2 traseiros), 1 van Sprinter 315, 1 Strada 2025, 1 Saveiro 2022, 1 Ford Ka 2017 e 1 Fiat Mobi 2017.

Não existe processo nem ferramenta para prever o custo dessas viagens. O valor só é conhecido depois, pelas notas de combustível, hotel e alimentação.

## 2. Declaração do problema

|                           |                                                                                              |
| ------------------------- | -------------------------------------------------------------------------------------------- |
| **O problema de**         | não saber antes quanto custa uma viagem                                                      |
| **afeta**                 | o financeiro/administrativo, os gestores e indiretamente os clientes                         |
| **cujo impacto é**        | fretes e visitas cobrados abaixo do custo, decisões sem base em números e surpresas no caixa |
| **uma boa solução seria** | uma calculadora simples que dá o custo estimado e detalhado em menos de 2 minutos            |

## 3. Visão do produto

> **Para** o financeiro/administrativo da Oliveira, **que** precisa decidir e precificar deslocamentos, **a** Calculadora de Custos de Viagem **é** um aplicativo Windows de executável único (abre com dois cliques, sem instalação) **que** estima o custo completo de uma viagem a partir da rota e de poucos campos. **Diferente de** planilhas avulsas ou contas de cabeça, **ela** usa a rota real do Google Maps, regras de cálculo únicas para toda a empresa e gera um resumo pronto para compartilhar.

## 4. Objetivos e métricas de sucesso

| Objetivo       | Métrica                              | Meta                                       |
| -------------- | ------------------------------------ | ------------------------------------------ |
| Estimar rápido | Tempo para gerar uma estimativa      | ≤ 2 min                                    |
| Estimar bem    | Diferença entre estimado e realizado | ≤ 10% (v1.0)                               |
| Padronizar     | Viagens com estimativa prévia        | 100% das viagens com pernoite após 3 meses |
| Ser fácil      | Usuário usa sem treinamento formal   | Aprovado na homologação                    |

## 5. Partes interessadas

| Parte                              | Papel                         | Interesse                                        |
| ---------------------------------- | ----------------------------- | ------------------------------------------------ |
| Financeiro / Administrativo        | Usuário principal             | Prever custos, aprovar viagens, precificar frete |
| Diretoria / Gestão                 | Patrocinador                  | Controle de despesas, visão do custo da frota    |
| Vendedores / Técnicos / Motoristas | Usuários secundários (futuro) | Solicitar viagem, saber o orçamento disponível   |
| Clientes                           | Indireto                      | Receber preço de frete/visita coerente           |
| Desenvolvedor                      | Construção e manutenção       | Escopo claro, regras estáveis                    |

## 6. Escopo

### 6.1 Dentro do escopo (v1.0)

- Cálculo de rota (distância e tempo) com Google Maps, ou distância digitada à mão;
- **Sempre ida e volta** (não existe cálculo só de ida);
- **Carga:** ida com 70% da capacidade de carga do fabricante e volta vazia, ajustando o consumo de combustível (padrões editáveis por viagem);
- **Cadastro de veículos** (nome, categoria, combustível, quantos km faz com 1 litro vazio, capacidade de carga do fabricante, perda de rendimento com carga, desgaste por km, lugares, multiplicador de pedágio), com a frota atual já pré-cadastrada;
- Um ou mais veículos por viagem;
- Preço do combustível por tipo (gasolina, etanol, diesel);
- 1 a N funcionários, dias de viagem e noites de hospedagem;
- Hospedagem com quarto individual ou compartilhado;
- Alimentação por pessoa por dia;
- Horas extras estimadas dos funcionários (quando a viagem passa do expediente);
- Pedágio, estacionamento e outros custos;
- Margem de contingência;
- **Preço sugerido ao cliente** (custo total + margem de lucro, padrão 10%);
- Resumo detalhado, exportação PDF e compartilhamento;
- Valores padrão salvos no próprio computador.

### 6.2 Fora do escopo (v1.0)

- Login, perfis de usuário e aprovação de viagens (Fase 8);
- Histórico de viagens e custo realizado (Fase 7);
- Roteirização com várias entregas otimizadas;
- Controle de abastecimento, manutenção ou rastreamento da frota;
- Emissão de documentos fiscais (CT-e, MDF-e) ou cálculo de frete pela tabela ANTT;
- Salário normal e encargos trabalhistas dos funcionários (só as horas extras entram no custo);
- Alerta de limite de horas de direção (a empresa não usa esse limite, resposta P8).

## 7. Premissas

- O usuário tem acesso à internet na maior parte do tempo;
- A empresa criará uma conta no Google Cloud com faturamento ativo (há cota gratuita mensal);
- Consumo médio de cada veículo é conhecido ou pode ser estimado;
- Preços de combustível, hotel e alimentação são informados pelo usuário (com valores padrão salvos).

## 8. Restrições

- Ferramenta interna, em português do Brasil, moeda R$;
- **Executável único** (`.exe`), sem instalador: dois cliques e abre;
- **Windows 7 SP1 a Windows 11** (32 e 64 bits); no Windows 7/8.1 exige o .NET Framework 4.8 instalado uma vez;
- **Janela compacta** (≈ 880×620), sem tela cheia, cabendo em monitores 1366×768;
- Custo de operação próximo de zero (uso dentro da cota gratuita do Google);
- Celular fora do escopo.

## 9. Respostas e decisões

Perguntas respondidas pelo usuário em 04/12/2026 e a decisão que cada resposta gerou na documentação:

| #   | Pergunta | Resposta | Decisão aplicada |
| --- | --- | --- | --- |
| P1  | A empresa paga diária/ajuda de custo em dinheiro? | Não. Paga apenas horas extras, quando passa do expediente | Campo "ajuda de custo" removido. Entra **horas extras**: horas estimadas por funcionário × valor da hora extra (RN-12) |
| P2  | Funcionários dividem quarto? | Sim, 2 por quarto | Padrão: compartilhado, 2 por quarto (editável) |
| P3  | Consumo e combustível de cada veículo? | Cadastro manual | Cadastro manual, com a frota já pré-cadastrada com **estimativas** para conferir ([05](05-regras-de-calculo.md#5-frota-inicial-pré-cadastrada)) |
| P4  | Incluir desgaste do veículo? | Sim, por veículo, com valores estimados por categoria | Campo **categoria** no veículo (leve, picape, van, caminhão) com desgaste padrão por categoria, editável |
| P5  | Margem de contingência? | Sem valor definido; o sistema propõe | **10%** padrão, editável. Revisar com o custo realizado na Fase 7 |
| P6  | Padrões de hotel e alimentação? | Sem padrão; o usuário digita | Campos começam **vazios** e são obrigatórios (hotel só quando há noites) |
| P7  | Caminhão paga pedágio por eixo? | VW 15.180, 3 eixos (1 dianteiro e 2 traseiros; retificado em 04/12/2026, antes informado como 2 eixos); usar o pedágio do Google | Pedágio vem do Google (valor de carro). Cada veículo tem um **multiplicador de pedágio**: caminhão 2 eixos = 2×, caminhão 3 eixos = 3× (RN-07). O 15.180 entra na categoria "Caminhão 3 eixos" |
| P8  | Limite de horas de direção? | Não | Alerta de jornada (antiga RN-14) **removido** |
| P9  | Usar para cobrar o cliente? | Sim, com 10% de lucro | Novo resultado: **preço sugerido ao cliente** = total × (1 + margem de lucro); margem padrão 10% (RN-16) |
| P10 | Há Windows 7? | Não sabe; deixar as dependências na pasta | Mantido o suporte ao Windows 7 SP1. Instalador offline do .NET Framework 4.8 baixado em [`dependencias/`](../dependencias/) |
| P12 | Carga dos veículos? | Ida com 70% da carga permitida pelo fabricante, volta vazia; cálculo sempre ida e volta | Novas regras RN-01 (sempre ida e volta) e RN-19 (consumo ajustado pela carga). Veículo ganha capacidade de carga (kg) e perda de rendimento com carga |
| P13 | Carga em viagens de vendas? Sprinter tem rodagem dupla? | Vendedores levam scanners: ida com 40%. Sprinter tem 1 pneu atrás de cada lado | Padrão da ida por tipo de viagem: vendas 40%, demais 70%. Sprinter com multiplicador de pedágio 1 |
| P11 | Quem paga o Google? | Por enquanto, cota gratuita; informar os custos | Uso dentro da cota gratuita, com cotas diárias que impedem cobrança. Custos em [08](08-integracao-google-maps.md#4-custos) |
