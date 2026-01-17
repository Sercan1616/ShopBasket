

namespace ShopBasket.Domain.ValueObjects;
public record Payment
{
    public string? CardName { get; } = default!;
    public PaymentMethods PaymentMethod { get; } = default!;
    public bool Installment { get; } = default!;
    public Byte NumberOfInstallment { get; } = default!;

    protected Payment() { }
    private Payment(string? cardName, PaymentMethods paymentMethod, bool installment, byte numberOfInstallment)
    {
        CardName = cardName;
        PaymentMethod = paymentMethod;
        Installment = installment;
        NumberOfInstallment = numberOfInstallment;
    }

    public static Payment Of(string? cardName, PaymentMethods paymentMethod, bool installment, byte numberOfInstallment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cardName);

        return new Payment(cardName, paymentMethod, installment, numberOfInstallment);
    }
}
