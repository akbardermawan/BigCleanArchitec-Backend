

namespace Domain.Product.ValueObjects
{
    public sealed class ProductId
    {
        public Guid Value { get; }

        private ProductId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("ProductId cannot be empty");

            Value = value;
        }

        public static ProductId New() => new(Guid.NewGuid());
        public static ProductId From(Guid value) => new(value);
    }
}
