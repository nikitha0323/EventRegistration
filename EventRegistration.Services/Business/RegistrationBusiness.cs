using EventRegistration.Services.Data;
using EventRegistration.Services.Models;

namespace EventRegistration.Services.Business
{
    // Business layer: exposes registration data operations.
    public class RegistrationBusiness
    {
        private readonly RegistrationData _data;

        public RegistrationBusiness(RegistrationData data)
        {
            _data = data;
        }

        public Task<List<Registration>> GetAllAsync(
            int? attendeeId = null,
            int? eventId = null)
        {
            return _data.GetAllAsync(attendeeId, eventId);
        }

        public Task<Registration?> GetByIdAsync(
            int attendeeId, int eventId)
        {
            return _data.GetByIdAsync(attendeeId, eventId);
        }

        public Task<Registration> CreateAsync(
            Registration registration)
        {
            return _data.CreateAsync(registration);
        }

        public Task<bool> DeleteAsync(
            int attendeeId, int eventId)
        {
            return _data.DeleteAsync(attendeeId, eventId);
        }
    }
}