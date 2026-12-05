# 09 — Interface

## 1. Princípios

- **Janela compacta** (≈ 880×620), centralizada, sem tela cheia; mínimo 820×580; lembra posição e tamanho.
- **Tudo numa tela:** formulário à esquerda (com rolagem), resultado fixo à direita, sempre visível.
- **Resultado ao vivo:** recalcula a cada campo alterado, sem botão "Calcular".
- **Padrões só onde a empresa tem padrão:** combustível, hora extra, contingência e lucro vêm preenchidos. Hotel e alimentação começam **vazios** ().
- Visual sóbrio e claro: fonte Segoe UI 9–10 pt, uma cor de destaque, ícones simples.

## 2. Janela principal (wireframe)

```
┌─ Calculadora de Custos de Viagem — Oliveira ────────────────────────── _ □ x ┐
│ [Nova] [Veículos] [Configurações] [Ajuda]                   v1.0.0         │
├──────────────────────────────────────────────┬──────────────────────────────┤
│ VIAGEM                                       │ RESULTADO                    │
│ Tipo [Vendas      ▼]  Descrição [__________] │ 600,0 km · 4 h 10 min (ida)  │
│                                              │ Combustível 54,5 L           │
│ ROTA                                         │ ──────────────────────────── │
│ Origem  [Sede - Cidade, UF          ▼]       │ Combustível     R$   343,09  │
│ Destino [Cidade destino, UF         ▼]       │ Pedágio         R$    50,80  │
│ Ida [ 300,0 ] km ↔ volta igual ☐ Digitar man.│ Hospedagem      R$   180,00  │
│ Sempre ida e volta · Km extras [   0 ]       │ Alimentação     R$   320,00  │
│ [🗺 Ver rota no Google Maps]                  │ Horas extras    R$     0,00  │
│                                              │ Desgaste        R$   210,00  │
│ VEÍCULO(S)                    [+ Cadastrar]  │ Extras          R$    20,00  │
│ ☑ Picape de exemplo · gas. · 11 km/L · 650 kg │ ──────────────────────────── │
│ ☐ caminhão de exemplo · diesel · 4,5 km/L · ped. 3× ⚠  │ Subtotal        R$ 1.123,89  │
│ Carga ida [ 0 ]% (0 kg) · volta [ 0 ]%       │ Contingência 10% R$  112,39  │
│ Gasolina R$/L [ 6,29 ]                       │                              │
│                                              │ ╔══════════════════════════╗ │
│ EQUIPE E ESTADIA                             │ ║ CUSTO TOTAL R$ 1.236,28  ║ │
│ Funcionários [ 2 ]  Dias [ 2 ]  Noites [ 1 ] │ ╚══════════════════════════╝ │
│ Quarto (•) Compartilhado [2]/quarto ( ) Indiv│ Lucro [10]%     R$   123,63  │
│ Diária hotel R$ [        ] *  → 1 quarto     │ ╔══════════════════════════╗ │
│ Alimentação R$/pessoa/dia [        ] *       │ ║ PREÇO AO CLIENTE         ║ │
│ Horas extras/func. [ 0 ] h × R$ [ 30,00 ]/h  │ ║            R$ 1.359,91   ║ │
│   (direção ida: 4 h 10 min)                  │ ╚══════════════════════════╝ │
│ EXTRAS                                       │ R$/km 2,06 · R$/func. 618,14 │
│ Pedágio ida R$ [ 25,40 ] (Google, carro)     │ ⚠ (alertas aparecem aqui)    │
│ Estacionamento [ 20,00 ]  Outros [ 0,00 ]    │ [PDF] [Imprimir] [Copiar]    │
│ Contingência [ 10 ] %                        │ [WhatsApp]  [Comparar]       │
├──────────────────────────────────────────────┴──────────────────────────────┤
│ ● Rota calculada pelo Google · 04/12/2026 14:32                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

- **Carga:** abre com ida **70%** (entrega/manutenção) ou **40%** (vendas) e volta **0%** (vazio). Trocar o tipo de viagem troca o padrão, se o usuário ainda não tiver mexido na carga. Ao lado aparece a carga em kg (ex.: 70% de 650 kg = 455 kg). No wireframe a carga está em 0% porque o vendedor foi sem equipamento (Exemplo 1).
- `*` campo obrigatório. A diária do hotel só é obrigatória quando noites > 0; com 0 noites ela fica desabilitada.
- ⚠ ao lado do veículo = dados "a conferir" (veículo pré-cadastrado ainda não revisado).
- O bloco "Preço ao cliente" aparece em destaque para Entrega e Manutenção. Em Vendas aparece discreto, só como informação.
- O botão **Limpar** fica no canto inferior direito do painel da viagem, fixo enquanto os campos rolam.

## 3. Janela "Cadastrar veículo" (modal, ≈ 400×460)

```
┌─ Cadastrar veículo ────────────────────────── x ┐
│ Nome / modelo *  [ Picape de exemplo          ]  │
│ Placa            [ ABC1D23 ]                    │
│ Categoria *      [ Picape ▼ ]                   │
│ Combustível *    [ Gasolina ▼ ]                 │
│ Consumo vazio *  [ 12,0 ] km com 1 litro        │
│ Carga máx. *     [ 650 ] kg (fabricante)        │
│ Perda c/ carga   [ 15 ]% no km/L (sugerido)     │
│ Desgaste         R$ [ 0,30 ] por km  (sugerido) │
│ Pedágio          [ 1 ] × tarifa de carro (sug.) │
│ Lugares *        [ 2 ]                          │
│                                                 │
│ (?) Desgaste = pneus + óleo + manutenção +      │
│     depreciação do ano ÷ km rodados no ano      │
│ (?) Caminhão paga a tarifa × nº de eixos (2/3)  │
│                                                 │
│                       [Cancelar] [Salvar]       │
└─────────────────────────────────────────────────┘
```

- Trocar a **categoria** preenche desgaste, perda com carga e multiplicador com os valores sugeridos ([05, seção 4](05-regras-de-calculo.md#4-valores-sugeridos-por-categoria-p4-p7)), desde que o usuário ainda não os tenha alterado.
- A janela **Veículos** (menu) lista os cadastrados em tabela com [Novo] [Editar] [Excluir] e uma coluna "Situação" (OK / a conferir).

## 4. Janela "Configurações" (≈ 460×520)

Abas:
- **Valores padrão:** cidade-sede, preço do litro por combustível, carga na ida por tipo de viagem (70% / vendas 40%) e na volta (0%), valor da hora extra, pessoas por quarto, contingência %, margem de lucro %.
- **Google:** chave, botão Testar, link de ajuda.
- **Backup:** exportar/importar JSON.
- **Sobre:** versão, pasta de dados, abrir logs.

## 5. Validações e mensagens

| Campo | Regra | Mensagem |
|---|---|---|
| Distância ida | > 0 e ≤ 10.000 | "Informe a distância em km (maior que zero)." |
| Veículos | ≥ 1 marcado | "Selecione pelo menos um veículo." |
| Consumo vazio | > 0 e ≤ 50 | "Informe quantos km o veículo faz com 1 litro, vazio (maior que zero)." |
| Capacidade de carga | > 0 | "Informe a carga máxima do fabricante em kg." |
| Perda com carga | 0 a 60% | "Entre 0% e 60%." |
| Carga ida / volta | 0 a 100% | "Entre 0% e 100% da capacidade." |
| Multiplicador de pedágio | 1 a 9 | "Use 1 para carro, 2 para caminhão de 2 eixos, 3 para caminhão de 3 eixos." |
| Preço do litro | > 0 para os combustíveis em uso | "Informe o preço do litro de {combustível}." |
| Funcionários | 1 a 20 | "Entre 1 e 20 funcionários." |
| Dias | 1 a 60 | "Entre 1 e 60 dias." |
| Noites | 0 ≤ noites ≤ dias | "Noites não podem passar do número de dias." |
| Diária do hotel | obrigatória se noites > 0 | "Informe a diária do hotel." |
| Alimentação | obrigatória (aceita 0) | "Informe a alimentação por pessoa/dia (pode ser 0)." |
| Horas extras | 0 a 200 | "Entre 0 e 200 horas." |
| Valores em R$ | ≥ 0 | "O valor não pode ser negativo." |
| Contingência | 0 a 50 | "Entre 0% e 50%." |
| Margem de lucro | 0 a 200 | "Entre 0% e 200%." |

- Campo inválido: borda vermelha + dica (tooltip) + mensagem abaixo do campo.
- Com erro, o painel de resultado mostra "Preencha os campos destacados" em vez de valores.
- Campos numéricos aceitam vírgula decimal e selecionam todo o texto ao receber foco.
- A lista de pendências do painel de resultado nomeia o campo quando a mensagem é genérica (ex.: "Horas extras: número inválido.").
- Os preços de combustível digitados viram o novo padrão (gravados ao clicar em Nova, ao abrir as Configurações e ao fechar o programa).
- Na Fase 3 a margem de lucro fica no formulário (bloco "Extras e margens"), não no painel de resultado; Origem e Destino são só texto até a Fase 4.

## 6. Teclado e atalhos

| Atalho | Ação |
|---|---|
| Tab / Shift+Tab | Próximo / anterior campo (ordem de cima para baixo) |
| Enter | Na sugestão de endereço: confirmar |
| Ctrl+N | Nova estimativa |
| Ctrl+P | Exportar PDF |
| Ctrl+Shift+C | Copiar resumo |
| F1 | Ajuda rápida |

## 7. Modelo do resumo (PDF / texto)

```
ESTIMATIVA DE CUSTO DE VIAGEM — OLIVEIRA
Data: 04/12/2026 14:32    Tipo: Vendas
Descrição: Visita a clientes da região

Rota: Sede → Destino (ida e volta) · 600,0 km · 4 h 10 min (ida)
Veículo(s): Picape de exemplo (11 km/L vazio, gasolina R$ 6,29/L)
Carga: ida 0% · volta 0%
Equipe: 2 funcionários · 2 dias · 1 noite · 1 quarto

Combustível ......... R$   343,09
Pedágio ............. R$    50,80
Hospedagem .......... R$   180,00
Alimentação ......... R$   320,00
Horas extras ........ R$     0,00
Desgaste ............ R$   210,00
Extras .............. R$    20,00
Subtotal ............ R$ 1.123,89
Contingência (10%) .. R$   112,39
CUSTO TOTAL ......... R$ 1.236,28
Lucro (10%) ......... R$   123,63
PREÇO AO CLIENTE .... R$ 1.359,91

R$/km: 2,06 · R$/funcionário: 618,14 · R$/dia: 618,14
Estimativa: valores reais podem variar.
```

> Opção ao exportar: **"Versão para o cliente"**, que mostra só rota, data e preço final, sem custos internos nem lucro.

Na Fase 5.1, **Copiar** envia esse modelo textual completo para a área de transferência
(Ctrl+Shift+C). **WhatsApp** abre `wa.me` com a versão para o cliente; os dois comandos
ficam desabilitados sem um resultado válido. Após a ação, a barra de status mostra
`Resumo copiado.` ou `WhatsApp aberto no navegador.`.

Na Fase 5.2, **PDF** abre o `SaveFileDialog` na pasta `Documentos\Estimativas de Viagem`,
com nome sugerido `Estimativa-AAAAMMDD-HHmm-<destino>.pdf`, oferece a versão para o cliente
e pergunta se o arquivo deve ser aberto. **Imprimir** abre o `PrintDialog` WPF e envia um
`FlowDocument` com o mesmo resumo. Ambos ficam desabilitados sem um resultado válido.

Na Fase 5.3, **Comparar** guarda o primeiro resultado válido como Cenário A. Os próximos
resultados podem ser comparados em uma janela modal A × B, com diferença em reais e percentual
por categoria, total e preço ao cliente. A janela indica o cenário mais barato e oferece
**Limpar comparação** e **Trocar A pelo atual**.
