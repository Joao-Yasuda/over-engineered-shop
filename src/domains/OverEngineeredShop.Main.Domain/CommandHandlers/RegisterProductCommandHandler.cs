using MediatR;
using OverEngineeredShop.Main.Domain.Commands;
using OverEngineeredShop.Main.Domain.Mappings;
using OverEngineeredShop.Repositories.Contracts;
using OverEngineeredShop.Shared.InOut.Responses;
using OverEngineeredShop.Shared.Models;

namespace OverEngineeredShop.Main.Domain.CommandHandlers
{
    public sealed class RegisterProductCommandHandler : IRequestHandler<RegisterProductCommand, ProductResponse>
    {
        private readonly ICreateEntityRepository<ProductEntity> _createEntityRepository;

        public RegisterProductCommandHandler
        (
            ICreateEntityRepository<ProductEntity> createEntityRepository
        )
        {
            _createEntityRepository = createEntityRepository ?? throw new ArgumentNullException(nameof(createEntityRepository));
        }

        public async Task<ProductResponse> Handle(RegisterProductCommand request, CancellationToken cancellationToken)
        {
            var productEntity = await _createEntityRepository.ExecuteAsync(request.MapToEntity(), cancellationToken);
            return productEntity.MapToResponse();
        }
    }
}
