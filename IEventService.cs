using StudentEventManagement.DTOs;

namespace StudentEventManagement.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventResponseDto>> GetAllEventsAsync();
        Task<EventResponseDto?> GetEventByIdAsync(int id);
        Task<EventResponseDto> CreateEventAsync(EventCreateDto dto);
        Task<EventResponseDto?> UpdateEventAsync(int id, EventUpdateDto dto);
        Task<bool> DeleteEventAsync(int id);
        Task<IEnumerable<EventResponseDto>> SearchEventsAsync(string keyword);
        Task<IEnumerable<EventResponseDto>> FilterEventsAsync(string? venue, string? sortBy);
    }
}
