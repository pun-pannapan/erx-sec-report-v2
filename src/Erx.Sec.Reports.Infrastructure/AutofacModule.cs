using Autofac;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Infrastructure.Apex;
using Erx.Sec.Reports.Infrastructure.BotExchangeRate;
using Erx.Sec.Reports.Infrastructure.HistoricalRates;
using Erx.Sec.Reports.Infrastructure.Options;
using Erx.Sec.Reports.Infrastructure.Persistence;
using Erx.Sec.Reports.Infrastructure.SecConfiguration;
using Erx.Sec.Reports.Infrastructure.SecMapper;
using Erx.Sec.Reports.Infrastructure.TokenExchangeRate;
using Erx.Sec.Reports.Infrastructure.Wallet;
using ERX.Tezos;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using SendGrid;
using StackExchange.Redis;
using System;
using System.Net.Http;
using System.Reflection;
using System.Security.Authentication;
using Module = Autofac.Module;

namespace Erx.Sec.Reports.Infrastructure
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
                .Except<TezosRpcClient>()
                .AsImplementedInterfaces();

            builder.RegisterDecorator<ApexCacheService, IApexService>();

            builder.RegisterDecorator<SecCacheMapper, ISecMapper>();

            builder.RegisterDecorator<WalletCacheService, IWalletService>();

            builder.RegisterDecorator<SecCacheConfiguration, ISecConfiguration>();

            builder.RegisterDecorator<MySqlCacheService, IMySqlRepository>();

            builder.RegisterDecorator<BotExchangeRateDatabaseService, IBotExchangeRateService>();
            builder.RegisterDecorator<BotExchangeRateCacheService, IBotExchangeRateService>();

            builder.RegisterDecorator<CoinMarketCapDatabaseService, ITokenExchangeRateService>();
            builder.RegisterDecorator<CoinMarketCapCacheService, ITokenExchangeRateService>();

            builder.RegisterDecorator<HistoricalRatesCacheService, IHistoricalRatesService>();

            builder.RegisterGeneric(typeof(SecRepository<>))
                .AsImplementedInterfaces();

            builder.RegisterGeneric(typeof(ExchangeRepository<>))
                .AsImplementedInterfaces();

            builder.Register(e =>
            {
                var config = e.Resolve<IOptions<TezosPublisherOptions>>();
                var httpClient = e.Resolve<IHttpClientFactory>();
                var endpointUri = new Uri(config.Value.TezosNodeUri, UriKind.Absolute);
                return new TezosRpcClient(httpClient.CreateClient(), endpointUri);
            }).AsSelf().AsImplementedInterfaces();

            builder.Register(e =>
            {
                var config = e.Resolve<IConfiguration>();
                var apiKey = config["SendGrid:ApiKey"];
                return new SendGridClient(apiKey);
            }).AsImplementedInterfaces();

            builder.Register(e =>
            {
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("Redis");
                var connection = ConnectionMultiplexer.Connect(connectionString, options =>
                {
                    options.ConnectRetry = 10;
                    options.ConnectTimeout = 20000;
                    options.AsyncTimeout = 20000;
                    options.SslProtocols = SslProtocols.Tls12;
                    options.SyncTimeout = 20000;
                });
                return connection;
            }).AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var multiplexer = e.Resolve<IConnectionMultiplexer>();
                return multiplexer.GetDatabase();
            }).AsImplementedInterfaces().InstancePerLifetimeScope();

            builder.Register(e =>
            {
                var options = new CosmosClientOptions
                {
                    SerializerOptions = new CosmosSerializationOptions
                    {
                        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                    },
                    ConnectionMode = ConnectionMode.Direct
                };
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("CosmosDb");
                return new CosmosClient(connectionString, options);
            }).AsSelf().AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("MySql");
                return new MySqlConnection(connectionString);
            }).AsSelf()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        }
    }
}
