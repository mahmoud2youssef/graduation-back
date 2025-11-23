namespace ADHD_PRO.Api.Models
{
    public class Report
    {
        public int Id { get; set; }
        public int ChildId { get; set; }
        public string ReportType { get; set; } = "daily";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Summary { get; set; } = null!;
        public string? StatsJson { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Child Child { get; set; } = null!;
    }
}