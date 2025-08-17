using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.SecConfiguration
{
    internal class SecConfiguration : ISecConfiguration
    {
        private readonly ISecRepository<Configuration> _repository;

        public SecConfiguration(ISecRepository<Configuration> repository)
        {
            _repository = repository;
        }

        public async Task<List<string>> GetTypeAsync()
        {
            var configQuery = await _repository.QueryDefinitionAsync();
            return configQuery.Select(e => e.Type).Distinct().ToList();
        }

        public async Task<List<Configuration>> GetAsync(string type)
        {
            var configQuery = await _repository.QueryDefinitionAsync(q => q.Where(e => e.Type == type && !e.IsDeleted));
            return configQuery.ToList();
        }

        public async Task CreateAsync(string type, string value, string description)
        {
            var config = new Configuration
            {
                Value = value,
                Description = description,
                Id = Guid.NewGuid().ToString("N"),
                IsDeleted = false,
                Type = type
            };

            await _repository.CreateEntityAsync(config);
        }

        public async Task UpdateAsync(Configuration config)
        {
            var currentConfig = await _repository.GetEntityByIdAsync(config.Id, config.Type);
            if (currentConfig is null)
            {
                throw new NullReferenceException();
            }

            currentConfig.Description = config.Description;
            currentConfig.Value = config.Value;
            await _repository.UpdateEntityAsync(currentConfig);
        }

        public async Task DeleteAsync(string id, string type)
        {
            var currentConfig = await _repository.GetEntityByIdAsync(id, type);
            if (currentConfig is null)
            {
                throw new NullReferenceException();
            }

            currentConfig.IsDeleted = true;
            await _repository.UpdateEntityAsync(currentConfig);
        }

        public Task<List<Configuration>> GetExcludedInvestorIdsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Configuration>> GetExcludedAccountIdsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Configuration>> GetExchangeRateEmailListAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Configuration>> GetDailyOutstandingEmailListAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Configuration>> GetDailyTradeConfirmationResultListAsync()
        {
            throw new NotImplementedException();
        }

        public Task<string> GetRemarketerInvestorIdAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<string>> GetWalletIssuersAsync(string productName)
        {
            throw new NotImplementedException();
        }
    }
}
