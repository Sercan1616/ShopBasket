

namespace ShopBasket.Domain.Models;
public class Buyer : Entity<BuyerId>
{
    public string BuyerName { get; private set; } = default!;

    public static Buyer Create(BuyerId id, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var buyer = new Buyer
        {
            Id = id,
            BuyerName = name,
        };

        return buyer;
    }

}
