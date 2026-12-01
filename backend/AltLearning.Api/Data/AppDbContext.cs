using AltShop.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<UserFollow> UserFollows => Set<UserFollow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Course>(e =>
        {
            e.HasIndex(c => c.Slug).IsUnique();
            e.Property(c => c.Price).HasPrecision(10, 2);
            e.Property(c => c.OriginalPrice).HasPrecision(10, 2);
        });

        modelBuilder.Entity<SubscriptionPlan>(e =>
        {
            e.HasIndex(p => p.Code).IsUnique();
            e.Property(p => p.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<CartItem>(e =>
        {
            e.HasIndex(c => new { c.UserId, c.CourseId }).IsUnique();
        });

        modelBuilder.Entity<Enrollment>(e =>
        {
            e.HasIndex(en => new { en.UserId, en.CourseId }).IsUnique();
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.TotalAmount).HasPrecision(10, 2);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(oi => oi.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<UserFollow>(e =>
        {
            e.HasIndex(f => new { f.FollowerId, f.FollowingId }).IsUnique();
            e.HasOne(f => f.Follower)
                .WithMany()
                .HasForeignKey(f => f.FollowerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(f => f.Following)
                .WithMany()
                .HasForeignKey(f => f.FollowingId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
