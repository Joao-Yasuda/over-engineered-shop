using Autofac;
using OverEngineeredShop.IdentityServer.Domain.Services.Contracts;
using OverEngineeredShop.IdentityServer.Domain.Services.Implementations;

namespace OverEngineeredShop.IdentityServer.Modules
{
    public class DomainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<UserService>()
                .As<IUserService>()
                .InstancePerLifetimeScope();
        }
    }
}
