

using Domain.Product.Repositories;
using Infrastructure.Persistance.Context;
using Infrastructure.Persistance.Mappings;
using Microsoft.EntityFrameworkCore;
using ProductAggregate = Domain.Product.Aggregates.Product;


namespace Infrastructure.Persistance.Repositories
{
    internal class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _appDbContext;
        public ProductRepository(AppDbContext appDbContext) 
        {
            _appDbContext = appDbContext;
        }
        public async Task AddAsync(ProductAggregate product, CancellationToken cancellationToken)
        {
            var entity = ProductMapper.ToEntity(product);

            await _appDbContext.Products.AddAsync(entity, cancellationToken);
            await _appDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ProductAggregate>> GetAllAsync(CancellationToken cancellationToken)
        {
            var entities = await _appDbContext.Products
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return entities
                .Select(ProductMapper.ToAggregate)
                .ToList();
        }

        public async Task<ProductAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var entity = await _appDbContext.Products
                 .AsNoTracking()
                 .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entity == null)
                return null;

            return ProductMapper.ToAggregate(entity);
        }

        public void Remove(ProductAggregate product)
        {
            var entity = ProductMapper.ToEntity(product);

            // Attach diperlukan jika entity tidak sedang dilacak
            _appDbContext.Products.Attach(entity);
            _appDbContext.Products.Remove(entity);

            _appDbContext.SaveChanges();
        }

        public void Update(ProductAggregate product)
        {
            var entity = ProductMapper.ToEntity(product);

            var exists = _appDbContext.Products.Any(x => x.Id == entity.Id);
            if (!exists)
                throw new InvalidOperationException("Product not found");

            _appDbContext.Products.Update(entity);
            _appDbContext.SaveChanges();
        }
    }
}
