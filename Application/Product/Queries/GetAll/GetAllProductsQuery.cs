
using Application.Common.Results;
using Application.Product.DTOs;
using MediatR;

namespace Application.Product.Queries.GetAll
{
    public sealed record GetAllProductsQuery()
         : IRequest<Result<List<ProductDto>>>;
}
