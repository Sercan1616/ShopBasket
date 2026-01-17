using ShopBasket.Domain.Exceptions;

namespace ShopBasket.Domain.ValueObjects;
public record BuyerId
{
    public Guid Value { get; }

    private BuyerId(Guid value)
    {
        Value = value;
    }
    public static BuyerId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value == Guid.Empty)
        {
            throw new DomainException("BuyerId cannot be empty.");
        }
        return new BuyerId(value);
    }
}
}
