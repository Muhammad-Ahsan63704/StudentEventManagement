using System.ComponentModel.DataAnnotations;

namespace StudentEventManagement.DTOs
{
    public class RegisterStudentDto
    {
        [Required(ErrorMessage = "StudentId is required.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "EventId is required.")]
        public int EventId { get; set; }
    }
}
