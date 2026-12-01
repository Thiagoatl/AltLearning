using System.Security.Claims;
using AltShop.Api.Data;
using AltShop.Api.Models;
using AltShop.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CheckoutController(
    AppDbContext db,
    IConfiguration config,
    IEmailService emailService,
    AltPayClient altPay) : ControllerBase
{
    private string FrontendBaseUrl => (config["Frontend:BaseUrl"] ?? "http://localhost:5173").TrimEnd('/');
    public record CheckoutCoursesRequest(string? PaymentMethod = null, string? CardNumber = null);
    public record CheckoutSubscriptionRequest(Guid PlanId, string? PaymentMethod = null, string? CardNumber = null);

    [HttpPost("courses")]
    public async Task<IActionResult> CheckoutCourses([FromBody] CheckoutCoursesRequest req)
    {
        var userId = GetUserId();
        var user = await db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var cartItems = await db.CartItems
            .Include(ci => ci.Course)
            .Where(ci => ci.UserId == userId)
            .ToListAsync();

        if (cartItems.Count == 0)
            return BadRequest(new { message = "Seu carrinho está vazio." });

        var total = cartItems.Sum(i => i.Course!.Price);
        var titles = string.Join(", ", cartItems.Select(c => c.Course!.Title));
        var description = cartItems.Count == 1
            ? $"Curso: {titles}"
            : $"{cartItems.Count} cursos: {titles}";

        var order = new Order
        {
            UserId = userId,
            OrderType = "Courses",
            Description = description,
            Status = "Pending",
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "AltPay Checkout" : req.PaymentMethod,
            TotalAmount = total,
            Items = cartItems.Select(ci => new OrderItem
            {
                CourseId = ci.CourseId,
                Title = ci.Course!.Title,
                Price = ci.Course.Price
            }).ToList()
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var charge = await altPay.CreateChargeAsync(new AltPayChargeRequest(
            ExternalReference: order.Id.ToString(),
            Amount: total,
            PaymentMethod: order.PaymentMethod,
            CustomerEmail: user.Email,
            CustomerName: user.FullName,
            CustomerCpf: string.IsNullOrWhiteSpace(user.Cpf) ? "12345678901" : user.Cpf,
            Category: "Compra de Curso",
            Description: description,
            ReturnUrl: $"{FrontendBaseUrl}/meus-pedidos",
            CardNumber: req.CardNumber,
            HostedCheckout: true
        ));

        order.ExternalPaymentId = charge.PaymentId;
        order.PixCode = charge.PixCode;
        order.Status = charge.Status;

        if (charge.Status == "Paid")
        {
            order.PaidAt = DateTime.UtcNow;
            foreach (var item in cartItems)
            {
                if (!await db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == item.CourseId))
                {
                    db.Enrollments.Add(new Enrollment
                    {
                        UserId = userId,
                        CourseId = item.CourseId,
                        ProgressPercent = 0,
                        CompletedModulesJson = "[]"
                    });
                }
            }
            db.CartItems.RemoveRange(cartItems);
            _ = emailService.SendOrderReceiptAsync(
                user.Email, user.FullName, charge.PaymentId, total, order.PaymentMethod,
                cartItems.Select(c => c.Course!.Title));
        }

        await db.SaveChangesAsync();

        return Ok(new
        {
            orderId = order.Id,
            status = charge.Status,
            gateway = charge.ConnectedToGateway ? "AltPay (Conectado)" : "AltPay (Modo Preview)",
            paymentId = charge.PaymentId,
            checkoutUrl = charge.CheckoutUrl,
            pixCode = charge.PixCode,
            paymentMethod = order.PaymentMethod,
            total
        });
    }

    [HttpPost("subscription")]
    public async Task<IActionResult> CheckoutSubscription([FromBody] CheckoutSubscriptionRequest req)
    {
        var userId = GetUserId();
        var user = await db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var targetPlan = await db.SubscriptionPlans.FindAsync(req.PlanId);
        if (targetPlan == null)
            return NotFound(new { message = "Plano não encontrado." });

        var currentActiveSub = await db.UserSubscriptions
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId && s.Status == "Active" && s.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(s => s.ExpiresAt)
            .FirstOrDefaultAsync();

        if (currentActiveSub?.PlanId == targetPlan.Id)
            return BadRequest(new { message = "Você já está inscrito neste plano." });

        var isUpgrade = currentActiveSub?.Plan != null && targetPlan.Price > currentActiveSub.Plan.Price;
        var amountToCharge = isUpgrade
            ? Math.Max(1.00m, targetPlan.Price - currentActiveSub!.Plan!.Price)
            : targetPlan.Price;

        var category = isUpgrade ? "Upgrade de Assinatura" : "Assinatura";
        var description = isUpgrade
            ? $"Upgrade: {currentActiveSub!.Plan!.Name} → {targetPlan.Name} (Diferença de valor)"
            : $"Assinatura {targetPlan.Name} ({targetPlan.BillingCycle})";

        var order = new Order
        {
            UserId = userId,
            OrderType = isUpgrade ? "SubscriptionUpgrade" : "Subscription",
            TargetPlanId = targetPlan.Id,
            Description = description,
            Status = "Pending",
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "AltPay Checkout" : req.PaymentMethod,
            TotalAmount = amountToCharge,
            Items = new List<OrderItem>
            {
                new() { Title = description, Price = amountToCharge }
            }
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var charge = await altPay.CreateChargeAsync(new AltPayChargeRequest(
            ExternalReference: order.Id.ToString(),
            Amount: amountToCharge,
            PaymentMethod: order.PaymentMethod,
            CustomerEmail: user.Email,
            CustomerName: user.FullName,
            CustomerCpf: string.IsNullOrWhiteSpace(user.Cpf) ? "12345678901" : user.Cpf,
            Category: category,
            Description: description,
            ReturnUrl: $"{FrontendBaseUrl}/planos",
            CardNumber: req.CardNumber,
            HostedCheckout: true
        ));

        order.ExternalPaymentId = charge.PaymentId;
        order.PixCode = charge.PixCode;
        order.Status = charge.Status;

        var expiresAt = DateTime.UtcNow.AddDays(targetPlan.DurationDays);

        if (charge.Status == "Paid")
        {
            order.PaidAt = DateTime.UtcNow;
            await ActivatePlanAsync(userId, targetPlan, charge.PaymentId, isUpgrade);
            _ = emailService.SendSubscriptionActivatedAsync(user.Email, user.FullName, targetPlan.Name, expiresAt);
        }

        await db.SaveChangesAsync();

        return Ok(new
        {
            orderId = order.Id,
            status = charge.Status,
            isUpgrade,
            amountCharged = amountToCharge,
            gateway = charge.ConnectedToGateway ? "AltPay (Conectado)" : "AltPay (Modo Preview)",
            externalSubscriptionId = charge.PaymentId,
            checkoutUrl = charge.CheckoutUrl,
            pixCode = charge.PixCode,
            planName = targetPlan.Name,
            expiresAt
        });
    }

    [HttpPost("subscription/cancel")]
    public async Task<IActionResult> CancelSubscription()
    {
        var userId = GetUserId();
        var activeSubs = await db.UserSubscriptions
            .Where(s => s.UserId == userId && s.Status == "Active")
            .ToListAsync();

        if (activeSubs.Count == 0)
            return BadRequest(new { message = "Nenhuma assinatura ativa encontrada." });

        foreach (var sub in activeSubs)
            sub.Status = "Cancelled";

        await db.SaveChangesAsync();
        return Ok(new { message = "Assinatura cancelada com sucesso." });
    }

    private async Task ActivatePlanAsync(Guid userId, SubscriptionPlan plan, string externalId, bool isUpgrade)
    {
        var activeSubs = await db.UserSubscriptions
            .Where(s => s.UserId == userId && s.Status == "Active")
            .ToListAsync();
        foreach (var sub in activeSubs)
            sub.Status = isUpgrade ? "Upgraded" : "Replaced";

        db.UserSubscriptions.Add(new UserSubscription
        {
            UserId = userId,
            PlanId = plan.Id,
            Status = "Active",
            ExternalSubscriptionId = externalId,
            StartedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(plan.DurationDays)
        });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
