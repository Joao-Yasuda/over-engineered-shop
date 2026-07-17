using OverEngineeredShop.Shared.InOut.Requests;
using Refit;

namespace OverEngineeredShop.Shared.HttpHandlers.Contracts
{
    public interface IIdentityServerApi
    {
        [Post("/api/auth")]
        Task<string> AuthAsync(AuthRequest userRequest);
    }
}
