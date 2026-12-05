# 01 — Visão e Escopo

| Campo               | Valor                                      |
| ------------------- | ------------------------------------------ |
| Projeto             | Calculadora de Custos de Viagem — Oliveira |
| Versão do documento | 1.1                                        |
| Data                | 04/12/2026                                 |
| Status              | Definição de produto |

## 1. Contexto

O aplicativo demonstra três tipos de deslocamento:

1. **Entrega** de produtos a clientes;
2. **Manutenção / assistência técnica** em clientes;
3. **Viagens comerciais** de vendedores.

Os veículos pré-cadastrados são exemplos genéricos, com valores estimados e editáveis. Não representam a frota de uma empresa específica.

O problema abordado é a falta de uma estimativa padronizada antes da viagem, quando custos como combustível, hospedagem e alimentação ainda são incertos.

## 2. Declaração do problema

|                           |                                                                                              |
| ------------------------- | -------------------------------------------------------------------------------------------- |
| **O problema de**         | não saber antes quanto custa uma viagem                                                      |
| **afeta**                 | o financeiro/administrativo, os gestores e indiretamente os clientes                         |
| **cujo impacto é**        | fretes e visitas cobrados abaixo do custo, decisões sem base em números e surpresas no caixa |
| **uma boa solução seria** | uma calculadora simples que dá o custo estimado e detalhado em menos de 2 minutos            |

## 3. Visão do produto

> **Para** equipes administrativas que precisam estimar deslocamentos, **a** Calculadora de Custos de Viagem **é** um aplicativo Windows de executável único (abre com dois cliques, sem instalação) **que** estima o custo de uma viagem a partir da rota e de poucos campos. **Diferente de** planilhas avulsas ou contas de cabeça, **ela** usa a rota do Google Maps ou distância manual e gera um resumo pronto para compartilhar.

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
- **Cadastro de veículos** (nome, categoria, combustível, quantos km faz com 1 litro vazio, capacidade de carga, perda de rendimento com carga, desgaste por km, lugares, multiplicador de pedágio), com exemplos genéricos pré-cadastrados;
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
- Alerta de limite de horas de direção (fora do escopo atual).

## 7. Premissas

- O usuário pode ter acesso à internet para usar a rota automática;
- Uma conta Google Cloud com faturamento ativo pode ser necessária para usar as APIs de rota;
- Consumo médio de cada veículo é conhecido ou pode ser estimado;
- Preços de combustível, hotel e alimentação são informados pelo usuário (com valores padrão salvos).

## 8. Restrições

- Ferramenta interna, em português do Brasil, moeda R$;
- **Executável único** (`.exe`), sem instalador: dois cliques e abre;
- **Windows 7 SP1 a Windows 11** (32 e 64 bits); no Windows 7/8.1 exige o .NET Framework 4.8 instalado uma vez;
- **Janela compacta** (≈ 880×620), sem tela cheia, cabendo em monitores 1366×768;
- Custo de operação próximo de zero (uso dentro da cota gratuita do Google);
- Celular fora do escopo.

## 9. Decisões de produto

Os valores abaixo são padrões demonstrativos, configuráveis no aplicativo, e não descrevem a política de uma empresa específica.

| Tema | Decisão de produto |
|---|---|
| Cálculo da rota | Ida e volta; rota automática opcional ou distância manual |
| Carga | Percentuais iniciais por tipo de viagem, editáveis pelo usuário |
| Veículos | Exemplos genéricos por categoria, com dados estimados e editáveis |
| Custos variáveis | Combustível, hospedagem, alimentação, horas extras e extras informados pelo usuário |
| Contingência e preço | Padrões demonstrativos de 10%, ajustáveis nas configurações e por viagem |
| Pedágio | Tarifa de carro multiplicada pelo fator configurável do veículo |
| Rede | Erros de conexão mantêm disponível o modo de distância manual |
