using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using CalculadoraViagem.App.Infraestrutura.Google;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using Newtonsoft.Json.Linq;
using Xunit;

namespace CalculadoraViagem.App.Tests
{
    /// <summary>Responde com o que o teste mandar e guarda os pedidos.</summary>
    internal sealed class HttpFalso : HttpMessageHandler
    {
        public Func<HttpRequestMessage, HttpResponseMessage> Responder =
            p => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };

        public List<HttpRequestMessage> Pedidos = new List<HttpRequestMessage>();
        public List<string> Corpos = new List<string>();

        public static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
            new HttpResponseMessage(status) { Content = new StringContent(json) };

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken ct)
        {
            Pedidos.Add(pedido);
            Corpos.Add(await pedido.Content.ReadAsStringAsync());
            return Responder(pedido);
        }
    }

    public class GoogleRotaServiceTests
    {
        private const string RotaComPedagio =
            "{\"routes\":[{\"distanceMeters\":300000,\"duration\":\"15000s\"," +
            "\"travelAdvisory\":{\"tollInfo\":{\"estimatedPrice\":[{\"currencyCode\":\"BRL\",\"units\":\"25\",\"nanos\":400000000}]}}}]}";

        private readonly HttpFalso _http = new HttpFalso();
        private readonly List<string> _log = new List<string>();
        private string _chave = "chave-teste";

        private GoogleRotaService Criar() => new GoogleRotaService(() => _chave, (m, e) => _log.Add(m), _http);

        private static readonly SugestaoEndereco Campinas = new SugestaoEndereco("id-campinas", "Campinas - SP, Brasil");
        private static readonly SugestaoEndereco Santos = new SugestaoEndereco("id-santos", "Santos - SP, Brasil");

        [Fact] // CT-21
        public async Task Rota_le_distancia_duracao_e_pedagio()
        {
            _http.Responder = p => HttpFalso.Json(RotaComPedagio);

            var rota = await Criar().CalcularRotaAsync(Campinas, Santos, CancellationToken.None);

            Assert.Equal(300.0m, rota.DistanciaIdaKm);
            Assert.Equal(TimeSpan.FromMinutes(250), rota.DuracaoIda);
            Assert.Equal(25.40m, rota.PedagioIdaEstimado);
            Assert.Equal("Campinas - SP, Brasil", rota.Origem);
            Assert.False(rota.Manual);
        }

        [Fact]
        public async Task Pedido_de_rota_segue_o_docs_08()
        {
            _http.Responder = p => HttpFalso.Json(RotaComPedagio);

            await Criar().CalcularRotaAsync(Campinas, Santos, CancellationToken.None);

            var pedido = _http.Pedidos.Single();
            Assert.Equal(GoogleRotaService.UrlRotas, pedido.RequestUri.ToString());
            Assert.Equal("chave-teste", pedido.Headers.GetValues("X-Goog-Api-Key").Single());
            Assert.Equal("routes.distanceMeters,routes.duration,routes.travelAdvisory.tollInfo", pedido.Headers.GetValues("X-Goog-FieldMask").Single());
            var corpo = JObject.Parse(_http.Corpos.Single());
            Assert.Equal("id-campinas", (string)corpo["origin"]["placeId"]);
            Assert.Equal("id-santos", (string)corpo["destination"]["placeId"]);
            Assert.Equal("DRIVE", (string)corpo["travelMode"]);
            Assert.Equal("TOLLS", (string)corpo["extraComputations"][0]);
            Assert.DoesNotContain("chave-teste", _http.Corpos.Single()); // chave só no cabeçalho
        }

        [Fact]
        public async Task Mesma_rota_na_sessao_nao_chama_o_Google_de_novo()
        {
            _http.Responder = p => HttpFalso.Json(RotaComPedagio);
            var servico = Criar();

            await servico.CalcularRotaAsync(Campinas, Santos, CancellationToken.None);
            await servico.CalcularRotaAsync(Campinas, Santos, CancellationToken.None);
            await servico.CalcularRotaAsync(Santos, Campinas, CancellationToken.None);

            Assert.Equal(2, _http.Pedidos.Count);
        }

        [Fact] // CT-22
        public void Sem_tollInfo_nao_ha_pedagio_previsto()
        {
            var rota = GoogleRotaService.LerRota(JObject.Parse("{\"routes\":[{\"distanceMeters\":120400,\"duration\":\"5400s\"}]}"));

            Assert.Equal(120.4m, rota.DistanciaIdaKm);
            Assert.Equal(0m, rota.PedagioIdaEstimado);
        }

        [Fact] // CT-22
        public void TollInfo_sem_preco_deixa_o_pedagio_desconhecido()
        {
            var rota = GoogleRotaService.LerRota(JObject.Parse(
                "{\"routes\":[{\"distanceMeters\":1000,\"travelAdvisory\":{\"tollInfo\":{}}}]}"));

            Assert.Null(rota.PedagioIdaEstimado);
            Assert.Null(rota.DuracaoIda);
        }

        [Fact]
        public void Varias_pracas_e_outras_moedas()
        {
            var rota = GoogleRotaService.LerRota(JObject.Parse(
                "{\"routes\":[{\"distanceMeters\":1000,\"travelAdvisory\":{\"tollInfo\":{\"estimatedPrice\":[" +
                "{\"currencyCode\":\"BRL\",\"units\":\"10\"},{\"currencyCode\":\"BRL\",\"nanos\":500000000},{\"currencyCode\":\"USD\",\"units\":\"99\"}]}}}]}"));

            Assert.Equal(10.5m, rota.PedagioIdaEstimado);
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("{\"routes\":[]}")]
        [InlineData("{\"routes\":[{\"distanceMeters\":0}]}")]
        public void Sem_rota(string json)
        {
            var e = Assert.Throws<FalhaRotaException>(() => GoogleRotaService.LerRota(JObject.Parse(json)));
            Assert.Equal(TipoFalhaRota.SemRota, e.Tipo);
            Assert.Equal("Não há rota de carro entre estes locais. Digite a distância manualmente.", e.Message);
        }

        [Theory] // CT-23
        [InlineData(403, "{}", TipoFalhaRota.ChaveInvalida)]
        [InlineData(401, "{}", TipoFalhaRota.ChaveInvalida)]
        [InlineData(400, "{\"error\":{\"status\":\"INVALID_ARGUMENT\",\"message\":\"API key not valid. Please pass a valid API key.\"}}", TipoFalhaRota.ChaveInvalida)]
        [InlineData(400, "{\"error\":{\"details\":[{\"reason\":\"API_KEY_INVALID\"}]}}", TipoFalhaRota.ChaveInvalida)]
        [InlineData(429, "{}", TipoFalhaRota.CotaExcedida)]
        [InlineData(500, "{}", TipoFalhaRota.Outro)]
        public async Task Erros_HTTP_viram_mensagens(int status, string corpo, TipoFalhaRota esperado)
        {
            _http.Responder = p => HttpFalso.Json(corpo, (HttpStatusCode)status);

            var e = await Assert.ThrowsAsync<FalhaRotaException>(() => Criar().CalcularRotaAsync(Campinas, Santos, CancellationToken.None));

            Assert.Equal(esperado, e.Tipo);
            Assert.Single(_log);
        }

        [Fact] // CT-20
        public async Task Sem_internet()
        {
            _http.Responder = p => { throw new HttpRequestException("falhou", new WebException("dns", WebExceptionStatus.NameResolutionFailure)); };

            var e = await Assert.ThrowsAsync<FalhaRotaException>(() => Criar().SugerirAsync("Campinas", "t", CancellationToken.None));

            Assert.Equal(TipoFalhaRota.SemConexao, e.Tipo);
            Assert.Equal("Sem conexão. Digite a distância manualmente.", e.Message);
        }

        [Fact]
        public async Task Certificado_nao_confiavel()
        {
            _http.Responder = p => { throw new HttpRequestException("tls", new WebException("x", new AuthenticationException("cert"))); };

            var e = await Assert.ThrowsAsync<FalhaRotaException>(() => Criar().SugerirAsync("Campinas", "t", CancellationToken.None));

            Assert.Equal(TipoFalhaRota.Certificado, e.Tipo);
        }

        [Fact]
        public async Task Tempo_esgotado()
        {
            _http.Responder = p => { throw new TaskCanceledException(); };

            var e = await Assert.ThrowsAsync<FalhaRotaException>(() => Criar().SugerirAsync("Campinas", "t", CancellationToken.None));

            Assert.Equal(TipoFalhaRota.TempoEsgotado, e.Tipo);
        }

        [Fact]
        public async Task Cancelado_pelo_programa_nao_e_falha()
        {
            var cts = new CancellationTokenSource();
            cts.Cancel();
            _http.Responder = p => { throw new TaskCanceledException(); };

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Criar().SugerirAsync("Campinas", "t", cts.Token));
            Assert.Empty(_log);
        }

        [Fact]
        public async Task Sem_chave_nem_chama_o_Google()
        {
            _chave = "  ";
            var servico = Criar();

            Assert.False(servico.Disponivel);
            var e = await Assert.ThrowsAsync<FalhaRotaException>(() => servico.SugerirAsync("Campinas", "t", CancellationToken.None));
            Assert.Equal(TipoFalhaRota.SemChave, e.Tipo);
            Assert.Empty(_http.Pedidos);
        }

        [Fact]
        public async Task Sugestoes_do_Brasil_com_token_de_sessao()
        {
            _http.Responder = p => HttpFalso.Json(
                "{\"suggestions\":[{\"placePrediction\":{\"placeId\":\"a\",\"text\":{\"text\":\"Campinas - SP, Brasil\"}}}," +
                "{\"queryPrediction\":{\"text\":{\"text\":\"campinas shopping\"}}}]}");

            var lista = await Criar().SugerirAsync("Campinas", "sessao-1", CancellationToken.None);

            Assert.Equal("Campinas - SP, Brasil", lista.Single().Texto);
            Assert.Equal("a", lista.Single().PlaceId);
            var corpo = JObject.Parse(_http.Corpos.Single());
            Assert.Equal("br", (string)corpo["includedRegionCodes"][0]);
            Assert.Equal("sessao-1", (string)corpo["sessionToken"]);
            Assert.Equal("pt-BR", (string)corpo["languageCode"]);
        }

        [Fact]
        public async Task Testar_chave_usa_a_chave_informada_e_faz_sugestao_e_rota()
        {
            _chave = null;
            _http.Responder = p => p.RequestUri.ToString() == GoogleRotaService.UrlRotas
                ? HttpFalso.Json(RotaComPedagio)
                : HttpFalso.Json("{}");

            await Criar().TestarChaveAsync(" nova ", CancellationToken.None);

            Assert.Equal(2, _http.Pedidos.Count);
            Assert.All(_http.Pedidos, p => Assert.Equal("nova", p.Headers.GetValues("X-Goog-Api-Key").Single()));
        }

        [Fact]
        public async Task Testar_chave_vazia()
        {
            var e = await Assert.ThrowsAsync<FalhaRotaException>(() => Criar().TestarChaveAsync("", CancellationToken.None));
            Assert.Equal("Cole a chave antes de testar.", e.Message);
        }
    }
}
