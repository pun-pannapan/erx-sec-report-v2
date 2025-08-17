using System;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Infrastructure.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class RabbitMqService : IRabbitMqService
    {
        private readonly IModel _model;
        private readonly IOptions<RabbitMqOption> _options;

        public RabbitMqService(IModel model, IOptions<RabbitMqOption> options)
        {
            _model = model;
            _options = options;
        }

        public void RerunQueue(object message)
        {
            if (string.IsNullOrWhiteSpace(_options.Value.RerunQueue))
            {
                throw new ArgumentException("Rerun queue is not specified");
            }
            var json = System.Text.Json.JsonSerializer.Serialize(message, new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            var body = Encoding.UTF8.GetBytes(json);
            _model.BasicPublish(exchange: _options.Value.RerunQueue,
                routingKey: "",
                basicProperties: null,
                body: body);
        }
    }
}
