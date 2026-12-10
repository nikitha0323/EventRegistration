using EventRegistration.Services.Business;
using EventRegistration.Services.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistration.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventTypesController : ControllerBase
    {
        private readonly EventTypeBusiness _business;

        public EventTypesController(EventTypeBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public async Task<ActionResult<List<EventTypeDto>>> GetAll()
        {
            var types = await _business.GetAllAsync();

            var results = types.Select(t => new EventTypeDto
            {
                EventTypeId = t.EventTypeId,
                Name = t.Name
            }).ToList();

            return Ok(results);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EventTypeDto>> GetById(int id)
        {
            var type = await _business.GetByIdAsync(id);

            if (type == null)
            {
                return NotFound();
            }

            return Ok(new EventTypeDto
            {
                EventTypeId = type.EventTypeId,
                Name = type.Name
            });
        }
    }
}