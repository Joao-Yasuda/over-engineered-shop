using MediatR;
using OverEngineeredShop.Shared.InOut.Responses;

namespace OverEngineeredShop.Main.Domain.Commands
{
    public sealed class RegisterProductStockCommand : IRequest<StockResponse>
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
