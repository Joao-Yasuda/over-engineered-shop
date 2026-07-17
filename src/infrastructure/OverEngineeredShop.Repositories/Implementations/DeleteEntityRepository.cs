using Microsoft.EntityFrameworkCore;
using OverEngineeredShop.Repositories.Contracts;

namespace OverEngineeredShop.Repositories.Implementations
{
    public class DeleteEntityRepository<TEntity> : IDeleteEntityRepository<TEntity>
        where TEntity : class
    {
        private readonly DbSet<TEntity> _dbSet;
        private readonly DbContext _databaseContext;

        public DeleteEntityRepository(DbContext databaseContext)
        {
            _dbSet = databaseContext.Set<TEntity>();
            _databaseContext = databaseContext;
        }

        public async Task ExecuteAsync(TEntity entity, CancellationToken cancellationToken)
        {
            _dbSet.Remove(entity);
            await _databaseContext.SaveChangesAsync(cancellationToken);
        }
    }
}
