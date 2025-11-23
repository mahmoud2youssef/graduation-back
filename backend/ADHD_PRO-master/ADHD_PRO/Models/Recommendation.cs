namespace ADHD_PRO.Api.Models
{
    public class Recommendation
    {
        public int Id { get; set; }
        public int ChildId { get; set; }
        public string Type { get; set; } = "tip";
        public string Description { get; set; } = null!;
        public string Priority { get; set; } = "medium";
        public string Status { get; set; } = "pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Child Child { get; set; } = null!;
    }
}