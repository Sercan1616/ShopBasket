namespace ShopBasket.Domain.Models;
public class ShoppingCartItem : Entity<ShoppingCartItemId>
{
    internal ShoppingCartItem(ShoppingCartId shoppingCartId, ProductId productId, int quantity, decimal price)
    {
        Id = ShoppingCartItemId.Of(Guid.NewGuid());
        ShoppingCartId = shoppingCartId;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
    }

    public ShoppingCartId ShoppingCartId { get; private set; } = default!;

    public ProductId ProductId { get; private set; } = default!;

    public int Quantity { get; private set; } = default!;

    public decimal Price { get; private set; } = default!;
}
