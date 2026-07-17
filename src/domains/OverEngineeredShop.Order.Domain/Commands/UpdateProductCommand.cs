using MediatR;
using OverEngineeredShop.Shared.InOut.Responses;

namespace OverEngineeredShop.Order.Domain.Commands
{
    public sealed class UpdateOrderCommand: IRequest<OrderResponse>
    {
        public int Id { get; init; }
        public int ProductId { get; init; }
        public int Quantity { get; init; } 
        public string BoughtBy { get; set; }

        public UpdateOrderCommand WithBoughBy(string boughtBy)
        {
            BoughtBy = boughtBy;
            return this;
        }
    }
}
