namespace ShopBasket.Domain.ValueObjects;
public record CategoryGroupId
{
    public Guid Value { get; }

    private CategoryGroupId(Guid value)
    {
        Value = value;
    }

    public static CategoryGroupId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value == Guid.Empty)
        {
            throw new DomainException("CategoryGroupId cannot be empty.");
        }

        return new CategoryGroupId(value);
    }
}
