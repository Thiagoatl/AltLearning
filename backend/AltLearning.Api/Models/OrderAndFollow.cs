namespace AltShop.Api.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string OrderType { get; set; } = "Courses"; // Courses | Subscription | SubscriptionUpgrade
    public Guid? TargetPlanId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending | Paid | Failed | Refunded
    public string PaymentMethod { get; set; } = "AltPay";
    public decimal TotalAmount { get; set; }
    public string? ExternalPaymentId { get; set; }
    public string? PixCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }
    public Guid? CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class UserFollow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FollowerId { get; set; }
    public User? Follower { get; set; }
    public Guid FollowingId { get; set; }
    public User? Following { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
