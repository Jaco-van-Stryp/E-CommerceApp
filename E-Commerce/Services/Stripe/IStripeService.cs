using E_Commerce.Data.Entities;
using Stripe;
using Stripe.Checkout;

namespace E_Commerce.Services.Stripe;

public interface IStripeService
{
    Task<Session> CreateCheckoutSessionAsync(
        IEnumerable<Products> products,
        string customerEmail,
        Guid orderId,
        CancellationToken cancellationToken = default
    );

    Task<PaymentIntent> CreatePaymentIntentAsync(
        decimal amount,
        Guid orderId,
        string? customerEmail = null,
        CancellationToken cancellationToken = default
    );

    Task<Refund> RefundAsync(
        string paymentIntentId,
        decimal? amount = null,
        CancellationToken cancellationToken = default
    );

    Event ConstructWebhookEvent(string payload, string signatureHeader);
}
