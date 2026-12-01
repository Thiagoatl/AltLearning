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
public class ProfilesController(AppDbContext db, IStorageService storage) : ControllerBase
{
    public record UpdateProfileRequest(
        string FullName,
        string? Cpf,
        string? Headline,
        string? Bio,
        string? Location,
        string? GitHubUrl,
        string? LinkedInUrl,
        string? WebsiteUrl
    );

    [HttpGet]
    public async Task<IActionResult> ListCommunity()
    {
        var users = await db.Users
            .Include(u => u.Enrollments)
            .Include(u => u.Subscriptions.Where(s => s.Status == "Active"))
                .ThenInclude(s => s.Plan)
            .OrderByDescending(u => u.CreatedAt)
            .Take(24)
            .ToListAsync();

        var followerCounts = await db.UserFollows
            .GroupBy(f => f.FollowingId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count);

        return Ok(users.Select(u => new
        {
            u.Id,
            u.FullName,
            u.Username,
            u.AvatarUrl,
            u.Headline,
            u.Location,
            u.Bio,
            coursesCount = u.Enrollments.Count,
            followersCount = followerCounts.GetValueOrDefault(u.Id, 0),
            planBadge = u.Subscriptions
                .OrderByDescending(s => s.ExpiresAt)
                .FirstOrDefault(s => s.ExpiresAt > DateTime.UtcNow)?.Plan?.Badge
        }));
    }

    [HttpGet("{username}")]
    public async Task<IActionResult> GetByUsername(string username)
    {
        var normalized = username.Trim().ToLowerInvariant();
        var user = await db.Users
            .Include(u => u.Enrollments)
                .ThenInclude(e => e.Course)
            .Include(u => u.Subscriptions.Where(s => s.Status == "Active"))
                .ThenInclude(s => s.Plan)
            .FirstOrDefaultAsync(u => u.Username == normalized);

        if (user == null)
            return NotFound(new { message = "Perfil não encontrado." });

        var activeSub = user.Subscriptions
            .OrderByDescending(s => s.ExpiresAt)
            .FirstOrDefault(s => s.ExpiresAt > DateTime.UtcNow);

        var followersCount = await db.UserFollows.CountAsync(f => f.FollowingId == user.Id);
        var followingCount = await db.UserFollows.CountAsync(f => f.FollowerId == user.Id);

        var currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isFollowing = false;
        if (Guid.TryParse(currentUserIdStr, out var currentUserId) && currentUserId != user.Id)
        {
            isFollowing = await db.UserFollows.AnyAsync(f =>
                f.FollowerId == currentUserId && f.FollowingId == user.Id);
        }

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Username,
            user.AvatarUrl,
            user.Headline,
            user.Bio,
            user.Location,
            user.GitHubUrl,
            user.LinkedInUrl,
            user.WebsiteUrl,
            user.CreatedAt,
            followersCount,
            followingCount,
            isFollowing,
            activePlan = activeSub == null ? null : new
            {
                name = activeSub.Plan?.Name,
                badge = activeSub.Plan?.Badge,
                expiresAt = activeSub.ExpiresAt
            },
            courses = user.Enrollments.Select(e => new
            {
                e.Course!.Id,
                e.Course.Slug,
                e.Course.Title,
                e.Course.ThumbnailUrl,
                e.Course.Category,
                e.ProgressPercent,
                e.EnrolledAt
            })
        });
    }

    [Authorize]
    [HttpPost("{username}/follow")]
    public async Task<IActionResult> ToggleFollow(string username)
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var target = await db.Users.FirstOrDefaultAsync(u => u.Username == username.Trim().ToLowerInvariant());
        if (target == null) return NotFound(new { message = "Usuário não encontrado." });
        if (target.Id == currentUserId) return BadRequest(new { message = "Você não pode seguir a si mesmo." });

        var existing = await db.UserFollows.FirstOrDefaultAsync(f =>
            f.FollowerId == currentUserId && f.FollowingId == target.Id);

        bool following;
        if (existing != null)
        {
            db.UserFollows.Remove(existing);
            following = false;
        }
        else
        {
            db.UserFollows.Add(new UserFollow
            {
                FollowerId = currentUserId,
                FollowingId = target.Id
            });
            following = true;
        }

        await db.SaveChangesAsync();
        var followersCount = await db.UserFollows.CountAsync(f => f.FollowingId == target.Id);
        return Ok(new { isFollowing = following, followersCount });
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest req)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        user.FullName = req.FullName.Trim();
        if (!string.IsNullOrWhiteSpace(req.Cpf))
        {
            var cleanCpf = new string(req.Cpf.Where(char.IsDigit).ToArray());
            if (cleanCpf.Length == 11) user.Cpf = cleanCpf;
        }
        user.Headline = req.Headline?.Trim();
        user.Bio = req.Bio?.Trim();
        user.Location = req.Location?.Trim();
        user.GitHubUrl = req.GitHubUrl?.Trim();
        user.LinkedInUrl = req.LinkedInUrl?.Trim();
        user.WebsiteUrl = req.WebsiteUrl?.Trim();

        await db.SaveChangesAsync();

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Username,
            user.Email,
            user.AvatarUrl,
            user.Headline,
            user.Bio,
            user.Location,
            user.GitHubUrl,
            user.LinkedInUrl,
            user.WebsiteUrl
        });
    }

    [Authorize]
    [HttpPost("me/avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile avatar)
    {
        if (avatar is null || avatar.Length == 0)
            return BadRequest(new { message = "Envie uma imagem válida." });

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        user.AvatarUrl = await storage.SaveAvatarAsync(avatar, Request);
        await db.SaveChangesAsync();

        return Ok(new { avatarUrl = user.AvatarUrl });
    }
}
