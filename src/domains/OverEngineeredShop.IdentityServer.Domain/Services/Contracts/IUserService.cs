using OverEngineeredShop.Shared.InOut.Requests;

namespace OverEngineeredShop.IdentityServer.Domain.Services.Contracts
{
    public interface IUserService
    {
        Task<bool> CheckPasswordAsync(AuthRequest userRequest);
    }
}
