using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CalculadoraViagem.Core.Abstracoes;
using CalculadoraViagem.Core.Modelos;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace CalculadoraViagem.App.Infraestrutura.Persistencia
{
    /// <summary>
    /// Configuração em config.json (ADR-0006). Gravação atômica: escreve em .tmp e troca.
    /// Arquivo corrompido é renomeado para config.corrompido-AAAAMMDD-HHMMSS.json.
    /// </summary>
    public sealed class JsonConfigRepository : IConfigRepository
    {
        private static readonly JsonSerializerSettings Opcoes = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            Converters = { new StringEnumConverter() },
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            Culture = System.Globalization.CultureInfo.InvariantCulture
        };

        private readonly string _pasta;
        private readonly Func<DateTime> _agora;

        public JsonConfigRepository(string pasta, Func<DateTime> agora = null)
        {
            _pasta = pasta;
            _agora = agora ?? (() => DateTime.Now);
        }

        public string Caminho => Path.Combine(_pasta, "config.json");

        public string AvisoUltimaCarga { get; private set; }

        public Configuracao Carregar()
        {
            AvisoUltimaCarga = null;
            if (!File.Exists(Caminho))
            {
                var nova = Configuracao.Padrao();
                Salvar(nova);
                return nova;
            }

            try
            {
                var config = JsonConvert.DeserializeObject<Configuracao>(File.ReadAllText(Caminho, Encoding.UTF8), Opcoes);
                if (config == null) throw new JsonException("arquivo vazio");
                // "null" escrito à mão no arquivo não pode derrubar a tela
                if (config.Veiculos == null) config.Veiculos = new List<Veiculo>();
                if (config.PrecoLitroPadrao == null) config.PrecoLitroPadrao = new Dictionary<Combustivel, decimal>();
                config.Veiculos.RemoveAll(v => v == null);
                return config;
            }
            catch (JsonException)
            {
                var copia = Path.Combine(_pasta, "config.corrompido-" + _agora().ToString("yyyyMMdd-HHmmss") + ".json");
                File.Move(Caminho, copia);
                AvisoUltimaCarga = "O arquivo de configuração estava danificado e foi substituído pelos valores padrão. " +
                                   "Uma cópia foi guardada em " + copia + ".";
                var nova = Configuracao.Padrao();
                Salvar(nova);
                return nova;
            }
        }

        public void Salvar(Configuracao configuracao)
        {
            Directory.CreateDirectory(_pasta);
            var temporario = Caminho + ".tmp";
            File.WriteAllText(temporario, JsonConvert.SerializeObject(configuracao, Opcoes), new UTF8Encoding(false));
            if (File.Exists(Caminho))
            {
                File.Replace(temporario, Caminho, null);
            }
            else
            {
                File.Move(temporario, Caminho);
            }
        }
    }
}
