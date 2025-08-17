using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateDtwReportCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands.CreateOrderBookReportByDbCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands.CreateTradeReportByDbCommand;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.HostedServices
{
    public class ReportingChannelService : BackgroundService
    {
        private readonly Channel<ReportingChannelModel> _channel;
        private readonly SemaphoreSlim _semaphoreSlim;
        private readonly IMediator _mediator;
        private readonly ILogger _logger;
        private readonly SecOptions _secOptions;

        public ReportingChannelService(Channel<ReportingChannelModel> channel, IMediator mediator, ILogger logger, IOptions<SecOptions> secOptions)
        {
            _channel = channel;
            _mediator = mediator;
            _logger = logger;
            _semaphoreSlim = new SemaphoreSlim(1);
            _secOptions = secOptions.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var reader = _channel.Reader;
            while (!stoppingToken.IsCancellationRequested && await reader.WaitToReadAsync(stoppingToken))
            {
                await _semaphoreSlim.WaitAsync(stoppingToken);
                var model = await reader.ReadAsync(stoppingToken);
                _logger.ForContext("Message", model, true);
                try
                {
                    _logger.Information("{Service} - {Report}", nameof(ReportingChannelService), model.ReportName);
                    var task = RetryToCreateReport(model, stoppingToken);
                    await task;
                }
                catch (Exception e)
                {
                    _logger.Error(e, "Report queue exception {ReportName}", model.ReportName);
                }
                finally
                {
                    _semaphoreSlim.Release();
                }
            }
        }

        private async Task RetryToCreateReport(ReportingChannelModel model, CancellationToken stoppingToken)
        {
            var tries = _secOptions.RetryCount;
            var interval = _secOptions.RetryInterval;
            while (true)
            {
                try
                {
                    if (model.ReportName == "orderBook")
                    {
                        await CreateOrderBookAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "tradeBook")
                    {
                        await CreateTradeBookAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "depositTransferWithdraw")
                    {
                        await CreateDepositTransferWithdrawAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "identification")
                    {
                        await GenerateIdentificationAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "updateIdentification")
                    {
                        await UpdateIdentificationAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "customerData")
                    {
                        await CreateCustomerDataAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "updateCustomerData")
                    {
                        await UpdateCustomerDataAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "customerWallets")
                    {
                        await CreateCustomerWalletAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "importCustomerWallets")
                    {
                        await ImportCustomerWalletsAsync(stoppingToken);
                    }
                    else if (model.ReportName == "businessWallets")
                    {
                        await CreateBusinessWalletsAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "customerOutstanding")
                    {
                        await CreateCustomerOutstandingAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "dailyTradeConfirmation")
                    {
                        await SendDailyTradeConfirmationEmailAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "GenerateOutstandingAssets")
                    {
                        await GenerateOutstandingAssetsAsync(model, stoppingToken);
                    }
                    else if (model.ReportName == "SendOutstandingEmails")
                    {
                        await SendOutstandingEmailsAsync(model, stoppingToken);
                    }
                    else
                    {
                        await DefaultTask();
                    }
                    break;
                }
                catch (Exception e)
                {
                    if (--tries == 0)
                        throw;

                    _logger.Error(e, "Report retry exception {ReportName}", model.ReportName);
                    Thread.Sleep(interval);
                }
            }
        }

        private Task DefaultTask()
        {
            _logger.Warning("Report name not found");
            return Task.CompletedTask;
        }
        private async Task CreateOrderBookAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateOrderBookReportByDbCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);

            await _mediator.Send(new GenerateOrderBookReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);

            await _mediator.Send(new UploadGeneratedOrderBookReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
        }
        private async Task CreateTradeBookAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateTradeReportByDbCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);

            await _mediator.Send(new GenerateTradeBookReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);

            await _mediator.Send(new UploadGeneratedTradeBookReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
        }
        private async Task CreateDepositTransferWithdrawAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateDtwReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);

            await _mediator.Send(new UploadGeneratedDepositTransferWithdrawReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
        }
        private async Task GenerateIdentificationAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new GenerateIdentificationReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);
        }
        private async Task UpdateIdentificationAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateIdentityCommand
            {
                InvestorId = model.InvestorId
            }, cancellationToken);
        }
        private async Task CreateCustomerDataAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new GenerateCustomerDataReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);
        }
        private async Task UpdateCustomerDataAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateCustomerDataReportCommand
            {
                InvestorId = model.InvestorId
            }, cancellationToken);
        }
        private async Task CreateCustomerWalletAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateCustomerWalletsReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
            await _mediator.Send(new CreateCustomerColdWalletReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
            await _mediator.Send(new GenerateCustomerWalletsReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);
        }
        private async Task ImportCustomerWalletsAsync(CancellationToken cancellationToken)
        {
            await _mediator.Send(new ImportWalletCommand(), cancellationToken);
        }
        private async Task CreateBusinessWalletsAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateBusinessWalletsReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
            await _mediator.Send(new GenerateBusinessWalletsReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);
        }
        private async Task CreateCustomerOutstandingAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateCustomerOutstandingReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
            await _mediator.Send(new GenerateCustomerOutstandingReportCommand
            {
                DateTime = model.DateTime,
                IsOverwrite = model.IsOverwrite
            }, cancellationToken);
        }
        private async Task SendDailyTradeConfirmationEmailAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new TradeConfirmationEmailCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
        }
        private async Task GenerateOutstandingAssetsAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new GenerateCustomerHoldingReportCommand
            {
                DateTime = model.DateTime
            }, cancellationToken);
        }
        private async Task SendOutstandingEmailsAsync(ReportingChannelModel model, CancellationToken cancellationToken)
        {
            await _mediator.Send(new SendOutstandingAssetsEmail
            {
                DateTime = model.DateTime
            }, cancellationToken);
        }
    }

    public class ReportingChannelModel
    {
        public string ReportName { get; set; }
        public string DateTime { get; set; }
        public bool IsOverwrite { get; set; }
        public string InvestorId { get; set; }
    }
}
