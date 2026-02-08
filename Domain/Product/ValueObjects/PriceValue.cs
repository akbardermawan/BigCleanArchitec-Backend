

namespace Domain.Product.ValueObjects
{
    public sealed class PriceValue
    {
        public decimal Amount { get; }

        private PriceValue(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Price cannot be negative");

            Amount = amount;
        }

        public static PriceValue Create(decimal amount)
        {
            return new PriceValue(amount);
        }

        public override string ToString() => Amount.ToString("N2");
    }
}
