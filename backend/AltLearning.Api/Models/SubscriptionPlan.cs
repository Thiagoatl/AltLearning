namespace AltShop.Api.Models;

public class SubscriptionPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty; // ex: starter-free, pro-monthly, pro-yearly, sandbox-vip
    public string Name { get; set; } = string.Empty;
    public string Badge { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string BillingCycle { get; set; } = "Mensal"; // Mensal, Anual, Teste (7 dias)
    public int DurationDays { get; set; } = 30;
    public bool IsHighlighted { get; set; }
    public string FeaturesJson { get; set; } = "[]";
}

public class UserSubscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionPlan? Plan { get; set; }
    public string Status { get; set; } = "Active"; // Active, Pending, Cancelled, Expired
    public string? ExternalSubscriptionId { get; set; } // ID no AltPay
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
}
