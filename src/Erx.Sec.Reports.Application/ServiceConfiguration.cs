using Erx.Sec.Reports.Application.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NumericWordsConversion;

namespace Erx.Sec.Reports.Application
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddOptions<SecOptions>().BindConfiguration("Sec");
            services.AddOptions<OutstandingReportOptions>().BindConfiguration("OutstandingReport");
            services.AddOptions<ReportOptions>()
                .Configure<IConfiguration>((options, config) =>
                {
                    options.ConnectionString = config.GetConnectionString("QueueStorage");
                    options.QueueName = config["Reports:QueueName"];
                    options.ContainerName = config["Reports:ContainerName"];
                    options.IsEnabled = bool.TryParse(config["Reports:Enabled"], out var b) && b;
                });

            //For Currency Words Conversion
            NumericWordsConfiguration.ConfigureConversionDefaults(options =>
                options.SetDefaultCurrencyWordsOptions(new CurrencyWordsConversionOptions
                {
                    Culture = Culture.International,
                    OutputFormat = OutputFormat.English,
                    CurrencyUnitSeparator = string.Empty,
                    CurrencyUnit = "baht",
                    SubCurrencyUnit = "satang",
                    EndOfWordsMarker = "only"
                }));
            return services;
        }
    }
}
