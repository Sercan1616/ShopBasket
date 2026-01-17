namespace ShopBasket.Domain.Abstractions;
public interface IDomainEvent : INotification
{
    // Yeni bir eventıd oluştur.  
    Guid EventId => Guid.NewGuid();

    // Gerçekleşme zamanı
    public DateTime OccurredOn => DateTime.UtcNow;

    // Event tipini al
    public string EventType => GetType().AssemblyQualifiedName;
}
