using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Infrastructure.Options;
using ERX.Tezos;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class TezosPublisher : IBlockchainPublisher
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TezosRpcClient _tezosClient;
        private readonly TezosPublisherOptions _options;

        public TezosPublisher(TezosRpcClient tezosClient, IHttpClientFactory httpClientFactory, IOptions<TezosPublisherOptions> options)
        {
            _tezosClient = tezosClient;
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
        }

        public async Task<string> PublishAsync<T>(T data, int attempt = 0) where T : class
        {
            if (attempt >= 10) return null;

            // get information from blockchain needed for creating an operation
            var counter = await _tezosClient.GetContractCounterAsync(_options.Source).ConfigureAwait(false);
            var branch = await _tezosClient.GetBranchIdAsync().ConfigureAwait(false);

            // prepare data for forge
            var forgeJson = CreateSmartContractContent(branch, ++counter, data);

            // forge
            var forgeResult = await _tezosClient.PostHelpersForgeOperationAsync(forgeJson).ConfigureAwait(false);
            var forgeResultWithOperationPrefix = HexadecimalConverter.ToString(AddOperationPrefix(forgeResult));

            // sign
            var injectPayload = await GetInjectPayloadAsync(forgeResultWithOperationPrefix).ConfigureAwait(false);

            string operationHash;
            try
            {
                // inject
                operationHash = await _tezosClient.PostInjectionOperationAsync($"\"{injectPayload}\"").ConfigureAwait(false);
            }
            catch (Exception)
            {
                var randomDelay = new Random().Next(0, 10 * attempt) * 1000;
                await Task.Delay(10000 + randomDelay);
                operationHash = await PublishAsync(data, ++attempt);
            }

            return operationHash;
        }

        private async Task<string> GetInjectPayloadAsync(string digest)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, _options.SignUri);
            if (!string.IsNullOrEmpty(digest))
            {
                request.Content = new StringContent($"\"{digest}\"");
                request.Content.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
            }

            var client = _httpClientFactory.CreateClient();
            using var response = await client.SendAsync(request).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            await using var responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            using var document = await JsonDocument.ParseAsync(responseStream).ConfigureAwait(false);
            var rootElement = document.RootElement;
            var result = rootElement.GetProperty("inject_payload").GetString();
            await responseStream.FlushAsync().ConfigureAwait(false);

            return result;
        }

        private string CreateSmartContractContent<T>(string branch, ulong counter, T data)
            where T : class
        {
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            var content = System.Text.Json.JsonSerializer.Serialize(data, options);

            var obj = new
            {
                branch = branch,
                contents = new[]
                {
                    new {
                        kind = "origination",
                        source = _options.Source,
                        fee = _options.Fee.ToString(),
                        counter = counter.ToString(),
                        gas_limit = _options.GasLimit.ToString(),
                        storage_limit = _options.StorageLimit.ToString(),
                        balance = "0",
                        script = new
                        {
                            storage = new { prim = "Unit" },
                            code = new object[]
                            {
                                new { prim = "parameter", args = new[] { new { prim = "nat" } } },
                                new { prim = "storage", args = new[] { new { prim = "unit" } } },
                                new { prim = "code", args = new object[]
                                    {
                                        new object[]
                                        {
                                            new
                                            {
                                                prim = "PUSH",
                                                args = new object[]
                                                {
                                                    new { prim = "string" },
                                                    new { @string = content }
                                                }
                                            },
                                            new { prim = "FAILWITH" }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            var json = System.Text.Json.JsonSerializer.Serialize(obj, options);
            return json;
        }

        private static byte[] AddOperationPrefix(string dataHex)
        {
            if (dataHex == null) throw new ArgumentNullException(nameof(dataHex));

            var operationPayload = new ReadOnlySpan<byte>();
            operationPayload = operationPayload.Append(new byte[] { 0x03 });
            operationPayload = operationPayload.Append(HexadecimalConverter.ToByteSpan(dataHex));

            return operationPayload.ToArray();
        }
    }
}
