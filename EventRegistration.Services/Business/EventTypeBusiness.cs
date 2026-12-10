using EventRegistration.Services.Data;
using EventRegistration.Services.Models;

namespace EventRegistration.Services.Business
{
    // Business layer: exposes event type data operations.
    public class EventTypeBusiness
    {
        private readonly EventTypeData _data;

        public EventTypeBusiness(EventTypeData data)
        {
            _data = data;
        }

        public Task<List<EventType>> GetAllAsync()
        {
            return _data.GetAllAsync();
        }

        public Task<EventType?> GetByIdAsync(int id)
        {
            return _data.GetByIdAsync(id);
        }
    }
}