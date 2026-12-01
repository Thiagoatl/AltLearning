using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AltShop.Api.Data;
using AltShop.Api.Models;
using AltShop.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/webhooks/altpay")]
public class WebhooksController(
    AppDbContext db,
    IConfiguration config,
    IEmailService emailService,
    ILogger<WebhooksController> logger) : ControllerBase
{
    public record AltPayWebhookPayload(
        string Event,
        string PaymentId,
        string? ExternalReference
    );

    [HttpPost]
    public async Task<IActionResult> ReceiveAltPayWebhook()
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync();

        var secret = config["AltPay:WebhookSecret"];
        if (!string.IsNullOrWhiteSpace(secret))
        {
            var receivedSig = Request.Headers["X-AltPay-Signature"].FirstOrDefault();
            var expectedSig = ComputeHmacSha256(rawBody, secret);

            if (string.IsNullOrWhiteSpace(receivedSig) ||
                !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(receivedSig.ToLowerInvariant()),
                    Encoding.UTF8.GetBytes(expectedSig)))
            {
                logger.LogWarning("Webhook AltPay rejeitado por assinatura HMAC inválida.");
                return Unauthorized(new { message = "Assinatura HMAC inválida." });
            }
        }

        var payload = JsonSerializer.Deserialize<AltPayWebhookPayload>(
            rawBody,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (payload == null)
            return BadRequest(new { message = "Payload inválido." });

        logger.LogInformation("Webhook AltPay processado: {Event} | PaymentId: {PaymentId}",
            payload.Event, payload.PaymentId);

        Order? order = null;
        if (Guid.TryParse(payload.ExternalReference, out var orderId))
        {
            order = await db.Orders
                .Include(o => o.Items)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        order ??= await db.Orders
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.ExternalPaymentId == payload.PaymentId);

        if (order != null)
        {
            switch (payload.Event)
            {
                case "payment.approved":
                    if (order.Status != "Paid")
                    {
                        order.Status = "Paid";
                        order.PaidAt = DateTime.UtcNow;

                        if (order.OrderType is "Subscription" or "SubscriptionUpgrade" && order.TargetPlanId.HasValue)
                        {
                            var plan = await db.SubscriptionPlans.FindAsync(order.TargetPlanId.Value);
                            if (plan != null)
                            {
                                var activeSubs = await db.UserSubscriptions
                                    .Where(s => s.UserId == order.UserId && s.Status == "Active")
                                    .ToListAsync();
                                foreach (var sub in activeSubs)
                                    sub.Status = order.OrderType == "SubscriptionUpgrade" ? "Upgraded" : "Replaced";

                                var expiresAt = DateTime.UtcNow.AddDays(plan.DurationDays);
                                db.UserSubscriptions.Add(new UserSubscription
                                {
                                    UserId = order.UserId,
                                    PlanId = plan.Id,
                                    Status = "Active",
                                    ExternalSubscriptionId = payload.PaymentId,
                                    StartedAt = DateTime.UtcNow,
                                    ExpiresAt = expiresAt
                                });

                                if (order.User != null)
                                {
                                    _ = emailService.SendSubscriptionActivatedAsync(
                                        order.User.Email, order.User.FullName, plan.Name, expiresAt);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in order.Items.Where(i => i.CourseId.HasValue))
                            {
                                var already = await db.Enrollments.AnyAsync(e =>
                                    e.UserId == order.UserId && e.CourseId == item.CourseId!.Value);
                                if (!already)
                                {
                                    db.Enrollments.Add(new Enrollment
                                    {
                                        UserId = order.UserId,
                                        CourseId = item.CourseId!.Value,
                                        ProgressPercent = 0,
                                        CompletedModulesJson = "[]"
                                    });
                                }
                            }

                            var cartItems = await db.CartItems.Where(c => c.UserId == order.UserId).ToListAsync();
                            db.CartItems.RemoveRange(cartItems);

                            if (order.User != null)
                            {
                                _ = emailService.SendOrderReceiptAsync(
                                    order.User.Email,
                                    order.User.FullName,
                                    payload.PaymentId,
                                    order.TotalAmount,
                                    order.PaymentMethod,
                                    order.Items.Select(i => i.Title)
                                );
                            }
                        }

                        await db.SaveChangesAsync();
                    }
                    break;

                case "payment.failed":
                    order.Status = "Failed";
                    await db.SaveChangesAsync();
                    break;

                case "payment.refunded":
                    order.Status = "Refunded";
                    await db.SaveChangesAsync();
                    break;
            }
        }

        return Ok(new { received = true });
    }

    private static string ComputeHmacSha256(string payload, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
