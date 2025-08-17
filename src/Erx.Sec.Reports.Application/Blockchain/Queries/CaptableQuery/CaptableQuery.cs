using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using MediatR;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Blockchain.Queries.CaptableQuery
{
    public class CaptableQuery : IRequest<List<CaptableQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CaptableQueryHandler : IRequestHandler<CaptableQuery, List<CaptableQueryResult>>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IEncryptionService _encryptionService;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;

        public CaptableQueryHandler(
            IDateTimeProvider dateTimeProvider,
            IMySqlRepository mySqlRepository,
            IEncryptionService encryptionService,
            ILogger logger,
            IConfiguration configuration)
        {
            _dateTimeProvider = dateTimeProvider;
            _mySqlRepository = mySqlRepository;
            _encryptionService = encryptionService;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<CaptableQueryResult>> Handle(CaptableQuery request, CancellationToken cancellationToken)
        {
            var utcDateTime = _dateTimeProvider.Parse(request.DateTime).AddDays(1).AddHours(-7);
            var sw = Stopwatch.StartNew();
            var positions = await _mySqlRepository.GetAccountPositionsAsync(utcDateTime);
            _logger.Information("Positions - {Count}, {Elapsed}", positions.Count.ToString("N"), sw.Elapsed);

            sw.Restart();
            var products = await _mySqlRepository.GetProductsAsync();
            _logger.Information("Products - {Count}, {Elapsed}", products.Count.ToString("N"), sw.Elapsed);

            sw.Restart();
            var passphrases = new Dictionary<int, string>();
            var productIds = positions.Select(e => e.ProductId).Distinct();
            foreach (var id in productIds)
            {
                var product = products.FirstOrDefault(e => e.Id == id);
                if (product is null || product.ProductType == ProductType.NationalCurrency) continue;
                var passphrase = await _encryptionService.GetPassphraseAsync(product.Symbol);
                if (string.IsNullOrEmpty(passphrase))
                {
                    passphrase = await _encryptionService.CreatePassphraseAsync(product.Symbol);
                }

                passphrases.Add(product.Id, passphrase);
            }
            _logger.Information("Passphrases - {Count}, {Elapsed}", passphrases.Count.ToString("N"), sw.Elapsed);

            sw.Restart();
            var excludeAccountIds = _configuration["CapTable:ExcludedIds"]?.Split(",") ?? Array.Empty<string>();
            var captable =
                (from position in positions
                 let token = products.FirstOrDefault(e => e.Id == position.ProductId)?.Symbol
                 let passphrase = passphrases.TryGetValue(position.ProductId, out var p) ? p : null
                 let accountId = position.AccountId.ToString()
                 orderby token
                 where !string.IsNullOrWhiteSpace(token)
                       && !string.IsNullOrEmpty(passphrase)
                       && excludeAccountIds.All(e => e != accountId)
                 select new CaptableQueryResult
                 {
                     Amount = position.Amount,
                     Id = _encryptionService.Encrypt(passphrase, accountId),
                     Token = token
                 }).ToList();
            _logger.Information("Captable - {Count}, {Elapsed}", captable.Count.ToString("N"), sw.Elapsed);

            return captable;
        }
    }
}
