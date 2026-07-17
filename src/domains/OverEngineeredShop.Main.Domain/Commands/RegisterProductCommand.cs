using MediatR;
using OverEngineeredShop.Shared.InOut.Responses;

namespace OverEngineeredShop.Main.Domain.Commands
{
    public sealed class RegisterProductCommand: IRequest<ProductResponse>
    {
        public string? Name { get; set; }
        public decimal Price { get; set; }
    }
}
