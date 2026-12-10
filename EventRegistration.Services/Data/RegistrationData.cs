using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class RegistrationData
    {
        private readonly EventRegistrationContext _context;

        public RegistrationData(EventRegistrationContext context)
        {
            _context = context;
        }

        public async Task<List<Registration>> GetAllAsync(
            int? attendeeId = null,
            int? eventId = null)
        {
            var query = _context.Registrations.AsNoTracking();

            if (attendeeId.HasValue)
            {
                query = query.Where(r =>
                    r.AttendeeId == attendeeId.Value);
            }

            if (eventId.HasValue)
            {
                query = query.Where(r =>
                    r.EventId == eventId.Value);
            }

            return await query
                .OrderBy(r => r.EventId)
                .ThenBy(r => r.AttendeeId)
                .ToListAsync();
        }

        public async Task<Registration?> GetByIdAsync(
            int attendeeId, int eventId)
        {
            return await _context.Registrations
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.AttendeeId == attendeeId &&
                    r.EventId == eventId);
        }

        public async Task<Registration> CreateAsync(
            Registration registration)
        {
            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return registration;
        }

        public async Task<bool> DeleteAsync(
            int attendeeId, int eventId)
        {
            var registration = await _context.Registrations
                .FindAsync(attendeeId, eventId);

            if (registration == null)
            {
                return false;
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}