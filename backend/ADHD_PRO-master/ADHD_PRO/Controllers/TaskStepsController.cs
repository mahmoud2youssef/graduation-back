
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/tasksteps")]
    [ApiController]
    public class TaskStepsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskStepsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var step = await _context.TaskSteps.FindAsync(id);
            if (step == null) return NotFound();

            var task = await _context.Tasks.Include(t => t.Child).FirstOrDefaultAsync(t => t.Id == step.TaskId);
            if (task?.Child?.UserId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value))
                return Forbid();

            if (!new[] { "pending", "in_progress", "completed", "skipped" }.Contains(status))
                return BadRequest("Invalid status");

            step.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}