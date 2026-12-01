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
public class AuthController(
    AppDbContext db,
    TokenService tokenService,
    IStorageService storage,
    IEmailService emailService) : ControllerBase
{
    public record LoginRequest(string Email, string Password);

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromForm] string fullName,
        [FromForm] string username,
        [FromForm] string email,
        [FromForm] string cpf,
        [FromForm] string password,
        [FromForm] string? headline,
        [FromForm] string? bio,
        IFormFile? avatar)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return BadRequest(new { message = "Preencha nome, usuário, e-mail, CPF e senha." });
        }

        var cleanCpf = new string((cpf ?? "").Where(char.IsDigit).ToArray());
        if (cleanCpf.Length != 11)
            return BadRequest(new { message = "Informe um CPF válido com 11 dígitos (usado para cobranças no AltPay)." });

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var normalizedUsername = username.Trim().ToLowerInvariant().Replace(" ", "");

        if (await db.Users.AnyAsync(u => u.Email == normalizedEmail))
            return Conflict(new { message = "Este e-mail já está em uso." });

        if (await db.Users.AnyAsync(u => u.Username == normalizedUsername))
            return Conflict(new { message = "Este nome de usuário já está em uso." });

        if (await db.Users.AnyAsync(u => u.Cpf == cleanCpf))
            return Conflict(new { message = "Este CPF já está cadastrado em outra conta." });

        var avatarUrl = avatar is { Length: > 0 }
            ? await storage.SaveAvatarAsync(avatar, Request)
            : "/images/default-avatar.svg";

        var user = new User
        {
            FullName = fullName.Trim(),
            Username = normalizedUsername,
            Email = normalizedEmail,
            Cpf = cleanCpf,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Headline = headline?.Trim(),
            Bio = bio?.Trim(),
            AvatarUrl = avatarUrl
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        _ = emailService.SendWelcomeAsync(user.Email, user.FullName, user.Username);

        var token = tokenService.GenerateToken(user);
        return Ok(new
        {
            token,
            user = MapUser(user)
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var normalizedEmail = req.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);

        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "E-mail ou senha inválidos." });

        var token = tokenService.GenerateToken(user);
        return Ok(new
        {
            token,
            user = MapUser(user)
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = GetUserId();
        var user = await db.Users
            .Include(u => u.Subscriptions.Where(s => s.Status == "Active"))
                .ThenInclude(s => s.Plan)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return NotFound();

        var activeSub = user.Subscriptions
            .OrderByDescending(s => s.ExpiresAt)
            .FirstOrDefault(s => s.ExpiresAt > DateTime.UtcNow);

        return Ok(new
        {
            user = MapUser(user),
            activeSubscription = activeSub == null ? null : new
            {
                activeSub.Id,
                activeSub.Status,
                activeSub.StartedAt,
                activeSub.ExpiresAt,
                planId = activeSub.PlanId,
                planName = activeSub.Plan?.Name,
                planCode = activeSub.Plan?.Code,
                planPrice = activeSub.Plan?.Price ?? 0m
            }
        });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static object MapUser(User u) => new
    {
        u.Id,
        u.FullName,
        u.Username,
        u.Email,
        u.Cpf,
        u.AvatarUrl,
        u.Headline,
        u.Bio,
        u.Location,
        u.GitHubUrl,
        u.LinkedInUrl,
        u.WebsiteUrl,
        u.CreatedAt
    };
}
