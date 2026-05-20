using E_Commerce.Data.Entities;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace E_Commerce.Services.Stripe;

public class StripeService(StripeClient client, IOptions<StripeOptions> options) : IStripeService
{
    private readonly StripeOptions _options = options.Value;

    public Task<Session> CreateCheckoutSessionAsync(
        IEnumerable<Products> products,
        string customerEmail,
        Guid orderId,
        CancellationToken cancellationToken = default
    )
    {
        var lineItems = products
            .Select(p => new SessionLineItemOptions
            {
                Quantity = 1,
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = _options.Currency,
                    UnitAmount = ToMinorUnits(p.ProductPrice),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = p.ProductName,
                        Description = p.ProductDescription,
                    },
                },
            })
            .ToList();

        var sessionOptions = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = _options.SuccessUrl,
            CancelUrl = _options.CancelUrl,
            CustomerEmail = customerEmail,
            LineItems = lineItems,
            ClientReferenceId = orderId.ToString(),
            Metadata = new Dictionary<string, string> { ["order_id"] = orderId.ToString() },
        };

        return client.V1.Checkout.Sessions.CreateAsync(sessionOptions, cancellationToken: cancellationToken);
    }

    public Task<PaymentIntent> CreatePaymentIntentAsync(
        decimal amount,
        Guid orderId,
        string? customerEmail = null,
        CancellationToken cancellationToken = default
    )
    {
        var intentOptions = new PaymentIntentCreateOptions
        {
            Amount = ToMinorUnits(amount),
            Currency = _options.Currency,
            ReceiptEmail = customerEmail,
            Metadata = new Dictionary<string, string> { ["order_id"] = orderId.ToString() },
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true },
        };

        return client.V1.PaymentIntents.CreateAsync(intentOptions, cancellationToken: cancellationToken);
    }

    public Task<Refund> RefundAsync(
        string paymentIntentId,
        decimal? amount = null,
        CancellationToken cancellationToken = default
    )
    {
        var refundOptions = new RefundCreateOptions
        {
            PaymentIntent = paymentIntentId,
            Amount = amount.HasValue ? ToMinorUnits(amount.Value) : null,
        };

        return client.V1.Refunds.CreateAsync(refundOptions, cancellationToken: cancellationToken);
    }

    public Event ConstructWebhookEvent(string payload, string signatureHeader) =>
        EventUtility.ConstructEvent(payload, signatureHeader, _options.WebhookSecret);

    private static long ToMinorUnits(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
}
