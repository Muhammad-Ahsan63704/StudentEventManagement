using StudentEventManagement.Data;
using StudentEventManagement.DTOs;
using StudentEventManagement.Models;

namespace StudentEventManagement.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly ApplicationDbContext _context;

        public FeedbackService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message)> SubmitFeedbackAsync(FeedbackCreateDto dto)
        {
            // Check if event exists
            var ev = await _context.Events.FindAsync(dto.EventId);
            if (ev == null)
                return (false, $"Event with ID {dto.EventId} not found.");

            // Feedback only allowed AFTER the event date has passed
            if (DateTime.UtcNow <= ev.Date)
                return (false, "Feedback can only be submitted after the event has taken place.");

            var feedback = new Feedback
            {
                EventId          = dto.EventId,
                Rating           = dto.Rating,
                Comment          = dto.Comment,
                SubmissionDate   = DateTime.UtcNow
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return (true, "Feedback submitted successfully.");
        }
    }
}
