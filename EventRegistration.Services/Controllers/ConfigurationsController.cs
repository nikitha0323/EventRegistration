using EventRegistration.Services.Business;
using EventRegistration.Services.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistration.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigurationsController : ControllerBase
    {
        private readonly AppConfigurationBusiness _business;

        public ConfigurationsController(AppConfigurationBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public async Task<ActionResult<List<AppConfigurationDto>>> GetAll()
        {
            var configurations = await _business.GetAllAsync();

            var results = configurations.Select(c => new AppConfigurationDto
            {
                AppConfigurationId = c.AppConfigurationId,
                SettingName = c.SettingName,
                SettingValue = c.SettingValue
            }).ToList();

            return Ok(results);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppConfigurationDto>> GetById(int id)
        {
            var configuration = await _business.GetByIdAsync(id);

            if (configuration == null)
            {
                return NotFound();
            }

            return Ok(new AppConfigurationDto
            {
                AppConfigurationId = configuration.AppConfigurationId,
                SettingName = configuration.SettingName,
                SettingValue = configuration.SettingValue
            });
        }
    }
}