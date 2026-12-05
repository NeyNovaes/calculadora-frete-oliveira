# Nota de versão — v1.0.0-rc.1

Data: 04/12/2026

## Recursos

- Estimativa completa com cálculo ida e volta.
- Rota pelo Google Maps ou distância manual.
- Cadastro e seleção de veículos.
- Hospedagem, alimentação, horas extras, pedágio, desgaste e contingência.
- Preço sugerido ao cliente.
- Resumo em texto, PDF, impressão, WhatsApp e comparação de cenários.
- Ajuda embutida no executável (F1 ou botão Ajuda).
- Configuração e posição da janela salvas em `%AppData%\Oliveira\CalculadoraViagem`.

## Distribuição

O `.zip` gerado por `ferramentas\empacotar.ps1` contém o executável único, o manual do
usuário e os avisos de licença das bibliotecas de terceiros. O instalador offline do
.NET Framework 4.8 é incluído quando disponível.

PDFsharp e MigraDoc Foundation (PDFsharp-MigraDoc 1.50.5147) são distribuídos sob a
licença MIT; o aviso de copyright e o texto da licença acompanham o pacote.

## Homologação pendente

- Teste com cinco viagens reais.
- Aprovação formal do usuário.
- Teste final no Windows 7 SP1.
