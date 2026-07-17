using Autofac;
using Autofac.Core;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using Microsoft.Extensions.Options;
using OverEngineeredShop.Main.Domain.Commands;
using OverEngineeredShop.Main.Domain.Tasks;
using OverEngineeredShop.SqsHandler.Abstractions;
using OverEngineeredShop.SqsHandler.Implementations;
using OverEngineeredShop.SqsHandler.Models;

namespace OverEngineeredShop.Main.Modules
{
    public class DomainModule: Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ProductStockProcessor>()
                .Named<IMessageProcessor>(nameof(ProductStockProcessor));
        
            builder.RegisterType<AwsSqsQueueMonitor>()
                .As<IHostedService>()
                .WithParameter(
                    new ResolvedParameter(
                        (i, _) => i.ParameterType == typeof(AwsSqsQueueMonitorParams),
                        (_, c) => c.Resolve<IOptionsSnapshot<AwsSqsQueueMonitorParams>>()
                            .Get("AwsSqsQueueMonitorParams01")
                    )
                );
            
            var configuration = MediatRConfigurationBuilder
                  .Create(typeof(RegisterProductCommand).Assembly)
                  .WithAllOpenGenericHandlerTypesRegistered()
                  .Build();

            builder.RegisterMediatR(configuration);
        }
    }
}
