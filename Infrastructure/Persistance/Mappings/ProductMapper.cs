
using Domain.Product.ValueObjects;
using Infrastructure.Persistance.Entities.Product;
using ProductAggregate = Domain.Product.Aggregates.Product;

//digunakan untuk maping Domain → Entity
namespace Infrastructure.Persistance.Mappings
{
    internal static class ProductMapper
    {
        public static ProductEntity ToEntity(ProductAggregate product)
        {
            return new ProductEntity
            {
                Id = product.Id.Value,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price.Amount
            };
        }

        public static ProductAggregate ToAggregate(ProductEntity entity)
        {
            return ProductAggregate.Rehydrate(
             ProductId.From(entity.Id),
             entity.Name,
             entity.Description,
             PriceValue.Create(entity.Price)
         );
        }
    }
}
