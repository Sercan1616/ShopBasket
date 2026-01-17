namespace ShopBasket.Domain.Abstractions;
public abstract class Aggregate<TId> : Entity<TId>, IAggregate<TId>
{
    // Aggregate içinde oluşan domain event’leri tutar. Örnek : OrderCreated
    // Dışarıdan doğrudan erişilemez
    private readonly List<IDomainEvent> _domainEvents = new();

    // Dış katmanlar event ekleyemez / silemez
    // Sadece okuyabilir
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();


    // Aggregate içinde bir iş kuralı gerçekleştiğinde
    // İlgili domain event’i ekler
    // Event hemen publish edilmez. Sadece kayda alınır
    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    // Tüm event’leri alır, Listeyi temizler, Event’leri geri döner.
    // Event’ler publish edilir, Sonra temizlenir
    public IDomainEvent[] ClearDomainEvents()
    {
        IDomainEvent[] events = _domainEvents.ToArray();
        _domainEvents.Clear();
        return events;
    }
}
