using MediatR;
using OverEngineeredShop.Shared.InOut.Responses;

namespace OverEngineeredShop.Main.Domain.Commands
{
    public sealed class UpdateProductCommand: IRequest<ProductResponse>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
    }
}
