// DTOs/ReportDto.cs
namespace ADHD_PRO.Api.DTOs
{
    public record ReportDto(
        int Id,
        int ChildId,
        string ReportType,
        DateTime StartDate,
        DateTime EndDate,
        string Summary,
        string? StatsJson,
        DateTime CreatedAt);
}