using ShopBasket.Domain.Exceptions;

namespace ShopBasket.Domain.ValueObjects;
public record ShoppingCartItemId
{
    public Guid Value { get; }

    private ShoppingCartItemId(Guid value)
    {
        Value = value;
    }

    public static ShoppingCartItemId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value == Guid.Empty)
        {
            throw new DomainException("ShoppingCartItemId cannot be empty.");
        }

        return new ShoppingCartItemId(value);
    }
}
