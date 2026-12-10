using EventRegistration.Services.Data;
using EventRegistration.Services.Models;

namespace EventRegistration.Services.Business
{
    // Business layer: exposes attendee data operations.
    public class AttendeeBusiness
    {
        private readonly AttendeeData _data;

        public AttendeeBusiness(AttendeeData data)
        {
            _data = data;
        }

        public Task<List<Attendee>> GetAllAsync(string? search = null)
        {
            return _data.GetAllAsync(search);
        }

        public Task<Attendee?> GetByIdAsync(int id)
        {
            return _data.GetByIdAsync(id);
        }

        public Task<Attendee> CreateAsync(Attendee attendee)
        {
            return _data.CreateAsync(attendee);
        }

        public Task<bool> UpdateAsync(int id, Attendee attendee)
        {
            return _data.UpdateAsync(id, attendee);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _data.DeleteAsync(id);
        }
    }
}