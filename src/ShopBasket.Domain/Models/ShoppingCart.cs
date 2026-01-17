namespace ShopBasket.Domain.Models;
public class ShoppingCart : Aggregate<ShoppingCartId>
{
    private readonly List<ShoppingCartItem> _shoopingcartItems = new();

    public IReadOnlyList<ShoppingCartItem> ShoppingCartItems => _shoopingcartItems.AsReadOnly();

    public BuyerId BuyerId { get; private set; } = default!;

    public Payment Payment { get; private set; } = default!;
    public decimal TotalPrice
    {
        get => _shoopingcartItems.Sum(item => item.Price * item.Quantity);
        private set { }
    }

    public static ShoppingCart Create(ShoppingCartId shoppingCartId, BuyerId buyerId, Payment payment)
    {
        var shoppingCart = new ShoppingCart
        {
            Id = shoppingCartId,
            BuyerId = buyerId,
            Payment = payment,
        };

        shoppingCart.AddDomainEvent(new ShoppingCartCreatedEvent(shoppingCart));

        return shoppingCart;
    }

    public void Update(BuyerId buyerId, Payment payment)
    {
        BuyerId = buyerId;
        Payment = payment;

        AddDomainEvent(new ShoppingCartUpdatedEvent(this));
    }

    public void Add(ProductId productId, int quantity, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        var shoppingCartItem = new ShoppingCartItem(Id, productId, quantity, price);
        _shoopingcartItems.Add(shoppingCartItem);
    }

    public void Remove(ProductId productId)
    {
        var shoppingCartItem = _shoopingcartItems.FirstOrDefault(x => x.ProductId == productId);
        if (shoppingCartItem is not null)
        {
            _shoopingcartItems.Remove(shoppingCartItem);
        }
    }
}
