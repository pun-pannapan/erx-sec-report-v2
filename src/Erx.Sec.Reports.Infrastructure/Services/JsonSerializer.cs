using Erx.Sec.Reports.Application.Interfaces;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class JsonSerializer : IJsonSerializer
    {
        private readonly JsonSerializerOptions _options;

        public JsonSerializer(IOptions<JsonSerializerOptions> options)
        {
            _options = options.Value;
        }

        public string Serialize<T>(T value)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(value, _options);
            return json;
        }

        public T Deserialize<T>(string json)
        {
            var obj = System.Text.Json.JsonSerializer.Deserialize<T>(json, _options);
            return obj;
        }

        public bool TryDeserialize<T>(string json, out T result)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                result = default;
                return false;
            }

            var isValid = true;
            try
            {
                result = Deserialize<T>(json);
            }
            catch
            {
                isValid = false;
                result = default;
            }
            return isValid;
        }
    }
}
