# Changelog

Todas as mudanças relevantes deste projeto ficam registradas aqui.

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e versionamento [SemVer](https://semver.org/lang/pt-BR/).

## [Não lançado]

### Adicionado
- Documentação inicial do projeto (Fase 0): README, ROADMAP, CONTRIBUTING, visão e escopo, requisitos, casos de uso, fluxogramas, regras de cálculo, arquitetura, modelo de dados, integração Google Maps, interface, plano de testes, glossário e ADRs 0001–0006.
- Definida a plataforma: aplicativo Windows de executável único (WPF, .NET Framework 4.8), Windows 7 SP1 a 11, janela compacta.
- Respostas P1–P12 aplicadas: horas extras (no lugar da ajuda de custo), categoria do veículo com sugestões de desgaste e pedágio, multiplicador de pedágio (caminhão 2×), hotel e alimentação sem padrão, preço ao cliente com 10% de lucro, frota atual pré-cadastrada.
- Cálculo sempre de ida e volta; carga na ida de 70% da capacidade do fabricante (40% em viagens de vendas) e volta vazia, com consumo ajustado pela carga (RN-19).
- Exemplos oficiais de cálculo recalculados e Exemplo 4 (caminhão com pedágio) adicionado.
- Custos do Google Maps documentados, com cotas diárias para ficar na faixa gratuita.
- Instalador offline do .NET Framework 4.8 em `dependencias/`.
- Modelo de prompt reutilizável para novos projetos em `prompts/`.

### Removido
- Alerta de limite de horas de direção (RN-14), pela resposta P8.
- Opção "só ida".
