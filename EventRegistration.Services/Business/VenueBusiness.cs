using EventRegistration.Services.Data;
using EventRegistration.Services.Models;

namespace EventRegistration.Services.Business
{
    // Business layer: exposes venue data operations.
    public class VenueBusiness
    {
        private readonly VenueData _data;

        public VenueBusiness(VenueData data)
        {
            _data = data;
        }

        public Task<List<Venue>> GetAllAsync(string? search = null)
        {
            return _data.GetAllAsync(search);
        }

        public Task<Venue?> GetByIdAsync(int id)
        {
            return _data.GetByIdAsync(id);
        }

        public Task<Venue> CreateAsync(Venue venue)
        {
            return _data.CreateAsync(venue);
        }

        public Task<bool> UpdateAsync(int id, Venue venue)
        {
            return _data.UpdateAsync(id, venue);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _data.DeleteAsync(id);
        }
    }
}