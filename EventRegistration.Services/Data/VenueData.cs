using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class VenueData
    {
        private readonly EventRegistrationContext _context;

        public VenueData(EventRegistrationContext context)
        {
            _context = context;
        }

        public async Task<List<Venue>> GetAllAsync(string? search = null)
        {
            var query = _context.Venues.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(v =>
                    v.Name.Contains(search) ||
                    v.Address.Contains(search));
            }

            return await query.OrderBy(v => v.Name).ToListAsync();
        }

        public async Task<Venue?> GetByIdAsync(int id)
        {
            return await _context.Venues
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.VenueId == id);
        }

        public async Task<Venue> CreateAsync(Venue venue)
        {
            _context.Venues.Add(venue);
            await _context.SaveChangesAsync();

            return venue;
        }

        public async Task<bool> UpdateAsync(int id, Venue venue)
        {
            var existing = await _context.Venues.FindAsync(id);

            if (existing == null)
            {
                return false;
            }

            existing.Name = venue.Name;
            existing.Address = venue.Address;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var venue = await _context.Venues.FindAsync(id);

            if (venue == null)
            {
                return false;
            }

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}