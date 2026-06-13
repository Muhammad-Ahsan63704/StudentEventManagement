using Microsoft.EntityFrameworkCore;
using StudentEventManagement.Data;
using StudentEventManagement.DTOs;
using StudentEventManagement.Models;

namespace StudentEventManagement.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly ApplicationDbContext _context;

        public RegistrationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message)> RegisterStudentAsync(RegisterStudentDto dto)
        {
            // Check if student exists
            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null)
                return (false, $"Student with ID {dto.StudentId} not found.");

            // Check if event exists
            var ev = await _context.Events.FindAsync(dto.EventId);
            if (ev == null)
                return (false, $"Event with ID {dto.EventId} not found.");

            // Prevent duplicate registration
            bool alreadyRegistered = await _context.Registrations
                .AnyAsync(r => r.StudentId == dto.StudentId && r.EventId == dto.EventId);

            if (alreadyRegistered)
                return (false, "Student is already registered for this event.");

            var registration = new Registration
            {
                StudentId        = dto.StudentId,
                EventId          = dto.EventId,
                RegistrationDate = DateTime.UtcNow
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return (true, "Student registered successfully.");
        }
    }
}
