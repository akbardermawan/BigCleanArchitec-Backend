

using Application.Common.Results;
using Application.Product.DTOs;
using Domain.Product.Repositories;
using MediatR;

namespace Application.Product.Queries.GetById
{
    internal class GetByIdProductQueryHandler : IRequestHandler<GetByIdProductQuery, Result<ProductDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetByIdProductQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Result<ProductDto>> Handle(GetByIdProductQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (product is null)
                return Result<ProductDto>.Failure("Product not found");

            return Result<ProductDto>.Success(new ProductDto(
                product.Id.Value,
                product.Name,
                product.Description,
                product.Price.Amount
            ));
        }
    }
}
