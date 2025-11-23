
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TasksController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // GET: api/tasks?child_id=X (Flutter compatibility)
        [HttpGet]
        public async Task<ActionResult<List<TaskDto>>> GetTasksByQuery([FromQuery] int? child_id)
        {
            if (child_id == null)
                return BadRequest(new { message = "child_id query parameter is required" });
            
            return await GetTasksByChildId(child_id.Value);
        }

        // GET: api/tasks/child/{childId} (Original endpoint)
        [HttpGet("child/{childId}")]
        public async Task<ActionResult<List<TaskDto>>> GetTasksByChildId(int childId)
        {
            var hasAccess = await _context.Children.AnyAsync(c => c.Id == childId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            var tasks = await _context.Tasks
                .Include(t => t.TaskSteps)
                .Where(t => t.ChildId == childId)
                .ToListAsync();

            var result = tasks.Select(t => new TaskDto(
                t.Id,
                t.ChildId,
                t.Title,
                t.Description,
                t.DueDate,
                t.Priority,
                t.Status,
                t.Type,
                t.ProofImageUrl,
                t.AiResponse,
                t.RobotAction,
                t.CreatedAt,
                t.CompletedAt,
                t.TaskSteps.Select(s => new TaskStepDto(s.Id, s.StepNumber, s.Description, s.Status, s.DurationSeconds)).ToList()
            )).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            var child = await _context.Children.FirstOrDefaultAsync(c => c.Id == dto.ChildId && c.UserId == UserId);
            if (child == null) return Forbid();

            var task = _mapper.Map<ADHD_PRO.Api.Models.Task>(dto);
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            if (dto.Steps != null)
            {
                foreach (var stepDto in dto.Steps)
                {
                    _context.TaskSteps.Add(new TaskStep
                    {
                        TaskId = task.Id,
                        StepNumber = stepDto.StepNumber,
                        Description = stepDto.Description,
                        DurationSeconds = stepDto.DurationSeconds,
                        Status = "pending"
                    });
                }
                await _context.SaveChangesAsync();
            }

            // Reload task with steps to return complete DTO
            var createdTask = await _context.Tasks
                .Include(t => t.TaskSteps)
                .FirstAsync(t => t.Id == task.Id);

            var taskDto = new TaskDto(
                createdTask.Id,
                createdTask.ChildId,
                createdTask.Title,
                createdTask.Description,
                createdTask.DueDate,
                createdTask.Priority,
                createdTask.Status,
                createdTask.Type,
                createdTask.ProofImageUrl,
                createdTask.AiResponse,
                createdTask.RobotAction,
                createdTask.CreatedAt,
                createdTask.CompletedAt,
                createdTask.TaskSteps.Select(s => new TaskStepDto(s.Id, s.StepNumber, s.Description, s.Status, s.DurationSeconds)).ToList()
            );

            return Ok(new { data = taskDto });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            var task = await _context.Tasks.Include(t => t.TaskSteps).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();

            var hasAccess = await _context.Children.AnyAsync(c => c.Id == task.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            return Ok(_mapper.Map<TaskDto>(task));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            var task = await _context.Tasks
                .Include(t => t.TaskSteps)
                .FirstOrDefaultAsync(t => t.Id == id);
            
            if (task == null) return NotFound();

            var hasAccess = await _context.Children.AnyAsync(c => c.Id == task.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            // Update fields
            if (dto.Title != null) task.Title = dto.Title;
            if (dto.Description != null) task.Description = dto.Description;
            if (dto.DueDate != null) task.DueDate = dto.DueDate.Value;
            if (dto.Priority != null) task.Priority = dto.Priority;
            if (dto.Status != null) task.Status = dto.Status;
            if (dto.Type != null) task.Type = dto.Type;
            if (dto.RobotAction != null) task.RobotAction = dto.RobotAction;
            
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedDto = new TaskDto(
                task.Id,
                task.ChildId,
                task.Title,
                task.Description,
                task.DueDate,
                task.Priority,
                task.Status,
                task.Type,
                task.ProofImageUrl,
                task.AiResponse,
                task.RobotAction,
                task.CreatedAt,
                task.CompletedAt,
                task.TaskSteps.Select(s => new TaskStepDto(s.Id, s.StepNumber, s.Description, s.Status, s.DurationSeconds)).ToList()
            );

            return Ok(new { data = updatedDto });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();

            var hasAccess = await _context.Children.AnyAsync(c => c.Id == task.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/tasks/{id}/submit
        [HttpPost("{id}/submit")]
        public async Task<ActionResult<VerificationResultDto>> SubmitTask(int id, [FromForm] IFormFile? image, [FromForm] SubmitTaskDto? dto)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound("Task not found");

            var hasAccess = await _context.Children.AnyAsync(c => c.Id == task.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            string? imageUrl = null;
            if (image != null)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/tasks");
                Directory.CreateDirectory(folder);
                var fileName = $"task_{id}_{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var path = Path.Combine(folder, fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await image.CopyToAsync(stream);
                imageUrl = $"/uploads/tasks/{fileName}";
            }

            // Update task
            task.Status = dto?.IsCompleted == true ? "approved" : "submitted";
            task.ProofImageUrl = imageUrl;
            task.CompletedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;

            // Mock AI verification (replace with actual AI integration)
            var aiResponse = "Task completed successfully! Great job!";
            var confidenceScore = 0.95;
            task.AiResponse = aiResponse;

            await _context.SaveChangesAsync();

            var result = new VerificationResultDto(
                TaskId: task.Id,
                IsVerified: true,
                AiResponse: aiResponse,
                Confidence: confidenceScore,
                Message: "Well done! Keep up the good work.",
                VerifiedAt: DateTime.UtcNow
            );

            return Ok(new { data = result });
        }

        // GET: api/tasks/{id}/verification
        [HttpGet("{id}/verification")]
        public async Task<ActionResult<VerificationResultDto>> GetVerificationResult(int id)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound("Task not found");

            var hasAccess = await _context.Children.AnyAsync(c => c.Id == task.ChildId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            // If task has no AI response yet, return null (still processing)
            if (string.IsNullOrEmpty(task.AiResponse))
            {
                return Ok(new { data = (VerificationResultDto?)null });
            }

            var result = new VerificationResultDto(
                TaskId: task.Id,
                IsVerified: task.Status == "approved",
                AiResponse: task.AiResponse,
                Confidence: 0.95, // Mock score
                Message: task.Status == "approved" ? "Great job!" : "Please try again",
                VerifiedAt: task.CompletedAt ?? task.UpdatedAt
            );

            return Ok(new { data = result });
        }
    }
}