

using Application.Common.Results;
using Application.Product.DTOs;
using MediatR;

namespace Application.Product.Queries.GetById
{
    public sealed record GetByIdProductQuery(Guid Id)
        : IRequest<Result<ProductDto>>;

}
