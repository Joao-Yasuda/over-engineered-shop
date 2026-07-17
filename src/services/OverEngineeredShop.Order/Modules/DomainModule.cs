using Autofac;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using OverEngineeredShop.Order.Domain.Commands;

namespace OverEngineeredShop.Order.Modules
{
    public class DomainModule: Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var configuration = MediatRConfigurationBuilder
                       .Create(typeof(CreateOrderCommand).Assembly)
                       .WithAllOpenGenericHandlerTypesRegistered()
                       .Build();

            builder.RegisterMediatR(configuration);
        }
    }
}
