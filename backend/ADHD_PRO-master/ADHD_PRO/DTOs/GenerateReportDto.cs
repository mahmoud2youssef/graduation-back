namespace ADHD_PRO.Api.DTOs
{
    public record GenerateReportDto(
        string ReportType = "daily",
        DateTime? StartDate = null,
        DateTime? EndDate = null);
}