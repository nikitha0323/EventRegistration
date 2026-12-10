using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class AttendeeData
    {
        private readonly EventRegistrationContext _context;

        public AttendeeData(EventRegistrationContext context)
        {
            _context = context;
        }

        public async Task<List<Attendee>> GetAllAsync(
            string? search = null)
        {
            var query = _context.Attendees.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(a =>
                    a.Name.Contains(search) ||
                    a.Email.Contains(search));
            }

            return await query.OrderBy(a => a.Name).ToListAsync();
        }

        public async Task<Attendee?> GetByIdAsync(int id)
        {
            return await _context.Attendees
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AttendeeId == id);
        }

        public async Task<Attendee> CreateAsync(Attendee attendee)
        {
            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            return attendee;
        }

        public async Task<bool> UpdateAsync(int id, Attendee attendee)
        {
            var existing = await _context.Attendees.FindAsync(id);

            if (existing == null)
            {
                return false;
            }

            existing.Name = attendee.Name;
            existing.Email = attendee.Email;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attendee = await _context.Attendees.FindAsync(id);

            if (attendee == null)
            {
                return false;
            }

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}