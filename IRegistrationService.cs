using StudentEventManagement.DTOs;

namespace StudentEventManagement.Services
{
    public interface IRegistrationService
    {
        Task<(bool Success, string Message)> RegisterStudentAsync(RegisterStudentDto dto);
    }
}
