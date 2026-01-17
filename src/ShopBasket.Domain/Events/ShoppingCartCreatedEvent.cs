namespace ShopBasket.Domain.Events;
public record ShoppingCartCreatedEvent(ShoppingCart shoppingCart) : IDomainEvent;
