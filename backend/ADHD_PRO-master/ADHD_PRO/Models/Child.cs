using Microsoft.VisualBasic;

namespace ADHD_PRO.Api.Models
{
    public class Child
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public string Gender { get; set; } = "other";
        public string AdhdSeverity { get; set; } = "moderate";
        public string? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; } = null!;
        public virtual ICollection<ADHD_PRO.Api.Models.Task> Tasks { get; set; } = new List<ADHD_PRO.Api.Models.Task>();
        public virtual ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    }
}