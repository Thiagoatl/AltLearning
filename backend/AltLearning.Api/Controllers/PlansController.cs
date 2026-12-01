using System.Text.Json;
using AltShop.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AltShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var plans = await db.SubscriptionPlans
            .OrderBy(p => p.Price)
            .ToListAsync();

        return Ok(plans.Select(p => new
        {
            p.Id,
            p.Code,
            p.Name,
            p.Badge,
            p.Description,
            p.Price,
            p.BillingCycle,
            p.DurationDays,
            p.IsHighlighted,
            features = JsonSerializer.Deserialize<string[]>(p.FeaturesJson) ?? []
        }));
    }
}
