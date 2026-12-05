# 02 — Requisitos

Prioridade (MoSCoW): **M** = obrigatório no v1.0 · **S** = deveria ter · **C** = poderia ter · **W** = não agora.

## 1. Requisitos Funcionais (RF)

### Rota

| ID | Requisito | Prior. | Fase |
|---|---|---|---|
| RF-01 | Informar **origem** e **destino** com autocompletar de endereços/cidades do Brasil | M | 4 |
| RF-02 | Calcular **distância (km)** e **tempo** da melhor rota de carro | M | 4 |
| RF-03 | Permitir **digitar a distância** manualmente, sem usar o mapa | M | 3 |
| RF-04 | Calcular **sempre ida e volta** (não há opção só de ida) | M | 3 |
| RF-15 | Informar a **carga na ida e na volta** em % da capacidade do fabricante (padrão da ida: 70% em entrega/manutenção/outro, 40% em vendas; volta 0%) e mostrar a carga estimada em kg | M | 3 |
| RF-05 | Informar **km extras** de deslocamento no destino | S | 3 |
| RF-06 | Botão **"Ver rota no Google Maps"** que abre a rota no navegador padrão | S | 4 |
| RF-07 | Trazer **pedágio estimado** da rota quando o Google informar | S | 4 |
| RF-08 | Adicionar **paradas intermediárias** | C | 4 |

### Veículos e combustível

| ID | Requisito | Prior. | Fase |
|---|---|---|---|
| RF-10 | **Cadastrar veículo**: nome, placa (opcional), **categoria** (leve, picape, van, caminhão), combustível, **consumo vazio (quantos km faz com 1 litro)**, **capacidade de carga do fabricante (kg)**, perda de rendimento com carga máxima (%, sugerida pela categoria), custo de desgaste R$/km (sugerido pela categoria), lugares, multiplicador de pedágio (sugerido pela categoria). Acesso direto por um botão "+ Cadastrar veículo" na tela principal | M | 3 |
| RF-13 | Editar e excluir veículos cadastrados | M | 3 |
| RF-14 | Na primeira execução, **pré-cadastrar veículos de exemplo** com valores estimados, marcados "a conferir" | S | 3 |
| RF-11 | Selecionar **um ou mais veículos** para a viagem | M | 3 |
| RF-12 | Informar o **preço do litro** de cada combustível usado, com valor padrão salvo | M | 3 |

### Equipe, hospedagem e alimentação

| ID | Requisito | Prior. | Fase |
|---|---|---|---|
| RF-20 | Informar **número de funcionários** (1 a 20) | M | 3 |
| RF-21 | Informar **dias de viagem**; noites calculadas automaticamente (dias − 1) e editáveis | M | 3 |
| RF-22 | Informar **valor da diária de hotel** por quarto (sem valor padrão; obrigatório quando há noites) | M | 3 |
| RF-23 | Escolher quarto **individual** ou **compartilhado** (pessoas por quarto) | S | 3 |
| RF-24 | Informar **estimativa de alimentação** por pessoa por dia (sem valor padrão; obrigatório, aceita 0) | M | 3 |
| RF-25 | Informar **horas extras estimadas** por funcionário e o **valor da hora extra** | S | 3 |

### Extras e resultado

| ID | Requisito | Prior. | Fase |
|---|---|---|---|
| RF-30 | Informar **pedágio** (ida), **estacionamento** e **outros custos** | M | 3 |
| RF-31 | Informar **margem de contingência** em % (padrão 10%) | S | 3 |
| RF-32 | Mostrar custo **por categoria**, **subtotal**, **contingência** e **total** | M | 3 |
| RF-33 | Mostrar **custo por km**, **por funcionário** e **por dia** | S | 3 |
| RF-34 | Atualizar o resultado **em tempo real** ao alterar campos | S | 3 |
| RF-35 | **Exportar PDF** do resumo | M | 5 |
| RF-36 | **Copiar** resumo em texto e **enviar por WhatsApp** (abre o WhatsApp Web/Desktop) | S | 5 |
| RF-42 | **Imprimir** o resumo | C | 5 |
| RF-37 | **Comparar** dois cenários lado a lado | C | 5 |
| RF-38 | Informar **tipo de viagem** (entrega, manutenção, vendas) e descrição | S | 3 |
| RF-39 | Botão **limpar** / nova estimativa | M | 3 |
| RF-44 | Mostrar o **preço sugerido ao cliente** = total + margem de lucro em % (padrão 10%) | M | 3 |

### Configurações

| ID | Requisito | Prior. | Fase |
|---|---|---|---|
| RF-40 | Salvar **valores padrão** (preços dos combustíveis, valor da hora extra, contingência, margem de lucro, pessoas por quarto, cidade-sede). Hotel e alimentação **não** têm padrão | S | 3 |
| RF-41 | Exportar/importar configurações em arquivo JSON (backup ou cópia para outro PC) | C | 3 |
| RF-43 | Informar a **chave da API do Google** em Configurações | M | 4 |

### Futuro (W no v1.0)

| ID | Requisito | Fase |
|---|---|---|
| RF-50 | Salvar histórico de estimativas | 7 |
| RF-51 | Registrar custo realizado e comparar | 7 |
| RF-52 | Login, perfis e aprovação | 8 |
| RF-53 | Painel de custos por período, veículo e tipo | 8 |

## 2. Requisitos Não Funcionais (RNF)

| ID | Categoria | Requisito |
|---|---|---|
| RNF-01 | Desempenho | Abre em < 3 s; resultado recalculado em < 100 ms após digitar; rota do Google em < 3 s |
| RNF-02 | Usabilidade | Estimativa completa em ≤ 2 min por um usuário novo; idioma pt-BR; formato R$ 1.234,56 e 1.234,5 km |
| RNF-03 | Janela | Compacta, ≈ 880×620, centralizada, redimensionável com mínimo de 820×580; cabe em telas 1366×768; nítida com escala de 100% a 150% |
| RNF-04 | Acessibilidade | Ordem de Tab lógica, atalhos (Ctrl+N nova, Ctrl+P PDF), rótulos claros, contraste ≥ 4,5:1 |
| RNF-05 | Compatibilidade | Windows 7 SP1, 8.1, 10 e 11, 32 e 64 bits, com .NET Framework 4.8 |
| RNF-06 | Confiabilidade | Sem Google (erro, cota, sem internet) o programa continua no modo manual; nunca fecha por erro de rede |
| RNF-07 | Precisão | Valores monetários em `decimal`, sem erro de ponto flutuante |
| RNF-08 | Segurança | Chave do Google fora do código-fonte, guardada criptografada (DPAPI) no perfil do usuário; restrita às APIs usadas e com cota diária |
| RNF-09 | Privacidade | Dados ficam no computador; só origem/destino são enviados ao Google |
| RNF-10 | Manutenibilidade | Regras de cálculo isoladas em `CalculadoraViagem.Core`, com cobertura ≥ 95%; MVVM na interface |
| RNF-11 | Custo | Operação dentro da cota gratuita do Google Maps para o volume esperado (< 1.000 rotas/mês) |
| RNF-12 | Distribuição | **Um único `.exe`** (≤ 10 MB), sem instalador e sem direitos de administrador; configurações em `%AppData%` |
| RNF-13 | Robustez | Erros inesperados registrados em log (`%AppData%\…\logs`) e exibidos com mensagem amigável |

## 3. Regras de Negócio (RN)

Fórmulas detalhadas em [05-regras-de-calculo.md](05-regras-de-calculo.md).

| ID | Regra |
|---|---|
| RN-01 | Distância total = distância da rota × 2 (sempre ida e volta) + km extras |
| RN-02 | Combustível por veículo = (km de ida + extras) ÷ consumo com a carga da ida + km de volta ÷ consumo com a carga da volta, × preço do litro |
| RN-03 | Noites = dias − 1 (bate-volta = 1 dia, 0 noites). O usuário pode alterar, sem passar de `dias` |
| RN-04 | Quartos = funcionários (individual) ou ⌈funcionários ÷ pessoas por quarto⌉ (compartilhado) |
| RN-05 | Hospedagem = noites × quartos × diária do hotel |
| RN-06 | Alimentação = funcionários × dias × valor por pessoa/dia |
| RN-07 | Pedágio = pedágio da ida (valor de carro) × 2 × soma dos multiplicadores de pedágio dos veículos (carro = 1; caminhão 2 eixos = 2; caminhão 3 eixos = 3) |
| RN-08 | Desgaste por veículo = distância total × custo de desgaste R$/km do veículo |
| RN-09 | Sem rota do Google, o usuário digita a distância e o cálculo segue normalmente |
| RN-10 | Valores em `decimal`; cada categoria arredondada uma vez a 2 casas, meio para cima (`MidpointRounding.AwayFromZero`) |
| RN-11 | Contingência = subtotal × % de contingência |
| RN-12 | Horas extras = funcionários × horas extras estimadas por funcionário × valor da hora extra |
| RN-13 | Se funcionários > lugares somados dos veículos, mostrar **alerta** (não bloqueia) |
| RN-14 | *Cancelada*; alerta de limite de horas de direção fora do escopo atual |
| RN-15 | Total = subtotal + contingência; indicadores (por km, por funcionário, por dia) usam o total |
| RN-16 | Preço sugerido ao cliente = total × (1 + margem de lucro %); lucro = preço − total |
| RN-17 | Diária do hotel obrigatória quando noites > 0; alimentação sempre obrigatória (aceita 0) |
| RN-18 | Desgaste, perda de rendimento com carga e multiplicador de pedágio são sugeridos pela categoria do veículo e podem ser alterados |
| RN-19 | Consumo com carga = consumo vazio × (1 − perda com carga máxima × % de carga). Padrão da ida: 70% (entrega, manutenção, outro) ou 40% (vendas); volta 0% |

## 4. Rastreabilidade

| Regra | Requisitos | Caso de uso | Testes |
|---|---|---|---|
| RN-01 | RF-02, RF-03, RF-04, RF-05 | UC-01, UC-02 | CT-01, CT-02 |
| RN-02, RN-19 | RF-10, RF-11, RF-12, RF-15 | UC-01, UC-04 | CT-03, CT-04, CT-30, CT-34 |
| RN-03, RN-04, RN-05, RN-17 | RF-21, RF-22, RF-23, RF-24 | UC-01 | CT-05 a CT-08, CT-32 |
| RN-06, RN-12 | RF-24, RF-25 | UC-01 | CT-09 |
| RN-07, RN-18 | RF-07, RF-10, RF-30 | UC-01, UC-02, UC-04 | CT-10, CT-33 |
| RN-08 | RF-10 | UC-01 | CT-11 |
| RN-09 | RF-03 | UC-03 | CT-20 |
| RN-10, RN-11, RN-15 | RF-31, RF-32, RF-33 | UC-01 | CT-12, CT-13, CT-14 |
| RN-13 | RF-20 | UC-01 | CT-15 |
| RN-16 | RF-44 | UC-01 | CT-16 |
