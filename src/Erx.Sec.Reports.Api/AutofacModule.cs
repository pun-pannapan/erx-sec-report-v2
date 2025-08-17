using Autofac;
using Erx.Sec.Reports.Api.HostedServices;
using Erx.Sec.Reports.Infrastructure.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Reflection;
using System.Threading.Channels;
using Module = Autofac.Module;

namespace Erx.Sec.Reports.Api
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
                .AsImplementedInterfaces();

            builder.Register(e => Channel.CreateUnbounded<ReportingChannelModel>()).SingleInstance();

            builder.Register(e =>
            {
                var queueOption = e.Resolve<IOptions<RabbitMqOption>>().Value;
                return new ConnectionFactory
                {
                    UserName = queueOption.UserName,
                    Password = queueOption.Password,
                    HostName = queueOption.HostName,
                    DispatchConsumersAsync = true
                }.CreateConnection();
            }).AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var queueOption = e.Resolve<IOptions<RabbitMqOption>>().Value;
                var connection = e.Resolve<IConnection>();
                var model = connection.CreateModel();
                model.QueueDeclare(queueOption.QueueName, true, false, false);
                model.BasicQos(0, queueOption.PrefetchCount, false);
                return model;
            }).AsImplementedInterfaces().SingleInstance();

            builder.RegisterModule<Infrastructure.AutofacModule>();

            builder.RegisterModule<Application.AutofacModule>();
        }
    }
}
