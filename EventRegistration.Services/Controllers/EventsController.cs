using EventRegistration.Services.Business;
using EventRegistration.Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly EventBusiness _business;

        public EventsController(EventBusiness business)
        {
            _business = business;
        }

        [HttpGet]
        public async Task<ActionResult<List<EventDto>>> GetAll(
            [FromQuery] string? search = null)
        {
            var events = await _business.GetAllAsync(search);

            return Ok(events.Select(ToDto).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EventDto>> GetById(int id)
        {
            var eventItem = await _business.GetByIdAsync(id);

            if (eventItem == null)
            {
                return NotFound();
            }

            return Ok(ToDto(eventItem));
        }

        [HttpPost]
        public async Task<ActionResult<EventDto>> Create(
            EventRequest request)
        {
            var eventItem = new Event
            {
                Title = request.Title,
                Description = request.Description,
                Date = request.Date,
                EventTypeId = request.EventTypeId,
                VenueId = request.VenueId
            };

            try
            {
                var created = await _business.CreateAsync(eventItem);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.EventId },
                    ToDto(created));
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The event could not be saved. Check that the event type and venue IDs exist.");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, EventRequest request)
        {
            var eventItem = new Event
            {
                Title = request.Title,
                Description = request.Description,
                Date = request.Date,
                EventTypeId = request.EventTypeId,
                VenueId = request.VenueId
            };

            try
            {
                var updated = await _business.UpdateAsync(id, eventItem);

                if (!updated)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "The event could not be saved. Check that the event type and venue IDs exist.");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _business.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        private static EventDto ToDto(Event eventItem)
        {
            return new EventDto
            {
                EventId = eventItem.EventId,
                Title = eventItem.Title,
                Description = eventItem.Description,
                Date = eventItem.Date,
                EventTypeId = eventItem.EventTypeId,
                VenueId = eventItem.VenueId
            };
        }
    }
}