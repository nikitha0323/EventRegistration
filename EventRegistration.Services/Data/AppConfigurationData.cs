using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class AppConfigurationData
    {
        private readonly EventRegistrationContext _context;

        public AppConfigurationData(EventRegistrationContext context)
        {
            _context = context;
        }

        public async Task<List<AppConfiguration>> GetAllAsync()
        {
            return await _context.Configurations
                .AsNoTracking()
                .OrderBy(c => c.SettingName)
                .ToListAsync();
        }

        public async Task<AppConfiguration?> GetByIdAsync(int id)
        {
            return await _context.Configurations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.AppConfigurationId == id);
        }
    }
}