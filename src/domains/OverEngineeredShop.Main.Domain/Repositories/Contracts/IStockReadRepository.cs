using OverEngineeredShop.Repositories.Contracts;
using OverEngineeredShop.Shared.Models;

namespace OverEngineeredShop.Main.Domain.Repositories.Contracts;

public interface IStockReadRepository: IReadEntityRepository<StockEntity>
{
    Task<StockEntity?> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
}
