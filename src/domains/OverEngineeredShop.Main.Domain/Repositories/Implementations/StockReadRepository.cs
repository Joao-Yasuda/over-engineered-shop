using Microsoft.EntityFrameworkCore;
using OverEngineeredShop.Main.Domain.Repositories.Contexts;
using OverEngineeredShop.Main.Domain.Repositories.Contracts;
using OverEngineeredShop.Repositories.Implementations;
using OverEngineeredShop.Shared.Models;

namespace OverEngineeredShop.Main.Domain.Repositories.Implementations;

public sealed class StockReadRepository: ReadEntityRepository<StockEntity>, IStockReadRepository
{
    private readonly ProductContext _context;
    public StockReadRepository(ProductContext context):
        base(context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<StockEntity?> GetByProductIdAsync(int productId, CancellationToken cancellationToken)
    {
        return await _context.Stock
            .AsNoTracking()
            .Include(stock => stock.Product)
            .FirstOrDefaultAsync(stock => stock.ProductId == productId, cancellationToken);
    }
}
