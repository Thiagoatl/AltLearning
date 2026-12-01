namespace AltShop.Api.Models;

public class CartItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

public class Enrollment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }
    public int ProgressPercent { get; set; }
    public string CompletedModulesJson { get; set; } = "[]";
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
