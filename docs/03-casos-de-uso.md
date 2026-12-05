# 03 — Casos de Uso

## 1. Atores

| Ator | Tipo | Descrição |
|---|---|---|
| **Responsável Financeiro/Administrativo** | Primário | Faz estimativas, mantém cadastros e valores padrão |
| **Gestor** | Secundário | Recebe o resumo para aprovar a viagem (fora do sistema no v1.0) |
| **Google Maps Platform** | Sistema externo | Fornece autocompletar, rota, distância, tempo e pedágio |

## 2. Diagrama de casos de uso

```mermaid
flowchart LR
    U(["👤 Responsável<br/>Financeiro/Adm."])
    G(["👤 Gestor"])
    GM[["🌐 Google Maps<br/>Platform"]]

    subgraph Sistema["Calculadora de Custos de Viagem"]
        UC01(("UC-01<br/>Estimar custo<br/>da viagem"))
        UC02(("UC-02<br/>Calcular rota<br/>automática"))
        UC03(("UC-03<br/>Informar distância<br/>manual"))
        UC04(("UC-04<br/>Cadastrar /<br/>gerenciar veículos"))
        UC05(("UC-05<br/>Configurar<br/>valores padrão"))
        UC06(("UC-06<br/>Exportar /<br/>compartilhar resumo"))
        UC07(("UC-07<br/>Comparar<br/>cenários"))
    end

    U --- UC01
    U --- UC04
    U --- UC05
    U --- UC06
    U --- UC07
    UC01 -. "«include»" .-> UC02
    UC03 -. "«extend»<br/>(sem rota)" .-> UC01
    UC02 --- GM
    UC06 --- G
```

## 3. Especificações

### UC-01 — Estimar custo da viagem

| Campo | Descrição |
|---|---|
| **Ator** | Responsável Financeiro/Administrativo |
| **Objetivo** | Saber o custo total e detalhado de uma viagem antes de autorizá-la |
| **Pré-condições** | Pelo menos um veículo cadastrado |
| **Pós-condições** | Resumo de custos exibido na tela |
| **Gatilho** | Pedido de entrega, manutenção ou viagem de vendas |

**Fluxo principal**

1. O usuário abre o programa (dois cliques no `.exe`).
2. O sistema carrega os valores padrão (preços dos combustíveis, hora extra, contingência, margem de lucro). Hotel e alimentação começam vazios.
3. O usuário informa tipo de viagem e descrição (opcional).
4. O usuário informa origem e destino → **UC-02**.
5. O sistema mostra distância e tempo; o cálculo é sempre de ida e volta.
6. O usuário seleciona o(s) veículo(s) e confere a carga (padrão: ida 70% da capacidade, volta vazia). Se o veículo não existir, clica em "+ Cadastrar veículo" → **UC-04** e volta já com ele selecionado.
7. O usuário confere/ajusta o preço do combustível.
8. O usuário informa número de funcionários e dias de viagem.
9. O sistema calcula noites (RN-03) e quartos (RN-04).
10. O usuário informa diária do hotel e alimentação, e confere horas extras, pedágio, extras, contingência e margem de lucro.
11. O sistema calcula e exibe custos por categoria, subtotal, contingência, total, **preço sugerido ao cliente** e indicadores (RN-01 a RN-18).
12. O usuário pode exportar ou compartilhar → **UC-06**.

**Fluxos alternativos**

- **A1 — Rota indisponível (passo 4):** Google com erro/sem internet → sistema avisa e abre o modo manual → **UC-03**.
- **A2 — Bate-volta (passo 8):** dias = 1 → noites = 0 → hospedagem = R$ 0,00 e diária do hotel deixa de ser obrigatória.
- **A3 — Ajuste de noites (passo 9):** usuário altera noites (0 ≤ noites ≤ dias).
- **A4 — Carga diferente (passo 6):** usuário altera a carga da ida ou da volta (ex.: vendas sem mercadoria → ida 0%; volta trazendo material → volta 50%).

**Fluxos de exceção**

- **E1 — Campo inválido:** valor negativo, vazio obrigatório ou consumo = 0 → mensagem no campo; resultado mostra "Preencha os campos destacados".
- **E2 — Lotação (RN-13):** funcionários > lugares → alerta amarelo, cálculo continua.
- **E3 — Veículo a conferir:** veículo pré-cadastrado ainda não revisado → alerta "dados estimados", cálculo continua.

### UC-02 — Calcular rota automática

| Campo | Descrição |
|---|---|
| **Ator** | Responsável (primário), Google Maps (secundário) |
| **Pré-condições** | Internet e chave do Google válidas |
| **Pós-condições** | Distância (km), duração e pedágio estimado (se houver) preenchidos |

1. O usuário digita parte do nome da origem.
2. O sistema sugere endereços/cidades (Places Autocomplete, Brasil).
3. O usuário escolhe a origem; repete para o destino.
4. O sistema solicita a rota (Routes API, modo carro).
5. O sistema exibe distância, duração e pedágio estimado, e libera o botão "Ver rota no Google Maps" (abre o navegador).

- **A1 — Paradas:** o usuário adiciona paradas; a rota passa por elas na ordem informada.
- **E1 — Sem rota (ex.: ilha):** mensagem "Não há rota de carro entre estes pontos" → UC-03.
- **E2 — Cota/erro:** mensagem amigável → UC-03.

### UC-03 — Informar distância manual

1. O usuário ativa "Digitar distância".
2. Informa os km de ida (> 0).
3. O cálculo segue normalmente (RN-09); duração e pedágio ficam manuais.

### UC-04 — Cadastrar / gerenciar veículos

| Campo | Descrição |
|---|---|
| **Ator** | Responsável Financeiro/Administrativo |
| **Objetivo** | Ter os veículos da frota com o consumo real para o cálculo do combustível |
| **Pós-condições** | Veículo salvo e disponível para seleção |

**Fluxo principal (cadastrar)**

1. O usuário clica em **"+ Cadastrar veículo"** (tela principal) ou abre o menu "Veículos".
2. O sistema abre uma janela pequena com os campos:
   - **Nome / modelo** (obrigatório). Ex.: "Picape de exemplo"
   - **Placa** (opcional)
   - **Categoria** (leve, picape, van, caminhão 2 eixos, caminhão 3 eixos): preenche as sugestões de desgaste e pedágio
   - **Combustível** (gasolina, etanol, diesel)
   - **Consumo vazio: quantos km faz com 1 litro** (obrigatório, > 0). Ex.: 11,5
   - **Capacidade de carga do fabricante (kg)** (obrigatório). Ex.: 650
   - **Perda de rendimento com carga máxima (%)** (sugerida pela categoria)
   - **Desgaste R$/km** (sugerido pela categoria, editável)
   - **Multiplicador de pedágio** (sugerido pela categoria; caminhão 2 eixos = 2, 3 eixos = 3)
   - **Lugares**
3. O usuário clica em **Salvar**.
4. O sistema valida, salva no arquivo de configuração e seleciona o veículo na estimativa atual.

**Fluxos alternativos**

- **A1 — Editar:** na lista de veículos, o usuário escolhe um, altera e salva. Estimativas abertas são recalculadas.
- **A2 — Excluir:** o sistema pede confirmação; se o veículo estiver na estimativa atual, ele sai da seleção.
- **A3 — Conferir veículo pré-cadastrado:** na primeira execução os veículos de exemplo aparecem com valores estimados e o selo "a conferir". Ao abrir, revisar e salvar, o selo sai.

**Exceções**

- **E1 — Consumo em branco, zero ou negativo:** "Informe quantos km o veículo faz com 1 litro (maior que zero)."
- **E2 — Nome repetido:** "Já existe um veículo com este nome."

### UC-05 — Configurar valores padrão

1. O usuário abre "Configurações".
2. Altera preços de combustível, valor da hora extra, pessoas por quarto, contingência, margem de lucro, cidade-sede (origem padrão) e a chave da API do Google.
3. O sistema salva em `%AppData%` (a chave é criptografada) e passa a usar esses valores em novas estimativas.
4. Opcional: exportar/importar um arquivo JSON de backup (a chave do Google não é exportada).

### UC-06 — Exportar / compartilhar resumo

1. Com o resultado calculado, o usuário escolhe PDF, Imprimir, Copiar texto ou WhatsApp.
2. O sistema gera o resumo com data, parâmetros, custos por categoria e total.
3. O usuário envia ao gestor.

### UC-07 — Comparar cenários

1. Com uma estimativa pronta, o usuário clica "Duplicar como cenário B".
2. Altera campos (ex.: 2 funcionários em vez de 1, outro veículo).
3. O sistema mostra A e B lado a lado e a diferença em R$ e %.

## 4. Histórias de usuário (resumo para o backlog)

| ID | Como… | Quero… | Para… |
|---|---|---|---|
| HU-01 | responsável financeiro | digitar duas cidades e ver a distância | não precisar abrir o Google Maps à parte |
| HU-02 | responsável financeiro | ver o custo separado por categoria | saber onde o dinheiro vai |
| HU-03 | responsável financeiro | salvar os valores que mais uso | não redigitar sempre |
| HU-04 | responsável financeiro | mandar o resumo em PDF | o gestor aprovar |
| HU-05 | responsável financeiro | comparar mandar 1 ou 2 pessoas | escolher a opção mais barata |
| HU-06 | responsável financeiro | usar mesmo sem o mapa | não depender da internet/Google |
| HU-07 | responsável financeiro | cadastrar cada veículo com quantos km faz por litro | o combustível ser calculado com o consumo real |
| HU-08 | usuário | abrir o programa com dois cliques, sem instalar | começar a usar na hora em qualquer PC |
| HU-09 | responsável financeiro | ver o preço sugerido com 10% de lucro | cobrar do cliente sem prejuízo |
| HU-10 | responsável financeiro | incluir as horas extras da equipe | não esquecer esse custo em viagens longas |
