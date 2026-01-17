namespace ShopBasket.Domain.Models;
public class Category : Entity<CategoryId>
{
    public string CategoryName { get; private set; } = default!;
    public bool IsActive { get; private set; }
    public CategoryGroupId CategoryGroupId { get; private set; } = default!;
    private Category() { }


}
