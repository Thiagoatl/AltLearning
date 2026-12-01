using System.Security.Claims;
using AltShop.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(AppDbContext db) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var orders = await db.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders.Select(o => new
        {
            o.Id,
            o.OrderType,
            o.Status,
            o.PaymentMethod,
            o.TotalAmount,
            o.ExternalPaymentId,
            o.CreatedAt,
            o.PaidAt,
            items = o.Items.Select(i => new
            {
                i.CourseId,
                i.Title,
                i.Price
            })
        }));
    }
}
