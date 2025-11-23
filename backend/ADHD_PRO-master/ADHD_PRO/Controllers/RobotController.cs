using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/robot")]
    [ApiController]
    public class RobotController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RobotController(AppDbContext context)
        {
            _context = context;
        }

        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // POST: api/robot/notify
        [HttpPost("notify")]
        public async Task<IActionResult> NotifyRobot([FromBody] RobotNotifyDto dto)
        {
            // Verify user has access to this task
            var task = await _context.Tasks
                .Include(t => t.Child)
                .FirstOrDefaultAsync(t => t.Id == dto.TaskId);

            if (task == null) return NotFound("Task not found");
            if (task.Child.UserId != UserId) return Forbid();

            // Log interaction
            _context.Interactions.Add(new Interaction
            {
                ChildId = task.ChildId,
                TaskId = task.Id,
                InteractionType = "robot_notification",
                EngagementLevel = null,
                DurationSeconds = 0,
                Outcome = "notified",
                Notes = $"Robot notified for task: {dto.TaskTitle}",
                Timestamp = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return Ok(new { 
                message = "Robot notified successfully",
                task_id = dto.TaskId 
            });
        }

        // GET: api/robot/status
        [HttpGet("status")]
        public IActionResult GetRobotStatus()
        {
            // Mock robot status - replace with actual robot integration
            return Ok(new RobotStatusDto(
                Online: true,
                BatteryLevel: 85,
                CurrentLocation: "Living Room",
                IsBusy: false,
                LastSeen: DateTime.UtcNow
            ));
        }
    }

    // DTOs for Robot endpoints
    public record RobotNotifyDto(
        [property: JsonPropertyName("task_id")] int TaskId,
        [property: JsonPropertyName("child_name")] string ChildName,
        [property: JsonPropertyName("task_title")] string TaskTitle,
        string Priority,
        [property: JsonPropertyName("robot_action")] string? RobotAction);

    public record RobotStatusDto(
        bool Online,
        [property: JsonPropertyName("battery_level")] int BatteryLevel,
        [property: JsonPropertyName("current_location")] string CurrentLocation,
        [property: JsonPropertyName("is_busy")] bool IsBusy,
        [property: JsonPropertyName("last_seen")] DateTime LastSeen);
}
