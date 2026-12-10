using EventRegistration.Services.Data;
using EventRegistration.Services.Models;

namespace EventRegistration.Services.Business
{
    // Business layer: exposes configuration data operations.
    public class AppConfigurationBusiness
    {
        private readonly AppConfigurationData _data;

        public AppConfigurationBusiness(AppConfigurationData data)
        {
            _data = data;
        }

        public Task<List<AppConfiguration>> GetAllAsync()
        {
            return _data.GetAllAsync();
        }

        public Task<AppConfiguration?> GetByIdAsync(int id)
        {
            return _data.GetByIdAsync(id);
        }
    }
}