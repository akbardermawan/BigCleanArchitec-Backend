using Domain.Product.ValueObjects;

namespace Domain.Product.Aggregates
{
    public class Product
    {
        public ProductId Id { get; private set; } = null!;
        public string Name { get; private set; } = null!;
        public string Description { get; private set; } = null !;
        public PriceValue Price { get; private set; } = null!;

        private Product() { } // EF

        public static Product Create(
            string name,
            string description,
            PriceValue price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required");

            return new Product
            {
                Id = ProductId.New(),
                Name = name,
                Description = description ?? string.Empty,
                Price = price ?? throw new ArgumentNullException(nameof(price))
            };
        }

        public static Product Rehydrate(
            ProductId id,
            string name,
            string description,
            PriceValue price)
        {
            return new Product
            {
                Id = id,
                Name = name,
                Description = description,
                Price = price
            };
        }

        public void ChangePrice(PriceValue newPrice)
        {
            Price = newPrice ?? throw new ArgumentNullException(nameof(newPrice));
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Name is required");

            Name = newName;
        }
    }
}
