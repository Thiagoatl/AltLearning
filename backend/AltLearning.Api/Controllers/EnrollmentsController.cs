using System.Security.Claims;
using System.Text.Json;
using AltShop.Api.Data;
using AltShop.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController(AppDbContext db) : ControllerBase
{
    public record ToggleModuleRequest(int ModuleIndex);

    [HttpGet("me")]
    public async Task<IActionResult> GetMyCourses()
    {
        var userId = GetUserId();
        var enrollments = await db.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.EnrolledAt)
            .ToListAsync();

        return Ok(enrollments.Select(e => new
        {
            e.CourseId,
            e.Course!.Slug,
            e.Course.Title,
            e.Course.ThumbnailUrl,
            e.Course.Category,
            e.Course.InstructorName,
            e.ProgressPercent,
            completedModules = JsonSerializer.Deserialize<int[]>(e.CompletedModulesJson) ?? [],
            e.EnrolledAt
        }));
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetCourseAccess(string slug)
    {
        var userId = GetUserId();
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Slug == slug);
        if (course == null) return NotFound(new { message = "Curso não encontrado." });

        var enrollment = await db.Enrollments
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id);

        var hasActiveSub = await db.UserSubscriptions.AnyAsync(s =>
            s.UserId == userId && s.Status == "Active" && s.ExpiresAt > DateTime.UtcNow);

        var hasAccess = enrollment != null || (hasActiveSub && course.IncludedInSubscription);

        if (hasAccess && enrollment == null)
        {
            enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = course.Id,
                ProgressPercent = 0,
                CompletedModulesJson = "[]"
            };
            db.Enrollments.Add(enrollment);
            await db.SaveChangesAsync();
        }

        return Ok(new
        {
            hasAccess,
            progressPercent = enrollment?.ProgressPercent ?? 0,
            completedModules = enrollment == null
                ? Array.Empty<int>()
                : JsonSerializer.Deserialize<int[]>(enrollment.CompletedModulesJson) ?? []
        });
    }

    [HttpPatch("{courseId:guid}/modules")]
    public async Task<IActionResult> ToggleModule(Guid courseId, [FromBody] ToggleModuleRequest req)
    {
        var userId = GetUserId();
        var enrollment = await db.Enrollments
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

        if (enrollment == null)
            return Forbid();

        var modules = JsonSerializer.Deserialize<string[]>(enrollment.Course!.ModulesJson) ?? [];
        var completed = (JsonSerializer.Deserialize<int[]>(enrollment.CompletedModulesJson) ?? []).ToHashSet();

        if (!completed.Add(req.ModuleIndex))
            completed.Remove(req.ModuleIndex);

        var totalModules = Math.Max(modules.Length, 1);
        enrollment.CompletedModulesJson = JsonSerializer.Serialize(completed.OrderBy(i => i).ToArray());
        enrollment.ProgressPercent = (int)Math.Round((double)completed.Count / totalModules * 100);

        await db.SaveChangesAsync();

        return Ok(new
        {
            progressPercent = enrollment.ProgressPercent,
            completedModules = completed.OrderBy(i => i).ToArray()
        });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
