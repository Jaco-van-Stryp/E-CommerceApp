namespace E_Commerce.Services.Stripe;

public class StripeOptions
{
    public required string ApiKey { get; set; }
    public required string WebhookSecret { get; set; }
    public string Currency { get; set; } = "usd";
    public string SuccessUrl { get; set; } = "https://localhost/checkout/success?session_id={CHECKOUT_SESSION_ID}";
    public string CancelUrl { get; set; } = "https://localhost/checkout/cancel";
}
