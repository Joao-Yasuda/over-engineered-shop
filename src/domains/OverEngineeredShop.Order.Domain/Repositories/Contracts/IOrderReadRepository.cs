using OverEngineeredShop.Repositories.Contracts;
using OverEngineeredShop.Shared.Models;

namespace OverEngineeredShop.Order.Domain.Repositories.Contracts;

public interface IOrderReadRepository: IReadEntityRepository<OrderEntity>
{
    Task<OrderEntity?> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
}
