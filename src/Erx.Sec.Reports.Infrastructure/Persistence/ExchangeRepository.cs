using System.Collections.Generic;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Infrastructure.Options;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Serilog;

namespace Erx.Sec.Reports.Infrastructure.Persistence
{
    internal class ExchangeRepository<TEntity> :
        CosmosRepository<TEntity>,
        IExchangeRepository<TEntity> where TEntity : IBaseModel
    {
        public ExchangeRepository(
            CosmosClient cosmosClient,
            IOptions<CosmosDbOption> cosmosDbOption,
            IEnumerable<IValidator<TEntity>> validators,
            ILogger logger) :
            base(cosmosClient, cosmosDbOption, validators, logger)
        {
        }

        protected override string DatabaseName => "exchange";
    }
}
