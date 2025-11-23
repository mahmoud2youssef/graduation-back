namespace ADHD_PRO.Api.Models
{
    public class Interaction
    {
        public int Id { get; set; }
        public int ChildId { get; set; }
        public int? TaskId { get; set; }
        public int? StepId { get; set; }
        public string InteractionType { get; set; } = "voice";
        public decimal? EngagementLevel { get; set; }
        public int DurationSeconds { get; set; }
        public string Outcome { get; set; } = "partial";
        public string? Notes { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public virtual Child Child { get; set; } = null!;
    }
}