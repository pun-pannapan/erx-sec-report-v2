using Autofac;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.HostedServices
{
    public class RabbitMqService : BackgroundService
    {
        private readonly ISecRepository<OrderData> _repository;
        private readonly ILogger _logger;
        private readonly ILifetimeScope _scope;
        private readonly RabbitMqOption _rabbitMqOption;
        private readonly SemaphoreSlim _semaphoreSlim = new(1);
        private IModel _model;
        private AsyncEventingBasicConsumer _consumer;

        public RabbitMqService(
            IOptions<RabbitMqOption> rabbitMqOption,
            ISecRepository<OrderData> repository,
            ILogger logger,
            ILifetimeScope scope)
        {
            _repository = repository;
            _logger = logger;
            _scope = scope;
            _rabbitMqOption = rabbitMqOption.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_rabbitMqOption.Enable) return;
            _model = _scope.Resolve<IModel>();
            _consumer = new AsyncEventingBasicConsumer(_model);
            _consumer.Received += ProduceAsync;
            _model.BasicConsume(queue: _rabbitMqOption.QueueName, autoAck: false, consumer: _consumer);
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task ProduceAsync(object sender, BasicDeliverEventArgs e)
        {
            var body = e.Body;
            var message = Encoding.UTF8.GetString(body.ToArray());
            try
            {
                await _semaphoreSlim.WaitAsync();
                var tradeData = JsonSerializer.Deserialize<TradeDataObject>(message);
                if (tradeData?.MessageType is not "OMS_Output_OrderState")
                {
                    return;
                }

                var orderState = JsonSerializer.Deserialize<OrderState>(tradeData.Object);
                if (orderState is null || orderState.TIF == TimeInForce.GTC)
                {
                    return;
                }

                var id = orderState.OrderId.ToString();
                var order = await _repository.GetEntityByIdAsync(id);
                if (order is null)
                {
                    await _repository.CreateEntityAsync(new OrderData
                    {
                        CreatedDateTime = DateTime.UtcNow,
                        Id = id,
                        TimeInForce = orderState.TIF
                    });

                    _logger.Information("OrderId: {OrderId} - TimeInForce: {TIF}", id, orderState.TIF.ToString());
                    return;
                }

                if (order.TimeInForce != orderState.TIF)
                {
                    _logger.Warning("TIF Not Matched - {OrderId}, DB TIF: {Database}, Queue: {Queue}", id, order.TimeInForce.ToString(), orderState.TIF.ToString());
                }
            }
            catch (Exception ex)
            {
                _logger.ForContext("Message", message).Error(ex, "Error saving TIF");
            }
            finally
            {
                _semaphoreSlim.Release();
                _model.BasicAck(e.DeliveryTag, false);
            }
        }
    }
}
