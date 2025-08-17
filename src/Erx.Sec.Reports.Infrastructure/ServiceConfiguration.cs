using Erx.Sec.Reports.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http.Headers;

namespace Erx.Sec.Reports.Infrastructure
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<RabbitMqOption>().BindConfiguration("RabbitMq");
            services.AddOptions<CosmosDbOption>().BindConfiguration("CosmosDb");
            services.AddOptions<BotExchangeOptions>().BindConfiguration("BotExchange");
            services.AddOptions<CoinMarketCapOptions>().BindConfiguration("CoinMarketCap");
            services.AddOptions<TezosPublisherOptions>().BindConfiguration("TezosPublisher");

            services.AddOptions<BlobOptions>()
                .Configure<IConfiguration>((options, config) =>
                {
                    options.ConnectionString = config.GetConnectionString("QueueStorage");
                    options.ContainerName = config["OutstandingReport:ContainerName"];
                });

            services.AddOptions<CdnBlobOptions>()
                .BindConfiguration("Cdn")
                .Configure<IConfiguration>((options, config) =>
                {
                    options.ConnectionString = config.GetConnectionString("Cdn");
                });

            services.AddHttpClient("PdfService", c =>
            {
                var endpoint = configuration["PdfService:Endpoint"];
                c.BaseAddress = new Uri(endpoint);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("ApexService", c =>
            {
                var endpoint = configuration["Apex:Endpoint"];
                c.BaseAddress = new Uri(endpoint);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("SecuritiesAndExchangeCommission", c =>
            {
                c.BaseAddress = new Uri(configuration["Sec:Endpoint"]);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("BotExchange", c =>
            {
                c.BaseAddress = new Uri(configuration["BotExchange:Endpoint"]);
                c.DefaultRequestHeaders.Add("X-IBM-Client-Id", configuration["BotExchange:ApiKey"]);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddHttpClient("CoinMarketCap", c =>
                {
                    c.BaseAddress = new Uri(configuration["CoinMarketCap:Endpoint"]);
                    c.DefaultRequestHeaders.Add("X-CMC_PRO_API_KEY", configuration["CoinMarketCap:ApiKey"]);
                    c.DefaultRequestHeaders.UserAgent.Add(ProductInfoHeaderValue.Parse("PostmanRuntime/7.28.4"));
                    c.DefaultRequestHeaders
                        .Accept
                        .Add(new MediaTypeWithQualityHeaderValue("application/json"));
                });
            return services;
        }
    }
}
