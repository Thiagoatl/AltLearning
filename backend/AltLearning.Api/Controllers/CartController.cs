using System.Security.Claims;
using AltShop.Api.Data;
using AltShop.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController(AppDbContext db) : ControllerBase
{
    public record AddCartItemRequest(Guid CourseId);

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId();
        var items = await db.CartItems
            .Include(ci => ci.Course)
            .Where(ci => ci.UserId == userId)
            .OrderByDescending(ci => ci.AddedAt)
            .ToListAsync();

        var total = items.Sum(i => i.Course?.Price ?? 0m);

        return Ok(new
        {
            items = items.Select(i => new
            {
                i.CourseId,
                i.Course!.Slug,
                i.Course.Title,
                i.Course.ThumbnailUrl,
                i.Course.InstructorName,
                i.Course.Price,
                i.Course.OriginalPrice
            }),
            total
        });
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest req)
    {
        var userId = GetUserId();

        var course = await db.Courses.FindAsync(req.CourseId);
        if (course == null)
            return NotFound(new { message = "Curso não encontrado." });

        var alreadyEnrolled = await db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == req.CourseId);
        if (alreadyEnrolled)
            return BadRequest(new { message = "Você já possui este curso na sua conta." });

        var exists = await db.CartItems.AnyAsync(c => c.UserId == userId && c.CourseId == req.CourseId);
        if (!exists)
        {
            db.CartItems.Add(new CartItem
            {
                UserId = userId,
                CourseId = req.CourseId
            });
            await db.SaveChangesAsync();
        }

        return await GetCart();
    }

    [HttpDelete("items/{courseId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid courseId)
    {
        var userId = GetUserId();
        var item = await db.CartItems.FirstOrDefaultAsync(c => c.UserId == userId && c.CourseId == courseId);
        if (item != null)
        {
            db.CartItems.Remove(item);
            await db.SaveChangesAsync();
        }

        return await GetCart();
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var userId = GetUserId();
        var items = await db.CartItems.Where(c => c.UserId == userId).ToListAsync();
        db.CartItems.RemoveRange(items);
        await db.SaveChangesAsync();
        return Ok(new { items = Array.Empty<object>(), total = 0m });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
