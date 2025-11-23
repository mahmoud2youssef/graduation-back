namespace ADHD_PRO.Api.Models
{
    public class TaskStep
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public int StepNumber { get; set; }
        public string Description { get; set; } = null!;
        public string Status { get; set; } = "pending";
        public int DurationSeconds { get; set; } = 30;

        public virtual Task Task { get; set; } = null!;
    }
}