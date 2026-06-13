using Microsoft.EntityFrameworkCore;
using StudentEventManagement.Data;
using StudentEventManagement.DTOs;
using StudentEventManagement.Models;

namespace StudentEventManagement.Services
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext _context;

        public EventService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EventResponseDto>> GetAllEventsAsync()
        {
            return await _context.Events
                .Include(e => e.Registrations)
                .Select(e => MapToResponseDto(e))
                .ToListAsync();
        }

        public async Task<EventResponseDto?> GetEventByIdAsync(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.Id == id);

            return ev == null ? null : MapToResponseDto(ev);
        }

        public async Task<EventResponseDto> CreateEventAsync(EventCreateDto dto)
        {
            var ev = new Event
            {
                Name = dto.Name,
                Description = dto.Description,
                Venue = dto.Venue,
                Date = dto.Date
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
            return MapToResponseDto(ev);
        }

        public async Task<EventResponseDto?> UpdateEventAsync(int id, EventUpdateDto dto)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return null;

            ev.Name = dto.Name;
            ev.Description = dto.Description;
            ev.Venue = dto.Venue;
            ev.Date = dto.Date;

            await _context.SaveChangesAsync();
            return MapToResponseDto(ev);
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return false;

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<EventResponseDto>> SearchEventsAsync(string keyword)
        {
            var lower = keyword.ToLower();
            return await _context.Events
                .Include(e => e.Registrations)
                .Where(e => e.Name.ToLower().Contains(lower) || e.Venue.ToLower().Contains(lower))
                .Select(e => MapToResponseDto(e))
                .ToListAsync();
        }

        public async Task<IEnumerable<EventResponseDto>> FilterEventsAsync(string? venue, string? sortBy)
        {
            var query = _context.Events.Include(e => e.Registrations).AsQueryable();

            if (!string.IsNullOrWhiteSpace(venue))
                query = query.Where(e => e.Venue.ToLower().Contains(venue.ToLower()));

            query = sortBy?.ToLower() switch
            {
                "date_asc"  => query.OrderBy(e => e.Date),
                "date_desc" => query.OrderByDescending(e => e.Date),
                "venue_asc" => query.OrderBy(e => e.Venue),
                "venue_desc"=> query.OrderByDescending(e => e.Venue),
                _           => query.OrderBy(e => e.Date)
            };

            return await query.Select(e => MapToResponseDto(e)).ToListAsync();
        }

        // ── Helper ──────────────────────────────────────────────────────────────
        private static EventResponseDto MapToResponseDto(Event e) => new()
        {
            Id                = e.Id,
            Name              = e.Name,
            Description       = e.Description,
            Venue             = e.Venue,
            Date              = e.Date,
            RegistrationCount = e.Registrations?.Count ?? 0
        };
    }
}
