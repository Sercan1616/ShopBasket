namespace ShopBasket.Domain.Models;
public class Product : Entity<ProductId>
{
    public string ProductName { get; private set; } = default!;
    public bool IsActive { get; private set; }
    public decimal Price { get; private set; } = default!;
    public CategoryId CategoryId { get; private set; } = default!;
}
