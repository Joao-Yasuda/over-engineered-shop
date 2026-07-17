using Microsoft.EntityFrameworkCore;
using OverEngineeredShop.Order.Domain.Repositories.Configurations;
using OverEngineeredShop.Shared.Enums;
using OverEngineeredShop.Shared.Models;
using OverEngineeredShop.Shared.Repositories.Configurations;

namespace OverEngineeredShop.Order.Domain.Repositories.Contexts
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options) : base(options) { }
        public DbSet<OrderEntity> Order { get; set; } = null!;
        public DbSet<ProductEntity> Product { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderEntityTypeConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductEntityTypeConfiguration).Assembly);

            modelBuilder.Entity<StatusEntity>().HasData(
                new StatusEntity
                (
                    OrderStatus.Pendente,
                    Enum.GetName(OrderStatus.Pendente)!
                ),
                new StatusEntity
                (
                    OrderStatus.Confirmada,
                    Enum.GetName(OrderStatus.Confirmada)!
                )
            );
            
            base.OnModelCreating(modelBuilder);
        }
    }
}
