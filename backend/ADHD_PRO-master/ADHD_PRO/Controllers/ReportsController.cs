using ADHD_PRO.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ADHD_PRO.Api.Controllers
{
    [Authorize]
    [Route("api/children/{childId}/reports")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpPost("generate")]
        public async Task<ActionResult<ReportDto>> GenerateReport(int childId, [FromBody] GenerateReportDto dto)
        {
            var child = await _context.Children
                .FirstOrDefaultAsync(c => c.Id == childId && c.UserId == UserId);

            if (child == null) return Forbid();

            DateTime startDate, endDate;

            switch (dto.ReportType.ToLower())
            {
                case "daily":
                    startDate = DateTime.Today;
                    endDate = DateTime.Today.AddDays(1);
                    break;
                case "weekly":
                    startDate = DateTime.Today.AddDays(-6);
                    endDate = DateTime.Now;
                    break;
                case "monthly":
                    startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
                    endDate = DateTime.Now;
                    break;
                default:
                    startDate = dto.StartDate ?? DateTime.Today.AddDays(-7);
                    endDate = dto.EndDate ?? DateTime.Now;
                    break;
            }

            var interactions = await _context.Interactions
                .Where(i => i.ChildId == childId && i.Timestamp >= startDate && i.Timestamp <= endDate)
                .ToListAsync();

            var tasks = await _context.Tasks
                .Where(t => t.ChildId == childId && t.UpdatedAt >= startDate)
                .ToListAsync();

            int completedTasks = tasks.Count(t => t.Status == "completed");
            double avgEngagement = interactions.Any()
                ? Math.Round(interactions.Average(i => (double)(i.EngagementLevel ?? 0)), 2)
                : 0;

            string summary = completedTasks == 0
                ? $"لا توجد مهام مكتملة في هذه الفترة."
                : $"تم إكمال {completedTasks} من أصل {tasks.Count} مهمة بمتوسط تفاعل {avgEngagement:P0}";

            var stats = new
            {
                completedTasks,
                totalTasks = tasks.Count,
                avgEngagement,
                interactionsCount = interactions.Count,
                period = $"{startDate:yyyy-MM-dd} إلى {endDate:yyyy-MM-dd}"
            };

            var report = new Report
            {
                ChildId = childId,
                ReportType = dto.ReportType,
                StartDate = startDate,
                EndDate = endDate,
                Summary = summary,
                StatsJson = JsonConvert.SerializeObject(stats),
                CreatedAt = DateTime.UtcNow
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return Ok(new ReportDto(
                report.Id,
                report.ChildId,
                report.ReportType,
                report.StartDate,
                report.EndDate,
                report.Summary,
                report.StatsJson,
                report.CreatedAt
            ));
        }

        [HttpGet]
        public async Task<ActionResult<List<ReportDto>>> GetReports(int childId)
        {
            var hasAccess = await _context.Children.AnyAsync(c => c.Id == childId && c.UserId == UserId);
            if (!hasAccess) return Forbid();

            var reports = await _context.Reports
                .Where(r => r.ChildId == childId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReportDto(
                    r.Id,
                    r.ChildId,
                    r.ReportType,
                    r.StartDate,
                    r.EndDate,
                    r.Summary,
                    r.StatsJson,
                    r.CreatedAt
                ))
                .ToListAsync();

            return Ok(reports);
        }
    }
}