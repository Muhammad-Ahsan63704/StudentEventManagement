using System.ComponentModel.DataAnnotations;

namespace StudentEventManagement.DTOs
{
    public class EventUpdateDto
    {
        [Required(ErrorMessage = "Event name is required.")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Venue is required.")]
        [MaxLength(300)]
        public string Venue { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required.")]
        public DateTime Date { get; set; }
    }
}
