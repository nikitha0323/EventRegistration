using EventRegistration.Services.Data;
using EventRegistration.Services.Models;

namespace EventRegistration.Services.Business
{
    // Business layer: exposes event data operations.
    public class EventBusiness
    {
        private readonly EventData _data;

        public EventBusiness(EventData data)
        {
            _data = data;
        }

        public Task<List<Event>> GetAllAsync(string? search = null)
        {
            return _data.GetAllAsync(search);
        }

        public Task<Event?> GetByIdAsync(int id)
        {
            return _data.GetByIdAsync(id);
        }

        public Task<Event> CreateAsync(Event eventItem)
        {
            return _data.CreateAsync(eventItem);
        }

        public Task<bool> UpdateAsync(int id, Event eventItem)
        {
            return _data.UpdateAsync(id, eventItem);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _data.DeleteAsync(id);
        }
    }
}