namespace StudentEventManagement.Models
{
    // Many-to-Many join entity between Student and Event
    public class Registration
    {
        public int StudentId { get; set; }
        public int EventId { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Student Student { get; set; } = null!;
        public Event Event { get; set; } = null!;
    }
}
