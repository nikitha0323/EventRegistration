using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class EventData
    {
        private readonly EventRegistrationContext _context;

        public EventData(EventRegistrationContext context)
        {
            _context = context;
        }

        public async Task<List<Event>> GetAllAsync(
            string? search = null)
        {
            var query = _context.Events.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(e =>
                    e.Title.Contains(search) ||
                    e.Description.Contains(search));
            }

            return await query.OrderBy(e => e.Date).ToListAsync();
        }

        public async Task<Event?> GetByIdAsync(int id)
        {
            return await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EventId == id);
        }

        public async Task<Event> CreateAsync(Event eventItem)
        {
            _context.Events.Add(eventItem);
            await _context.SaveChangesAsync();

            return eventItem;
        }

        public async Task<bool> UpdateAsync(int id, Event eventItem)
        {
            var existing = await _context.Events.FindAsync(id);

            if (existing == null)
            {
                return false;
            }

            existing.Title = eventItem.Title;
            existing.Description = eventItem.Description;
            existing.Date = eventItem.Date;
            existing.EventTypeId = eventItem.EventTypeId;
            existing.VenueId = eventItem.VenueId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
            {
                return false;
            }

            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}