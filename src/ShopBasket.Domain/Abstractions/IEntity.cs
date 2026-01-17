namespace ShopBasket.Domain.Abstractions;

// İki interface olmasının nedeni, kimlik (Identity) ile audit bilgilerini birbirinden ayırmak ve esnekliği artırmaktır.
// İkisi bir yerde olsaydı . Id’si olmayan nesneler zorlanır, Testlerde fake Id üretmek gerekir, Audit ihtiyacı olmayan entity’ler gereksiz alan taşır
public interface IEntity<T> : IEntity
{
    public T Id { get; set; }
}

public interface IEntity
{
    public DateTime? CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModified { get; set; }
    public string? LastModifiedBy { get; set; }
}
