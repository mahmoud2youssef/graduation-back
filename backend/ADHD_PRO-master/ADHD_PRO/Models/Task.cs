namespace ADHD_PRO.Api.Models
{
    public class Task
    {
        public int Id { get; set; }
        public int ChildId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; } = "medium";
        public string Status { get; set; } = "pending";
        
        // ⬇️ New fields to match Flutter model
        public string Type { get; set; } = "image"; // image, button, checklist, robot
        public string? ProofImageUrl { get; set; }
        public string? AiResponse { get; set; }
        public string? RobotAction { get; set; }
        public DateTime? CompletedAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual Child Child { get; set; } = null!;
        public virtual ICollection<TaskStep> TaskSteps { get; set; } = new List<TaskStep>();
    }
}