
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/recommendations")]
    [ApiController]
    public class RecommendationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecommendationsController(AppDbContext context) => _context = context;

        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet("child/{childId}")]
        public async Task<ActionResult> GetForChild(int childId)
        {
            var exists = await _context.Children.AnyAsync(c => c.Id == childId && c.UserId == UserId);
            if (!exists) return Forbid();

            var recs = await _context.Recommendations
                .Where(r => r.ChildId == childId)
                .OrderByDescending(r => r.Priority == "high" ? 0 : 1)
                .ThenBy(r => r.Status)
                .Select(r => new
                {
                    r.Id,
                    r.Type,
                    r.Description,
                    r.Priority,
                    r.Status,
                    r.CreatedAt
                })
                .ToListAsync();

            return Ok(recs);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var rec = await _context.Recommendations.FindAsync(id);
            if (rec == null) return NotFound();

            var hasAccess = await _context.Children.AnyAsync(c => c.Id == rec.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            rec.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}