

using Application.Common.Results;
using Application.Product.DTOs;
using Domain.Product.Repositories;
using MediatR;

namespace Application.Product.Queries.GetAll
{
    internal class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<List<ProductDto>>>
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Result<List<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);

            var result = products.Select(p => new ProductDto(
                p.Id.Value,
                p.Name,
                p.Description,
                p.Price.Amount
            )).ToList();

            return Result<List<ProductDto>>.Success(result);
        }
    }
}
