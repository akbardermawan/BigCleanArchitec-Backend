
using ProductAggregate = Domain.Product.Aggregates.Product;

namespace Domain.Product.Repositories
{
    public interface IProductRepository
    {
        Task AddAsync(ProductAggregate product, CancellationToken cancellationToken);
        Task<ProductAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductAggregate>> GetAllAsync(CancellationToken cancellationToken);
        void Update(ProductAggregate product);
        void Remove(ProductAggregate product);


    }
}
