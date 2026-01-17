namespace ShopBasket.Domain.Models;
public class CategoryGroup : Entity<CategoryGroupId>
{
    public string CategoryGroupName { get; private set; } = default!;

    public bool IsActive { get; private set; } = default!;

    private CategoryGroup() { }
}
