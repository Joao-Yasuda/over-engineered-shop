using OverEngineeredShop.Shared.Enums;

namespace OverEngineeredShop.Shared.InOut.Responses;

public record OrderResponse
(
    int Id, 
    ProductResponse Product, 
    int Quantity, 
    string BoughtBy,
    OrderStatus StatusId,
    string Status
);

