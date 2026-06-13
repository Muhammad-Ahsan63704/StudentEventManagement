using StudentEventManagement.DTOs;

namespace StudentEventManagement.Services
{
    public interface IFeedbackService
    {
        Task<(bool Success, string Message)> SubmitFeedbackAsync(FeedbackCreateDto dto);
    }
}
