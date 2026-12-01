using System.Text.Json;
using AltShop.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category, [FromQuery] string? q)
    {
        var query = db.Courses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category) && !category.Equals("Todos", StringComparison.OrdinalIgnoreCase))
            query = query.Where(c => c.Category == category);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(c =>
                c.Title.ToLower().Contains(term) ||
                c.Subtitle.ToLower().Contains(term) ||
                c.Category.ToLower().Contains(term));
        }

        var list = await query.OrderByDescending(c => c.StudentsCount).ToListAsync();

        return Ok(list.Select(c => new
        {
            c.Id,
            c.Slug,
            c.Title,
            c.Subtitle,
            c.Category,
            c.Level,
            c.InstructorName,
            c.ThumbnailUrl,
            c.Price,
            c.OriginalPrice,
            c.Rating,
            c.StudentsCount,
            c.DurationHours,
            c.IncludedInSubscription
        }));
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.Slug == slug);
        if (course == null)
            return NotFound(new { message = "Curso não encontrado." });

        var modules = JsonSerializer.Deserialize<string[]>(course.ModulesJson) ?? [];

        return Ok(new
        {
            course.Id,
            course.Slug,
            course.Title,
            course.Subtitle,
            course.Description,
            course.Category,
            course.Level,
            course.InstructorName,
            course.ThumbnailUrl,
            course.Price,
            course.OriginalPrice,
            course.Rating,
            course.StudentsCount,
            course.DurationHours,
            course.IncludedInSubscription,
            modules
        });
    }
}
