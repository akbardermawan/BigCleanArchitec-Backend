

namespace Application.Product.DTOs
{
    public sealed record ProductDto
    (
        Guid Id,
        string Name,
        string Description,
        decimal Price
    );
}
