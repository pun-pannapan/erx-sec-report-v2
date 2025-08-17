using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.SecService
{
    internal class SecService : ISecService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly SecOptions _secOptions;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly ICache _cache;

        public SecService(IHttpClientFactory clientFactory, IOptions<SecOptions> secOptions, IJsonSerializer jsonSerializer, ICache cache)
        {
            _clientFactory = clientFactory;
            _jsonSerializer = jsonSerializer;
            _cache = cache;
            _secOptions = secOptions.Value;
        }

        public async Task<byte[]> EncryptAsync(DateTime date, Stream stream, bool isMonthly)
        {
            var key = await GetEncryptionKeyAsync(date, isMonthly);
            using var aes = new AesManaged
            {
                Mode = CipherMode.CBC,
                Padding = PaddingMode.PKCS7,
                KeySize = 256,
                Key = key!.Key,
                IV = key.IV
            };
            await using var streamReader = new MemoryStream();
            await stream.CopyToAsync(streamReader).ConfigureAwait(false);
            var dataBytes = streamReader.ToArray();

            await using var compressedStream = new MemoryStream();
            await using var zipStream = new GZipStream(compressedStream, CompressionMode.Compress);
            await zipStream.WriteAsync(dataBytes, 0, dataBytes.Length);
            zipStream.Close();
            var compressedBytes = compressedStream.ToArray();
            return await TransformAsync(compressedBytes, aes.CreateEncryptor(key.Key, key.IV));
        }

        public async Task<byte[]> DecryptAsync(DateTime date, Stream stream, bool isMonthly)
        {
            try
            {
                var key = await GetEncryptionKeyAsync(date, isMonthly);
                using var aes = new AesManaged
                {
                    Mode = CipherMode.CBC,
                    Padding = PaddingMode.PKCS7,
                    KeySize = 256,
                    Key = key!.Key,
                    IV = key.IV
                };
                stream.Position = 0;
                await using var streamReader = new MemoryStream();
                await stream.CopyToAsync(streamReader).ConfigureAwait(false);
                var encryptedBytes = streamReader.ToArray();
                var decryptBytes = await TransformAsync(encryptedBytes, aes.CreateDecryptor(aes.Key, aes.IV)).ConfigureAwait(false);
                await using var compressedStream = new MemoryStream(decryptBytes);
                await using var zipStream = new GZipStream(compressedStream, CompressionMode.Decompress);
                await using var resultStream = new MemoryStream();
                await zipStream.CopyToAsync(resultStream).ConfigureAwait(false);
                var decompressedBytes = resultStream.ToArray();
                return decompressedBytes;
            }
            catch (Exception e)
            {
                throw new Exception("DateTime not match");
            }
        }

        public async Task UploadFileAsync(string fileName, byte[] bytes)
        {
            if (!_secOptions.IsUploadEnabled) return;
            await using var streamReader = new MemoryStream(bytes);
            var session = await InitialUploadSessionAsync(fileName, bytes.Length).ConfigureAwait(false);

            foreach (var part in session.FileSplits)
            {
                await UploadFilePartAsync(session.UploadUrl, part, bytes).ConfigureAwait(false);
            }
        }

        public async Task<SecTemplateFile> GetTemplateFile(TemplateFile file)
        {
            var token = await GetAccessTokenAsync();
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            var url = file switch
            {
                TemplateFile.All => "api/Template",
                TemplateFile.OrderBook => "api/Template/OrderBook",
                TemplateFile.TradeBook => "api/Template/TradeBook",
                TemplateFile.DtwReport => "api/Template/DTWReport",
                TemplateFile.OtcReport => "api/Template/OTCReport",
                TemplateFile.BusWallet => "api/Template/BusWallet",
                TemplateFile.ProfilePortal => "api/Template/ProfilePortal",
                TemplateFile.ProfileListing => "api/Template/ProfileListing",
                TemplateFile.PartnerProfileExchange => "api/Template/PartnerProfileExchange",
                TemplateFile.Identification => "api/Template/Identification",
                TemplateFile.CusWallet => "api/Template/CusWallet",
                TemplateFile.CusData => "api/Template/CusData",
                TemplateFile.CusOutstanding => "api/Template/CusOutstanding",
                TemplateFile.DtwIcoPortal => "api/Template/DTWReportICO",
                TemplateFile.BusWalletIcoPortal => "api/Template/BusWalletICO",
                TemplateFile.CusDataIcoPortal => "api/Template/CusDataICO",
                TemplateFile.CusIdentificationIcoPortal => "api/Template/IdentificationICO",
                TemplateFile.CusOutstandingIcoPortal => "api/Template/CusOutstandingICO",
                TemplateFile.CusWalletIcoPortal => "api/Template/CusWalletICO",
                _ => throw new ArgumentOutOfRangeException(nameof(file), file, null)
            };
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url)
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"}
                }
            };
            var response = await httpClient.SendAsync(requestMessage);
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new Exception(content);
            }
            var stream = await response.Content.ReadAsStreamAsync();
            var result = new SecTemplateFile
            {
                FileName = file switch
                {
                    TemplateFile.All => "templates.zip",
                    _ => $"{file}.csv"
                },
                ContentType = file switch
                {
                    TemplateFile.All => "application/zip",
                    _ => "text/csv"
                },
                Stream = stream
            };

            return result;
        }

        public async Task<SecTemplateFile> GetMasterFile(MasterFile file)
        {
            var token = await GetAccessTokenAsync();
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            var url = file switch
            {
                MasterFile.All => "api/MasterData",
                MasterFile.BusinessType => "api/MasterData/businesstype",
                MasterFile.ChannelOfService => "api/MasterData/ChannelOfService",
                MasterFile.CustomerStatus => "api/MasterData/CustomerStatus",
                MasterFile.DealerCustomerStatus => "api/MasterData/DealerCustomerStatus",
                MasterFile.EducationLevel => "api/MasterData/EducationLevel",
                MasterFile.Occupation => "api/MasterData/Occupation",
                MasterFile.OrderStatus => "api/MasterData/OrderStatus",
                MasterFile.SuitabilityTestScore => "api/MasterData/SuitabilityTestScore",
                MasterFile.TokenType => "api/MasterData/TokenType",
                MasterFile.TradeType => "api/MasterData/TradeType",
                MasterFile.TransactionPurpose => "api/MasterData/TransactionPurpose",
                MasterFile.UserChannel => "api/MasterData/UserChannel",
                MasterFile.WalletFlag => "api/MasterData/WalletFlag",
                MasterFile.WalletType => "api/MasterData/WalletType",
                MasterFile.CustomerType => "api/MasterData/CustomerType",
                MasterFile.Bank => "api/MasterData/Bank",
                MasterFile.BankBranch => "api/MasterData/BankBranch",
                MasterFile.OrderType => "api/MasterData/OrderType",
                MasterFile.OrderTypeSubType => "api/MasterData/OrderTypeSubType",
                MasterFile.OrderTypeActiveFrom => "api/MasterData/OrderTypeActiveFrom",
                MasterFile.OrderTypeActiveUntil => "api/MasterData/OrderTypeActiveUntil",
                MasterFile.DigitalAssetAndCurrency => "api/MasterData/DigitalAssetAndCurrency",
                MasterFile.Country => "api/MasterData/Country",
                MasterFile.Title => "api/MasterData/Title",
                MasterFile.Location => "api/MasterData/locations",
                MasterFile.Nationality => "api/MasterData/Nationality",
                MasterFile.PartnerExchange => "api/MasterData/PartnerExchange",
                _ => throw new ArgumentOutOfRangeException(nameof(file), file, null)
            };
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url)
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"}
                }
            };
            var response = await httpClient.SendAsync(requestMessage);
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new Exception(content);
            }
            var stream = await response.Content.ReadAsStreamAsync();
            var result = new SecTemplateFile
            {
                FileName = file switch
                {
                    MasterFile.All => "masters.zip",
                    _ => $"{file}.json"
                },
                ContentType = file switch
                {
                    MasterFile.All => "application/zip",
                    _ => "application/json"
                },
                Stream = stream
            };

            return result;
        }

        public async Task<List<SecUploadStatus>> GetStatus(int page)
        {
            var token = await GetAccessTokenAsync();
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            var request = new
            {
                page_index = page
            };
            var requestString = _jsonSerializer.Serialize(request);
            using var content = new StringContent(requestString, Encoding.UTF8, "application/json");
            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "api/File/status")
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"}
                },
                Content = content
            };
            using var response = await httpClient.SendAsync(requestMessage);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(await response.Content.ReadAsStringAsync());
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = _jsonSerializer.Deserialize<List<SecUploadStatus>>(responseContent);

            return result;
        }

        public async Task<SecFailLog> GetFailedLog(string id)
        {
            var token = await GetAccessTokenAsync();
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"api/File/faillog/{id}")
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"}
                }
            };
            using var response = await httpClient.SendAsync(requestMessage);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(await response.Content.ReadAsStringAsync());
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = _jsonSerializer.Deserialize<SecFailLog>(responseContent);

            return result;
        }

        private async Task<SecAccessToken> GetAccessTokenAsync()
        {
            var key = $"{nameof(SecService)}.{nameof(GetAccessTokenAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var result = await _cache.GetRecordAsync<SecAccessToken>(key);
                return result;
            }

            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            var request = new
            {
                api_key = _secOptions.ApiKey,
                api_secret = _secOptions.ApiSecret
            };
            var requestString = _jsonSerializer.Serialize(request);
            using var content = new StringContent(requestString, Encoding.UTF8, "application/json");
            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "getToken")
            {
                Content = content
            };
            var response = await httpClient.SendAsync(requestMessage).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var tokenResponse = _jsonSerializer.Deserialize<SecAccessToken>(responseString);
            await _cache.SetRecordAsync(key, tokenResponse, TimeSpan.FromSeconds(tokenResponse.ExpiresIn - 60));
            return tokenResponse;
        }

        private async Task<EncryptionKey> GetEncryptionKeyAsync(DateTime date, bool isMonthly)
        {
            var key = isMonthly
                ? $"{nameof(SecService)}.{nameof(GetEncryptionKeyAsync)}.{date:yyyy-MM}"
                : $"{nameof(SecService)}.{nameof(GetEncryptionKeyAsync)}.{date:yyyy-MM-dd}";

            if (await _cache.KeyExistsAsync(key))
            {
                var result = await _cache.GetRecordAsync<EncryptionKey>(key);
                var s = result.EncryptKey.Split(".");
                result.Key = Convert.FromBase64String(s[0]);
                result.IV = Convert.FromBase64String(s[1]);
                return result;
            }

            var token = await GetAccessTokenAsync();
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            var dailyRequest = new { date = date.ToString("yyyy-MM-dd") };
            var monthlyRequest = new { month = date.Month, year = date.Year };
            var requestString = isMonthly
                ? _jsonSerializer.Serialize(monthlyRequest)
                : _jsonSerializer.Serialize(dailyRequest);
            using var content = new StringContent(requestString, Encoding.UTF8, "application/json");
            var url = isMonthly ? "api/DataKey/getEncryptionKeyMonthly" : "api/DataKey/getEncryptionKey";
            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"}
                },
                Content = content
            };
            var response = await httpClient.SendAsync(requestMessage).ConfigureAwait(false);
            var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var encryptionKey = _jsonSerializer.Deserialize<EncryptionKey>(responseString);
            if (encryptionKey is null)
            {
                throw new ArgumentException("Could not get response");
            }
            var splitResponse = encryptionKey.EncryptKey.Split(".");
            encryptionKey.Key = Convert.FromBase64String(splitResponse[0]);
            encryptionKey.IV = Convert.FromBase64String(splitResponse[1]);
            await _cache.SetRecordAsync(key, encryptionKey, TimeSpan.FromDays(1));
            return encryptionKey;
        }

        private async Task<UploadSession> InitialUploadSessionAsync(string fileName, long length)
        {
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            var request = new
            {
                fileName = fileName,
                fileSize = length
            };
            var requestString = _jsonSerializer.Serialize(request);
            var token = await GetAccessTokenAsync();
            using var content = new StringContent(requestString, Encoding.UTF8, "application/json");
            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "api/File/initial")
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"}
                },
                Content = content
            };
            var response = await httpClient.SendAsync(requestMessage).ConfigureAwait(false);
            var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return !response.IsSuccessStatusCode
                ? throw new Exception(responseString)
                : _jsonSerializer.Deserialize<UploadSession>(responseString);
        }

        private async Task<UploadSession> UploadFilePartAsync(string url, FileSplit split, byte[] bytes)
        {
            using var httpClient = _clientFactory.CreateClient("SecuritiesAndExchangeCommission");
            using var content = new ByteArrayContent(bytes, split.Start, split.Length)
            {
                Headers =
                {
                    {"Content-Type", "application/octet-stream"}
                }
            };
            var token = await GetAccessTokenAsync();
            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Headers =
                {
                    {"Authorization", $"{token.TokenType} {token.AccessToken}"},
                    {"FileID", split.Id.ToString()}
                },
                Content = content
            };
            var response = await httpClient.SendAsync(requestMessage).ConfigureAwait(false);
            var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return _jsonSerializer.Deserialize<UploadSession>(responseString);
        }

        private static async Task<byte[]> TransformAsync(byte[] input, ICryptoTransform transform)
        {
            await using var outputStream = new MemoryStream();
            await using var encryptStream = new CryptoStream(outputStream, transform, CryptoStreamMode.Write);

            encryptStream.Write(input, 0, input.Length);
            await encryptStream.FlushFinalBlockAsync();
            return outputStream.ToArray();
        }
    }
}
