using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using WithdrawTicket = Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages.WithdrawTicket;

namespace Erx.Sec.Reports.Infrastructure.Apex
{
    internal class ApexService : IApexService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger _logger;
        private readonly IJsonSerializer _jsonSerializer;

        public ApexService(IHttpClientFactory httpClientFactory, ILogger logger, IJsonSerializer jsonSerializer)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _jsonSerializer = jsonSerializer;
        }

        public async Task<ApexAccount> GetApexAccountByIdAsync(int accountId)
        {
            var content = new { OMSId = 1, AccountId = accountId };
            var account = await ApexRequestAsync<ApexAccount>("GetAccountInfo", content);
            return account;
        }

        public Task<string> GetApexAccountNameByIdAsync(int accountId)
        {
            throw new System.NotImplementedException();
        }

        public async Task<ApexUserInfoResponse> GetUserInfoAsync(string oktaId)
        {
            var accountInfos = await ApexRequestAsync<ApexUserInfoResponse>("GetUserInfo", new
            {
                UserName = oktaId,
                OMSId = 1
            });
            return accountInfos;
        }

        public async Task<ApexProduct> GetProductByIdAsync(int productId)
        {
            var content = new { OMSId = 1, ProductId = productId };
            var product = await ApexRequestAsync<ApexProduct>("GetProduct", content);
            return product;
        }

        public async Task<List<ApexProduct>> GetProductsAsync(bool getDisabled = false)
        {
            var products = await ApexRequestAsync<List<ApexProduct>>("GetProducts", new
            {
                OMSId = 1,
                GetDisabled = getDisabled
            });
            return products;
        }

        public async Task<ApexGetLevel1> GetLevel1Async(int instrumentId)
        {
            var level1 = await ApexRequestAsync<ApexGetLevel1>("GetLevel1", new
            {
                OMSId = 1,
                InstrumentId = instrumentId
            });
            return level1;
        }

        public async Task<DepositInfo> GetDepositInfoAsync(int accountId, int referenceId)
        {
            var tickets = await ApexRequestAsync<List<DepositTicket>>("GetDepositTickets", new
            {
                OMSId = 1,
                OperatorId = 1,
                AccountId = accountId
            });

            var ticket = tickets?.FirstOrDefault(e => e.TicketNumber == referenceId);
            if (ticket is null) return default;
            ticket.DepositInfoObject = string.IsNullOrWhiteSpace(ticket.DepositInfo)
                ? default
                : _jsonSerializer.Deserialize<DepositInfo>(ticket.DepositInfo);
            return ticket.DepositInfoObject;
        }

        public async Task<WithdrawTicket> GetWithdrawInfoAsync(int accountId, int referenceId)
        {
            var tickets = await ApexRequestAsync<List<WithdrawTicket>>("GetWithdrawTickets", new
            {
                OMSId = 1,
                OperatorId = 1,
                AccountId = accountId
            });

            var ticket = tickets?.FirstOrDefault(e => e.TicketNumber == referenceId);
            if (ticket is null) return default;
            ticket.WithdrawTransactionDetailsObject = string.IsNullOrWhiteSpace(ticket.WithdrawTransactionDetails)
                ? default
                : _jsonSerializer.Deserialize<WithdrawTransactionDetailsObject>(ticket.WithdrawTransactionDetails);

            ticket.TemplateFormObject = string.IsNullOrWhiteSpace(ticket.TemplateForm)
                ? default
                : _jsonSerializer.Deserialize<TemplateFormObject>(ticket.TemplateForm);
            return ticket;
        }

        public async Task<ApexInstrument> GetInstrumentByIdAsync(int instrumentId)
        {
            var content = new
            {
                OMSId = 1,
                InstrumentId = instrumentId
            };
            var instrument = await ApexRequestAsync<ApexInstrument>("GetInstrument", content);
            return instrument;
        }

        public async Task<List<ApexInstrument>> GetInstrumentsAsync()
        {
            var instruments = await ApexRequestAsync<List<ApexInstrument>>("GetInstruments", new
            {
                OMSId = 1,
                InstrumentState = "both"
            });
            return instruments;
        }

        public bool TryGetIpAddress(long orderIpAddress, out string ipAddress)
        {
            throw new System.NotImplementedException();
        }

        public Task<List<ApexAccountInformation>> GetAccountsAsync(int startIndex, int limit) =>
            ApexRequestAsync<List<ApexAccountInformation>>("GetAccounts", new
            {
                OMSId = 1,
                StartIndex = startIndex,
                Limit = limit
            });

        public async Task<List<ApexAccountInformation>> GetAllAccountsAsync(int limit = 100)
        {
            var startIndex = 0;
            var accounts = new List<ApexAccountInformation>();
            List<ApexAccountInformation> tmpAccounts;
            do
            {
                var content = new
                {
                    OMSId = 1,
                    StartIndex = startIndex,
                    Limit = limit
                };
                tmpAccounts = await GetAccountsAsync(startIndex, limit);
                accounts.AddRange(tmpAccounts);
                startIndex += limit;
            } while (tmpAccounts.Count == limit);

            return accounts;
        }

        public async Task<List<AccountProviderInfo>> GetAccountProviderListAsync()
        {
            var response = await ApexRequestAsync<AccountProviderResponse>(
                "AM_GetAccountProvidersInfoList", new
                {
                    OMSId = 1,
                    AssetManagerId = 1
                });

            var result = response?.AccountProviderInfos == null || !response.AccountProviderInfos.Any()
                ? null
                : response.AccountProviderInfos;
            return result;
        }

        public Task<List<ApexAccountPosition>> GetAccountPositionsAsync(int accountId) =>
            ApexRequestAsync<List<ApexAccountPosition>>("GetAccountPositions", new
            {
                OMSId = 1,
                AccountId = accountId
            });

        public async IAsyncEnumerable<List<Position>> GetAllAccountPositionsAsync(int limit = 100)
        {
            var startIndex = 0;
            AllAccountPositions positions;
            do
            {
                var content = new
                {
                    OMSId = 1,
                    StartIndex = startIndex,
                    Limit = limit,
                    ProductId = 0,
                    includeZeroBalance = false
                };
                positions = await ApexRequestAsync<AllAccountPositions>("GetAllAccountPositions", content);
                if (positions is null)
                {
                    _logger.Warning("GetAllAccountPositions is null");
                    break;
                }
                yield return positions.AccountPositions.SelectMany(e => e.Positions).ToList();
                startIndex += limit;
            } while (positions.AccountPositions is not null && positions.AccountPositions.Count == limit);
        }

        private async Task<T> ApexRequestAsync<T>(string function, object request)
        {
            var jsonRequest = _jsonSerializer.Serialize(request);
            var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            using var client = _httpClientFactory.CreateClient("ApexService");
            using var response = await client.PostAsync(function, stringContent);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(json)
                ? default
                : json.ToLowerInvariant().Contains("endpoint not found")
                    ? default
                    : _jsonSerializer.Deserialize<T>(json);
        }
    }
}
