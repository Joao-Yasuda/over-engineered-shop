using OverEngineeredShop.Shared.Enums;

namespace OverEngineeredShop.Shared.Models;

public class StatusEntity
{
    public StatusEntity(OrderStatus id, string description)
    {
        Id = id;
        Description = description;
    }

    public OrderStatus Id{ get; set; }
    public string Description { get; set; }
}
