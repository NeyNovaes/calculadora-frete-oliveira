using System;
using System.Linq;
using CalculadoraViagem.App.ViewModels;
using CalculadoraViagem.Core.Modelos;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    public class MainViewModelTests
    {
        private readonly RepositorioFalso _repo;
        private readonly DialogosFalsos _dialogos = new DialogosFalsos();
        private readonly RotasFalsas _rotas = new RotasFalsas();

        public MainViewModelTests()
        {
            _repo = new RepositorioFalso(Fabrica.Config(Fabrica.Picape(), Fabrica.Caminhao()));
        }

        private MainViewModel Criar() => new MainViewModel(_repo, _dialogos, _rotas, () => new DateTime(2026, 12, 4, 14, 32, 0), Fabrica.SemEspera);

        private static VeiculoItemViewModel Item(MainViewModel vm, string nome) => vm.Veiculos.Single(v => v.Nome == nome);

        /// <summary>Digita o Exemplo 1 de docs/05 na tela.</summary>
        private static void DigitarExemplo1(MainViewModel vm)
        {
            vm.Tipo = TipoViagem.Vendas;
            vm.CargaIda = "0";
            vm.DistanciaIda = "300";
            Item(vm, "Picape de exemplo").Selecionado = true;
            vm.PrecoGasolina = "6,29";
            vm.Funcionarios = "2";
            vm.Dias = "2";
            vm.PessoasPorQuarto = "2";
            vm.DiariaHotel = "180";
            vm.Alimentacao = "80";
            vm.Pedagio = "25,40";
            vm.Estacionamento = "20";
            vm.Contingencia = "10";
            vm.MargemLucro = "10";
        }

        [Fact]
        public void Exemplo1_digitado_na_tela_da_o_total_oficial()
        {
            var vm = Criar();

            DigitarExemplo1(vm);

            Assert.True(vm.TemResultado, string.Join(" | ", vm.Pendencias));
            Assert.Equal(1236.28m, vm.Resultado.Total);
            Assert.Equal(1359.91m, vm.Resultado.PrecoSugeridoCliente);
            Assert.Equal("1 noite · 1 quarto", vm.ResumoEquipe);
            Assert.Empty(vm.Pendencias);
            Assert.False(vm.HasErrors);
        }

        [Fact]
        public void CT29_copiar_e_whatsapp_usam_resumos_certos()
        {
            var vm = Criar();
            vm.Origem.Texto = "Sede";
            vm.Destino.Texto = "Cliente";
            DigitarExemplo1(vm);

            Assert.True(vm.CopiarResumoCommand.CanExecute(null));
            Assert.True(vm.AbrirWhatsAppCommand.CanExecute(null));

            vm.CopiarResumoCommand.Execute(null);

            Assert.Single(_dialogos.TextosCopiados);
            Assert.Contains("1.236,28", _dialogos.TextosCopiados[0]);
            Assert.Contains("1.359,91", _dialogos.TextosCopiados[0]);
            Assert.Equal("Resumo copiado.", vm.Status);

            vm.AbrirWhatsAppCommand.Execute(null);

            Assert.Single(_dialogos.UrlsAbertas);
            Assert.StartsWith("https://wa.me/?text=", _dialogos.UrlsAbertas[0]);
            Assert.DoesNotContain("Lucro", Uri.UnescapeDataString(_dialogos.UrlsAbertas[0].Substring("https://wa.me/?text=".Length)));
            Assert.DoesNotContain("CUSTO TOTAL", Uri.UnescapeDataString(_dialogos.UrlsAbertas[0].Substring("https://wa.me/?text=".Length)));
            Assert.Equal("WhatsApp aberto no navegador.", vm.Status);
        }

        [Fact]
        public void CT29_copiar_e_whatsapp_ficam_desabilitados_sem_resultado()
        {
            var vm = Criar();

            Assert.False(vm.CopiarResumoCommand.CanExecute(null));
            Assert.False(vm.AbrirWhatsAppCommand.CanExecute(null));
        }

        [Fact]
        public void Pdf_cancelado_nao_grava_e_nao_mostra_status()
        {
            var vm = Criar();
            DigitarExemplo1(vm);
            _dialogos.CaminhoPdfEscolhido = null;

            vm.ExportarPdfCommand.Execute(null);

            Assert.DoesNotContain("PDF salvo", vm.Status);
            Assert.NotNull(_dialogos.NomeSugeridoPdf);
            Assert.EndsWith(".pdf", _dialogos.NomeSugeridoPdf);
        }

        [Fact]
        public void Pdf_gravado_mostra_status_com_caminho()
        {
            var exportador = new ExportadorFalso();
            var vm = new MainViewModel(_repo, _dialogos, _rotas,
                () => new DateTime(2026, 12, 4, 14, 32, 0), Fabrica.SemEspera, exportador);
            DigitarExemplo1(vm);
            vm.Destino.Texto = "Cliente";
            _dialogos.CaminhoPdfEscolhido = @"C:\temp\Estimativa.pdf";
            _dialogos.RespostaConfirmar = true;

            vm.ExportarPdfCommand.Execute(null);

            Assert.Equal(1, exportador.ChamadasPdf);
            Assert.True(exportador.VersaoCliente);
            Assert.Equal(@"C:\temp\Estimativa.pdf", exportador.Caminho);
            Assert.Equal("PDF salvo em: C:\\temp\\Estimativa.pdf", vm.Status);
        }

        [Fact]
        public void Abre_com_padroes_e_hotel_e_alimentacao_vazios()
        {
            var vm = Criar();

            Assert.Equal(TipoViagem.Entrega, vm.Tipo);
            Assert.Equal("70", vm.CargaIda);
            Assert.Equal("0", vm.CargaVolta);
            Assert.Equal("10", vm.Contingencia);
            Assert.Equal("10", vm.MargemLucro);
            Assert.Equal("2", vm.PessoasPorQuarto);
            Assert.True(vm.QuartoCompartilhado);
            Assert.Equal(string.Empty, vm.DiariaHotel);
            Assert.Equal(string.Empty, vm.Alimentacao);
            Assert.All(vm.Veiculos, v => Assert.False(v.Selecionado));
            Assert.False(vm.TemResultado);
            Assert.Equal("Selecione pelo menos um veículo.", vm.ErroVeiculos);
        }

        [Fact]
        public void CT32_noites_sem_diaria_e_alimentacao_vazia_mostram_erros()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.DiariaHotel = "";
            vm.Alimentacao = "";

            Assert.False(vm.TemResultado);
            Assert.Equal("Informe a diária do hotel.", vm.ErroDe(nameof(vm.DiariaHotel)));
            Assert.Equal("Informe a alimentação por pessoa/dia (pode ser 0).", vm.ErroDe(nameof(vm.Alimentacao)));
            Assert.Contains("Informe a diária do hotel.", vm.Pendencias);
        }

        [Fact]
        public void Texto_invalido_marca_o_campo_e_esconde_o_resultado()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.DistanciaIda = "trezentos";

            Assert.False(vm.TemResultado);
            Assert.Equal("Número inválido.", vm.ErroDe(nameof(vm.DistanciaIda)));
            Assert.Equal(new[] { "Distância de ida: número inválido." }, vm.Pendencias);

            vm.DistanciaIda = "300";
            Assert.True(vm.TemResultado);
            Assert.Null(vm.ErroDe(nameof(vm.DistanciaIda)));
        }

        [Fact]
        public void Funcionarios_com_casas_decimais_pede_inteiro()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.Funcionarios = "1,5";

            Assert.Equal("Use um número inteiro.", vm.ErroDe(nameof(vm.Funcionarios)));
            Assert.Contains("Funcionários: use um número inteiro.", vm.Pendencias);
        }

        [Fact]
        public void Preco_do_combustivel_so_e_cobrado_para_o_que_esta_em_uso()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.PrecoDiesel = "abc"; // nenhum veículo a diesel marcado

            Assert.True(vm.TemResultado);
            Assert.True(vm.UsaGasolina);
            Assert.False(vm.UsaDiesel);

            Item(vm, "Caminhão").Selecionado = true;

            Assert.True(vm.UsaDiesel);
            Assert.False(vm.TemResultado);
            Assert.Equal("Número inválido.", vm.ErroDe(nameof(vm.PrecoDiesel)));
        }

        [Fact]
        public void CT37_tipo_de_viagem_troca_a_carga_padrao_da_ida()
        {
            var vm = Criar();

            vm.Tipo = TipoViagem.Vendas;
            Assert.Equal("40", vm.CargaIda);

            vm.Tipo = TipoViagem.Entrega;
            Assert.Equal("70", vm.CargaIda);
        }

        [Fact]
        public void CT37_carga_editada_pelo_usuario_nao_e_trocada()
        {
            var vm = Criar();

            vm.CargaIda = "55";
            vm.Tipo = TipoViagem.Vendas;

            Assert.Equal("55", vm.CargaIda);

            vm.Nova();
            vm.Tipo = TipoViagem.Vendas;
            Assert.Equal("40", vm.CargaIda); // Nova volta a seguir o padrão
        }

        [Fact]
        public void Carga_da_ida_aparece_em_kg()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.CargaIda = "70";

            Assert.Equal("455 kg na ida", vm.CargaIdaTexto);
        }

        [Fact]
        public void CT30_cadastrar_veiculo_aparece_selecionado_e_entra_no_calculo()
        {
            var vm = Criar();
            DigitarExemplo1(vm);
            var totalPicape = vm.Resultado.Total;
            Item(vm, "Picape de exemplo").Selecionado = false;
            var novo = Fabrica.Picape();
            novo.Nome = "Picape nova";
            novo.KmPorLitroVazio = 11.5m;
            _dialogos.AoEditarVeiculo = (existente, nomes) => novo;

            vm.CadastrarVeiculoCommand.Execute(null);

            Assert.Equal(new[] { "Picape de exemplo", "Caminhão" }, _dialogos.NomesRecebidos);
            Assert.True(Item(vm, "Picape nova").Selecionado);
            Assert.Contains(novo, _repo.Config.Veiculos);
            Assert.Equal(1, _repo.Salvamentos);
            Assert.True(vm.TemResultado);
            Assert.Equal(11.5m, vm.Resultado.Veiculos.Single().KmPorLitroIda);
            Assert.True(vm.Resultado.Total < totalPicape);
            Assert.Equal("Veículo Picape nova cadastrado.", vm.Status);
        }

        [Fact]
        public void Cadastro_cancelado_nao_muda_nada()
        {
            var vm = Criar();

            vm.CadastrarVeiculoCommand.Execute(null);

            Assert.Equal(2, vm.Veiculos.Count);
            Assert.Equal(0, _repo.Salvamentos);
        }

        [Fact]
        public void CT31_excluir_veiculo_selecionado_tira_da_selecao_e_recalcula()
        {
            var vm = Criar();
            DigitarExemplo1(vm);
            Assert.True(vm.TemResultado);
            _dialogos.AoGerenciarVeiculos = lista => lista.Remove(lista.Single(v => v.Nome == "Picape de exemplo"));

            vm.GerenciarVeiculosCommand.Execute(null);

            Assert.DoesNotContain(vm.Veiculos, v => v.Nome == "Picape de exemplo");
            Assert.False(vm.TemResultado);
            Assert.Equal("Selecione pelo menos um veículo.", vm.ErroVeiculos);
            Assert.Equal(1, _repo.Salvamentos);
        }

        [Fact]
        public void Gerenciar_veiculos_mantem_a_selecao_e_usa_os_dados_editados()
        {
            var vm = Criar();
            DigitarExemplo1(vm);
            _dialogos.AoGerenciarVeiculos = lista =>
            {
                var antigo = lista.Single(v => v.Nome == "Picape de exemplo");
                var editado = Fabrica.Picape();
                editado.Id = antigo.Id;
                editado.KmPorLitroVazio = 10m;
                lista[lista.IndexOf(antigo)] = editado;
            };

            vm.GerenciarVeiculosCommand.Execute(null);

            Assert.True(Item(vm, "Picape de exemplo").Selecionado);
            Assert.Equal(10m, vm.Resultado.Veiculos.Single().KmPorLitroIda);
        }

        [Fact]
        public void Erro_de_dado_do_veiculo_aponta_para_o_cadastro()
        {
            var picape = Fabrica.Picape();
            picape.KmPorLitroVazio = 0m;
            var repo = new RepositorioFalso(Fabrica.Config(picape));
            var vm = new MainViewModel(repo, _dialogos, _rotas);
            DigitarExemplo1(vm);

            Assert.False(vm.TemResultado);
            Assert.StartsWith("Veículo Picape de exemplo: ", vm.ErroVeiculos);
            Assert.EndsWith(" Corrija em Veículos.", vm.ErroVeiculos);
        }

        [Fact]
        public void Veiculo_inativo_nao_aparece_na_lista()
        {
            var inativo = Fabrica.Caminhao();
            inativo.Ativo = false;
            var vm = new MainViewModel(new RepositorioFalso(Fabrica.Config(Fabrica.Picape(), inativo)), _dialogos, _rotas);

            Assert.Single(vm.Veiculos);
        }

        [Fact]
        public void Precos_digitados_viram_o_novo_padrao()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.LembrarPrecos();
            vm.LembrarPrecos(); // sem mudança: não grava de novo

            Assert.Equal(6.29m, _repo.Config.PrecoLitroPadrao[Combustivel.Gasolina]);
            Assert.Equal(1, _repo.Salvamentos);

            vm.Nova();
            Assert.Equal("6,29", vm.PrecoGasolina);
        }

        [Fact]
        public void Nova_limpa_a_estimativa()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.NovaCommand.Execute(null);

            Assert.Equal(string.Empty, vm.DistanciaIda);
            Assert.Equal(string.Empty, vm.DiariaHotel);
            Assert.Equal(TipoViagem.Entrega, vm.Tipo);
            Assert.All(vm.Veiculos, v => Assert.False(v.Selecionado));
            Assert.False(vm.TemResultado);
            Assert.Equal("Nova estimativa.", vm.Status);
        }

        [Fact]
        public void Limpar_reinicia_a_estimativa_e_a_comparacao()
        {
            var vm = Criar();
            DigitarExemplo1(vm);
            vm.CompararCommand.Execute(null);

            vm.LimparCommand.Execute(null);

            Assert.Equal(string.Empty, vm.Descricao);
            Assert.Equal(string.Empty, vm.DistanciaIda);
            Assert.Equal(string.Empty, vm.DiariaHotel);
            Assert.Equal(string.Empty, vm.Alimentacao);
            Assert.All(vm.Veiculos, v => Assert.False(v.Selecionado));
            Assert.False(vm.TemResultado);
            Assert.Equal("Campos limpos.", vm.Status);
            Assert.Equal("Guardar como A", vm.TextoComparar);
        }

        [Fact]
        public void Configuracoes_salvas_sao_gravadas()
        {
            var vm = Criar();
            _dialogos.AoEditarConfiguracoes = c => { c.MargemLucroPadrao = 20m; return true; };

            vm.ConfiguracoesCommand.Execute(null);

            Assert.Equal(1, _repo.Salvamentos);
            Assert.StartsWith("Configurações salvas.", vm.Status);
            vm.Nova();
            Assert.Equal("20", vm.MargemLucro);
        }

        [Fact]
        public void Configuracoes_canceladas_nao_gravam()
        {
            var vm = Criar();

            vm.ConfiguracoesCommand.Execute(null);

            Assert.Equal(0, _repo.Salvamentos);
        }

        [Fact]
        public void Quarto_individual_ignora_pessoas_por_quarto()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.QuartoIndividual = true;

            Assert.False(vm.QuartoCompartilhado);
            Assert.Equal("1 noite · 2 quartos", vm.ResumoEquipe);
        }

        [Fact]
        public void Alertas_do_calculo_chegam_a_tela()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            vm.Funcionarios = "3"; // A picape de exemplo tem 2 lugares (RN-13)

            Assert.True(vm.TemResultado);
            Assert.NotEmpty(vm.Alertas);
        }

        [Fact]
        public void Primeiro_clique_guarda_A_e_o_segundo_compara()
        {
            var vm = Criar();
            DigitarExemplo1(vm);

            Assert.Equal("Guardar como A", vm.TextoComparar);
            vm.CompararCommand.Execute(null);

            Assert.Equal("Comparar", vm.TextoComparar);
            Assert.Empty(_dialogos.Comparacoes); // só guardou A
            Assert.StartsWith("Cenário A guardado.", vm.Status);

            vm.Dias = "3"; // muda a estimativa: vira o cenário B
            vm.CompararCommand.Execute(null);

            var comparacao = Assert.Single(_dialogos.Comparacoes);
            Assert.True(comparacao.TemComparacao);
        }

        [Fact]
        public void F1_abre_o_manual_embutido()
        {
            var vm = Criar();

            vm.AjudaCommand.Execute(null);

            Assert.Equal(1, _dialogos.ManuaisAbertos);
        }
    }
}
