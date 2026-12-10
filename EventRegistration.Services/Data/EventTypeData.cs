using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class EventTypeData
    {
        private readonly EventRegistrationContext _context;

        public EventTypeData(EventRegistrationContext context)
        {
            _context = context;
        }

        public async Task<List<EventType>> GetAllAsync()
        {
            return await _context.EventTypes
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<EventType?> GetByIdAsync(int id)
        {
            return await _context.EventTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.EventTypeId == id);
        }
    }
}