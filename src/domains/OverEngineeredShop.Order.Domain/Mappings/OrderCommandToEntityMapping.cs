using OverEngineeredShop.Order.Domain.Commands;
using OverEngineeredShop.Shared.Enums;
using OverEngineeredShop.Shared.Models;

namespace OverEngineeredShop.Order.Domain.Mappings
{
    public static class ProductCommandToEntityMapping
    {
        public static OrderEntity MapToEntity(this CreateOrderCommand order)
        {
            return new OrderEntity
            (
                productId: order.ProductId,
                quantity: order.Quantity,
                boughtBy:order.BoughtBy,
                statusId: OrderStatus.Pendente
            );
        }
        
        public static OrderEntity MapToEntity(this UpdateOrderCommand order)
        {
            return new OrderEntity
            (
                productId: order.ProductId,
                quantity: order.Quantity,
                boughtBy:order.BoughtBy,
                statusId: OrderStatus.Pendente
            );
        }
    }
}
