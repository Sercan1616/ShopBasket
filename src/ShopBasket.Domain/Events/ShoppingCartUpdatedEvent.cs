namespace ShopBasket.Domain.Events;
public record ShoppingCartUpdatedEvent(ShoppingCart shoppingCart) : IDomainEvent;
