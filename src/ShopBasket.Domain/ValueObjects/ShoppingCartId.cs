namespace ShopBasket.Domain.ValueObjects;
public record ShoppingCartId
{
    public Guid Value { get; }

    private ShoppingCartId(Guid value)
    {
        Value = value;
    }
    public static ShoppingCartId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value == Guid.Empty)
        {
            throw new DomainException("ShoppingCartId cannot be empty.");
        }
        return new ShoppingCartId(value);
    }
}
