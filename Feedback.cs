namespace StudentEventManagement.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int Rating { get; set; }           // 1 to 5
        public string Comment { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Event Event { get; set; } = null!;
    }
}
