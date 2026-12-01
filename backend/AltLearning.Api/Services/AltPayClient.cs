using System.Net.Http.Json;
using System.Text.Json;

namespace AltShop.Api.Services;

public record AltPayChargeRequest(
    string ExternalReference,
    decimal Amount,
    string PaymentMethod,
    string CustomerEmail,
    string CustomerName,
    string CustomerCpf,
    string Category,
    string Description,
    string ReturnUrl,
    string? CardNumber = null,
    bool HostedCheckout = true
);

public record AltPayChargeResult(
    bool ConnectedToGateway,
    string PaymentId,
    string Status, // Paid | Pending | Failed
    string? PixCode,
    string? CheckoutUrl
);

public class AltPayClient(
    IConfiguration config,
    IHttpClientFactory httpClientFactory,
    ILogger<AltPayClient> logger)
{
    public async Task<AltPayChargeResult> CreateChargeAsync(AltPayChargeRequest req)
    {
        var baseUrl = config["AltPay:BaseUrl"];
        var apiKey = config["AltPay:ApiKey"];

        if (!string.IsNullOrWhiteSpace(baseUrl) && !string.IsNullOrWhiteSpace(apiKey))
        {
            try
            {
                var client = httpClientFactory.CreateClient("AltPay");
                client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
                client.DefaultRequestHeaders.Remove("X-Api-Key");
                client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
                client.DefaultRequestHeaders.Remove("Idempotency-Key");
                client.DefaultRequestHeaders.Add("Idempotency-Key", req.ExternalReference);

                var resp = await client.PostAsJsonAsync("api/payments", req);
                if (resp.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                    var root = doc.RootElement;
                    return new AltPayChargeResult(
                        ConnectedToGateway: true,
                        PaymentId: root.GetProperty("paymentId").GetString() ?? req.ExternalReference,
                        Status: root.GetProperty("status").GetString() ?? "Pending",
                        PixCode: root.TryGetProperty("pixCode", out var pix) ? pix.GetString() : null,
                        CheckoutUrl: root.TryGetProperty("checkoutUrl", out var url) ? url.GetString() : null
                    );
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "AltPay indisponível em {Url}; usando modo preview local.", baseUrl);
            }
        }

        var simId = $"altpay_sim_{Guid.NewGuid():N}"[..20];
        return new AltPayChargeResult(
            ConnectedToGateway: false,
            PaymentId: simId,
            Status: "Paid",
            PixCode: null,
            CheckoutUrl: null
        );
    }
}
