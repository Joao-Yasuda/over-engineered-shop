using Autofac;
using Autofac.Core;
using Microsoft.Extensions.Options;
using OverEngineeredShop.Notificator.Tasks;
using OverEngineeredShop.SqsHandler.Abstractions;
using OverEngineeredShop.SqsHandler.Implementations;
using OverEngineeredShop.SqsHandler.Models;

namespace OverEngineeredShop.Notificator.Modules;

public class DomainModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AwsSesEmailSenderProcessor>()
            .Named<IMessageProcessor>(nameof(AwsSesEmailSenderProcessor));

        builder.RegisterType<AwsSqsQueueMonitor>()
            .As<IHostedService>()
            .WithParameter(
                new ResolvedParameter(
                    (i, _) => i.ParameterType == typeof(AwsSqsQueueMonitorParams),
                    (_, c) => c.Resolve<IOptionsSnapshot<AwsSqsQueueMonitorParams>>()
                        .Get("AwsSqsQueueMonitorParams01")
                )
            );
    }
}
