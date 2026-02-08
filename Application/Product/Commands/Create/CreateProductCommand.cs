using Application.Common.Results;
using MediatR;

namespace Application.Product.Commands.Create
{
    public sealed record CreateProductCommand(
       string Name,
       string Description,
       decimal Price
   ) : IRequest<Result<Guid>>;
}
