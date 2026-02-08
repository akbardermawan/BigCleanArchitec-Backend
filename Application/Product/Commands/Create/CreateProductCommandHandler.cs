using Application.Common.Results;
using Domain.Product.Repositories;
using Domain.Product.ValueObjects;
using MediatR;
using ProductAggregate = Domain.Product.Aggregates.Product;

namespace Application.Product.Commands.Create
{
    internal class CreateProductCommandHandler :
        IRequestHandler<CreateProductCommand, Result<Guid>>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = ProductAggregate.Create(
                request.Name,
                request.Description,
                PriceValue.Create(request.Price)
            );

            await _productRepository.AddAsync(product, cancellationToken);

            return Result<Guid>.Success(product.Id.Value);

        }
    }
}
