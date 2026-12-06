using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;

namespace Core.Modules.Ordering.Application.Commands.Checkout;

internal sealed record PaymentAuthorization(bool Approved, string? Reason)
{
    public static PaymentAuthorization Approve() => new(true, null);

    public static PaymentAuthorization Decline(string reason) => new(false, reason);
}

internal interface IPaymentAuthorizer
{
    PaymentAuthorization Authorize(CheckoutOrderCommand command);
}

internal sealed class LocalPaymentAuthorizer : IPaymentAuthorizer
{
    public const string DeclinedMethod = "Decline";

    public PaymentAuthorization Authorize(CheckoutOrderCommand command)
    {
        if (string.Equals(command.PaymentMethod, DeclinedMethod, StringComparison.OrdinalIgnoreCase))
            return PaymentAuthorization.Decline("Payment authorization declined by payment provider.");

        return PaymentAuthorization.Approve();
    }
}
