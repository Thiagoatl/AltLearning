namespace AltShop.Api.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty; // Chave primária de cobrança no AltPay (11 dígitos)
    public string PasswordHash { get; set; } = string.Empty;

    // Perfil social
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public string? Headline { get; set; }
    public string? Location { get; set; }
    public string? GitHubUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? WebsiteUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<UserSubscription> Subscriptions { get; set; } = new List<UserSubscription>();
}
