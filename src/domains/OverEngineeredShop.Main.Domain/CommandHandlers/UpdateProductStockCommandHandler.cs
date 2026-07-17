using MediatR;
using OverEngineeredShop.Main.Domain.Commands;
using OverEngineeredShop.Main.Domain.Mappings;
using OverEngineeredShop.Main.Domain.Repositories.Contracts;
using OverEngineeredShop.Repositories.Contracts;
using OverEngineeredShop.Shared.InOut.Responses;
using OverEngineeredShop.Shared.Models;

namespace OverEngineeredShop.Main.Domain.CommandHandlers
{
    public sealed class UpdateProductStockCommandHandler : IRequestHandler<UpdateProductStockCommand, StockResponse>
    {
        private readonly IUpdateEntityRepository<StockEntity> _updateEntityRepository;
        private readonly IStockReadRepository _readRepository;

        public UpdateProductStockCommandHandler
        (
            IUpdateEntityRepository<StockEntity> updateEntityRepository,
            IStockReadRepository readRepository
        )
        {
            _updateEntityRepository = updateEntityRepository ?? throw new ArgumentNullException(nameof(updateEntityRepository));
            _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        }

        public async Task<StockResponse> Handle(UpdateProductStockCommand request, CancellationToken cancellationToken)
        {
            var oldStock = await _readRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
            if (oldStock is null)
                throw new KeyNotFoundException("The specified product doesn't have stock.");

            var stockToUpdate = request
                .WithId(oldStock.Id)
                .MapToEntity();

            await _updateEntityRepository.ExecuteAsync(stockToUpdate, cancellationToken);
            
            var updatedStock = await _readRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
            if (updatedStock == null)
                throw new ArgumentNullException();
            
            return updatedStock.MapToResponse();
        }
    }
}
