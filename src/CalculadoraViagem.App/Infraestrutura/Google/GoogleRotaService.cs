using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CalculadoraViagem.App.Infraestrutura.Google
{
    /// <summary>
    /// Places API (New) Autocomplete e Routes API computeRoutes por REST (docs/08, ADR-0004).
    /// Toda falha vira <see cref="FalhaRotaException"/> com mensagem para o usuário; o detalhe técnico vai para o log.
    /// </summary>
    public sealed class GoogleRotaService : IRotaService, IDisposable
    {
        public const string UrlAutocomplete = "https://places.googleapis.com/v1/places:autocomplete";
        public const string UrlRotas = "https://routes.googleapis.com/directions/v2:computeRoutes";
        public const string CamposRota = "routes.distanceMeters,routes.duration,routes.travelAdvisory.tollInfo";
        public const string CamposSugestao = "suggestions.placePrediction.placeId,suggestions.placePrediction.text.text";
        public static readonly TimeSpan TempoLimite = TimeSpan.FromSeconds(10);

        private readonly HttpClient _http;
        private readonly Func<string> _lerChave;
        private readonly Action<string, Exception> _registrarErro;
        private readonly Dictionary<string, Rota> _cacheRotas = new Dictionary<string, Rota>();

        /// <param name="lerChave">Lê a chave atual (pode mudar nas Configurações).</param>
        /// <param name="manipulador">Para testes; null usa a rede.</param>
        public GoogleRotaService(Func<string> lerChave, Action<string, Exception> registrarErro = null, HttpMessageHandler manipulador = null)
        {
            _lerChave = lerChave;
            _registrarErro = registrarErro ?? ((m, e) => { });
            _http = manipulador == null ? new HttpClient() : new HttpClient(manipulador);
            _http.Timeout = TempoLimite;
        }

        public bool Disponivel => !string.IsNullOrWhiteSpace(_lerChave());

        public async Task<IList<SugestaoEndereco>> SugerirAsync(string texto, string tokenSessao, CancellationToken ct)
        {
            var corpo = new JObject
            {
                ["input"] = texto,
                ["includedRegionCodes"] = new JArray("br"),
                ["languageCode"] = "pt-BR"
            };
            if (!string.IsNullOrEmpty(tokenSessao)) corpo["sessionToken"] = tokenSessao;

            var json = await EnviarAsync(UrlAutocomplete, CamposSugestao, corpo, Chave(), ct).ConfigureAwait(false);
            return LerSugestoes(json);
        }

        public async Task<Rota> CalcularRotaAsync(SugestaoEndereco origem, SugestaoEndereco destino, CancellationToken ct)
        {
            var chaveCache = origem.PlaceId + "|" + destino.PlaceId;
            Rota rota;
            if (_cacheRotas.TryGetValue(chaveCache, out rota)) return rota;

            var corpo = CorpoRota(new JObject { ["placeId"] = origem.PlaceId }, new JObject { ["placeId"] = destino.PlaceId });
            var json = await EnviarAsync(UrlRotas, CamposRota, corpo, Chave(), ct).ConfigureAwait(false);
            rota = LerRota(json);
            rota.Origem = origem.Texto;
            rota.Destino = destino.Texto;
            _cacheRotas[chaveCache] = rota;
            return rota;
        }

        public async Task TestarChaveAsync(string chave, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(chave)) throw new FalhaRotaException(TipoFalhaRota.SemChave, "Cole a chave antes de testar.");
            chave = chave.Trim();
            var sugestao = new JObject { ["input"] = "Campinas", ["includedRegionCodes"] = new JArray("br"), ["languageCode"] = "pt-BR" };
            LerSugestoes(await EnviarAsync(UrlAutocomplete, CamposSugestao, sugestao, chave, ct).ConfigureAwait(false));
            var rota = CorpoRota(new JObject { ["address"] = "Campinas, SP" }, new JObject { ["address"] = "Jundiaí, SP" });
            LerRota(await EnviarAsync(UrlRotas, CamposRota, rota, chave, ct).ConfigureAwait(false));
        }

        public void Dispose()
        {
            _http.Dispose();
        }

        // ---------------- Leitura das respostas (públicas para teste) ----------------

        public static IList<SugestaoEndereco> LerSugestoes(JObject json)
        {
            var lista = new List<SugestaoEndereco>();
            var sugestoes = json["suggestions"] as JArray;
            if (sugestoes == null) return lista;
            foreach (var s in sugestoes)
            {
                var previsao = s["placePrediction"];
                var id = (string)previsao?["placeId"];
                var texto = (string)previsao?["text"]?["text"];
                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(texto)) lista.Add(new SugestaoEndereco(id, texto));
            }
            return lista;
        }

        public static Rota LerRota(JObject json)
        {
            var rotas = json["routes"] as JArray;
            if (rotas == null || rotas.Count == 0) throw new FalhaRotaException(TipoFalhaRota.SemRota);
            var r = rotas[0];

            var metros = (decimal?)r["distanceMeters"] ?? 0m;
            if (metros <= 0) throw new FalhaRotaException(TipoFalhaRota.SemRota);

            var rota = new Rota { DistanciaIdaKm = Math.Round(metros / 1000m, 1, MidpointRounding.AwayFromZero) };

            var duracao = (string)r["duration"]; // "20400s"
            decimal segundos;
            if (duracao != null && duracao.EndsWith("s", StringComparison.Ordinal) &&
                decimal.TryParse(duracao.TrimEnd('s'), NumberStyles.Number, CultureInfo.InvariantCulture, out segundos))
            {
                rota.DuracaoIda = TimeSpan.FromSeconds((double)segundos);
            }

            // Sem tollInfo: não há pedágio previsto. tollInfo sem preço: há pedágio, valor desconhecido.
            var pedagio = r["travelAdvisory"]?["tollInfo"];
            if (pedagio == null)
            {
                rota.PedagioIdaEstimado = 0m;
            }
            else
            {
                var precos = (pedagio["estimatedPrice"] as JArray)?
                    .Where(p => string.Equals((string)p["currencyCode"], "BRL", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                rota.PedagioIdaEstimado = precos == null || precos.Count == 0
                    ? (decimal?)null
                    : precos.Sum(p => ((decimal?)p["units"] ?? 0m) + ((decimal?)p["nanos"] ?? 0m) / 1000000000m);
            }
            return rota;
        }

        /// <summary>Traduz a resposta de erro do Google (docs/08, seção 5).</summary>
        public static TipoFalhaRota ClassificarErro(HttpStatusCode status, string corpo)
        {
            var codigo = (int)status;
            if (codigo == 429) return TipoFalhaRota.CotaExcedida;
            if (codigo == 401 || codigo == 403) return TipoFalhaRota.ChaveInvalida;
            if (codigo == 400 && corpo != null &&
                (corpo.IndexOf("API_KEY", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 corpo.IndexOf("API key", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return TipoFalhaRota.ChaveInvalida;
            }
            if (codigo == 404 || (codigo == 400 && corpo != null && corpo.IndexOf("route", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return TipoFalhaRota.SemRota;
            }
            return TipoFalhaRota.Outro;
        }

        // ---------------- HTTP ----------------

        private string Chave()
        {
            var chave = _lerChave();
            if (string.IsNullOrWhiteSpace(chave)) throw new FalhaRotaException(TipoFalhaRota.SemChave);
            return chave.Trim();
        }

        private static JObject CorpoRota(JObject origem, JObject destino)
        {
            return new JObject
            {
                ["origin"] = origem,
                ["destination"] = destino,
                ["travelMode"] = "DRIVE",
                ["routingPreference"] = "TRAFFIC_UNAWARE",
                ["extraComputations"] = new JArray("TOLLS"),
                ["languageCode"] = "pt-BR",
                ["units"] = "METRIC"
            };
        }

        private async Task<JObject> EnviarAsync(string url, string campos, JObject corpo, string chave, CancellationToken ct)
        {
            using (var pedido = new HttpRequestMessage(HttpMethod.Post, url))
            {
                pedido.Headers.Add("X-Goog-Api-Key", chave);
                pedido.Headers.Add("X-Goog-FieldMask", campos);
                pedido.Content = new StringContent(corpo.ToString(Formatting.None), Encoding.UTF8, "application/json");

                HttpResponseMessage resposta;
                try
                {
                    resposta = await _http.SendAsync(pedido, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw; // cancelado pelo próprio programa (ex.: usuário continuou digitando)
                }
                catch (OperationCanceledException e)
                {
                    _registrarErro("Google: tempo esgotado em " + url, e);
                    throw new FalhaRotaException(TipoFalhaRota.TempoEsgotado, e);
                }
                catch (HttpRequestException e)
                {
                    var tipo = ErroDeCertificado(e) ? TipoFalhaRota.Certificado : TipoFalhaRota.SemConexao;
                    _registrarErro("Google: falha de conexão em " + url, e);
                    throw new FalhaRotaException(tipo, e);
                }

                using (resposta)
                {
                    var texto = await resposta.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!resposta.IsSuccessStatusCode)
                    {
                        var tipo = ClassificarErro(resposta.StatusCode, texto);
                        // O corpo de erro do Google não contém a chave; seguro para o log
                        _registrarErro("Google: HTTP " + (int)resposta.StatusCode + " em " + url + ": " + texto, null);
                        throw new FalhaRotaException(tipo);
                    }
                    try
                    {
                        return JObject.Parse(string.IsNullOrWhiteSpace(texto) ? "{}" : texto);
                    }
                    catch (JsonException e)
                    {
                        _registrarErro("Google: resposta inválida em " + url, e);
                        throw new FalhaRotaException(TipoFalhaRota.Outro, e);
                    }
                }
            }
        }

        private static bool ErroDeCertificado(Exception e)
        {
            for (var atual = e; atual != null; atual = atual.InnerException)
            {
                if (atual is AuthenticationException) return true;
                var web = atual as WebException;
                if (web != null && (web.Status == WebExceptionStatus.TrustFailure || web.Status == WebExceptionStatus.SecureChannelFailure)) return true;
            }
            return false;
        }
    }
}
