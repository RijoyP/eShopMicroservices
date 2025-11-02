using Order.Domain.Exceptions;
namespace Order.Domain.ValueObject
{
    public record ProductId
    {
        public Guid Value { get; set; }

        private ProductId(Guid value) => Value = value;
        public static ProductId Of(Guid value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (value == Guid.Empty)
            {
                throw new DomainException("Product Id cannot be null");
            }
            return new ProductId(value);
        }
    }
}
